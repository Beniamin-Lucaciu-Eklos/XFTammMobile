using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.ConnectedEquipments;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointConnectedEquipments
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SupplyPointConnectedEquipmentV1 : InstalledConnectedEquipmentV1
    {
        public SupplyPointConnectedEquipmentV1() { }

        /// <summary>
        /// Supply Point
        /// </summary>
        [TrnMap(MdmProperty.SupplyPoint)]
        public SupplyPointMainInfoV1 SupplyPoint { get; set; }

        /// <summary>
        /// Connected Equipment
        /// </summary>
        [TrnMap(MdmProperty.ConnectedEquipment)]
        public ConnectedEquipmentV1 ConnectedEquipment { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder()
                .AddIf(() => nameof(SupplyPoint), SupplyPoint?.Id)
                .AddIf(() => nameof(ConnectedEquipment), ConnectedEquipment?.Id);
        }
    }
}