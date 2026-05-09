using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using PLC_Monitor.Models;

namespace PLC_Monitor.Services;

/// <summary>
/// 数据记录服务（后台定时采集 PLC 数据并存入数据库）
/// </summary>
public sealed class RecordingService : IDisposable
{
    private static readonly Lazy<RecordingService> _instance = new(() => new RecordingService());
    public static RecordingService Instance => _instance.Value;

    public event EventHandler<List<DataRecordingEntry>>? DataCaptured;
    public event EventHandler? Started;
    public event EventHandler? Stopped;

    private CancellationTokenSource? _cts;
    private Task? _runningTask;
    private readonly object _lock = new();

    /// <summary>是否正在记录</summary>
    public bool IsRunning { get; private set; }

    /// <summary>当前采集配置</summary>
    public List<MonitorItem> Items { get; private set; } = [];

    /// <summary>采集间隔（毫秒）</summary>
    public int IntervalMs { get; private set; } = 1000;

    public RecordingService() { }

    public void Start(List<MonitorItem> items, int intervalMs)
    {
        lock (_lock)
        {
            if (IsRunning) Stop();
            Items = items;
            IntervalMs = intervalMs;
            _cts = new CancellationTokenSource();
            _runningTask = Task.Run(() => RunLoop(_cts.Token));
            IsRunning = true;
        }
        Started?.Invoke(this, EventArgs.Empty);
    }

    public void Stop()
    {
        lock (_lock)
        {
            _cts?.Cancel();
            IsRunning = false;
        }
        Stopped?.Invoke(this, EventArgs.Empty);
    }

    private async Task RunLoop(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                var entries = new List<DataRecordingEntry>();
                var now = DateTime.Now;

                foreach (var item in Items)
                {
                    try
                    {
                        var val = Program.CommService.ReadValue(item.Addr, item.Type);
                        entries.Add(new DataRecordingEntry
                        {
                            VariableName = item.Name,
                            Address = item.Addr,
                            Value = val?.ToString() ?? "",
                            Unit = item.Unit,
                            RecordedAt = now
                        });
                    }
                    catch { /* 单点失败不影响其他 */ }
                }

                if (entries.Count > 0)
                {
                    Program.Database.InsertDataRecording(entries);
                    DataCaptured?.Invoke(this, entries);
                }

                await Task.Delay(IntervalMs, ct);
            }
            catch (TaskCanceledException) { break; }
            catch { await Task.Delay(1000, ct); }
        }
    }

    public void Dispose()
    {
        Stop();
        _cts?.Dispose();
    }
}
