using System;
using System.Drawing;
using System.Windows.Forms;

namespace PLC_Monitor.UI.Tabs;

/// <summary>
/// LogicControlTab 设计器文件 —— 双击此文件可在 VS 中打开可视化设计器
/// </summary>
partial class LogicControlTab
{
    private System.ComponentModel.IContainer components = null;

    // ===== 顶部工具栏 =====
    private Panel toolPanel;
    private Button _btnNew;
    private Button _btnEdit;
    private Button _btnDelete;
    private Button _btnToggle;
    private Button _btnRun;
    private Button _btnCycle;

    // ===== 主分割：左规则列表 | 右脚本+日志 =====
    private SplitContainer mainSplit;

    // ===== 左侧 =====
    private Panel leftBorder;
    private DataGridView _dgvRules;
    private DataGridViewTextBoxColumn _colRName;
    private DataGridViewTextBoxColumn _colREnabled;
    private DataGridViewTextBoxColumn _colRCycle;
    private DataGridViewTextBoxColumn _colRTime;
    private DataGridViewTextBoxColumn _colRResult;
    private DataGridViewTextBoxColumn _colRError;

    // ===== 右侧 =====
    private SplitContainer rightSplit;

    // ===== 右侧-上：脚本编辑器 =====
    private Panel scriptBorder;
    private Label lblScript;
    private TextBox _txtScript;

