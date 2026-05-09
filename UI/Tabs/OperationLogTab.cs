using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using PLC_Monitor.Models;
using PLC_Monitor.Services;

namespace PLC_Monitor.UI.Tabs;

/// <summary>
/// 操作日志标签页（含删除和搜索功能）
/// </summary>
public partial class OperationLogTab : UserControl
{
    private System.Windows.Forms.Timer? _refreshTimer;
    private List<OperationLogEntry> _currentData = [];

    public OperationLogTab()
    {
        InitializeComponent();

        // 过滤器初始化
        dtpFrom.Value = DateTime.Now.AddDays(-7);
        dtpTo.Value = DateTime.Now;
        cmbAction.Items.AddRange(new[] { "", "连接PLC", "断开PLC", "读取数据", "写入数据",
            "开启强制模式", "关闭强制模式", "释放强制",
            "开始数据记录", "停止数据记录",
            "保存配方", "加载配方", "删除配方", "下载配方到PLC",
            "登录", "登出", "创建用户", "修改用户", "删除用户", "数据清洗" });

        // 事件绑定
        btnSearch.Click += (_, _) => Query();
        btnSearchKw.Click += (_, _) => Query();
        btnSelectAll.Click += (_, _) => { dgv.SelectAll(); dgv.Focus(); };
        btnDeleteSelected.Click += (_, _) => DeleteSelected();
        btnDeleteRange.Click += (_, _) => DeleteByFilter();
        btnExportExcel.Click += (_, _) => ExportExcel();
        txtSearch.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) Query(); };
        dgv.KeyDown += (_, e) =>
        {
            if (e.Control && e.KeyCode == Keys.A) { dgv.SelectAll(); e.Handled = true; }
        };

        SetupDgv();

        // 自动刷新（每 5 秒）
        _refreshTimer = new System.Windows.Forms.Timer { Interval = 5000 };
        _refreshTimer.Tick += (_, _) => Query();
        _refreshTimer.Start();

        LoadOperators();
        Query();
    }

    private void SetupDgv()
    {
        dgv.Columns.Add("LoggedAt", "时间");
        dgv.Columns.Add("Operator", "操作者");
        dgv.Columns.Add("Action", "操作类型");
        dgv.Columns.Add("Detail", "详情");
        dgv.Columns.Add("Address", "相关地址");
        dgv.Columns.Add("Result", "结果");

        dgv.Columns["LoggedAt"].Width = 150;
        dgv.Columns["Operator"].Width = 100;
        dgv.Columns["Action"].Width = 110;
        dgv.Columns["Result"].Width = 60;

        dgv.EnableHeadersVisualStyles = false;
        dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
        dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
        dgv.DefaultCellStyle.SelectionForeColor = Color.White;
        dgv.GridColor = Color.FromArgb(230, 230, 235);
    }

    private void LoadOperators()
    {
        var logs = Program.Database.QueryOperationLogs(null, null, null, null);
        var ops = logs.Select(l => l.Operator).Distinct().OrderBy(o => o).ToArray();
        cmbOperator.Items.Clear();
        cmbOperator.Items.Add("");
        cmbOperator.Items.AddRange(ops);
        cmbOperator.SelectedIndex = 0;
    }

    private void Query()
    {
        var from = dtpFrom.Value.Date;
        var to = dtpTo.Value.Date.AddDays(1);
        var op = cmbOperator.SelectedItem?.ToString();
        var action = cmbAction.SelectedItem?.ToString();
        var keyword = txtSearch.Text.Trim();

        if (string.IsNullOrEmpty(keyword))
        {
            _currentData = Program.Database.QueryOperationLogs(from, to,
                string.IsNullOrEmpty(op) ? null : op,
                string.IsNullOrEmpty(action) ? null : action);
        }
        else
        {
            _currentData = Program.Database.SearchOperationLogs(keyword, from, to,
                string.IsNullOrEmpty(op) ? null : op,
                string.IsNullOrEmpty(action) ? null : action);
        }

        dgv.Rows.Clear();
        foreach (var log in _currentData)
        {
            int idx = dgv.Rows.Add(
                log.LoggedAt.ToString("yyyy-MM-dd HH:mm:ss"),
                log.Operator, log.Action, log.Detail, log.Address, log.Result
            );
            dgv.Rows[idx].Tag = log.Id;

            if (log.Result == "失败")
                dgv.Rows[idx].Cells["Result"].Style.ForeColor = Color.FromArgb(231, 76, 60);
            else if (log.Action.Contains("强制") || log.Action.Contains("写入"))
                dgv.Rows[idx].Cells["Result"].Style.ForeColor = Color.FromArgb(230, 126, 34);
        }

        lblCount.Text = $"共 {_currentData.Count} 条";
    }

    private void DeleteSelected()
    {
        if (!SessionService.Instance.CanWrite)
        { MessageBox.Show("无写入权限！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

        if (dgv.SelectedRows.Count == 0)
        { MessageBox.Show("请先选择要删除的日志行！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }

        var result = MessageBox.Show($"确定删除选中的 {dgv.SelectedRows.Count} 条日志吗？\n此操作不可恢复！",
            "确认删除", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (result != DialogResult.Yes) return;

        var ids = new List<long>();
        foreach (DataGridViewRow row in dgv.SelectedRows)
        {
            if (row.Tag is long id) ids.Add(id);
        }

        if (ids.Count == 0) { MessageBox.Show("未能获取记录 ID，无法删除！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }

        Program.Database.DeleteOperationLogs(ids);
        SessionService.Instance.Log("日志删除", $"删除 {ids.Count} 条操作日志");
        Query();
    }

    private void DeleteByFilter()
    {
        if (!SessionService.Instance.CanWrite)
        { MessageBox.Show("无写入权限！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

        var from = dtpFrom.Value.Date;
        var to = dtpTo.Value.Date.AddDays(1);

        var result = MessageBox.Show(
            $"确定删除以下条件的全部日志吗？\n\n" +
            $"时间范围：{from:yyyy-MM-dd} ~ {dtpTo.Value.Date:yyyy-MM-dd}\n" +
            $"此操作不可恢复！",
            "按条件删除", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (result != DialogResult.Yes) return;

        var idsInRange = _currentData
            .Where(l => l.LoggedAt >= from && l.LoggedAt < to)
            .Select(l => l.Id)
            .ToList();

        if (idsInRange.Count > 0)
            Program.Database.DeleteOperationLogs(idsInRange);

        SessionService.Instance.Log("日志删除", $"按条件删除操作日志，共 {idsInRange.Count} 条");
        Query();
    }

    private void ExportExcel()
    {
        if (_currentData.Count == 0)
        { MessageBox.Show("无数据可导出！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }

        var filePath = ExcelHelper.ShowSaveExcelDialog($"操作日志_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
        if (filePath == null) return;

        try
        {
            ExcelHelper.ExportOperationLog(_currentData, filePath);
            MessageBox.Show($"已导出 {_currentData.Count} 条日志到：\n{filePath}", "导出成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            SessionService.Instance.Log("数据导出", $"导出 {_currentData.Count} 条操作日志到 Excel");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"导出失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _refreshTimer?.Dispose();
        base.Dispose(disposing);
    }
}
