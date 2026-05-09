using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using PLC_Monitor.Models;
using PLC_Monitor.Services;

namespace PLC_Monitor.UI.Tabs;

/// <summary>
/// 配方管理标签页
/// </summary>
public partial class RecipeTab : UserControl
{
    private List<Recipe> _recipes = [];
    private List<RecipeItem> _currentItems = [];

    public RecipeTab()
    {
        InitializeComponent();

        // 事件绑定
        lstRecipes.SelectedIndexChanged += (_, _) => LoadRecipeItems();

        var btnNew = CreateBtn("+ 新建配方", Color.FromArgb(46, 204, 113), new Point(0, 0), new Size(110, 32));
        var btnSave = CreateBtn("💾 保存", Color.FromArgb(52, 152, 219), new Point(120, 0), new Size(90, 32));
        var btnDelete = CreateBtn("🗑 删除", Color.FromArgb(231, 76, 60), new Point(220, 0), new Size(90, 32));
        var btnDownload = CreateBtn("⬇ 下载到PLC", Color.FromArgb(155, 89, 182), new Point(320, 0), new Size(120, 32));
        var btnExportExcel = CreateBtn("📊 导出", Color.FromArgb(26, 188, 156), new Point(450, 0), new Size(80, 32));
        var btnImportExcel = CreateBtn("📂 导入", Color.FromArgb(230, 126, 34), new Point(540, 0), new Size(80, 32));

        btnNew.Click += (_, _) => CreateRecipe();
        btnSave.Click += (_, _) => SaveRecipe();
        btnDelete.Click += (_, _) => DeleteRecipe();
        btnDownload.Click += (_, _) => DownloadToPlc();
        btnExportExcel.Click += (_, _) => ExportRecipeExcel();
        btnImportExcel.Click += (_, _) => ImportRecipeExcel();

        btnPanel.Controls.AddRange(new Control[] { btnNew, btnSave, btnDelete, btnDownload, btnExportExcel, btnImportExcel });

        // DGV 列
        SetupDgv();

        LoadRecipes();
    }

    private void SetupDgv()
    {
        dgvItems.Columns.Add("ParameterName", "参数名");
        dgvItems.Columns.Add("Address", "PLC地址");
        dgvItems.Columns.Add("DataType", "数据类型");
        dgvItems.Columns.Add("DefaultValue", "默认值");
        dgvItems.Columns.Add("Unit", "单位");
        dgvItems.Columns.Add("Description", "描述");

        dgvItems.Columns["ParameterName"].Width = 120;
        dgvItems.Columns["Address"].Width = 130;
        dgvItems.Columns["DataType"].Width = 90;
        dgvItems.Columns["DefaultValue"].Width = 80;
        dgvItems.Columns["Unit"].Width = 60;

        dgvItems.EnableHeadersVisualStyles = false;
        dgvItems.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
        dgvItems.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgvItems.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        dgvItems.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
    }

    private void LoadRecipes()
    {
        _recipes = Program.Database.GetAllRecipes();
        lstRecipes.Items.Clear();
        lstRecipes.Items.AddRange(_recipes.Select(r => r.Name).ToArray());
        if (lstRecipes.Items.Count > 0) lstRecipes.SelectedIndex = 0;
    }

    private void LoadRecipeItems()
    {
        if (lstRecipes.SelectedIndex < 0 || lstRecipes.SelectedIndex >= _recipes.Count)
        { dgvItems.Rows.Clear(); _currentItems.Clear(); return; }

        var recipe = _recipes[lstRecipes.SelectedIndex];
        _currentItems = Program.Database.GetRecipeItems(recipe.Id);
        txtDesc.Text = recipe.Description;
        lblRecipeName.Text = $"配方：{recipe.Name}（{_currentItems.Count} 个参数）";

        dgvItems.Rows.Clear();
        foreach (var item in _currentItems)
            dgvItems.Rows.Add(item.ParameterName, item.Address, item.DataType, item.DefaultValue, item.Unit, item.Description);
    }

