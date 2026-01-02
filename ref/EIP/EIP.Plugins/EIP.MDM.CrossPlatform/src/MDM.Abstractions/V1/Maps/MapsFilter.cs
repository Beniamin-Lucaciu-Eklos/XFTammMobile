using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Maps
{
    [ExcludeFromCodeCoverage]
    public class MeterAlarmsFilters
    {
        public TrnDateTimeFilter Date { get; set; }
        //public TrnEnumArrayFilter<MdmAlarmStatus> Status { get; set; }
        public TrnEnumArrayFilter<AbbyAlarmKind> Kind { get; set; }
        public TrnStringFilter MeterId { get; set; }

        public MeterAlarmsFilters()
        {
            Date = new TrnDateTimeFilter(new DateTime(2000, 01, 01), DateTime.Now);
        }
    }
}
