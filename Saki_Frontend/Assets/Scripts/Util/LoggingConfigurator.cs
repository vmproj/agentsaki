#nullable enable
using System;
using Config;
using Newtonsoft.Json;
using Unity.Logging;
using Unity.Logging.Sinks;
using UnityEngine;
using Logger = Unity.Logging.Logger;

namespace Util
{
    public class LoggingConfigurator : MonoBehaviour
    {
        [SerializeField] private ConfigScriptableObject? config;
        
        private void Awake()
        {
            string persistentDataPath = Application.persistentDataPath;
            
            Log.Logger = new Logger(new LoggerConfig()
                .MinimumLevel.Debug()
                .OutputTemplate("{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
                .WriteTo.UnityEditorConsole()
                .WriteTo.File($"{persistentDataPath}/Logs/{DateTime.Now:yyyyMMdd_hhmmss}.txt")
                .WriteTo.JsonFile($"{persistentDataPath}/Logs/json/{DateTime.Now:yyyyMMdd_hhmmss}.json")
            );
            
            if (config == null) throw new ArgumentNullException(nameof(config), "Config is not set");
            
            Log.Info("LoggingConfigurator initialized");
            
            Log.Info(JsonConvert.SerializeObject(config, Formatting.Indented));
            
        }
        
    }
}