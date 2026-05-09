namespace PLC_Monitor.Models
{
    /// <summary>
    /// 监控变量条目
    /// </summary>
    public class MonitorItem
    {
        public string Name { get; init; } = "";
        public string Addr { get; init; } = "";
        public string Type { get; init; } = "Int16";
        public string Category { get; init; } = "默认";
        public string Unit { get; init; } = "";
        public string Desc { get; init; } = "";

        /// <summary>报警上限（null 表示不检测）</summary>
        public double? AlarmHigh { get; init; }

        /// <summary>报警下限（null 表示不检测）</summary>
        public double? AlarmLow { get; init; }
    }
}
