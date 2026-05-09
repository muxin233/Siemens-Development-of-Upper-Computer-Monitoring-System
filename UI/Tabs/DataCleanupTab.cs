using System;
using System.Drawing;
using System.Windows.Forms;
using PLC_Monitor.Models;
using PLC_Monitor.Services;

namespace PLC_Monitor.UI.Tabs;

/// <summary>
/// 数据清洗标签页（管理员专用）
/// </summary>
public partial class DataCleanupTab : UserControl
{
    private readonly Button btnDatabaseInfo;

    public DataCleanupTab()
    {
        InitializeComponent();

        dtpBefore.Value = DateTime.Now.AddMonths(-1);

        btnDatabaseInfo = new Button
        {
            Text = "📊 数据库信息",
            Size = new Size(120, 32),
            BackColor = Color.FromArgb(52, 73, 94),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("微软雅黑", 9F),
            Cursor = Cursors.Hand
        };
        btnDatabaseInfo.FlatAppearance.BorderSize = 0;
        btnDatabaseInfo.Click += (_, _) => ShowDbInfo();

        btnRow.Controls.Add(btnPreview);
        btnRow.Controls.Add(btnExecute);
        btnRow.Controls.Add(btnDatabaseInfo);

        btnPreview.Click += (_, _) => Preview();
        btnExecute.Click += (_, _) => ExecuteCleanup();
    }

    private void Preview()
    {
        if (!SessionService.Instance.IsAdmin)
        { Msg("只有管理员可以执行数据清洗！", MessageBoxIcon.Warning); return; }

        DateTime before = dtpBefore.Value.Date;

        if (rbDataRecording.Checked)
        {
            long count = Program.Database.GetDataRecordingCount(null, before);
            lblPreview.Text = $"将删除 {count:N0} 条数据记录（{before:yyyy-MM-dd} 之前）";
            lblPreview.ForeColor = count > 0 ? Color.FromArgb(231, 76, 60) : Color.FromArgb(46, 204, 113);
            Log($"[预览] 数据记录：将删除 {count:N0} 条（截止 {before:yyyy-MM-dd} 之前）");
        }
        else
        {
            long total = Program.Database.GetOperationLogCount();
            Log($"[预览] 操作日志：将删除截止 {before:yyyy-MM-dd} 之前的记录（当前共 {total:N0} 条）");
            lblPreview.Text = $"操作日志共 {total:N0} 条，将删除 {before:yyyy-MM-dd} 之前的所有记录";
            lblPreview.ForeColor = Color.FromArgb(231, 76, 60);
        }
    }

    private void ExecuteCleanup()
    {
        if (!SessionService.Instance.IsAdmin)
        { Msg("只有管理员可以执行数据清洗！", MessageBoxIcon.Warning); return; }

        DateTime before = dtpBefore.Value.Date;

        var r = MessageBox.Show(
            $"⚠ 警告：此操作不可恢复！\n\n" +
            $"将删除 {before:yyyy-MM-dd} 之前的所有{(rbDataRecording.Checked ? "数据记录" : "操作日志")}。\n\n确定继续吗？",
            "确认数据清洗", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

        if (r != DialogResult.Yes) return;

        long deleted;
        string actionName;

        if (rbDataRecording.Checked)
        {
            actionName = "数据记录";
            deleted = Program.Database.DeleteDataRecording(null, before);
        }
        else
        {
            actionName = "操作日志";
            deleted = Program.Database.DeleteOperationLogsBefore(before);
        }

        SessionService.Instance.Log(LogActions.DataCleanup,
            $"数据清洗：{actionName}，截止 {before:yyyy-MM-dd} 之前，删除 {deleted:N0} 条");

        string msg = $"清洗完成！\n已删除 {deleted:N0} 条{actionName}（{before:yyyy-MM-dd} 之前）。\n数据库空间已回收。";
        Log($"[执行完成] {msg.Replace("\n", " ")}");
        MessageBox.Show(msg, "清洗完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
        Preview();
    }

    private void ShowDbInfo()
    {
        try
        {
            long drCount = Program.Database.GetDataRecordingCount();
            long logCount = Program.Database.GetOperationLogCount();
            string info = $"数据库路径：{Program.Database.DbPath}\n" +
                          $"数据记录数：{drCount:N0} 条\n" +
                          $"操作日志数：{logCount:N0} 条\n" +
                          $"数据库大小：{GetDbSize():N2} MB";
            Log($"[数据库] {info.Replace("\n", " | ")}");
            MessageBox.Show(info, "数据库信息", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            Log($"[错误] {ex.Message}");
        }
    }

    private double GetDbSize()
    {
        try
        {
            var fi = new System.IO.FileInfo(Program.Database.DbPath);
            return fi.Exists ? fi.Length / 1024.0 / 1024.0 : 0;
        }
        catch { return 0; }
    }

    private void Log(string msg)
    {
        rtbLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {msg}\n");
        rtbLog.SelectionStart = rtbLog.TextLength;
        rtbLog.ScrollToCaret();
    }

    private static void Msg(string text, MessageBoxIcon icon) =>
        MessageBox.Show(text, "数据清洗", MessageBoxButtons.OK, icon);
}
