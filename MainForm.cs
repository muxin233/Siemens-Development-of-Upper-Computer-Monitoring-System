using System;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using S7.Net;
using PLC_Monitor.Services;
using PLC_Monitor.Models;
using PLC_Monitor.UI.Dialogs;
using PLC_Monitor.UI.Tabs;
using DateTime = System.DateTime;

namespace PLC_Monitor
{
    /// <summary>
    /// 主窗体逻辑代码
    /// 架构：TabControl 多标签页
    /// </summary>
    public partial class MainForm : Form
    {
        // ===== 服务引用 =====
        private readonly ICommService _plcSvc;
        private readonly ConfigService _cfgSvc;

        // ===== 子标签页实例 =====
        private readonly DataRecordingTab _tabRecording;
        private readonly TrendTab _tabTrend;
        private readonly RecipeTab _tabRecipe;
        private readonly UsersTab _tabUsers;
        private readonly OperationLogTab _tabLogs;
        private readonly DataCleanupTab _tabCleanup;
        private readonly LogicControlTab _tabLogic;
        private readonly ModbusTCPTab _tabModbus;

        private System.Windows.Forms.Timer? _clockTimer;
        private System.Windows.Forms.Timer? _fadeInTimer;  // 淡入动画定时器
        private Dictionary<string, object?> _lastValues = new(); // 上次数值，用于检测变化
        private Dictionary<int, (Color original, int blinkCount)> _rowFlashData = new(); // 存储行闪烁数据：原始颜色+闪烁次数
        private System.Windows.Forms.Timer? _flashTimer;  // 行闪烁定时器

        [System.Runtime.InteropServices.DllImport("gdi32.dll")]
        private static extern IntPtr CreateEllipticRgn(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect);

        public MainForm() : this(Program.CommService, Program.ConfigService) { }

        public MainForm(ICommService plcService, ConfigService configService)
        {
            // 窗体淡入动画：初始透明度为0
            this.Opacity = 0;

            _plcSvc = plcService;
            _cfgSvc = configService;

            // 初始化子标签页
            _tabRecording = new DataRecordingTab();
            _tabTrend = new TrendTab();
            _tabRecipe = new RecipeTab();
            _tabUsers = new UsersTab();
            _tabLogs = new OperationLogTab();
            _tabCleanup = new DataCleanupTab();
            _tabLogic = new LogicControlTab();
            _tabModbus = new ModbusTCPTab();

            InitializeComponent();

            // 将子标签页加入 TabControl
            tabRecording.Controls.Add(_tabRecording);
            tabTrend.Controls.Add(_tabTrend);
            tabRecipe.Controls.Add(_tabRecipe);
            tabUsers.Controls.Add(_tabUsers);
            tabLogs.Controls.Add(_tabLogs);
            tabCleanup.Controls.Add(_tabCleanup);
            tabLogicControl.Controls.Add(_tabLogic);
            tabModbus.Controls.Add(_tabModbus);
            _tabLogic.SetMonitorItemsProvider(() => GetMonitorItems());
            _tabLogic.SetModbusMonitorItemsProvider(() => _tabModbus.GetMonitorItems());
            _tabLogic.SetModbusService(_tabModbus.ModbusService);
            _tabTrend.SetModbusMonitorItemsProvider(() => _tabModbus.GetMonitorItems());

            // TCP 变量列表变化时通知趋势曲线刷新下拉框
            _tabModbus.TcpVariablesChanged += (_, _) =>
            {
                _tabTrend.RefreshVariableList();
            };

            // 让子标签页填满 TabPage 区域
            foreach (TabPage tp in tabMain.TabPages)
                tp.Padding = new Padding(0);

            _tabRecording.Dock = DockStyle.Fill;
            _tabTrend.Dock = DockStyle.Fill;
            _tabRecipe.Dock = DockStyle.Fill;
            _tabUsers.Dock = DockStyle.Fill;
            _tabLogs.Dock = DockStyle.Fill;
            _tabCleanup.Dock = DockStyle.Fill;
            _tabLogic.Dock = DockStyle.Fill;
        }

        // ================================================================
        //  窗体加载
        // ================================================================
        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadConfig();

            // 启动窗体淡入动画
            _fadeInTimer = new System.Windows.Forms.Timer { Interval = 20 };
            _fadeInTimer.Tick += (s, ev) =>
            {
                if (this.Opacity >= 1)
                {
                    _fadeInTimer.Stop();
                    _fadeInTimer.Dispose();
                    _fadeInTimer = null;
                }
                else
                {
                    this.Opacity += 0.05;
                }
            };
            _fadeInTimer.Start();

