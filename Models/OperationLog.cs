namespace PLC_Monitor.Models;

/// <summary>
/// 操作日志条目
/// </summary>
public class OperationLogEntry
{
    public long Id { get; set; }
    public string Operator { get; set; } = "";
    public string Action { get; set; } = "";  // 连接PLC/写入数据/读取数据/配方管理/登录/登出/...
    public string Detail { get; set; } = "";  // 具体内容
    public string Address { get; set; } = ""; // 相关地址（可选）
    public string Result { get; set; } = "";  // 成功/失败
    public DateTime LoggedAt { get; set; } = DateTime.Now;
}

/// <summary>
/// 预定义操作类型
/// </summary>
public static class LogActions
{
    // 连接相关
    public const string Connect = "连接PLC";
    public const string Disconnect = "断开PLC";

    // 读写相关
    public const string ReadData = "读取数据";
    public const string WriteData = "写入数据";

    // 强制相关
    public const string ForceEnable = "开启强制模式";
    public const string ForceDisable = "关闭强制模式";
    public const string ForceRelease = "释放强制";

    // 数据记录相关
    public const string RecordingStart = "开始数据记录";
    public const string RecordingStop = "停止数据记录";

    // 配方相关
    public const string RecipeSave = "保存配方";
    public const string RecipeLoad = "加载配方";
    public const string RecipeDelete = "删除配方";
    public const string RecipeDownload = "下载配方到PLC";

    // 用户相关
    public const string Login = "登录";
    public const string Logout = "登出";
    public const string UserCreate = "创建用户";
    public const string UserUpdate = "修改用户";
    public const string UserDelete = "删除用户";

    // 数据清洗
    public const string DataCleanup = "数据清洗";
}