    private void CreateRecipe()
    {
        if (!SessionService.Instance.CanWrite) { Msg("无写入权限！", MessageBoxIcon.Warning); return; }

        string name = Prompt.Show("新建配方", "请输入配方名称：");
        if (string.IsNullOrWhiteSpace(name)) return;

        if (_recipes.Any(r => r.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
        { Msg("配方名称已存在！", MessageBoxIcon.Warning); return; }

        var user = SessionService.Instance.CurrentUser?.DisplayName ?? "未知";
        Program.Database.CreateRecipe(name, "", user);
        SessionService.Instance.Log(LogActions.RecipeSave, $"创建配方：{name}");
        LoadRecipes();
        lstRecipes.SelectedItem = name;
        Msg("配方已创建！", MessageBoxIcon.Information);
    }

    private void SaveRecipe()
    {
        if (!SessionService.Instance.CanWrite) { Msg("无写入权限！", MessageBoxIcon.Warning); return; }
        if (lstRecipes.SelectedIndex < 0) { Msg("请先选择一个配方！", MessageBoxIcon.Warning); return; }

        var recipe = _recipes[lstRecipes.SelectedIndex];
        Program.Database.UpdateRecipe(recipe.Id, recipe.Name, txtDesc.Text);

        var items = dgvItems.Rows.Cast<DataGridViewRow>()
            .Where(r => !r.IsNewRow)
            .Select(r => new RecipeItem
            {
                ParameterName = r.Cells["ParameterName"].Value?.ToString() ?? "",
                Address = r.Cells["Address"].Value?.ToString() ?? "",
                DataType = r.Cells["DataType"].Value?.ToString() ?? "Int16",
                DefaultValue = r.Cells["DefaultValue"].Value?.ToString() ?? "0",
                Unit = r.Cells["Unit"].Value?.ToString() ?? "",
                Description = r.Cells["Description"].Value?.ToString() ?? ""
            }).ToList();

        Program.Database.SaveRecipeItems(recipe.Id, items);
        SessionService.Instance.Log(LogActions.RecipeSave, $"保存配方：{recipe.Name}（{items.Count} 个参数）");
        LoadRecipeItems();
        Msg("配方已保存！", MessageBoxIcon.Information);
    }

    private void DeleteRecipe()
    {
        if (!SessionService.Instance.CanWrite) { Msg("无写入权限！", MessageBoxIcon.Warning); return; }
        if (lstRecipes.SelectedIndex < 0) { Msg("请先选择一个配方！", MessageBoxIcon.Warning); return; }

        var recipe = _recipes[lstRecipes.SelectedIndex];
        var r = MessageBox.Show($"确定删除配方「{recipe.Name}」吗？", "确认删除",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (r != DialogResult.Yes) return;

        Program.Database.DeleteRecipe(recipe.Id);
        SessionService.Instance.Log(LogActions.RecipeDelete, $"删除配方：{recipe.Name}");
        LoadRecipes();
        Msg("配方已删除。", MessageBoxIcon.Information);
    }

    private void DownloadToPlc()
    {
        if (!Program.CommService.IsConnected) { Msg("请先连接PLC！", MessageBoxIcon.Warning); return; }
        if (!SessionService.Instance.CanWrite) { Msg("无写入权限！", MessageBoxIcon.Warning); return; }
        if (lstRecipes.SelectedIndex < 0) { Msg("请先选择一个配方！", MessageBoxIcon.Warning); return; }
        if (dgvItems.Rows.Count == 0) { Msg("配方参数为空！", MessageBoxIcon.Warning); return; }

        var recipe = _recipes[lstRecipes.SelectedIndex];
        int ok = 0, fail = 0;

        foreach (DataGridViewRow row in dgvItems.Rows)
        {
            if (row.IsNewRow) continue;
            string addr = row.Cells["Address"].Value?.ToString() ?? "";
            string type = row.Cells["DataType"].Value?.ToString() ?? "Int16";
            string val = row.Cells["DefaultValue"].Value?.ToString() ?? "0";

            if (string.IsNullOrEmpty(addr)) continue;

            try
            {
                Program.CommService.WriteValue(addr, type, val);
                ok++;
            }
            catch { fail++; }
        }

        string result = $"下载完成：成功 {ok} 项，失败 {fail} 项";
        SessionService.Instance.Log(LogActions.RecipeDownload, $"{result}，配方：{recipe.Name}");
        Msg(result, fail > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
    }

    private void ExportRecipeExcel()
    {
        if (lstRecipes.SelectedIndex < 0) { Msg("请先选择一个配方！", MessageBoxIcon.Warning); return; }

        var recipe = _recipes[lstRecipes.SelectedIndex];
        var items = dgvItems.Rows.Cast<DataGridViewRow>()
            .Where(r => !r.IsNewRow)
            .Select(r => new RecipeItem
            {
                ParameterName = r.Cells["ParameterName"].Value?.ToString() ?? "",
                Address = r.Cells["Address"].Value?.ToString() ?? "",
                DataType = r.Cells["DataType"].Value?.ToString() ?? "Int16",
                DefaultValue = r.Cells["DefaultValue"].Value?.ToString() ?? "0",
                Unit = r.Cells["Unit"].Value?.ToString() ?? "",
                Description = r.Cells["Description"].Value?.ToString() ?? ""
            }).ToList();

        var filePath = ExcelHelper.ShowSaveExcelDialog($"配方_{recipe.Name}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
        if (filePath == null) return;

        try
        {
            ExcelHelper.ExportRecipe(recipe, items, filePath);
            Msg($"配方已导出到：\n{filePath}", MessageBoxIcon.Information);
            SessionService.Instance.Log(LogActions.RecipeSave, $"导出配方 {recipe.Name} 到 Excel");
        }
        catch (Exception ex)
        {
            Msg($"导出失败：{ex.Message}", MessageBoxIcon.Error);
        }
    }

    private void ImportRecipeExcel()
    {
        if (!SessionService.Instance.CanWrite) { Msg("无写入权限！", MessageBoxIcon.Warning); return; }

        var filePath = ExcelHelper.ShowOpenExcelDialog();
        if (filePath == null) return;

        try
        {
            var (name, desc, items) = ExcelHelper.ImportRecipe(filePath);
            if (string.IsNullOrEmpty(name)) { Msg("Excel 文件中未找到配方名称！", MessageBoxIcon.Warning); return; }
            if (items.Count == 0) { Msg("Excel 文件中无有效参数！", MessageBoxIcon.Information); return; }

            var existing = Program.Database.GetRecipeByName(name);
            int recipeId;
            if (existing != null)
            {
                recipeId = existing.Id;
                Program.Database.UpdateRecipe(existing.Id, name, desc);
            }
            else
            {
                var user = SessionService.Instance.CurrentUser?.DisplayName ?? "未知";
                recipeId = Program.Database.CreateRecipe(name, desc, user);
            }

            Program.Database.SaveRecipeItems(recipeId, items);
            SessionService.Instance.Log(LogActions.RecipeSave, $"从 Excel 导入配方：{name}（{items.Count} 个参数）");
            LoadRecipes();
            lstRecipes.SelectedItem = name;
            Msg($"已导入配方「{name}」，{items.Count} 个参数", MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            Msg($"导入失败：{ex.Message}", MessageBoxIcon.Error);
        }
    }

    private static void Msg(string text, MessageBoxIcon icon) =>
        MessageBox.Show(text, "配方管理", MessageBoxButtons.OK, icon);

    private static Button CreateBtn(string text, Color color, Point loc, Size size) =>
        new Button
        {
            Text = text,
            Location = loc,
            Size = size,
            BackColor = color,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("微软雅黑", 9F),
            Cursor = Cursors.Hand
        };
}

/// <summary>
/// 简单输入框
/// </summary>
internal static class Prompt
{
    public static string Show(string title, string prompt)
    {
        var f = new Form
        {
            Text = title,
            Size = new Size(350, 150),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            BackColor = Color.FromArgb(237, 239, 244)
        };
        f.Controls.Add(new Label { Text = prompt, Location = new Point(15, 20), Font = new Font("微软雅黑", 9F), AutoSize = true });
        var txt = new TextBox
        {
            Location = new Point(15, 45),
            Size = new Size(300, 24),
            Font = new Font("微软雅黑", 9F)
        };
        f.Controls.Add(txt);
        var btn = new Button
        {
            Text = "确定",
            Location = new Point(230, 75),
            Size = new Size(80, 28),
            BackColor = Color.FromArgb(46, 204, 113),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("微软雅黑", 9F),
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.Click += (_, _) => { f.DialogResult = DialogResult.OK; f.Close(); };
        f.Controls.Add(btn);
        f.AcceptButton = btn;
        return f.ShowDialog() == DialogResult.OK ? txt.Text.Trim() : "";
    }
}

