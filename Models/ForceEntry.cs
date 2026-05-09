namespace PLC_Monitor.Models
{
    /// <summary>
    /// I 点强制写入条目
    /// </summary>
    public class ForceEntry
    {
        public string Address { get; init; } = "";
        public string TypeStr { get; init; } = "Bool (位)";
        public string Value { get; init; } = "";
    }
}
