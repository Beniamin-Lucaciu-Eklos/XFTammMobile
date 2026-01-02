using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders
{
    public partial class WorkOrderV1Service
    {
        private InternalCommandV1 BuildDefaultCommandForMassiveRemoteWorkOrder(InternalWorkOrderV1 wo, DefaultWorkOrderCommandSettingsV1 defaultWoSettings, MdmHesPluginKind? hesPlugin = null)
        {
            var commands = BuildDefaultWorkOrderCommands(wo, defaultWoSettings, hesPlugin);
            return commands.FirstOrDefault();
        }
    }
}
