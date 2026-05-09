namespace PLC_Monitor.UI.Tabs;

partial class DataRecordingTab
{
    /// <summary>
    /// 必需的设计器变量。
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// 清理所有正在使用的资源。
    /// </summary>
    /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    #region 组件设计器生成的代码

    /// <summary>
    /// 设计器支持所需的方法 - 不要修改
    /// 使用代码编辑器修改此方法的内容。
    /// </summary>
    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
        dgv = new DataGridView();
        lblStatus = new Label();
        btnStart = new Button();
        btnStop = new Button();
        btnSettings = new Button();
        btnExportCsv = new Button();
        btnExportExcel = new Button();
        btnImportExcel = new Button();
        btnRefresh = new Button();
        btnSelectAll = new Button();
        btnDeleteSelected = new Button();
        dtpFrom = new DateTimePicker();
        dtpTo = new DateTimePicker();
        cmbFilterAddr = new ComboBox();
        toolbar = new FlowLayoutPanel();
        toolbar2 = new FlowLayoutPanel();
        filterPanel = new FlowLayoutPanel();
        lblFilterFrom = new Label();
        lblFilterTo = new Label();
        lblFilterAddr = new Label();
        lblTitle = new Label();
        ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
        toolbar.SuspendLayout();
        toolbar2.SuspendLayout();
        filterPanel.SuspendLayout();
        SuspendLayout();
        // 
        // dgv
        // 
        dgv.AllowUserToAddRows = false;
        dataGridViewCellStyle3.BackColor = Color.FromArgb(248, 250, 252);
        dgv.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.BackgroundColor = Color.White;
        dgv.BorderStyle = BorderStyle.None;
        dgv.ColumnHeadersHeight = 32;
        dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle4.BackColor = SystemColors.Window;
        dataGridViewCellStyle4.Font = new Font("微软雅黑", 9F);
        dataGridViewCellStyle4.ForeColor = SystemColors.ControlText;
        dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(52, 152, 219);
        dataGridViewCellStyle4.SelectionForeColor = Color.White;
        dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
        dgv.DefaultCellStyle = dataGridViewCellStyle4;
        dgv.Dock = DockStyle.Fill;
        dgv.EnableHeadersVisualStyles = false;
        dgv.Font = new Font("微软雅黑", 9F);
        dgv.GridColor = Color.FromArgb(230, 230, 235);
        dgv.Location = new Point(15, 134);
        dgv.Margin = new Padding(4, 4, 4, 4);
        dgv.Name = "dgv";
        dgv.ReadOnly = true;
        dgv.RowHeadersVisible = false;
        dgv.RowHeadersWidth = 51;
        dgv.RowTemplate.Height = 26;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.Size = new Size(1209, 596);
        dgv.TabIndex = 10;
        // 
        // lblStatus
        // 
        lblStatus.AutoSize = true;
        lblStatus.Font = new Font("微软雅黑", 9F);
        lblStatus.ForeColor = Color.FromArgb(100, 100, 120);
        lblStatus.Location = new Point(961, 0);
        lblStatus.Margin = new Padding(4, 0, 4, 0);
        lblStatus.Name = "lblStatus";
        lblStatus.Padding = new Padding(0, 6, 0, 0);
        lblStatus.Size = new Size(54, 26);
        lblStatus.TabIndex = 11;
        lblStatus.Text = "未记录";
        lblStatus.Click += lblStatus_Click;
        // 
        // btnStart
        // 
        btnStart.BackColor = Color.FromArgb(46, 204, 113);
        btnStart.Cursor = Cursors.Hand;
        btnStart.FlatStyle = FlatStyle.Flat;
        btnStart.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        btnStart.ForeColor = Color.White;
        btnStart.Location = new Point(141, 4);
        btnStart.Margin = new Padding(4, 4, 4, 4);
        btnStart.Name = "btnStart";
        btnStart.Size = new Size(129, 35);
        btnStart.TabIndex = 21;
        btnStart.Text = "▶ 开始记录";
        btnStart.UseVisualStyleBackColor = false;
        // 
        // btnStop
        // 
        btnStop.BackColor = Color.FromArgb(231, 76, 60);
        btnStop.Cursor = Cursors.Hand;
        btnStop.Enabled = false;
        btnStop.FlatStyle = FlatStyle.Flat;
        btnStop.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        btnStop.ForeColor = Color.White;
        btnStop.Location = new Point(278, 4);
        btnStop.Margin = new Padding(4, 4, 4, 4);
        btnStop.Name = "btnStop";
        btnStop.Size = new Size(129, 35);
        btnStop.TabIndex = 22;
        btnStop.Text = "■ 停止记录";
        btnStop.UseVisualStyleBackColor = false;
        // 
        // btnSettings
        // 
        btnSettings.BackColor = Color.FromArgb(52, 152, 219);
        btnSettings.Cursor = Cursors.Hand;
        btnSettings.FlatStyle = FlatStyle.Flat;
        btnSettings.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        btnSettings.ForeColor = Color.White;
        btnSettings.Location = new Point(4, 4);
        btnSettings.Margin = new Padding(4, 4, 4, 4);
        btnSettings.Name = "btnSettings";
        btnSettings.Size = new Size(129, 35);
        btnSettings.TabIndex = 20;
        btnSettings.Text = "⚙ 采集设置";
        btnSettings.UseVisualStyleBackColor = false;
        // 
        // btnExportCsv
        // 
        btnExportCsv.BackColor = Color.FromArgb(155, 89, 182);
        btnExportCsv.Cursor = Cursors.Hand;
        btnExportCsv.FlatStyle = FlatStyle.Flat;
        btnExportCsv.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        btnExportCsv.ForeColor = Color.White;
        btnExportCsv.Location = new Point(526, 4);
        btnExportCsv.Margin = new Padding(4, 4, 4, 4);
        btnExportCsv.Name = "btnExportCsv";
        btnExportCsv.Size = new Size(129, 35);
        btnExportCsv.TabIndex = 24;
        btnExportCsv.Text = "📥 导出CSV";
        btnExportCsv.UseVisualStyleBackColor = false;
        // 
        // btnExportExcel
        // 
        btnExportExcel.BackColor = Color.FromArgb(46, 204, 113);
        btnExportExcel.Cursor = Cursors.Hand;
        btnExportExcel.FlatStyle = FlatStyle.Flat;
        btnExportExcel.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        btnExportExcel.ForeColor = Color.White;
        btnExportExcel.Location = new Point(663, 4);
        btnExportExcel.Margin = new Padding(4, 4, 4, 4);
        btnExportExcel.Name = "btnExportExcel";
        btnExportExcel.Size = new Size(141, 35);
        btnExportExcel.TabIndex = 25;
        btnExportExcel.Text = "📊 导出Excel";
        btnExportExcel.UseVisualStyleBackColor = false;
        // 
        // btnImportExcel
        // 
        btnImportExcel.BackColor = Color.FromArgb(230, 126, 34);
        btnImportExcel.Cursor = Cursors.Hand;
        btnImportExcel.FlatStyle = FlatStyle.Flat;
        btnImportExcel.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        btnImportExcel.ForeColor = Color.White;
        btnImportExcel.Location = new Point(812, 4);
        btnImportExcel.Margin = new Padding(4, 4, 4, 4);
        btnImportExcel.Name = "btnImportExcel";
        btnImportExcel.Size = new Size(141, 35);
        btnImportExcel.TabIndex = 26;
        btnImportExcel.Text = "📂 导入Excel";
        btnImportExcel.UseVisualStyleBackColor = false;
        // 
        // btnRefresh
        // 
        btnRefresh.BackColor = Color.FromArgb(52, 73, 94);
        btnRefresh.Cursor = Cursors.Hand;
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        btnRefresh.ForeColor = Color.White;
        btnRefresh.Location = new Point(415, 4);
        btnRefresh.Margin = new Padding(4, 4, 4, 4);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(103, 35);
        btnRefresh.TabIndex = 23;
        btnRefresh.Text = "🔄 刷新";
        btnRefresh.UseVisualStyleBackColor = false;
        // 
        // btnSelectAll
        // 
        btnSelectAll.BackColor = Color.FromArgb(52, 73, 94);
        btnSelectAll.Cursor = Cursors.Hand;
        btnSelectAll.FlatStyle = FlatStyle.Flat;
        btnSelectAll.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        btnSelectAll.ForeColor = Color.White;
        btnSelectAll.Location = new Point(4, 4);
        btnSelectAll.Margin = new Padding(4, 4, 4, 4);
        btnSelectAll.Name = "btnSelectAll";
        btnSelectAll.Size = new Size(103, 33);
        btnSelectAll.TabIndex = 30;
        btnSelectAll.Text = "☑ 全选";
        btnSelectAll.UseVisualStyleBackColor = false;
        // 
        // btnDeleteSelected
        // 
        btnDeleteSelected.BackColor = Color.FromArgb(192, 57, 43);
        btnDeleteSelected.Cursor = Cursors.Hand;
        btnDeleteSelected.FlatStyle = FlatStyle.Flat;
        btnDeleteSelected.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        btnDeleteSelected.ForeColor = Color.White;
        btnDeleteSelected.Location = new Point(115, 4);
        btnDeleteSelected.Margin = new Padding(4, 4, 4, 4);
        btnDeleteSelected.Name = "btnDeleteSelected";
        btnDeleteSelected.Size = new Size(129, 33);
        btnDeleteSelected.TabIndex = 31;
        btnDeleteSelected.Text = "🗑 删除选中";
        btnDeleteSelected.UseVisualStyleBackColor = false;
        // 
        // dtpFrom
        // 
        dtpFrom.Format = DateTimePickerFormat.Short;
        dtpFrom.Location = new Point(36, 4);
        dtpFrom.Margin = new Padding(4, 4, 4, 4);
        dtpFrom.Name = "dtpFrom";
        dtpFrom.Size = new Size(153, 27);
        dtpFrom.TabIndex = 1;
        // 
        // dtpTo
        // 
        dtpTo.Format = DateTimePickerFormat.Short;
        dtpTo.Location = new Point(237, 4);
        dtpTo.Margin = new Padding(4, 4, 4, 4);
        dtpTo.Name = "dtpTo";
        dtpTo.Size = new Size(153, 27);
        dtpTo.TabIndex = 3;
        // 
        // cmbFilterAddr
        // 
        cmbFilterAddr.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFilterAddr.Font = new Font("微软雅黑", 9F);
        cmbFilterAddr.FormattingEnabled = true;
        cmbFilterAddr.Location = new Point(453, 4);
        cmbFilterAddr.Margin = new Padding(4, 4, 4, 4);
        cmbFilterAddr.Name = "cmbFilterAddr";
        cmbFilterAddr.Size = new Size(192, 28);
        cmbFilterAddr.TabIndex = 5;
        // 
        // toolbar
        // 
        toolbar.AutoSize = true;
        toolbar.BackColor = Color.Transparent;
        toolbar.Controls.Add(btnSettings);
        toolbar.Controls.Add(btnStart);
        toolbar.Controls.Add(btnStop);
        toolbar.Controls.Add(btnRefresh);
        toolbar.Controls.Add(btnExportCsv);
        toolbar.Controls.Add(btnExportExcel);
        toolbar.Controls.Add(btnImportExcel);
        toolbar.Controls.Add(lblStatus);
        toolbar.Dock = DockStyle.Top;
        toolbar.Location = new Point(15, 14);
        toolbar.Margin = new Padding(4, 4, 4, 4);
        toolbar.Name = "toolbar";
        toolbar.Size = new Size(1209, 43);
        toolbar.TabIndex = 1;
        // 
        // toolbar2
        // 
        toolbar2.AutoSize = true;
        toolbar2.BackColor = Color.Transparent;
        toolbar2.Controls.Add(btnSelectAll);
        toolbar2.Controls.Add(btnDeleteSelected);
        toolbar2.Dock = DockStyle.Top;
        toolbar2.Location = new Point(15, 57);
        toolbar2.Margin = new Padding(4, 4, 4, 4);
        toolbar2.Name = "toolbar2";
        toolbar2.Size = new Size(1209, 41);
        toolbar2.TabIndex = 2;
        // 
        // filterPanel
        // 
        filterPanel.AutoSize = true;
        filterPanel.BackColor = Color.Transparent;
        filterPanel.Controls.Add(lblFilterFrom);
        filterPanel.Controls.Add(dtpFrom);
        filterPanel.Controls.Add(lblFilterTo);
        filterPanel.Controls.Add(dtpTo);
        filterPanel.Controls.Add(lblFilterAddr);
        filterPanel.Controls.Add(cmbFilterAddr);
        filterPanel.Dock = DockStyle.Top;
        filterPanel.Location = new Point(15, 98);
        filterPanel.Margin = new Padding(4, 4, 4, 4);
        filterPanel.Name = "filterPanel";
        filterPanel.Size = new Size(1209, 36);
        filterPanel.TabIndex = 3;
        // 
        // lblFilterFrom
        // 
        lblFilterFrom.AutoSize = true;
        lblFilterFrom.Font = new Font("微软雅黑", 9F);
        lblFilterFrom.Location = new Point(4, 0);
        lblFilterFrom.Margin = new Padding(4, 0, 4, 0);
        lblFilterFrom.Name = "lblFilterFrom";
        lblFilterFrom.Padding = new Padding(0, 5, 0, 0);
        lblFilterFrom.Size = new Size(24, 25);
        lblFilterFrom.TabIndex = 0;
        lblFilterFrom.Text = "从";
        // 
        // lblFilterTo
        // 
        lblFilterTo.AutoSize = true;
        lblFilterTo.Font = new Font("微软雅黑", 9F);
        lblFilterTo.Location = new Point(197, 0);
        lblFilterTo.Margin = new Padding(4, 0, 4, 0);
        lblFilterTo.Name = "lblFilterTo";
        lblFilterTo.Padding = new Padding(0, 5, 0, 0);
        lblFilterTo.Size = new Size(32, 25);
        lblFilterTo.TabIndex = 2;
        lblFilterTo.Text = "  至";
        // 
        // lblFilterAddr
        // 
        lblFilterAddr.AutoSize = true;
        lblFilterAddr.Font = new Font("微软雅黑", 9F);
        lblFilterAddr.Location = new Point(398, 0);
        lblFilterAddr.Margin = new Padding(4, 0, 4, 0);
        lblFilterAddr.Name = "lblFilterAddr";
        lblFilterAddr.Padding = new Padding(0, 5, 0, 0);
        lblFilterAddr.Size = new Size(47, 25);
        lblFilterAddr.TabIndex = 4;
        lblFilterAddr.Text = "  地址";
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("微软雅黑", 13F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(44, 62, 80);
        lblTitle.Location = new Point(15, 14);
        lblTitle.Margin = new Padding(4, 0, 4, 0);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(101, 30);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "数据记录";
        // 
        // DataRecordingTab
        // 
        AutoScaleDimensions = new SizeF(9F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(237, 239, 244);
        Controls.Add(dgv);
        Controls.Add(filterPanel);
        Controls.Add(toolbar2);
        Controls.Add(toolbar);
        Controls.Add(lblTitle);
        Margin = new Padding(4, 4, 4, 4);
        Name = "DataRecordingTab";
        Padding = new Padding(15, 14, 15, 14);
        Size = new Size(1239, 744);
        ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
        toolbar.ResumeLayout(false);
        toolbar.PerformLayout();
        toolbar2.ResumeLayout(false);
        filterPanel.ResumeLayout(false);
        filterPanel.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private System.Windows.Forms.DataGridView dgv;
    private System.Windows.Forms.Label lblStatus;
    private System.Windows.Forms.Button btnStart;
    private System.Windows.Forms.Button btnStop;
    private System.Windows.Forms.Button btnSettings;
    private System.Windows.Forms.Button btnExportCsv;
    private System.Windows.Forms.Button btnExportExcel;
    private System.Windows.Forms.Button btnImportExcel;
    private System.Windows.Forms.Button btnRefresh;
    private System.Windows.Forms.Button btnSelectAll;
    private System.Windows.Forms.Button btnDeleteSelected;
    private System.Windows.Forms.DateTimePicker dtpFrom;
    private System.Windows.Forms.DateTimePicker dtpTo;
    private System.Windows.Forms.ComboBox cmbFilterAddr;
    private System.Windows.Forms.FlowLayoutPanel toolbar;
    private System.Windows.Forms.FlowLayoutPanel toolbar2;
    private System.Windows.Forms.FlowLayoutPanel filterPanel;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblFilterFrom;
    private System.Windows.Forms.Label lblFilterTo;
    private System.Windows.Forms.Label lblFilterAddr;
}
