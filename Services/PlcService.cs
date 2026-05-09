using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using S7.Net;
using S7.Net.Types;
using PLC_Monitor.Models;

using DateTime = System.DateTime;

namespace PLC_Monitor.Services
{
    /// <summary>
    /// PLC 通信服务 — 封装所有 S7.Net 通信逻辑
    /// 事件驱动：Connected / Disconnected / DataRead / ErrorOccurred / LogRequested
    /// </summary>
    public class PlcService : ICommService
    {
        // ===== PLC 对象 =====
        private Plc? _plc;
        private bool _isConnected;
        private CpuType _selectedCpuType = CpuType.S71200;
        private readonly object _plcLock = new();

        // ===== 周期监控 =====
        private CancellationTokenSource? _monitorCts;
        private Task? _monitorTask;
        private int _monitorIntervalMs = 1000;
        private List<MonitorItem> _monitorItems = new();

        // ===== I 点强制写入 =====
        private readonly List<ForceEntry> _forceList = new();
        private CancellationTokenSource? _forceCts;
        private Task? _forceTask;

        // ===== 事件 =====
        public event EventHandler? Connected;
        public event EventHandler? Disconnected;
        public event EventHandler<PlcDataReadEventArgs>? DataRead;
        public event EventHandler<PlcErrorEventArgs>? ErrorOccurred;
        public event EventHandler<PlcLogEventArgs>? LogRequested;

        // ===== 公共属性 =====
        public bool IsConnected => _isConnected;
        public IReadOnlyList<ForceEntry> ForceList => _forceList.AsReadOnly();
        public bool IsMonitoring => _monitorCts != null && !_monitorCts.IsCancellationRequested;

        // ================================================================
        //  连接 / 断开
        // ================================================================
        public async Task ConnectAsync(ConnectionParams cp)
        {
            await ConnectAsync(cp.CpuType, cp.IP, cp.Rack, cp.Slot);
        }

