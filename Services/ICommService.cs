using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using S7.Net;

namespace PLC_Monitor.Services
{
    /// <summary>
    /// 统一通信服务接口（兼容 S7 和 Modbus TCP）
    /// UI 层只依赖此接口，不直接引用具体实现
    /// </summary>
    public interface ICommService : IDisposable
    {
        // ===== 属性 =====
        bool IsConnected { get; }
        bool IsMonitoring { get; }

        // ===== 连接 / 断开 =====
        Task ConnectAsync(ConnectionParams cp);
        void Disconnect();

        // ===== 数据读取 =====
        object? ReadValue(string address, string typeStr);
        Dictionary<string, object?> ReadMultiple(List<(string addr, string typeStr)> addresses);

        // ===== 数据写入 =====
        void WriteValue(string address, string typeStr, string value);

        // ===== 周期监控 =====
        void StartMonitor(int intervalMs, List<Models.MonitorItem> items);
        void StopMonitor();

        // ===== 事件 =====
        event EventHandler? Connected;
        event EventHandler? Disconnected;
        event EventHandler<PlcDataReadEventArgs>? DataRead;
        event EventHandler<PlcErrorEventArgs>? ErrorOccurred;
        event EventHandler<PlcLogEventArgs>? LogRequested;
    }

    /// <summary>
    /// 连接参数（统一 S7 和 Modbus TCP）
    /// </summary>
    public class ConnectionParams
    {
        // ----- 通用 -----
        public string Protocol { get; set; } = "S7"; // "S7" 或 "ModbusTcp"
        public string IP { get; set; } = "192.168.0.1";
        public int Port { get; set; } = 502;
        public byte SlaveId { get; set; } = 1;

        // ----- S7 专用 -----
        public CpuType CpuType { get; set; } = CpuType.S71200;
        public short Rack { get; set; } = 0;
        public short Slot { get; set; } = 1;
    }
}
