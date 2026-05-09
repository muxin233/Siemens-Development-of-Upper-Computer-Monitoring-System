using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ClosedXML.Excel;
using PLC_Monitor.Models;
using PLC_Monitor.Services;

namespace PLC_Monitor.UI.Tabs;

/// <summary>
/// Excel 导入导出工具类
/// </summary>
public static class ExcelHelper
{
    // ================================================================
    //  数据记录
    // ================================================================

    public static void ExportDataRecording(List<DataRecordingEntry> data, string filePath)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("数据记录");

        // 表头
        ws.Cell(1, 1).Value = "变量名";
        ws.Cell(1, 2).Value = "地址";
        ws.Cell(1, 3).Value = "值";
        ws.Cell(1, 4).Value = "单位";
        ws.Cell(1, 5).Value = "记录时间";

        // 样式
        var headerRange = ws.Range(1, 1, 1, 5);
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Fill.BackgroundColor = XLColor.FromArgb(52, 73, 94);
        headerRange.Style.Font.FontColor = XLColor.White;

        // 数据
        for (int i = 0; i < data.Count; i++)
        {
            var d = data[i];
            ws.Cell(i + 2, 1).Value = d.VariableName;
            ws.Cell(i + 2, 2).Value = d.Address;
            ws.Cell(i + 2, 3).Value = d.Value;
            ws.Cell(i + 2, 4).Value = d.Unit;
            ws.Cell(i + 2, 5).Value = d.RecordedAt.ToString("yyyy-MM-dd HH:mm:ss");
        }

