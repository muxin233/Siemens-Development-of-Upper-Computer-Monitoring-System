using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.Sqlite;
using PLC_Monitor.Models;

namespace PLC_Monitor.Services;

/// <summary>
/// 数据库服务（SQLite 单例）
/// 负责连接管理、Schema 初始化及所有表的 CRUD 操作
/// </summary>
public sealed class DbService : IDisposable
{
    private static readonly Lazy<DbService> _instance = new(() => new DbService());
    public static DbService Instance => _instance.Value;

    private readonly string _dbPath;
    private readonly string _connStr;
    private bool _initialized;

    private DbService()
    {
        string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        string folder = Path.Combine(appData, "PLCMonitor");
        Directory.CreateDirectory(folder);

        _dbPath = Path.Combine(folder, "plc_monitor.db");
        _connStr = $"Data Source={_dbPath};Mode=ReadWriteCreate;";
    }

    /// <summary>数据库文件路径（供外部显示用）</summary>
    public string DbPath => _dbPath;

    /// <summary>
    /// 获取打开的连接（每次调用创建新连接，SQLite 适合短生命周期）
    /// </summary>
    private SqliteConnection GetConnection()
    {
        var conn = new SqliteConnection(_connStr);
        conn.Open();
        return conn;
    }

    /// <summary>
    /// 初始化数据库（建表 + 默认数据）
    /// </summary>
    public void Initialize()
    {
        if (_initialized) return;

        using var conn = GetConnection();

        // WAL 模式提升并发读写性能
        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = "PRAGMA journal_mode=WAL; PRAGMA synchronous=NORMAL;";
            cmd.ExecuteNonQuery();
        }

        CreateTables(conn);
        CreateDefaultAdmin(conn);

