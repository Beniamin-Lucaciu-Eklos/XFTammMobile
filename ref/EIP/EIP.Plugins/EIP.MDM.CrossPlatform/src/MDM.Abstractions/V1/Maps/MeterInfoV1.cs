using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Meters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Position;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Maps
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class), ExcludeFromCodeCoverage]
    public class MeterInfoV1 : MeterMainInfoV1
    {
        [TrnMap(MdmProperty.GPSCoordinates)]
        public GPSPointV1 GPSCoordinates { get; set; }

        [TrnMap(MdmProperty.Manufacturer)]
        public string Manufacturer { get; set; }

        [TrnMap(MdmProperty.Gauge)]
        public string Gauge { get; set; }

        [TrnMap(MdmProperty.Consumer)]
        public ConsumerV1 Consumer { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
                .Add(nameof(Manufacturer), Manufacturer)
                .Add(nameof(Gauge), Gauge)
                .AddIf(() => nameof(Consumer), Consumer);
        }
    }
}