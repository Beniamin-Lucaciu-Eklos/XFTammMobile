using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Configuration
{
    [ExcludeFromCodeCoverage, TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface)]
    public class MdmPowerComparisonCriteriaV1
    {
        public MdmPowerComparisonOperator? ComparisonOperator { get; set; }
        public float? PowerValueReference { get; set; }
    }
}
