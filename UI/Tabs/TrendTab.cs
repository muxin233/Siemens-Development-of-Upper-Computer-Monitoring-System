using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using PLC_Monitor.Models;
using PLC_Monitor.Services;
using ScottPlot;
using ScottPlot.WinForms;

// 解决 ScottPlot 命名空间冲突
using Label = System.Windows.Forms.Label;
using Font = System.Drawing.Font;
using FontStyle = System.Drawing.FontStyle;

namespace PLC_Monitor.UI.Tabs;

/// <summary>
/// 趋势曲线标签页（ScottPlot 实时图表 + 动态变量 + 超限报警 + 可调采样周期）
/// </summary>
public class TrendTab : UserControl
{
    private readonly FormsPlot _formsPlot;
    private readonly List<SeriesConfig> _series = new();
    private readonly FlowLayoutPanel _seriesPanel;
    private readonly FlowLayoutPanel _btnPanel;
    private readonly Panel _alarmPanel;
    private readonly Label _lblTitle;
    private readonly Label _lblAlarm;
    private readonly NumericUpDown _numWin;
    private readonly NumericUpDown _numInterval;
    private Button? _btnStart;   // 开始按钮引用（用于启用/禁用）
    private Button? _btnStop;    // 停止按钮引用（用于启用/禁用）

    private CancellationTokenSource? _cts;
    private Task? _runningTask;
    private List<MonitorItem> _monitorItems = [];
    private Func<IEnumerable<MonitorItem>>? _getModbusItems;   // TCP 变量回调
    private int _windowSeconds = 60;
    private int _intervalSeconds = 1;   // 采样周期（秒），默认1秒
    private double _chartStartTime;
    private readonly object _lock = new();

    // 系统提示音
    private static readonly SystemSound _alarmSound = SystemSounds.Exclamation;

    // 预定义颜色
    private static readonly System.Drawing.Color[] Palette =
    {
        System.Drawing.Color.FromArgb(46, 204, 113),
        System.Drawing.Color.FromArgb(52, 152, 219),
        System.Drawing.Color.FromArgb(230, 126, 34),
        System.Drawing.Color.FromArgb(155, 89, 182),
        System.Drawing.Color.FromArgb(26, 188, 156),
        System.Drawing.Color.FromArgb(241, 196, 15),
        System.Drawing.Color.FromArgb(231, 76, 60),
        System.Drawing.Color.FromArgb(52, 73, 94),
        System.Drawing.Color.FromArgb(192, 57, 43),
        System.Drawing.Color.FromArgb(22, 160, 133),
    };

