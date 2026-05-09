using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PLC_Monitor.UI.Controls
{
    /// <summary>
    /// 圆角卡片 GroupBox 渲染器
    /// </summary>
    public static class GrpCardRenderer
    {
        public static void Paint(object? sender, PaintEventArgs e, Color borderColor)
        {
            if (sender is not GroupBox g) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            // 清除默认绘制
            var rect = new Rectangle(0, 0, g.Width, g.Height);
            using var bgBrush = new SolidBrush(Color.FromArgb(30, 39, 46));
            using var path = GetRoundedRectPath(rect, 12);
            e.Graphics.FillPath(bgBrush, path);

            // 绘制边框
            using var borderPen = new Pen(borderColor, 1.5f);
            e.Graphics.DrawPath(borderPen, path);

            // 绘制标题
            using var titleBrush = new SolidBrush(borderColor);
            using var titleFont = new Font("微软雅黑", 9.5f, FontStyle.Bold);
            e.Graphics.DrawString(g.Text, titleFont, titleBrush, 14, 8);
        }

        public static GraphicsPath GetRoundedRectPath(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            int r = radius;
            int d = r * 2;

            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();

            return path;
        }
    }

    /// <summary>
    /// 按钮悬停效果辅助
    /// </summary>
    public static class ButtonHoverHelper
    {
        public static void Attach(Button btn, Color? normalColor = null, Color? hoverColor = null)
        {
            Color normal = normalColor ?? btn.BackColor;
            Color hover = hoverColor ?? ControlPaint.Light(normal);

            btn.MouseEnter += (s, e) => btn.BackColor = hover;
            btn.MouseLeave += (s, e) => btn.BackColor = normal;
        }
    }
}
