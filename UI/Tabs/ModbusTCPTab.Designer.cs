namespace PLC_Monitor.UI.Tabs;

partial class ModbusTCPTab
{
    private System.ComponentModel.IContainer components = null;

    #region 组件设计器生成的代码

    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        panelMain = new Panel();
        pnlRW = new GroupBox();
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
        btnResetWrite = new Button();
        lblWriteStatus = new Label();
        txtWriteStatus = new TextBox();
        pnlVarList = new GroupBox();
        dgvVars = new DataGridView();
        colName = new DataGridViewTextBoxColumn();
        colAddr = new DataGridViewTextBoxColumn();
        colType = new DataGridViewComboBoxColumn();
        colValue = new DataGridViewTextBoxColumn();
        colRW = new DataGridViewTextBoxColumn();
        colDesc = new DataGridViewTextBoxColumn();
        btnAddVar = new Button();
        btnDelVar = new Button();
        btnClearAll = new Button();
        btnSave = new Button();
        btnExport = new Button();
        btnReadAll = new Button();
        btnBatchWrite = new Button();
        pnlGuideSteps = new Panel();
        pnlStep1 = new Panel();
        lblStep1Text = new Label();
        lblStep1Num = new Label();
        lblArrow1 = new Label();
        pnlStep2 = new Panel();
        lblStep2Num = new Label();
        lblStep2Text = new Label();
        lblArrow2 = new Label();
        pnlStep3 = new Panel();
        lblStep3Num = new Label();
        lblStep3Text = new Label();
        pnlConnection = new GroupBox();
        lblIP = new Label();
        txtIP = new TextBox();
        lblPort = new Label();
        numPort = new NumericUpDown();
        lblSlaveId = new Label();
        numSlaveId = new NumericUpDown();
        btnConnect = new Button();
        btnDisconnect = new Button();
        pnlStatus = new Panel();
        lblStatusText = new Label();
        pnlQuickExamples = new GroupBox();
        lblQuickTips = new Label();
        btnEx1 = new Button();
        btnEx2 = new Button();
        btnEx3 = new Button();
        btnEx4 = new Button();
        panelMain.SuspendLayout();
        pnlRW.SuspendLayout();
        grpRead.SuspendLayout();
        grpWrite.SuspendLayout();
        pnlVarList.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvVars).BeginInit();
        pnlGuideSteps.SuspendLayout();
        pnlStep1.SuspendLayout();
        pnlStep2.SuspendLayout();
        pnlStep3.SuspendLayout();
        pnlConnection.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numPort).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numSlaveId).BeginInit();
        pnlQuickExamples.SuspendLayout();
        SuspendLayout();
        // 
        // panelMain
        // 
        panelMain.BackColor = Color.FromArgb(237, 239, 244);
        panelMain.Controls.Add(pnlRW);
        panelMain.Controls.Add(pnlVarList);
        panelMain.Controls.Add(pnlGuideSteps);
        panelMain.Controls.Add(pnlConnection);
        panelMain.Dock = DockStyle.Fill;
        panelMain.Location = new Point(0, 0);
        panelMain.Name = "panelMain";
        panelMain.Padding = new Padding(16);
        panelMain.Size = new Size(1120, 820);
        panelMain.TabIndex = 0;
        // 
        // pnlRW
        // 
        pnlRW.BackColor = Color.White;
        pnlRW.Controls.Add(grpRead);
        pnlRW.Controls.Add(grpWrite);
        pnlRW.Dock = DockStyle.Top;
        pnlRW.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        pnlRW.ForeColor = Color.FromArgb(44, 62, 80);
        pnlRW.Location = new Point(16, 553);
        pnlRW.Name = "pnlRW";
        pnlRW.Padding = new Padding(10, 8, 10, 8);
        pnlRW.Size = new Size(1088, 197);
        pnlRW.TabIndex = 3;
        pnlRW.TabStop = false;
        pnlRW.Text = "数据读写  —  读取和写入分开操作";
        // 
        // grpRead
        // 
        grpRead.BackColor = Color.FromArgb(250, 250, 252);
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
        grpRead.Location = new Point(10, 24);
        grpRead.Name = "grpRead";
        grpRead.Size = new Size(480, 141);
        grpRead.TabIndex = 0;
        grpRead.TabStop = false;
        grpRead.Text = "📖 读取数据";
        // 
        // lblReadAddr
        // 
        lblReadAddr.AutoSize = true;
        lblReadAddr.Font = new Font("微软雅黑", 9F);
        lblReadAddr.ForeColor = Color.FromArgb(44, 62, 80);
        lblReadAddr.Location = new Point(12, 30);
        lblReadAddr.Name = "lblReadAddr";
        lblReadAddr.Size = new Size(39, 20);
        lblReadAddr.TabIndex = 0;
        lblReadAddr.Text = "地址";
        // 
        // txtReadAddr
        // 
        txtReadAddr.BorderStyle = BorderStyle.FixedSingle;
        txtReadAddr.Font = new Font("Consolas", 10F);
        txtReadAddr.Location = new Point(58, 26);
        txtReadAddr.Name = "txtReadAddr";
        txtReadAddr.PlaceholderText = "HR0";
        txtReadAddr.Size = new Size(120, 27);
        txtReadAddr.TabIndex = 1;
        txtReadAddr.Text = "HR0";
        // 
        // lblReadType
        // 
        lblReadType.AutoSize = true;
        lblReadType.Font = new Font("微软雅黑", 9F);
        lblReadType.ForeColor = Color.FromArgb(44, 62, 80);
        lblReadType.Location = new Point(190, 30);
        lblReadType.Name = "lblReadType";
        lblReadType.Size = new Size(39, 20);
        lblReadType.TabIndex = 2;
        lblReadType.Text = "类型";
        // 
        // cmbReadType
        // 
        cmbReadType.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbReadType.FlatStyle = FlatStyle.Flat;
        cmbReadType.Items.AddRange(new object[] { "Int16", "Float", "Bool", "UInt16", "UInt32" });
        cmbReadType.Location = new Point(236, 26);
        cmbReadType.Name = "cmbReadType";
        cmbReadType.Size = new Size(100, 27);
        cmbReadType.TabIndex = 3;
        // 
        // btnRead
        // 
        btnRead.BackColor = Color.FromArgb(46, 204, 113);
        btnRead.Cursor = Cursors.Hand;
        btnRead.FlatStyle = FlatStyle.Flat;
        btnRead.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        btnRead.ForeColor = Color.White;
        btnRead.Location = new Point(350, 24);
        btnRead.Name = "btnRead";
        btnRead.Size = new Size(90, 32);
        btnRead.TabIndex = 4;
        btnRead.Text = "读 取";
        btnRead.UseVisualStyleBackColor = false;
        btnRead.Click += BtnRead_Click;
        btnRead.MouseEnter += Btn_MouseEnter;
        btnRead.MouseLeave += Btn_MouseLeave;
        // 
        // lblReadResult
        // 
        lblReadResult.AutoSize = true;
        lblReadResult.Font = new Font("微软雅黑", 9F);
        lblReadResult.ForeColor = Color.FromArgb(44, 62, 80);
        lblReadResult.Location = new Point(12, 76);
        lblReadResult.Name = "lblReadResult";
        lblReadResult.Size = new Size(39, 20);
        lblReadResult.TabIndex = 5;
        lblReadResult.Text = "结果";
        // 
        // txtReadResult
        // 
        txtReadResult.BorderStyle = BorderStyle.FixedSingle;
        txtReadResult.Font = new Font("Consolas", 11F, FontStyle.Bold);
        txtReadResult.ForeColor = Color.FromArgb(39, 174, 96);
        txtReadResult.Location = new Point(58, 72);
        txtReadResult.Name = "txtReadResult";
        txtReadResult.ReadOnly = true;
        txtReadResult.Size = new Size(280, 29);
        txtReadResult.TabIndex = 6;
        // 
        // grpWrite
        // 
        grpWrite.BackColor = Color.FromArgb(250, 250, 252);
        grpWrite.Controls.Add(lblWriteAddr);
        grpWrite.Controls.Add(txtWriteAddr);
        grpWrite.Controls.Add(lblWriteType);
        grpWrite.Controls.Add(cmbWriteType);
        grpWrite.Controls.Add(lblWriteValue);
        grpWrite.Controls.Add(txtWriteValue);
        grpWrite.Controls.Add(btnWrite);
        grpWrite.Controls.Add(btnResetWrite);
        grpWrite.Controls.Add(lblWriteStatus);
        grpWrite.Controls.Add(txtWriteStatus);
        grpWrite.FlatStyle = FlatStyle.Flat;
        grpWrite.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        grpWrite.ForeColor = Color.FromArgb(44, 62, 80);
        grpWrite.Location = new Point(520, 24);
        grpWrite.Name = "grpWrite";
        grpWrite.Size = new Size(480, 141);
        grpWrite.TabIndex = 1;
        grpWrite.TabStop = false;
        grpWrite.Text = "✏️ 写入数据";
        // 
        // lblWriteAddr
        // 
        lblWriteAddr.AutoSize = true;
        lblWriteAddr.Font = new Font("微软雅黑", 9F);
        lblWriteAddr.ForeColor = Color.FromArgb(44, 62, 80);
        lblWriteAddr.Location = new Point(12, 30);
        lblWriteAddr.Name = "lblWriteAddr";
        lblWriteAddr.Size = new Size(39, 20);
        lblWriteAddr.TabIndex = 0;
        lblWriteAddr.Text = "地址";
        // 
        // txtWriteAddr
        // 
        txtWriteAddr.BorderStyle = BorderStyle.FixedSingle;
        txtWriteAddr.Font = new Font("Consolas", 10F);
        txtWriteAddr.Location = new Point(58, 26);
        txtWriteAddr.Name = "txtWriteAddr";
        txtWriteAddr.PlaceholderText = "HR0";
        txtWriteAddr.Size = new Size(120, 27);
        txtWriteAddr.TabIndex = 1;
        txtWriteAddr.Text = "HR0";
        // 
        // lblWriteType
        // 
        lblWriteType.AutoSize = true;
        lblWriteType.Font = new Font("微软雅黑", 9F);
        lblWriteType.ForeColor = Color.FromArgb(44, 62, 80);
        lblWriteType.Location = new Point(190, 30);
        lblWriteType.Name = "lblWriteType";
        lblWriteType.Size = new Size(39, 20);
        lblWriteType.TabIndex = 2;
        lblWriteType.Text = "类型";
        // 
        // cmbWriteType
        // 
        cmbWriteType.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbWriteType.FlatStyle = FlatStyle.Flat;
        cmbWriteType.Items.AddRange(new object[] { "Int16", "Float", "Bool", "UInt16", "UInt32" });
        cmbWriteType.Location = new Point(236, 26);
        cmbWriteType.Name = "cmbWriteType";
        cmbWriteType.Size = new Size(100, 27);
        cmbWriteType.TabIndex = 3;
        // 
        // lblWriteValue
        // 
        lblWriteValue.AutoSize = true;
        lblWriteValue.Font = new Font("微软雅黑", 9F);
        lblWriteValue.ForeColor = Color.FromArgb(44, 62, 80);
        lblWriteValue.Location = new Point(12, 76);
        lblWriteValue.Name = "lblWriteValue";
        lblWriteValue.Size = new Size(39, 20);
        lblWriteValue.TabIndex = 4;
        lblWriteValue.Text = "数值";
        // 
        // txtWriteValue
        // 
        txtWriteValue.BorderStyle = BorderStyle.FixedSingle;
        txtWriteValue.Font = new Font("Consolas", 10F);
        txtWriteValue.Location = new Point(58, 72);
        txtWriteValue.Name = "txtWriteValue";
        txtWriteValue.Size = new Size(120, 27);
        txtWriteValue.TabIndex = 5;
        // 
        // btnWrite
        // 
        btnWrite.BackColor = Color.FromArgb(230, 126, 34);
        btnWrite.Cursor = Cursors.Hand;
        btnWrite.FlatStyle = FlatStyle.Flat;
        btnWrite.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        btnWrite.ForeColor = Color.White;
        btnWrite.Location = new Point(196, 70);
        btnWrite.Name = "btnWrite";
        btnWrite.Size = new Size(90, 32);
        btnWrite.TabIndex = 6;
        btnWrite.Text = "写 入";
        btnWrite.UseVisualStyleBackColor = false;
        btnWrite.Click += BtnWrite_Click;
        btnWrite.MouseEnter += Btn_MouseEnter;
        btnWrite.MouseLeave += Btn_MouseLeave;
        // 
        // btnResetWrite
        // 
        btnResetWrite.BackColor = Color.FromArgb(149, 165, 166);
        btnResetWrite.Cursor = Cursors.Hand;
        btnResetWrite.FlatStyle = FlatStyle.Flat;
        btnResetWrite.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        btnResetWrite.ForeColor = Color.White;
        btnResetWrite.Location = new Point(296, 70);
        btnResetWrite.Name = "btnResetWrite";
        btnResetWrite.Size = new Size(80, 32);
        btnResetWrite.TabIndex = 7;
        btnResetWrite.Text = "清 空";
        btnResetWrite.UseVisualStyleBackColor = false;
        btnResetWrite.Click += BtnResetWrite_Click;
        btnResetWrite.MouseEnter += Btn_MouseEnter;
        btnResetWrite.MouseLeave += Btn_MouseLeave;
        // 
        // lblWriteStatus
        // 
        lblWriteStatus.AutoSize = true;
        lblWriteStatus.Font = new Font("微软雅黑", 8.5F);
        lblWriteStatus.ForeColor = Color.FromArgb(100, 100, 120);
        lblWriteStatus.Location = new Point(12, 112);
        lblWriteStatus.Name = "lblWriteStatus";
        lblWriteStatus.Size = new Size(39, 20);
        lblWriteStatus.TabIndex = 8;
        lblWriteStatus.Text = "状态";
        // 
        // txtWriteStatus
        // 
        txtWriteStatus.BorderStyle = BorderStyle.FixedSingle;
        txtWriteStatus.Font = new Font("Consolas", 9F);
        txtWriteStatus.Location = new Point(58, 108);
        txtWriteStatus.Name = "txtWriteStatus";
        txtWriteStatus.ReadOnly = true;
        txtWriteStatus.Size = new Size(280, 25);
        txtWriteStatus.TabIndex = 9;
        txtWriteStatus.Text = "等待写入...";
        // 
        // pnlVarList
        // 
        pnlVarList.BackColor = Color.White;
        pnlVarList.Controls.Add(dgvVars);
        pnlVarList.Controls.Add(btnAddVar);
        pnlVarList.Controls.Add(btnDelVar);
        pnlVarList.Controls.Add(btnClearAll);
        pnlVarList.Controls.Add(btnSave);
        pnlVarList.Controls.Add(btnExport);
        pnlVarList.Controls.Add(btnReadAll);
        pnlVarList.Controls.Add(btnBatchWrite);
        pnlVarList.Dock = DockStyle.Top;
        pnlVarList.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        pnlVarList.ForeColor = Color.FromArgb(44, 62, 80);
        pnlVarList.Location = new Point(16, 128);
        pnlVarList.Name = "pnlVarList";
        pnlVarList.Padding = new Padding(10, 8, 10, 8);
        pnlVarList.Size = new Size(1088, 425);
        pnlVarList.TabIndex = 2;
        pnlVarList.TabStop = false;
        pnlVarList.Text = "变量列表  —  双击「当前值」快速改值（只读区域除外），点击行可快速填充读写区域";
        // 
        // dgvVars
        // 
        dgvVars.AllowUserToAddRows = false;
        dgvVars.AllowUserToDeleteRows = false;
        dgvVars.AllowUserToResizeRows = false;
        dgvVars.BackgroundColor = Color.White;
        dgvVars.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(236, 240, 245);
        dataGridViewCellStyle1.Font = new Font("微软雅黑", 9F);
        dataGridViewCellStyle1.ForeColor = Color.FromArgb(44, 62, 80);
        dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(52, 152, 219);
        dataGridViewCellStyle1.SelectionForeColor = Color.White;
        dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
        dgvVars.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        dgvVars.ColumnHeadersHeight = 28;
        dgvVars.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvVars.Columns.AddRange(new DataGridViewColumn[] { colName, colAddr, colType, colValue, colRW, colDesc });
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(248, 250, 252);
        dataGridViewCellStyle2.Font = new Font("微软雅黑", 9F);
        dataGridViewCellStyle2.ForeColor = Color.FromArgb(44, 62, 80);
        dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(52, 152, 219);
        dataGridViewCellStyle2.SelectionForeColor = Color.White;
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
        dgvVars.DefaultCellStyle = dataGridViewCellStyle2;
        dgvVars.Location = new Point(10, 28);
        dgvVars.MultiSelect = false;
        dgvVars.Name = "dgvVars";
        dgvVars.RowHeadersVisible = false;
        dgvVars.RowHeadersWidth = 51;
        dgvVars.RowTemplate.Height = 26;
        dgvVars.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvVars.Size = new Size(1068, 348);
        dgvVars.TabIndex = 0;
        dgvVars.CellClick += DgvVars_CellClick;
        dgvVars.CellContentClick += dgvVars_CellContentClick;
        dgvVars.CellDoubleClick += DgvVars_CellDoubleClick;
        dgvVars.CellEndEdit += DgvVars_CellEndEdit;
        dgvVars.SelectionChanged += DgvVars_SelectionChanged;
        // 
        // colName
        // 
        colName.HeaderText = "变量名";
        colName.MinimumWidth = 6;
        colName.Name = "colName";
        colName.Width = 120;
        // 
        // colAddr
        // 
        colAddr.HeaderText = "地址";
        colAddr.MinimumWidth = 6;
        colAddr.Name = "colAddr";
        colAddr.Width = 90;
        // 
        // colType
        // 
        colType.HeaderText = "数据类型";
        colType.Items.AddRange(new object[] { "Int16", "Float", "Bool", "UInt16", "UInt32" });
        colType.MinimumWidth = 6;
        colType.Name = "colType";
        colType.Width = 90;
        // 
        // colValue
        // 
        colValue.HeaderText = "当前值";
        colValue.MinimumWidth = 6;
        colValue.Name = "colValue";
        colValue.Width = 110;
        // 
        // colRW
        // 
        colRW.HeaderText = "读写";
        colRW.MinimumWidth = 6;
        colRW.Name = "colRW";
        colRW.ReadOnly = true;
        colRW.Width = 60;
        // 
        // colDesc
        // 
        colDesc.HeaderText = "描述";
        colDesc.MinimumWidth = 6;
        colDesc.Name = "colDesc";
        colDesc.Width = 140;
        // 
        // btnAddVar
        // 
        btnAddVar.BackColor = Color.FromArgb(52, 152, 219);
        btnAddVar.Cursor = Cursors.Hand;
        btnAddVar.FlatStyle = FlatStyle.Flat;
        btnAddVar.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        btnAddVar.ForeColor = Color.White;
        btnAddVar.Location = new Point(10, 382);
        btnAddVar.Name = "btnAddVar";
        btnAddVar.Size = new Size(85, 32);
        btnAddVar.TabIndex = 1;
        btnAddVar.Text = "+ 添加变量";
        btnAddVar.UseVisualStyleBackColor = false;
        btnAddVar.Click += BtnAddVar_Click;
        btnAddVar.MouseEnter += Btn_MouseEnter;
        btnAddVar.MouseLeave += Btn_MouseLeave;
        // 
        // btnDelVar
        // 
        btnDelVar.BackColor = Color.FromArgb(231, 76, 60);
        btnDelVar.Cursor = Cursors.Hand;
        btnDelVar.FlatStyle = FlatStyle.Flat;
        btnDelVar.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        btnDelVar.ForeColor = Color.White;
        btnDelVar.Location = new Point(101, 382);
        btnDelVar.Name = "btnDelVar";
        btnDelVar.Size = new Size(85, 32);
        btnDelVar.TabIndex = 2;
        btnDelVar.Text = "删除选中";
        btnDelVar.UseVisualStyleBackColor = false;
        btnDelVar.Click += BtnDelVar_Click;
        btnDelVar.MouseEnter += Btn_MouseEnter;
        btnDelVar.MouseLeave += Btn_MouseLeave;
        // 
        // btnClearAll
        // 
        btnClearAll.BackColor = Color.FromArgb(149, 165, 166);
        btnClearAll.Cursor = Cursors.Hand;
        btnClearAll.FlatStyle = FlatStyle.Flat;
        btnClearAll.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        btnClearAll.ForeColor = Color.White;
        btnClearAll.Location = new Point(192, 382);
        btnClearAll.Name = "btnClearAll";
        btnClearAll.Size = new Size(80, 32);
        btnClearAll.TabIndex = 3;
        btnClearAll.Text = "清空列表";
        btnClearAll.UseVisualStyleBackColor = false;
        btnClearAll.Click += BtnClearAll_Click;
        btnClearAll.MouseEnter += Btn_MouseEnter;
        btnClearAll.MouseLeave += Btn_MouseLeave;
        // 
        // btnSave
        // 
        btnSave.BackColor = Color.FromArgb(155, 89, 182);
        btnSave.Cursor = Cursors.Hand;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(278, 382);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(80, 32);
        btnSave.TabIndex = 6;
        btnSave.Text = "保  存";
        btnSave.UseVisualStyleBackColor = false;
        btnSave.Click += BtnSave_Click;
        btnSave.MouseEnter += Btn_MouseEnter;
        btnSave.MouseLeave += Btn_MouseLeave;
        // 
        // btnExport
        // 
        btnExport.BackColor = Color.FromArgb(26, 188, 156);
        btnExport.Cursor = Cursors.Hand;
        btnExport.FlatStyle = FlatStyle.Flat;
        btnExport.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        btnExport.ForeColor = Color.White;
        btnExport.Location = new Point(364, 382);
        btnExport.Name = "btnExport";
        btnExport.Size = new Size(80, 32);
        btnExport.TabIndex = 7;
        btnExport.Text = "导  出";
        btnExport.UseVisualStyleBackColor = false;
        btnExport.Click += BtnExport_Click;
        btnExport.MouseEnter += Btn_MouseEnter;
        btnExport.MouseLeave += Btn_MouseLeave;
        // 
        // btnReadAll
        // 
        btnReadAll.BackColor = Color.FromArgb(46, 204, 113);
        btnReadAll.Cursor = Cursors.Hand;
        btnReadAll.FlatStyle = FlatStyle.Flat;
        btnReadAll.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        btnReadAll.ForeColor = Color.White;
        btnReadAll.Location = new Point(850, 382);
        btnReadAll.Name = "btnReadAll";
        btnReadAll.Size = new Size(100, 32);
        btnReadAll.TabIndex = 4;
        btnReadAll.Text = "读取全部";
        btnReadAll.UseVisualStyleBackColor = false;
        btnReadAll.Click += BtnReadAll_Click;
        btnReadAll.MouseEnter += Btn_MouseEnter;
        btnReadAll.MouseLeave += Btn_MouseLeave;
        // 
        // btnBatchWrite
        // 
        btnBatchWrite.BackColor = Color.FromArgb(230, 126, 34);
        btnBatchWrite.Cursor = Cursors.Hand;
        btnBatchWrite.FlatStyle = FlatStyle.Flat;
        btnBatchWrite.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        btnBatchWrite.ForeColor = Color.White;
        btnBatchWrite.Location = new Point(956, 382);
        btnBatchWrite.Name = "btnBatchWrite";
        btnBatchWrite.Size = new Size(100, 32);
        btnBatchWrite.TabIndex = 5;
        btnBatchWrite.Text = "批量写入";
        btnBatchWrite.UseVisualStyleBackColor = false;
        btnBatchWrite.Click += BtnBatchWrite_Click;
        btnBatchWrite.MouseEnter += Btn_MouseEnter;
        btnBatchWrite.MouseLeave += Btn_MouseLeave;
        // 
        // pnlGuideSteps
        // 
        pnlGuideSteps.BackColor = Color.Transparent;
        pnlGuideSteps.Controls.Add(pnlStep1);
        pnlGuideSteps.Controls.Add(lblArrow1);
        pnlGuideSteps.Controls.Add(pnlStep2);
        pnlGuideSteps.Controls.Add(lblArrow2);
        pnlGuideSteps.Controls.Add(pnlStep3);
        pnlGuideSteps.Dock = DockStyle.Top;
        pnlGuideSteps.Location = new Point(16, 80);
        pnlGuideSteps.Name = "pnlGuideSteps";
        pnlGuideSteps.Padding = new Padding(8, 4, 8, 4);
        pnlGuideSteps.Size = new Size(1088, 48);
        pnlGuideSteps.TabIndex = 1;
        // 
        // pnlStep1
        // 
        pnlStep1.BackColor = Color.FromArgb(189, 195, 199);
        pnlStep1.Controls.Add(lblStep1Text);
        pnlStep1.Controls.Add(lblStep1Num);
        pnlStep1.Location = new Point(12, 8);
        pnlStep1.Name = "pnlStep1";
        pnlStep1.Size = new Size(200, 34);
        pnlStep1.TabIndex = 0;
        // 
        // lblStep1Text
        // 
        lblStep1Text.AutoSize = true;
        lblStep1Text.Font = new Font("微软雅黑", 10F, FontStyle.Bold);
        lblStep1Text.ForeColor = Color.White;
        lblStep1Text.Location = new Point(56, 7);
        lblStep1Text.Name = "lblStep1Text";
        lblStep1Text.Size = new Size(78, 24);
        lblStep1Text.TabIndex = 1;
        lblStep1Text.Text = "连接设备";
        // 
        // lblStep1Num
        // 
        lblStep1Num.AutoSize = true;
        lblStep1Num.Font = new Font("微软雅黑", 12F, FontStyle.Bold);
        lblStep1Num.ForeColor = Color.White;
        lblStep1Num.Location = new Point(10, 3);
        lblStep1Num.Name = "lblStep1Num";
        lblStep1Num.Size = new Size(32, 27);
        lblStep1Num.TabIndex = 0;
        lblStep1Num.Text = "①";
        // 
        // lblArrow1
        // 
        lblArrow1.AutoSize = true;
        lblArrow1.Font = new Font("微软雅黑", 14F);
        lblArrow1.ForeColor = Color.FromArgb(180, 180, 180);
        lblArrow1.Location = new Point(216, 10);
        lblArrow1.Name = "lblArrow1";
        lblArrow1.Size = new Size(38, 31);
        lblArrow1.TabIndex = 1;
        lblArrow1.Text = "→";
        // 
        // pnlStep2
        // 
        pnlStep2.BackColor = Color.FromArgb(189, 195, 199);
        pnlStep2.Controls.Add(lblStep2Num);
        pnlStep2.Controls.Add(lblStep2Text);
        pnlStep2.Location = new Point(254, 8);
        pnlStep2.Name = "pnlStep2";
        pnlStep2.Size = new Size(200, 34);
        pnlStep2.TabIndex = 2;
        // 
        // lblStep2Num
        // 
        lblStep2Num.AutoSize = true;
        lblStep2Num.Font = new Font("微软雅黑", 12F, FontStyle.Bold);
        lblStep2Num.ForeColor = Color.White;
        lblStep2Num.Location = new Point(10, 3);
        lblStep2Num.Name = "lblStep2Num";
        lblStep2Num.Size = new Size(32, 27);
        lblStep2Num.TabIndex = 0;
        lblStep2Num.Text = "②";
        // 
        // lblStep2Text
        // 
        lblStep2Text.AutoSize = true;
        lblStep2Text.Font = new Font("微软雅黑", 10F, FontStyle.Bold);
        lblStep2Text.ForeColor = Color.White;
        lblStep2Text.Location = new Point(61, 7);
        lblStep2Text.Name = "lblStep2Text";
        lblStep2Text.Size = new Size(78, 24);
        lblStep2Text.TabIndex = 1;
        lblStep2Text.Text = "添加变量";
        // 
        // lblArrow2
        // 
        lblArrow2.AutoSize = true;
        lblArrow2.Font = new Font("微软雅黑", 14F);
        lblArrow2.ForeColor = Color.FromArgb(180, 180, 180);
        lblArrow2.Location = new Point(457, 11);
        lblArrow2.Name = "lblArrow2";
        lblArrow2.Size = new Size(38, 31);
        lblArrow2.TabIndex = 3;
        lblArrow2.Text = "→";
        // 
        // pnlStep3
        // 
        pnlStep3.BackColor = Color.FromArgb(189, 195, 199);
        pnlStep3.Controls.Add(lblStep3Num);
        pnlStep3.Controls.Add(lblStep3Text);
        pnlStep3.Location = new Point(498, 8);
        pnlStep3.Name = "pnlStep3";
        pnlStep3.Size = new Size(200, 34);
        pnlStep3.TabIndex = 4;
        // 
        // lblStep3Num
        // 
        lblStep3Num.AutoSize = true;
        lblStep3Num.Font = new Font("微软雅黑", 12F, FontStyle.Bold);
        lblStep3Num.ForeColor = Color.White;
        lblStep3Num.Location = new Point(10, 3);
        lblStep3Num.Name = "lblStep3Num";
        lblStep3Num.Size = new Size(32, 27);
        lblStep3Num.TabIndex = 0;
        lblStep3Num.Text = "③";
        // 
        // lblStep3Text
        // 
        lblStep3Text.AutoSize = true;
        lblStep3Text.Font = new Font("微软雅黑", 10F, FontStyle.Bold);
        lblStep3Text.ForeColor = Color.White;
        lblStep3Text.Location = new Point(58, 7);
        lblStep3Text.Name = "lblStep3Text";
        lblStep3Text.Size = new Size(78, 24);
        lblStep3Text.TabIndex = 1;
        lblStep3Text.Text = "读写操作";
        // 
        // pnlConnection
        // 
        pnlConnection.BackColor = Color.White;
        pnlConnection.Controls.Add(lblIP);
        pnlConnection.Controls.Add(txtIP);
        pnlConnection.Controls.Add(lblPort);
        pnlConnection.Controls.Add(numPort);
        pnlConnection.Controls.Add(lblSlaveId);
        pnlConnection.Controls.Add(numSlaveId);
        pnlConnection.Controls.Add(btnConnect);
        pnlConnection.Controls.Add(btnDisconnect);
        pnlConnection.Controls.Add(pnlStatus);
        pnlConnection.Controls.Add(lblStatusText);
        pnlConnection.Dock = DockStyle.Top;
        pnlConnection.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        pnlConnection.ForeColor = Color.FromArgb(44, 62, 80);
        pnlConnection.Location = new Point(16, 16);
        pnlConnection.Name = "pnlConnection";
        pnlConnection.Padding = new Padding(12, 8, 12, 8);
        pnlConnection.Size = new Size(1088, 64);
        pnlConnection.TabIndex = 0;
        pnlConnection.TabStop = false;
        pnlConnection.Text = "Modbus TCP 连接";
        // 
        // lblIP
        // 
        lblIP.AutoSize = true;
        lblIP.Font = new Font("微软雅黑", 9F);
        lblIP.ForeColor = Color.FromArgb(44, 62, 80);
        lblIP.Location = new Point(16, 25);
        lblIP.Name = "lblIP";
        lblIP.Size = new Size(52, 20);
        lblIP.TabIndex = 0;
        lblIP.Text = "IP地址";
        // 
        // txtIP
        // 
        txtIP.BorderStyle = BorderStyle.FixedSingle;
        txtIP.Font = new Font("Consolas", 10F);
        txtIP.Location = new Point(72, 24);
        txtIP.Name = "txtIP";
        txtIP.PlaceholderText = "192.168.0.100";
        txtIP.Size = new Size(155, 27);
        txtIP.TabIndex = 1;
        txtIP.Text = "192.168.0.100";
        // 
        // lblPort
        // 
        lblPort.AutoSize = true;
        lblPort.Font = new Font("微软雅黑", 9F);
        lblPort.ForeColor = Color.FromArgb(44, 62, 80);
        lblPort.Location = new Point(240, 27);
        lblPort.Name = "lblPort";
        lblPort.Size = new Size(39, 20);
        lblPort.TabIndex = 2;
        lblPort.Text = "端口";
        // 
        // numPort
        // 
        numPort.BorderStyle = BorderStyle.FixedSingle;
        numPort.Location = new Point(284, 24);
        numPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        numPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        numPort.Name = "numPort";
        numPort.Size = new Size(80, 27);
        numPort.TabIndex = 3;
        numPort.Value = new decimal(new int[] { 502, 0, 0, 0 });
        // 
        // lblSlaveId
        // 
        lblSlaveId.AutoSize = true;
        lblSlaveId.Font = new Font("微软雅黑", 9F);
        lblSlaveId.ForeColor = Color.FromArgb(44, 62, 80);
        lblSlaveId.Location = new Point(380, 27);
        lblSlaveId.Name = "lblSlaveId";
        lblSlaveId.Size = new Size(54, 20);
        lblSlaveId.TabIndex = 4;
        lblSlaveId.Text = "从站ID";
        // 
        // numSlaveId
        // 
        numSlaveId.BorderStyle = BorderStyle.FixedSingle;
        numSlaveId.Location = new Point(436, 23);
        numSlaveId.Maximum = new decimal(new int[] { 247, 0, 0, 0 });
        numSlaveId.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        numSlaveId.Name = "numSlaveId";
        numSlaveId.Size = new Size(65, 27);
        numSlaveId.TabIndex = 5;
        numSlaveId.Value = new decimal(new int[] { 1, 0, 0, 0 });
        // 
        // btnConnect
        // 
        btnConnect.BackColor = Color.FromArgb(46, 204, 113);
        btnConnect.Cursor = Cursors.Hand;
        btnConnect.FlatStyle = FlatStyle.Flat;
        btnConnect.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        btnConnect.ForeColor = Color.White;
        btnConnect.Location = new Point(520, 20);
        btnConnect.Name = "btnConnect";
        btnConnect.Size = new Size(85, 32);
        btnConnect.TabIndex = 6;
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
        btnDisconnect.Location = new Point(611, 20);
        btnDisconnect.Name = "btnDisconnect";
        btnDisconnect.Size = new Size(85, 32);
        btnDisconnect.TabIndex = 7;
        btnDisconnect.Text = "断  开";
        btnDisconnect.UseVisualStyleBackColor = false;
        btnDisconnect.Click += BtnDisconnect_Click;
        btnDisconnect.MouseEnter += Btn_MouseEnter;
        btnDisconnect.MouseLeave += Btn_MouseLeave;
        // 
        // pnlStatus
        // 
        pnlStatus.BackColor = Color.Gray;
        pnlStatus.Location = new Point(714, 30);
        pnlStatus.Name = "pnlStatus";
        pnlStatus.Size = new Size(14, 14);
        pnlStatus.TabIndex = 8;
        // 
        // lblStatusText
        // 
        lblStatusText.AutoSize = true;
        lblStatusText.Font = new Font("微软雅黑", 9F);
        lblStatusText.ForeColor = Color.FromArgb(120, 120, 140);
        lblStatusText.Location = new Point(734, 27);
        lblStatusText.Name = "lblStatusText";
        lblStatusText.Size = new Size(54, 20);
        lblStatusText.TabIndex = 9;
        lblStatusText.Text = "未连接";
        // 
        // pnlQuickExamples
        // 
        pnlQuickExamples.BackColor = Color.FromArgb(245, 248, 252);
        pnlQuickExamples.Controls.Add(lblQuickTips);
        pnlQuickExamples.Controls.Add(btnEx1);
        pnlQuickExamples.Controls.Add(btnEx2);
        pnlQuickExamples.Controls.Add(btnEx3);
        pnlQuickExamples.Controls.Add(btnEx4);
        pnlQuickExamples.FlatStyle = FlatStyle.Flat;
        pnlQuickExamples.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        pnlQuickExamples.ForeColor = Color.FromArgb(44, 62, 80);
        pnlQuickExamples.Location = new Point(16, 435);
        pnlQuickExamples.Name = "pnlQuickExamples";
        pnlQuickExamples.Padding = new Padding(8, 6, 8, 6);
        pnlQuickExamples.Size = new Size(1088, 110);
        pnlQuickExamples.TabIndex = 4;
        pnlQuickExamples.TabStop = false;
        pnlQuickExamples.Text = "📌 地址格式说明";
        // 
        // lblQuickTips
        // 
        lblQuickTips.Font = new Font("微软雅黑", 8.5F);
        lblQuickTips.ForeColor = Color.FromArgb(80, 80, 100);
        lblQuickTips.Location = new Point(10, 24);
        lblQuickTips.Name = "lblQuickTips";
        lblQuickTips.Size = new Size(1060, 55);
        lblQuickTips.TabIndex = 0;
        lblQuickTips.Text = "HR=保持寄存器(读/写)  |  C=线圈(读/写,Bool)  |  DI=离散输入(只读,Bool)  |  IR=输入寄存器(只读)  |  Int16/Int32/Float占2寄存器  |  Bool位格式:C0.0 / DI1.7  |  UInt16=Word";
        // 
        // btnEx1
        // 
        btnEx1.BackColor = Color.FromArgb(52, 152, 219);
        btnEx1.Cursor = Cursors.Hand;
        btnEx1.FlatStyle = FlatStyle.Flat;
        btnEx1.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        btnEx1.ForeColor = Color.White;
        btnEx1.Location = new Point(10, 50);
        btnEx1.Name = "btnEx1";
        btnEx1.Size = new Size(140, 28);
        btnEx1.TabIndex = 1;
        btnEx1.Tag = "read";
        btnEx1.Text = "HR0 — Int16(读/写)";
        btnEx1.UseVisualStyleBackColor = false;
        btnEx1.Click += BtnEx_Click;
        btnEx1.MouseEnter += Btn_MouseEnter;
        btnEx1.MouseLeave += Btn_MouseLeave;
        // 
        // btnEx2
        // 
        btnEx2.BackColor = Color.FromArgb(155, 89, 182);
        btnEx2.Cursor = Cursors.Hand;
        btnEx2.FlatStyle = FlatStyle.Flat;
        btnEx2.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        btnEx2.ForeColor = Color.White;
        btnEx2.Location = new Point(156, 50);
        btnEx2.Name = "btnEx2";
        btnEx2.Size = new Size(160, 28);
        btnEx2.TabIndex = 2;
        btnEx2.Tag = "float";
        btnEx2.Text = "HR0-HR1 — Float";
        btnEx2.UseVisualStyleBackColor = false;
        btnEx2.Click += BtnEx_Click;
        btnEx2.MouseEnter += Btn_MouseEnter;
        btnEx2.MouseLeave += Btn_MouseLeave;
        // 
        // btnEx3
        // 
        btnEx3.BackColor = Color.FromArgb(230, 126, 34);
        btnEx3.Cursor = Cursors.Hand;
        btnEx3.FlatStyle = FlatStyle.Flat;
        btnEx3.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        btnEx3.ForeColor = Color.White;
        btnEx3.Location = new Point(322, 50);
        btnEx3.Name = "btnEx3";
        btnEx3.Size = new Size(140, 28);
        btnEx3.TabIndex = 3;
        btnEx3.Tag = "coil";
        btnEx3.Text = "C0 — 线圈(Bool)";
        btnEx3.UseVisualStyleBackColor = false;
        btnEx3.Click += BtnEx_Click;
        btnEx3.MouseEnter += Btn_MouseEnter;
        btnEx3.MouseLeave += Btn_MouseLeave;
        // 
        // btnEx4
        // 
        btnEx4.BackColor = Color.FromArgb(26, 188, 156);
        btnEx4.Cursor = Cursors.Hand;
        btnEx4.FlatStyle = FlatStyle.Flat;
        btnEx4.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        btnEx4.ForeColor = Color.White;
        btnEx4.Location = new Point(468, 50);
        btnEx4.Name = "btnEx4";
        btnEx4.Size = new Size(140, 28);
        btnEx4.TabIndex = 4;
        btnEx4.Tag = "input";
        btnEx4.Text = "DI0 — 离散输入";
        btnEx4.UseVisualStyleBackColor = false;
        btnEx4.Click += BtnEx_Click;
        btnEx4.MouseEnter += Btn_MouseEnter;
        btnEx4.MouseLeave += Btn_MouseLeave;
        // 
        // ModbusTCPTab
        // 
        AutoScaleDimensions = new SizeF(9F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(237, 239, 244);
        Controls.Add(panelMain);
        Name = "ModbusTCPTab";
        Size = new Size(1120, 820);
        panelMain.ResumeLayout(false);
        pnlRW.ResumeLayout(false);
        grpRead.ResumeLayout(false);
        grpRead.PerformLayout();
        grpWrite.ResumeLayout(false);
        grpWrite.PerformLayout();
        pnlVarList.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvVars).EndInit();
        pnlGuideSteps.ResumeLayout(false);
        pnlGuideSteps.PerformLayout();
        pnlStep1.ResumeLayout(false);
        pnlStep1.PerformLayout();
        pnlStep2.ResumeLayout(false);
        pnlStep2.PerformLayout();
        pnlStep3.ResumeLayout(false);
        pnlStep3.PerformLayout();
        pnlConnection.ResumeLayout(false);
        pnlConnection.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numPort).EndInit();
        ((System.ComponentModel.ISupportInitialize)numSlaveId).EndInit();
        pnlQuickExamples.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Panel panelMain;
    private System.Windows.Forms.GroupBox pnlConnection;
    private System.Windows.Forms.Label lblIP;
    private System.Windows.Forms.TextBox txtIP;
    private System.Windows.Forms.Label lblPort;
    private System.Windows.Forms.NumericUpDown numPort;
    private System.Windows.Forms.Label lblSlaveId;
    private System.Windows.Forms.NumericUpDown numSlaveId;
    private System.Windows.Forms.Button btnConnect;
    private System.Windows.Forms.Button btnDisconnect;
    private System.Windows.Forms.Panel pnlStatus;
    private System.Windows.Forms.Label lblStatusText;
    private System.Windows.Forms.Panel pnlGuideSteps;
    private System.Windows.Forms.Panel pnlStep1;
    private System.Windows.Forms.Label lblStep1Num;
    private System.Windows.Forms.Label lblStep1Text;
    private System.Windows.Forms.Label lblArrow1;
    private System.Windows.Forms.Panel pnlStep2;
    private System.Windows.Forms.Label lblStep2Num;
    private System.Windows.Forms.Label lblStep2Text;
    private System.Windows.Forms.Label lblArrow2;
    private System.Windows.Forms.Panel pnlStep3;
    private System.Windows.Forms.Label lblStep3Num;
    private System.Windows.Forms.Label lblStep3Text;
    private System.Windows.Forms.GroupBox pnlVarList;
    private System.Windows.Forms.DataGridView dgvVars;
    private System.Windows.Forms.DataGridViewTextBoxColumn colName;
    private System.Windows.Forms.DataGridViewTextBoxColumn colAddr;
    private System.Windows.Forms.DataGridViewComboBoxColumn colType;
    private System.Windows.Forms.DataGridViewTextBoxColumn colValue;
    private System.Windows.Forms.DataGridViewTextBoxColumn colRW;
    private System.Windows.Forms.DataGridViewTextBoxColumn colDesc;
    private System.Windows.Forms.Button btnAddVar;
    private System.Windows.Forms.Button btnDelVar;
    private System.Windows.Forms.Button btnClearAll;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Button btnExport;
    private System.Windows.Forms.Button btnReadAll;
    private System.Windows.Forms.Button btnBatchWrite;
    private System.Windows.Forms.GroupBox pnlRW;
    private System.Windows.Forms.GroupBox grpRead;
    private System.Windows.Forms.Label lblReadAddr;
    private System.Windows.Forms.TextBox txtReadAddr;
    private System.Windows.Forms.Label lblReadType;
    private System.Windows.Forms.ComboBox cmbReadType;
    private System.Windows.Forms.Button btnRead;
    private System.Windows.Forms.Label lblReadResult;
    private System.Windows.Forms.TextBox txtReadResult;
    private System.Windows.Forms.GroupBox grpWrite;
    private System.Windows.Forms.Label lblWriteAddr;
    private System.Windows.Forms.TextBox txtWriteAddr;
    private System.Windows.Forms.Label lblWriteType;
    private System.Windows.Forms.ComboBox cmbWriteType;
    private System.Windows.Forms.Label lblWriteValue;
    private System.Windows.Forms.TextBox txtWriteValue;
    private System.Windows.Forms.Button btnWrite;
    private System.Windows.Forms.Button btnResetWrite;
    private System.Windows.Forms.Label lblWriteStatus;
    private System.Windows.Forms.TextBox txtWriteStatus;
    private System.Windows.Forms.GroupBox pnlQuickExamples;
    private System.Windows.Forms.Label lblQuickTips;
    private System.Windows.Forms.Button btnEx1;
    private System.Windows.Forms.Button btnEx2;
    private System.Windows.Forms.Button btnEx3;
    private System.Windows.Forms.Button btnEx4;
}
