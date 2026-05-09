using System;
using System.Drawing;
using System.Windows.Forms;

namespace PLC_Monitor.UI.Dialogs;

/// <summary>
/// 简单的单输入对话框
/// </summary>
internal class InputBox : Form
{
    public string Result => txtInput.Text;

    private readonly TextBox txtInput;

    public InputBox(string title, string prompt, string defaultValue = "")
    {
        Text = title;
        Size = new Size(380, 150);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Color.FromArgb(237, 239, 244);

        var lblPrompt = new Label
        {
            Text = prompt,
            Font = new Font("微软雅黑", 9F),
            ForeColor = Color.FromArgb(44, 62, 80),
            Location = new Point(16, 16),
            AutoSize = true
        };
        Controls.Add(lblPrompt);

        txtInput = new TextBox
        {
            Text = defaultValue,
            Font = new Font("Consolas", 10F),
            Location = new Point(16, 42),
            Size = new Size(340, 26),
            BorderStyle = BorderStyle.FixedSingle
        };
        Controls.Add(txtInput);

        var btnOk = new Button
        {
            Text = "确定",
            Location = new Point(190, 76),
            Size = new Size(80, 30),
            BackColor = Color.FromArgb(46, 204, 113),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("微软雅黑", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand,
            DialogResult = DialogResult.OK
        };
        btnOk.FlatAppearance.BorderSize = 0;
        Controls.Add(btnOk);

        var btnCancel = new Button
        {
            Text = "取消",
            Location = new Point(276, 76),
            Size = new Size(80, 30),
            BackColor = Color.FromArgb(149, 165, 166),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("微软雅黑", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand,
            DialogResult = DialogResult.Cancel
        };
        btnCancel.FlatAppearance.BorderSize = 0;
        Controls.Add(btnCancel);

        AcceptButton = btnOk;
        CancelButton = btnCancel;
    }
}
