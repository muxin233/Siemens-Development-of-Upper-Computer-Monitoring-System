namespace PLC_Monitor.UI.Tabs;

partial class OperationLogTab
{
    private System.ComponentModel.IContainer components = null;

    #region 组件设计器生成的代码

    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        dgv = new DataGridView();
        cmbAction = new ComboBox();
        cmbOperator = new ComboBox();
        dtpFrom = new DateTimePicker();
        dtpTo = new DateTimePicker();
        txtSearch = new TextBox();
        lblCount = new Label();
        filterPanel = new FlowLayoutPanel();
        lblFilterFrom = new Label();
        lblFilterTo = new Label();
        lblFilterOperator = new Label();
        lblFilterAction = new Label();
        btnSearch = new Button();
        actionPanel = new FlowLayoutPanel();
        lblSearchKw = new Label();
        btnSearchKw = new Button();
        btnSelectAll = new Button();
        btnDeleteSelected = new Button();
        btnDeleteRange = new Button();
        btnExportExcel = new Button();
        lblTitle = new Label();
        ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
        filterPanel.SuspendLayout();
        actionPanel.SuspendLayout();
        SuspendLayout();
        // 
        // dgv
        // 
        dgv.AllowUserToAddRows = false;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
        dgv.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.BackgroundColor = Color.White;
        dgv.BorderStyle = BorderStyle.None;
        dgv.ColumnHeadersHeight = 32;
        dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = SystemColors.Window;
        dataGridViewCellStyle2.Font = new Font("微软雅黑", 9F);
        dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
        dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(52, 152, 219);
        dataGridViewCellStyle2.SelectionForeColor = Color.White;
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
        dgv.DefaultCellStyle = dataGridViewCellStyle2;
        dgv.Dock = DockStyle.Fill;
        dgv.EnableHeadersVisualStyles = false;
        dgv.Font = new Font("微软雅黑", 9F);
        dgv.GridColor = Color.FromArgb(230, 230, 235);
        dgv.Location = new Point(15, 92);
        dgv.Margin = new Padding(4, 4, 4, 4);
        dgv.Name = "dgv";
        dgv.ReadOnly = true;
        dgv.RowHeadersVisible = false;
        dgv.RowHeadersWidth = 51;
        dgv.RowTemplate.Height = 26;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.Size = new Size(1209, 638);
        dgv.TabIndex = 10;
        // 
        // cmbAction
        // 
        cmbAction.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbAction.Font = new Font("微软雅黑", 9F);
        cmbAction.FormattingEnabled = true;
        cmbAction.Location = new Point(658, 4);
        cmbAction.Margin = new Padding(4, 4, 4, 4);
        cmbAction.Name = "cmbAction";
        cmbAction.Size = new Size(153, 28);
        cmbAction.TabIndex = 7;
        // 
        // cmbOperator
        // 
        cmbOperator.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbOperator.Font = new Font("微软雅黑", 9F);
        cmbOperator.FormattingEnabled = true;
        cmbOperator.Location = new Point(468, 4);
        cmbOperator.Margin = new Padding(4, 4, 4, 4);
        cmbOperator.Name = "cmbOperator";
        cmbOperator.Size = new Size(127, 28);
        cmbOperator.TabIndex = 5;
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
        // txtSearch
        // 
        txtSearch.BorderStyle = BorderStyle.FixedSingle;
        txtSearch.Font = new Font("微软雅黑", 9F);
        txtSearch.Location = new Point(51, 4);
        txtSearch.Margin = new Padding(4, 4, 4, 4);
        txtSearch.Name = "txtSearch";
        txtSearch.Size = new Size(231, 27);
        txtSearch.TabIndex = 1;
        // 
        // lblCount
        // 
        lblCount.AutoSize = true;
        lblCount.Font = new Font("微软雅黑", 9F);
        lblCount.ForeColor = Color.FromArgb(100, 100, 120);
        lblCount.Location = new Point(917, 0);
        lblCount.Margin = new Padding(4, 0, 4, 0);
        lblCount.Name = "lblCount";
        lblCount.Padding = new Padding(10, 5, 0, 0);
        lblCount.Size = new Size(66, 25);
        lblCount.TabIndex = 9;
        lblCount.Text = "共 0 条";
        // 
        // filterPanel
        // 
        filterPanel.AutoSize = true;
        filterPanel.BackColor = Color.Transparent;
        filterPanel.Controls.Add(lblFilterFrom);
        filterPanel.Controls.Add(dtpFrom);
        filterPanel.Controls.Add(lblFilterTo);
        filterPanel.Controls.Add(dtpTo);
        filterPanel.Controls.Add(lblFilterOperator);
        filterPanel.Controls.Add(cmbOperator);
        filterPanel.Controls.Add(lblFilterAction);
        filterPanel.Controls.Add(cmbAction);
        filterPanel.Controls.Add(btnSearch);
        filterPanel.Controls.Add(lblCount);
        filterPanel.Dock = DockStyle.Top;
        filterPanel.Location = new Point(15, 14);
        filterPanel.Margin = new Padding(4, 4, 4, 4);
        filterPanel.Name = "filterPanel";
        filterPanel.Size = new Size(1209, 39);
        filterPanel.TabIndex = 1;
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
        // lblFilterOperator
        // 
        lblFilterOperator.AutoSize = true;
        lblFilterOperator.Font = new Font("微软雅黑", 9F);
        lblFilterOperator.Location = new Point(398, 0);
        lblFilterOperator.Margin = new Padding(4, 0, 4, 0);
        lblFilterOperator.Name = "lblFilterOperator";
        lblFilterOperator.Padding = new Padding(0, 5, 0, 0);
        lblFilterOperator.Size = new Size(62, 25);
        lblFilterOperator.TabIndex = 4;
        lblFilterOperator.Text = "  操作者";
        // 
        // lblFilterAction
        // 
        lblFilterAction.AutoSize = true;
        lblFilterAction.Font = new Font("微软雅黑", 9F);
        lblFilterAction.Location = new Point(603, 0);
        lblFilterAction.Margin = new Padding(4, 0, 4, 0);
        lblFilterAction.Name = "lblFilterAction";
        lblFilterAction.Padding = new Padding(0, 5, 0, 0);
        lblFilterAction.Size = new Size(47, 25);
        lblFilterAction.TabIndex = 6;
        lblFilterAction.Text = "  类型";
        // 
        // btnSearch
        // 
        btnSearch.BackColor = Color.FromArgb(52, 152, 219);
        btnSearch.Cursor = Cursors.Hand;
        btnSearch.FlatStyle = FlatStyle.Flat;
        btnSearch.Font = new Font("微软雅黑", 9F);
        btnSearch.ForeColor = Color.White;
        btnSearch.Location = new Point(819, 4);
        btnSearch.Margin = new Padding(4, 4, 4, 4);
        btnSearch.Name = "btnSearch";
        btnSearch.Size = new Size(90, 31);
        btnSearch.TabIndex = 8;
        btnSearch.Text = "查询";
        btnSearch.UseVisualStyleBackColor = false;
        // 
        // actionPanel
        // 
        actionPanel.AutoSize = true;
        actionPanel.BackColor = Color.Transparent;
        actionPanel.Controls.Add(lblSearchKw);
        actionPanel.Controls.Add(txtSearch);
        actionPanel.Controls.Add(btnSearchKw);
        actionPanel.Controls.Add(btnSelectAll);
        actionPanel.Controls.Add(btnDeleteSelected);
        actionPanel.Controls.Add(btnDeleteRange);
        actionPanel.Controls.Add(btnExportExcel);
        actionPanel.Dock = DockStyle.Top;
        actionPanel.Location = new Point(15, 53);
        actionPanel.Margin = new Padding(4, 4, 4, 4);
        actionPanel.Name = "actionPanel";
        actionPanel.Size = new Size(1209, 39);
        actionPanel.TabIndex = 2;
        // 
        // lblSearchKw
        // 
        lblSearchKw.AutoSize = true;
        lblSearchKw.Font = new Font("微软雅黑", 9F);
        lblSearchKw.Location = new Point(4, 0);
        lblSearchKw.Margin = new Padding(4, 0, 4, 0);
        lblSearchKw.Name = "lblSearchKw";
        lblSearchKw.Padding = new Padding(0, 5, 0, 0);
        lblSearchKw.Size = new Size(39, 25);
        lblSearchKw.TabIndex = 0;
        lblSearchKw.Text = "搜索";
        // 
        // btnSearchKw
        // 
        btnSearchKw.BackColor = Color.FromArgb(155, 89, 182);
        btnSearchKw.Cursor = Cursors.Hand;
        btnSearchKw.FlatStyle = FlatStyle.Flat;
        btnSearchKw.Font = new Font("微软雅黑", 9F);
        btnSearchKw.ForeColor = Color.White;
        btnSearchKw.Location = new Point(290, 4);
        btnSearchKw.Margin = new Padding(4, 4, 4, 4);
        btnSearchKw.Name = "btnSearchKw";
        btnSearchKw.Size = new Size(77, 31);
        btnSearchKw.TabIndex = 2;
        btnSearchKw.Text = "搜索";
        btnSearchKw.UseVisualStyleBackColor = false;
        // 
        // btnSelectAll
        // 
        btnSelectAll.BackColor = Color.FromArgb(52, 73, 94);
        btnSelectAll.Cursor = Cursors.Hand;
        btnSelectAll.FlatStyle = FlatStyle.Flat;
        btnSelectAll.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        btnSelectAll.ForeColor = Color.White;
        btnSelectAll.Location = new Point(375, 4);
        btnSelectAll.Margin = new Padding(4, 4, 4, 4);
        btnSelectAll.Name = "btnSelectAll";
        btnSelectAll.Size = new Size(96, 31);
        btnSelectAll.TabIndex = 3;
        btnSelectAll.Text = "☑ 全选";
        btnSelectAll.UseVisualStyleBackColor = false;
        // 
        // btnDeleteSelected
        // 
        btnDeleteSelected.BackColor = Color.FromArgb(231, 76, 60);
        btnDeleteSelected.Cursor = Cursors.Hand;
        btnDeleteSelected.FlatStyle = FlatStyle.Flat;
        btnDeleteSelected.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        btnDeleteSelected.ForeColor = Color.White;
        btnDeleteSelected.Location = new Point(479, 4);
        btnDeleteSelected.Margin = new Padding(4, 4, 4, 4);
        btnDeleteSelected.Name = "btnDeleteSelected";
        btnDeleteSelected.Size = new Size(116, 31);
        btnDeleteSelected.TabIndex = 4;
        btnDeleteSelected.Text = "删除选中";
        btnDeleteSelected.UseVisualStyleBackColor = false;
        // 
        // btnDeleteRange
        // 
        btnDeleteRange.BackColor = Color.FromArgb(192, 57, 43);
        btnDeleteRange.Cursor = Cursors.Hand;
        btnDeleteRange.FlatStyle = FlatStyle.Flat;
        btnDeleteRange.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        btnDeleteRange.ForeColor = Color.White;
        btnDeleteRange.Location = new Point(603, 4);
        btnDeleteRange.Margin = new Padding(4, 4, 4, 4);
        btnDeleteRange.Name = "btnDeleteRange";
        btnDeleteRange.Size = new Size(129, 31);
        btnDeleteRange.TabIndex = 5;
        btnDeleteRange.Text = "按条件删除";
        btnDeleteRange.UseVisualStyleBackColor = false;
        // 
        // btnExportExcel
        // 
        btnExportExcel.BackColor = Color.FromArgb(46, 204, 113);
        btnExportExcel.Cursor = Cursors.Hand;
        btnExportExcel.FlatStyle = FlatStyle.Flat;
        btnExportExcel.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
        btnExportExcel.ForeColor = Color.White;
        btnExportExcel.Location = new Point(740, 4);
        btnExportExcel.Margin = new Padding(4, 4, 4, 4);
        btnExportExcel.Name = "btnExportExcel";
        btnExportExcel.Size = new Size(129, 31);
        btnExportExcel.TabIndex = 6;
        btnExportExcel.Text = "📊 导出Excel";
        btnExportExcel.UseVisualStyleBackColor = false;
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
        lblTitle.Text = "操作日志";
        // 
        // OperationLogTab
        // 
        AutoScaleDimensions = new SizeF(9F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(237, 239, 244);
        Controls.Add(dgv);
        Controls.Add(actionPanel);
        Controls.Add(filterPanel);
        Controls.Add(lblTitle);
        Margin = new Padding(4, 4, 4, 4);
        Name = "OperationLogTab";
        Padding = new Padding(15, 14, 15, 14);
        Size = new Size(1239, 744);
        ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
        filterPanel.ResumeLayout(false);
        filterPanel.PerformLayout();
        actionPanel.ResumeLayout(false);
        actionPanel.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private System.Windows.Forms.DataGridView dgv;
    private System.Windows.Forms.ComboBox cmbAction;
    private System.Windows.Forms.ComboBox cmbOperator;
    private System.Windows.Forms.DateTimePicker dtpFrom;
    private System.Windows.Forms.DateTimePicker dtpTo;
    private System.Windows.Forms.TextBox txtSearch;
    private System.Windows.Forms.Label lblCount;
    private System.Windows.Forms.FlowLayoutPanel filterPanel;
    private System.Windows.Forms.FlowLayoutPanel actionPanel;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblFilterFrom;
    private System.Windows.Forms.Label lblFilterTo;
    private System.Windows.Forms.Label lblFilterOperator;
    private System.Windows.Forms.Label lblFilterAction;
    private System.Windows.Forms.Label lblSearchKw;
    private System.Windows.Forms.Button btnSearch;
    private System.Windows.Forms.Button btnSearchKw;
    private System.Windows.Forms.Button btnSelectAll;
    private System.Windows.Forms.Button btnDeleteSelected;
    private System.Windows.Forms.Button btnDeleteRange;
    private System.Windows.Forms.Button btnExportExcel;
}
