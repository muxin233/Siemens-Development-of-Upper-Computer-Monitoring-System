namespace PLC_Monitor.UI.Tabs;

partial class UsersTab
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
        this.dgv = new System.Windows.Forms.DataGridView();
        this.btnAdd = new System.Windows.Forms.Button();
        this.btnEdit = new System.Windows.Forms.Button();
        this.btnDelete = new System.Windows.Forms.Button();
        this.lblInfo = new System.Windows.Forms.Label();
        this.btnPanel = new System.Windows.Forms.Panel();
        this.lblTitle = new System.Windows.Forms.Label();
        ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
        this.SuspendLayout();

        // lblTitle
        this.lblTitle.AutoSize = true;
        this.lblTitle.Font = new System.Drawing.Font("微软雅黑", 13F, System.Drawing.FontStyle.Bold);
        this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
        this.lblTitle.Location = new System.Drawing.Point(12, 12);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(91, 22);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "用户管理";

        // lblInfo
        this.lblInfo.AutoSize = true;
        this.lblInfo.Font = new System.Drawing.Font("微软雅黑", 9F);
        this.lblInfo.ForeColor = System.Drawing.Color.FromArgb(100, 100, 120);
        this.lblInfo.Location = new System.Drawing.Point(12, 40);
        this.lblInfo.Name = "lblInfo";
        this.lblInfo.Size = new System.Drawing.Size(120, 16);
        this.lblInfo.TabIndex = 1;
        this.lblInfo.Text = "当前用户：未登录";

        // dgv
        this.dgv.AllowUserToAddRows = false;
        this.dgv.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        this.dgv.BackgroundColor = System.Drawing.Color.White;
        this.dgv.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this.dgv.ColumnHeadersHeight = 32;
        this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        this.dgv.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(52, 152, 219);
        this.dgv.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
        this.dgv.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgv.EnableHeadersVisualStyles = false;
        this.dgv.Font = new System.Drawing.Font("微软雅黑", 9F);
        this.dgv.GridColor = System.Drawing.Color.FromArgb(230, 230, 235);
        this.dgv.Location = new System.Drawing.Point(12, 68);
        this.dgv.MultiSelect = false;
        this.dgv.Name = "dgv";
        this.dgv.ReadOnly = true;
        this.dgv.RowHeadersVisible = false;
        this.dgv.RowTemplate.Height = 28;
        this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgv.Size = new System.Drawing.Size(940, 454);
        this.dgv.TabIndex = 2;

        // btnPanel
        this.btnPanel.BackColor = System.Drawing.Color.Transparent;
        this.btnPanel.Location = new System.Drawing.Point(12, 530);
        this.btnPanel.Name = "btnPanel";
        this.btnPanel.Size = new System.Drawing.Size(940, 44);
        this.btnPanel.TabIndex = 3;

        // UsersTab
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(237, 239, 244);
        this.Controls.Add(this.btnPanel);
        this.Controls.Add(this.dgv);
        this.Controls.Add(this.lblInfo);
        this.Controls.Add(this.lblTitle);
        this.Name = "UsersTab";
        this.Padding = new System.Windows.Forms.Padding(12);
        this.Size = new System.Drawing.Size(964, 600);
        ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.DataGridView dgv;
    private System.Windows.Forms.Button btnAdd;
    private System.Windows.Forms.Button btnEdit;
    private System.Windows.Forms.Button btnDelete;
    private System.Windows.Forms.Label lblInfo;
    private System.Windows.Forms.Panel btnPanel;
    private System.Windows.Forms.Label lblTitle;
}
