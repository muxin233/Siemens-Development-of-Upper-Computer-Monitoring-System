using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using PLC_Monitor.Models;
using PLC_Monitor.Services;

namespace PLC_Monitor.UI.Tabs;

/// <summary>
/// 采集设置对话框
/// </summary>
public class RecordingSettingsDialog : Form
{
    public System.Collections.Generic.List<MonitorItem> Items { get; private set; } = [];
    public int IntervalMs { get; private set; } = 1000;

    private readonly DataGridView dgv;
    private readonly NumericUpDown numInterval;

    public RecordingSettingsDialog()
    {
        Text = "采集设置";
        Size = new Size(700, 450);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        BackColor = Color.FromArgb(237, 239, 244);

        Controls.Add(new Label
        {
            Text = "选择要采集的变量（双击编辑）",
            Font = new Font("微软雅黑", 10F, FontStyle.Bold),
            ForeColor = Color.FromArgb(44, 62, 80),
            Location = new Point(20, 15),
            AutoSize = true
        });

        dgv = new DataGridView
        {
            Location = new Point(20, 42),
            Size = new Size(660, 280),
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            Font = new Font("微软雅黑", 9F),
            AllowUserToAddRows = true,
            ColumnHeadersHeight = 28
        };
        dgv.Columns.Add("colName", "变量名");
        dgv.Columns.Add("colAddr", "PLC地址");
        dgv.Columns.Add("colType", "类型");
        dgv.Columns.Add("colUnit", "单位");
        dgv.Columns["colName"].Width = 150;
        dgv.Columns["colAddr"].Width = 180;
        dgv.Columns["colType"].Width = 100;
        dgv.Columns["colUnit"].Width = 80;

        dgv.EnableHeadersVisualStyles = false;
        dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);

        var cfg = Program.ConfigService.Config;
        if (cfg != null)
            foreach (var item in cfg.Monitors)
                dgv.Rows.Add(item.Name, item.Addr, item.Type, item.Unit);

        Controls.Add(dgv);

        Controls.Add(new Label { Text = "采集间隔 (ms)：", Location = new Point(20, 332), Font = new Font("微软雅黑", 9F), ForeColor = Color.FromArgb(80, 80, 100) });
        numInterval = new NumericUpDown
        {
            Location = new Point(140, 330),
            Size = new Size(100, 26),
            Minimum = 200, Maximum = 60000, Value = 1000, Increment = 100,
            Font = new Font("微软雅黑", 9F),
            BorderStyle = BorderStyle.FixedSingle
        };
        Controls.Add(numInterval);

        var btnAdd = new Button
        {
            Text = "+ 添加行", Location = new Point(260, 328), Size = new Size(90, 26),
            BackColor = Color.FromArgb(52, 152, 219), ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat, Font = new Font("微软雅黑", 9F), Cursor = Cursors.Hand
        };
        btnAdd.FlatAppearance.BorderSize = 0;
        btnAdd.Click += (_, _) => dgv.Rows.Add("新变量", "DB1.DBW0", "Int16", "");
        Controls.Add(btnAdd);

        var btnDel = new Button
        {
            Text = "- 删除行", Location = new Point(360, 328), Size = new Size(90, 26),
            BackColor = Color.FromArgb(149, 165, 166), ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat, Font = new Font("微软雅黑", 9F), Cursor = Cursors.Hand
        };
        btnDel.FlatAppearance.BorderSize = 0;
        btnDel.Click += (_, _) => { foreach (DataGridViewRow r in dgv.SelectedRows) { if (!r.IsNewRow) dgv.Rows.Remove(r); } };
        Controls.Add(btnDel);

        var btnOK = new Button
        {
            Text = "确定", Location = new Point(400, 378), Size = new Size(90, 34),
            BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat, Font = new Font("微软雅黑", 9F, FontStyle.Bold), Cursor = Cursors.Hand
        };
        btnOK.FlatAppearance.BorderSize = 0;
        btnOK.Click += (_, _) =>
        {
            Items = dgv.Rows.Cast<DataGridViewRow>()
                .Where(r => !r.IsNewRow)
                .Select(r => new MonitorItem
                {
                    Name = r.Cells["colName"].Value?.ToString() ?? "",
                    Addr = r.Cells["colAddr"].Value?.ToString() ?? "",
                    Type = r.Cells["colType"].Value?.ToString() ?? "Int16",
                    Unit = r.Cells["colUnit"].Value?.ToString() ?? ""
                }).ToList();
            IntervalMs = (int)numInterval.Value;
            DialogResult = DialogResult.OK;
            Close();
        };
        Controls.Add(btnOK);

        var btnCancel = new Button
        {
            Text = "取消", Location = new Point(500, 378), Size = new Size(90, 34),
            BackColor = Color.FromArgb(149, 165, 166), ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat, Font = new Font("微软雅黑", 9F, FontStyle.Bold), Cursor = Cursors.Hand
        };
        btnCancel.FlatAppearance.BorderSize = 0;
        btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        Controls.Add(btnCancel);
    }
}
