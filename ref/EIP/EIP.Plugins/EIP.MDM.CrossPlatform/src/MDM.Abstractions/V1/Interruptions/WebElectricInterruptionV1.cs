using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Interruptions
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WebElectricInterruptionV1 : ElectricInterruptionV1
    {
        /// <summary>
        /// Statistics Summary
        /// </summary>
        [TrnMap(MdmProperty.StatisticsDescription)]
        public string StatisticsDescription { get; set; }
    }
}