using System;
using System.Drawing;
using System.Windows.Forms;
using PLC_Monitor.Models;
using PLC_Monitor.Services;

namespace PLC_Monitor.UI.Tabs;

/// <summary>
/// 用户编辑对话框（添加 / 修改）
/// </summary>
public class UserEditDialog : Form
{
    public string Username { get; private set; } = "";
    public string Password { get; private set; } = "";
    public string Role { get; private set; } = UserRoles.Operator;
    public string DisplayName { get; private set; } = "";

    private readonly TextBox txtUsername;
    private readonly TextBox txtPassword;
    private readonly TextBox txtDisplayName;
    private readonly ComboBox cmbRole;
    private readonly bool _isEdit;

    public UserEditDialog(User? user = null)
    {
        _isEdit = user != null;
        Text = _isEdit ? "编辑用户" : "添加用户";
        Size = new Size(420, 340);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        BackColor = Color.FromArgb(237, 239, 244);

        int y = 20;
        Action<string, Point, Size> lbl = (text, loc, size)
            => Controls.Add(new Label { Text = text, Location = loc, Size = size, TextAlign = ContentAlignment.MiddleRight, ForeColor = Color.FromArgb(80, 80, 100), Font = new Font("微软雅黑", 9F) });

        lbl("账  号", new Point(20, y + 3), new Size(80, 24));
        txtUsername = new TextBox { Location = new Point(110, y), Size = new Size(260, 26), Font = new Font("微软雅黑", 9F), MaxLength = 32 };
        txtUsername.Text = user?.Username ?? "";
        txtUsername.ReadOnly = _isEdit;
        if (_isEdit) txtUsername.BackColor = Color.FromArgb(240, 240, 245);
        Controls.Add(txtUsername);

        if (!_isEdit) lbl("密  码", new Point(20, y + 38), new Size(80, 24));
        txtPassword = new TextBox { Location = new Point(110, y + 35), Size = new Size(260, 26), Font = new Font("微软雅黑", 9F), UseSystemPasswordChar = true, MaxLength = 32 };
        txtPassword.Text = "";
        Controls.Add(txtPassword);

        lbl("显示名", new Point(20, y + 73), new Size(80, 24));
        txtDisplayName = new TextBox { Location = new Point(110, y + 70), Size = new Size(260, 26), Font = new Font("微软雅黑", 9F), MaxLength = 32 };
        txtDisplayName.Text = user?.DisplayName ?? "";
        Controls.Add(txtDisplayName);

        lbl("角  色", new Point(20, y + 108), new Size(80, 24));
        cmbRole = new ComboBox
        {
            Location = new Point(110, y + 105), Size = new Size(150, 26),
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("微软雅黑", 9F)
        };
        cmbRole.Items.AddRange(new object[] { UserRoles.Admin, UserRoles.Operator, UserRoles.Visitor });
        cmbRole.SelectedIndex = 0;
        if (user != null) cmbRole.SelectedItem = user.Role;
        Controls.Add(cmbRole);

        var btnOK = new Button
        {
            Text = "确定", Location = new Point(160, y + 155), Size = new Size(90, 34),
            BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat, Font = new Font("微软雅黑", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnOK.FlatAppearance.BorderSize = 0;
        btnOK.Click += (_, _) =>
        {
            Username = txtUsername.Text.Trim();
            Password = txtPassword.Text;
            DisplayName = txtDisplayName.Text.Trim();
            Role = cmbRole.SelectedItem?.ToString() ?? UserRoles.Operator;

            if (string.IsNullOrEmpty(Username)) { MessageBox.Show("请输入账号！"); return; }
            if (!_isEdit && string.IsNullOrEmpty(Password)) { MessageBox.Show("请输入密码！"); return; }
            if (string.IsNullOrEmpty(DisplayName)) { MessageBox.Show("请输入显示名！"); return; }
            if (!_isEdit && Program.Database.UserExists(Username))
            { MessageBox.Show("账号已存在！"); return; }

            DialogResult = DialogResult.OK; Close();
        };
        Controls.Add(btnOK);

        var btnCancel = new Button
        {
            Text = "取消", Location = new Point(260, y + 155), Size = new Size(90, 34),
            BackColor = Color.FromArgb(149, 165, 166), ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat, Font = new Font("微软雅黑", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnCancel.FlatAppearance.BorderSize = 0;
        btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        Controls.Add(btnCancel);

        AcceptButton = btnOK; CancelButton = btnCancel;
    }
}
