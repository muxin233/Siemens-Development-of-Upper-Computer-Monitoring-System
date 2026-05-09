using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using PLC_Monitor.Models;
using PLC_Monitor.Services;
using PLC_Monitor.UI.Dialogs;

namespace PLC_Monitor.UI.Tabs;

/// <summary>
/// 逻辑控制标签页（简化 ST 语法脚本 + 自动循环执行）
/// 设计器文件：LogicControlTab.Designer.cs（双击可可视化编辑）
/// </summary>
public partial class LogicControlTab : UserControl
{
    private Func<List<MonitorItem>>? _getItems;
    private Func<IEnumerable<MonitorItem>>? _getModbusItems;  // TCP 变量回调
    private ICommService? _modbusService;  // Modbus TCP 服务（由 MainForm 注入）
    private List<LogicRule> _rules = [];
    private CancellationTokenSource _cts = new();
    private readonly object _cycleLock = new();
    private bool _cycleRunning;
    private Task? _cycleTask;

    /// <summary>
    /// 设置监控变量提供器（由 MainForm 注入，避免 ParentForm 转型失败）
    /// </summary>
    public void SetMonitorItemsProvider(Func<List<MonitorItem>> provider)
        => _getItems = provider;

    /// <summary>
    /// 设置 ModbusTCP 变量提供者回调（由 MainForm 调用）
    /// </summary>
    public void SetModbusMonitorItemsProvider(Func<IEnumerable<MonitorItem>> provider)
        => _getModbusItems = provider;

    /// <summary>
    /// 设置 ModbusTCP 服务（由 MainForm 注入，供 STEngine 读写 TCP 变量）
    /// </summary>
    public void SetModbusService(ICommService service)
        => _modbusService = service;

    public LogicControlTab()
    {
        InitializeComponent();   // ← 设计器生成（LogicControlTab.Designer.cs）

        // 确保 DataGridView 列已定义（防止 Designer.cs 执行顺序异常）
        if (_dgvRules.Columns.Count == 0)
        {
            _dgvRules.Columns.AddRange(
                new DataGridViewTextBoxColumn { Name = "colRName",    HeaderText = "规则名称",  Width = 120 },
                new DataGridViewTextBoxColumn { Name = "colREnabled", HeaderText = "启用",      Width = 50 },
                new DataGridViewTextBoxColumn { Name = "colRCycle",   HeaderText = "周期(ms)",  Width = 80 },
                new DataGridViewTextBoxColumn { Name = "colRTime",    HeaderText = "最后执行",  Width = 130 },
                new DataGridViewTextBoxColumn { Name = "colRResult",  HeaderText = "结果",      Width = 50 },
                new DataGridViewTextBoxColumn { Name = "colRError",   HeaderText = "错误信息",  AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill }
            );
        }

        AttachEvents();
        LoadRules();
    }

    /// <summary>
    /// 挂接所有事件（不在 Designer.cs 中出现，方便维护）
    /// </summary>
    private void AttachEvents()
    {
        _dgvRules.CellFormatting += Dgv_CellFormatting;
        _dgvRules.SelectionChanged += (_, _) => UpdateToggleButton();

        _btnNew.Click += (_, _) => EditRule(null);
        _btnEdit.Click += (_, _) => { if (_dgvRules.SelectedRows.Count > 0) EditRule(_rules[_dgvRules.SelectedRows[0].Index]); };
        _btnDelete.Click += (_, _) => DeleteSelected();
        _btnToggle.Click += (_, _) => ToggleSelected();
        _btnRun.Click += (_, _) => RunSelected();
        _btnCycle.Click += (_, _) => ToggleCycle();
    }

    private void LoadRules()
    {
        _rules = Program.Database.GetLogicRules();
        _dgvRules.Rows.Clear();
        foreach (var r in _rules)
        {
            _dgvRules.Rows.Add(
                r.Name,
                r.IsEnabled ? "✔" : "✘",
                r.CycleMs,
                r.LastRunTime == default ? "-" : r.LastRunTime.ToString("yyyy-MM-dd HH:mm:ss"),
                r.LastResult.HasValue ? (r.LastResult.Value ? "✅" : "❌") : "-",
                r.LastError.Length > 40 ? r.LastError[..40] + "…" : r.LastError
            );
        }
        UpdateToggleButton();
    }

