using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Maps
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class MeterAlarmInfoV1
    {
        public string Id { get; set; }
        public string Description { get; set; }
        public TrnEnum<AbbyAlarmKind> Kind { get; set; }
        //public TrnEnum<MdmAlarmStatus> Status { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? ResolveDate { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder()
                .Add(nameof(Id), Id)
                .Add(nameof(Description), Description)
                .AddIf(() => nameof(Kind), Kind?.Value)
                //.AddIf(() => nameof(Status), Status?.Value)
                .Add(nameof(StartDate), StartDate)
                .AddIf(() => nameof(ResolveDate), ResolveDate);
        }
    }
}