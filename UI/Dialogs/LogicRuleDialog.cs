using System;
using System.Drawing;
using System.Windows.Forms;
using PLC_Monitor.Models;

namespace PLC_Monitor.UI.Dialogs;

/// <summary>
/// 逻辑规则编辑对话框
/// </summary>
public class LogicRuleDialog : Form
{
    private readonly TextBox _txtName;
    private readonly TextBox _txtScript;
    private readonly NumericUpDown _numCycle;
    private readonly CheckBox _chkEnabled;

    public LogicRule Rule { get; private set; }

    public LogicRuleDialog(LogicRule? existing)
    {
        // 初始化 Rule 对象
        Rule = existing == null
            ? new LogicRule { CycleMs = 1000, IsEnabled = true, ScriptText = GetTemplate() }
            : new LogicRule
            {
                Id = existing.Id,
                Name = existing.Name,
                ScriptText = existing.ScriptText,
                IsEnabled = existing.IsEnabled,
                CycleMs = existing.CycleMs
            };

        Text = existing == null ? "新建逻辑规则" : "编辑逻辑规则";
        Size = new Size(620, 520);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Color.White;

        // ===== 规则名称 =====
        var lblName = new Label
        {
            Text = "规则名称：",
            Location = new Point(16, 16),
            Size = new Size(80, 24),
            Font = new Font("微软雅黑", 9F)
        };
        Controls.Add(lblName);

        _txtName = new TextBox
        {
            Location = new Point(100, 14),
            Size = new Size(300, 25),
            Font = new Font("微软雅黑", 9.5F),
            BorderStyle = BorderStyle.FixedSingle,
            Text = Rule.Name
        };
        Controls.Add(_txtName);

        // ===== 启用 =====
        _chkEnabled = new CheckBox
        {
            Text = "启用此规则",
            Location = new Point(420, 15),
            Size = new Size(100, 24),
            Font = new Font("微软雅黑", 9F),
            ForeColor = Color.FromArgb(46, 204, 113),
            Checked = Rule.IsEnabled
        };
        Controls.Add(_chkEnabled);

        // ===== 执行周期 =====
        var lblCycle = new Label
        {
            Text = "执行周期（ms）：",
            Location = new Point(16, 50),
            Size = new Size(100, 24),
            Font = new Font("微软雅黑", 9F)
        };
        Controls.Add(lblCycle);

        _numCycle = new NumericUpDown
        {
            Location = new Point(122, 48),
            Size = new Size(90, 25),
            Font = new Font("微软雅黑", 9.5F),
            BorderStyle = BorderStyle.FixedSingle,
            Minimum = 200,
            Maximum = 60000,
            Increment = 100,
            Value = Rule.CycleMs
        };
        Controls.Add(_numCycle);

        // ===== ST 语法提示 =====
        var lblHint = new Label
        {
            Text = "💡 ST 语法提示：赋值用 :=  · 比较用 = <> < > <= >=  · 逻辑用 AND OR NOT  ·  IF...THEN...END_IF",
            Location = new Point(16, 82),
            Size = new Size(570, 20),
            Font = new Font("微软雅黑", 8F),
            ForeColor = Color.FromArgb(100, 100, 120)
        };
        Controls.Add(lblHint);

        // ===== 脚本编辑器 =====
        _txtScript = new TextBox
        {
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            Font = new Font("Consolas", 10.5F),
            Location = new Point(16, 106),
            Size = new Size(572, 300),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.FromArgb(30, 30, 30),
            ForeColor = Color.FromArgb(220, 220, 220),
            Text = Rule.ScriptText
        };
        Controls.Add(_txtScript);

        // ===== 按钮 =====
        var btnOK = new Button
        {
            Text = "✔ 确定",
            Location = new Point(390, 425),
            Size = new Size(88, 34),
            Font = new Font("微软雅黑", 9.5F, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Color.FromArgb(46, 204, 113),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnOK.FlatAppearance.MouseOverBackColor = Color.FromArgb(39, 174, 96);
        btnOK.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(_txtName.Text))
            {
                MessageBox.Show("请输入规则名称", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;     // 不关闭表单，等待用户修正
            }
            Rule.Name = _txtName.Text.Trim();
            Rule.ScriptText = _txtScript.Text;
            Rule.IsEnabled = _chkEnabled.Checked;
            Rule.CycleMs = (int)_numCycle.Value;
            this.DialogResult = DialogResult.OK;   // 校验通过才关闭
            this.Close();
        };
        Controls.Add(btnOK);

        var btnCancel = new Button
        {
            Text = "取消",
            Location = new Point(490, 425),
            Size = new Size(88, 34),
            Font = new Font("微软雅黑", 9.5F),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(230, 230, 235);
        btnCancel.Click += (_, _) =>
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        };
        Controls.Add(btnCancel);

        // AcceptButton = btnOK;   // 由 Click 事件手动控制
        // CancelButton = btnCancel;   // 由 Click 事件手动控制
    }

    private static string GetTemplate() =>
        "// 逻辑控制规则模板\n" +
        "// 变量名对应主页监控列表中的「变量名称」\n\n" +
        "IF StartBtn = 1 THEN\n" +
        "    MotorOut := 1;\n" +
        "    SpeedOut := 1500;\n" +
        "ELSE\n" +
        "    MotorOut := 0;\n" +
        "    SpeedOut := 0;\n" +
        "END_IF;";
}
