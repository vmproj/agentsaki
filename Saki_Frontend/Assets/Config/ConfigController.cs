using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using Unity.Logging;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using Util;

namespace Config
{
    public class ConfigController : MonoBehaviour
    {
        [SerializeField] private UIDocument uiDocument;
        [SerializeField] private ConfigScriptableObject config;

        [Header("ノイズ測定")]
        // ノイズレベルを測定する時間
        [SerializeField] private double noiseMeasureDuration = 10.0;
        // ノイズレベルを平均する時間
        [SerializeField] private int noiseMeasurePrepareMs = 100;
        [SerializeField] private AudioSource audioSource;
        
        private CancellationToken _ct;

        private void Awake()
        {
            _ct = this.GetCancellationTokenOnDestroy();
            config.Load();
            Log.Info("Config loaded.");
        }

        private void Start()
        {
            Button returnButton = uiDocument.rootVisualElement.Q<Button>("returnToConversation");
            VisualElement rootElement = uiDocument.rootVisualElement.Q("rootElement");

            // マイク設定部分
            VisualElement micSection = rootElement.Q("mic");
            DropdownField selectInputDevice = micSection.Q<DropdownField>("selectInputDevice");
            RadioButtonGroup selectInputSystem = micSection.Q<RadioButtonGroup>("selectInputSystem");
        
            // ノイズ測定部分
            VisualElement noiseMeasure = rootElement.Q("noiseMeasure");
            VisualElement noiseMeasureSection = noiseMeasure.Q("noiseMeasureSection");
            VisualElement noiseAutoMeasure = noiseMeasureSection.Q("autoMeasure");
            Button noiseMeasureButton = noiseAutoMeasure.Q<Button>("measureStart");
            ProgressBar noiseMeasureProgress = noiseAutoMeasure.Q<ProgressBar>("measureProgress");
            DoubleField noiseThreshold = noiseMeasureSection.Q<DoubleField>("thresholdField");
        
            // VADパラメータ設定部分
            VisualElement vadParams = rootElement.Q("VadParameters");
            DoubleField chargeRate = vadParams.Q<DoubleField>("chargeRate");
            DoubleField maxChargeTIme = vadParams.Q<DoubleField>("maxCharge");
            DoubleField minCumTime = vadParams.Q<DoubleField>("minCumTime");
            DoubleField maxCumTime = vadParams.Q<DoubleField>("maxCumTime");
            Toggle blockVadDuringAgentSpeaking = vadParams.Q<Toggle>("blockVadDuringSpeaking");
            
            
            // その他設定部分
            VisualElement otherSettings = rootElement.Q("otherSettings");
            TextField selectBackend = otherSettings.Q<TextField>("selectBackend");
            SliderInt multiTurnHistory = otherSettings.Q<SliderInt>("multiTurnHistory");
            Toggle showTurns = otherSettings.Q<Toggle>("showTurns");
            DoubleField emotionTransitionTime = otherSettings.Q<DoubleField>("emotionTransitionTime");
            
            // 会話シーンに遷移
            returnButton.clicked += SceneMover.ToConversationScene;

            // マイク設定の初期化
            selectInputDevice.choices = new List<string>(Microphone.devices);
            
            // 各フィールドのconfig反映
            selectInputDevice.RegisterValueChangedCallback(evt => config.InputDevice = evt.newValue);
            selectInputSystem.RegisterValueChangedCallback(evt => config.InputSystem = (InputSystem)evt.newValue);
            noiseThreshold.RegisterValueChangedCallback(evt => config.ActiveVoiceThreshold = evt.newValue);
            chargeRate.RegisterValueChangedCallback(evt => config.ActiveChargeRate = evt.newValue);
            maxChargeTIme.RegisterValueChangedCallback(evt => config.MaxChargeTime = evt.newValue);
            minCumTime.RegisterValueChangedCallback(evt => config.MinCumulatedTime = evt.newValue);
            maxCumTime.RegisterValueChangedCallback(evt => config.MaxCumulatedTime = evt.newValue);
            blockVadDuringAgentSpeaking.RegisterValueChangedCallback(evt => config.BlockVadDuringAgentSpeaking = evt.newValue);
            selectBackend.RegisterValueChangedCallback(evt => config.Backend = evt.newValue);
            multiTurnHistory.RegisterValueChangedCallback(evt => config.MultiTurnHistory = evt.newValue);
            showTurns.RegisterValueChangedCallback(evt => config.ShowTurns = evt.newValue);
            emotionTransitionTime.RegisterValueChangedCallback(evt => config.EmotionTransitionTime = evt.newValue);
           
            // ノイズ測定ボタンの処理
            noiseMeasureButton.clicked += async () =>
            {
                double? noise = await MeasureNoise(noiseMeasureProgress);
                if (noise.HasValue)
                {
                    noiseThreshold.value = noise.Value;
                }
            };
            
            // configアセットから初期値を取得
            selectInputDevice.value = config.InputDevice;
            selectInputSystem.value = (int)config.InputSystem;
            noiseThreshold.value = config.ActiveVoiceThreshold;
            chargeRate.value = config.ActiveChargeRate;
            maxChargeTIme.value = config.MaxChargeTime;
            minCumTime.value = config.MinCumulatedTime;
            maxCumTime.value = config.MaxCumulatedTime;
            blockVadDuringAgentSpeaking.value = config.BlockVadDuringAgentSpeaking;
            selectBackend.value = config.Backend;
            multiTurnHistory.value = config.MultiTurnHistory;
            showTurns.value = config.ShowTurns;
            emotionTransitionTime.value = config.EmotionTransitionTime;
            
            noiseMeasureProgress.title = $"「測定開始」ボタンを押して開始します ({noiseMeasureDuration}s)";
        }