            // 启动行闪烁定时器（每300ms闪烁一次）
            _flashTimer = new System.Windows.Forms.Timer { Interval = 300 };
            _flashTimer.Tick += FlashTimer_Tick;
            _flashTimer.Start();

            // 启动时钟
            _clockTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            _clockTimer.Tick += (s, ev) => tsslTime.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            _clockTimer.Start();

            // 创建状态 LED 圆角
            panelStatus.Region = Region.FromHrgn(CreateEllipticRgn(0, 0, 18, 18));

            // 监控列表双击编辑
            dgvMonitor.CellDoubleClick += DgvMonitor_CellDoubleClick;
            // 单元格编辑后自动保存
            dgvMonitor.CellValueChanged += DgvMonitor_CellValueChanged;
            dgvMonitor.CurrentCellDirtyStateChanged += DgvMonitor_CurrentCellDirtyStateChanged;

            // 如果配置中没有保存过变量，添加默认示例
            if (dgvMonitor.Rows.Count == 0)
            {
                AddMonitorRow("电机转速", "DB1.DBD0", "Float", "模拟量", "rpm", "主轴电机");
                AddMonitorRow("压力传感器", "DB1.DBW4", "Int16", "模拟量", "kPa", "进料口压力");
                AddMonitorRow("运行状态", "Q0.0", "Bool", "输出", "", "输出线圈Q0.0");
                AddMonitorRow("标志位", "M0.0", "Bool", "中间标志", "", "M区标志位");
                SaveMonitorsQuiet();
            }

            // 刷新分类筛选器
            RefreshCategoryFilter();

            // 订阅 PlcService 事件
            _plcSvc.LogRequested += PlcSvc_LogRequested;
            _plcSvc.Connected += PlcSvc_Connected;
            _plcSvc.Disconnected += PlcSvc_Disconnected;
            _plcSvc.DataRead += PlcSvc_DataRead;
            _plcSvc.ErrorOccurred += PlcSvc_ErrorOccurred;

            // 启动时显示登录
            ShowLoginDialog();

            AppendLog("系统", "上位机已启动，请配置PLC类型和IP地址后点击【连接】", Color.Cyan);
            AppendLog("提示", "I区为只读（硬件输入），勾选「强制I点」可强制写入；Q区可写但PLC程序会覆盖；M/DB区可正常读写", Color.Yellow);

            // ===== 应用美化效果 =====
            // 连接栏底部分隔线
            pnlConnectBar.SetBottomLine(UITheme.AccentLine, 2);

            // 所有按钮圆角化
            MakeAllButtonsRounded();

            // GroupBox 彩色标题下划线
            grpMonitor.SetStyledHeader(UITheme.GrpMonitorColor);
            grpIO.SetStyledHeader(UITheme.GrpIOColor);
            grpRead.SetStyledHeader(UITheme.GrpReadColor);
            grpWrite.SetStyledHeader(UITheme.GrpWriteColor);
            grpForce.SetStyledHeader(UITheme.GrpForceColor);
            grpLog.SetStyledHeader(UITheme.GrpLogColor);

            // TabControl 自定义标签（选中标签蓝色下划线）
            tabMain.EnableStyledTabs();

            // 更新状态栏用户名
            UpdateUserStatus();
            SessionService.Instance.UserChanged += (_, _) => UpdateUserStatus();
        }

        /// <summary>
        /// 递归遍历所有控件，将 Button 设置为圆角样式
        /// </summary>
        private void MakeAllButtonsRounded()
        {
            void Walk(Control parent)
            {
                foreach (Control c in parent.Controls)
                {
                    if (c is Button btn)
                        btn.MakeRounded(UITheme.ButtonRadius);
                    if (c.Controls.Count > 0) Walk(c);
                }
            }
            Walk(this);
        }

        private void ShowLoginDialog()
        {
            using var dlg = new LoginDialog();
            if (dlg.ShowDialog() != DialogResult.OK)
            {
                MessageBox.Show("必须登录才能使用本系统。", "登录", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
                return;
            }
            AppendLog("登录", $"用户 {dlg.LoggedInUser?.DisplayName} ({dlg.LoggedInUser?.Role}) 登录成功", Color.LightGreen);
        }

        private void UpdateUserStatus()
        {
            var u = SessionService.Instance.CurrentUser;
            tsslUser.Text = u != null ? $"👤 {u.DisplayName} ({u.Role})" : "未登录";
        }

        private void BtnLogout_Click(object? sender, EventArgs e)
        {
            SessionService.Instance.Logout();
            AppendLog("登录", "用户已登出", Color.Yellow);
            ShowLoginDialog();
        }

        private void BtnClearLog_Click(object sender, EventArgs e) { rtbLog.Clear(); }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // 关闭前自动保存变量配置
            SaveMonitorsQuiet();
            RecordingService.Instance.Stop();
            RecordingService.Instance.Dispose();
            _plcSvc.StopMonitor();
            if (_plcSvc is PlcService s7) s7.StopForceTask();
            _plcSvc.Disconnect();
        }

