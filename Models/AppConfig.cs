namespace PLC_Monitor.Models
{
    /// <summary>
    /// 应用配置
    /// </summary>
    public class AppConfig
    {
        // ===== S7 配置 =====
        public string CpuType { get; init; } = "S7-1200";
        public string IP { get; init; } = "192.168.0.1";
        public int Rack { get; init; } = 0;
        public int Slot { get; init; } = 1;

        // ===== 协议选择 =====
        public string Protocol { get; init; } = "S7";
        public int ModbusPort { get; init; } = 502;
        public byte ModbusSlaveId { get; init; } = 1;

        // ===== 监控项 =====
        public List<MonitorItem> Monitors { get; init; } = new();
    }
}
