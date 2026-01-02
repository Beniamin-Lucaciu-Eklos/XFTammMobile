using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.ConnectedEquipments;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseConnectedEquipments;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.RegisteredConnectedEquipments
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class RegisteredConnectedEquipmentV1 : WarehouseConnectedEquipmentV1
    {
        public RegisteredConnectedEquipmentV1() { }

        /// <summary>
        /// Supply Point
        /// </summary>
        [TrnMap(MdmProperty.SupplyPoint)]
        public SupplyPointMainInfoV1 SupplyPoint { get; set; }

        /// <summary>
        /// Installed ConnectedEquipmentV1
        /// </summary>
        [TrnMap(MdmProperty.InstalledConnectedEquipment)]
        public InstalledConnectedEquipmentV1 InstalledConnectedEquipment { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString()).AddIf(() => nameof(SupplyPoint), SupplyPoint?.Id);
        }
    }
}