        public async Task ConnectAsync(CpuType cpuType, string ip, short rack, short slot)
        {
            _selectedCpuType = cpuType;

            try
            {
                _plc = new Plc(cpuType, ip, rack, slot);
                _plc.Open();

                _isConnected = true;
                Connected?.Invoke(this, EventArgs.Empty);
                EmitLog("连接", $"成功连接到 {CpuTypeToString(cpuType)} @ {ip}", Color.LightGreen);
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
            // 释放所有强制
            if (_forceList.Count > 0)
            {
                int count = _forceList.Count;
                _forceList.Clear();
                StopForceTask();
                EmitLog("强制", $"断开连接，已自动释放 {count} 项强制", Color.Yellow);
            }

            try { _plc?.Close(); } catch { }
            finally
            {
                _plc = null;
                _isConnected = false;
                Disconnected?.Invoke(this, EventArgs.Empty);
            }
        }

        public static string CpuTypeToString(CpuType ct) => ct switch
        {
            CpuType.S71200 => "S7-1200",
            CpuType.S71500 => "S7-1500",
            CpuType.S7300 => "S7-300",
            CpuType.S7400 => "S7-400",
            _ => ct.ToString()
        };

        public static CpuType StringToCpuType(string s) => s switch
        {
            "S7-1500" => CpuType.S71500,
            "S7-300" => CpuType.S7300,
            "S7-400" => CpuType.S7400,
            _ => CpuType.S71200
        };

        // ================================================================
        //  数据读取
        // ================================================================
        public object? ReadValue(string address, string typeStr)
        {
            if (_plc == null) throw new Exception("PLC未连接");

            VarType vt = TypeStrToVarType(typeStr);
            var p = ParseAddress(address);

            // 位读取
            if (p.VarType == VarType.Bit || vt == VarType.Bit)
            {
                int byteAddr = p.StartByte / 8;
                int bitNum = p.StartByte % 8;
                byte[] bytes = _plc.ReadBytes(p.DataType, p.DB, byteAddr, 1);
                return (bytes[0] & (1 << bitNum)) != 0;
            }

            // 非位类型：根据 typeStr 判断字节数和转换方式
            int byteCount = typeStr switch
            {
                var t when t.StartsWith("Byte") => 1,
                var t when t.StartsWith("Word") => 2,
                var t when t.StartsWith("Int16") => 2,
                var t when t.StartsWith("DWord") => 4,
                var t when t.StartsWith("DInt") => 4,
                var t when t.StartsWith("Int32") => 4,
                var t when t.StartsWith("Float") => 4,
                _ => 2
            };

            byte[] data = _plc.ReadBytes(p.DataType, p.DB, p.StartByte, byteCount);

            // 根据 typeStr 判断如何转换（Word/DWord 为无符号类型）
            return typeStr switch
            {
                var t when t.StartsWith("Byte") => data[0],
                var t when t.StartsWith("Word") => (ushort)S7.Net.Types.Int.FromByteArray(data),
                var t when t.StartsWith("Int16") => S7.Net.Types.Int.FromByteArray(data),
                var t when t.StartsWith("DWord") => (uint)S7.Net.Types.DInt.FromByteArray(data),
                var t when t.StartsWith("DInt") => S7.Net.Types.DInt.FromByteArray(data),
                var t when t.StartsWith("Int32") => S7.Net.Types.DInt.FromByteArray(data),
                var t when t.StartsWith("Float") => S7.Net.Types.Real.FromByteArray(data),
                _ => S7.Net.Types.Int.FromByteArray(data)
            };
        }

        /// <summary>
        /// 批量读取多个地址，返回 地址→值 字典
        /// </summary>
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
        // 接口实现：3参数版（调用现有的4参数重载）
        public void WriteValue(string address, string typeStr, string value)
            => WriteValue(address, typeStr, value, false);

        public void WriteValue(string address, string typeStr, string value, bool forceMode = false)
        {
            if (_plc == null) throw new Exception("PLC未连接");

            VarType vt = TypeStrToVarType(typeStr);
            var p = ParseAddress(address);

            // I 区写入检查
            if (p.IsReadOnly)
            {
                if (!forceMode)
                    throw new Exception($"{p.AreaName} 为只读区域，无法写入！\nI区（输入）由外部硬件信号驱动，不能通过通信修改。\n\n如需强制写入I区，请勾选【强制I点】开关。");

                EmitLog("强制", $"⚠ 强制写入{p.AreaName}：{address} <- {value}（持续强制中）", Color.OrangeRed);
                WriteRawValue(p, vt, typeStr, value);

                // 添加到强制列表
                bool exists = _forceList.Any(fe => fe.Address.Equals(address, StringComparison.OrdinalIgnoreCase));
                if (!exists)
                {
                    _forceList.Add(new ForceEntry { Address = address, TypeStr = typeStr, Value = value });
                    EmitLog("强制", $"已添加强制项：{address}（共 {_forceList.Count} 项）", Color.Orange);
                }
                StartForceTask();
                return;
            }

            // Q 区写入警告
            if (p.DataType == DataType.Output)
                EmitLog("警告", $"写入{p.AreaName}：PLC程序可能在下一个扫描周期覆盖写入的值", Color.Yellow);

            WriteRawValue(p, vt, typeStr, value);
        }

        /// <summary>
        /// 底层写入：位用读-改-写，非位用 WriteBytes
        /// </summary>
        private void WriteRawValue(ParsedAddress p, VarType vt, string typeStr, string value)
        {
            if (vt == VarType.Bit)
            {
                bool bitVal = value == "1" || value.Equals("true", StringComparison.OrdinalIgnoreCase);
                int byteAddr = p.StartByte / 8;
                int bitNum = p.StartByte % 8;

                byte[] currentBytes = _plc!.ReadBytes(p.DataType, p.DB, byteAddr, 1);
                byte currentByte = currentBytes[0];

                if (bitVal)
                    currentByte = (byte)(currentByte | (1 << bitNum));
                else
                    currentByte = (byte)(currentByte & ~(1 << bitNum));

                _plc.WriteBytes(p.DataType, p.DB, byteAddr, new byte[] { currentByte });
                EmitLog("写入", $"位写入：字节{byteAddr}的bit{bitNum} <- {(bitVal ? "1" : "0")}", Color.LightBlue);
                return;
            }

            // 根据 typeStr 判断无符号/有符号
            byte[] writeData = typeStr switch
            {
                var t when t.StartsWith("Float") => S7.Net.Types.Real.ToByteArray(float.Parse(value)),
                var t when t.StartsWith("Byte") => new byte[] { byte.Parse(value) },
                var t when t.StartsWith("Word") => S7.Net.Types.Int.ToByteArray((short)ushort.Parse(value)),
                var t when t.StartsWith("Int16") => S7.Net.Types.Int.ToByteArray(short.Parse(value)),
                var t when t.StartsWith("DWord") => S7.Net.Types.DInt.ToByteArray((int)uint.Parse(value)),
                var t when t.StartsWith("DInt") => S7.Net.Types.DInt.ToByteArray(int.Parse(value)),
                var t when t.StartsWith("Int32") => S7.Net.Types.DInt.ToByteArray(int.Parse(value)),
                _ => S7.Net.Types.Int.ToByteArray(short.Parse(value))
            };

            _plc!.WriteBytes(p.DataType, p.DB, p.StartByte, writeData);
        }

        // ================================================================
        //  周期监控
        // ================================================================
        public void StartMonitor(int intervalMs, List<MonitorItem> items)
        {
            if (!_isConnected) throw new Exception("PLC未连接");

            StopMonitor();
            _monitorIntervalMs = intervalMs;
            _monitorItems = items;
            _monitorCts = new CancellationTokenSource();
            var token = _monitorCts.Token;

            _monitorTask = Task.Run(async () =>
            {
                while (!token.IsCancellationRequested)
                {
                    try
                    {
                        var values = ReadMultiple(
                            _monitorItems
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
                    await Task.Delay(_monitorIntervalMs, token);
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
        //  I 点强制写入
        // ================================================================
        public void AddForceEntry(string address, string typeStr, string value)
        {
            bool exists = _forceList.Any(fe => fe.Address.Equals(address, StringComparison.OrdinalIgnoreCase));
            if (!exists)
                _forceList.Add(new ForceEntry { Address = address, TypeStr = typeStr, Value = value });
            StartForceTask();
        }

        public void ClearForceEntries()
        {
            _forceList.Clear();
            StopForceTask();
        }

        public void StartForceTask()
        {
            if (_forceTask != null && !_forceTask.IsCompleted) return;

            _forceCts = new CancellationTokenSource();
            var token = _forceCts.Token;

            _forceTask = Task.Run(async () =>
            {
                while (!token.IsCancellationRequested && _forceList.Count > 0)
                {
                    try
                    {
                        if (_plc != null && _isConnected)
                        {
                            foreach (var fe in _forceList.ToArray())
                            {
                                try
                                {
                                    VarType vt = TypeStrToVarType(fe.TypeStr);
                                    var p = ParseAddress(fe.Address);
                                    WriteRawValue(p, vt, fe.TypeStr, fe.Value);
                                }
                                catch { }
                            }
                        }
                    }
                    catch { }
                    await Task.Delay(50, token);
                }
            }, token);
        }

        public void StopForceTask()
        {
            _forceCts?.Cancel();
            _forceCts = null;
            _forceTask = null;
        }

        // ================================================================
        //  地址解析
        // ================================================================
        public static ParsedAddress ParseAddress(string address)
        {
            string a = address.Trim().ToUpperInvariant();

            // ---------- I 区（Input / Eingang）— 只读 ----------
            if (a.StartsWith("I") || a.StartsWith("E"))
            {
                if (a.StartsWith("E") && a.Length > 1 && char.IsDigit(a[1]))
                    return ParseIqmAddress(a.Substring(1), DataType.Input, "I区(输入)", true);
                if (a.StartsWith("I") && a.Length > 1 && (char.IsDigit(a[1]) || a[1] == '.'))
                    return ParseIqmAddress(a.Substring(1), DataType.Input, "I区(输入)", true);
                if (a == "I" || a == "E")
                    return new ParsedAddress { DataType = DataType.Input, DB = 0, StartByte = 0, VarType = VarType.Word, AreaName = "I区(输入)", IsReadOnly = true };
            }

            // ---------- Q 区（Output / Ausgang）----------
            if (a.StartsWith("Q") || a.StartsWith("A"))
            {
                if (a.StartsWith("A") && a.Length > 1 && char.IsDigit(a[1]))
                    return ParseIqmAddress(a.Substring(1), DataType.Output, "Q区(输出)", false);
                if (a.StartsWith("Q") && a.Length > 1 && (char.IsDigit(a[1]) || a[1] == '.'))
                    return ParseIqmAddress(a.Substring(1), DataType.Output, "Q区(输出)", false);
                if (a == "Q" || a == "A")
                    return new ParsedAddress { DataType = DataType.Output, DB = 0, StartByte = 0, VarType = VarType.Word, AreaName = "Q区(输出)", IsReadOnly = false };
            }

            // ---------- M 区（Memory）----------
            if (a.StartsWith("M") && (a.Length == 1 || char.IsDigit(a[1]) || a[1] == '.'))
                return ParseIqmAddress(a.Substring(1), DataType.Memory, "M区(内存)", false);

            // ---------- DB 区（DataBlock）----------
            if (a.StartsWith("DB"))
            {
                int dot1 = a.IndexOf('.');
                if (dot1 < 0) throw new FormatException($"DB地址格式错误，需要点号分隔：{address}");
                int dbNum = int.Parse(a.Substring(2, dot1 - 2));
                string rest = a.Substring(dot1 + 1);

                if (rest.StartsWith("DBX"))
                {
                    string numPart = rest.Substring(3);
                    int dot2 = numPart.IndexOf('.');
                    if (dot2 >= 0)
                    {
                        int byteOff = int.Parse(numPart.Substring(0, dot2));
                        int bitOff = int.Parse(numPart.Substring(dot2 + 1));
                        return new ParsedAddress { DataType = DataType.DataBlock, DB = dbNum, StartByte = byteOff * 8 + bitOff, VarType = VarType.Bit, AreaName = $"DB{dbNum}", IsReadOnly = false };
                    }
                }
                if (rest.StartsWith("DBW"))
                    return new ParsedAddress { DataType = DataType.DataBlock, DB = dbNum, StartByte = int.Parse(rest.Substring(3)), VarType = VarType.Word, AreaName = $"DB{dbNum}", IsReadOnly = false };
                if (rest.StartsWith("DBD"))
                    return new ParsedAddress { DataType = DataType.DataBlock, DB = dbNum, StartByte = int.Parse(rest.Substring(3)), VarType = VarType.DWord, AreaName = $"DB{dbNum}", IsReadOnly = false };
                if (rest.StartsWith("DBB"))
                    return new ParsedAddress { DataType = DataType.DataBlock, DB = dbNum, StartByte = int.Parse(rest.Substring(3)), VarType = VarType.Byte, AreaName = $"DB{dbNum}", IsReadOnly = false };
                if (int.TryParse(rest, out int offset))
                    return new ParsedAddress { DataType = DataType.DataBlock, DB = dbNum, StartByte = offset, VarType = VarType.Word, AreaName = $"DB{dbNum}", IsReadOnly = false };
            }

            throw new FormatException($"无法识别的地址格式：{address}\n支持的格式：DB1.DBW0, DB1.DBD0, DB1.DBX0.0, M0.0, MW0, MB0, MD0, I0.0, IW0, Q0.0, QW0 等");
        }

        private static ParsedAddress ParseIqmAddress(string rest, DataType dataType, string areaName, bool isReadOnly)
        {
            int byteOff, bitOff = 0;
            int dot = rest.IndexOf('.');

            if (dot >= 0)
            {
                byteOff = int.Parse(rest.Substring(0, dot));
                bitOff = int.Parse(rest.Substring(dot + 1));
                return new ParsedAddress
                {
                    DataType = dataType,
                    DB = 0,
                    StartByte = byteOff * 8 + bitOff,
                    VarType = VarType.Bit,
                    AreaName = areaName,
                    IsReadOnly = isReadOnly
                };
            }

            if (rest.Length >= 2)
            {
                char suffix = char.ToUpper(rest[0]);
                string numPart = rest.Substring(1);
                if (int.TryParse(numPart, out int offset))
                {
                    return suffix switch
                    {
                        'B' => new ParsedAddress { DataType = dataType, DB = 0, StartByte = offset, VarType = VarType.Byte, AreaName = areaName, IsReadOnly = isReadOnly },
                        'W' => new ParsedAddress { DataType = dataType, DB = 0, StartByte = offset, VarType = VarType.Word, AreaName = areaName, IsReadOnly = isReadOnly },
                        'D' => new ParsedAddress { DataType = dataType, DB = 0, StartByte = offset, VarType = VarType.DWord, AreaName = areaName, IsReadOnly = isReadOnly },
                        _ => new ParsedAddress { DataType = dataType, DB = 0, StartByte = int.Parse(rest), VarType = VarType.Word, AreaName = areaName, IsReadOnly = isReadOnly }
                    };
                }
            }

            return new ParsedAddress
            {
                DataType = dataType,
                DB = 0,
                StartByte = int.Parse(rest),
                VarType = VarType.Word,
                AreaName = areaName,
                IsReadOnly = isReadOnly
            };
        }

        /// <summary>
        /// 类型字符串转 VarType
        /// </summary>
        public static VarType TypeStrToVarType(string typeStr)
        {
            if (typeStr.StartsWith("Float")) return VarType.Real;
            if (typeStr.StartsWith("Bool")) return VarType.Bit;
            if (typeStr.StartsWith("Byte")) return VarType.Byte;
            if (typeStr.StartsWith("DWord") || typeStr.StartsWith("DInt") || typeStr.StartsWith("Int32")) return VarType.DWord;
            return VarType.Word;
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
            StopForceTask();
            try { _plc?.Close(); } catch { }
            _plc = null;
            _isConnected = false;
        }
    }

    // ===== 事件参数类 =====
    public class PlcDataReadEventArgs : EventArgs
    {
        public DateTime Timestamp { get; init; }
        public Dictionary<string, object?> Values { get; init; } = new();
    }

    public class PlcErrorEventArgs : EventArgs
    {
        public string Message { get; init; } = "";
        public Exception? Exception { get; init; }
    }

    public class PlcLogEventArgs : EventArgs
    {
        public string Tag { get; init; } = "";
        public string Message { get; init; } = "";
        public Color Color { get; init; } = Color.White;
    }
}