    // ===== 右侧-下：执行日志 =====
    private Panel logBorder;
    private Label lblLog;
    private RichTextBox _rtbLog;
    private Label _lblStatus;

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        toolPanel = new Panel();
        _btnNew = new Button();
        _btnEdit = new Button();
        _btnDelete = new Button();
        _btnToggle = new Button();
        _btnRun = new Button();
        _btnCycle = new Button();
        mainSplit = new SplitContainer();
        leftBorder = new Panel();
        _dgvRules = new DataGridView();
        _colRName = new DataGridViewTextBoxColumn();
        _colREnabled = new DataGridViewTextBoxColumn();
        _colRCycle = new DataGridViewTextBoxColumn();
        _colRTime = new DataGridViewTextBoxColumn();
        _colRResult = new DataGridViewTextBoxColumn();
        _colRError = new DataGridViewTextBoxColumn();
        rightSplit = new SplitContainer();
        scriptBorder = new Panel();
        _txtScript = new TextBox();
        lblScript = new Label();
        logBorder = new Panel();
        _lblStatus = new Label();
        _rtbLog = new RichTextBox();
        lblLog = new Label();
        toolPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)mainSplit).BeginInit();
        mainSplit.Panel1.SuspendLayout();
        mainSplit.Panel2.SuspendLayout();
        mainSplit.SuspendLayout();
        leftBorder.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_dgvRules).BeginInit();
        ((System.ComponentModel.ISupportInitialize)rightSplit).BeginInit();
        rightSplit.Panel1.SuspendLayout();
        rightSplit.Panel2.SuspendLayout();
        rightSplit.SuspendLayout();
        scriptBorder.SuspendLayout();
        logBorder.SuspendLayout();
        SuspendLayout();
        // 
        // toolPanel
        // 
        toolPanel.BackColor = Color.FromArgb(245, 247, 250);
        toolPanel.Controls.Add(_btnNew);
        toolPanel.Controls.Add(_btnEdit);
        toolPanel.Controls.Add(_btnDelete);
        toolPanel.Controls.Add(_btnToggle);
        toolPanel.Controls.Add(_btnRun);
        toolPanel.Controls.Add(_btnCycle);
        toolPanel.Dock = DockStyle.Top;
        toolPanel.Location = new Point(0, 0);
        toolPanel.Name = "toolPanel";
        toolPanel.Size = new Size(2066, 44);
        toolPanel.TabIndex = 0;
        // 
        // _btnNew
        // 
        _btnNew.BackColor = Color.FromArgb(52, 152, 219);
        _btnNew.FlatAppearance.MouseOverBackColor = Color.FromArgb(130, 195, 235);
        _btnNew.FlatStyle = FlatStyle.Flat;
        _btnNew.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        _btnNew.ForeColor = Color.White;
        _btnNew.Location = new Point(8, 7);
        _btnNew.Name = "_btnNew";
        _btnNew.Size = new Size(90, 30);
        _btnNew.TabIndex = 0;
        _btnNew.Text = "＋ 新建";
        _btnNew.UseVisualStyleBackColor = false;
        // 
        // _btnEdit
        // 
        _btnEdit.BackColor = Color.FromArgb(155, 89, 182);
        _btnEdit.FlatAppearance.MouseOverBackColor = Color.FromArgb(190, 130, 215);
        _btnEdit.FlatStyle = FlatStyle.Flat;
        _btnEdit.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        _btnEdit.ForeColor = Color.White;
        _btnEdit.Location = new Point(104, 7);
        _btnEdit.Name = "_btnEdit";
        _btnEdit.Size = new Size(90, 30);
        _btnEdit.TabIndex = 1;
        _btnEdit.Text = "✏ 编辑";
        _btnEdit.UseVisualStyleBackColor = false;
        // 
        // _btnDelete
        // 
        _btnDelete.BackColor = Color.FromArgb(149, 165, 166);
        _btnDelete.FlatAppearance.MouseOverBackColor = Color.FromArgb(185, 198, 199);
        _btnDelete.FlatStyle = FlatStyle.Flat;
        _btnDelete.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        _btnDelete.ForeColor = Color.White;
        _btnDelete.Location = new Point(200, 7);
        _btnDelete.Name = "_btnDelete";
        _btnDelete.Size = new Size(90, 30);
        _btnDelete.TabIndex = 2;
        _btnDelete.Text = "🗑 删除";
        _btnDelete.UseVisualStyleBackColor = false;
        // 
        // _btnToggle
        // 
        _btnToggle.BackColor = Color.FromArgb(46, 204, 113);
        _btnToggle.FlatAppearance.MouseOverBackColor = Color.FromArgb(100, 230, 155);
        _btnToggle.FlatStyle = FlatStyle.Flat;
        _btnToggle.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        _btnToggle.ForeColor = Color.White;
        _btnToggle.Location = new Point(296, 7);
        _btnToggle.Name = "_btnToggle";
        _btnToggle.Size = new Size(90, 30);
        _btnToggle.TabIndex = 3;
        _btnToggle.Text = "☑ 启用";
        _btnToggle.UseVisualStyleBackColor = false;
        // 
        // _btnRun
        // 
        _btnRun.BackColor = Color.FromArgb(230, 126, 34);
        _btnRun.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 170, 100);
        _btnRun.FlatStyle = FlatStyle.Flat;
        _btnRun.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        _btnRun.ForeColor = Color.White;
        _btnRun.Location = new Point(392, 7);
        _btnRun.Name = "_btnRun";
        _btnRun.Size = new Size(90, 30);
        _btnRun.TabIndex = 4;
        _btnRun.Text = "▶ 执行";
        _btnRun.UseVisualStyleBackColor = false;
        // 
        // _btnCycle
        // 
        _btnCycle.BackColor = Color.FromArgb(41, 128, 185);
        _btnCycle.FlatAppearance.MouseOverBackColor = Color.FromArgb(90, 170, 220);
        _btnCycle.FlatStyle = FlatStyle.Flat;
        _btnCycle.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        _btnCycle.ForeColor = Color.White;
        _btnCycle.Location = new Point(488, 7);
        _btnCycle.Name = "_btnCycle";
        _btnCycle.Size = new Size(110, 30);
        _btnCycle.TabIndex = 5;
        _btnCycle.Text = "🔄 启动循环";
        _btnCycle.UseVisualStyleBackColor = false;
        // 
        // mainSplit
        // 
        mainSplit.Dock = DockStyle.Fill;
        mainSplit.Location = new Point(0, 44);
        mainSplit.Name = "mainSplit";
        // 
        // mainSplit.Panel1
        // 
        mainSplit.Panel1.Controls.Add(leftBorder);
        mainSplit.Panel1MinSize = 80;
        // 
        // mainSplit.Panel2
        // 
        mainSplit.Panel2.Controls.Add(rightSplit);
        mainSplit.Panel2MinSize = 80;
        mainSplit.Size = new Size(2066, 1056);
        mainSplit.SplitterDistance = 909;
        mainSplit.TabIndex = 1;
        // 
        // leftBorder
        // 
        leftBorder.BorderStyle = BorderStyle.FixedSingle;
        leftBorder.Controls.Add(_dgvRules);
        leftBorder.Dock = DockStyle.Fill;
        leftBorder.Location = new Point(0, 0);
        leftBorder.Name = "leftBorder";
        leftBorder.Padding = new Padding(4);
        leftBorder.Size = new Size(909, 1056);
        leftBorder.TabIndex = 0;
        // 
        // _dgvRules
        // 
        _dgvRules.AllowUserToAddRows = false;
        _dgvRules.BackgroundColor = Color.White;
        _dgvRules.BorderStyle = BorderStyle.None;
        _dgvRules.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        _dgvRules.Columns.AddRange(new DataGridViewColumn[] { _colRName, _colREnabled, _colRCycle, _colRTime, _colRResult, _colRError });
        _dgvRules.Dock = DockStyle.Fill;
        _dgvRules.Font = new Font("微软雅黑", 9F);
        _dgvRules.Location = new Point(4, 4);
        _dgvRules.MultiSelect = false;
        _dgvRules.Name = "_dgvRules";
        _dgvRules.ReadOnly = true;
        _dgvRules.RowHeadersVisible = false;
        _dgvRules.RowHeadersWidth = 51;
        _dgvRules.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _dgvRules.Size = new Size(899, 1046);
        _dgvRules.TabIndex = 0;
        // 
        // _colRName
        // 
        _colRName.HeaderText = "规则名称";
        _colRName.MinimumWidth = 6;
        _colRName.Name = "_colRName";
        _colRName.ReadOnly = true;
        _colRName.Width = 120;
        // 
        // _colREnabled
        // 
        _colREnabled.HeaderText = "启用";
        _colREnabled.MinimumWidth = 6;
        _colREnabled.Name = "_colREnabled";
        _colREnabled.ReadOnly = true;
        _colREnabled.Width = 50;
        // 
        // _colRCycle
        // 
        _colRCycle.HeaderText = "周期(ms)";
        _colRCycle.MinimumWidth = 6;
        _colRCycle.Name = "_colRCycle";
        _colRCycle.ReadOnly = true;
        _colRCycle.Width = 80;
        // 
        // _colRTime
        // 
        _colRTime.HeaderText = "最后执行";
        _colRTime.MinimumWidth = 6;
        _colRTime.Name = "_colRTime";
        _colRTime.ReadOnly = true;
        _colRTime.Width = 130;
        // 
        // _colRResult
        // 
        _colRResult.HeaderText = "结果";
        _colRResult.MinimumWidth = 6;
        _colRResult.Name = "_colRResult";
        _colRResult.ReadOnly = true;
        _colRResult.Width = 50;
        // 
        // _colRError
        // 
        _colRError.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        _colRError.HeaderText = "错误信息";
        _colRError.MinimumWidth = 6;
        _colRError.Name = "_colRError";
        _colRError.ReadOnly = true;
        // 
        // rightSplit
        // 
        rightSplit.Dock = DockStyle.Fill;
        rightSplit.Location = new Point(0, 0);
        rightSplit.Name = "rightSplit";
        // 
        // rightSplit.Panel1
        // 
        rightSplit.Panel1.Controls.Add(scriptBorder);
        rightSplit.Panel1MinSize = 80;
        // 
        // rightSplit.Panel2
        // 
        rightSplit.Panel2.Controls.Add(logBorder);
        rightSplit.Panel2MinSize = 60;
        rightSplit.Size = new Size(1153, 1056);
        rightSplit.SplitterDistance = 614;
        rightSplit.SplitterWidth = 6;
        rightSplit.TabIndex = 0;
        // 
        // scriptBorder
        // 
        scriptBorder.BackColor = Color.White;
        scriptBorder.BorderStyle = BorderStyle.FixedSingle;
        scriptBorder.Controls.Add(_txtScript);
        scriptBorder.Controls.Add(lblScript);
        scriptBorder.Dock = DockStyle.Fill;
        scriptBorder.Location = new Point(0, 0);
        scriptBorder.Name = "scriptBorder";
        scriptBorder.Padding = new Padding(4);
        scriptBorder.Size = new Size(614, 1056);
        scriptBorder.TabIndex = 0;
        // 
        // _txtScript
        // 
        _txtScript.BackColor = Color.FromArgb(30, 30, 30);
        _txtScript.BorderStyle = BorderStyle.None;
        _txtScript.Dock = DockStyle.Fill;
        _txtScript.Font = new Font("Consolas", 10F);
        _txtScript.ForeColor = Color.FromArgb(220, 220, 220);
        _txtScript.Location = new Point(4, 28);
        _txtScript.Multiline = true;
        _txtScript.Name = "_txtScript";
        _txtScript.ScrollBars = ScrollBars.Vertical;
        _txtScript.Size = new Size(604, 1022);
        _txtScript.TabIndex = 1;
        // 
        // lblScript
        // 
        lblScript.Dock = DockStyle.Top;
        lblScript.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        lblScript.ForeColor = Color.FromArgb(44, 62, 80);
        lblScript.Location = new Point(4, 4);
        lblScript.Name = "lblScript";
        lblScript.Size = new Size(604, 24);
        lblScript.TabIndex = 0;
        lblScript.Text = "📝 ST 脚本编辑器（IF/THEN/ELSE/END_IF、AND/OR/NOT、比较、赋值）";
        lblScript.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // logBorder
        // 
        logBorder.BackColor = Color.FromArgb(245, 247, 250);
        logBorder.BorderStyle = BorderStyle.FixedSingle;
        logBorder.Controls.Add(_lblStatus);
        logBorder.Controls.Add(_rtbLog);
        logBorder.Controls.Add(lblLog);
        logBorder.Dock = DockStyle.Fill;
        logBorder.Location = new Point(0, 0);
        logBorder.Name = "logBorder";
        logBorder.Padding = new Padding(4);
        logBorder.Size = new Size(533, 1056);
        logBorder.TabIndex = 0;
        // 
        // _lblStatus
        // 
        _lblStatus.Dock = DockStyle.Bottom;
        _lblStatus.Font = new Font("微软雅黑", 8.5F);
        _lblStatus.ForeColor = Color.FromArgb(100, 100, 120);
        _lblStatus.Location = new Point(4, 1030);
        _lblStatus.Name = "_lblStatus";
        _lblStatus.Size = new Size(523, 20);
        _lblStatus.TabIndex = 2;
        _lblStatus.Text = "就绪";
        _lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _rtbLog
        // 
        _rtbLog.BackColor = Color.FromArgb(250, 250, 252);
        _rtbLog.BorderStyle = BorderStyle.None;
        _rtbLog.Dock = DockStyle.Fill;
        _rtbLog.Font = new Font("Consolas", 9F);
        _rtbLog.Location = new Point(4, 28);
        _rtbLog.Name = "_rtbLog";
        _rtbLog.ReadOnly = true;
        _rtbLog.Size = new Size(523, 1022);
        _rtbLog.TabIndex = 1;
        _rtbLog.Text = "";
        // 
        // lblLog
        // 
        lblLog.Dock = DockStyle.Top;
        lblLog.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        lblLog.ForeColor = Color.FromArgb(44, 62, 80);
        lblLog.Location = new Point(4, 4);
        lblLog.Name = "lblLog";
        lblLog.Size = new Size(523, 24);
        lblLog.TabIndex = 0;
        lblLog.Text = "📋 执行日志";
        lblLog.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // LogicControlTab
        // 
        BackColor = Color.FromArgb(237, 239, 244);
        Controls.Add(mainSplit);
        Controls.Add(toolPanel);
        Name = "LogicControlTab";
        Size = new Size(2066, 1100);
        toolPanel.ResumeLayout(false);
        mainSplit.Panel1.ResumeLayout(false);
        mainSplit.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)mainSplit).EndInit();
        mainSplit.ResumeLayout(false);
        leftBorder.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_dgvRules).EndInit();
        rightSplit.Panel1.ResumeLayout(false);
        rightSplit.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)rightSplit).EndInit();
        rightSplit.ResumeLayout(false);
        scriptBorder.ResumeLayout(false);
        scriptBorder.PerformLayout();
        logBorder.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    // 注意：Dispose(bool) 已在 LogicControlTab.cs 中统一定义，此处不重复
}
