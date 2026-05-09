namespace PLC_Monitor.Models;

/// <summary>
/// 系统用户
/// </summary>
public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = "Operator"; // Admin / Operator / Visitor
    public string DisplayName { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? LastLoginAt { get; set; }
    public bool IsActive { get; set; } = true;
}

/// <summary>
/// 操作权限角色
/// </summary>
public static class UserRoles
{
    public const string Admin = "Admin";          // 管理员：全部权限
    public const string Operator = "Operator";    // 操作员：可读写PLC，不可管理用户
    public const string Visitor = "Visitor";      // 访客：只读，不可写入

    public static bool CanWrite(string role) => role == Admin || role == Operator;
    public static bool CanManageUsers(string role) => role == Admin;
    public static bool CanDeleteData(string role) => role == Admin;
}
