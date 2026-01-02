using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Meters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseMeters;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.RegisteredMeters
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class RegisteredMeterV1 : WarehouseMeterV1
    {
        public RegisteredMeterV1() { }

        /// <summary>
        /// Supply Point
        /// </summary>
        [TrnMap(MdmProperty.SupplyPoint)]
        public SupplyPointMainInfoV1 SupplyPoint { get; set; }

        /// <summary>
        /// Installed MeterV1
        /// </summary>
        [TrnMap(MdmProperty.InstalledMeter)]
        public InstalledMeterV1 InstalledMeter { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString()).AddIf(() => nameof(SupplyPoint), SupplyPoint?.Id);
        }
    }
}