    private void Dgv_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.ColumnIndex == 3 && e.Value is string s && s != "-")
            e.CellStyle!.Alignment = DataGridViewContentAlignment.MiddleCenter;
    }

    private void UpdateToggleButton()
    {
        if (_dgvRules.SelectedRows.Count == 0) { _btnToggle.Enabled = false; return; }
        _btnToggle.Enabled = true;
        var rule = _rules[_dgvRules.SelectedRows[0].Index];
        _btnToggle.Text = rule.IsEnabled ? "☐ 禁用" : "☑ 启用";
        _btnToggle.BackColor = rule.IsEnabled
            ? Color.FromArgb(231, 76, 60)
            : Color.FromArgb(46, 204, 113);
    }

    private void EditRule(LogicRule? existing)
    {
        using var dlg = new LogicRuleDialog(existing);
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        var rule = dlg.Rule;
        if (existing == null)
        {
            var newId = Program.Database.CreateLogicRule(rule);
            if (newId == -1)
            {
                MessageBox.Show($"规则名称 [{rule.Name}] 已存在，请使用其他名称。",
                    "名称重复", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            rule.Id = newId;
            AppendLog($"✅ 已创建规则 [{rule.Name}]（Id={newId}）");
        }
        else
        {
            rule.Id = existing.Id;
            if (!Program.Database.UpdateLogicRule(rule))
            {
                MessageBox.Show($"规则名称 [{rule.Name}] 已存在，请使用其他名称。",
                    "名称重复", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            AppendLog($"✅ 已更新规则 [{rule.Name}]");
        }
        LoadRules();
    }

    private void DeleteSelected()
    {
        if (_dgvRules.SelectedRows.Count == 0) return;
        var rule = _rules[_dgvRules.SelectedRows[0].Index];
        if (MessageBox.Show($"确认删除规则 [{rule.Name}]？", "确认删除",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            return;
        Program.Database.DeleteLogicRule(rule.Id);
        AppendLog($"🗑 已删除规则 [{rule.Name}]");
        LoadRules();
    }

    private void ToggleSelected()
    {
        if (_dgvRules.SelectedRows.Count == 0) return;
        var rule = _rules[_dgvRules.SelectedRows[0].Index];
        rule.IsEnabled = !rule.IsEnabled;
        Program.Database.UpdateLogicRule(rule);   // 只改 IsEnabled，不会重名
        AppendLog($"{(rule.IsEnabled ? "☑ 已启用" : "☐ 已禁用")}规则 [{rule.Name}]");
        LoadRules();
    }

    private void RunSelected()
    {
        if (_dgvRules.SelectedRows.Count == 0)
        { MessageBox.Show("请先选择一条规则", "提示"); return; }

        var rule = _rules[_dgvRules.SelectedRows[0].Index];
        var monitorItems = GetMonitorItems();

        if (monitorItems.Count == 0)
        {
            MessageBox.Show("未找到监控变量，请在主页添加监控变量后再使用逻辑控制功能。",
                "无变量定义", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var engine = new STEngine(Program.CommService, monitorItems, _modbusService);
        var (success, error) = engine.Execute(rule.ScriptText);

        Program.Database.UpdateLogicRuleResult(rule.Id, success, success ? "" : error ?? "");
        AppendLog(success
            ? $"✅ [{rule.Name}] 执行成功  {DateTime.Now:HH:mm:ss}"
            : $"❌ [{rule.Name}] 执行失败：{error}");
        LoadRules();
        _txtScript.Text = rule.ScriptText;
    }

    private void ToggleCycle()
    {
        lock (_cycleLock)
        {
            if (_cycleRunning)
            {
                _cts.Cancel();
                _btnCycle.Enabled = false;
                AppendLog("⏹ 正在停止循环执行…");
            }
            else
            {
                _cts = new CancellationTokenSource();
                _cycleRunning = true;
                _btnCycle.Text = "⏹ 停止循环";
                _btnCycle.BackColor = Color.FromArgb(231, 76, 60);
                _btnCycle.Enabled = true;
                _lblStatus.Text = "循环执行中…";
                AppendLog("▶ 循环执行已启动");
                _cycleTask = Task.Run(() => CycleLoop(_cts.Token), _cts.Token);
            }
        }
    }

    private async Task CycleLoop(CancellationToken ct)
    {
        var lastRun = new Dictionary<long, DateTime>();

        try
        {
            while (!ct.IsCancellationRequested)
            {
                var rules = Program.Database.GetLogicRules().Where(r => r.IsEnabled).ToList();
                var monitorItems = GetMonitorItems();

                foreach (var rule in rules)
                {
                    if (ct.IsCancellationRequested) break;

                    var now = DateTime.Now;
                    var last = lastRun.TryGetValue(rule.Id, out var t) ? t : DateTime.MinValue;
                    if ((now - last).TotalMilliseconds < rule.CycleMs) continue;

                    lastRun[rule.Id] = now;
                    if (monitorItems.Count == 0) continue;

                    try
                    {
                        var engine = new STEngine(Program.CommService, monitorItems, _modbusService);
                        var (success, error) = engine.Execute(rule.ScriptText);
                        Program.Database.UpdateLogicRuleResult(rule.Id, success, success ? "" : error ?? "");
                        Invoke(() => LoadRules());
                    }
                    catch (Exception ex)
                    {
                        Program.Database.UpdateLogicRuleResult(rule.Id, false, ex.Message);
                        Invoke(() => LoadRules());
                    }
                }

                try { await Task.Delay(200, ct); }
                catch (OperationCanceledException) { break; }
            }
        }
        finally
        {
            _cycleRunning = false;
            Invoke(() =>
            {
                _btnCycle.Text = "🔄 启动循环";
                _btnCycle.BackColor = Color.FromArgb(41, 128, 185);
                _btnCycle.Enabled = true;
                _lblStatus.Text = "循环已停止";
            });
            AppendLog("⏹ 循环执行已停止");
        }
    }

    /// <summary>
    /// 优先用注入的委托获取变量，兼容旧 ParentForm 回退
    /// </summary>
    private List<MonitorItem> GetMonitorItems()
    {
        var items = new List<MonitorItem>();
        if (_getItems != null)
            items.AddRange(_getItems());
        if (_getModbusItems != null)
            items.AddRange(_getModbusItems());
        return items;
    }

    private void AppendLog(string msg)
    {
        if (IsDisposed) return;
        try
        {
            Invoke(() =>
            {
                _rtbLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {msg}\n");
                _lblStatus.Text = msg.Length > 60 ? msg[..60] + "…" : msg;
            });
        }
        catch { }
    }

    /// <summary>
    /// 释放循环相关资源（覆盖 Designer.cs 中的 Dispose 链）
    /// </summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _cts?.Cancel();
            try { _cts?.Dispose(); } catch { }
            // Task 可能还在运行，必须等待完成才能 Dispose
            try { _cycleTask?.Wait(TimeSpan.FromSeconds(3)); } catch { }
            try { _cycleTask?.Dispose(); } catch { }
        }
        base.Dispose(disposing);
    }

}
