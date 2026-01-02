using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunicationPeriod
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WebSupplyPointReducedV1 : SupplyPointMainInfoV1
    {
        /// <summary>
        /// FurtherInfo
        /// </summary>
        [TrnMap(MdmProperty.FurtherInfo)]
        public SupplyPointFurtherInfoV1 FurtherInfo { get; set; }
    }
}