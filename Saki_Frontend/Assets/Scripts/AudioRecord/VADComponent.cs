#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using Config;
using Interfaces;
using Mochineko.VoiceActivityDetection;
using UniRx;
using Unity.Logging;
using UnityEngine;
using UnityEngine.Serialization;

namespace AudioRecord
{
    /// <summary>
    /// VAD処理を行うコンポーネント
    /// </summary>
    public class VadComponent : MonoBehaviour, IWaveStreamReceiver, IAudioRecordSubject
    {
        /// <summary>
        /// 設定Object
        /// </summary>
        [SerializeField] private ConfigScriptableObject? config;

        /// <summary>
        /// 音声を再生するためのAudioSource
        /// </summary>
        [SerializeField] private AudioSource? audioSource;

        /// <summary>
        /// VADに使用するマイク入力デバイス名
        /// </summary>
        private string? _inputDevice;

        /// <summary>
        /// UnityMicrophoneのラッパー
        /// </summary>
        private UnityMicrophoneProxy? _proxy;

        /// <summary>
        /// VAD処理を行う本体のインスタンス
        /// </summary>
        private IVoiceActivityDetector? _vad;

        /// <summary>
        /// VoiceSourceのインスタンス
        /// </summary>
        private IVoiceSource? _source;

        /// <summary>
        /// バックエンドとの通信を行うBackendConnectorのインスタンス
        /// </summary>
        private BackendConnector? _backendConnector;

        /// <summary>
        /// アクティブと判断するしきい値 (RMS)
        /// </summary>
        private double _activeVolumeThreshold = 0.01f;

        /// <summary>
        /// アクティブの場合にゲージをチャージする割合
        /// </summary>
        private double _activeChargeRate = 2;

        /// <summary>
        /// チャージ時間の最大値
        /// </summary>
        private double _maxChargeTimeSeconds = 2;

        /// <summary>
        /// 有効と判断される最小の秒数
        /// </summary>
        private double _minCumulatedTimeSeconds = 0.3;

        /// <summary>
        /// 有効と判断される最大の秒数
        /// </summary>
        private double _maxCumulatedTimeSeconds = 10;

        /// <summary>
        /// エージェントが話している間はVADをブロックするかどうか
        /// </summary>
        private bool _blockVadDuringAgentSpeaking = true;

        /// <summary>
        /// VAD後の音声を受け渡すためのSubject
        /// </summary>
        public Subject<Stream> AudioRecordSubject { get; set; } = new();

        private void Start()
        {
            // AudioSourceが設定されていない場合は例外を投げる
            if (audioSource == null)
            {
                throw new NullReferenceException(nameof(audioSource));
            }

            if (config != null)
            {
                _activeVolumeThreshold = config.ActiveVoiceThreshold;
                _activeChargeRate = config.ActiveChargeRate;
                _maxChargeTimeSeconds = config.MaxChargeTime;
                _minCumulatedTimeSeconds = config.MinCumulatedTime;
                _maxCumulatedTimeSeconds = config.MaxCumulatedTime;
                _blockVadDuringAgentSpeaking = config.BlockVadDuringAgentSpeaking;
            }

            // マイクデバイスがない場合はエラーを出して終了
            if (Microphone.devices.Length == 0)
            {
                Log.Error("[VAD.Samples] No microphone device found.");
                return;
            }

            // デバイスが設定されていない場合はデフォルトの入力デバイスを使用
            if (string.IsNullOrEmpty(_inputDevice))
            {
                _inputDevice = Microphone.devices[0];
            }

            // UnityMicrophoneのラッパーを作成する
            _proxy = new UnityMicrophoneProxy(_inputDevice);

            // 音声データを取得するためのIVoiceSourceを作成する
            _source = new UnityMicrophoneSource(_proxy);

            // 音声データをバッファリングするWaveVoiceBufferを作成する
            WaveVoiceBuffer buffer = new WaveVoiceBuffer(
                this,
                samplingRate: _source.SamplingRate,
                channels: _source.Channels
            );

            // VAD処理を行うCumulativeVoiceActivityDetectorを作成する
            _vad = new CumulativeVoiceActivityDetector(
                _source,
                buffer,
                // アクティブと判断する音量の閾値(Root Mean Square)
                activeVolumeThreshold: (float)_activeVolumeThreshold,
                // アクティブの場合にゲージをチャージする割合
                activeChargeTimeRate: (float)_activeChargeRate,
                // チャージ時間の最大値
                maxChargeTimeSeconds: (float)_maxChargeTimeSeconds,
                // 有効とみなす最小の時間
                minCumulatedTimeSeconds: (float)_minCumulatedTimeSeconds,
                // 有効とみなす最大の時間
                maxCumulatedTimeSeconds: (float)_maxCumulatedTimeSeconds
            );

            // VADのアクティブ状態を監視する
            _vad
                .VoiceIsActive
                .Subscribe(VoiceActiveHandler)
                .AddTo(this);

            // 会話中はVADを無効にする
            ConversationController.IsPlayingSubject.Subscribe(b =>
            {
                if (!_blockVadDuringAgentSpeaking) return;
                Log.Info("[VAD] SetDetectorActive: {0}", !b);
                _vad.SetDetectorActive(!b);
            });

        }

        private static void VoiceActiveHandler(bool active)
        {
            Log.Debug("[VAD] IsActive: {0}", active);
        }

        private void OnDestroy()
        {
            // オブジェクトが破棄される際にリソースを解放する
            _vad?.Dispose();
            _proxy?.Dispose();
        }

        // IWaveStreamReceiverの実装
        void IWaveStreamReceiver.OnReceive(Stream stream)
        {
            Log.Debug($"Stream Length: {stream.Length}");
            if (stream == null || stream.Length == 46) // 無音ファイルのサイズが46bytesなので、この場合に処理をスキップする
            {
                Log.Info("[VAD] Ignored");
                return;
            }
            AudioRecordSubject.OnNext(stream);
        }

        private void Update()
        {
            // VAD処理を更新する
            _vad?.Update();
        }
    }
}