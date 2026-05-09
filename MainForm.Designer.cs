using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace PLC_Monitor
{
    partial class MainForm
    {
        private IContainer components = null;

        // ===== 主 TabControl =====
        private TabControl tabMain;
        private TabPage tabHome;
        private TabPage tabRecording;
        private TabPage tabTrend;
        private TabPage tabRecipe;
        private TabPage tabUsers;
        private TabPage tabLogs;
        private TabPage tabCleanup;
        private TabPage tabLogicControl;
        private TabPage tabModbus;

        // ===== 主页 - 顶部连接栏 =====
        private Panel pnlConnectBar;
        private Panel pnlConnectRow1;
        private Panel pnlConnectRow2;
        private Label lblCpuType;
        private ComboBox cmbCpuType;
        private Label lblIP;
        private TextBox txtIP;
        private Label lblRack;
        private NumericUpDown numRack;
        private Label lblSlot;
        private NumericUpDown numSlot;
        private Panel panelStatus;
        private Label lblStatusText;
        private Button btnConnect;
        private Button btnDisconnect;
        private Button btnSaveConfig;
        private Button btnResetInterface;
        private Button btnAbout;

        // ===== 主页 - 中部分割 =====
        private SplitContainer splitMain;

        // ===== 主页 - 左侧监控面板 =====
        private GroupBox grpMonitor;
        private DataGridView dgvMonitor;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colAddr;
        private DataGridViewComboBoxColumn colType;
        private DataGridViewTextBoxColumn colValue;
        private DataGridViewComboBoxColumn colCategory;
        private DataGridViewTextBoxColumn colUnit;
        private DataGridViewTextBoxColumn colDesc;
        private Panel pnlBtnRow;
        private Button btnAddMonitor;
        private Button btnRemoveMonitor;
        private Button btnStartMonitor;
        private Button btnStopMonitor;
        private Label lblCategory;
        private ComboBox cmbCategoryFilter;
        private Label lblInterval;
        private NumericUpDown numInterval;

        // ===== 主页 - 右侧读写面板 =====
        private GroupBox grpIO;
        private Panel pnlIO;
        private GroupBox grpRead;
        private Label lblReadAddr;
        private TextBox txtReadAddr;
        private Label lblReadType;
        private ComboBox cmbReadType;
        private Button btnRead;
        private Label lblReadResult;
        private TextBox txtReadResult;
        private GroupBox grpWrite;
        private Label lblWriteAddr;
        private TextBox txtWriteAddr;
        private Label lblWriteType;
        private ComboBox cmbWriteType;
        private Label lblWriteValue;
        private TextBox txtWriteValue;
        private Button btnWrite;
        private Button btnReset;
        private GroupBox grpForce;
        private CheckBox chkForceInput;
        private Button btnReleaseForce;
        private Label lblForceTip;

        // ===== 主页 - 底部日志 =====
        private GroupBox grpLog;
        private Panel pnlLog;
        private RichTextBox rtbLog;
        private Button btnClearLog;

        // ===== 状态栏 =====
        private StatusStrip statusStrip;
        private ToolStripStatusLabel tsslConnection;
        private ToolStripStatusLabel tsslTime;
        private ToolStripStatusLabel tsslUser;
        private ToolStripButton tsbLogout;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            tabMain = new TabControl();
            tabHome = new TabPage();
            splitMain = new SplitContainer();
            grpMonitor = new GroupBox();
            dgvMonitor = new DataGridView();
            colName = new DataGridViewTextBoxColumn();
            colAddr = new DataGridViewTextBoxColumn();
            colType = new DataGridViewComboBoxColumn();
            colValue = new DataGridViewTextBoxColumn();
            colCategory = new DataGridViewComboBoxColumn();
            colUnit = new DataGridViewTextBoxColumn();
            colDesc = new DataGridViewTextBoxColumn();
            pnlBtnRow = new Panel();
            btnAddMonitor = new Button();
            btnRemoveMonitor = new Button();
            btnStartMonitor = new Button();
            btnStopMonitor = new Button();
            lblCategory = new Label();
            cmbCategoryFilter = new ComboBox();
            lblInterval = new Label();
            numInterval = new NumericUpDown();
            grpIO = new GroupBox();
            pnlIO = new Panel();
            grpRead = new GroupBox();
            lblReadAddr = new Label();
            txtReadAddr = new TextBox();
            lblReadType = new Label();
            cmbReadType = new ComboBox();
            btnRead = new Button();
            lblReadResult = new Label();
            txtReadResult = new TextBox();
            grpWrite = new GroupBox();
            lblWriteAddr = new Label();
            txtWriteAddr = new TextBox();
            lblWriteType = new Label();
            cmbWriteType = new ComboBox();
            lblWriteValue = new Label();
            txtWriteValue = new TextBox();
            btnWrite = new Button();
            btnReset = new Button();
            grpForce = new GroupBox();
            chkForceInput = new CheckBox();
            btnReleaseForce = new Button();
            lblForceTip = new Label();
            grpLog = new GroupBox();
            pnlLog = new Panel();
            rtbLog = new RichTextBox();
            btnClearLog = new Button();
            pnlConnectBar = new Panel();
            pnlConnectRow2 = new Panel();
            btnConnect = new Button();
            btnDisconnect = new Button();
            btnSaveConfig = new Button();
            btnResetInterface = new Button();
            btnAbout = new Button();
            pnlConnectRow1 = new Panel();
            lblCpuType = new Label();
            cmbCpuType = new ComboBox();
            lblIP = new Label();
            txtIP = new TextBox();
            lblRack = new Label();
            numRack = new NumericUpDown();
            lblSlot = new Label();
            numSlot = new NumericUpDown();
            panelStatus = new Panel();
            lblStatusText = new Label();
            tabModbus = new TabPage();
            tabRecording = new TabPage();
            tabTrend = new TabPage();
            tabRecipe = new TabPage();
            tabUsers = new TabPage();
            tabLogs = new TabPage();
            tabCleanup = new TabPage();
            tabLogicControl = new TabPage();
            statusStrip = new StatusStrip();
            tsslConnection = new ToolStripStatusLabel();
            tsslTime = new ToolStripStatusLabel();
            tsslUser = new ToolStripStatusLabel();
            tsbLogout = new ToolStripButton();
            tabMain.SuspendLayout();
            tabHome.SuspendLayout();
            ((ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            grpMonitor.SuspendLayout();
            ((ISupportInitialize)dgvMonitor).BeginInit();
            pnlBtnRow.SuspendLayout();
            ((ISupportInitialize)numInterval).BeginInit();
            grpIO.SuspendLayout();
            pnlIO.SuspendLayout();
            grpRead.SuspendLayout();
            grpWrite.SuspendLayout();
            grpForce.SuspendLayout();
            grpLog.SuspendLayout();
            pnlLog.SuspendLayout();
            pnlConnectBar.SuspendLayout();
            pnlConnectRow2.SuspendLayout();
            pnlConnectRow1.SuspendLayout();
            ((ISupportInitialize)numRack).BeginInit();
            ((ISupportInitialize)numSlot).BeginInit();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // tabMain
            // 
            tabMain.Controls.Add(tabHome);
            tabMain.Controls.Add(tabModbus);
            tabMain.Controls.Add(tabRecording);
            tabMain.Controls.Add(tabTrend);
            tabMain.Controls.Add(tabRecipe);
            tabMain.Controls.Add(tabUsers);
            tabMain.Controls.Add(tabLogs);
            tabMain.Controls.Add(tabCleanup);
            tabMain.Controls.Add(tabLogicControl);
            tabMain.Dock = DockStyle.Fill;
            tabMain.Font = new Font("微软雅黑", 9F);
            tabMain.Location = new Point(0, 0);
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(1100, 775);
            tabMain.TabIndex = 0;
            // 
            // tabHome
            // 
            tabHome.Controls.Add(splitMain);
            tabHome.Controls.Add(grpLog);
            tabHome.Controls.Add(pnlConnectBar);
            tabHome.Location = new Point(4, 29);
            tabHome.Name = "tabHome";
            tabHome.Padding = new Padding(3);
            tabHome.Size = new Size(1092, 742);
            tabHome.TabIndex = 0;
            tabHome.Text = "主页";
            tabHome.UseVisualStyleBackColor = true;
            // 
            // splitMain
            // 
            splitMain.BackColor = Color.FromArgb(237, 239, 244);
            splitMain.Dock = DockStyle.Fill;
            splitMain.Location = new Point(3, 83);
            splitMain.Name = "splitMain";
            // 
            // splitMain.Panel1
            // 
            splitMain.Panel1.BackColor = Color.FromArgb(237, 239, 244);
            splitMain.Panel1.Controls.Add(grpMonitor);
            splitMain.Panel1MinSize = 300;
            // 
            // splitMain.Panel2
            // 
            splitMain.Panel2.BackColor = Color.FromArgb(237, 239, 244);
            splitMain.Panel2.Controls.Add(grpIO);
            splitMain.Panel2MinSize = 300;
            splitMain.Size = new Size(1086, 495);
            splitMain.SplitterDistance = 763;
            splitMain.SplitterWidth = 6;
            splitMain.TabIndex = 0;
            // 
            // grpMonitor
            // 
            grpMonitor.BackColor = Color.FromArgb(237, 239, 244);
            grpMonitor.Controls.Add(dgvMonitor);
            grpMonitor.Controls.Add(pnlBtnRow);
            grpMonitor.Dock = DockStyle.Fill;
            grpMonitor.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            grpMonitor.ForeColor = Color.FromArgb(44, 62, 80);
            grpMonitor.Location = new Point(0, 0);
            grpMonitor.Name = "grpMonitor";
            grpMonitor.Padding = new Padding(4);
            grpMonitor.Size = new Size(763, 495);
            grpMonitor.TabIndex = 0;
            grpMonitor.TabStop = false;
            grpMonitor.Text = "📊 监控变量列表";
            // 
            // dgvMonitor
            // 
            dgvMonitor.AllowUserToAddRows = false;
            dgvMonitor.AllowUserToDeleteRows = false;
            dgvMonitor.BackgroundColor = Color.White;
            dgvMonitor.BorderStyle = BorderStyle.None;
            dgvMonitor.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvMonitor.ColumnHeadersHeight = 32;
            dgvMonitor.Columns.AddRange(new DataGridViewColumn[] { colName, colAddr, colType, colValue, colCategory, colUnit, colDesc });
            dgvMonitor.Dock = DockStyle.Fill;
            dgvMonitor.Font = new Font("微软雅黑", 9F);
            dgvMonitor.GridColor = Color.FromArgb(230, 230, 235);
            dgvMonitor.Location = new Point(4, 24);
            dgvMonitor.MultiSelect = false;
            dgvMonitor.Name = "dgvMonitor";
            dgvMonitor.RowHeadersVisible = false;
            dgvMonitor.RowHeadersWidth = 51;
            dgvMonitor.RowTemplate.Height = 28;
            dgvMonitor.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMonitor.Size = new Size(755, 419);
            dgvMonitor.TabIndex = 0;
            dgvMonitor.CellContentClick += dgvMonitor_CellContentClick;
            // 
            // colName
            // 
            colName.HeaderText = "变量名称";
            colName.MinimumWidth = 6;
            colName.Name = "colName";
            colName.Width = 125;
            // 
            // colAddr
            // 
            colAddr.HeaderText = "PLC地址";
            colAddr.MinimumWidth = 6;
            colAddr.Name = "colAddr";
            colAddr.Width = 125;
            // 
            // colType
            // 
            colType.FlatStyle = FlatStyle.Flat;
            colType.HeaderText = "数据类型";
            colType.Items.AddRange(new object[] { "Int16", "DInt", "Float", "Bool", "Byte", "Word", "DWord" });
            colType.MinimumWidth = 6;
            colType.Name = "colType";
            colType.Width = 70;
            // 
            // colValue
            // 
            colValue.HeaderText = "当前值";
            colValue.MinimumWidth = 6;
            colValue.Name = "colValue";
            colValue.Width = 70;
            // 
            // colCategory
            // 
            colCategory.FlatStyle = FlatStyle.Flat;
            colCategory.HeaderText = "分类";
            colCategory.Items.AddRange(new object[] { "默认", "输入", "输出", "中间标志", "模拟量", "计数器", "定时器" });
            colCategory.MinimumWidth = 6;
            colCategory.Name = "colCategory";
            colCategory.Width = 65;
            // 
            // colUnit
            // 
            colUnit.HeaderText = "单位";
            colUnit.MinimumWidth = 6;
            colUnit.Name = "colUnit";
            colUnit.Width = 45;
            // 
            // colDesc
            // 
            colDesc.HeaderText = "描述";
            colDesc.MinimumWidth = 6;
            colDesc.Name = "colDesc";
            colDesc.Width = 130;
            // 
            // pnlBtnRow
            // 
            pnlBtnRow.BackColor = Color.FromArgb(245, 247, 250);
            pnlBtnRow.Controls.Add(btnAddMonitor);
            pnlBtnRow.Controls.Add(btnRemoveMonitor);
            pnlBtnRow.Controls.Add(btnStartMonitor);
            pnlBtnRow.Controls.Add(btnStopMonitor);
            pnlBtnRow.Controls.Add(lblCategory);
            pnlBtnRow.Controls.Add(cmbCategoryFilter);
            pnlBtnRow.Controls.Add(lblInterval);
            pnlBtnRow.Controls.Add(numInterval);
            pnlBtnRow.Dock = DockStyle.Bottom;
            pnlBtnRow.Location = new Point(4, 443);
            pnlBtnRow.Name = "pnlBtnRow";
            pnlBtnRow.Padding = new Padding(2);
            pnlBtnRow.Size = new Size(755, 48);
            pnlBtnRow.TabIndex = 1;
            // 
            // btnAddMonitor
            // 
            btnAddMonitor.BackColor = Color.FromArgb(52, 152, 219);
            btnAddMonitor.Cursor = Cursors.Hand;
            btnAddMonitor.FlatStyle = FlatStyle.Flat;
            btnAddMonitor.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            btnAddMonitor.ForeColor = Color.White;
            btnAddMonitor.Location = new Point(4, 8);
            btnAddMonitor.Name = "btnAddMonitor";
            btnAddMonitor.Size = new Size(72, 32);
            btnAddMonitor.TabIndex = 0;
            btnAddMonitor.Text = "+ 添加";
            btnAddMonitor.UseVisualStyleBackColor = false;
            btnAddMonitor.Click += BtnAddMonitor_Click;
            btnAddMonitor.MouseEnter += Btn_MouseEnter;
            btnAddMonitor.MouseLeave += Btn_MouseLeave;
            // 
            // btnRemoveMonitor
            // 
            btnRemoveMonitor.BackColor = Color.FromArgb(149, 165, 166);
            btnRemoveMonitor.Cursor = Cursors.Hand;
            btnRemoveMonitor.FlatStyle = FlatStyle.Flat;
            btnRemoveMonitor.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            btnRemoveMonitor.ForeColor = Color.White;
            btnRemoveMonitor.Location = new Point(82, 8);
            btnRemoveMonitor.Name = "btnRemoveMonitor";
            btnRemoveMonitor.Size = new Size(72, 32);
            btnRemoveMonitor.TabIndex = 1;
            btnRemoveMonitor.Text = "- 删除";
            btnRemoveMonitor.UseVisualStyleBackColor = false;
            btnRemoveMonitor.Click += BtnRemoveMonitor_Click;
            btnRemoveMonitor.MouseEnter += Btn_MouseEnter;
            btnRemoveMonitor.MouseLeave += Btn_MouseLeave;
            // 
            // btnStartMonitor
            // 
            btnStartMonitor.BackColor = Color.FromArgb(46, 204, 113);
            btnStartMonitor.Cursor = Cursors.Hand;
            btnStartMonitor.FlatStyle = FlatStyle.Flat;
            btnStartMonitor.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            btnStartMonitor.ForeColor = Color.White;
            btnStartMonitor.Location = new Point(168, 8);
            btnStartMonitor.Name = "btnStartMonitor";
            btnStartMonitor.Size = new Size(80, 32);
            btnStartMonitor.TabIndex = 2;
            btnStartMonitor.Text = "▶ 开始";
            btnStartMonitor.UseVisualStyleBackColor = false;
            btnStartMonitor.Click += BtnStartMonitor_Click;
            btnStartMonitor.MouseEnter += Btn_MouseEnter;
            btnStartMonitor.MouseLeave += Btn_MouseLeave;
            // 
            // btnStopMonitor
            // 
            btnStopMonitor.BackColor = Color.FromArgb(231, 76, 60);
            btnStopMonitor.Cursor = Cursors.Hand;
            btnStopMonitor.Enabled = false;
            btnStopMonitor.FlatStyle = FlatStyle.Flat;
            btnStopMonitor.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            btnStopMonitor.ForeColor = Color.White;
            btnStopMonitor.Location = new Point(254, 8);
            btnStopMonitor.Name = "btnStopMonitor";
            btnStopMonitor.Size = new Size(80, 32);
            btnStopMonitor.TabIndex = 3;
            btnStopMonitor.Text = "■ 停止";
            btnStopMonitor.UseVisualStyleBackColor = false;
            btnStopMonitor.Click += BtnStopMonitor_Click;
            btnStopMonitor.MouseEnter += Btn_MouseEnter;
            btnStopMonitor.MouseLeave += Btn_MouseLeave;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("微软雅黑", 8.5F);
            lblCategory.ForeColor = Color.FromArgb(100, 100, 120);
            lblCategory.Location = new Point(345, 16);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(43, 20);
            lblCategory.TabIndex = 4;
            lblCategory.Text = "分类:";
            // 
            // cmbCategoryFilter
            // 
            cmbCategoryFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategoryFilter.FlatStyle = FlatStyle.Flat;
            cmbCategoryFilter.Font = new Font("微软雅黑", 8.5F);
            cmbCategoryFilter.Items.AddRange(new object[] { "全部" });
            cmbCategoryFilter.Location = new Point(382, 12);
            cmbCategoryFilter.Name = "cmbCategoryFilter";
            cmbCategoryFilter.Size = new Size(65, 28);
            cmbCategoryFilter.TabIndex = 5;
            cmbCategoryFilter.SelectedIndexChanged += CmbCategoryFilter_SelectedIndexChanged;
            // 
            // lblInterval
            // 
            lblInterval.Font = new Font("微软雅黑", 8.5F);
            lblInterval.ForeColor = Color.FromArgb(100, 100, 120);
            lblInterval.Location = new Point(0, 0);
            lblInterval.Name = "lblInterval";
            lblInterval.Size = new Size(0, 0);
            lblInterval.TabIndex = 6;
            lblInterval.Visible = false;
            // 
            // numInterval
            // 
            numInterval.BorderStyle = BorderStyle.FixedSingle;
            numInterval.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            numInterval.Location = new Point(0, 0);
            numInterval.Maximum = new decimal(new int[] { 60000, 0, 0, 0 });
            numInterval.Minimum = new decimal(new int[] { 200, 0, 0, 0 });
            numInterval.Name = "numInterval";
            numInterval.Size = new Size(0, 27);
            numInterval.TabIndex = 7;
            numInterval.Value = new decimal(new int[] { 1000, 0, 0, 0 });
            numInterval.Visible = false;
            numInterval.ValueChanged += numInterval_ValueChanged;
            // 
            // grpIO
            // 
            grpIO.BackColor = Color.FromArgb(237, 239, 244);
            grpIO.Controls.Add(pnlIO);
            grpIO.Dock = DockStyle.Fill;
            grpIO.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            grpIO.ForeColor = Color.FromArgb(44, 62, 80);
            grpIO.Location = new Point(0, 0);
            grpIO.Name = "grpIO";
            grpIO.Padding = new Padding(4);
            grpIO.Size = new Size(317, 495);
            grpIO.TabIndex = 0;
            grpIO.TabStop = false;
            grpIO.Text = "🔧 数据读写面板";
            // 
            // pnlIO
            // 
            pnlIO.BackColor = Color.FromArgb(237, 239, 244);
            pnlIO.Controls.Add(grpRead);
            pnlIO.Controls.Add(grpWrite);
            pnlIO.Controls.Add(grpForce);
            pnlIO.Dock = DockStyle.Fill;
            pnlIO.Location = new Point(4, 24);
            pnlIO.Name = "pnlIO";
            pnlIO.Padding = new Padding(4);
            pnlIO.Size = new Size(309, 467);
            pnlIO.TabIndex = 0;
            // 
            // grpRead
            // 
            grpRead.BackColor = Color.White;
            grpRead.Controls.Add(lblReadAddr);
            grpRead.Controls.Add(txtReadAddr);
            grpRead.Controls.Add(lblReadType);
            grpRead.Controls.Add(cmbReadType);
            grpRead.Controls.Add(btnRead);
            grpRead.Controls.Add(lblReadResult);
            grpRead.Controls.Add(txtReadResult);
            grpRead.FlatStyle = FlatStyle.Flat;
            grpRead.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            grpRead.ForeColor = Color.FromArgb(44, 62, 80);
            grpRead.Location = new Point(4, 4);
            grpRead.Name = "grpRead";
            grpRead.Size = new Size(300, 130);
            grpRead.TabIndex = 0;
            grpRead.TabStop = false;
            grpRead.Text = "读取数据";
            // 
            // lblReadAddr
            // 
            lblReadAddr.Location = new Point(12, 28);
            lblReadAddr.Name = "lblReadAddr";
            lblReadAddr.Size = new Size(40, 20);
            lblReadAddr.TabIndex = 0;
            lblReadAddr.Text = "地址";
            // 
            // txtReadAddr
            // 
            txtReadAddr.BorderStyle = BorderStyle.FixedSingle;
            txtReadAddr.Font = new Font("Consolas", 9F);
            txtReadAddr.Location = new Point(55, 26);
            txtReadAddr.Name = "txtReadAddr";
            txtReadAddr.Size = new Size(120, 25);
            txtReadAddr.TabIndex = 1;
            txtReadAddr.Text = "DB1.DBW0";
            // 
            // lblReadType
            // 
            lblReadType.Location = new Point(12, 58);
            lblReadType.Name = "lblReadType";
            lblReadType.Size = new Size(40, 20);
            lblReadType.TabIndex = 2;
            lblReadType.Text = "类型";
            // 
            // cmbReadType
            // 
            cmbReadType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbReadType.FlatStyle = FlatStyle.Flat;
            cmbReadType.Items.AddRange(new object[] { "Int16 (整数)", "DInt (有符号32位)", "Float (浮点)", "Bool (位)", "Byte (字节)", "Word (无符号16位)", "DWord (无符号32位)" });
            cmbReadType.Location = new Point(55, 56);
            cmbReadType.Name = "cmbReadType";
            cmbReadType.Size = new Size(120, 27);
            cmbReadType.TabIndex = 3;
            // 
            // btnRead
            // 
            btnRead.BackColor = Color.FromArgb(46, 204, 113);
            btnRead.Cursor = Cursors.Hand;
            btnRead.FlatStyle = FlatStyle.Flat;
            btnRead.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            btnRead.ForeColor = Color.White;
            btnRead.Location = new Point(185, 54);
            btnRead.Name = "btnRead";
            btnRead.Size = new Size(80, 28);
            btnRead.TabIndex = 0;
            btnRead.Text = "读 取";
            btnRead.UseVisualStyleBackColor = false;
            btnRead.Click += BtnRead_Click;
            btnRead.MouseEnter += Btn_MouseEnter;
            btnRead.MouseLeave += Btn_MouseLeave;
            // 
            // lblReadResult
            // 
            lblReadResult.Location = new Point(12, 90);
            lblReadResult.Name = "lblReadResult";
            lblReadResult.Size = new Size(40, 20);
            lblReadResult.TabIndex = 4;
            lblReadResult.Text = "结果";
            // 
            // txtReadResult
            // 
            txtReadResult.BorderStyle = BorderStyle.FixedSingle;
            txtReadResult.Font = new Font("Consolas", 11F, FontStyle.Bold);
            txtReadResult.ForeColor = Color.FromArgb(46, 204, 113);
            txtReadResult.Location = new Point(55, 88);
            txtReadResult.Name = "txtReadResult";
            txtReadResult.ReadOnly = true;
            txtReadResult.Size = new Size(230, 29);
            txtReadResult.TabIndex = 5;
            // 
            // grpWrite
            // 
            grpWrite.BackColor = Color.White;
            grpWrite.Controls.Add(lblWriteAddr);
            grpWrite.Controls.Add(txtWriteAddr);
            grpWrite.Controls.Add(lblWriteType);
            grpWrite.Controls.Add(cmbWriteType);
            grpWrite.Controls.Add(lblWriteValue);
            grpWrite.Controls.Add(txtWriteValue);
            grpWrite.Controls.Add(btnWrite);
            grpWrite.Controls.Add(btnReset);
            grpWrite.FlatStyle = FlatStyle.Flat;
            grpWrite.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            grpWrite.ForeColor = Color.FromArgb(44, 62, 80);
            grpWrite.Location = new Point(3, 140);
            grpWrite.Name = "grpWrite";
            grpWrite.Size = new Size(300, 130);
            grpWrite.TabIndex = 1;
            grpWrite.TabStop = false;
            grpWrite.Text = "写入数据";
            // 
            // lblWriteAddr
            // 
            lblWriteAddr.Location = new Point(12, 28);
            lblWriteAddr.Name = "lblWriteAddr";
            lblWriteAddr.Size = new Size(40, 20);
            lblWriteAddr.TabIndex = 0;
            lblWriteAddr.Text = "地址";
            // 
            // txtWriteAddr
            // 
            txtWriteAddr.BorderStyle = BorderStyle.FixedSingle;
            txtWriteAddr.Font = new Font("Consolas", 9F);
            txtWriteAddr.Location = new Point(55, 26);
            txtWriteAddr.Name = "txtWriteAddr";
            txtWriteAddr.Size = new Size(120, 25);
            txtWriteAddr.TabIndex = 1;
            txtWriteAddr.Text = "DB1.DBW0";
            // 
            // lblWriteType
            // 
            lblWriteType.Location = new Point(12, 58);
            lblWriteType.Name = "lblWriteType";
            lblWriteType.Size = new Size(40, 20);
            lblWriteType.TabIndex = 2;
            lblWriteType.Text = "类型";
            // 
            // cmbWriteType
            // 
            cmbWriteType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbWriteType.FlatStyle = FlatStyle.Flat;
            cmbWriteType.Items.AddRange(new object[] { "Int16 (整数)", "DInt (有符号32位)", "Float (浮点)", "Bool (位)", "Byte (字节)", "Word (无符号16位)", "DWord (无符号32位)" });
            cmbWriteType.Location = new Point(55, 56);
            cmbWriteType.Name = "cmbWriteType";
            cmbWriteType.Size = new Size(120, 27);
            cmbWriteType.TabIndex = 3;
            // 
            // lblWriteValue
            // 
            lblWriteValue.Location = new Point(12, 90);
            lblWriteValue.Name = "lblWriteValue";
            lblWriteValue.Size = new Size(40, 20);
            lblWriteValue.TabIndex = 4;
            lblWriteValue.Text = "数值";
            // 
            // txtWriteValue
            // 
            txtWriteValue.BorderStyle = BorderStyle.FixedSingle;
            txtWriteValue.Font = new Font("Consolas", 9F);
            txtWriteValue.Location = new Point(55, 88);
            txtWriteValue.Name = "txtWriteValue";
            txtWriteValue.Size = new Size(100, 25);
            txtWriteValue.TabIndex = 5;
            // 
            // btnWrite
            // 
            btnWrite.BackColor = Color.FromArgb(230, 126, 34);
            btnWrite.Cursor = Cursors.Hand;
            btnWrite.FlatStyle = FlatStyle.Flat;
            btnWrite.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            btnWrite.ForeColor = Color.White;
            btnWrite.Location = new Point(181, 56);
            btnWrite.Name = "btnWrite";
            btnWrite.Size = new Size(59, 28);
            btnWrite.TabIndex = 0;
            btnWrite.Text = "写 入";
            btnWrite.UseVisualStyleBackColor = false;
            btnWrite.Click += BtnWrite_Click;
            btnWrite.MouseEnter += Btn_MouseEnter;
            btnWrite.MouseLeave += Btn_MouseLeave;
            // 
            // btnReset
            // 
            btnReset.BackColor = Color.FromArgb(149, 165, 166);
            btnReset.Cursor = Cursors.Hand;
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            btnReset.ForeColor = Color.White;
            btnReset.Location = new Point(240, 56);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(55, 28);
            btnReset.TabIndex = 1;
            btnReset.Text = "复 位";
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += btnReset_Click;
            btnReset.MouseEnter += Btn_MouseEnter;
            btnReset.MouseLeave += Btn_MouseLeave;
            // 
            // grpForce
            // 
            grpForce.BackColor = Color.White;
            grpForce.Controls.Add(chkForceInput);
            grpForce.Controls.Add(btnReleaseForce);
            grpForce.Controls.Add(lblForceTip);
            grpForce.FlatStyle = FlatStyle.Flat;
            grpForce.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            grpForce.ForeColor = Color.FromArgb(44, 62, 80);
            grpForce.Location = new Point(0, 276);
            grpForce.Name = "grpForce";
            grpForce.Size = new Size(304, 80);
            grpForce.TabIndex = 2;
            grpForce.TabStop = false;
            grpForce.Text = "强制控制";
            // 
            // chkForceInput
            // 
            chkForceInput.Appearance = Appearance.Button;
            chkForceInput.BackColor = Color.FromArgb(149, 165, 166);
            chkForceInput.Cursor = Cursors.Hand;
            chkForceInput.FlatStyle = FlatStyle.Flat;
            chkForceInput.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            chkForceInput.ForeColor = Color.White;
            chkForceInput.Location = new Point(12, 31);
            chkForceInput.Name = "chkForceInput";
            chkForceInput.Size = new Size(130, 28);
            chkForceInput.TabIndex = 0;
            chkForceInput.Text = "🔓 强制I点关";
            chkForceInput.TextAlign = ContentAlignment.MiddleCenter;
            chkForceInput.UseVisualStyleBackColor = false;
            chkForceInput.CheckedChanged += ChkForceInput_CheckedChanged;
            chkForceInput.MouseEnter += Btn_MouseEnter;
            chkForceInput.MouseLeave += Btn_MouseLeave;
            // 
            // btnReleaseForce
            // 
            btnReleaseForce.BackColor = Color.FromArgb(192, 57, 43);
            btnReleaseForce.Cursor = Cursors.Hand;
            btnReleaseForce.FlatStyle = FlatStyle.Flat;
            btnReleaseForce.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            btnReleaseForce.ForeColor = Color.White;
            btnReleaseForce.Location = new Point(150, 30);
            btnReleaseForce.Name = "btnReleaseForce";
            btnReleaseForce.Size = new Size(130, 28);
            btnReleaseForce.TabIndex = 0;
            btnReleaseForce.Text = "释放全部强制";
            btnReleaseForce.UseVisualStyleBackColor = false;
            btnReleaseForce.Click += BtnReleaseForce_Click;
            btnReleaseForce.MouseEnter += Btn_MouseEnter;
            btnReleaseForce.MouseLeave += Btn_MouseLeave;
            // 
            // lblForceTip
            // 
            lblForceTip.Font = new Font("微软雅黑", 8F);
            lblForceTip.ForeColor = Color.FromArgb(100, 100, 120);
            lblForceTip.Location = new Point(300, 20);
            lblForceTip.Name = "lblForceTip";
            lblForceTip.Size = new Size(200, 40);
            lblForceTip.TabIndex = 1;
            lblForceTip.Text = "强制I点可通过高频写入覆盖物理输入信号";
            // 
            // grpLog
            // 
            grpLog.BackColor = Color.FromArgb(237, 239, 244);
            grpLog.Controls.Add(pnlLog);
            grpLog.Dock = DockStyle.Bottom;
            grpLog.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            grpLog.ForeColor = Color.FromArgb(44, 62, 80);
            grpLog.Location = new Point(3, 578);
            grpLog.Name = "grpLog";
            grpLog.Size = new Size(1086, 161);
            grpLog.TabIndex = 1;
            grpLog.TabStop = false;
            grpLog.Text = "📋 运行日志";
            // 
            // pnlLog
            // 
            pnlLog.BackColor = Color.FromArgb(30, 30, 46);
            pnlLog.Controls.Add(rtbLog);
            pnlLog.Controls.Add(btnClearLog);
            pnlLog.Dock = DockStyle.Fill;
            pnlLog.Location = new Point(3, 23);
            pnlLog.Name = "pnlLog";
            pnlLog.Size = new Size(1080, 135);
            pnlLog.TabIndex = 0;
            // 
            // rtbLog
            // 
            rtbLog.BackColor = Color.FromArgb(24, 24, 36);
            rtbLog.BorderStyle = BorderStyle.None;
            rtbLog.Dock = DockStyle.Fill;
            rtbLog.Font = new Font("Consolas", 9F);
            rtbLog.ForeColor = Color.FromArgb(80, 250, 123);
            rtbLog.Location = new Point(0, 0);
            rtbLog.Name = "rtbLog";
            rtbLog.ReadOnly = true;
            rtbLog.Size = new Size(1000, 135);
            rtbLog.TabIndex = 0;
            rtbLog.Text = "";
            // 
            // btnClearLog
            // 
            btnClearLog.BackColor = Color.FromArgb(231, 76, 60);
            btnClearLog.Dock = DockStyle.Right;
            btnClearLog.FlatStyle = FlatStyle.Flat;
            btnClearLog.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            btnClearLog.ForeColor = Color.White;
            btnClearLog.Location = new Point(1000, 0);
            btnClearLog.Name = "btnClearLog";
            btnClearLog.Size = new Size(80, 135);
            btnClearLog.TabIndex = 1;
            btnClearLog.Text = "清空日志";
            btnClearLog.UseVisualStyleBackColor = false;
            btnClearLog.Click += BtnClearLog_Click;
            btnClearLog.MouseEnter += Btn_MouseEnter;
            btnClearLog.MouseLeave += Btn_MouseLeave;
            // 
            // pnlConnectBar
            // 
            pnlConnectBar.BackColor = Color.FromArgb(44, 62, 80);
            pnlConnectBar.Controls.Add(pnlConnectRow2);
            pnlConnectBar.Controls.Add(pnlConnectRow1);
            pnlConnectBar.Dock = DockStyle.Top;
            pnlConnectBar.Location = new Point(3, 3);
            pnlConnectBar.Name = "pnlConnectBar";
            pnlConnectBar.Size = new Size(1086, 80);
            pnlConnectBar.TabIndex = 0;
            // 
            // pnlConnectRow2
            // 
            pnlConnectRow2.BackColor = Color.Transparent;
            pnlConnectRow2.Controls.Add(btnConnect);
            pnlConnectRow2.Controls.Add(btnDisconnect);
            pnlConnectRow2.Controls.Add(btnSaveConfig);
            pnlConnectRow2.Controls.Add(btnResetInterface);
            pnlConnectRow2.Controls.Add(btnAbout);
            pnlConnectRow2.Dock = DockStyle.Bottom;
            pnlConnectRow2.Location = new Point(0, 44);
            pnlConnectRow2.Name = "pnlConnectRow2";
            pnlConnectRow2.Padding = new Padding(10, 0, 10, 0);
            pnlConnectRow2.Size = new Size(1086, 36);
            pnlConnectRow2.TabIndex = 1;
            // 
            // btnConnect
            // 
            btnConnect.BackColor = Color.FromArgb(46, 204, 113);
            btnConnect.Cursor = Cursors.Hand;
            btnConnect.FlatStyle = FlatStyle.Flat;
            btnConnect.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            btnConnect.ForeColor = Color.White;
            btnConnect.Location = new Point(10, 3);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(80, 28);
            btnConnect.TabIndex = 0;
            btnConnect.Text = "连  接";
            btnConnect.UseVisualStyleBackColor = false;
            btnConnect.Click += BtnConnect_Click;
            btnConnect.MouseEnter += Btn_MouseEnter;
            btnConnect.MouseLeave += Btn_MouseLeave;
            // 
            // btnDisconnect
            // 
            btnDisconnect.BackColor = Color.FromArgb(231, 76, 60);
            btnDisconnect.Cursor = Cursors.Hand;
            btnDisconnect.Enabled = false;
            btnDisconnect.FlatStyle = FlatStyle.Flat;
            btnDisconnect.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            btnDisconnect.ForeColor = Color.White;
            btnDisconnect.Location = new Point(98, 3);
            btnDisconnect.Name = "btnDisconnect";
            btnDisconnect.Size = new Size(80, 28);
            btnDisconnect.TabIndex = 1;
            btnDisconnect.Text = "断  开";
            btnDisconnect.UseVisualStyleBackColor = false;
            btnDisconnect.Click += BtnDisconnect_Click;
            btnDisconnect.MouseEnter += Btn_MouseEnter;
            btnDisconnect.MouseLeave += Btn_MouseLeave;
            // 
            // btnSaveConfig
            // 
            btnSaveConfig.BackColor = Color.FromArgb(52, 152, 219);
            btnSaveConfig.Cursor = Cursors.Hand;
            btnSaveConfig.FlatStyle = FlatStyle.Flat;
            btnSaveConfig.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            btnSaveConfig.ForeColor = Color.White;
            btnSaveConfig.Location = new Point(186, 3);
            btnSaveConfig.Name = "btnSaveConfig";
            btnSaveConfig.Size = new Size(80, 28);
            btnSaveConfig.TabIndex = 2;
            btnSaveConfig.Text = "保存参数";
            btnSaveConfig.UseVisualStyleBackColor = false;
            btnSaveConfig.Click += btnSaveConfig_Click;
            btnSaveConfig.MouseEnter += Btn_MouseEnter;
            btnSaveConfig.MouseLeave += Btn_MouseLeave;
            // 
            // btnResetInterface
            // 
            btnResetInterface.BackColor = Color.FromArgb(52, 73, 94);
            btnResetInterface.Cursor = Cursors.Hand;
            btnResetInterface.FlatStyle = FlatStyle.Flat;
            btnResetInterface.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            btnResetInterface.ForeColor = Color.White;
            btnResetInterface.Location = new Point(274, 3);
            btnResetInterface.Name = "btnResetInterface";
            btnResetInterface.Size = new Size(80, 28);
            btnResetInterface.TabIndex = 3;
            btnResetInterface.Text = "重置界面";
            btnResetInterface.UseVisualStyleBackColor = false;
            btnResetInterface.Click += btnResetInterface_Click;
            btnResetInterface.MouseEnter += Btn_MouseEnter;
            btnResetInterface.MouseLeave += Btn_MouseLeave;
            // 
            // btnAbout
            // 
            btnAbout.BackColor = Color.FromArgb(127, 140, 141);
            btnAbout.Cursor = Cursors.Hand;
            btnAbout.FlatStyle = FlatStyle.Flat;
            btnAbout.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            btnAbout.ForeColor = Color.White;
            btnAbout.Location = new Point(362, 3);
            btnAbout.Name = "btnAbout";
            btnAbout.Size = new Size(70, 28);
            btnAbout.TabIndex = 4;
            btnAbout.Text = "关  于";
            btnAbout.UseVisualStyleBackColor = false;
            btnAbout.Click += BtnAbout_Click;
            btnAbout.MouseEnter += Btn_MouseEnter;
            btnAbout.MouseLeave += Btn_MouseLeave;
            // 
            // pnlConnectRow1
            // 
            pnlConnectRow1.BackColor = Color.Transparent;
            pnlConnectRow1.Controls.Add(lblCpuType);
            pnlConnectRow1.Controls.Add(cmbCpuType);
            pnlConnectRow1.Controls.Add(lblIP);
            pnlConnectRow1.Controls.Add(txtIP);
            pnlConnectRow1.Controls.Add(lblRack);
            pnlConnectRow1.Controls.Add(numRack);
            pnlConnectRow1.Controls.Add(lblSlot);
            pnlConnectRow1.Controls.Add(numSlot);
            pnlConnectRow1.Controls.Add(panelStatus);
            pnlConnectRow1.Controls.Add(lblStatusText);
            pnlConnectRow1.Dock = DockStyle.Top;
            pnlConnectRow1.Location = new Point(0, 0);
            pnlConnectRow1.Name = "pnlConnectRow1";
            pnlConnectRow1.Padding = new Padding(10, 0, 10, 0);
            pnlConnectRow1.Size = new Size(1086, 40);
            pnlConnectRow1.TabIndex = 0;
            // 
            // lblCpuType
            // 
            lblCpuType.AutoSize = true;
            lblCpuType.Font = new Font("微软雅黑", 9F);
            lblCpuType.ForeColor = Color.FromArgb(180, 180, 200);
            lblCpuType.Location = new Point(10, 10);
            lblCpuType.Name = "lblCpuType";
            lblCpuType.Size = new Size(66, 20);
            lblCpuType.TabIndex = 0;
            lblCpuType.Text = "PLC型号";
            // 
            // cmbCpuType
            // 
            cmbCpuType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCpuType.FlatStyle = FlatStyle.Flat;
            cmbCpuType.Items.AddRange(new object[] { "S7-1200", "S7-1500", "S7-300", "S7-400" });
            cmbCpuType.Location = new Point(80, 7);
            cmbCpuType.Name = "cmbCpuType";
            cmbCpuType.Size = new Size(110, 28);
            cmbCpuType.TabIndex = 1;
            // 
            // lblIP
            // 
            lblIP.AutoSize = true;
            lblIP.Font = new Font("微软雅黑", 9F);
            lblIP.ForeColor = Color.FromArgb(180, 180, 200);
            lblIP.Location = new Point(195, 10);
            lblIP.Name = "lblIP";
            lblIP.Size = new Size(52, 20);
            lblIP.TabIndex = 2;
            lblIP.Text = "IP地址";
            // 
            // txtIP
            // 
            txtIP.BorderStyle = BorderStyle.FixedSingle;
            txtIP.Font = new Font("Consolas", 10F);
            txtIP.Location = new Point(251, 7);
            txtIP.Name = "txtIP";
            txtIP.Size = new Size(141, 27);
            txtIP.TabIndex = 3;
            txtIP.Text = "192.168.0.1";
            txtIP.TextChanged += txtIP_TextChanged;
            // 
            // lblRack
            // 
            lblRack.AutoSize = true;
            lblRack.Font = new Font("微软雅黑", 9F);
            lblRack.ForeColor = Color.FromArgb(180, 180, 200);
            lblRack.Location = new Point(407, 10);
            lblRack.Name = "lblRack";
            lblRack.Size = new Size(39, 20);
            lblRack.TabIndex = 4;
            lblRack.Text = "机架";
            lblRack.Click += lblRack_Click;
            // 
            // numRack
            // 
            numRack.BorderStyle = BorderStyle.FixedSingle;
            numRack.Location = new Point(452, 7);
            numRack.Maximum = new decimal(new int[] { 7, 0, 0, 0 });
            numRack.Name = "numRack";
            numRack.Size = new Size(50, 27);
            numRack.TabIndex = 5;
            // 
            // lblSlot
            // 
            lblSlot.AutoSize = true;
            lblSlot.Font = new Font("微软雅黑", 9F);
            lblSlot.ForeColor = Color.FromArgb(180, 180, 200);
            lblSlot.Location = new Point(508, 10);
            lblSlot.Name = "lblSlot";
            lblSlot.Size = new Size(24, 20);
            lblSlot.TabIndex = 6;
            lblSlot.Text = "槽";
            lblSlot.Click += lblSlot_Click;
            // 
            // numSlot
            // 
            numSlot.BorderStyle = BorderStyle.FixedSingle;
            numSlot.Location = new Point(538, 7);
            numSlot.Maximum = new decimal(new int[] { 31, 0, 0, 0 });
            numSlot.Name = "numSlot";
            numSlot.Size = new Size(50, 27);
            numSlot.TabIndex = 7;
            numSlot.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // panelStatus
            // 
            panelStatus.BackColor = Color.Gray;
            panelStatus.Location = new Point(600, 12);
            panelStatus.Name = "panelStatus";
            panelStatus.Size = new Size(16, 16);
            panelStatus.TabIndex = 8;
            // 
            // lblStatusText
            // 
            lblStatusText.AutoSize = true;
            lblStatusText.Font = new Font("微软雅黑", 9F);
            lblStatusText.ForeColor = Color.FromArgb(180, 180, 200);
            lblStatusText.Location = new Point(622, 10);
            lblStatusText.Name = "lblStatusText";
            lblStatusText.Size = new Size(54, 20);
            lblStatusText.TabIndex = 9;
            lblStatusText.Text = "未连接";
            // 
            // tabModbus
            // 
            tabModbus.Location = new Point(4, 29);
            tabModbus.Name = "tabModbus";
            tabModbus.Padding = new Padding(3);
            tabModbus.Size = new Size(1092, 742);
            tabModbus.TabIndex = 8;
            tabModbus.Text = "Modbus TCP";
            tabModbus.UseVisualStyleBackColor = true;
            // 
            // tabRecording
            // 
            tabRecording.Location = new Point(4, 29);
            tabRecording.Name = "tabRecording";
            tabRecording.Size = new Size(1092, 742);
            tabRecording.TabIndex = 1;
            tabRecording.Text = "数据记录";
            tabRecording.UseVisualStyleBackColor = true;
            // 
            // tabTrend
            // 
            tabTrend.Location = new Point(4, 29);
            tabTrend.Name = "tabTrend";
            tabTrend.Size = new Size(1092, 742);
            tabTrend.TabIndex = 2;
            tabTrend.Text = "趋势曲线";
            tabTrend.UseVisualStyleBackColor = true;
            // 
            // tabRecipe
            // 
            tabRecipe.Location = new Point(4, 29);
            tabRecipe.Name = "tabRecipe";
            tabRecipe.Size = new Size(1092, 742);
            tabRecipe.TabIndex = 3;
            tabRecipe.Text = "配方管理";
            tabRecipe.UseVisualStyleBackColor = true;
            // 
            // tabUsers
            // 
            tabUsers.Location = new Point(4, 29);
            tabUsers.Name = "tabUsers";
            tabUsers.Size = new Size(1092, 742);
            tabUsers.TabIndex = 4;
            tabUsers.Text = "用户管理";
            tabUsers.UseVisualStyleBackColor = true;
            // 
            // tabLogs
            // 
            tabLogs.Location = new Point(4, 29);
            tabLogs.Name = "tabLogs";
            tabLogs.Size = new Size(1092, 742);
            tabLogs.TabIndex = 5;
            tabLogs.Text = "操作日志";
            tabLogs.UseVisualStyleBackColor = true;
            // 
            // tabCleanup
            // 
            tabCleanup.Location = new Point(4, 29);
            tabCleanup.Name = "tabCleanup";
            tabCleanup.Size = new Size(1092, 742);
            tabCleanup.TabIndex = 6;
            tabCleanup.Text = "数据清洗";
            tabCleanup.UseVisualStyleBackColor = true;
            // 
            // tabLogicControl
            // 
            tabLogicControl.Location = new Point(4, 29);
            tabLogicControl.Name = "tabLogicControl";
            tabLogicControl.Size = new Size(1092, 742);
            tabLogicControl.TabIndex = 7;
            tabLogicControl.Text = "逻辑控制";
            tabLogicControl.UseVisualStyleBackColor = true;
            // 
            // statusStrip
            // 
            statusStrip.BackColor = Color.FromArgb(30, 30, 46);
            statusStrip.ImageScalingSize = new Size(20, 20);
            statusStrip.Items.AddRange(new ToolStripItem[] { tsslConnection, tsslTime, tsslUser, tsbLogout });
            statusStrip.Location = new Point(0, 749);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(1100, 26);
            statusStrip.TabIndex = 0;
            // 
            // tsslConnection
            // 
            tsslConnection.Font = new Font("微软雅黑", 9F);
            tsslConnection.ForeColor = Color.Gray;
            tsslConnection.Name = "tsslConnection";
            tsslConnection.Size = new Size(68, 20);
            tsslConnection.Text = "● 未连接";
            // 
            // tsslTime
            // 
            tsslTime.Font = new Font("微软雅黑", 9F);
            tsslTime.ForeColor = Color.FromArgb(180, 180, 200);
            tsslTime.Name = "tsslTime";
            tsslTime.Size = new Size(920, 20);
            tsslTime.Spring = true;
            tsslTime.TextAlign = ContentAlignment.MiddleRight;
            // 
            // tsslUser
            // 
            tsslUser.Font = new Font("微软雅黑", 9F);
            tsslUser.ForeColor = Color.FromArgb(180, 180, 200);
            tsslUser.Name = "tsslUser";
            tsslUser.Size = new Size(54, 20);
            tsslUser.Text = "未登录";
            tsslUser.TextAlign = ContentAlignment.MiddleRight;
            // 
            // tsbLogout
            // 
            tsbLogout.Font = new Font("微软雅黑", 9F);
            tsbLogout.ForeColor = Color.FromArgb(52, 152, 219);
            tsbLogout.Name = "tsbLogout";
            tsbLogout.Size = new Size(43, 24);
            tsbLogout.Text = "登出";
            tsbLogout.Click += BtnLogout_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(237, 239, 244);
            ClientSize = new Size(1100, 775);
            Controls.Add(statusStrip);
            Controls.Add(tabMain);
            Font = new Font("微软雅黑", 9F);
            MinimumSize = new Size(900, 600);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "西门子 S7 PLC 上位机监控程序  v3.0";
            FormClosing += MainForm_FormClosing;
            Load += MainForm_Load;
            Resize += MainForm_Resize;
            tabMain.ResumeLayout(false);
            tabHome.ResumeLayout(false);
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            grpMonitor.ResumeLayout(false);
            ((ISupportInitialize)dgvMonitor).EndInit();
            pnlBtnRow.ResumeLayout(false);
            pnlBtnRow.PerformLayout();
            ((ISupportInitialize)numInterval).EndInit();
            grpIO.ResumeLayout(false);
            pnlIO.ResumeLayout(false);
            grpRead.ResumeLayout(false);
            grpRead.PerformLayout();
            grpWrite.ResumeLayout(false);
            grpWrite.PerformLayout();
            grpForce.ResumeLayout(false);
            grpLog.ResumeLayout(false);
            pnlLog.ResumeLayout(false);
            pnlConnectBar.ResumeLayout(false);
            pnlConnectRow2.ResumeLayout(false);
            pnlConnectRow1.ResumeLayout(false);
            pnlConnectRow1.PerformLayout();
            ((ISupportInitialize)numRack).EndInit();
            ((ISupportInitialize)numSlot).EndInit();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
