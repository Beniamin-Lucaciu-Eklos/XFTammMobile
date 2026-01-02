using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WarehouseDeviceV1 : DeviceV1
    {
        public WarehouseDeviceV1() { }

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

        public static implicit operator TammMobileDeviceV1(WarehouseDeviceV1 device)
        {
            var tammMobileDevice = new TammMobileDeviceV1();

            if (device != null)
            {
                tammMobileDevice.Service = device.Service != null && device.Service.Value != null ? device.Service.Value.Value : MdmServiceKind.Undefined;
                tammMobileDevice.SerialNumber = device.SerialNumber;
                tammMobileDevice.RemoteReadingId = device.RemoteReadingId;
                tammMobileDevice.HesProtocolCode = device.HesProtocol?.Code;
            }

            return tammMobileDevice;
        }
    }
}