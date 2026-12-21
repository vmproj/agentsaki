#nullable enable
using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Config;
using Enum;
using Unity.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>
/// バックエンドと通信を行うクラス
/// </summary>
public class BackendConnector : MonoBehaviour
{
    private Uri _endpointUri = new("http://localhost:8000/");
    private List<Conversation> _history = new();
    private bool _isMultiTurnEnabled = true;
    private int _multiTurnHistory = 5;
    
    [SerializeField] private ConfigScriptableObject? config;
    
    private void Awake()
    {
        if (config == null) throw new ArgumentNullException(nameof(config), "Config is not set");
        _endpointUri = new Uri(config.Backend);
        _multiTurnHistory = config.MultiTurnHistory;
    }

    /// <summary>
    /// バックエンドAPIが起動しているかどうかをチェックする
    /// </summary>
    /// <returns>起動していればtrue、していなければfalse</returns>
    internal async UniTask<bool> HealthCheck()
    {
        UnityWebRequest request = UnityWebRequest.Get(_endpointUri);
        await request.SendWebRequest();
        return request.result == UnityWebRequest.Result.Success;
    }

    /// <summary>
    /// APIに非同期で音声データを送信する
    /// </summary>
    /// <param name="stream">音声データのStream</param>
    /// <param name="history">(Optional) 会話履歴</param>
    /// <param name="overrideMultiTurn">(Optional) マルチターンに使用するターン数</param>
    /// <returns></returns>
    internal async UniTask<Response?> GetConversationAsync(Stream stream, IEnumerable<Conversation>? history = null, int? overrideMultiTurn = null)
    {
        IEnumerable<Conversation> conversations = history ?? _history;
        int turns = overrideMultiTurn ?? _multiTurnHistory;
        bool isMultiTurnEnabled = _isMultiTurnEnabled;

        if (turns <= 0)
        {
            isMultiTurnEnabled = false;
        }
        else
        {
            conversations = conversations.TakeLast(turns);
        }

        // StreamをMemoryStreamにコピーする
        using MemoryStream ms = new();
        await stream.CopyToAsync(ms);
        // 現在の日付と時間を取得
        DateTime now = DateTime.Now;
        // ファイル名を作成
        string fileName = $"user_audio_{now:yyyyMMddHHmmss}.wav";
        // 音声StreamをFormDataに追加する
        List<IMultipartFormSection> formData = new();
        
        if (isMultiTurnEnabled)
            formData.Add(new MultipartFormDataSection("history", JsonConvert.SerializeObject(conversations.ToList())));
        formData.Add(new MultipartFormFileSection("user_audio_file", ms.ToArray(), fileName, "audio/wav"));

        // APIに音声データを送信する
        UnityWebRequest request = UnityWebRequest.Post(new Uri(_endpointUri, "/audio"), formData);
        await request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Log.Error("[API] Error: " + request.error);
        }
        else
        {
            Log.Info("[API] Success");

            // APIのレスポンスをパースする
            ApiResponse res = ParseAPIResponse(request.downloadHandler.text);

            Emotion emotion = EmotionsExt.ToEmotionFromString(res.emotion);
            Log.Info("[API] Emotion: " + res.emotion);

            if (res.system_audio_url == null)
                throw new ArgumentNullException(nameof(res.system_audio_url), "System Audio URL is null.");

            if (res is { system_response: not null, transcription: not null })
            {
                _history.Add(new Conversation(AgentType.user, res.transcription));
                _history.Add(new Conversation(AgentType.assistant, $"{res.system_response}({res.emotion})"));
            }

            return new Response(res.transcription, res.system_response, emotion,
                await AudioLoader.DownloadAudioClip(new Uri(_endpointUri, res.system_audio_url), true));
        }
        return null;
    }

    /// <summary>
    /// APIの応答をパースする関数
    /// 同期処理を非同期処理に変換するためにUniTaskを返す
    /// </summary>
    /// <param name="value">APIから返ってきたJSON文字列</param>
    /// <returns>Responseオブジェクトを返すUniTask</returns>
    /// <remarks>同期処理だと処理をブロッキングしてしまうので非同期処理に変換している</remarks>
    private static ApiResponse ParseAPIResponse(string value)
    {
        return JsonUtility.FromJson<ApiResponse>(value);
    }
}

/// <summary>
/// API応答を示すクラス
/// </summary>
[Serializable]
internal class ApiResponse
{
#pragma warning disable CS0649 // フィールドは割り当てられません。常に既定値を使用します
    /// <summary>
    /// ユーザの音声を示すURL
    /// </summary>
    // ReSharper disable once InconsistentNaming
    public string? user_audio_url;

    /// <summary>
    /// ユーザの音声の文字起こし
    /// </summary>
    // ReSharper disable once InconsistentNaming
    public string? transcription;

    /// <summary>
    /// システムの応答の文字列
    /// </summary>
    // ReSharper disable once InconsistentNaming
    public string? system_response;

    /// <summary>
    /// システムの音声を示すURL
    /// </summary>
    // ReSharper disable once InconsistentNaming
    public string? system_audio_url;

    /// <summary>
    /// 処理にかかった時間
    /// </summary>
    // ReSharper disable once InconsistentNaming
    public double? response_time;

    /// <summary>
    /// 感情を示す文字列
    /// </summary>
    public string? emotion;

#pragma warning restore CS0649 // フィールドは割り当てられません。常に既定値を使用します
}

public class Response
{
    public string? UserTranscription { get; }
    public string? SystemResponse;
    public Emotion? Emotion;
    public AudioClip? SystemStreamingAudioClip;

    public Response(string? userTranscription, string? systemResponse, Emotion? emotion,
        AudioClip? systemStreamingAudioClip)
    {
        UserTranscription = userTranscription;
        SystemResponse = systemResponse;
        Emotion = emotion;
        SystemStreamingAudioClip = systemStreamingAudioClip;
    }
}

[Serializable]
public class Conversation
{
    [JsonConverter(typeof(StringEnumConverter))]
    // ReSharper disable once InconsistentNaming
    public AgentType role { get; set; } = AgentType.user;

    // ReSharper disable once InconsistentNaming
    public string content { get; set; } = "";

    public Conversation(AgentType role, string content)
    {
        this.role = role;
        this.content = content;
    }
}

[Serializable]
public enum AgentType
{
    // ReSharper disable once InconsistentNaming
    user,

    // ReSharper disable once InconsistentNaming
    system,

    // ReSharper disable once InconsistentNaming
    assistant
}