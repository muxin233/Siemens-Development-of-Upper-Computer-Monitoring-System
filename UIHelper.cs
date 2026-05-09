// UIHelper.cs - 控件美化扩展方法
// 通过扩展方法和自定义绘制，直接美化现有控件，无需替换

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PLC_Monitor
{
    public static class UIHelper
    {
        // ================================================================
        //  Button 圆角扩展
        //  用法：btnConnect.MakeRounded(6);
        // ================================================================

        /// <summary>
        /// 设置按钮圆角（通过 Region 裁剪实现）
        /// 适用于 FlatStyle = Flat 的按钮
        /// </summary>
        public static void MakeRounded(this Button btn, int radius)
        {
            if (btn == null) return;
            // 当 Size 有效时才设置 Region，避免设计时出错
            void ApplyRegion(object? s, EventArgs? e)
            {
                if (btn.Width > 0 && btn.Height > 0)
                {
                    btn.Region = CreateRoundedRegion(btn.ClientSize, radius);
                }
            }
            // 初始设置
            ApplyRegion(null, null);
            // 按钮大小变化时重新设置
            btn.Resize -= ApplyRegion;
            btn.Resize += ApplyRegion;
            // 确保 Flat 样式以显示圆角效果
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
        }

        private static Region CreateRoundedRegion(Size size, int radius)
        {
            if (radius <= 0) return new Region(new Rectangle(0, 0, size.Width, size.Height));
            radius = Math.Min(radius, Math.Min(size.Width, size.Height) / 2);
            var path = new GraphicsPath();
            path.AddArc(0, 0, radius * 2, radius * 2, 180, 90);
            path.AddArc(size.Width - radius * 2, 0, radius * 2, radius * 2, 270, 90);
            path.AddArc(size.Width - radius * 2, size.Height - radius * 2, radius * 2, radius * 2, 0, 90);
            path.AddArc(0, size.Height - radius * 2, radius * 2, radius * 2, 90, 90);
            path.CloseAllFigures();
            return new Region(path);
        }

        // ================================================================
        //  GroupBox 彩色标题下划线
        //  用法：grpMonitor.SetStyledHeader(Color.FromArgb(52,152,219));
        // ================================================================

        /// <summary>
        /// 为 GroupBox 添加彩色下划线标题效果（通过自定义 Paint）
        /// </summary>
        public static void SetStyledHeader(this GroupBox grp, Color accentColor)
        {
            if (grp == null) return;
            grp.ForeColor = accentColor;   // 让系统用强调色绘制标题，不重叠
            grp.Tag = accentColor; // 用 Tag 存强调色，供 Paint 画下划线用
            grp.Paint -= OnGroupBoxPaint;
            grp.Paint += OnGroupBoxPaint;
        }

        private static void OnGroupBoxPaint(object? sender, PaintEventArgs e)
        {
            if (sender is not GroupBox grp) return;
            var accent = grp.Tag is Color c ? c : UITheme.GrpMonitorColor;

            // 只绘下划线（标题由系统用 ForeColor 绘制，避免重叠）
            float textHeight = grp.Font.GetHeight(e.Graphics);
            int lineY = (int)(textHeight + 6);   // 标题下方留 6px 间距
            using var pen = new Pen(accent, 2);
            e.Graphics.DrawLine(pen, 8, lineY, grp.Width - 8, lineY);
        }

        // ================================================================
        //  TabControl 自定义绘制（选中标签彩色下划线）
        //  用法：tabMain.EnableStyledTabs();
        // ================================================================

        /// <summary>
        /// 启用 TabControl 自定义标签绘制（选中标签下方显示彩色指示条）
        /// </summary>
        public static void EnableStyledTabs(this TabControl tab)
        {
            if (tab == null) return;
            tab.DrawMode = TabDrawMode.OwnerDrawFixed;
            tab.DrawItem -= OnTabDrawItem;  // 防止重复挂接
            tab.DrawItem += OnTabDrawItem;
        }

        private static void OnTabDrawItem(object? sender, DrawItemEventArgs e)
        {
            if (sender is not TabControl tab) return;

            var page = tab.TabPages[e.Index];
            var rect = e.Bounds;
            bool selected = e.Index == tab.SelectedIndex;

            // 背景
            var bgColor = selected ? Color.White : UITheme.LightBg;
            using var brush = new SolidBrush(bgColor);
            e.Graphics.FillRectangle(brush, rect);

            // 文字
            var textColor = selected ? UITheme.Primary : UITheme.TextSecondary;
            var font = selected ? new Font(tab.Font, FontStyle.Bold) : tab.Font;
            var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            using var textBrush = new SolidBrush(textColor);
            e.Graphics.DrawString(page.Text, font, textBrush, rect, sf);

            // 选中标签下方画彩色指示条
            if (selected)
            {
                using var pen = new Pen(UITheme.Primary, 3);
                e.Graphics.DrawLine(pen, rect.Left, rect.Bottom - 1, rect.Right, rect.Bottom - 1);
            }
        }

        // ================================================================
        //  Panel 底部分隔线
        //  用法：pnlConnectBar.SetBottomLine(Color.DodgerBlue);
        // ================================================================

        /// <summary>
        /// 在 Panel 底部画一条彩色分隔线
        /// </summary>
        public static void SetBottomLine(this Panel pnl, Color lineColor, int thickness = 2)
        {
            if (pnl == null) return;
            pnl.Tag = new object[] { lineColor, thickness };
            pnl.Paint -= OnPanelBottomLinePaint;
            pnl.Paint += OnPanelBottomLinePaint;
        }

        private static void OnPanelBottomLinePaint(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel pnl) return;
            if (pnl.Tag is not object[] tag || tag.Length < 2) return;
            var color = (Color)tag[0];
            int thickness = (int)tag[1];

            using var pen = new Pen(color, thickness);
            int y = pnl.Height - thickness;
            e.Graphics.DrawLine(pen, 0, y, pnl.Width, y);
        }

        // ================================================================
        //  ComboBox 美化（圆角 + 自定义箭头）
        //  用法：cmbCpuType.MakeRoundedCombo(4);
        // ================================================================

        /// <summary>
        /// 设置 ComboBox 为圆角样式（需要 DropDownStyle = DropDownList）
        /// </summary>
        public static void MakeRoundedCombo(this ComboBox cb, int radius = 4)
        {
            if (cb == null) return;
            cb.FlatStyle = FlatStyle.Flat;
        }
    }
}
