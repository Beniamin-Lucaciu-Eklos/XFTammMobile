using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Configuration
{
    [ExcludeFromCodeCoverage, TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface)]
    public class MeasurementProgrammingPowerCriteriaV1
    {
        public MdmPowerKind? PowerKind { get; set; }
        public List<MdmPowerComparisonCriteriaV1> ComparisonCriteria { get; set; }
    }
}
