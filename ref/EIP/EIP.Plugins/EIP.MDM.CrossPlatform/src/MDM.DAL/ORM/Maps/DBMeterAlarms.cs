using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.Maps
{
    [ExcludeFromCodeCoverage]
    public class DBMeterAlarms
    {
        public DBMeterMainInfo MeterInfo { get; set; }

        public List<DBMeterAlarmInfo> Alarms { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder()
              .AddIf(() => nameof(MeterInfo), MeterInfo)
              .AddIf(() => nameof(Alarms), Alarms?.Count);
        }
    }
}
