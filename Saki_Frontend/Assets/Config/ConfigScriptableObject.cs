using System;
using System.Collections.Generic;
using Unity.Logging;
using UnityEngine;
using UnityEngine.Serialization;

namespace Config
{
    [CreateAssetMenu, Serializable]
    public class ConfigScriptableObject : ScriptableObject
    {
        private string _configFilePath;

        private void OnEnable()
        {
            _configFilePath = System.IO.Path.Combine(Application.persistentDataPath, "config.json");
            Load();
        }
        
        [SerializeField] private string inputDevice;
        [SerializeField] private InputSystem inputSystem = InputSystem.Vad;
        [SerializeField] private double activeVoiceThreshold = 0.01;
        [SerializeField] private double activeChargeRate = 2;
        [SerializeField] private double maxChargeTime = 2;
        [SerializeField] private double minCumulatedTime = 0.3;
        [SerializeField] private double maxCumulatedTime = 10;
        [SerializeField] private bool blockVadDuringAgentSpeaking = true;
        [SerializeField] private string backend = "http://localhost:8000";
        [SerializeField] private int multiTurnHistory = 10;
        [SerializeField] private bool showTurns = false;
        [SerializeField] private double emotionTransitionTime = 2;

        public string InputDevice
        {
            get => inputDevice;
            set => inputDevice = value;
        }

        public InputSystem InputSystem
        {
            get => inputSystem;
            set => inputSystem = value;
        }

        public double ActiveVoiceThreshold
        {
            get => activeVoiceThreshold;
            set => activeVoiceThreshold = value;
        }

        public double ActiveChargeRate
        {
            get => activeChargeRate;
            set => activeChargeRate = value;
        }

        public double MaxChargeTime
        {
            get => maxChargeTime;
            set => maxChargeTime = value;
        }

        public double MinCumulatedTime
        {
            get => minCumulatedTime;
            set => minCumulatedTime = value;
        }

        public double MaxCumulatedTime
        {
            get => maxCumulatedTime;
            set => maxCumulatedTime = value;
        }
        
        public bool BlockVadDuringAgentSpeaking
        {
            get => blockVadDuringAgentSpeaking;
            set => blockVadDuringAgentSpeaking = value;
        }

        public string Backend
        {
            get => backend;
            set => backend = value;
        }

        public int MultiTurnHistory
        {
            get => multiTurnHistory;
            set => multiTurnHistory = value;
        }
        public bool ShowTurns { get => showTurns; set => showTurns = value; }
        
        public double EmotionTransitionTime
        {
            get => emotionTransitionTime;
            set => emotionTransitionTime = value;
        }

        public void Save()
        {
            string json = JsonUtility.ToJson(this, true);
            System.IO.File.WriteAllText(_configFilePath, json);
        }

        public void Load()
        {
            if (!System.IO.File.Exists(_configFilePath))
            {
                Log.Info("config.json was not found. Create new one.");
                Save();
                return;
            }
            string json = System.IO.File.ReadAllText(_configFilePath);
            JsonUtility.FromJsonOverwrite(json, this);
        }
    }

    public enum InputSystem
    {
        ButtonPress,
        Vad
    }
}