using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Meters;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Maps
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class MeterAlarmsV1
    {
        public MeterMainInfoV1 MeterInfo { get; set; }

        public List<MeterAlarmInfoV1> Alarms { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder()
                .AddIf(() => nameof(MeterInfo), MeterInfo)
                .AddIf(() => nameof(Alarms), Alarms?.Count());
        }
    }
}