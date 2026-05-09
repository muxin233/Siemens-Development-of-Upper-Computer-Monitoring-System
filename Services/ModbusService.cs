using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using NModbus;
using PLC_Monitor.Models;

using DateTime = System.DateTime;

namespace PLC_Monitor.Services
{
    /// <summary>
    /// Modbus TCP 通信服务
    /// 实现 ICommService，支持 Factory I/O 仿真
    ///
    /// 地址格式：
    ///   C{addr}  — Coil（读/写）
    ///   DI{addr} — Discrete Input（只读）
    ///   HR{addr} — Holding Register（读/写）
    ///   IR{addr} — Input Register（只读）
    /// </summary>
    public class ModbusService : ICommService
    {
        private TcpClient? _tcpClient;
        private IModbusMaster? _master;
        private readonly IModbusFactory _factory = new ModbusFactory();
        private byte _slaveId = 1;

        private bool _isConnected;
        private CancellationTokenSource? _monitorCts;
        private Task? _monitorTask;

        // ===== 事件 =====
        public event EventHandler? Connected;
        public event EventHandler? Disconnected;
        public event EventHandler<PlcDataReadEventArgs>? DataRead;
        public event EventHandler<PlcErrorEventArgs>? ErrorOccurred;
        public event EventHandler<PlcLogEventArgs>? LogRequested;

        // ===== 属性 =====
        public bool IsConnected => _isConnected;
        public bool IsMonitoring => _monitorCts != null && !_monitorCts.IsCancellationRequested;

        // ================================================================
        //  连接 / 断开
        // ================================================================
        public async Task ConnectAsync(ConnectionParams cp)
        {
            try
            {
                _slaveId = cp.SlaveId;
                _tcpClient = new TcpClient();
                await _tcpClient.ConnectAsync(cp.IP, cp.Port);
                _master = _factory.CreateMaster(_tcpClient);

                _isConnected = true;
                Connected?.Invoke(this, EventArgs.Empty);
                EmitLog("连接", $"成功连接到 Modbus TCP {cp.IP}:{cp.Port} (从站ID={_slaveId})", Color.LightGreen);
            }
            catch (Exception ex)
            {
                _isConnected = false;
                Disconnected?.Invoke(this, EventArgs.Empty);
                ErrorOccurred?.Invoke(this, new PlcErrorEventArgs { Message = ex.Message, Exception = ex });
                throw;
            }
        }

        public void Disconnect()
        {
            try
            {
                _master?.Dispose();
                _master = null;
                _tcpClient?.Close();
                _tcpClient?.Dispose();
                _tcpClient = null;
            }
            catch { }
            finally
            {
                _isConnected = false;
                Disconnected?.Invoke(this, EventArgs.Empty);
                EmitLog("断开", "已断开 Modbus TCP 连接", Color.Yellow);
            }
        }

        // ================================================================
        //  数据读取
        // ================================================================
        public object? ReadValue(string address, string typeStr)
        {
            if (_master == null) throw new Exception("Modbus TCP未连接");

            var parsed = ParseModbusAddress(address);
            return parsed.Type switch
            {
                ModbusAddressType.Coil => ReadCoil(parsed.Address),
                ModbusAddressType.DiscreteInput => ReadDiscreteInput(parsed.Address),
                ModbusAddressType.HoldingRegister => ReadHoldingRegister(parsed.Address, typeStr),
                ModbusAddressType.InputRegister => ReadInputRegister(parsed.Address, typeStr),
                _ => throw new FormatException($"不支持的Modbus地址类型：{address}")
            };
        }

        public Dictionary<string, object?> ReadMultiple(List<(string addr, string typeStr)> addresses)
        {
            var result = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
            foreach (var (addr, typeStr) in addresses)
            {
                try { result[addr] = ReadValue(addr, typeStr); }
                catch { result[addr] = null; }
            }
            return result;
        }

        // ================================================================
        //  数据写入
        // ================================================================
        public void WriteValue(string address, string typeStr, string value)
        {
            if (_master == null) throw new Exception("Modbus TCP未连接");

            var parsed = ParseModbusAddress(address);
            switch (parsed.Type)
            {
                case ModbusAddressType.Coil:
                    WriteCoil(parsed.Address, value == "1" || value.Equals("true", StringComparison.OrdinalIgnoreCase));
                    break;
                case ModbusAddressType.HoldingRegister:
                    WriteHoldingRegister(parsed.Address, typeStr, value);
                    break;
                default:
                    throw new Exception($"{address} 为只读区域，无法写入！");
            }
        }

