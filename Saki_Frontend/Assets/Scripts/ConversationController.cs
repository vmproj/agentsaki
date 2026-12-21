#nullable enable
using System;
using System.IO;
using System.Threading.Tasks;
using AudioRecord;
using Config;
using Cysharp.Threading.Tasks;
using Enum;
using TMPro;
using UniRx;
using Unity.Logging;
using UnityEngine;
using UnityEngine.Serialization;

public class ConversationController : MonoBehaviour
{
    [SerializeField] private ConfigScriptableObject? config;
    [SerializeField] private BackendConnector? backendConnector;
    [SerializeField] private VadComponent? vadComponent;
    [SerializeField] private ButtonComponent? buttonComponent;
    [SerializeField] private EmotionPlayController? emotionPlayController;
    [SerializeField] private AudioSource? audioSource;

    [Header("Debug")] 
    [SerializeField] private TextMeshProUGUI? debugText;
    [SerializeField] private TextMeshProUGUI? turnText;


    private int _turn = 0;
    private InputSystem _inputSystem = InputSystem.Vad;
    public static Subject<bool> IsPlayingSubject { get; } = new Subject<bool>();

    private void Awake()
    {
        if (config == null) throw new ArgumentNullException(nameof(config), "Config is not set");
        if (backendConnector == null)
            throw new ArgumentNullException(nameof(backendConnector), "BackendConnector is not set");
        
        _inputSystem = config.InputSystem;
    }

    private async void Start()
    {
        Subject<Stream>? audioRecordSubject = null;

        if (vadComponent == null) throw new ArgumentNullException(nameof(vadComponent), "VadComponent is not set");
        if (buttonComponent == null)
            throw new ArgumentNullException(nameof(buttonComponent), "ButtonComponent is not set");
        if (emotionPlayController == null)
            throw new ArgumentNullException(nameof(emotionPlayController), "EmotionPlayController is not set");
        if (backendConnector == null)
            throw new ArgumentNullException(nameof(backendConnector), "BackendConnector is not set");


        switch (_inputSystem)
        {
            case InputSystem.Vad:
                vadComponent.enabled = true;
                buttonComponent.enabled = false;
                audioRecordSubject = vadComponent.AudioRecordSubject;
                break;
            case InputSystem.ButtonPress:
                vadComponent.enabled = false;
                buttonComponent.enabled = true;
                audioRecordSubject = buttonComponent.AudioRecordSubject;
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }

        emotionPlayController.PlayEmotion(Emotion.Neutral);

        // バックエンドAPIの起動確認
        if (await backendConnector.HealthCheck())
        {
            Log.Info("[ConversationController] Backend API is running");
        }
        else
        {
            Log.Error("[ConversationController] Backend API is not running");
        }

        // 音声データを受信する
        audioRecordSubject.Subscribe(ResponseAction);

        if (config != null && turnText != null && !config.ShowTurns) turnText.gameObject.SetActive(false);
    }

    private async void ResponseAction(Stream stream)
    {
        try
        {
            IsPlayingSubject.OnNext(true);
            Log.Info("[ConversationController] Start Conversation");
            if (backendConnector == null) throw new ArgumentNullException(nameof(backendConnector), "BackendConnector is not set");
            if (emotionPlayController == null)
                throw new ArgumentNullException(nameof(emotionPlayController), "EmotionPlayController is not set");
            Response? response = await backendConnector.GetConversationAsync(stream);
            if (response == null)
            {
                Log.Error("[ConversationController] Response is null");
                return;
            }

            if (response.Emotion == null)
            {
                Log.Error("[ConversationController] Emotion is null");
                return;
            }

            emotionPlayController.PlayEmotion(response.Emotion.Value);

            if (debugText != null)
            {
                debugText.text = "User: \n";
                debugText.text += response.UserTranscription + "\n\n";
                debugText.text += "System: \n";
                debugText.text += response.SystemResponse + "\n\n";
              //  debugText.text += "Emotion: "; 実験ように感情は表示しない
               // debugText.text += response.Emotion;
            }
            Log.Info($"[ConversationController] User: {response.UserTranscription}");
            Log.Info($"[ConversationController] System: {response.SystemResponse}");
            Log.Info($"[ConversationController] Emotion: {EmotionsExt.ToStringFromEmotions(response.Emotion.Value)}");

            if (audioSource == null) throw new ArgumentNullException(nameof(audioSource), "AudioSource is not set");
            audioSource.clip = response.SystemStreamingAudioClip;
            if (audioSource.clip == null)
            {
                Log.Error("[ConversationController] System Audio Clip is null");
                return;
            }

            audioSource.Play();
            Log.Info("[ConversationController] Audio Playback Started");
            await UniTask.WaitUntil(() => !audioSource.isPlaying);
            _turn += 1;
            if (turnText != null) turnText.SetText($"Turn: {_turn}");
        }
        finally
        {
            await stream.DisposeAsync();
            IsPlayingSubject.OnNext(false);
            Log.Info("[ConversationController] End Conversation");
        }
    }
}