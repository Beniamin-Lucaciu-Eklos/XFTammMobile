using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CoreTablesExtension;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices
{
    [ExcludeFromCodeCoverage]
    public class InternalExpectedDeviceComunication : InternalCoreTablesExtension<InternalWarehouseDeviceForTammSynchronizationV1>
    {
        /// <summary>
        /// Service Key: G = Gas, E = Electricity, H = Water, T = Heating, etc.
        /// </summary>
        public MdmServiceKind ServiceKind { get; set; }

        public DateTime? LastDayComputation { get; set; }

        public DateTime? SupplyPointMeterInstallationDate { get; set; }
        public DateTime? SupplyPointMeterRemovalDate { get; set; }
    }
}
