using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public class TammMobileWorkOrderReadingParameterInfoV1
    {
        public string Code { get; set; }

        public TammMobileWorkOrderReadingKind? Kind { get; set; }

        public TammMobileWorkOrderReadingCriteria? Criteria { get; set; }

        public DateTime? From { get; set; }

        public DateTime? To { get; set; }

        public DateTime? Date { get; set; }

        public uint? Depth { get; set; }

        public TammMobileWorkOrderLoadProfileSamplingKind? LoadProfileSamplingKind { get; set; }

        public List<MdmQuarterHourLoadProfileMeasureType> QuarterHourLoadProfilePhysicalQuantities { get; set; }
    }
}
