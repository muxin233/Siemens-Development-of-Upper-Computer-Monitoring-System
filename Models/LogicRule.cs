namespace PLC_Monitor.Models
{
    /// <summary>
    /// 逻辑控制规则（简化 ST 语法脚本）
    /// </summary>
    public class LogicRule
    {
        public long Id { get; set; }

        /// <summary>规则名称</summary>
        public string Name { get; set; } = "";

        /// <summary>ST 脚本内容</summary>
        public string ScriptText { get; set; } = "";

        /// <summary>是否启用</summary>
        public bool IsEnabled { get; set; } = true;

        /// <summary>执行周期（毫秒），0 表示不自动循环</summary>
        public int CycleMs { get; set; } = 1000;

        /// <summary>上次执行时间</summary>
        public DateTime LastRunTime { get; set; }

        /// <summary>上次执行结果（true=成功）</summary>
        public bool? LastResult { get; set; }

        /// <summary>上次错误信息</summary>
        public string LastError { get; set; } = "";
    }
}
