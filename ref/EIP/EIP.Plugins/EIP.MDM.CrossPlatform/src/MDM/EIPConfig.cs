using System.Collections.Generic;
using Terranova.EIP.Model;
using Terranova.EIP.Model.BusinessObject;
using Terranova.EIP.Model.Common;
using TUFramework.Logging;

namespace Terranova.EIP.Plugin.MDM
{
    /// <summary>
    /// EIPCONFIG:
    /// WARNING: DON'T ADD REFERENCES TO OTHER MDM ASSEMBLIES
    /// TO ENSURE EIP TYPE RESOLVING
    /// </summary>
    public class EIPConfig : SchedulerPluginConfig
    {
        //private static string _ModuleName = "R-GPMS1";

        public EIPConfig(string eipIdn, ECDataProvider provider, LoggerManager logger, ThreadCollection threads)
            : base(eipIdn, provider, logger, threads)
        {
        }

        public override List<ConfigMenu> GetMenu()
        {
            return new List<ConfigMenu>
            {
                new ConfigMenu()
                {
                    UniqueCode = $"{InternalCode}_CFG",
                    TypePage = Model.ORMapping.PageType.Option,
                    ResourceName = "Terranova.EIP.Plugin.MDM.GlobalResources.Menu",
                    PathPage = @"~/WebPages/Configs",
                    Module = new List<string> { PluginSettings.ModuleBase },
                },
            };
        }

        public override List<ConfigPermission> GetPermissions()
        {
            return new List<ConfigPermission>()
            {
                { new ConfigPermission(PluginSettings.PermissionCommandSend, "Terranova.EIP.Plugin.MDM.GlobalResources.Role") }
            };
        }

        public override List<ConfigModule> GetModules()
        {
            return new List<ConfigModule>
            {
                new ConfigModule(0, PluginSettings.ModuleBase, "M1", "Terranova.EIP.Plugin.MDM.GlobalResources.Module"),
            };
        }

        //TODO [CR] Configure here additonal plugin connections
        //private const string RetiConnectionKey = "RCK";
        //public override List<DatabaseComponent> GetDatabaseConnections()
        //{
        //    return new List<DatabaseComponent>
        //    {
        //        new DatabaseComponent(RetiConnectionKey, "Terranova.EIP.Plugin.MDM.GlobalResources.DatabaseConnections", commonInstances:false),
        //    };
        //}

        public override string Name => Properties.Resources.PluginName;

        public override string InternalCode => PluginSettings.TAMMPluginCode;
    }
}