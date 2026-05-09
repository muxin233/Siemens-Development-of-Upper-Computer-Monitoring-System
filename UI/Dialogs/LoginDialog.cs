using System;
using System.Drawing;
using System.Windows.Forms;
using PLC_Monitor.Models;
using PLC_Monitor.Services;

namespace PLC_Monitor.UI.Dialogs;

/// <summary>
/// 登录对话框（逻辑部分）
/// </summary>
public partial class LoginDialog : Form
{
    public bool IsLoggedIn { get; private set; }
    public User? LoggedInUser { get; private set; }

    public LoginDialog()
    {
        InitializeComponent();
    }

    private void BtnLogin_Click(object? sender, EventArgs e)
    {
        lblError.Text = "";
        string username = txtUsername.Text.Trim();
        string password = txtPassword.Text;

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            lblError.Text = "请输入账号和密码";
            return;
        }

        var user = Program.Database.ValidateUser(username, password);
        if (user == null)
        {
            lblError.Text = "账号或密码错误";
            txtPassword.SelectAll();
            return;
        }

        LoggedInUser = user;
        IsLoggedIn = true;
        SessionService.Instance.Login(user);
        DialogResult = DialogResult.OK;
        Close();
    }
}
