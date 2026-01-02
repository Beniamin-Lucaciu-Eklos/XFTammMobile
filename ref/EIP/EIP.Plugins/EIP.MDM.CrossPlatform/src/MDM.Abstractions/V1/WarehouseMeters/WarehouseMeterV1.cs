using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Meters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Sim;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseMeters
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WarehouseMeterV1 : MeterV1
    {
        /// <summary>
        /// Status
        /// </summary>
        [TrnMap(MdmProperty.Status)]
        public TrnEnum<MdmDeviceStatusKind> Status { get; set; }

        /// <summary>
        /// Company
        /// </summary>
        [TrnMap(MdmProperty.Company)]
        public CompanyMainInfoV1 Company { get; set; }

        /// <summary>
        /// Sim
        /// </summary>
        [TrnMap(MdmProperty.Sim)]
        public SimReducedV1 Sim { get; set; }

        /// <summary>
        /// Plugin
        /// </summary>
        [TrnMap(MdmProperty.Plugin)]
        public HesPluginMainInfoV1 Plugin { get; set; }

        /// <summary>
        /// Is installed
        /// </summary>
        [TrnMap(MdmProperty.IsDeviceInstalled)]
        public bool IsDeviceInstalled { get; set; }

        /// <summary>
        /// Ip address
        /// </summary>
        [TrnMap(MdmProperty.IpAddress)]
        public string IpAddress { get; set; }

        /// <summary>
        /// Ip port
        /// </summary>
        [TrnMap(MdmProperty.IpPort)]
        public string IpPort { get; set; }
     
        /// <summary>
        /// Clock synchronization enabled flag
        /// </summary>
        [TrnMap(MdmProperty.DisableClockSynchronization)]
        public bool? DisableClockSynchronization { get; set; }
        
        public static implicit operator TammMobileDeviceV1(WarehouseMeterV1 warehouseMeter)
        {
            var tammMobileDevice = new TammMobileDeviceV1();

            if (warehouseMeter != null)
            {
                tammMobileDevice.Service = warehouseMeter.Service.Value.Value;
                tammMobileDevice.SerialNumber = warehouseMeter.SerialNumber;
                tammMobileDevice.RemoteReadingId = warehouseMeter.RemoteReadingId;
                tammMobileDevice.HesProtocolCode = warehouseMeter.HesProtocol?.Code;
            }

            return tammMobileDevice;
        }
    }
}