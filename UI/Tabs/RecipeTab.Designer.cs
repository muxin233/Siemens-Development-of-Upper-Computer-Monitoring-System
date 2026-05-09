namespace PLC_Monitor.UI.Tabs;

partial class RecipeTab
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
        this.lstRecipes = new System.Windows.Forms.ListBox();
        this.dgvItems = new System.Windows.Forms.DataGridView();
        this.lblRecipeName = new System.Windows.Forms.Label();
        this.lblTitle = new System.Windows.Forms.Label();
        this.descLbl = new System.Windows.Forms.Label();
        this.txtDesc = new System.Windows.Forms.TextBox();
        this.btnPanel = new System.Windows.Forms.Panel();
        ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).BeginInit();
        this.SuspendLayout();

        // lblTitle
        this.lblTitle.AutoSize = true;
        this.lblTitle.Font = new System.Drawing.Font("微软雅黑", 13F, System.Drawing.FontStyle.Bold);
        this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
        this.lblTitle.Location = new System.Drawing.Point(12, 12);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(91, 22);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "配方管理";

        // lstRecipes（左列配方列表）
        this.lstRecipes.BackColor = System.Drawing.Color.White;
        this.lstRecipes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.lstRecipes.Font = new System.Drawing.Font("微软雅黑", 10F);
        this.lstRecipes.FormattingEnabled = true;
        this.lstRecipes.ItemHeight = 18;
        this.lstRecipes.Location = new System.Drawing.Point(12, 42);
        this.lstRecipes.Name = "lstRecipes";
        this.lstRecipes.Size = new System.Drawing.Size(200, 520);
        this.lstRecipes.TabIndex = 1;

        // lblRecipeName
        this.lblRecipeName.AutoSize = true;
        this.lblRecipeName.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold);
        this.lblRecipeName.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
        this.lblRecipeName.Location = new System.Drawing.Point(224, 42);
        this.lblRecipeName.Name = "lblRecipeName";
        this.lblRecipeName.Size = new System.Drawing.Size(79, 19);
        this.lblRecipeName.TabIndex = 2;
        this.lblRecipeName.Text = "配方参数";

        // descLbl
        this.descLbl.AutoSize = true;
        this.descLbl.Font = new System.Drawing.Font("微软雅黑", 9F);
        this.descLbl.ForeColor = System.Drawing.Color.FromArgb(80, 80, 100);
        this.descLbl.Location = new System.Drawing.Point(224, 69);
        this.descLbl.Name = "descLbl";
        this.descLbl.Size = new System.Drawing.Size(40, 17);
        this.descLbl.TabIndex = 3;
        this.descLbl.Text = "描述：";

        // txtDesc
        this.txtDesc.Font = new System.Drawing.Font("微软雅黑", 9F);
        this.txtDesc.Location = new System.Drawing.Point(268, 67);
        this.txtDesc.Name = "txtDesc";
        this.txtDesc.Size = new System.Drawing.Size(500, 23);
        this.txtDesc.TabIndex = 4;

        // dgvItems
        this.dgvItems.AllowUserToAddRows = true;
        this.dgvItems.BackgroundColor = System.Drawing.Color.White;
        this.dgvItems.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.dgvItems.ColumnHeadersHeight = 28;
        this.dgvItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        this.dgvItems.Font = new System.Drawing.Font("微软雅黑", 9F);
        this.dgvItems.Location = new System.Drawing.Point(224, 100);
        this.dgvItems.MultiSelect = false;
        this.dgvItems.Name = "dgvItems";
        this.dgvItems.RowHeadersVisible = false;
        this.dgvItems.RowTemplate.Height = 26;
        this.dgvItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvItems.Size = new System.Drawing.Size(720, 430);
        this.dgvItems.TabIndex = 5;

        // btnPanel
        this.btnPanel.BackColor = System.Drawing.Color.Transparent;
        this.btnPanel.Location = new System.Drawing.Point(224, 536);
        this.btnPanel.Name = "btnPanel";
        this.btnPanel.Size = new System.Drawing.Size(720, 36);
        this.btnPanel.TabIndex = 6;

        // RecipeTab
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(237, 239, 244);
        this.Controls.Add(this.btnPanel);
        this.Controls.Add(this.dgvItems);
        this.Controls.Add(this.txtDesc);
        this.Controls.Add(this.descLbl);
        this.Controls.Add(this.lblRecipeName);
        this.Controls.Add(this.lstRecipes);
        this.Controls.Add(this.lblTitle);
        this.Name = "RecipeTab";
        this.Size = new System.Drawing.Size(964, 600);
        ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.ListBox lstRecipes;
    private System.Windows.Forms.DataGridView dgvItems;
    private System.Windows.Forms.Label lblRecipeName;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label descLbl;
    private System.Windows.Forms.TextBox txtDesc;
    private System.Windows.Forms.Panel btnPanel;
}
