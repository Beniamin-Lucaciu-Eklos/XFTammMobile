using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunicationPeriod
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SupplyPointFurtherInfoV1 : ITrnDto
    {
        /// <summary>
        /// PhysicalDeliveryPointsCategory
        /// </summary>
        [TrnMap(MdmProperty.PhysicalDeliveryPointsCategory)]
        public TrnEnum<MdmPhysicalDeliveryPointsCategory> PhysicalDeliveryPointsCategory { get; set; }
    }
}