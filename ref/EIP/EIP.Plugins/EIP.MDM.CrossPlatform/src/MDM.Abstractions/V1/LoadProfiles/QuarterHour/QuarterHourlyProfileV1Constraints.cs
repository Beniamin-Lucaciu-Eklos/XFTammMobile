using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour
{
    [ExcludeFromCodeCoverage]
    public class QuarterHourlyLoadProfileV1Constraints : ITrnConstraints
    {
        public MdmServiceKind Service { get; set; }
        public uint Version { get; set; }
        public MdmLoadProfileGranularity Granularity { get; set; }
        public MdmQuarterHourLoadProfileMeasureType PhysicalQuantity { get; set; }
        public int YearFrom { get; set; }
        public int MonthFrom { get; set; }
        public int DayFrom { get; set; }
        public int YearTo { get; set; }
        public int MonthTo { get; set; }
        public int DayTo { get; set; }
    }
}
