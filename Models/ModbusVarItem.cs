namespace PLC_Monitor.Models;

/// <summary>
/// Modbus TCP 变量条目（用于持久化保存）
/// </summary>
public class ModbusVarItem
{
    public string Name { get; set; } = "";
    public string Address { get; set; } = "";
    public string DataType { get; set; } = "Int16";
    public string Description { get; set; } = "";
}
