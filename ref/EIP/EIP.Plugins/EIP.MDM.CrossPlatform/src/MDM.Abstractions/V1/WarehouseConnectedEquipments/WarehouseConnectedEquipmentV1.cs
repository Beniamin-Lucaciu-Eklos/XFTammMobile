using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.ConnectedEquipments;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseConnectedEquipments
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WarehouseConnectedEquipmentV1 : ConnectedEquipmentV1
    {
        public WarehouseConnectedEquipmentV1() { }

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
    }
}