        _initialized = true;
    }

    private void CreateTables(SqliteConnection conn)
    {
        var sql = @"
            CREATE TABLE IF NOT EXISTS Users (
                Id            INTEGER PRIMARY KEY AUTOINCREMENT,
                Username      TEXT    NOT NULL UNIQUE COLLATE NOCASE,
                PasswordHash  TEXT    NOT NULL,
                Role          TEXT    NOT NULL DEFAULT 'Operator',
                DisplayName   TEXT    NOT NULL DEFAULT '',
                CreatedAt     TEXT    NOT NULL,
                LastLoginAt   TEXT,
                IsActive      INTEGER NOT NULL DEFAULT 1
            );

            CREATE TABLE IF NOT EXISTS DataRecording (
                Id           INTEGER PRIMARY KEY AUTOINCREMENT,
                VariableName TEXT    NOT NULL,
                Address      TEXT    NOT NULL,
                Value        TEXT    NOT NULL,
                Unit         TEXT    NOT NULL DEFAULT '',
                RecordedAt   TEXT    NOT NULL
            );

            CREATE INDEX IF NOT EXISTS IX_DataRecording_RecordedAt ON DataRecording(RecordedAt);
            CREATE INDEX IF NOT EXISTS IX_DataRecording_Address   ON DataRecording(Address);

            CREATE TABLE IF NOT EXISTS OperationLog (
                Id         INTEGER PRIMARY KEY AUTOINCREMENT,
                Operator    TEXT    NOT NULL,
                Action      TEXT    NOT NULL,
                Detail      TEXT    NOT NULL DEFAULT '',
                Address     TEXT    NOT NULL DEFAULT '',
                Result      TEXT    NOT NULL DEFAULT '成功',
                LoggedAt    TEXT    NOT NULL
            );

            CREATE INDEX IF NOT EXISTS IX_OperationLog_LoggedAt  ON OperationLog(LoggedAt);
            CREATE INDEX IF NOT EXISTS IX_OperationLog_Operator ON OperationLog(Operator);

            CREATE TABLE IF NOT EXISTS Recipes (
                Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                Name        TEXT    NOT NULL UNIQUE COLLATE NOCASE,
                Description TEXT    NOT NULL DEFAULT '',
                CreatedBy   TEXT    NOT NULL,
                CreatedAt   TEXT    NOT NULL,
                UpdatedAt   TEXT
            );

            CREATE TABLE IF NOT EXISTS RecipeItems (
                Id            INTEGER PRIMARY KEY AUTOINCREMENT,
                RecipeId      INTEGER NOT NULL,
                ParameterName TEXT    NOT NULL,
                Address       TEXT    NOT NULL,
                DataType      TEXT    NOT NULL DEFAULT 'Int16',
                DefaultValue  TEXT    NOT NULL DEFAULT '0',
                Unit          TEXT    NOT NULL DEFAULT '',
                Description   TEXT    NOT NULL DEFAULT '',
                SortOrder     INTEGER NOT NULL DEFAULT 0,
                FOREIGN KEY (RecipeId) REFERENCES Recipes(Id) ON DELETE CASCADE
            );

            CREATE TABLE IF NOT EXISTS LogicRules (
                Id           INTEGER PRIMARY KEY AUTOINCREMENT,
                Name         TEXT    NOT NULL UNIQUE COLLATE NOCASE,
                ScriptText   TEXT    NOT NULL DEFAULT '',
                IsEnabled    INTEGER NOT NULL DEFAULT 1,
                CycleMs      INTEGER NOT NULL DEFAULT 1000,
                LastRunTime  TEXT,
                LastResult   INTEGER,
                LastError    TEXT    NOT NULL DEFAULT ''
            );
        ";

        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        cmd.ExecuteNonQuery();
    }

    private void CreateDefaultAdmin(SqliteConnection conn)
    {
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM Users WHERE Username='admin'";
        long count = Convert.ToInt64(cmd.ExecuteScalar());

        if (count == 0)
        {
            string hash = HashPassword("admin123");
            using var insertCmd = conn.CreateCommand();
            insertCmd.CommandText = @"
                INSERT INTO Users (Username, PasswordHash, Role, DisplayName, CreatedAt, IsActive)
                VALUES ('admin', @hash, 'Admin', '系统管理员', @now, 1)";
            insertCmd.Parameters.AddWithValue("@hash", hash);
            insertCmd.Parameters.AddWithValue("@now", DateTime.Now.ToString("O"));
            insertCmd.ExecuteNonQuery();
        }
    }

    // ================================================================
    //  Users 表
    // ================================================================

    public User? ValidateUser(string username, string password)
    {
        using var conn = GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT Id, Username, PasswordHash, Role, DisplayName, CreatedAt, LastLoginAt, IsActive
            FROM Users
            WHERE Username=@u AND IsActive=1";
        cmd.Parameters.AddWithValue("@u", username);
        cmd.Parameters.AddWithValue("@p", HashPassword(password));

        using var reader = cmd.ExecuteReader();
        if (!reader.Read()) return null;

        string hashInDb = reader.GetString(2);
        if (!CryptographicEquals(hashInDb, HashPassword(password))) return null;

        var user = ReadUser(reader);
        reader.Close();

        // 更新最后登录时间
        using var upCmd = conn.CreateCommand();
        upCmd.CommandText = "UPDATE Users SET LastLoginAt=@t WHERE Id=@id";
        upCmd.Parameters.AddWithValue("@t", DateTime.Now.ToString("O"));
        upCmd.Parameters.AddWithValue("@id", user.Id);
        upCmd.ExecuteNonQuery();

        return user;
    }

    public List<User> GetAllUsers()
    {
        var list = new List<User>();
        using var conn = GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT Id, Username, PasswordHash, Role, DisplayName, CreatedAt, LastLoginAt, IsActive
            FROM Users ORDER BY Id";

        using var reader = cmd.ExecuteReader();
        while (reader.Read()) list.Add(ReadUser(reader));
        return list;
    }

    public void CreateUser(string username, string password, string role, string displayName)
    {
        using var conn = GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO Users (Username, PasswordHash, Role, DisplayName, CreatedAt, IsActive)
            VALUES (@u, @h, @r, @d, @t, 1)";
        cmd.Parameters.AddWithValue("@u", username);
        cmd.Parameters.AddWithValue("@h", HashPassword(password));
        cmd.Parameters.AddWithValue("@r", role);
        cmd.Parameters.AddWithValue("@d", displayName);
        cmd.Parameters.AddWithValue("@t", DateTime.Now.ToString("O"));
        cmd.ExecuteNonQuery();
    }

    public void UpdateUser(int id, string role, string displayName, string? newPassword)
    {
        using var conn = GetConnection();
        using var cmd = conn.CreateCommand();

        if (string.IsNullOrEmpty(newPassword))
        {
            cmd.CommandText = "UPDATE Users SET Role=@r, DisplayName=@d WHERE Id=@id";
        }
        else
        {
            cmd.CommandText = "UPDATE Users SET PasswordHash=@h, Role=@r, DisplayName=@d WHERE Id=@id";
            cmd.Parameters.AddWithValue("@h", HashPassword(newPassword));
        }

        cmd.Parameters.AddWithValue("@r", role);
        cmd.Parameters.AddWithValue("@d", displayName);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    public void DeleteUser(int id) => ExecuteNonQuery("UPDATE Users SET IsActive=0 WHERE Id=@id",
        p => p.AddWithValue("@id", id));

    public bool UserExists(string username) => ExecuteScalar<long>(
        "SELECT COUNT(*) FROM Users WHERE Username=@u",
        p => p.AddWithValue("@u", username)) > 0;

    private User ReadUser(SqliteDataReader r) => new()
    {
        Id = r.GetInt32(0),
        Username = r.GetString(1),
        PasswordHash = r.GetString(2),
        Role = r.GetString(3),
        DisplayName = r.GetString(4),
        CreatedAt = DateTime.Parse(r.GetString(5)),
        LastLoginAt = r.IsDBNull(6) ? null : DateTime.Parse(r.GetString(6)),
        IsActive = r.GetInt32(7) == 1
    };

    // ================================================================
    //  DataRecording 表
    // ================================================================

    public void InsertDataRecording(List<DataRecordingEntry> entries)
    {
        if (entries.Count == 0) return;
        using var conn = GetConnection();
        using var tx = conn.BeginTransaction();

        foreach (var e in entries)
        {
            using var cmd = conn.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText = @"
                INSERT INTO DataRecording (VariableName, Address, Value, Unit, RecordedAt)
                VALUES (@n, @a, @v, @u, @t)";
            cmd.Parameters.AddWithValue("@n", e.VariableName);
            cmd.Parameters.AddWithValue("@a", e.Address);
            cmd.Parameters.AddWithValue("@v", e.Value);
            cmd.Parameters.AddWithValue("@u", e.Unit);
            cmd.Parameters.AddWithValue("@t", e.RecordedAt.ToString("O"));
            cmd.ExecuteNonQuery();
        }

        tx.Commit();
    }

    public List<DataRecordingEntry> QueryDataRecording(DateTime? from, DateTime? to, string? address)
    {
        var list = new List<DataRecordingEntry>();
        using var conn = GetConnection();
        using var cmd = conn.CreateCommand();

        var sb = new StringBuilder("SELECT Id, VariableName, Address, Value, Unit, RecordedAt FROM DataRecording WHERE 1=1");
        if (from.HasValue) { sb.Append(" AND RecordedAt >= @f"); cmd.Parameters.AddWithValue("@f", from.Value.ToString("O")); }
        if (to.HasValue)   { sb.Append(" AND RecordedAt <= @t"); cmd.Parameters.AddWithValue("@t", to.Value.ToString("O")); }
        if (!string.IsNullOrEmpty(address)) { sb.Append(" AND Address=@a"); cmd.Parameters.AddWithValue("@a", address); }
        sb.Append(" ORDER BY RecordedAt DESC LIMIT 100000");
        cmd.CommandText = sb.ToString();

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(new DataRecordingEntry
            {
                Id = reader.GetInt64(0),
                VariableName = reader.GetString(1),
                Address = reader.GetString(2),
                Value = reader.GetString(3),
                Unit = reader.GetString(4),
                RecordedAt = DateTime.Parse(reader.GetString(5))
            });
        return list;
    }

    public long GetDataRecordingCount(DateTime? from = null, DateTime? to = null)
    {
        using var conn = GetConnection();
        using var cmd = conn.CreateCommand();
        var sb = new StringBuilder("SELECT COUNT(*) FROM DataRecording WHERE 1=1");
        if (from.HasValue) { sb.Append(" AND RecordedAt >= @f"); cmd.Parameters.AddWithValue("@f", from.Value.ToString("O")); }
        if (to.HasValue)   { sb.Append(" AND RecordedAt <  @t"); cmd.Parameters.AddWithValue("@t", to.Value.ToString("O")); }
        cmd.CommandText = sb.ToString();
        var result = cmd.ExecuteScalar();
        return result == null || result == DBNull.Value ? 0L : Convert.ToInt64(result);
    }

    // ================================================================
    //  OperationLog 表
    // ================================================================

    public void WriteOperationLog(string action, string detail, string address = "", string result = "成功", string? operatorName = null)
    {
        string op = operatorName ?? (SessionService.Instance.CurrentUser?.DisplayName ?? "System");
        ExecuteNonQuery(@"
            INSERT INTO OperationLog (Operator, Action, Detail, Address, Result, LoggedAt)
            VALUES (@op, @a, @d, @ad, @r, @t)",
            p =>
            {
                p.AddWithValue("@op", op);
                p.AddWithValue("@a", action);
                p.AddWithValue("@d", detail);
                p.AddWithValue("@ad", address);
                p.AddWithValue("@r", result);
                p.AddWithValue("@t", DateTime.Now.ToString("O"));
            });
    }

    public List<OperationLogEntry> QueryOperationLogs(DateTime? from, DateTime? to, string? operator_, string? action)
    {
        var list = new List<OperationLogEntry>();
        using var conn = GetConnection();
        using var cmd = conn.CreateCommand();

        var sb = new StringBuilder("SELECT Id, Operator, Action, Detail, Address, Result, LoggedAt FROM OperationLog WHERE 1=1");
        if (from.HasValue)     { sb.Append(" AND LoggedAt >= @f");     cmd.Parameters.AddWithValue("@f", from.Value.ToString("O")); }
        if (to.HasValue)       { sb.Append(" AND LoggedAt <= @t");     cmd.Parameters.AddWithValue("@t", to.Value.ToString("O")); }
        if (!string.IsNullOrEmpty(operator_)) { sb.Append(" AND Operator=@op"); cmd.Parameters.AddWithValue("@op", operator_); }
        if (!string.IsNullOrEmpty(action))      { sb.Append(" AND Action=@a");    cmd.Parameters.AddWithValue("@a", action); }
        sb.Append(" ORDER BY LoggedAt DESC LIMIT 5000");
        cmd.CommandText = sb.ToString();

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(new OperationLogEntry
            {
                Id = reader.GetInt64(0),
                Operator = reader.GetString(1),
                Action = reader.GetString(2),
                Detail = reader.GetString(3),
                Address = reader.GetString(4),
                Result = reader.GetString(5),
                LoggedAt = DateTime.Parse(reader.GetString(6))
            });
        return list;
    }

    public long GetOperationLogCount() =>
        ExecuteScalar<long>("SELECT COUNT(*) FROM OperationLog", _ => { });

    public void DeleteOperationLogs(List<long> ids)
    {
        if (ids.Count == 0) return;
        using var conn = GetConnection();
        using var tx = conn.BeginTransaction();
        foreach (var id in ids)
        {
            using var cmd = conn.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText = "DELETE FROM OperationLog WHERE Id=@id";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
        tx.Commit();
    }

    public List<OperationLogEntry> SearchOperationLogs(string keyword, DateTime? from, DateTime? to, string? operator_, string? action)
    {
        var list = new List<OperationLogEntry>();
        using var conn = GetConnection();
        using var cmd = conn.CreateCommand();

        var sb = new StringBuilder("SELECT Id, Operator, Action, Detail, Address, Result, LoggedAt FROM OperationLog WHERE 1=1");
        if (from.HasValue)     { sb.Append(" AND LoggedAt >= @f");     cmd.Parameters.AddWithValue("@f", from.Value.ToString("O")); }
        if (to.HasValue)       { sb.Append(" AND LoggedAt <= @t");     cmd.Parameters.AddWithValue("@t", to.Value.ToString("O")); }
        if (!string.IsNullOrEmpty(operator_)) { sb.Append(" AND Operator=@op"); cmd.Parameters.AddWithValue("@op", operator_); }
        if (!string.IsNullOrEmpty(action))      { sb.Append(" AND Action=@a");    cmd.Parameters.AddWithValue("@a", action); }
        if (!string.IsNullOrEmpty(keyword))
        {
            sb.Append(" AND (Detail LIKE @kw OR Address LIKE @kw2 OR Action LIKE @kw3 OR Operator LIKE @kw4)");
            cmd.Parameters.AddWithValue("@kw", $"%{keyword}%");
            cmd.Parameters.AddWithValue("@kw2", $"%{keyword}%");
            cmd.Parameters.AddWithValue("@kw3", $"%{keyword}%");
            cmd.Parameters.AddWithValue("@kw4", $"%{keyword}%");
        }
        sb.Append(" ORDER BY LoggedAt DESC LIMIT 5000");
        cmd.CommandText = sb.ToString();

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(new OperationLogEntry
            {
                Id = reader.GetInt64(0),
                Operator = reader.GetString(1),
                Action = reader.GetString(2),
                Detail = reader.GetString(3),
                Address = reader.GetString(4),
                Result = reader.GetString(5),
                LoggedAt = DateTime.Parse(reader.GetString(6))
            });
        return list;
    }

    // ================================================================
    //  Recipes 表
    // ================================================================

    public List<Recipe> GetAllRecipes() =>
        QueryList<Recipe>("SELECT * FROM Recipes ORDER BY Id",
            r => new Recipe
            {
                Id = r.GetInt32(0), Name = r.GetString(1), Description = r.GetString(2),
                CreatedBy = r.GetString(3), CreatedAt = DateTime.Parse(r.GetString(4)),
                UpdatedAt = r.IsDBNull(5) ? null : DateTime.Parse(r.GetString(5))
            });

    public Recipe? GetRecipeByName(string name)
    {
        var list = QueryList<Recipe>("SELECT * FROM Recipes WHERE Name=@n",
            r => new Recipe
            {
                Id = r.GetInt32(0), Name = r.GetString(1), Description = r.GetString(2),
                CreatedBy = r.GetString(3), CreatedAt = DateTime.Parse(r.GetString(4)),
                UpdatedAt = r.IsDBNull(5) ? null : DateTime.Parse(r.GetString(5))
            }, p => p.AddWithValue("@n", name));
        return list.Count > 0 ? list[0] : null;
    }

    public int CreateRecipe(string name, string description, string createdBy)
    {
        using var conn = GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO Recipes (Name, Description, CreatedBy, CreatedAt)
            VALUES (@n, @d, @c, @t);
            SELECT last_insert_rowid();";
        cmd.Parameters.AddWithValue("@n", name);
        cmd.Parameters.AddWithValue("@d", description);
        cmd.Parameters.AddWithValue("@c", createdBy);
        cmd.Parameters.AddWithValue("@t", DateTime.Now.ToString("O"));
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void UpdateRecipe(int id, string name, string description)
    {
        ExecuteNonQuery(@"
            UPDATE Recipes SET Name=@n, Description=@d, UpdatedAt=@t WHERE Id=@id",
            p =>
            {
                p.AddWithValue("@n", name); p.AddWithValue("@d", description);
                p.AddWithValue("@t", DateTime.Now.ToString("O")); p.AddWithValue("@id", id);
            });
    }

    public void DeleteRecipe(int id) => ExecuteNonQuery("DELETE FROM Recipes WHERE Id=@id",
        p => p.AddWithValue("@id", id));

    // ================================================================
    //  RecipeItems 表
    // ================================================================

    public List<RecipeItem> GetRecipeItems(int recipeId)
    {
        return QueryList<RecipeItem>(
            "SELECT * FROM RecipeItems WHERE RecipeId=@rid ORDER BY SortOrder",
            r => new RecipeItem
            {
                Id = r.GetInt32(0), RecipeId = r.GetInt32(1),
                ParameterName = r.GetString(2), Address = r.GetString(3),
                DataType = r.GetString(4), DefaultValue = r.GetString(5),
                Unit = r.GetString(6), Description = r.GetString(7),
                SortOrder = r.GetInt32(8)
            }, p => p.AddWithValue("@rid", recipeId));
    }

    public void SaveRecipeItems(int recipeId, List<RecipeItem> items)
    {
        using var conn = GetConnection();
        using var tx = conn.BeginTransaction();

        // 删除旧项
        using (var delCmd = conn.CreateCommand())
        { delCmd.Transaction = tx; delCmd.CommandText = "DELETE FROM RecipeItems WHERE RecipeId=@rid";
          delCmd.Parameters.AddWithValue("@rid", recipeId); delCmd.ExecuteNonQuery(); }

        // 插入新项
        for (int i = 0; i < items.Count; i++)
        {
            var item = items[i];
            using var cmd = conn.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText = @"
                INSERT INTO RecipeItems (RecipeId, ParameterName, Address, DataType, DefaultValue, Unit, Description, SortOrder)
                VALUES (@rid, @pn, @a, @dt, @dv, @u, @desc, @so)";
            cmd.Parameters.AddWithValue("@rid", recipeId);
            cmd.Parameters.AddWithValue("@pn", item.ParameterName);
            cmd.Parameters.AddWithValue("@a", item.Address);
            cmd.Parameters.AddWithValue("@dt", item.DataType);
            cmd.Parameters.AddWithValue("@dv", item.DefaultValue);
            cmd.Parameters.AddWithValue("@u", item.Unit);
            cmd.Parameters.AddWithValue("@desc", item.Description);
            cmd.Parameters.AddWithValue("@so", i);
            cmd.ExecuteNonQuery();
        }

        tx.Commit();
    }

    /// <summary>
    /// 按 Id 列表删除 DataRecording 记录
    /// </summary>
    public void DeleteDataRecordingByIds(List<long> ids)
    {
        if (ids.Count == 0) return;
        using var conn = GetConnection();
        using var tx = conn.BeginTransaction();
        foreach (var id in ids)
        {
            using var cmd = conn.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText = "DELETE FROM DataRecording WHERE Id=@id";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
        tx.Commit();
    }

    /// <summary>
    /// 删除 DataRecording 数据，返回实际删除行数
    /// </summary>
    public long DeleteDataRecording(DateTime? from, DateTime? to)
    {
        using var conn = GetConnection();
        using var tx = conn.BeginTransaction();
        using var cmd = conn.CreateCommand();
        cmd.Transaction = tx;

        var sb = new StringBuilder("DELETE FROM DataRecording WHERE 1=1");
        if (from.HasValue) { sb.Append(" AND RecordedAt >= @f"); cmd.Parameters.AddWithValue("@f", from.Value.ToString("O")); }
        if (to.HasValue)   { sb.Append(" AND RecordedAt <  @t"); cmd.Parameters.AddWithValue("@t", to.Value.ToString("O")); }
        cmd.CommandText = sb.ToString();
        long deleted = cmd.ExecuteNonQuery();

        tx.Commit();

        // VACUUM 回收空间（需在事务提交后单独执行）
        try
        {
            using var vacCmd = conn.CreateCommand();
            vacCmd.CommandText = "VACUUM;";
            vacCmd.ExecuteNonQuery();
        }
        catch { /* VACUUM 失败不影响删除结果 */ }

        return deleted;
    }

    /// <summary>
    /// 删除 before 日期之前（不含）的操作日志，返回实际删除行数
    /// </summary>
    public long DeleteOperationLogsBefore(DateTime before)
    {
        using var conn = GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM OperationLog WHERE LoggedAt < @t";
        cmd.Parameters.AddWithValue("@t", before.ToString("O"));
        return cmd.ExecuteNonQuery();
    }

    // ================================================================
    //  LogicRules 表
    // ================================================================

    /// <summary>获取所有逻辑规则（按 Id 排序）</summary>
    public List<LogicRule> GetLogicRules()
    {
        var list = new List<LogicRule>();
        using var conn = GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT Id, Name, ScriptText, IsEnabled, CycleMs, LastRunTime, LastResult, LastError
            FROM LogicRules ORDER BY Id";
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new LogicRule
            {
                Id = reader.GetInt64(0),
                Name = reader.GetString(1),
                ScriptText = reader.GetString(2),
                IsEnabled = reader.GetInt32(3) == 1,
                CycleMs = reader.GetInt32(4),
                LastRunTime = reader.IsDBNull(5) ? default : DateTime.Parse(reader.GetString(5)),
                LastResult = reader.IsDBNull(6) ? null : reader.GetInt32(6) == 1,
                LastError = reader.IsDBNull(7) ? "" : reader.GetString(7)
            });
        }
        return list;
    }

    /// <summary>按 Id 获取单条规则</summary>
    public LogicRule? GetLogicRuleById(long id)
    {
        using var conn = GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT Id, Name, ScriptText, IsEnabled, CycleMs, LastRunTime, LastResult, LastError
            FROM LogicRules WHERE Id=@id";
        cmd.Parameters.AddWithValue("@id", id);
        using var reader = cmd.ExecuteReader();
        if (!reader.Read()) return null;
        return new LogicRule
        {
            Id = reader.GetInt64(0),
            Name = reader.GetString(1),
            ScriptText = reader.GetString(2),
            IsEnabled = reader.GetInt32(3) == 1,
            CycleMs = reader.GetInt32(4),
            LastRunTime = reader.IsDBNull(5) ? default : DateTime.Parse(reader.GetString(5)),
            LastResult = reader.IsDBNull(6) ? null : reader.GetInt32(6) == 1,
            LastError = reader.IsDBNull(7) ? "" : reader.GetString(7)
        };
    }

    /// <summary>新增规则，返回新 Id；若名称已存在返回 -1</summary>
    public long CreateLogicRule(LogicRule rule)
    {
        using var conn = GetConnection();

        // 先检查名称是否已存在
        using (var chk = conn.CreateCommand())
        {
            chk.CommandText = "SELECT COUNT(*) FROM LogicRules WHERE Name = @n";
            chk.Parameters.AddWithValue("@n", rule.Name);
            if (Convert.ToInt64(chk.ExecuteScalar()) > 0)
                return -1;
        }

        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO LogicRules (Name, ScriptText, IsEnabled, CycleMs)
            VALUES (@n, @s, @e, @c);
            SELECT last_insert_rowid();";
        cmd.Parameters.AddWithValue("@n", rule.Name);
        cmd.Parameters.AddWithValue("@s", rule.ScriptText);
        cmd.Parameters.AddWithValue("@e", rule.IsEnabled ? 1 : 0);
        cmd.Parameters.AddWithValue("@c", rule.CycleMs);
        return Convert.ToInt64(cmd.ExecuteScalar());
    }

    /// <summary>更新规则（全字段更新），返回 true；若名称被其他规则占用返回 false</summary>
    public bool UpdateLogicRule(LogicRule rule)
    {
        // 检查名称是否被其他规则占用
        using (var conn = GetConnection())
        using (var chk = conn.CreateCommand())
        {
            chk.CommandText = "SELECT COUNT(*) FROM LogicRules WHERE Name = @n AND Id <> @id";
            chk.Parameters.AddWithValue("@n", rule.Name);
            chk.Parameters.AddWithValue("@id", rule.Id);
            if (Convert.ToInt64(chk.ExecuteScalar()) > 0)
                return false;
        }

        ExecuteNonQuery(@"
            UPDATE LogicRules
            SET Name=@n, ScriptText=@s, IsEnabled=@e, CycleMs=@c
            WHERE Id=@id",
            p =>
            {
                p.AddWithValue("@n", rule.Name);
                p.AddWithValue("@s", rule.ScriptText);
                p.AddWithValue("@e", rule.IsEnabled ? 1 : 0);
                p.AddWithValue("@c", rule.CycleMs);
                p.AddWithValue("@id", rule.Id);
            });
        return true;
    }

    /// <summary>更新执行结果</summary>
    public void UpdateLogicRuleResult(long id, bool? success, string error)
    {
        ExecuteNonQuery(@"
            UPDATE LogicRules
            SET LastRunTime=@t, LastResult=@r, LastError=@e
            WHERE Id=@id",
            p =>
            {
                p.AddWithValue("@t", DateTime.Now.ToString("O"));
                p.AddWithValue("@r", success.HasValue ? (success.Value ? 1 : 0) : DBNull.Value);
                p.AddWithValue("@e", error);
                p.AddWithValue("@id", id);
            });
    }

    /// <summary>删除规则</summary>
    public void DeleteLogicRule(long id)
    {
        ExecuteNonQuery("DELETE FROM LogicRules WHERE Id=@id",
            p => p.AddWithValue("@id", id));
    }

    // ================================================================
    //  工具方法
    // ================================================================

    private List<T> QueryList<T>(string sql, Func<SqliteDataReader, T> mapper, Action<SqliteParameterCollection>? bind = null)
    {
        var list = new List<T>();
        using var conn = GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        bind?.Invoke(cmd.Parameters);
        using var reader = cmd.ExecuteReader();
        while (reader.Read()) list.Add(mapper(reader));
        return list;
    }

    private void ExecuteNonQuery(string sql, Action<SqliteParameterCollection> bind)
    {
        using var conn = GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        bind(cmd.Parameters);
        cmd.ExecuteNonQuery();
    }

    private T ExecuteScalar<T>(string sql, Action<SqliteParameterCollection> bind)
    {
        using var conn = GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        bind(cmd.Parameters);
        var result = cmd.ExecuteScalar();
        return result == null || result == DBNull.Value
            ? default!
            : (T)Convert.ChangeType(result, typeof(T));
    }

    private static string HashPassword(string password)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password + "PLCMonitorSalt_v1"));
        return Convert.ToHexString(bytes);
    }

    private static bool CryptographicEquals(string a, string b)
    {
        // 防止时序攻击
        if (a.Length != b.Length) return false;
        int diff = 0;
        for (int i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
        return diff == 0;
    }

    public void Dispose() { /* SQLiteConnection 随用随扔，无需显式关闭 */ }
}
