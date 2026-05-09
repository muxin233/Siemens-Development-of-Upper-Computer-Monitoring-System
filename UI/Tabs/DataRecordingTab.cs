using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using PLC_Monitor.Models;
using PLC_Monitor.Services;

namespace PLC_Monitor.UI.Tabs;

/// <summary>
/// 数据记录标签页（支持多选 / 全选 / 删除选中）
/// </summary>
public partial class DataRecordingTab : UserControl
{
    private List<DataRecordingEntry> _currentData = [];

    public DataRecordingTab()
    {
        InitializeComponent();

        // 按钮事件
        btnSettings.Click += (_, _) => OpenSettings();
        btnStart.Click += (_, _) => StartRecording();
        btnStop.Click += (_, _) => StopRecording();
        btnRefresh.Click += (_, _) => QueryData();
        btnExportCsv.Click += (_, _) => ExportCsv();
        btnExportExcel.Click += (_, _) => ExportExcel();
        btnImportExcel.Click += (_, _) => ImportExcel();
        btnSelectAll.Click += (_, _) => { dgv.SelectAll(); dgv.Focus(); };
        btnDeleteSelected.Click += (_, _) => DeleteSelected();

        // DGV 列
        SetupDgv();

        // 日期默认值
        dtpFrom.Value = DateTime.Now.AddDays(-7);
        dtpTo.Value = DateTime.Now;

        // Ctrl+A 全选
        dgv.KeyDown += (_, e) =>
        {
            if (e.Control && e.KeyCode == Keys.A)
            {
                dgv.SelectAll();
                e.Handled = true;
            }
        };

        // 记录服务事件
        RecordingService.Instance.Started += (_, _) =>
        {
            btnStart.Invoke(() => { btnStart.Enabled = false; btnStop.Enabled = true; });
            lblStatus.Invoke(() => lblStatus.Text = $"● 记录中（{RecordingService.Instance.Items.Count} 个变量）");
        };

        RecordingService.Instance.Stopped += (_, _) =>
        {
            btnStart.Invoke(() => { btnStart.Enabled = true; btnStop.Enabled = false; });
            lblStatus.Invoke(() => lblStatus.Text = "已停止");
        };

        RecordingService.Instance.DataCaptured += (_, entries) =>
        {
            if (dgv.InvokeRequired)
                dgv.Invoke(() => AppendEntries(entries));
            else
                AppendEntries(entries);
        };

        QueryData();
    }

    private void SetupDgv()
    {
        dgv.Columns.Add("VariableName", "变量名");
        dgv.Columns.Add("Address", "地址");
        dgv.Columns.Add("Value", "当前值");
        dgv.Columns.Add("Unit", "单位");
        dgv.Columns.Add("RecordedAt", "记录时间");

        dgv.Columns["VariableName"].Width = 120;
        dgv.Columns["Address"].Width = 130;
        dgv.Columns["Value"].Width = 120;
        dgv.Columns["Unit"].Width = 60;

        dgv.EnableHeadersVisualStyles = false;
        dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
        dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
        dgv.DefaultCellStyle.SelectionForeColor = Color.White;
        dgv.GridColor = Color.FromArgb(230, 230, 235);
    }

    private void QueryData()
    {
        var from = dtpFrom.Value.Date;
        var to = dtpTo.Value.Date.AddDays(1);
        var addr = cmbFilterAddr.SelectedItem?.ToString();

        _currentData = Program.Database.QueryDataRecording(from, to, addr);
        dgv.Rows.Clear();

        foreach (var d in _currentData.Take(5000))
        {
            int idx = dgv.Rows.Add(d.VariableName, d.Address, d.Value, d.Unit,
                                    d.RecordedAt.ToString("yyyy-MM-dd HH:mm:ss"));
            dgv.Rows[idx].Tag = d.Id;
        }

        // 更新地址下拉
        var addrs = _currentData.Select(d => d.Address).Distinct().OrderBy(a => a).ToList();
        string? sel = cmbFilterAddr.SelectedItem?.ToString();
        cmbFilterAddr.Items.Clear();
        cmbFilterAddr.Items.Add("");
        cmbFilterAddr.Items.AddRange(addrs.ToArray());
        cmbFilterAddr.SelectedItem = sel ?? "";
    }

    private void AppendEntries(List<DataRecordingEntry> entries)
    {
        foreach (var e in entries)
        {
            if (dgv.Rows.Count >= 5000) dgv.Rows.RemoveAt(dgv.Rows.Count - 1);
            dgv.Rows.Insert(0, e.VariableName, e.Address, e.Value, e.Unit,
                               e.RecordedAt.ToString("yyyy-MM-dd HH:mm:ss"));
            dgv.Rows[0].Tag = e.Id;

            _currentData.Insert(0, e);
            if (_currentData.Count > 5000) _currentData.RemoveAt(_currentData.Count - 1);
        }
    }