        // ================================================================
        //  PlcService 事件处理
        // ================================================================
        private void PlcSvc_LogRequested(object? sender, PlcLogEventArgs e)
        {
            try { this.Invoke(() => AppendLog(e.Tag, e.Message, e.Color)); } catch { }
        }

        private void PlcSvc_Connected(object? sender, EventArgs e)
        {
            try
            {
                this.Invoke(() =>
                {
                    SetConnectionUI(true);
                    AppendLog("连接", "成功连接到PLC", Color.LightGreen);
                    SessionService.Instance.Log(LogActions.Connect, $"连接 {_plcSvc.IsConnected}");
                });
            }
            catch { }
        }

        private void PlcSvc_Disconnected(object? sender, EventArgs e)
        {
            try
            {
                this.Invoke(() =>
                {
                    SetConnectionUI(false);
                    chkForceInput.Checked = false;
                    chkForceInput.Text = "🔓 强制I点关";
                    chkForceInput.BackColor = Color.FromArgb(149, 165, 166);
                    SessionService.Instance.Log(LogActions.Disconnect, "断开PLC连接");
                });
            }
            catch { }
        }

        private void PlcSvc_DataRead(object? sender, PlcDataReadEventArgs e)
        {
            try { this.Invoke(() => RefreshMonitorFromData(e.Values)); } catch { }
        }

        private void PlcSvc_ErrorOccurred(object? sender, PlcErrorEventArgs e)
        {
            try
            {
                this.Invoke(() =>
                {
                    SetConnectionUI(false);
                    AppendLog("错误", $"PLC通信错误：{e.Message}", Color.OrangeRed);
                });
            }
            catch { }
        }

