using System;
using System.IO;
using System.Text.Json;
using PLC_Monitor.Models;

namespace PLC_Monitor.Services
{
    /// <summary>
    /// 配置服务 — 加载/保存应用配置
    /// </summary>
    public class ConfigService
    {
        private static readonly string ConfigDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "PLCMonitor"
        );

        private static readonly string ConfigFile = Path.Combine(ConfigDir, "config.json");

        public AppConfig Config { get; private set; } = new();

        /// <summary>
        /// 配置变更事件（保存后触发）
        /// </summary>
        public event EventHandler? ConfigChanged;

        public void Load()
        {
            if (!File.Exists(ConfigFile)) return;

            try
            {
                string json = File.ReadAllText(ConfigFile);
                var config = JsonSerializer.Deserialize<AppConfig>(json);
                if (config != null)
                    Config = config;
            }
            catch { /* 配置加载失败时使用默认值 */ }
        }

        public void Save()
        {
            try
            {
                Directory.CreateDirectory(ConfigDir);
                string json = JsonSerializer.Serialize(Config, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(ConfigFile, json);
                ConfigChanged?.Invoke(this, EventArgs.Empty);
            }
            catch { /* 保存失败静默处理 */ }
        }

        /// <summary>
        /// 保存包含监控项的完整配置
        /// </summary>
        public void SaveWithMonitors(string cpuType, string ip, int rack, int slot,
            string protocol, int modbusPort, byte modbusSlaveId,
            List<MonitorItem> monitors)
        {
            Config = new AppConfig
            {
                CpuType = cpuType,
                IP = ip,
                Rack = rack,
                Slot = slot,
                Protocol = protocol,
                ModbusPort = modbusPort,
                ModbusSlaveId = modbusSlaveId,
                Monitors = monitors
            };
            Save();
        }

        public static string GetConfigDir() => ConfigDir;
    }
}
