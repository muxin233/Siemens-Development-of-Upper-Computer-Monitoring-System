using PLC_Monitor.Models;

namespace PLC_Monitor.Services;

/// <summary>
/// 当前会话服务（单例）
/// 存储当前登录用户信息，供全局访问
/// </summary>
public sealed class SessionService
{
    private static readonly Lazy<SessionService> _instance = new(() => new SessionService());
    public static SessionService Instance => _instance.Value;

    public event EventHandler? UserChanged;

    public User? CurrentUser { get; private set; }

    public bool IsLoggedIn => CurrentUser != null;

    public bool CanWrite => CurrentUser != null && UserRoles.CanWrite(CurrentUser.Role);

    public bool IsAdmin => CurrentUser?.Role == UserRoles.Admin;

    private SessionService() { }

    public void Login(User user)
    {
        CurrentUser = user;
        DbService.Instance.WriteOperationLog(LogActions.Login, $"用户 {user.DisplayName}({user.Role}) 登录系统");
        UserChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Logout()
    {
        if (CurrentUser != null)
        {
            DbService.Instance.WriteOperationLog(LogActions.Logout, $"用户 {CurrentUser.DisplayName} 登出系统");
        }
        CurrentUser = null;
        UserChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Log(string action, string detail, string address = "", string result = "成功") =>
        DbService.Instance.WriteOperationLog(action, detail, address, result, CurrentUser?.DisplayName);
}
