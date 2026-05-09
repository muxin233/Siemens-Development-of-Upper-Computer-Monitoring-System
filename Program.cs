using System;
using System.Windows.Forms;
using PLC_Monitor.Services;

namespace PLC_Monitor
{
    internal static class Program
    {
        // ===== 全局服务实例 =====
        internal static ICommService CommService { get; private set; } = null!;
        internal static ConfigService ConfigService { get; private set; } = null!;
        internal static DbService Database { get; private set; } = null!;

        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // 初始化服务（按依赖顺序）
            ConfigService = new ConfigService();
            ConfigService.Load();

            // 根据配置协议类型选择通信服务
            ConnectionParams cp = new ConnectionParams
            {
                IP = ConfigService.Config.IP,
                Port = ConfigService.Config.ModbusPort,
                SlaveId = ConfigService.Config.ModbusSlaveId,
                CpuType = PlcService.StringToCpuType(ConfigService.Config.CpuType),
                Rack = (short)ConfigService.Config.Rack,
                Slot = (short)ConfigService.Config.Slot,
                Protocol = ConfigService.Config.Protocol
            };

            CommService = ConfigService.Config.Protocol?.Equals("ModbusTcp", StringComparison.OrdinalIgnoreCase) == true
                ? new ModbusService()
                : new PlcService() as ICommService;

            Database = DbService.Instance;
            Database.Initialize();

            Application.Run(new MainForm());
        }
    }
}
