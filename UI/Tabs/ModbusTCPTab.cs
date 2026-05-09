using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;
using PLC_Monitor.Models;
using PLC_Monitor.Services;
using PLC_Monitor.UI.Dialogs;

namespace PLC_Monitor.UI.Tabs;

/// <summary>
/// Modbus TCP 独立连接页面
/// 支持引导步骤、变量列表、仿 PLC 界面的独立读写区域
/// </summary>
public partial class ModbusTCPTab : UserControl
{
    private readonly ModbusService _modbus;
    private int _varCounter = 1;
    private string _selectedType = "Int16";
    private readonly string _saveFilePath;
    private Button? btnAddrHelp;
    private Button? btnMonitor;  // 实时监控按钮
    private readonly System.Windows.Forms.Timer _monitorTimer = new();
    private readonly Dictionary<int, string> _lastTcpValues = new();
    private readonly Dictionary<int, (Color orig, int remain)> _flashRows = new();

    /// <summary>TCP 变量列表变化时通知其他标签页（如趋势曲线）刷新</summary>
    public event EventHandler? TcpVariablesChanged;

    /// <summary>供 LogicControl 等模块获取 ModbusService 实例以读写 TCP 变量</summary>
    public ModbusService ModbusService => _modbus;

    public ModbusTCPTab()
    {
        _saveFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "PLC_Monitor", "modbus_vars.json");

        // ⚠️ 必须先设置 colType.Items，再调用 InitializeComponent
        // 否则 Designer 里创建的列如果有旧行数据，带 Items 的 combo 列会验证失败
        InitializeComponent();
        _modbus = new ModbusService();

        // 初始化 DataGridView（下拉项等必须在 LoadVars 之前）
        InitDataGridView();

        // 加载已保存的变量列表
        LoadVars();

        // 事件订阅
        _modbus.Connected += (_, _) => this.Invoke(() => OnConnected());
        _modbus.Disconnected += (_, _) => this.Invoke(() => OnDisconnected());
        _modbus.ErrorOccurred += (_, e) => this.Invoke(() => OnError(e));
        _modbus.LogRequested += (_, e) => this.Invoke(() => OnLog(e));

        // 初始化步骤指示
        UpdateStepIndicator(1);

        // 初始提示
        txtReadResult.Text = "连接后可读取";
        txtWriteStatus.Text = "请先连接设备";

        // 写入地址和读取地址同步
        txtReadAddr.TextChanged += TxtAddr_TextChanged;
        txtWriteAddr.Text = "HR0";
        txtReadAddr.Text = "HR0";
        cmbReadType.SelectedIndex = 0;
        cmbWriteType.SelectedIndex = 0;

