namespace PLC_Monitor.Models;

/// <summary>
/// 数据记录条目
/// </summary>
public class DataRecordingEntry
{
    public long Id { get; set; }
    public string VariableName { get; set; } = "";
    public string Address { get; set; } = "";
    public string Value { get; set; } = "";
    public string Unit { get; set; } = "";
    public DateTime RecordedAt { get; set; } = DateTime.Now;
}

/// <summary>
/// 数据记录快照（一次采集的所有变量值）
/// </summary>
public class DataSnapshot
{
    public long Id { get; set; }
    public DateTime CapturedAt { get; set; } = DateTime.Now;
    public List<DataRecordingEntry> Entries { get; set; } = [];
}