        ws.Columns().AdjustToContents();
        wb.SaveAs(filePath);
    }

    public static List<DataRecordingEntry> ImportDataRecording(string filePath)
    {
        var list = new List<DataRecordingEntry>();
        using var wb = new XLWorkbook(filePath);
        var ws = wb.Worksheet(1);

        int lastRow = ws.LastRowUsed() is { } lr ? lr.RowNumber() : 1;
        for (int row = 2; row <= lastRow; row++)
        {
            list.Add(new DataRecordingEntry
            {
                VariableName = ws.Cell(row, 1).GetString(),
                Address = ws.Cell(row, 2).GetString(),
                Value = ws.Cell(row, 3).GetString(),
                Unit = ws.Cell(row, 4).GetString(),
                RecordedAt = DateTime.TryParse(ws.Cell(row, 5).GetString(), out var dt) ? dt : DateTime.Now
            });
        }

        return list;
    }

    // ================================================================
    //  操作日志
    // ================================================================

    public static void ExportOperationLog(List<OperationLogEntry> data, string filePath)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("操作日志");

        ws.Cell(1, 1).Value = "时间";
        ws.Cell(1, 2).Value = "操作者";
        ws.Cell(1, 3).Value = "操作类型";
        ws.Cell(1, 4).Value = "详情";
        ws.Cell(1, 5).Value = "相关地址";
        ws.Cell(1, 6).Value = "结果";

        var headerRange = ws.Range(1, 1, 1, 6);
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Fill.BackgroundColor = XLColor.FromArgb(52, 73, 94);
        headerRange.Style.Font.FontColor = XLColor.White;

        for (int i = 0; i < data.Count; i++)
        {
            var d = data[i];
            ws.Cell(i + 2, 1).Value = d.LoggedAt.ToString("yyyy-MM-dd HH:mm:ss");
            ws.Cell(i + 2, 2).Value = d.Operator;
            ws.Cell(i + 2, 3).Value = d.Action;
            ws.Cell(i + 2, 4).Value = d.Detail;
            ws.Cell(i + 2, 5).Value = d.Address;
            ws.Cell(i + 2, 6).Value = d.Result;
        }

        ws.Columns().AdjustToContents();
        wb.SaveAs(filePath);
    }

    // ================================================================
    //  配方
    // ================================================================

    public static void ExportRecipe(Recipe recipe, List<RecipeItem> items, string filePath)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add(recipe.Name);

        // 配方信息行
        ws.Cell(1, 1).Value = "配方名称";
        ws.Cell(1, 2).Value = recipe.Name;
        ws.Cell(2, 1).Value = "描述";
        ws.Cell(2, 2).Value = recipe.Description;
        ws.Cell(3, 1).Value = "创建者";
        ws.Cell(3, 2).Value = recipe.CreatedBy;
        ws.Cell(4, 1).Value = "创建时间";
        ws.Cell(4, 2).Value = recipe.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss");

        var infoStyle = ws.Range(1, 1, 4, 1);
        infoStyle.Style.Font.Bold = true;
        infoStyle.Style.Fill.BackgroundColor = XLColor.FromArgb(52, 73, 94);
        infoStyle.Style.Font.FontColor = XLColor.White;

        // 空行
        int paramStartRow = 6;

        ws.Cell(paramStartRow, 1).Value = "参数名";
        ws.Cell(paramStartRow, 2).Value = "PLC地址";
        ws.Cell(paramStartRow, 3).Value = "数据类型";
        ws.Cell(paramStartRow, 4).Value = "默认值";
        ws.Cell(paramStartRow, 5).Value = "单位";
        ws.Cell(paramStartRow, 6).Value = "描述";

        var paramHeader = ws.Range(paramStartRow, 1, paramStartRow, 6);
        paramHeader.Style.Font.Bold = true;
        paramHeader.Style.Fill.BackgroundColor = XLColor.FromArgb(52, 152, 219);
        paramHeader.Style.Font.FontColor = XLColor.White;

        for (int i = 0; i < items.Count; i++)
        {
            var item = items[i];
            ws.Cell(paramStartRow + 1 + i, 1).Value = item.ParameterName;
            ws.Cell(paramStartRow + 1 + i, 2).Value = item.Address;
            ws.Cell(paramStartRow + 1 + i, 3).Value = item.DataType;
            ws.Cell(paramStartRow + 1 + i, 4).Value = item.DefaultValue;
            ws.Cell(paramStartRow + 1 + i, 5).Value = item.Unit;
            ws.Cell(paramStartRow + 1 + i, 6).Value = item.Description;
        }

        ws.Columns().AdjustToContents();
        wb.SaveAs(filePath);
    }

    public static (string Name, string Description, List<RecipeItem> Items) ImportRecipe(string filePath)
    {
        using var wb = new XLWorkbook(filePath);
        var ws = wb.Worksheet(1);

        string name = ws.Cell(1, 2).GetString();
        string desc = ws.Cell(2, 2).GetString();

        var items = new List<RecipeItem>();
        int paramStartRow = 6;

        int lastRow = ws.LastRowUsed() is { } lr ? lr.RowNumber() : paramStartRow;
        for (int row = paramStartRow + 1; row <= lastRow; row++)
        {
            string paramName = ws.Cell(row, 1).GetString();
            if (string.IsNullOrEmpty(paramName)) continue;

            items.Add(new RecipeItem
            {
                ParameterName = paramName,
                Address = ws.Cell(row, 2).GetString(),
                DataType = ws.Cell(row, 3).GetString(),
                DefaultValue = ws.Cell(row, 4).GetString(),
                Unit = ws.Cell(row, 5).GetString(),
                Description = ws.Cell(row, 6).GetString()
            });
        }

        return (name, desc, items);
    }

    // ================================================================
    //  ModbusTCP 变量
    // ================================================================

    public static void ExportModbusVars(DataGridView dgv, string filePath)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("ModbusTCP变量");

        // 表头
        ws.Cell(1, 1).Value = "变量名";
        ws.Cell(1, 2).Value = "地址";
        ws.Cell(1, 3).Value = "数据类型";
        ws.Cell(1, 4).Value = "当前值";
        ws.Cell(1, 5).Value = "读写";
        ws.Cell(1, 6).Value = "描述";

        var headerRange = ws.Range(1, 1, 1, 6);
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Fill.BackgroundColor = XLColor.FromArgb(52, 73, 94);
        headerRange.Style.Font.FontColor = XLColor.White;

        for (int i = 0; i < dgv.RowCount; i++)
        {
            var row = dgv.Rows[i];
            ws.Cell(i + 2, 1).Value = row.Cells["colName"].Value?.ToString() ?? "";
            ws.Cell(i + 2, 2).Value = row.Cells["colAddr"].Value?.ToString() ?? "";
            ws.Cell(i + 2, 3).Value = row.Cells["colType"].Value?.ToString() ?? "";
            ws.Cell(i + 2, 4).Value = row.Cells["colValue"].Value?.ToString() ?? "";
            ws.Cell(i + 2, 5).Value = row.Cells["colRW"].Value?.ToString() ?? "";
            ws.Cell(i + 2, 6).Value = row.Cells["colDesc"].Value?.ToString() ?? "";
        }

        ws.Columns().AdjustToContents();
        wb.SaveAs(filePath);
    }

    // ================================================================
    //  通用对话框
    // ================================================================

    public static string? ShowSaveExcelDialog(string defaultName)
    {
        using var sfd = new SaveFileDialog
        {
            Filter = "Excel 文件 (*.xlsx)|*.xlsx",
            FileName = defaultName
        };
        return sfd.ShowDialog() == DialogResult.OK ? sfd.FileName : null;
    }

    public static string? ShowOpenExcelDialog()
    {
        using var ofd = new OpenFileDialog
        {
            Filter = "Excel 文件 (*.xlsx)|*.xlsx",
            Title = "选择要导入的 Excel 文件"
        };
        return ofd.ShowDialog() == DialogResult.OK ? ofd.FileName : null;
    }
}
