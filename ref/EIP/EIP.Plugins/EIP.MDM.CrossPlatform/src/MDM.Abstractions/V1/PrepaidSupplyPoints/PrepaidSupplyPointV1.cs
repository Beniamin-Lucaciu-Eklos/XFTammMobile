using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.PrepaidSupplyPoints
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class PrepaidSupplyPointV1 : ITrnDto
    {
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// SupplyPoint
        /// </summary>
        [TrnMap(MdmProperty.SupplyPoint)]
        public SupplyPointMainInfoV1 SupplyPoint { get; set; }

        /// <summary>
        /// Device
        /// </summary>
        [TrnMap(MdmProperty.Device)]
        public DeviceMainInfoV1 Device { get; set; }

        [TrnMap(MdmProperty.ServiceKind)]
        public TrnEnum<MdmServiceKind> ServiceKind { get; set; }

        [TrnMap(MdmProperty.TariffKind)]
        public TrnEnum<MdmBillingSystemKind> TariffKind { get; set; }

        [TrnMap(MdmProperty.Reachability)]
        public TrnEnum<MdmReachabilityKind> Reachability { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(Id), Id).AddIf(() => nameof(ServiceKind), ServiceKind?.Value);
        }
    }
}