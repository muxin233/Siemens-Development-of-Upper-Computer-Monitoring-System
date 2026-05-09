namespace PLC_Monitor.UI.Tabs;

partial class DataCleanupTab
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    #region 组件设计器生成的代码

    private void InitializeComponent()
    {
        this.rbDataRecording = new System.Windows.Forms.RadioButton();
        this.rbOperationLog = new System.Windows.Forms.RadioButton();
        this.dtpBefore = new System.Windows.Forms.DateTimePicker();
        this.lblPreview = new System.Windows.Forms.Label();
        this.btnPreview = new System.Windows.Forms.Button();
        this.btnExecute = new System.Windows.Forms.Button();
        this.rtbLog = new System.Windows.Forms.RichTextBox();
        this.grpTable = new System.Windows.Forms.GroupBox();
        this.grpDate = new System.Windows.Forms.GroupBox();
        this.btnRow = new System.Windows.Forms.FlowLayoutPanel();
        this.lblWarning = new System.Windows.Forms.Label();
        this.lblTitle = new System.Windows.Forms.Label();
        this.grpDate.SuspendLayout();
        this.grpTable.SuspendLayout();
        this.btnRow.SuspendLayout();
        this.SuspendLayout();

        // lblTitle
        this.lblTitle.AutoSize = true;
        this.lblTitle.Font = new System.Drawing.Font("微软雅黑", 13F, System.Drawing.FontStyle.Bold);
        this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
        this.lblTitle.Location = new System.Drawing.Point(12, 12);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(91, 22);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "数据清洗";

        // lblWarning
        this.lblWarning.AutoSize = true;
        this.lblWarning.Font = new System.Drawing.Font("微软雅黑", 9F);
        this.lblWarning.ForeColor = System.Drawing.Color.FromArgb(230, 126, 34);
        this.lblWarning.Location = new System.Drawing.Point(12, 40);
        this.lblWarning.Name = "lblWarning";
        this.lblWarning.Size = new System.Drawing.Size(245, 16);
        this.lblWarning.TabIndex = 1;
        this.lblWarning.Text = "⚠ 管理员功能：清理历史数据以回收数据库空间";

        // grpTable
        this.grpTable.Controls.Add(this.rbDataRecording);
        this.grpTable.Controls.Add(this.rbOperationLog);
        this.grpTable.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.grpTable.Font = new System.Drawing.Font("微软雅黑", 9F);
        this.grpTable.Location = new System.Drawing.Point(12, 68);
        this.grpTable.Name = "grpTable";
        this.grpTable.Size = new System.Drawing.Size(940, 60);
        this.grpTable.TabIndex = 2;
        this.grpTable.TabStop = false;
        this.grpTable.Text = "选择数据表";

        // rbDataRecording
        this.rbDataRecording.AutoSize = true;
        this.rbDataRecording.Checked = true;
        this.rbDataRecording.Font = new System.Drawing.Font("微软雅黑", 9F);
        this.rbDataRecording.Location = new System.Drawing.Point(20, 28);
        this.rbDataRecording.Name = "rbDataRecording";
        this.rbDataRecording.Size = new System.Drawing.Size(210, 20);
        this.rbDataRecording.TabIndex = 0;
        this.rbDataRecording.TabStop = true;
        this.rbDataRecording.Text = "数据记录 (DataRecording)";
        this.rbDataRecording.UseVisualStyleBackColor = true;

        // rbOperationLog
        this.rbOperationLog.AutoSize = true;
        this.rbOperationLog.Font = new System.Drawing.Font("微软雅黑", 9F);
        this.rbOperationLog.Location = new System.Drawing.Point(260, 28);
        this.rbOperationLog.Name = "rbOperationLog";
        this.rbOperationLog.Size = new System.Drawing.Size(190, 20);
        this.rbOperationLog.TabIndex = 1;
        this.rbOperationLog.Text = "操作日志 (OperationLog)";
        this.rbOperationLog.UseVisualStyleBackColor = true;

        // grpDate
        this.grpDate.Controls.Add(this.dtpBefore);
        this.grpDate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.grpDate.Font = new System.Drawing.Font("微软雅黑", 9F);
        this.grpDate.Location = new System.Drawing.Point(12, 140);
        this.grpDate.Name = "grpDate";
        this.grpDate.Size = new System.Drawing.Size(940, 70);
        this.grpDate.TabIndex = 3;
        this.grpDate.TabStop = false;
        this.grpDate.Text = "清理条件";

        // dtpBefore
        this.dtpBefore.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dtpBefore.Location = new System.Drawing.Point(220, 26);
        this.dtpBefore.Name = "dtpBefore";
        this.dtpBefore.Size = new System.Drawing.Size(130, 26);
        this.dtpBefore.TabIndex = 0;

        // lblPreview
        this.lblPreview.AutoSize = true;
        this.lblPreview.Font = new System.Drawing.Font("微软雅黑", 9F);
        this.lblPreview.ForeColor = System.Drawing.Color.FromArgb(100, 100, 120);
        this.lblPreview.Location = new System.Drawing.Point(12, 222);
        this.lblPreview.Name = "lblPreview";
        this.lblPreview.Size = new System.Drawing.Size(228, 16);
        this.lblPreview.TabIndex = 4;
        this.lblPreview.Text = "点击「预览」查看将删除的记录数";

        // btnRow
        this.btnRow.AutoSize = true;
        this.btnRow.BackColor = System.Drawing.Color.Transparent;
        this.btnRow.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
        this.btnRow.Location = new System.Drawing.Point(12, 250);
        this.btnRow.Name = "btnRow";
        this.btnRow.Size = new System.Drawing.Size(360, 36);
        this.btnRow.TabIndex = 5;

        // btnPreview
        this.btnPreview.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
        this.btnPreview.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnPreview.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnPreview.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
        this.btnPreview.ForeColor = System.Drawing.Color.White;
        this.btnPreview.Location = new System.Drawing.Point(0, 0);
        this.btnPreview.Name = "btnPreview";
        this.btnPreview.Size = new System.Drawing.Size(100, 32);
        this.btnPreview.TabIndex = 0;
        this.btnPreview.Text = "🔍 预览";
        this.btnPreview.UseVisualStyleBackColor = false;

        // btnExecute
        this.btnExecute.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
        this.btnExecute.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnExecute.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnExecute.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
        this.btnExecute.ForeColor = System.Drawing.Color.White;
        this.btnExecute.Location = new System.Drawing.Point(106, 0);
        this.btnExecute.Name = "btnExecute";
        this.btnExecute.Size = new System.Drawing.Size(120, 32);
        this.btnExecute.TabIndex = 1;
        this.btnExecute.Text = "⚠ 执行清洗";
        this.btnExecute.UseVisualStyleBackColor = false;

        // rtbLog
        this.rtbLog.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom
            | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.rtbLog.BackColor = System.Drawing.Color.FromArgb(24, 24, 36);
        this.rtbLog.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.rtbLog.Font = new System.Drawing.Font("Consolas", 9F);
        this.rtbLog.ForeColor = System.Drawing.Color.FromArgb(80, 250, 123);
        this.rtbLog.Location = new System.Drawing.Point(12, 300);
        this.rtbLog.Name = "rtbLog";
        this.rtbLog.ReadOnly = true;
        this.rtbLog.Size = new System.Drawing.Size(940, 300);
        this.rtbLog.TabIndex = 6;
        this.rtbLog.Text = "";

        // DataCleanupTab
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.AutoSize = true;
        this.BackColor = System.Drawing.Color.FromArgb(237, 239, 244);
        this.Controls.Add(this.rtbLog);
        this.Controls.Add(this.btnRow);
        this.Controls.Add(this.lblPreview);
        this.Controls.Add(this.grpDate);
        this.Controls.Add(this.grpTable);
        this.Controls.Add(this.lblWarning);
        this.Controls.Add(this.lblTitle);
        this.Name = "DataCleanupTab";
        this.Padding = new System.Windows.Forms.Padding(12);
        this.Size = new System.Drawing.Size(964, 632);
        this.grpDate.ResumeLayout(false);
        this.grpTable.ResumeLayout(false);
        this.grpTable.PerformLayout();
        this.btnRow.ResumeLayout(false);
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.RadioButton rbDataRecording;
    private System.Windows.Forms.RadioButton rbOperationLog;
    private System.Windows.Forms.DateTimePicker dtpBefore;
    private System.Windows.Forms.Label lblPreview;
    private System.Windows.Forms.Button btnPreview;
    private System.Windows.Forms.Button btnExecute;
    private System.Windows.Forms.RichTextBox rtbLog;
    private System.Windows.Forms.GroupBox grpTable;
    private System.Windows.Forms.GroupBox grpDate;
    private System.Windows.Forms.FlowLayoutPanel btnRow;
    private System.Windows.Forms.Label lblWarning;
    private System.Windows.Forms.Label lblTitle;
}
