using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using PLC_Monitor.Models;
using PLC_Monitor.Services;

namespace PLC_Monitor.UI.Tabs;

/// <summary>
/// 用户管理标签页（管理员专用）
/// </summary>
public partial class UsersTab : UserControl
{
    public UsersTab()
    {
        InitializeComponent();

        btnAdd = new Button
        {
            Text = "+ 添加用户", Location = new Point(0, 0), Size = new Size(100, 34),
            BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat, Font = new Font("微软雅黑", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnEdit = new Button
        {
            Text = "编辑用户", Location = new Point(110, 0), Size = new Size(100, 34),
            BackColor = Color.FromArgb(52, 152, 219), ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat, Font = new Font("微软雅黑", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnDelete = new Button
        {
            Text = "删除用户", Location = new Point(220, 0), Size = new Size(100, 34),
            BackColor = Color.FromArgb(231, 76, 60), ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat, Font = new Font("微软雅黑", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnPanel.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete });

        btnAdd.Click += BtnAdd_Click;
        btnEdit.Click += BtnEdit_Click;
        btnDelete.Click += BtnDelete_Click;

        SetupDgv();

        SessionService.Instance.UserChanged += (_, _) => UpdateInfo();
        LoadData();
        UpdateInfo();
    }

    private void SetupDgv()
    {
        dgv.Columns.Add("Id", "ID");
        dgv.Columns.Add("Username", "账号");
        dgv.Columns.Add("DisplayName", "显示名");
        dgv.Columns.Add("Role", "角色");
        dgv.Columns.Add("IsActive", "状态");
        dgv.Columns.Add("CreatedAt", "创建时间");
        dgv.Columns.Add("LastLoginAt", "最后登录");

        dgv.Columns["Id"].Width = 40;
        dgv.Columns["Role"].Width = 80;
        dgv.Columns["IsActive"].Width = 60;
        dgv.Columns["CreatedAt"].Width = 140;
        dgv.Columns["LastLoginAt"].Width = 140;

        dgv.EnableHeadersVisualStyles = false;
        dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
        dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
        dgv.DefaultCellStyle.SelectionForeColor = Color.White;
        dgv.GridColor = Color.FromArgb(230, 230, 235);
    }

    public void LoadData()
    {
        dgv.Rows.Clear();
        foreach (var u in Program.Database.GetAllUsers())
        {
            int idx = dgv.Rows.Add(
                u.Id, u.Username, u.DisplayName, u.Role,
                u.IsActive ? "活跃" : "已禁用",
                u.CreatedAt.ToString("yyyy-MM-dd HH:mm"),
                u.LastLoginAt?.ToString("yyyy-MM-dd HH:mm") ?? "从未登录"
            );

            if (!u.IsActive)
                dgv.Rows[idx].DefaultCellStyle.ForeColor = Color.Gray;
            if (u.Role == "Admin")
                dgv.Rows[idx].Cells["Role"].Style.ForeColor = Color.FromArgb(46, 204, 113);
        }
    }

    private void UpdateInfo()
    {
        var u = SessionService.Instance.CurrentUser;
        lblInfo.Text = $"当前用户：{u?.DisplayName ?? "未登录"} ({u?.Role ?? "-"})";

        bool isAdmin = SessionService.Instance.IsAdmin;
        btnAdd.Visible = isAdmin;
        btnEdit.Visible = isAdmin;
        btnDelete.Visible = isAdmin;
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        using var dlg = new UserEditDialog();
        if (dlg.ShowDialog() == DialogResult.OK)
        {
            try
            {
                Program.Database.CreateUser(dlg.Username, dlg.Password, dlg.Role, dlg.DisplayName);
                SessionService.Instance.Log(LogActions.UserCreate, $"创建用户：{dlg.Username}({dlg.Role})");
                LoadData();
                MessageBox.Show("用户创建成功！", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"创建失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void BtnEdit_Click(object? sender, EventArgs e)
    {
        if (dgv.SelectedRows.Count == 0) { NoSelection(); return; }

        int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["Id"].Value);
        var users = Program.Database.GetAllUsers();
        var user = users.First(u => u.Id == id);

        using var dlg = new UserEditDialog(user);
        if (dlg.ShowDialog() == DialogResult.OK)
        {
            try
            {
                Program.Database.UpdateUser(id, dlg.Role, dlg.DisplayName,
                    string.IsNullOrEmpty(dlg.Password) ? null : dlg.Password);
                SessionService.Instance.Log(LogActions.UserUpdate, $"修改用户：{user.Username}");
                LoadData();
                MessageBox.Show("用户信息已更新！", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"更新失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (dgv.SelectedRows.Count == 0) { NoSelection(); return; }

        string username = dgv.SelectedRows[0].Cells["Username"].Value?.ToString() ?? "";
        if (username.Equals("admin", StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show("不能删除默认管理员账号！", "禁止", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var r = MessageBox.Show($"确定要删除用户「{username}」吗？", "确认删除",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (r != DialogResult.Yes) return;

        int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["Id"].Value);
        Program.Database.DeleteUser(id);
        SessionService.Instance.Log(LogActions.UserDelete, $"删除用户：{username}");
        LoadData();
        MessageBox.Show("用户已删除。", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void NoSelection() => MessageBox.Show("请先选择一行用户记录。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
}
