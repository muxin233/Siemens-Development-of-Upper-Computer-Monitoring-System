using S7.Net;
using S7.Net.Types;

namespace PLC_Monitor.Models
{
    /// <summary>
    /// PLC 地址解析结果
    /// 支持 I/Q/M/DB 全区域地址
    /// S7 协议位地址：startByte = byteOffset * 8 + bitOffset（仅 Bit 类型）
    /// 字/字节/双字地址：startByte = byteOffset（直接字节偏移）
    /// </summary>
    public class ParsedAddress
    {
        public DataType DataType { get; init; }
        public int DB { get; init; }
        public int StartByte { get; init; }   // Bit类型=byteOffset*8+bitOffset, 其他=byteOffset
        public VarType VarType { get; init; }
        public string AreaName { get; init; } = "";  // 用于日志提示
        public bool IsReadOnly { get; init; }        // I区为只读
    }
}