    public TrendTab()
    {
        BackColor = System.Drawing.Color.FromArgb(237, 239, 244);

        // 标题
        _lblTitle = new Label
        {
            Name = "_lblTitle",
            Text = "趋势曲线",
            Font = new Font("微软雅黑", 13F, FontStyle.Bold),
            ForeColor = System.Drawing.Color.FromArgb(44, 62, 80),
            AutoSize = true
        };
        Controls.Add(_lblTitle);

        // 变量选择面板（动态行）
        _seriesPanel = new FlowLayoutPanel
        {
            Name = "_seriesPanel",
            FlowDirection = FlowDirection.LeftToRight,
            BackColor = System.Drawing.Color.Transparent,
            AutoScroll = true,
            WrapContents = true
        };
        Controls.Add(_seriesPanel);

        // 按钮行
        _btnPanel = new FlowLayoutPanel
        {
            Name = "_btnPanel",
            FlowDirection = FlowDirection.LeftToRight,
            BackColor = System.Drawing.Color.Transparent,
            AutoSize = true
        };

        var btnAddSeries = new Button
        {
            Text = "+ 添加变量",
            Size = new Size(100, 28),
            BackColor = System.Drawing.Color.FromArgb(52, 152, 219),
            ForeColor = System.Drawing.Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("微软雅黑", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnAddSeries.FlatAppearance.BorderSize = 0;
        btnAddSeries.Click += (_, _) => AddSeriesRow();

        _btnStart = new Button
        {
            Text = "▶ 开始",
            Size = new Size(90, 28),
            BackColor = System.Drawing.Color.FromArgb(46, 204, 113),
            ForeColor = System.Drawing.Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("微软雅黑", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        _btnStart.FlatAppearance.BorderSize = 0;
        _btnStart.Click += (_, _) => StartChart();

        _btnStop = new Button
        {
            Text = "■ 停止",
            Size = new Size(90, 28),
            BackColor = System.Drawing.Color.FromArgb(231, 76, 60),
            ForeColor = System.Drawing.Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("微软雅黑", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        _btnStop.FlatAppearance.BorderSize = 0;
        _btnStop.Click += (_, _) => StopChart();

        var btnClear = new Button
        {
            Text = "清空",
            Size = new Size(70, 28),
            BackColor = System.Drawing.Color.FromArgb(52, 73, 94),
            ForeColor = System.Drawing.Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("微软雅黑", 9F),
            Cursor = Cursors.Hand
        };
        btnClear.FlatAppearance.BorderSize = 0;
        btnClear.Click += (_, _) => ClearChart();

        // 窗口秒数
        var lblWin = new Label
        {
            Text = "窗口(s)：",
            Font = new Font("微软雅黑", 9F),
            AutoSize = true,
            Padding = new Padding(0, 4, 0, 0)
        };

        _numWin = new NumericUpDown
        {
            Minimum = 10,
            Maximum = 600,
            Value = 60,
            Size = new Size(60, 26),
            Font = new Font("微软雅黑", 9F),
            BorderStyle = BorderStyle.FixedSingle
        };
        _numWin.ValueChanged += (_, _) => _windowSeconds = (int)_numWin.Value;

        // 采样周期
        var lblInterval = new Label
        {
            Text = "采样(s)：",
            Font = new Font("微软雅黑", 9F),
            AutoSize = true,
            Padding = new Padding(0, 4, 0, 0)
        };

        _numInterval = new NumericUpDown
        {
            Minimum = 1,
            Maximum = 60,
            Value = 1,
            Size = new Size(55, 26),
            Font = new Font("微软雅黑", 9F),
            BorderStyle = BorderStyle.FixedSingle
        };
        _numInterval.ValueChanged += (_, _) => _intervalSeconds = (int)_numInterval.Value;

        _btnPanel.Controls.AddRange(new Control[]
        {
            btnAddSeries, _btnStart, _btnStop, btnClear,
            lblWin, _numWin,
            lblInterval, _numInterval
        });
        Controls.Add(_btnPanel);

        // 报警面板
        _alarmPanel = new Panel
        {
            Name = "_alarmPanel",
            BackColor = System.Drawing.Color.FromArgb(44, 62, 80),
            Visible = false
        };
        _lblAlarm = new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("微软雅黑", 9F, FontStyle.Bold),
            ForeColor = System.Drawing.Color.Red,
            Text = "",
            TextAlign = ContentAlignment.MiddleLeft
        };
        _alarmPanel.Controls.Add(_lblAlarm);
        Controls.Add(_alarmPanel);

        // ScottPlot 图表
        _formsPlot = new FormsPlot
        {
            Name = "_formsPlot"
        };
        // 启用鼠标交互：保留滚轮缩放、拖拽平移、双击自适应
        // 去掉右键菜单触发和 Benchmark 切换（用空委托代替 null，避免 ScottPlot 内部空引用）
        var actions = ScottPlot.Control.PlotActions.Standard();
        actions.ShowContextMenu = (_, _) => { };  // 右键不弹菜单
        actions.ToggleBenchmark = (_) => { };  // B 键不切换 Benchmark
        _formsPlot.Interaction.Enable(actions);
        // 清空右键菜单
        _formsPlot.Menu.Clear();
        // 设置中文字体（解决中文显示为方框的问题）
        SetChineseFont();
        _formsPlot.Plot.XLabel("时间 (s)");
        _formsPlot.Plot.YLabel("数值");
        _formsPlot.Plot.Title("实时趋势");
        _formsPlot.Refresh();
        Controls.Add(_formsPlot);

        Resize += OnResize;
        Load += OnLoad;

        LoadMonitorItems();
        Program.CommService.Connected += (_, _) => LoadMonitorItems();

        // 订阅配置变更事件：当主窗体保存新变量时自动刷新趋势曲线的变量列表
        Program.ConfigService.ConfigChanged += (_, _) => RefreshVariableList();

        // 当趋势曲线标签页变为可见时，刷新变量列表（同步主页添加的新变量）
        VisibleChanged += (_, _) =>
        {
            if (Visible) RefreshVariableList();
        };
    }

    private void OnLoad(object? sender, EventArgs e)
    {
        LayoutControls();
        // 初始化图表，设置默认轴范围
        InitializeChart();
        // 默认添加2行
        AddSeriesRow();
        AddSeriesRow();
    }

    /// <summary>
    /// 初始化图表，设置默认轴范围
    /// </summary>
    private void InitializeChart()
    {
        _formsPlot.Plot.Axes.SetLimitsX(0, _windowSeconds);
        _formsPlot.Plot.Axes.SetLimitsY(-100, 100);
        _formsPlot.Refresh();
    }

    private void OnResize(object? sender, EventArgs e)
    {
        LayoutControls();
    }

    private void LayoutControls()
    {
        if (Width <= 0 || Height <= 0) return;
        int margin = 12;
        int usableW = Width - margin * 2;

        int top = margin;

        // 标题
        _lblTitle.Location = new Point(margin, top);
        top += 32;

        // 变量选择面板
        _seriesPanel.Location = new Point(margin, top);
        _seriesPanel.Size = new Size(usableW, 60);
        top += 66;

        // 按钮行
        _btnPanel.Location = new Point(margin, top);
        _btnPanel.Size = new Size(usableW, 34);
        top += 40;

        // 报警面板
        _alarmPanel.Location = new Point(margin, top);
        _alarmPanel.Size = new Size(usableW, 28);
        top += 34;

        // ScottPlot 图表（填满剩余空间）
        _formsPlot.Location = new Point(margin, top);
        _formsPlot.Size = new Size(usableW, Height - top - margin);
    }

    private void LoadMonitorItems()
    {
        var items = Program.ConfigService.Config?.Monitors?.ToList() ?? new List<MonitorItem>();
        // 合并 TCP 变量（每次创建新列表，防止 AddRange 累积重复）
        if (_getModbusItems != null)
            items.AddRange(_getModbusItems());
        _monitorItems = items;
    }

    /// <summary>
    /// 设置 ModbusTCP 变量提供者回调（由 MainForm 调用）
    /// </summary>
    public void SetModbusMonitorItemsProvider(Func<IEnumerable<MonitorItem>> provider)
    {
        _getModbusItems = provider;
        LoadMonitorItems();
    }

    /// <summary>
    /// 刷新变量列表（重新从配置加载，并更新所有已创建的下拉框）
    /// </summary>
    public void RefreshVariableList()
    {
        LoadMonitorItems();

        // 更新所有已存在的系列行的下拉框
        foreach (var cfg in _series)
        {
            string? currentSelection = cfg.CmbVar.SelectedItem?.ToString();
            cfg.CmbVar.Items.Clear();
            var items = _monitorItems.Select(m => $"{m.Name} ({m.Addr})").ToArray();
            cfg.CmbVar.Items.AddRange(items);

            // 尝试恢复之前的选择
            if (currentSelection != null)
            {
                int idx = cfg.CmbVar.Items.IndexOf(currentSelection);
                if (idx >= 0)
                    cfg.CmbVar.SelectedIndex = idx;
                else if (cfg.CmbVar.Items.Count > 0)
                    cfg.CmbVar.SelectedIndex = 0;
            }
            else if (cfg.CmbVar.Items.Count > 0 && cfg.CmbVar.SelectedIndex < 0)
            {
                cfg.CmbVar.SelectedIndex = 0;
            }
        }
    }

    /// <summary>
    /// 动态添加一行变量选择（含报警设置）
    /// </summary>
    private void AddSeriesRow()
    {
        // 添加新行前刷新变量列表，确保下拉框包含最新的变量
        LoadMonitorItems();

        int idx = _series.Count;
        var color = Palette[idx % Palette.Length];

        var cfg = new SeriesConfig
        {
            Index = idx,
            Color = color,
            AlarmTriggered = false
        };

        // 颜色指示块
        var pnlColor = new Panel
        {
            Size = new Size(16, 16),
            BackColor = color,
            Margin = new Padding(0, 5, 2, 0)
        };

        // 变量下拉
        cfg.CmbVar = new ComboBox
        {
            Size = new Size(180, 26),
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("微软雅黑", 9F)
        };
        var items = _monitorItems.Select(m => $"{m.Name} ({m.Addr})").ToArray();
        cfg.CmbVar.Items.AddRange(items);
        if (cfg.CmbVar.Items.Count > idx) cfg.CmbVar.SelectedIndex = idx < cfg.CmbVar.Items.Count ? idx : 0;

        // 报警上限
        var lblHigh = new Label { Text = "上限:", AutoSize = true, Padding = new Padding(4, 5, 0, 0), Font = new Font("微软雅黑", 8.5F), ForeColor = System.Drawing.Color.FromArgb(231, 76, 60) };
        cfg.TxtHigh = new TextBox
        {
            Size = new Size(55, 24),
            Font = new Font("Consolas", 9F),
            BorderStyle = BorderStyle.FixedSingle,
            Text = ""
        };

        // 报警下限
        var lblLow = new Label { Text = "下限:", AutoSize = true, Padding = new Padding(4, 5, 0, 0), Font = new Font("微软雅黑", 8.5F), ForeColor = System.Drawing.Color.FromArgb(52, 152, 219) };
        cfg.TxtLow = new TextBox
        {
            Size = new Size(55, 24),
            Font = new Font("Consolas", 9F),
            BorderStyle = BorderStyle.FixedSingle,
            Text = ""
        };

        // 删除按钮
        var btnRemove = new Button
        {
            Text = "✕",
            Size = new Size(24, 24),
            BackColor = System.Drawing.Color.FromArgb(231, 76, 60),
            ForeColor = System.Drawing.Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("微软雅黑", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnRemove.FlatAppearance.BorderSize = 0;
        btnRemove.Click += (_, _) => RemoveSeriesRow(cfg);

        var row = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.LeftToRight,
            BackColor = System.Drawing.Color.Transparent,
            AutoSize = true,
            Tag = cfg
        };
        row.Controls.AddRange(new Control[] { pnlColor, cfg.CmbVar, lblHigh, cfg.TxtHigh, lblLow, cfg.TxtLow, btnRemove });

        _seriesPanel.Controls.Add(row);
        _series.Add(cfg);
    }

    private void RemoveSeriesRow(SeriesConfig cfg)
    {
        for (int i = _seriesPanel.Controls.Count - 1; i >= 0; i--)
        {
            if (_seriesPanel.Controls[i] is FlowLayoutPanel row && row.Tag == cfg)
            {
                _seriesPanel.Controls.RemoveAt(i);
                break;
            }
        }
        lock (_lock)
        {
            cfg.Xs.Clear();
            cfg.Ys.Clear();
        }
        _series.Remove(cfg);
    }

    private void StartChart()
    {
        if (!Program.CommService.IsConnected)
        {
            MessageBox.Show("请先连接PLC！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // 获取当前界面上选中的变量（实时从控件读取）
        var activeSeries = _series.Where(s => s.CmbVar.SelectedIndex >= 0 && s.CmbVar.Items.Count > 0).ToList();
        if (activeSeries.Count == 0)
        {
            MessageBox.Show("请先选择要监控的变量！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // 清空旧数据
        lock (_lock)
        {
            foreach (var s in activeSeries)
            {
                s.Xs.Clear();
                s.Ys.Clear();
            }
        }

        // 记录开始时刻（秒，统一基准）
        _chartStartTime = Environment.TickCount64 / 1000.0;

        // 初始化图表
        RefreshChart(activeSeries);

        // 禁用开始按钮、启用停止按钮
        if (_btnStart != null) _btnStart.Enabled = false;
        if (_btnStop  != null) _btnStop.Enabled = true;

        _cts = new CancellationTokenSource();
        _runningTask = Task.Run(() => ChartLoop(_cts.Token, activeSeries));
    }

    /// <summary>
    /// 后台采集循环：每隔 _intervalSeconds 秒读取一次 PLC 数据并更新图表
    /// </summary>
    private void ChartLoop(CancellationToken ct, List<SeriesConfig> activeSeries)
    {
        var alarmMessages = new List<string>();

        while (!ct.IsCancellationRequested)
        {
            try
            {
                // 当前时刻相对于开始的秒数（统一用 TickCount64 避免 DateTime.Ticks 精度问题）
                double elapsed = Environment.TickCount64 / 1000.0 - _chartStartTime;

                alarmMessages.Clear();

                foreach (var cfg in activeSeries)
                {
                    if (ct.IsCancellationRequested) break;

                    // 读取选中变量
                    string sel = "";
                    try { sel = (string?)cfg.CmbVar.Invoke(new Func<string>(() => cfg.CmbVar.SelectedItem?.ToString() ?? "")) ?? ""; }
                    catch { continue; }

                    if (string.IsNullOrEmpty(sel)) continue;

                    var item = _monitorItems.FirstOrDefault(m => $"{m.Name} ({m.Addr})" == sel);
                    if (item == null) continue;

                    try
                    {
                        var val = Program.CommService.ReadValue(item.Addr, item.Type);
                        if (val == null) continue;

                        double dval = Convert.ToDouble(val);

                        lock (_lock)
                        {
                            cfg.Xs.Add(elapsed);
                            cfg.Ys.Add(dval);

                            // 滑动窗口：只保留最近 _windowSeconds 秒内的数据
                            while (cfg.Xs.Count > 0 && elapsed - cfg.Xs[0] > _windowSeconds)
                            {
                                cfg.Xs.RemoveAt(0);
                                cfg.Ys.RemoveAt(0);
                            }
                        }

                        // 报警检测
                        double? alarmHigh = cfg.GetAlarmHigh();
                        double? alarmLow = cfg.GetAlarmLow();
                        bool wasAlarm = cfg.AlarmTriggered;
                        cfg.AlarmTriggered = false;

                        if (alarmHigh.HasValue && dval > alarmHigh.Value)
                        {
                            alarmMessages.Add($"⚠ {item.Name} = {dval:F2} 超上限({alarmHigh.Value:F2})");
                            cfg.AlarmTriggered = true;
                        }
                        if (alarmLow.HasValue && dval < alarmLow.Value)
                        {
                            alarmMessages.Add($"⚠ {item.Name} = {dval:F2} 低于下限({alarmLow.Value:F2})");
                            cfg.AlarmTriggered = true;
                        }

                        // 新触发报警时播放提示音
                        if (cfg.AlarmTriggered && !wasAlarm)
                        {
                            try { _alarmSound.Play(); } catch { }
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"ReadValue error for {item.Addr}: {ex.Message}");
                    }
                }

                // 更新报警面板
                try
                {
                    string alarmText = alarmMessages.Count > 0 ? string.Join("   |   ", alarmMessages) : "";
                    this.Invoke(() =>
                    {
                        _alarmPanel.Visible = alarmMessages.Count > 0;
                        _lblAlarm.Text = alarmText;
                    });
                }
                catch { }

                // 刷新图表
                RefreshChart(activeSeries);

                // 按用户设定的采样周期等待（精确到秒，使用 CancellationToken 支持立即取消）
                int waitMs = _intervalSeconds * 1000;
                const int stepMs = 100;
                int waited = 0;
                while (waited < waitMs && !ct.IsCancellationRequested)
                {
                    Thread.Sleep(stepMs);
                    waited += stepMs;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ChartLoop error: {ex.Message}");
                Thread.Sleep(500);
            }
        }

        // ChartLoop 退出后恢复按钮状态（停止→可重新启动）
        try
        {
            this.Invoke(() =>
            {
                if (_btnStart != null) _btnStart.Enabled = true;
                if (_btnStop != null) _btnStop.Enabled = false;
            });
        }
        catch { }
    }

    private void RefreshChart(List<SeriesConfig> activeSeries)
    {
        if (_formsPlot.IsDisposed) return;
        try
        {
            _formsPlot.Invoke(() =>
            {
                _formsPlot.Plot.Clear();

                double elapsed = Environment.TickCount64 / 1000.0 - _chartStartTime;

                foreach (var cfg in activeSeries)
                {
                    double[] xs, ys;
                    lock (_lock)
                    {
                        if (cfg.Xs.Count == 0) continue;
                        xs = cfg.Xs.ToArray();
                        ys = cfg.Ys.ToArray();
                    }

                    // ScottPlot 的 Scatter 最少需要1个点；为安全起见仍做长度判断
                    if (xs.Length == 1)
                    {
                        // 单个点时用两点重复绘制，避免不显示
                        xs = new[] { xs[0], xs[0] };
                        ys = new[] { ys[0], ys[0] };
                    }

                    var sp = _formsPlot.Plot.Add.Scatter(xs, ys);
                    var c = cfg.Color;
                    sp.Color = new ScottPlot.Color(c.R, c.G, c.B, c.A);
                    sp.LineWidth = 2;
                    sp.LegendText = cfg.CmbVar.SelectedItem?.ToString() ?? "";

                    // 绘制报警线
                    double? alarmHigh = cfg.GetAlarmHigh();
                    double? alarmLow = cfg.GetAlarmLow();

                    if (alarmHigh.HasValue)
                    {
                        var hl = _formsPlot.Plot.Add.HorizontalLine(alarmHigh.Value);
                        hl.Color = new ScottPlot.Color(231, 76, 60, 180);
                        hl.LineWidth = 1;
                        hl.LinePattern = ScottPlot.LinePattern.Dashed;
                        hl.Text = $"上限 {alarmHigh.Value:F2}";
                    }

                    if (alarmLow.HasValue)
                    {
                        var ll = _formsPlot.Plot.Add.HorizontalLine(alarmLow.Value);
                        ll.Color = new ScottPlot.Color(52, 152, 219, 180);
                        ll.LineWidth = 1;
                        ll.LinePattern = ScottPlot.LinePattern.Dashed;
                        ll.Text = $"下限 {alarmLow.Value:F2}";
                    }
                }

                // X 轴：显示最近 _windowSeconds 秒的滑动窗口
                double xRight = elapsed + 1;
                double xLeft = xRight - _windowSeconds - 1;
                _formsPlot.Plot.Axes.SetLimitsX(xLeft, xRight);

                // 自动调整 Y 轴
                double minY = double.MaxValue, maxY = double.MinValue;
                bool hasData = false;
                lock (_lock)
                {
                    foreach (var cfg in activeSeries)
                    {
                        if (cfg.Ys.Count == 0) continue;
                        hasData = true;
                        double mn = cfg.Ys.Min(), mx = cfg.Ys.Max();
                        if (mn < minY) minY = mn;
                        if (mx > maxY) maxY = mx;

                        // 将报警线纳入 Y 轴范围
                        double? h = cfg.GetAlarmHigh();
                        double? l = cfg.GetAlarmLow();
                        if (h.HasValue) { if (h.Value > maxY) maxY = h.Value; }
                        if (l.HasValue) { if (l.Value < minY) minY = l.Value; }
                    }
                }

                if (!hasData)
                {
                    minY = -100;
                    maxY = 100;
                }
                else if (Math.Abs(maxY - minY) < 1e-6)
                {
                    // 所有值相同时，上下各加5
                    minY -= 5;
                    maxY += 5;
                }
                else
                {
                    double margin = (maxY - minY) * 0.1;
                    if (margin < 1) margin = 1;
                    minY -= margin;
                    maxY += margin;
                }

                _formsPlot.Plot.Axes.SetLimitsY(minY, maxY);
                _formsPlot.Plot.ShowLegend();
                SetChineseFont();   // 每次刷新后重新应用中文字体
                _formsPlot.Refresh();
            });
        }
        catch { }
    }

    private void StopChart()
    {
        if (_cts == null) return;
        try { _cts.Cancel(); } catch { }
        // 不阻塞 UI 线程，让 ChartLoop 自行退出并通过 Invoke 重置状态
    }

    private void ClearChart()
    {
        lock (_lock)
        {
            foreach (var cfg in _series)
            {
                cfg.Xs.Clear();
                cfg.Ys.Clear();
            }
        }
        if (!_formsPlot.IsDisposed)
        {
            _formsPlot.Plot.Clear();
            InitializeChart();
        }
    }

    /// <summary>
    /// 设置中文字体，解决中文显示为方框的问题
    /// 使用 Plot.Font.Set 一次性设置所有组件（标题、轴标签、刻度、图例）的字体
    /// </summary>
    private void SetChineseFont()
    {
        try
        {
            _formsPlot.Plot.Font.Set("Microsoft YaHei");
        }
        catch { }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _cts?.Cancel();
            _cts?.Dispose();
        }
        base.Dispose(disposing);
    }

    /// <summary>
    /// 每条曲线的配置
    /// </summary>
    private class SeriesConfig
    {
        public int Index;
        public System.Drawing.Color Color;
        public List<double> Xs = [];
        public List<double> Ys = [];
        public ComboBox CmbVar = null!;
        public TextBox TxtHigh = null!;
        public TextBox TxtLow = null!;
        public bool AlarmTriggered;

        public double? GetAlarmHigh()
        {
            if (double.TryParse(TxtHigh?.Text, out double v)) return v;
            return null;
        }

        public double? GetAlarmLow()
        {
            if (double.TryParse(TxtLow?.Text, out double v)) return v;
            return null;
        }
    }
}