        // 地址格式说明按钮（加在连接面板最右边）
        btnAddrHelp = new Button
        {
            Text = "📌 地址说明",
            Location = new Point(870, 20),
            Size = new Size(110, 30),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(52, 152, 219),
            ForeColor = Color.White,
            Font = new Font("微软雅黑", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand,
            TabIndex = 10
        };
        btnAddrHelp.FlatAppearance.BorderSize = 0;
        btnAddrHelp.MouseEnter += Btn_MouseEnter;
        btnAddrHelp.MouseLeave += Btn_MouseLeave;
        btnAddrHelp.Click += BtnAddrHelp_Click;
        pnlConnection.Controls.Add(btnAddrHelp);

        // 扫描周期调节（毫秒）
        var lblScanInterval = new Label
        {
            Text = "扫描:",
            Location = new Point(572, 346),
            Size = new Size(40, 20),
            ForeColor = Color.FromArgb(100, 100, 100),
            Font = new Font("微软雅黑", 9F),
            TextAlign = ContentAlignment.MiddleRight
        };
        var numScanInterval = new NumericUpDown
        {
            Location = new Point(614, 344),
            Size = new Size(60, 25),
            Minimum = 100,
            Maximum = 10000,
            Value = 500,
            Increment = 100,
            DecimalPlaces = 0,
            Font = new Font("微软雅黑", 9F),
            TabIndex = 13
        };
        numScanInterval.ValueChanged += (_, _) =>
        {
            _monitorTimer.Interval = (int)numScanInterval.Value;
        };
        var lblMs = new Label
        {
            Text = "ms",
            Location = new Point(676, 346),
            Size = new Size(25, 20),
            ForeColor = Color.FromArgb(100, 100, 100),
            Font = new Font("微软雅黑", 9F),
            TextAlign = ContentAlignment.MiddleLeft
        };
        pnlVarList.Controls.AddRange(new Control[] { lblScanInterval, numScanInterval, lblMs });

        // 实时监控按钮（放在导出按钮后面，x=364+80+12=456）
        btnMonitor = new Button
        {
            Text = "▶ 开始监控",
            Location = new Point(456, 342),
            Size = new Size(110, 32),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(255, 180, 180, 180),  // Alpha=255 完全不透明
            ForeColor = Color.White,
            Font = new Font("微软雅黑", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand,
            TabIndex = 12,
            Enabled = false
        };
        btnMonitor.FlatAppearance.BorderSize = 0;
        btnMonitor.Click += (_, _) =>
        {
            if (!_modbus.IsConnected) return;
            _monitorTimer.Enabled = !_monitorTimer.Enabled;
            btnMonitor.Text = _monitorTimer.Enabled ? "⏹ 停止监控" : "▶ 开始监控";
            btnMonitor.BackColor = _monitorTimer.Enabled
                ? Color.FromArgb(255, 46, 204, 113)  // Alpha=255 完全不透明
                : Color.FromArgb(255, 180, 180, 180);
            if (_monitorTimer.Enabled)
            {
                _lastTcpValues.Clear();
                _flashRows.Clear();
            }
        };
        btnMonitor.MouseEnter += Btn_MouseEnter;
        btnMonitor.MouseLeave += Btn_MouseLeave;
        pnlVarList.Controls.Add(btnMonitor);

        // 初始化实时监控定时器（默认500ms）
        _monitorTimer.Interval = 500;
        _monitorTimer.Tick += MonitorTimer_Tick;
    }

    private void InitDataGridView()
    {
        colType.Items.Clear();
        colType.Items.AddRange(new[] { "Int16", "Float", "Bool", "UInt16", "UInt32" });
        colType.ValueType = typeof(string);
        dgvVars.Rows.Clear();
    }

    // ================================================================
    //  连接 / 断开
    // ================================================================
    private void BtnAddrHelp_Click(object? sender, EventArgs e)
    {
        MessageBox.Show(
            "Modbus TCP 地址格式说明\n\n" +
            "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
            "HR  = 保持寄存器（Read/Write，可读写）\n" +
            "      示例：HR0、HR1、HR100\n" +
            "      支持：Int16、UInt16（Word）、Float、UInt32\n\n" +
            "C   = 线圈（Read/Write，Bool 类型）\n" +
            "      示例：C0、C1、C100\n" +
            "      支持：Bool\n\n" +
            "DI  = 离散输入（Read Only，只读）\n" +
            "      示例：DI0、DI1\n" +
            "      支持：Bool\n\n" +
            "IR  = 输入寄存器（Read Only，只读）\n" +
            "      示例：IR0、IR1\n" +
            "      支持：Int16、UInt16（Word）\n" +
            "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
            "【数据类型详解】\n\n" +
            "Int16  ：有符号16位整数，范围 -32768~32767\n" +
            "UInt16 / Word：有符号16位整数，范围 0~65535\n" +
            "UInt32 ：32位无符号整数，占用 2 个连续寄存器（HR0+HR1）\n\n" +
            "Float  ：32位单精度浮点数，占用 2 个连续寄存器（HR0+HR1）\n" +
            "         例如 Float 类型地址写 HR0，实际占用 HR0 和 HR1\n" +
            "         数据格式：标准 Modbus Float（AB CD，高位在前）\n" +
            "         范围：约 ±1.18E-38 ~ ±3.4E38，精度约 7 位有效数字\n\n" +
            "Bool   ：位（Bit），对应 C/DI 地址\n" +
            "         示例：C0.0（线圈0的第0位）、DI1.7（离散输入1的第7位）",
            "📌 地址格式说明",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private void BtnConnect_Click(object? sender, EventArgs e)
    {
        if (!System.Net.IPAddress.TryParse(txtIP.Text.Trim(), out _))
        {
            MessageBox.Show("请输入有效的 IP 地址！", "输入错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        btnConnect.Enabled = false;
        lblStatusText.Text = "连接中...";
        lblStatusText.ForeColor = Color.FromArgb(230, 126, 34);
        txtReadResult.Text = "连接中...";
        txtReadResult.ForeColor = Color.FromArgb(230, 126, 34);
        txtWriteStatus.Text = "连接中...";

        var cp = new ConnectionParams
        {
            Protocol = "ModbusTcp",
            IP = txtIP.Text.Trim(),
            Port = (int)numPort.Value,
            SlaveId = (byte)numSlaveId.Value
        };

        Task.Run(async () =>
        {
            try
            {
                await _modbus.ConnectAsync(cp);
            }
            catch (Exception ex)
            {
                this.Invoke(() =>
                {
                    SetUI(false);
                    txtReadResult.Text = "连接失败";
                    txtReadResult.ForeColor = Color.FromArgb(231, 76, 60);
                    txtWriteStatus.Text = "连接失败";
                    MessageBox.Show($"连接失败：\n{ex.Message}", "连接错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                });
            }
        });
    }

    private void BtnDisconnect_Click(object? sender, EventArgs e)
    {
        _modbus.StopMonitor();
        _modbus.Disconnect();
        OnDisconnected();
    }

    // ================================================================
    //  步骤指示器
    // ================================================================
    private void UpdateStepIndicator(int currentStep)
    {
        Color activeColor = Color.FromArgb(52, 152, 219);
        Color doneColor = Color.FromArgb(46, 204, 113);
        Color inactiveColor = Color.FromArgb(189, 195, 199);
        Color doneArrow = Color.FromArgb(46, 204, 113);
        Color inactiveArrow = Color.FromArgb(200, 200, 200);

        if (currentStep >= 1)
        {
            pnlStep1.BackColor = currentStep == 1 ? activeColor : doneColor;
            lblStep1Num.Text = currentStep > 1 ? "✓" : "①";
        }
        if (currentStep >= 2)
        {
            pnlStep2.BackColor = currentStep == 2 ? activeColor : doneColor;
            lblStep2Num.Text = currentStep > 2 ? "✓" : "②";
            lblArrow1.Text = "✓";
            lblArrow1.ForeColor = doneArrow;
        }
        if (currentStep >= 3)
        {
            pnlStep3.BackColor = currentStep == 3 ? activeColor : doneColor;
            lblStep3Num.Text = "③";
            lblArrow2.Text = "✓";
            lblArrow2.ForeColor = doneArrow;
        }

        if (currentStep < 1) pnlStep1.BackColor = inactiveColor;
        if (currentStep < 2) { pnlStep2.BackColor = inactiveColor; lblStep1Num.Text = "①"; }
        if (currentStep < 3) { pnlStep3.BackColor = inactiveColor; lblArrow1.Text = "→"; lblArrow1.ForeColor = inactiveArrow; }
    }

    // ================================================================
    //  变量列表管理
    // ================================================================
    private void BtnAddVar_Click(object? sender, EventArgs e)
    {
        if (!_modbus.IsConnected)
        {
            MessageBox.Show("请先连接 Modbus TCP 设备！", "未连接", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string name = $"变量{_varCounter++}";
        string addr = txtWriteAddr.Text.Trim();
        if (string.IsNullOrEmpty(addr)) addr = "HR0";
        string type = cmbWriteType.SelectedItem?.ToString() ?? "Int16";

        int rowIdx = dgvVars.Rows.Add(name, addr, type, "", GetRWLabel(addr), "");
        dgvVars.ClearSelection();
        dgvVars.Rows[rowIdx].Selected = true;
        dgvVars.FirstDisplayedScrollingRowIndex = rowIdx;

        SaveVars();   // ← 持久化
        TcpVariablesChanged?.Invoke(this, EventArgs.Empty);  // 通知趋势曲线刷新

        // 自动读取
        ReadSingleVar(rowIdx);

        UpdateStepIndicator(3);
        grpWrite.Text = $"✏️ 写入数据 — 已选中「{name}」";
    }

    private void BtnDelVar_Click(object? sender, EventArgs e)
    {
        if (dgvVars.SelectedRows.Count == 0)
        {
            MessageBox.Show("请先选中要删除的变量行！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        dgvVars.Rows.RemoveAt(dgvVars.SelectedRows[0].Index);
        SaveVars();   // ← 持久化
        TcpVariablesChanged?.Invoke(this, EventArgs.Empty);  // 通知趋势曲线刷新
        grpWrite.Text = "✏️ 写入数据";
    }

    private void BtnClearAll_Click(object? sender, EventArgs e)
    {
        if (dgvVars.Rows.Count == 0) return;
        var r = MessageBox.Show($"确定清空全部 {dgvVars.Rows.Count} 个变量？", "确认",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (r == DialogResult.Yes)
        {
            dgvVars.Rows.Clear();
            _varCounter = 1;
            SaveVars();   // ← 持久化
            TcpVariablesChanged?.Invoke(this, EventArgs.Empty);  // 通知趋势曲线刷新
            grpWrite.Text = "✏️ 写入数据";
        }
    }

    private void DgvVars_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        FillRWFromRow(e.RowIndex);
    }

    private void DgvVars_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvVars.SelectedRows.Count > 0)
            FillRWFromRow(dgvVars.SelectedRows[0].Index);
    }

    private void DgvVars_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.ColumnIndex == 1)
        {
            string addr = dgvVars.Rows[e.RowIndex].Cells["colAddr"].Value?.ToString() ?? "";
            dgvVars.Rows[e.RowIndex].Cells["colRW"].Value = GetRWLabel(addr);
        }
        SaveVars();   // ← 持久化（地址/类型/名称/描述被修改时保存）
    }

    private void DgvVars_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        // 只响应 colValue 列（索引3）的双击
        if (e.RowIndex < 0 || e.ColumnIndex != 3) return;
        var row = dgvVars.Rows[e.RowIndex];
        string addr = row.Cells["colAddr"].Value?.ToString() ?? "";
        string type = row.Cells["colType"].Value?.ToString() ?? "Int16";
        string rw = row.Cells["colRW"].Value?.ToString() ?? "";

        if (rw == "只读")
        {
            MessageBox.Show($"「{addr}」为只读区域，无法直接修改！", "只读", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string currentVal = row.Cells["colValue"].Value?.ToString() ?? "";
        var input = new InputBox($"修改「{addr}」的值", "请输入新值：", currentVal);
        if (input.ShowDialog() != DialogResult.OK || string.IsNullOrWhiteSpace(input.Result)) return;

        try
        {
            _modbus.WriteValue(addr, type, input.Result.Trim());
            object? val = _modbus.ReadValue(addr, type);
            string display = val != null ? val.ToString()! : "(null)";
            row.Cells["colValue"].Value = display;
            row.Cells["colValue"].Style.ForeColor = Color.FromArgb(39, 174, 96);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"写入失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ================================================================
    //  保存 / 导出
    // ================================================================
    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (dgvVars.Rows.Count == 0)
        {
            MessageBox.Show("变量列表为空，无需保存！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var sfd = new SaveFileDialog
        {
            Filter = "CSV 文件 (*.csv)|*.csv",
            FileName = $"ModbusTCP_变量_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
        };
        if (sfd.ShowDialog() != DialogResult.OK) return;

        try
        {
            var sb = new StringBuilder();
            sb.AppendLine("变量名,地址,数据类型,当前值,读写,描述");
            foreach (DataGridViewRow row in dgvVars.Rows)
            {
                string name = row.Cells["colName"].Value?.ToString() ?? "";
                string addr = row.Cells["colAddr"].Value?.ToString() ?? "";
                string type = row.Cells["colType"].Value?.ToString() ?? "";
                string val = row.Cells["colValue"].Value?.ToString() ?? "";
                string rw = row.Cells["colRW"].Value?.ToString() ?? "";
                string desc = row.Cells["colDesc"].Value?.ToString() ?? "";
                sb.AppendLine($"\"{name}\",\"{addr}\",\"{type}\",\"{val}\",\"{rw}\",\"{desc}\"");
            }

            File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
            MessageBox.Show($"已保存 {dgvVars.RowCount} 个变量到：\n{sfd.FileName}", "保存成功",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"保存失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnExport_Click(object? sender, EventArgs e)
    {
        if (dgvVars.Rows.Count == 0)
        {
            MessageBox.Show("变量列表为空，无需导出！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var filePath = ExcelHelper.ShowSaveExcelDialog($"ModbusTCP_变量_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
        if (filePath == null) return;

        try
        {
            ExcelHelper.ExportModbusVars(dgvVars, filePath);
            MessageBox.Show($"已导出 {dgvVars.RowCount} 个变量到：\n{filePath}", "导出成功",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"导出失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>将选中行的地址/类型填充到读写区域</summary>
    private void FillRWFromRow(int rowIndex)
    {
        if (rowIndex < 0 || rowIndex >= dgvVars.Rows.Count) return;
        var row = dgvVars.Rows[rowIndex];
        string addr = row.Cells["colAddr"].Value?.ToString() ?? "";
        string type = row.Cells["colType"].Value?.ToString() ?? "Int16";
        string name = row.Cells["colName"].Value?.ToString() ?? "";

        txtWriteAddr.Text = addr;
        txtReadAddr.Text = addr;

        // 同步类型
        int idx = cmbReadType.Items.IndexOf(type);
        if (idx >= 0) cmbReadType.SelectedIndex = idx;
        idx = cmbWriteType.Items.IndexOf(type);
        if (idx >= 0) cmbWriteType.SelectedIndex = idx;

        grpWrite.Text = $"✏️ 写入数据 — 「{name}」";
    }

    private static string GetRWLabel(string address)
    {
        string a = address.Trim().ToUpperInvariant();
        if (a.StartsWith("HR")) return "读/写";
        if (a.StartsWith("C")) return "读/写";
        if (a.StartsWith("DI")) return "只读";
        if (a.StartsWith("IR")) return "只读";
        return "?";
    }

    // ================================================================
    //  快速示例
    // ================================================================
    private void BtnEx_Click(object? sender, EventArgs e)
    {
        if (sender is not Button btn) return;
        string? tag = btn.Tag?.ToString();

        switch (tag)
        {
            case "read":
                txtReadAddr.Text = "HR0";
                txtWriteAddr.Text = "HR0";
                cmbReadType.SelectedItem = "Int16";
                cmbWriteType.SelectedItem = "Int16";
                break;
            case "float":
                txtReadAddr.Text = "HR0";
                txtWriteAddr.Text = "HR0";
                cmbReadType.SelectedItem = "Float";
                cmbWriteType.SelectedItem = "Float";
                break;
            case "coil":
                txtReadAddr.Text = "C0";
                txtWriteAddr.Text = "C0";
                cmbReadType.SelectedItem = "Bool";
                cmbWriteType.SelectedItem = "Bool";
                break;
            case "input":
                txtReadAddr.Text = "DI0";
                txtWriteAddr.Text = "DI0";
                cmbReadType.SelectedItem = "Bool";
                cmbWriteType.SelectedItem = "Bool";
                break;
            default:
                txtReadAddr.Text = "HR0";
                txtWriteAddr.Text = "HR0";
                break;
        }
    }

    // 读取地址变化时同步写入地址
    private void TxtAddr_TextChanged(object? sender, EventArgs e)
    {
        if (sender == txtReadAddr)
            txtWriteAddr.Text = txtReadAddr.Text;
        else if (sender == txtWriteAddr)
            txtReadAddr.Text = txtWriteAddr.Text;
    }

    // ================================================================
    //  读取操作（独立读取区域）
    // ================================================================
    private void BtnRead_Click(object? sender, EventArgs e)
    {
        string addr = txtReadAddr.Text.Trim();
        string type = cmbReadType.SelectedItem?.ToString() ?? "Int16";

        if (!_modbus.IsConnected)
        {
            txtReadResult.Text = "请先连接设备！";
            txtReadResult.ForeColor = Color.FromArgb(231, 76, 60);
            return;
        }
        if (string.IsNullOrEmpty(addr))
        {
            txtReadResult.Text = "请输入地址！";
            txtReadResult.ForeColor = Color.FromArgb(231, 76, 60);
            return;
        }

        try
        {
            object? val = _modbus.ReadValue(addr, type);
            string display = val != null ? val.ToString()! : "(null)";
            txtReadResult.Text = display;
            txtReadResult.ForeColor = Color.FromArgb(39, 174, 96);
            UpdateStepIndicator(3);

            // 同步更新变量列表
            UpdateVarValue(addr, type, display);
        }
        catch (Exception ex)
        {
            txtReadResult.Text = $"错误：{ex.Message}";
            txtReadResult.ForeColor = Color.FromArgb(231, 76, 60);
        }
    }

    // ================================================================
    //  写入操作（独立写入区域）
    // ================================================================
    private void BtnWrite_Click(object? sender, EventArgs e)
    {
        string addr = txtWriteAddr.Text.Trim();
        string type = cmbWriteType.SelectedItem?.ToString() ?? "Int16";
        string value = txtWriteValue.Text.Trim();

        if (!_modbus.IsConnected)
        {
            txtWriteStatus.Text = "请先连接设备！";
            txtWriteStatus.ForeColor = Color.FromArgb(231, 76, 60);
            return;
        }
        if (string.IsNullOrEmpty(addr))
        {
            txtWriteStatus.Text = "请输入地址！";
            txtWriteStatus.ForeColor = Color.FromArgb(231, 76, 60);
            return;
        }
        if (string.IsNullOrEmpty(value))
        {
            txtWriteStatus.Text = "请输入写入值！";
            txtWriteStatus.ForeColor = Color.FromArgb(230, 126, 34);
            return;
        }

        // 判断是否只读区域
        string rw = GetRWLabel(addr);
        if (rw == "只读")
        {
            txtWriteStatus.Text = $"错误：{addr} 为只读区域，无法写入！";
            txtWriteStatus.ForeColor = Color.FromArgb(231, 76, 60);
            MessageBox.Show($"{addr} 为只读区域（DI/IR），无法写入！\n只可写入 HR（保持寄存器）或 C（线圈）区域。",
                "只读区域", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            _modbus.WriteValue(addr, type, value);

            // 读回验证
            object? val = _modbus.ReadValue(addr, type);
            string display = val != null ? val.ToString()! : "(null)";
            txtWriteStatus.Text = $"✓ 写入成功，验证值：{display}";
            txtWriteStatus.ForeColor = Color.FromArgb(46, 204, 113);
            txtWriteValue.Text = "";
            UpdateStepIndicator(3);

            // 同步更新变量列表
            UpdateVarValue(addr, type, display);

            // 同步到读取结果
            txtReadResult.Text = display;
            txtReadResult.ForeColor = Color.FromArgb(46, 204, 113);
        }
        catch (Exception ex)
        {
            txtWriteStatus.Text = $"✗ 写入失败：{ex.Message}";
            txtWriteStatus.ForeColor = Color.FromArgb(231, 76, 60);
            MessageBox.Show($"写入失败：\n{ex.Message}", "写入错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnResetWrite_Click(object? sender, EventArgs e)
    {
        txtWriteValue.Text = "";
        txtWriteStatus.Text = "已清空";
        txtWriteStatus.ForeColor = Color.FromArgb(149, 165, 166);
    }

    // ================================================================
    //  批量操作
    // ================================================================
    private void BtnReadAll_Click(object? sender, EventArgs e)
    {
        if (!_modbus.IsConnected)
        {
            MessageBox.Show("请先连接 Modbus TCP 设备！", "未连接", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (dgvVars.Rows.Count == 0)
        {
            MessageBox.Show("变量列表为空，请先添加变量！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        int ok = 0, fail = 0;
        foreach (DataGridViewRow row in dgvVars.Rows)
        {
            string addr = row.Cells["colAddr"].Value?.ToString() ?? "";
            string type = row.Cells["colType"].Value?.ToString() ?? "Int16";
            if (string.IsNullOrEmpty(addr)) continue;

            try
            {
                object? val = _modbus.ReadValue(addr, type);
                string display = val != null ? val.ToString()! : "(null)";
                row.Cells["colValue"].Value = display;
                row.Cells["colValue"].Style.ForeColor = Color.FromArgb(39, 174, 96);
                ok++;
            }
            catch
            {
                row.Cells["colValue"].Value = "错误";
                row.Cells["colValue"].Style.ForeColor = Color.FromArgb(231, 76, 60);
                fail++;
            }
        }

        string summary = fail == 0 ? $"✓ 批量读取完成：{ok} 个成功" : $"部分成功：{ok} 成功，{fail} 失败";
        txtWriteStatus.Text = summary;
        txtWriteStatus.ForeColor = fail == 0 ? Color.FromArgb(46, 204, 113) : Color.FromArgb(230, 126, 34);
        UpdateStepIndicator(3);
    }

    private void BtnBatchWrite_Click(object? sender, EventArgs e)
    {
        if (!_modbus.IsConnected)
        {
            MessageBox.Show("请先连接 Modbus TCP 设备！", "未连接", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (dgvVars.Rows.Count == 0)
        {
            MessageBox.Show("变量列表为空，请先添加变量！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dlg = new BatchWriteDialog(_modbus, dgvVars);
        if (dlg.ShowDialog() == DialogResult.OK)
        {
            BtnReadAll_Click(sender, e);
        }
    }

    /// <summary>更新变量列表中指定地址的值</summary>
    private void UpdateVarValue(string addr, string type, string value)
    {
        foreach (DataGridViewRow row in dgvVars.Rows)
        {
            if (string.Equals(row.Cells["colAddr"].Value?.ToString(), addr, StringComparison.OrdinalIgnoreCase)
                && string.Equals(row.Cells["colType"].Value?.ToString(), type, StringComparison.OrdinalIgnoreCase))
            {
                row.Cells["colValue"].Value = value;
                row.Cells["colValue"].Style.ForeColor = Color.FromArgb(39, 174, 96);
                break;
            }
        }
    }

    /// <summary>添加变量时自动读取当前值</summary>
    private void ReadSingleVar(int rowIndex)
    {
        if (rowIndex < 0 || rowIndex >= dgvVars.Rows.Count) return;
        var row = dgvVars.Rows[rowIndex];
        string addr = row.Cells["colAddr"].Value?.ToString() ?? "";
        string type = row.Cells["colType"].Value?.ToString() ?? "Int16";
        if (string.IsNullOrEmpty(addr)) return;

        try
        {
            object? val = _modbus.ReadValue(addr, type);
            string display = val != null ? val.ToString()! : "(null)";
            row.Cells["colValue"].Value = display;
            row.Cells["colValue"].Style.ForeColor = Color.FromArgb(39, 174, 96);
        }
        catch
        {
            row.Cells["colValue"].Value = "错误";
            row.Cells["colValue"].Style.ForeColor = Color.FromArgb(231, 76, 60);
        }
    }

    // ================================================================
    //  状态回调
    // ================================================================
    private void OnConnected()
    {
        SetUI(true);
        lblStatusText.Text = "已连接";
        lblStatusText.ForeColor = Color.FromArgb(46, 204, 113);
        pnlStatus.BackColor = Color.LimeGreen;
        txtReadResult.Text = "连接成功，请输入地址后读取";
        txtReadResult.ForeColor = Color.FromArgb(52, 152, 219);
        txtWriteStatus.Text = "连接成功，可进行读写操作";
        txtWriteStatus.ForeColor = Color.FromArgb(46, 204, 113);
        UpdateStepIndicator(2);
        // 实时监控由用户勾选开关控制，这里只清空历史数据
        _lastTcpValues.Clear();
        _flashRows.Clear();
    }

    private void OnDisconnected()
    {
        _monitorTimer.Stop();
        SetUI(false);
        lblStatusText.Text = "已断开";
        lblStatusText.ForeColor = Color.FromArgb(120, 120, 140);
        txtReadResult.Text = "已断开，请重新连接";
        txtReadResult.ForeColor = Color.FromArgb(180, 180, 180);
        txtWriteStatus.Text = "已断开";
        txtWriteStatus.ForeColor = Color.FromArgb(180, 180, 180);
        UpdateStepIndicator(1);
    }

    // ================================================================
    //  实时监控定时器：每秒刷新值，变化则闪烁
    // ================================================================
    private void MonitorTimer_Tick(object? sender, EventArgs e)
    {
        if (!_modbus.IsConnected) return;

        _monitorTimer.Stop();
        try
        {
            // 处理闪烁行
            var toRemove = new List<int>();
            foreach (var kv in _flashRows.ToList())
            {
                int rowIdx = kv.Key;
                var (origColor, remain) = kv.Value;
                if (rowIdx >= dgvVars.Rows.Count) { toRemove.Add(rowIdx); continue; }

                var row = dgvVars.Rows[rowIdx];
                if (remain % 2 == 0)
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 180);
                else
                    row.DefaultCellStyle.BackColor = origColor;

                _flashRows[rowIdx] = (origColor, remain - 1);
                if (remain - 1 <= 0) toRemove.Add(rowIdx);
            }
            foreach (int idx in toRemove)
            {
                if (idx < dgvVars.Rows.Count)
                    dgvVars.Rows[idx].DefaultCellStyle.BackColor = _flashRows[idx].orig;
                _flashRows.Remove(idx);
            }

            // 读取每个变量值并检测变化
            for (int i = 0; i < dgvVars.Rows.Count; i++)
            {
                var row = dgvVars.Rows[i];
                if (row.IsNewRow) continue;
                string addr = row.Cells["colAddr"].Value?.ToString() ?? "";
                string type = row.Cells["colType"].Value?.ToString() ?? "Int16";
                if (string.IsNullOrWhiteSpace(addr)) continue;

                try
                {
                    var val = _modbus.ReadValue(addr, type);
                    string valStr = val?.ToString() ?? "—";
                    string prev = _lastTcpValues.TryGetValue(i, out var p) ? p : "";

                    if (prev != "" && prev != valStr && !_flashRows.ContainsKey(i))
                    {
                        var orig = row.DefaultCellStyle.BackColor.IsEmpty ?
                            (row.Index % 2 == 0 ? Color.White : Color.FromArgb(245, 245, 245)) :
                            row.DefaultCellStyle.BackColor;
                        _flashRows[i] = (orig, 6);  // 闪烁3次（6个tick）
                    }

                    row.Cells["colValue"].Value = valStr;
                    _lastTcpValues[i] = valStr;
                }
                catch
                {
                    row.Cells["colValue"].Value = "—";
                }
            }
        }
        finally
        {
            _monitorTimer.Start();
        }
    }

    private void OnError(PlcErrorEventArgs e)
    {
        lblStatusText.Text = $"错误：{e.Message}";
        lblStatusText.ForeColor = Color.FromArgb(231, 76, 60);
        txtReadResult.Text = $"错误：{e.Message}";
        txtReadResult.ForeColor = Color.FromArgb(231, 76, 60);
    }

    private void OnLog(PlcLogEventArgs e)
    {
        System.Diagnostics.Debug.WriteLine($"[{e.Tag}] {e.Message}");
    }

    private void SetUI(bool connected)
    {
        btnConnect.Enabled = !connected;
        btnDisconnect.Enabled = connected;
        txtIP.Enabled = !connected;
        numPort.Enabled = !connected;
        numSlaveId.Enabled = !connected;
        btnRead.Enabled = connected;
        btnWrite.Enabled = connected;
        btnAddVar.Enabled = connected;
        btnReadAll.Enabled = connected;
        btnBatchWrite.Enabled = connected;
        if (btnMonitor != null)
            btnMonitor.Enabled = connected;   // 连接后启用监控按钮
        btnSave.Enabled = true;
        btnExport.Enabled = true;
    }

    // ================================================================
    //  变量持久化（JSON 文件）
    // ================================================================
    private void SaveVars()
    {
        try
        {
            var list = new List<ModbusVarItem>();
            foreach (DataGridViewRow row in dgvVars.Rows)
            {
                list.Add(new ModbusVarItem
                {
                    Name = row.Cells["colName"].Value?.ToString() ?? "",
                    Address = row.Cells["colAddr"].Value?.ToString() ?? "",
                    DataType = row.Cells["colType"].Value?.ToString() ?? "Int16",
                    Description = row.Cells["colDesc"].Value?.ToString() ?? ""
                });
            }

            var dir = Path.GetDirectoryName(_saveFilePath)!;
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            var json = JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_saveFilePath, json, Encoding.UTF8);

            // 显示保存状态
            txtWriteStatus.Text = $"✓ 变量已保存（{list.Count}个）到文档目录";
            txtWriteStatus.ForeColor = Color.FromArgb(46, 204, 113);
        }
        catch (UnauthorizedAccessException)
        {
            MessageBox.Show($"无法保存变量列表到：\n{_saveFilePath}\n\n请检查文档目录是否可写。",
                "保存失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"保存变量列表失败：\n{ex.Message}",
                "保存失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadVars()
    {
        if (!File.Exists(_saveFilePath)) return;
        try
        {
            var json = File.ReadAllText(_saveFilePath, Encoding.UTF8);
            var list = JsonSerializer.Deserialize<List<ModbusVarItem>>(json);
            if (list == null || list.Count == 0) return;

            dgvVars.Rows.Clear();
            int maxId = 0;
            foreach (var item in list)
            {
                if (item.Name.StartsWith("变量"))
                    if (int.TryParse(item.Name.AsSpan(2).ToString(), out int n))
                        maxId = Math.Max(maxId, n);

                string rw = GetRWLabel(item.Address);
                dgvVars.Rows.Add(item.Name, item.Address, item.DataType, "", rw, item.Description);
            }

            _varCounter = maxId + 1;
            System.Diagnostics.Debug.WriteLine($"[LoadVars] ✓ 已加载 {list.Count} 个变量");
            txtWriteStatus.Text = $"已加载 {list.Count} 个已保存的变量";
            txtWriteStatus.ForeColor = Color.FromArgb(52, 152, 219);
            TcpVariablesChanged?.Invoke(this, EventArgs.Empty);  // 通知趋势曲线刷新
        }
        catch (Exception ex)
        {
            MessageBox.Show($"加载变量列表失败：\n{ex.Message}\n\n文件：{_saveFilePath}",
                "加载失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    /// <summary>
    /// 供 TrendTab / LogicTab 获取当前 TCP 变量列表（转换为 MonitorItem）
    /// </summary>
    public List<MonitorItem> GetMonitorItems()
    {
        var list = new List<MonitorItem>();
        foreach (DataGridViewRow row in dgvVars.Rows)
        {
            if (row.IsNewRow) continue;
            string name = row.Cells["colName"].Value?.ToString() ?? "";
            string addr = row.Cells["colAddr"].Value?.ToString() ?? "";
            string type = row.Cells["colType"].Value?.ToString() ?? "Int16";
            if (string.IsNullOrWhiteSpace(addr)) continue;
            list.Add(new MonitorItem
            {
                Name = name,
                Addr = "TCP:" + addr,
                Type = type,
                Category = "ModbusTCP"
            });
        }
        return list;
    }

    // ================================================================
    //  按钮悬停效果
    // ================================================================
    private void Btn_MouseEnter(object? sender, EventArgs e)
    {
        if (sender is Button btn)
        {
            var orig = btn.BackColor;
            btn.BackColor = Color.FromArgb(
                Math.Min(orig.R + 25, 255),
                Math.Min(orig.G + 25, 255),
                Math.Min(orig.B + 25, 255));
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = Color.White;
        }
    }

    private void Btn_MouseLeave(object? sender, EventArgs e)
    {
        if (sender is Button btn)
        {
            string t = btn.Text;
            if (t.Contains("接") || t.Contains("读") || t.Contains("添加"))
                btn.BackColor = Color.FromArgb(46, 204, 113);
            else if (t.Contains("断") || t.Contains("删除") || t.Contains("清空"))
                btn.BackColor = Color.FromArgb(231, 76, 60);
            else if (t.Contains("写") && !t.Contains("状态"))
                btn.BackColor = Color.FromArgb(230, 126, 34);
            else if (t.Contains("批量"))
                btn.BackColor = Color.FromArgb(230, 126, 34);
            else if (t.Contains("保存"))
                btn.BackColor = Color.FromArgb(155, 89, 182);
            else if (t.Contains("导出"))
                btn.BackColor = Color.FromArgb(26, 188, 156);
            else if (t.Contains("HR") || t.Contains("Float") || t.Contains("线圈") || t.Contains("离散"))
                btn.BackColor = Color.FromArgb(52, 152, 219);
            btn.FlatAppearance.BorderSize = 0;
        }
    }

    private void dgvVars_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {

    }
}

// ================================================================
//  批量写入对话框
// ================================================================
internal class BatchWriteDialog : Form
{
    private readonly ModbusService _modbus;
    private readonly DataGridView _dgv;
    private readonly List<(string Name, string Addr, string Type, TextBox Txt)> _rows = new();
    private readonly TextBox _txtResult;

    public BatchWriteDialog(ModbusService modbus, DataGridView dgv)
    {
        _modbus = modbus;
        _dgv = dgv;
        Text = "批量写入变量值";
        Size = new Size(500, Math.Min(600, 120 + dgv.RowCount * 38));
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Color.FromArgb(237, 239, 244);

        var pnl = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16), BackColor = Color.Transparent };
        Controls.Add(pnl);

        var lblTitle = new Label
        {
            Text = "填写写入值后点击「开始写入」（只读区域不可编辑）",
            Font = new Font("微软雅黑", 9F), ForeColor = Color.FromArgb(44, 62, 80),
            Dock = DockStyle.Top, Height = 30, Padding = new Padding(0, 10, 0, 0)
        };
        pnl.Controls.Add(lblTitle);

        var innerPnl = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(8), AutoScroll = true };
        pnl.Controls.Add(innerPnl);

        int y = 10;
        foreach (DataGridViewRow row in dgv.Rows)
        {
            string addr = row.Cells["colAddr"].Value?.ToString() ?? "";
            string type = row.Cells["colType"].Value?.ToString() ?? "Int16";
            string name = row.Cells["colName"].Value?.ToString() ?? addr;
            string rw = row.Cells["colRW"].Value?.ToString() ?? "";

            var nameLbl = new Label
            {
                Text = $"{name}  ({addr})",
                Location = new Point(10, y + 2),
                Size = new Size(150, 22),
                Font = new Font("微软雅黑", 9F),
                ForeColor = Color.FromArgb(44, 62, 80)
            };
            innerPnl.Controls.Add(nameLbl);

            var txt = new TextBox
            {
                Location = new Point(165, y),
                Size = new Size(140, 24),
                Font = new Font("Consolas", 10F),
                Tag = addr,
                Enabled = rw.Contains("写")
            };
            innerPnl.Controls.Add(txt);

            var typeLbl = new Label
            {
                Text = type,
                Location = new Point(310, y + 2),
                Size = new Size(60, 22),
                Font = new Font("微软雅黑", 8F),
                ForeColor = rw.Contains("写") ? Color.FromArgb(46, 204, 113) : Color.FromArgb(180, 180, 180)
            };
            innerPnl.Controls.Add(typeLbl);

            _rows.Add((name, addr, type, txt));
            y += 32;
        }

        var btnPanel = new Panel { Dock = DockStyle.Bottom, Height = 50, BackColor = Color.White, Padding = new Padding(0, 8, 0, 0) };
        pnl.Controls.Add(btnPanel);

        var btnWrite = new Button
        {
            Text = "开始写入",
            Location = new Point(180, 8),
            Size = new Size(120, 34),
            BackColor = Color.FromArgb(230, 126, 34),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("微软雅黑", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnWrite.FlatAppearance.BorderSize = 0;
        btnPanel.Controls.Add(btnWrite);

        var btnCancel = new Button
        {
            Text = "取消",
            Location = new Point(310, 8),
            Size = new Size(80, 34),
            BackColor = Color.FromArgb(149, 165, 166),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("微软雅黑", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand,
            DialogResult = DialogResult.Cancel
        };
        btnPanel.Controls.Add(btnCancel);

        _txtResult = new TextBox
        {
            Dock = DockStyle.Bottom,
            Height = 36,
            Font = new Font("Consolas", 9F),
            BackColor = Color.FromArgb(245, 248, 252),
            ReadOnly = true,
            BorderStyle = BorderStyle.FixedSingle,
            Text = "等待写入..."
        };
        pnl.Controls.Add(_txtResult);

        btnWrite.Click += BtnWrite_Click;
    }

    private void BtnWrite_Click(object? sender, EventArgs e)
    {
        int ok = 0, fail = 0;
        foreach (var (name, addr, type, txt) in _rows)
        {
            string val = txt.Text.Trim();
            if (string.IsNullOrEmpty(val)) continue;
            if (!txt.Enabled) continue;

            try
            {
                _modbus.WriteValue(addr, type, val);
                ok++;
            }
            catch
            {
                fail++;
            }
        }

        _txtResult.Text = $"写入完成：{ok} 成功，{fail} 失败";
        _txtResult.ForeColor = fail == 0 ? Color.FromArgb(39, 174, 96) : Color.FromArgb(230, 126, 34);
        if (fail == 0 && ok > 0) DialogResult = DialogResult.OK;
    }
}