        // ================================================================
        //  连接 / 断开
        // ================================================================
        private void BtnConnect_Click(object sender, EventArgs e)
        {
            if (!System.Net.IPAddress.TryParse(txtIP.Text.Trim(), out _))
            {
                MessageBox.Show("请输入有效的IP地址！", "输入错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string cpuTypeStr = cmbCpuType.SelectedItem?.ToString() ?? "S7-1200";
            CpuType cpuType = PlcService.StringToCpuType(cpuTypeStr);

            btnConnect.Enabled = false;
            AppendLog("连接", $"正在连接 {cpuTypeStr} @ {txtIP.Text}...", Color.Yellow);

            Task.Run(async () =>
            {
                try
                {
                    var cp = new ConnectionParams
                    {
                        Protocol = "S7",
                        IP = txtIP.Text.Trim(),
                        CpuType = cpuType,
                        Rack = (short)numRack.Value,
                        Slot = (short)numSlot.Value
                    };
                    await _plcSvc.ConnectAsync(cp);
                }
                catch (Exception ex)
                {
                    this.Invoke(() =>
                    {
                        SetConnectionUI(false);
                        AppendLog("错误", $"连接失败：{ex.Message}", Color.OrangeRed);
                        MessageBox.Show($"连接PLC失败：\n{ex.Message}", "连接错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    });
                }
            });
        }

        private void BtnDisconnect_Click(object sender, EventArgs e)
        {
            _plcSvc.StopMonitor();
            _plcSvc.Disconnect();
            AppendLog("连接", "已断开PLC连接", Color.Yellow);
        }

        private void SetConnectionUI(bool connected)
        {
            btnConnect.Enabled = !connected;
            btnDisconnect.Enabled = connected;
            cmbCpuType.Enabled = !connected;
            txtIP.Enabled = !connected;
            numRack.Enabled = !connected;
            numSlot.Enabled = !connected;
            panelStatus.BackColor = connected ? Color.LimeGreen : Color.Gray;
            lblStatusText.Text = connected ? "已连接" : "未连接";
            string cpuTypeStr = cmbCpuType.SelectedItem?.ToString() ?? "S7-1200";
            tsslConnection.Text = connected ? $"● 已连接  {cpuTypeStr} @ {txtIP.Text}" : "● 未连接";
            tsslConnection.ForeColor = connected ? Color.Green : Color.Gray;
        }

        // ================================================================
        //  数据读取
        // ================================================================
        private void BtnRead_Click(object sender, EventArgs e)
        {
            if (!CheckConnected()) return;

            string addr = txtReadAddr.Text.Trim();
            if (string.IsNullOrEmpty(addr))
            {
                MessageBox.Show("请输入要读取的PLC地址！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string typeStr = cmbReadType.SelectedItem?.ToString() ?? "Int16 (整数)";
                object? result = _plcSvc.ReadValue(addr, typeStr);
                txtReadResult.Text = result?.ToString() ?? "null";
                AppendLog("读取", $"{addr} = {result}", Color.LightGreen);
                SessionService.Instance.Log(LogActions.ReadData, $"{addr} = {result}", addr);
            }
            catch (Exception ex)
            {
                txtReadResult.Text = "读取失败";
                AppendLog("错误", $"读取 {addr} 失败：{ex.Message}", Color.OrangeRed);
            }
        }

        // ================================================================
        //  数据写入
        // ================================================================
        private void BtnWrite_Click(object sender, EventArgs e)
        {
            if (!CheckConnected() || !CheckWritePermission()) return;

            string addr = txtWriteAddr.Text.Trim();
            string valStr = txtWriteValue.Text.Trim();

            if (string.IsNullOrEmpty(addr) || string.IsNullOrEmpty(valStr))
            {
                MessageBox.Show("请填写地址和数值！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string typeStr = cmbWriteType.SelectedItem?.ToString() ?? "Int16 (整数)";
                _plcSvc.WriteValue(addr, typeStr, valStr);
                AppendLog("写入", $"{addr} <- {valStr} ({typeStr})", Color.LightBlue);
                SessionService.Instance.Log(LogActions.WriteData, $"{addr} <- {valStr}", addr);
            }
            catch (Exception ex)
            {
                AppendLog("错误", $"写入 {addr} 失败：{ex.Message}", Color.OrangeRed);
                MessageBox.Show($"写入失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool CheckWritePermission()
        {
            if (!SessionService.Instance.CanWrite)
            {
                MessageBox.Show("当前用户无写入权限！", "权限不足", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        // ================================================================
        //  双击 DataGridView 单元格直接编辑
        // ================================================================
        private void DgvMonitor_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex != dgvMonitor.Columns["colValue"].Index) return;
            if (e.RowIndex < 0 || e.RowIndex >= dgvMonitor.Rows.Count) return;
            if (!CheckConnected() || !CheckWritePermission()) return;

            var row = dgvMonitor.Rows[e.RowIndex];
            string addr = row.Cells["colAddr"].Value?.ToString() ?? "";
            string type = row.Cells["colType"].Value?.ToString() ?? "Int16";
            string currentValue = row.Cells["colValue"].Value?.ToString() ?? "";

            if (string.IsNullOrEmpty(addr))
            {
                MessageBox.Show("请先为该行填写PLC地址！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var p = PlcService.ParseAddress(addr);
                if (p.IsReadOnly && !chkForceInput.Checked)
                {
                    MessageBox.Show($"{p.AreaName} 为只读区域，无法写入！\n如需强制写入I区，请勾选【强制I点】开关。", "只读区域", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"地址解析失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string prompt = type == "Bool"
                ? "请输入新值（0/1 或 true/false）："
                : $"请输入新值（{type}）：";

            string inputValue = Interaction.InputBox(prompt, "修改PLC变量 - " + addr, currentValue);
            if (string.IsNullOrEmpty(inputValue)) return;

            try
            {
                _plcSvc.WriteValue(addr, type, inputValue);
                AppendLog("写入", $"双击写入 {addr} <- {inputValue}", Color.LightBlue);
                SessionService.Instance.Log(LogActions.WriteData, $"双击写入 {addr} <- {inputValue}", addr);
                RefreshSingleRow(row);
            }
            catch (Exception ex)
            {
                AppendLog("错误", $"写入失败：{ex.Message}", Color.OrangeRed);
                MessageBox.Show($"写入失败：\n{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshSingleRow(DataGridViewRow row)
        {
            try
            {
                string addr = row.Cells["colAddr"].Value?.ToString() ?? "";
                string type = row.Cells["colType"].Value?.ToString() ?? "Int16";
                object? val = _plcSvc.ReadValue(addr, type);
                row.Cells["colValue"].Value = val?.ToString() ?? "?";

                if (type == "Bool")
                {
                    bool bval = val is bool b && b;
                    row.Cells["colValue"].Style.ForeColor = bval ? Color.LimeGreen : Color.Gray;
                }
                else
                {
                    row.Cells["colValue"].Style.ForeColor = Color.LightGreen;
                }
            }
            catch
            {
                row.Cells["colValue"].Value = "ERR";
                row.Cells["colValue"].Style.ForeColor = Color.OrangeRed;
            }
        }

        // ================================================================
        //  复位
        // ================================================================
        private void btnReset_Click(object sender, EventArgs e)
        {
            if (!CheckConnected() || !CheckWritePermission()) return;

            string addr = txtWriteAddr.Text.Trim();
            if (string.IsNullOrEmpty(addr))
            {
                MessageBox.Show("请先填写要复位的PLC地址！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string typeStr = cmbWriteType.SelectedItem?.ToString() ?? "Int16 (整数)";
                string resetValue = typeStr.StartsWith("Bool") ? "false" : "0";
                _plcSvc.WriteValue(addr, typeStr, resetValue);
                txtWriteValue.Text = resetValue;
                AppendLog("复位", $"{addr} 已复位为 {resetValue}", Color.Yellow);
                SessionService.Instance.Log(LogActions.WriteData, $"{addr} 复位为 {resetValue}", addr);
                MessageBox.Show($"地址 {addr} 已复位为 {resetValue}", "复位成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                AppendLog("错误", $"复位 {addr} 失败：{ex.Message}", Color.OrangeRed);
                MessageBox.Show($"复位失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSaveConfig_Click(object sender, EventArgs e) { SaveConfig(); }

        // ================================================================
        //  界面数据重置
        // ================================================================
        private void btnResetInterface_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "确定要重置界面数据吗？\n\n提示：此操作仅清空界面输入，不会影响 PLC 中的数据。",
                "确认重置", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            txtReadAddr.Text = "";
            txtReadResult.Text = "";
            txtWriteAddr.Text = "";
            txtWriteValue.Text = "";
            AppendLog("界面", "界面数据已重置（PLC 数据未受影响）", Color.Yellow);
        }

        // ================================================================
        //  周期监控
        // ================================================================
        private void BtnAddMonitor_Click(object sender, EventArgs e)
        {
            AddMonitorRow("新变量", "DB1.DBW0", "Int16", "默认", "", "");
            SaveMonitorsQuiet();
            RefreshCategoryFilter();
        }

        private void BtnRemoveMonitor_Click(object sender, EventArgs e)
        {
            if (dgvMonitor.SelectedRows.Count == 0)
            {
                MessageBox.Show("请先选中要删除的行！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            foreach (DataGridViewRow row in dgvMonitor.SelectedRows)
            {
                if (!row.IsNewRow) dgvMonitor.Rows.Remove(row);
            }
            SaveMonitorsQuiet();
            RefreshCategoryFilter();
        }

        private void AddMonitorRow(string name, string addr, string type, string category, string unit, string desc)
        {
            int rowIdx = dgvMonitor.Rows.Add(name, addr, type, "--", category, unit, desc);
            if (dgvMonitor.Rows[rowIdx].Cells["colType"] is DataGridViewComboBoxCell typeCell)
                typeCell.Value = type;
            if (dgvMonitor.Rows[rowIdx].Cells["colCategory"] is DataGridViewComboBoxCell catCell)
                catCell.Value = category;
        }

        private void BtnStartMonitor_Click(object sender, EventArgs e)
        {
            if (!CheckConnected()) return;

            int interval = (int)numInterval.Value;
            var items = GetMonitorItems();

            try
            {
                _plcSvc.StartMonitor(interval, items);
                btnStartMonitor.Enabled = false;
                btnStopMonitor.Enabled = true;
                AppendLog("监控", $"开始周期监控，刷新间隔 {interval}ms", Color.Cyan);
            }
            catch (Exception ex)
            {
                AppendLog("错误", $"启动监控失败：{ex.Message}", Color.OrangeRed);
            }
        }

        private void BtnStopMonitor_Click(object sender, EventArgs e)
        {
            _plcSvc.StopMonitor();
            btnStartMonitor.Enabled = true;
            btnStopMonitor.Enabled = false;
            AppendLog("监控", "已停止周期监控", Color.Yellow);
        }

        public List<MonitorItem> GetMonitorItems()
        {
            var items = new List<MonitorItem>();
            foreach (DataGridViewRow row in dgvMonitor.Rows)
            {
                if (row.IsNewRow) continue;
                items.Add(new MonitorItem
                {
                    Name = row.Cells["colName"].Value?.ToString() ?? "",
                    Addr = row.Cells["colAddr"].Value?.ToString() ?? "",
                    Type = row.Cells["colType"].Value?.ToString() ?? "Int16",
                    Category = row.Cells["colCategory"].Value?.ToString() ?? "默认",
                    Unit = row.Cells["colUnit"].Value?.ToString() ?? "",
                    Desc = row.Cells["colDesc"].Value?.ToString() ?? ""
                });
            }
            return items;
        }

        private void RefreshMonitorFromData(Dictionary<string, object?> values)
        {
            foreach (DataGridViewRow row in dgvMonitor.Rows)
            {
                if (row.IsNewRow) continue;
                string addr = row.Cells["colAddr"].Value?.ToString() ?? "";
                if (string.IsNullOrEmpty(addr)) continue;

                if (values.TryGetValue(addr, out object? val) && val != null)
                {
                    string type = row.Cells["colType"].Value?.ToString() ?? "Int16";
                    string newValStr = val.ToString() ?? "?";
                    string? lastValStr = _lastValues.TryGetValue(addr, out var lv) ? lv?.ToString() : null;

                    // 检测数值变化 → 触发行闪烁（闪烁6次后自动停止，约1.8秒）
                    if (lastValStr != null && lastValStr != newValStr && !_rowFlashData.ContainsKey(row.Index))
                    {
                        _rowFlashData[row.Index] = (row.DefaultCellStyle.BackColor, 0);
                        row.DefaultCellStyle.BackColor = Color.Yellow;
                    }
                    _lastValues[addr] = val;

                    row.Cells["colValue"].Value = newValStr;
                    row.Cells["colValue"].Style.ForeColor = type == "Bool"
                        ? (val is bool b && b ? Color.LimeGreen : Color.Gray)
                        : Color.LightGreen;
                }
            }
        }

        // 行闪烁定时器事件
        private void FlashTimer_Tick(object? sender, EventArgs e)
        {
            var keys = _rowFlashData.Keys.ToList();
            foreach (int rowIndex in keys)
            {
                if (rowIndex < 0 || rowIndex >= dgvMonitor.Rows.Count) continue;
                var row = dgvMonitor.Rows[rowIndex];
                var (original, blinkCount) = _rowFlashData[rowIndex];

                // 闪烁6次后停止（每300ms一次，共1.8秒）
                if (blinkCount >= 6)
                {
                    row.DefaultCellStyle.BackColor = original;
                    _rowFlashData.Remove(rowIndex);
                }
                else
                {
                    // 切换颜色实现闪烁
                    row.DefaultCellStyle.BackColor = blinkCount % 2 == 0 ? Color.Yellow : original;
                    _rowFlashData[rowIndex] = (original, blinkCount + 1);
                }
            }
        }

        // ================================================================
        //  工具方法
        // ================================================================
        private bool CheckConnected()
        {
            if (!_plcSvc.IsConnected)
            { MessageBox.Show("请先连接PLC！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            return true;
        }

        private void AppendLog(string tag, string message, Color color)
        {
            if (rtbLog.IsDisposed) return;
            string time = DateTime.Now.ToString("HH:mm:ss.fff");
            rtbLog.SelectionStart = rtbLog.TextLength;
            rtbLog.SelectionLength = 0;
            rtbLog.SelectionColor = Color.Gray;
            rtbLog.AppendText($"[{time}] ");
            rtbLog.SelectionColor = color;
            rtbLog.AppendText($"[{tag,-4}] ");
            rtbLog.SelectionColor = Color.White;
            rtbLog.AppendText($"{message}\n");
            rtbLog.ScrollToCaret();
        }

        // ================================================================
        //  配置保存 / 加载
        // ================================================================
        private void SaveConfig()
        {
            var monitors = GetMonitorItems();
            try
            {
                _cfgSvc.SaveWithMonitors(
                    cmbCpuType.SelectedItem?.ToString() ?? "S7-1200",
                    txtIP.Text.Trim(),
                    (int)numRack.Value,
                    (int)numSlot.Value,
                    "S7",
                    502,
                    1,
                    monitors
                );
                AppendLog("配置", "参数已保存", Color.LightGreen);
                MessageBox.Show("参数保存成功！", "保存成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                AppendLog("错误", $"保存配置失败：{ex.Message}", Color.OrangeRed);
                MessageBox.Show($"保存失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadConfig()
        {
            cmbCpuType.SelectedIndex = 0;
            var config = _cfgSvc.Config;
            if (config == null) return;

            int idx = cmbCpuType.Items.IndexOf(config.CpuType);
            if (idx >= 0) cmbCpuType.SelectedIndex = idx;

            txtIP.Text = config.IP;
            numRack.Value = config.Rack;
            numSlot.Value = config.Slot;

            dgvMonitor.Rows.Clear();
            foreach (var item in config.Monitors)
                AddMonitorRow(item.Name, item.Addr, item.Type, item.Category ?? "默认", item.Unit, item.Desc);

            if (config.Monitors.Count > 0)
                AppendLog("配置", "已加载上次的参数配置", Color.LightGreen);
        }

        // ================================================================
        //  I 点强制写入
        // ================================================================
        private void ChkForceInput_CheckedChanged(object? sender, EventArgs e)
        {
            if (chkForceInput.Checked)
            {
                if (!CheckWritePermission()) { chkForceInput.Checked = false; return; }

                var result = MessageBox.Show(
                    "⚠ 强制I点模式说明：\n\n" +
                    "1. I区（输入）由外部硬件信号驱动，PLC每个扫描周期会刷新物理输入值\n" +
                    "2. 强制写入通过高频反复写覆盖PLC刷新，实现模拟输入\n" +
                    "3. 断开连接或点击「释放全部强制」可停止\n" +
                    "4. 请确保安全，避免对运行中设备造成影响\n\n" +
                    "确定开启强制I点模式？",
                    "强制I点模式", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result != DialogResult.Yes) { chkForceInput.Checked = false; return; }

                chkForceInput.Text = "🔒 强制I点开";
                chkForceInput.BackColor = Color.FromArgb(192, 57, 43);
                AppendLog("强制", "⚠ 强制I点模式已开启", Color.OrangeRed);
                SessionService.Instance.Log(LogActions.ForceEnable, "开启强制I点模式");
            }
            else
            {
                var s7 = _plcSvc as PlcService;
                if (s7 != null && s7.ForceList.Count > 0)
                {
                    int count = s7.ForceList.Count;
                    s7.ClearForceEntries();
                    AppendLog("强制", $"关闭强制模式，已自动释放 {count} 项强制", Color.Yellow);
                    SessionService.Instance.Log(LogActions.ForceDisable, $"关闭强制模式，释放 {count} 项强制");
                }
                else
                {
                    AppendLog("强制", "强制I点模式已关闭", Color.Yellow);
                    SessionService.Instance.Log(LogActions.ForceDisable, "关闭强制模式");
                }
                chkForceInput.Text = "🔓 强制I点关";
                chkForceInput.BackColor = Color.FromArgb(149, 165, 166);
            }
        }

        private void BtnReleaseForce_Click(object? sender, EventArgs e)
        {
            var s7 = _plcSvc as PlcService;
            if (s7 == null || s7.ForceList.Count == 0)
            {
                if (chkForceInput.Checked) chkForceInput.Checked = false;
                MessageBox.Show("当前没有强制项（或当前协议不支持强制功能）。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string items = string.Join("\n", s7.ForceList.Select(f => $"  {f.Address} <- {f.Value}"));
            var result = MessageBox.Show(
                $"确定释放以下 {s7.ForceList.Count} 项强制？\n\n{items}\n\n释放后I区将恢复为物理输入值。",
                "释放强制", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            int count = s7.ForceList.Count;
            s7.ClearForceEntries();
            chkForceInput.Checked = false;
            chkForceInput.Text = "🔓 强制I点关";
            chkForceInput.BackColor = Color.FromArgb(149, 165, 166);
            AppendLog("强制", $"已释放全部 {count} 项强制，强制模式已关闭", Color.LightGreen);
            SessionService.Instance.Log(LogActions.ForceRelease, $"释放 {count} 项强制");
        }

        // ================================================================
        //  关于
        // ================================================================
        private void BtnAbout_Click(object? sender, EventArgs e)
        {
            using Form aboutForm = new Form
            {
                Text = "关于",
                Size = new Size(420, 360),
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                BackColor = Color.FromArgb(44, 62, 80)
            };

            var lblTitle = new Label
            {
                Text = "PLC 上位机监控程序",
                Font = new Font("微软雅黑", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(20, 20),
                Size = new Size(360, 40)
            };
            var lblVersion = new Label
            {
                Text = "版本 3.0  |  S7-1200/1500/300/400 + Modbus TCP",
                Font = new Font("微软雅黑", 9F),
                ForeColor = Color.FromArgb(180, 200, 220),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(20, 65),
                Size = new Size(360, 25)
            };
            var panelLine = new Panel { BackColor = Color.FromArgb(52, 152, 219), Location = new Point(60, 100), Size = new Size(280, 2) };
            var lblDev = new Label
            {
                Text = "开发者：李不言",
                Font = new Font("微软雅黑", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(46, 204, 113),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(20, 118),
                Size = new Size(360, 35)
            };
            var lblWechat = new Label
            {
                Text = "微信号：Dream12134li",
                Font = new Font("微软雅黑", 10F),
                ForeColor = Color.FromArgb(52, 152, 219),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(20, 158),
                Size = new Size(360, 30)
            };
            var lblDouyin = new Label
            {
                Text = "抖音：26612276952",
                Font = new Font("微软雅黑", 10F),
                ForeColor = Color.FromArgb(230, 126, 34),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(20, 195),
                Size = new Size(360, 30)
            };
            var lblTech = new Label
            {
                Text = "C# .NET 8 + S7.Net Plus + ModbusTCP + ScottPlot + SQLite",
                Font = new Font("微软雅黑", 8.5F),
                ForeColor = Color.FromArgb(140, 160, 180),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(20, 235),
                Size = new Size(360, 25)
            };
            var btnOK = new Button
            {
                Text = "确  定",
                Font = new Font("微软雅黑", 9F, FontStyle.Bold),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Size = new Size(100, 34),
                Location = new Point(150, 280)
            };
            btnOK.FlatAppearance.BorderSize = 0;
            btnOK.Click += (s, ev) => aboutForm.DialogResult = DialogResult.OK;

            aboutForm.Controls.AddRange(new Control[] {
                lblTitle, lblVersion, panelLine, lblDev,
                lblWechat, lblDouyin, lblTech, btnOK
            });
            aboutForm.AcceptButton = btnOK;
            aboutForm.ShowDialog(this);
        }

        // ================================================================
        //  Designer 事件存根
        // ================================================================
        private void Btn_MouseEnter(object? sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                btn.Tag = btn.BackColor;
                // 使用更明显的悬停效果：加亮 30%
                int r = Math.Min(255, btn.BackColor.R + 40);
                int g = Math.Min(255, btn.BackColor.G + 40);
                int b = Math.Min(255, btn.BackColor.B + 40);
                btn.BackColor = Color.FromArgb(r, g, b);
                btn.FlatAppearance.BorderColor = Color.White;
                btn.FlatAppearance.BorderSize = 1;
            }
        }

        private void Btn_MouseLeave(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is Color originalColor)
            {
                btn.BackColor = originalColor;
                btn.FlatAppearance.BorderSize = 0;
            }
        }

        private void numInterval_ValueChanged(object? sender, EventArgs e) { /* 由 BtnStartMonitor_Click 读取 */ }
        private void MainForm_Resize(object? sender, EventArgs e) { /* Dock/Anchor 自动处理 */ }

        // ================================================================
        //  分类筛选
        // ================================================================
        private void CmbCategoryFilter_SelectedIndexChanged(object? sender, EventArgs e)
        {
            string selected = cmbCategoryFilter.SelectedItem?.ToString() ?? "全部";
            foreach (DataGridViewRow row in dgvMonitor.Rows)
            {
                if (row.IsNewRow) continue;
                if (selected == "全部")
                {
                    row.Visible = true;
                }
                else
                {
                    string cat = row.Cells["colCategory"].Value?.ToString() ?? "默认";
                    row.Visible = (cat == selected);
                }
            }
        }

        /// <summary>
        /// 刷新分类筛选下拉框（收集当前所有分类）
        /// </summary>
        private void RefreshCategoryFilter()
        {
            string currentSelection = cmbCategoryFilter.SelectedItem?.ToString() ?? "全部";
            var categories = new HashSet<string> { "全部" };
            foreach (DataGridViewRow row in dgvMonitor.Rows)
            {
                if (row.IsNewRow) continue;
                string cat = row.Cells["colCategory"].Value?.ToString() ?? "默认";
                if (!string.IsNullOrEmpty(cat)) categories.Add(cat);
            }
            cmbCategoryFilter.Items.Clear();
            cmbCategoryFilter.Items.AddRange(categories.OrderBy(c => c).ToArray());
            // 恢复之前的选择
            int idx = cmbCategoryFilter.Items.IndexOf(currentSelection);
            cmbCategoryFilter.SelectedIndex = idx >= 0 ? idx : 0;
        }

        // ================================================================
        //  变量自动保存
        // ================================================================

        /// <summary>
        /// 静默保存变量配置（不弹窗）
        /// </summary>
        private void SaveMonitorsQuiet()
        {
            try
            {
                var monitors = GetMonitorItems();
                _cfgSvc.SaveWithMonitors(
                    cmbCpuType.SelectedItem?.ToString() ?? "S7-1200",
                    txtIP.Text.Trim(),
                    (int)numRack.Value,
                    (int)numSlot.Value,
                    "S7",
                    502,
                    1,
                    monitors
                );
            }
            catch { /* 静默保存失败不影响操作 */ }
        }

        /// <summary>
        /// DataGridView 单元格值变化后自动保存并刷新分类
        /// </summary>
        private void DgvMonitor_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string colName = dgvMonitor.Columns[e.ColumnIndex].Name;
            // 只在分类列变化时刷新筛选器
            if (colName == "colCategory")
                RefreshCategoryFilter();
            // 自动保存
            SaveMonitorsQuiet();
        }

        /// <summary>
        /// ComboBox 列编辑后立即提交值
        /// </summary>
        private void DgvMonitor_CurrentCellDirtyStateChanged(object? sender, EventArgs e)
        {
            if (dgvMonitor.IsCurrentCellDirty && dgvMonitor.CurrentCell is DataGridViewComboBoxCell)
            {
                dgvMonitor.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void txtIP_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvMonitor_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lblRack_Click(object sender, EventArgs e)
        {

        }

        private void lblSlot_Click(object sender, EventArgs e)
        {

        }
    }
}
