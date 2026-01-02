using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.QuarterHour
{
    [ExcludeFromCodeCoverage]
    public class InternalQuarterHourLoadProfileV1Filter
    {
        public TrnStringFilter CompanyId { get; set; }

        public TrnDateTimeFilter SamplingTimestampFrom { get; set; }

        public TrnDateTimeFilter SamplingTimestampTo { get; set; }

        public TrnEnumFilter<MdmServiceKind> ServiceType { get; set; }

        public TrnEnumFilter<MdmMeasureTratment> MeasureTreatment { get; set; }

        public TrnEnumArrayFilter<MdmQuarterHourLoadProfileMeasureType> MeasureType { get; set; }
    }
}
