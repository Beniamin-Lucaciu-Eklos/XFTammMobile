using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles
{
    [ExcludeFromCodeCoverage]
    public class HourlyLoadProfileV1Constraints : ITrnConstraints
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
