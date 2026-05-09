using System.Drawing;
using System.Windows.Forms;

namespace PLC_Monitor.UI.Dialogs
{
    partial class LoginDialog
    {
        private System.ComponentModel.IContainer components = null;

        // 控件字段声明
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblUser;
        private TextBox txtUsername;
        private Label lblPwd;
        private TextBox txtPassword;
        private Label lblError;
        private Button btnLogin;
        private Button btnCancel;
        private Label lblHint;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new Label();
            this.lblSubtitle = new Label();
            this.lblUser = new Label();
            this.txtUsername = new TextBox();
            this.lblPwd = new Label();
            this.txtPassword = new TextBox();
            this.lblError = new Label();
            this.btnLogin = new Button();
            this.btnCancel = new Button();
            this.lblHint = new Label();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = false;
            this.lblTitle.Font = new Font("微软雅黑", 14F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.FromArgb(44, 62, 80);
            this.lblTitle.Location = new Point(0, 25);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(400, 35);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "PLC 上位机监控系统";
            this.lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = false;
            this.lblSubtitle.Font = new Font("微软雅黑", 9F);
            this.lblSubtitle.ForeColor = Color.FromArgb(120, 120, 140);
            this.lblSubtitle.Location = new Point(0, 60);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new Size(400, 22);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "请输入账号密码登录";
            this.lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblUser
            // 
            this.lblUser.Font = new Font("微软雅黑", 9F);
            this.lblUser.ForeColor = Color.FromArgb(80, 80, 100);
            this.lblUser.Location = new Point(50, 95);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new Size(60, 24);
            this.lblUser.TabIndex = 2;
            this.lblUser.Text = "账  号";
            this.lblUser.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtUsername
            // 
            this.txtUsername.BorderStyle = BorderStyle.FixedSingle;
            this.txtUsername.Font = new Font("微软雅黑", 10F);
            this.txtUsername.Location = new Point(115, 93);
            this.txtUsername.MaxLength = 32;
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new Size(210, 26);
            this.txtUsername.TabIndex = 3;
            // 
            // lblPwd
            // 
            this.lblPwd.Font = new Font("微软雅黑", 9F);
            this.lblPwd.ForeColor = Color.FromArgb(80, 80, 100);
            this.lblPwd.Location = new Point(50, 130);
            this.lblPwd.Name = "lblPwd";
            this.lblPwd.Size = new Size(60, 24);
            this.lblPwd.TabIndex = 4;
            this.lblPwd.Text = "密  码";
            this.lblPwd.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtPassword
            // 
            this.txtPassword.BorderStyle = BorderStyle.FixedSingle;
            this.txtPassword.Font = new Font("微软雅黑", 10F);
            this.txtPassword.Location = new Point(115, 128);
            this.txtPassword.MaxLength = 32;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new Size(210, 26);
            this.txtPassword.TabIndex = 5;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // lblError
            // 
            this.lblError.AutoSize = false;
            this.lblError.Font = new Font("微软雅黑", 8F);
            this.lblError.ForeColor = Color.FromArgb(231, 76, 60);
            this.lblError.Location = new Point(115, 155);
            this.lblError.Name = "lblError";
            this.lblError.Size = new Size(210, 18);
            this.lblError.TabIndex = 6;
            this.lblError.Text = "";
            this.lblError.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnLogin
            // 
            this.btnLogin.BackColor = Color.FromArgb(46, 204, 113);
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.FlatStyle = FlatStyle.Flat;
            this.btnLogin.Font = new Font("微软雅黑", 10F, FontStyle.Bold);
            this.btnLogin.ForeColor = Color.White;
            this.btnLogin.Location = new Point(115, 185);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new Size(100, 36);
            this.btnLogin.TabIndex = 7;
            this.btnLogin.Text = "登  录";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.BtnLogin_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = Color.FromArgb(149, 165, 166);
            this.btnCancel.DialogResult = DialogResult.Cancel;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = FlatStyle.Flat;
            this.btnCancel.Font = new Font("微软雅黑", 10F, FontStyle.Bold);
            this.btnCancel.ForeColor = Color.White;
            this.btnCancel.Location = new Point(225, 185);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new Size(100, 36);
            this.btnCancel.TabIndex = 8;
            this.btnCancel.Text = "取  消";
            this.btnCancel.UseVisualStyleBackColor = false;
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = false;
            this.lblHint.Font = new Font("微软雅黑", 8F);
            this.lblHint.ForeColor = Color.FromArgb(150, 150, 170);
            this.lblHint.Location = new Point(0, 235);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new Size(400, 18);
            this.lblHint.TabIndex = 9;
            this.lblHint.Text = "默认账号：admin  密码：admin123";
            this.lblHint.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // LoginDialog
            // 
            this.AcceptButton = this.btnLogin;
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(237, 239, 244);
            this.CancelButton = this.btnCancel;
            this.ClientSize = new Size(400, 280);
            this.Controls.AddRange(new Control[] {
                this.lblTitle, this.lblSubtitle, this.lblUser, this.txtUsername,
                this.lblPwd, this.txtPassword, this.lblError,
                this.btnLogin, this.btnCancel, this.lblHint });
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LoginDialog";
            this.Padding = new Padding(0);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "PLC Monitor - 登录";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}
