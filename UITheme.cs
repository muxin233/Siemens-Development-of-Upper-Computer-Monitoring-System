// UITheme.cs - 主题色常量定义
// 集中管理所有美化颜色，方便统一调整主题

using System.Drawing;

namespace PLC_Monitor
{
    public static class UITheme
    {
        // ===== 主色调 =====
        public static Color Primary     = Color.FromArgb(52, 152, 219);  // 蓝色  连接/保存按钮
        public static Color Success     = Color.FromArgb(46, 204, 113);  // 绿色  开始监控
        public static Color Danger      = Color.FromArgb(231, 76, 60);   // 红色  停止/断开
        public static Color Warning     = Color.FromArgb(230, 126, 34);  // 橙色  写入按钮
        public static Color Neutral     = Color.FromArgb(149, 165, 166); // 灰色  删除/复位
        public static Color DarkBg      = Color.FromArgb(44, 62, 80);    // 深蓝灰 连接栏背景
        public static Color LightBg     = Color.FromArgb(237, 239, 244); // 浅灰   工作区背景
        public static Color CardBg      = Color.White;                      // 卡片背景
        public static Color LogBg       = Color.FromArgb(24, 24, 36);    // 日志背景
        public static Color LogText     = Color.FromArgb(80, 250, 123);  // 日志文字绿

        // ===== 文字色 =====
        public static Color TextPrimary   = Color.FromArgb(44, 62, 80);
        public static Color TextSecondary = Color.FromArgb(100, 100, 120);
        public static Color TextWhite     = Color.White;

        // ===== 圆角半径 =====
        public const int ButtonRadius = 6;
        public const int GroupBoxHeaderHeight = 28;
        public const int TabRadius = 4;

        // ===== 群组框标题颜色 =====
        public static Color GrpMonitorColor = Color.FromArgb(52, 152, 219);  // 蓝色
        public static Color GrpIOColor      = Color.FromArgb(230, 126, 34);  // 橙色
        public static Color GrpReadColor     = Color.FromArgb(46, 204, 113);  // 绿色
        public static Color GrpWriteColor    = Color.FromArgb(230, 126, 34);  // 橙色
        public static Color GrpForceColor   = Color.FromArgb(192, 57, 43);   // 深红
        public static Color GrpLogColor     = Color.FromArgb(155, 89, 182);  // 紫色

        // ===== 连接栏分隔线颜色 =====
        public static Color AccentLine = Color.FromArgb(52, 152, 219);
    }
}
