using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles
{
    [ExcludeFromCodeCoverage]
    public class DailyLoadProfileV1Constraints : ITrnConstraints
    {
        public MdmServiceKind Service { get; set; }
        public uint Version { get; set; }
        public MdmLoadProfileGranularity Granularity { get; set; }
        public MdmQuarterHourLoadProfileMeasureType PhysicalQuantity { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
    }
}