        // ================================================================
        //  周期监控
        // ================================================================
        public void StartMonitor(int intervalMs, List<MonitorItem> items)
        {
            if (!_isConnected) throw new Exception("Modbus TCP未连接");

            StopMonitor();
            _monitorCts = new CancellationTokenSource();
            var token = _monitorCts.Token;

            _monitorTask = Task.Run(async () =>
            {
                while (!token.IsCancellationRequested)
                {
                    try
                    {
                        var values = ReadMultiple(
                            items
                                .Where(m => !string.IsNullOrEmpty(m.Addr))
                                .Select(m => (m.Addr, m.Type))
                                .ToList()
                        );
                        DataRead?.Invoke(this, new PlcDataReadEventArgs
                        {
                            Timestamp = DateTime.Now,
                            Values = values
                        });
                    }
                    catch (ObjectDisposedException) { break; }
                    catch (Exception ex)
                    {
                        ErrorOccurred?.Invoke(this, new PlcErrorEventArgs { Message = ex.Message, Exception = ex });
                    }
                    await Task.Delay(intervalMs, token);
                }
            }, token);
        }

        public void StopMonitor()
        {
            _monitorCts?.Cancel();
            _monitorCts = null;
            _monitorTask = null;
        }

        // ================================================================
        //  Modbus 地址解析
        // ================================================================
        private enum ModbusAddressType { Coil, DiscreteInput, HoldingRegister, InputRegister }

        private static (ModbusAddressType Type, ushort Address) ParseModbusAddress(string address)
        {
            string a = address.Trim().ToUpperInvariant();

            if (a.StartsWith("C") && a.Length > 1 && ushort.TryParse(a.Substring(1), out ushort coilAddr))
                return (ModbusAddressType.Coil, coilAddr);

            if (a.StartsWith("DI") && a.Length > 2 && ushort.TryParse(a.Substring(2), out ushort diAddr))
                return (ModbusAddressType.DiscreteInput, diAddr);

            if (a.StartsWith("HR") && a.Length > 2 && ushort.TryParse(a.Substring(2), out ushort hrAddr))
                return (ModbusAddressType.HoldingRegister, hrAddr);

            if (a.StartsWith("IR") && a.Length > 2 && ushort.TryParse(a.Substring(2), out ushort irAddr))
                return (ModbusAddressType.InputRegister, irAddr);

            throw new FormatException($"无法识别的Modbus地址格式：{address}\n" +
                "支持的格式：C{addr} Coil / DI{addr} DiscreteInput / HR{addr} HoldingRegister / IR{addr} InputRegister");
        }

        // ================================================================
        //  Modbus 读写底层实现
        // ================================================================
        private bool ReadCoil(ushort address)
        {
            bool[] result = _master!.ReadCoils(_slaveId, address, 1);
            return result[0];
        }

        private bool ReadDiscreteInput(ushort address)
        {
            bool[] result = _master!.ReadInputs(_slaveId, address, 1);
            return result[0];
        }

        private object? ReadHoldingRegister(ushort address, string typeStr)
        {
            if (typeStr.StartsWith("Float"))
            {
                ushort[] data = _master!.ReadHoldingRegisters(_slaveId, address, 2);
                return FloatFromUshortPair(data[0], data[1]);
            }
            if (typeStr.StartsWith("DWord") || typeStr.StartsWith("DInt") || typeStr.StartsWith("Int32"))
            {
                ushort[] data = _master!.ReadHoldingRegisters(_slaveId, address, 2);
                return DWordFromUshortPair(data[0], data[1], typeStr.StartsWith("DWord"));
            }

            ushort[] vals = _master!.ReadHoldingRegisters(_slaveId, address, 1);
            if (typeStr.StartsWith("Byte"))
                return (byte)vals[0];
            if (typeStr.StartsWith("Word"))
                return vals[0];
            if (typeStr.StartsWith("Int16"))
                return (short)vals[0];
            return vals[0];
        }

        private object? ReadInputRegister(ushort address, string typeStr)
        {
            if (typeStr.StartsWith("Float"))
            {
                ushort[] data = _master!.ReadInputRegisters(_slaveId, address, 2);
                return FloatFromUshortPair(data[0], data[1]);
            }
            if (typeStr.StartsWith("DWord") || typeStr.StartsWith("DInt") || typeStr.StartsWith("Int32"))
            {
                ushort[] data = _master!.ReadInputRegisters(_slaveId, address, 2);
                return DWordFromUshortPair(data[0], data[1], typeStr.StartsWith("DWord"));
            }