        private async UniTask<double?> MeasureNoise(ProgressBar progressBar)
        {
            // キャンセルされた場合は何もしない
            _ct.ThrowIfCancellationRequested();

            // 使用できるマイクがない場合はエラーを出力して終了
            if (Microphone.devices.Length == 0)
            {
                Debug.LogError("No microphone device found.");
                return null;
            }
            string inputDevice = Microphone.devices[0];

            progressBar.title = "測定中… (0%)";

            // 選択されたデバイスが使用可能なデバイスの中にある場合はそれを使用
            if (Microphone.devices.Contains(config.InputDevice))
            {
                inputDevice = config.InputDevice;
            }

            // マイクの最大周波数を取得
            Microphone.GetDeviceCaps(inputDevice, out int _, out int maxFreq);

            audioSource.clip = Microphone.Start(inputDevice, true, 1, maxFreq);

            // マイクの入力が安定するまで待機
            while (Microphone.GetPosition(inputDevice) <= 0) { }
            audioSource.Play();

            // ノイズレベルを測定
            double? minLevel = null;
            double? maxLevel = null;
            float[] samples = new float[1024];

            // NOTE: 初めは正しくデータが取得できない時があるので、一旦データを取得する
            audioSource.GetOutputData(samples, 0);
            await UniTask.Delay(noiseMeasurePrepareMs, cancellationToken: _ct);

            for (int i = 0; i < 100; i++)
            {
                progressBar.value = i + 1;

                audioSource.GetOutputData(samples, 0);

                // RMSを計算
                double audioLevel = samples.Aggregate<float, double>(0, (current, t) => current + t * t);
                if (audioLevel != 0)
                {
                    audioLevel = Math.Sqrt(audioLevel / samples.Length);
                    // dBに変換
                    audioLevel = LevelToDB(audioLevel);
                    if (!minLevel.HasValue || audioLevel < minLevel)
                    {
                        minLevel = audioLevel;
                    }
                    if (!maxLevel.HasValue || audioLevel > maxLevel)
                    {
                        maxLevel = audioLevel;
                    }
                }

                progressBar.title = $"測定中… ({i}% / RMS Min {minLevel:F3} dB / Max {maxLevel:F3} dB)";

                await UniTask.Delay((int)Math.Round(noiseMeasureDuration * 10, MidpointRounding.AwayFromZero), cancellationToken: _ct);
            }

            audioSource.Stop();
            Microphone.End(inputDevice);

            if (!minLevel.HasValue)
            {
                progressBar.title = "測定失敗";
                return null;
            }
            double avg = (DBToLevel(minLevel.Value) + DBToLevel(maxLevel.Value)) / 2;
            config.ActiveVoiceThreshold = avg;
            progressBar.title = $"測定完了 ({LevelToDB(avg):F3} dB / {avg:P5})";
            return config.ActiveVoiceThreshold;
        }

        private void OnDestroy()
        {
            if (audioSource != null && audioSource.isPlaying)
            {
                audioSource.Stop();
            }
            config.Save();
        }

        private static double LevelToDB(double level)
        {
            return 20 * Math.Log10(level);
        }

        private static double DBToLevel(double dB)
        {
            return Math.Pow(10, dB / 20);
        }
    }
}
