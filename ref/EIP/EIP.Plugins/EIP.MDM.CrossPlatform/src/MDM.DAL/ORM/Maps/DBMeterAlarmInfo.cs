using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.Maps
{
    [ExcludeFromCodeCoverage]
    public class DBMeterAlarmInfo
    {
        public string Id { get; set; }
        public string MeterId { get; set; }
        public string Description { get; set; }
        public TrnEnum<AbbyAlarmKind> Kind { get; set; }
        //public TrnEnum<MdmAlarmStatus> Status { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? ResolveDate { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder()
                .Add(nameof(Id), Id)
                .Add(nameof(MeterId), MeterId)
                .Add(nameof(Description), Description)
                .AddIf(() => nameof(Kind), Kind.Value)
                //.AddIf(() => nameof(Status), Status.Value)
                .Add(nameof(StartDate), StartDate)
                .AddIf(() => nameof(ResolveDate), ResolveDate);
        }
    }
}