            ushort[] vals = _master!.ReadInputRegisters(_slaveId, address, 1);
            if (typeStr.StartsWith("Byte"))
                return (byte)vals[0];
            if (typeStr.StartsWith("Word"))
                return vals[0];
            if (typeStr.StartsWith("Int16"))
                return (short)vals[0];
            return vals[0];
        }

        private void WriteCoil(ushort address, bool value)
        {
            _master!.WriteSingleCoil(_slaveId, address, value);
            EmitLog("写入", $"Coil[{address}] <- {(value ? "1" : "0")}", Color.LightBlue);
        }

        private void WriteHoldingRegister(ushort address, string typeStr, string value)
        {
            if (typeStr.StartsWith("Float"))
            {
                float f = float.Parse(value);
                ushort[] regs = UshortPairFromFloat(f);
                _master!.WriteMultipleRegisters(_slaveId, address, regs);
                EmitLog("写入", $"HR[{address}] Float <- {f}", Color.LightBlue);
                return;
            }
            if (typeStr.StartsWith("DWord") || typeStr.StartsWith("DInt") || typeStr.StartsWith("Int32"))
            {
                ushort[] regs = UshortPairFromDWord(value, typeStr.StartsWith("DWord"));
                _master!.WriteMultipleRegisters(_slaveId, address, regs);
                EmitLog("写入", $"HR[{address}] {(typeStr.StartsWith("DWord") ? "DWord" : "DInt")} <- {value}", Color.LightBlue);
                return;
            }

            ushort regVal = typeStr.StartsWith("Byte") ? byte.Parse(value) :
                           typeStr.StartsWith("Int16") ? (ushort)short.Parse(value) :
                           ushort.Parse(value);
            _master!.WriteSingleRegister(_slaveId, address, regVal);
            EmitLog("写入", $"HR[{address}] <- {regVal}", Color.LightBlue);
        }

        // ================================================================
        //  类型转换辅助（Modbus 大端序：高位寄存器在前）
        // ================================================================
        private static float FloatFromUshortPair(ushort high, ushort low)
        {
            byte[] bytes = new byte[4];
            byte[] hb = BitConverter.GetBytes(high);
            byte[] lb = BitConverter.GetBytes(low);
            if (BitConverter.IsLittleEndian)
            {
                bytes[0] = hb[1]; bytes[1] = hb[0];
                bytes[2] = lb[1]; bytes[3] = lb[0];
            }
            else
            {
                bytes[0] = hb[0]; bytes[1] = hb[1];
                bytes[2] = lb[0]; bytes[3] = lb[1];
            }
            return BitConverter.ToSingle(bytes, 0);
        }

        private static ushort[] UshortPairFromFloat(float f)
        {
            byte[] bytes = BitConverter.GetBytes(f);
            ushort high, low;
            if (BitConverter.IsLittleEndian)
            {
                high = (ushort)((bytes[1] << 8) | bytes[0]);
                low = (ushort)((bytes[3] << 8) | bytes[2]);
            }
            else
            {
                high = (ushort)((bytes[0] << 8) | bytes[1]);
                low = (ushort)((bytes[2] << 8) | bytes[3]);
            }
            return new[] { high, low };
        }

        private static object DWordFromUshortPair(ushort high, ushort low, bool unsigned)
        {
            if (BitConverter.IsLittleEndian)
            {
                uint val = ((uint)high << 16) | low;
                return unsigned ? val : (int)val;
            }
            else
            {
                uint val = ((uint)low << 16) | high;
                return unsigned ? val : (int)val;
            }
        }

        private static ushort[] UshortPairFromDWord(string value, bool unsigned)
        {
            uint val = unsigned ? uint.Parse(value) : (uint)int.Parse(value);
            ushort high = (ushort)(val >> 16);
            ushort low = (ushort)(val & 0xFFFF);
            return new[] { high, low };
        }

        // ================================================================
        //  日志事件
        // ================================================================
        private void EmitLog(string tag, string message, Color color)
        {
            LogRequested?.Invoke(this, new PlcLogEventArgs { Tag = tag, Message = message, Color = color });
        }

        // ================================================================
        //  IDisposable
        // ================================================================
        public void Dispose()
        {
            StopMonitor();
            try { _master?.Dispose(); } catch { }
            try { _tcpClient?.Close(); } catch { }
            _master = null;
            _tcpClient = null;
            _isConnected = false;
        }
    }
}