    private void DeleteSelected()
    {
        if (!SessionService.Instance.CanWrite)
        { Msg("无写入权限！", MessageBoxIcon.Warning); return; }

        var selectedRows = dgv.SelectedRows;
        if (selectedRows.Count == 0)
        { Msg("请先选中要删除的记录（可按 Ctrl+A 全选）！", MessageBoxIcon.Information); return; }

        var result = MessageBox.Show(
            $"确定删除选中的 {selectedRows.Count} 条记录吗？\n此操作不可恢复！",
            "确认删除", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (result != DialogResult.Yes) return;

        var ids = new List<long>();
        foreach (DataGridViewRow row in selectedRows)
        {
            if (row.Tag is long id) ids.Add(id);
        }

        if (ids.Count == 0) { Msg("未能获取记录 ID，无法删除！", MessageBoxIcon.Error); return; }

        Program.Database.DeleteDataRecordingByIds(ids);
        SessionService.Instance.Log("数据删除", $"删除 {ids.Count} 条数据记录");
        Msg($"已删除 {ids.Count} 条记录。", MessageBoxIcon.Information);
        QueryData();
    }

    private void OpenSettings()
    {
        if (!SessionService.Instance.CanWrite)
        { Msg("无写入权限！", MessageBoxIcon.Warning); return; }

        using var dlg = new RecordingSettingsDialog();
        if (dlg.ShowDialog() == DialogResult.OK)
        {
            Program.ConfigService.SaveWithMonitors(
                Program.ConfigService.Config?.CpuType ?? "S7-1200",
                Program.ConfigService.Config?.IP ?? "192.168.0.1",
                Program.ConfigService.Config?.Rack ?? 0,
                Program.ConfigService.Config?.Slot ?? 1,
                Program.ConfigService.Config?.Protocol ?? "S7",
                Program.ConfigService.Config?.ModbusPort ?? 502,
                Program.ConfigService.Config?.ModbusSlaveId ?? 1,
                dlg.Items
            );
            Msg($"采集配置已保存：{dlg.Items.Count} 个变量，间隔 {dlg.IntervalMs}ms", MessageBoxIcon.Information);
        }
    }

    private void StartRecording()
    {
        if (!Program.CommService.IsConnected)
        { Msg("请先连接PLC！", MessageBoxIcon.Warning); return; }
        if (!SessionService.Instance.CanWrite)
        { Msg("无写入权限！", MessageBoxIcon.Warning); return; }

        using var dlg = new RecordingSettingsDialog();
        if (dlg.ShowDialog() != DialogResult.OK) return;

        Program.ConfigService.SaveWithMonitors(
            Program.ConfigService.Config?.CpuType ?? "S7-1200",
            Program.ConfigService.Config?.IP ?? "192.168.0.1",
            Program.ConfigService.Config?.Rack ?? 0,
            Program.ConfigService.Config?.Slot ?? 1,
            Program.ConfigService.Config?.Protocol ?? "S7",
            Program.ConfigService.Config?.ModbusPort ?? 502,
            Program.ConfigService.Config?.ModbusSlaveId ?? 1,
            dlg.Items
        );

        RecordingService.Instance.Start(dlg.Items, dlg.IntervalMs);
        SessionService.Instance.Log(LogActions.RecordingStart, $"开始记录 {dlg.Items.Count} 个变量，间隔 {dlg.IntervalMs}ms");
    }

    private void StopRecording()
    {
        RecordingService.Instance.Stop();
        SessionService.Instance.Log(LogActions.RecordingStop, "停止数据记录");
    }

    private void ExportCsv()
    {
        if (_currentData.Count == 0) { Msg("无数据可导出！", MessageBoxIcon.Information); return; }

        using var sfd = new SaveFileDialog
        {
            Filter = "CSV 文件 (*.csv)|*.csv",
            FileName = $"数据记录_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
        };
        if (sfd.ShowDialog() != DialogResult.OK) return;

        try
        {
            var sb = new StringBuilder();
            sb.AppendLine("变量名,地址,值,单位,记录时间");
            foreach (var d in _currentData)
                sb.AppendLine($"\"{d.VariableName}\",\"{d.Address}\",\"{d.Value}\",\"{d.Unit}\",\"{d.RecordedAt:yyyy-MM-dd HH:mm:ss}\"");

            File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
            Msg($"已导出 {_currentData.Count} 条记录到：\n{sfd.FileName}", MessageBoxIcon.Information);
            SessionService.Instance.Log("数据导出", $"导出 {_currentData.Count} 条数据到 CSV");
        }
        catch (Exception ex) { Msg($"导出失败：{ex.Message}", MessageBoxIcon.Error); }
    }

    private void ExportExcel()
    {
        if (_currentData.Count == 0) { Msg("无数据可导出！", MessageBoxIcon.Information); return; }

        var filePath = ExcelHelper.ShowSaveExcelDialog($"数据记录_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
        if (filePath == null) return;

        try
        {
            ExcelHelper.ExportDataRecording(_currentData, filePath);
            Msg($"已导出 {_currentData.Count} 条记录到：\n{filePath}", MessageBoxIcon.Information);
            SessionService.Instance.Log("数据导出", $"导出 {_currentData.Count} 条数据到 Excel");
        }
        catch (Exception ex) { Msg($"导出失败：{ex.Message}", MessageBoxIcon.Error); }
    }

    private void ImportExcel()
    {
        if (!SessionService.Instance.CanWrite)
        { Msg("无写入权限！", MessageBoxIcon.Warning); return; }

        var filePath = ExcelHelper.ShowOpenExcelDialog();
        if (filePath == null) return;

        try
        {
            var entries = ExcelHelper.ImportDataRecording(filePath);
            if (entries.Count == 0) { Msg("文件中没有有效数据！", MessageBoxIcon.Information); return; }

            Program.Database.InsertDataRecording(entries);
            Msg($"已导入 {entries.Count} 条记录", MessageBoxIcon.Information);
            SessionService.Instance.Log("数据导入", $"从 Excel 导入 {entries.Count} 条数据记录");
            QueryData();
        }
        catch (Exception ex) { Msg($"导入失败：{ex.Message}", MessageBoxIcon.Error); }
    }

    private static void Msg(string text, MessageBoxIcon icon) =>
        MessageBox.Show(text, "数据记录", MessageBoxButtons.OK, icon);

    private void lblStatus_Click(object sender, EventArgs e)
    {

    }
}
