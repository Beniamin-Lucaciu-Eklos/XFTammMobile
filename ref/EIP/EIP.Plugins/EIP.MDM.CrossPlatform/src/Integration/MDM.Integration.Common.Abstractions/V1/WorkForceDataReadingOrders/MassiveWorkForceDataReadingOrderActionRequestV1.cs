using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class MassiveWorkForceDataReadingOrderActionRequestV1
    {
        public string Id { get; set; }

        public MdmMassiveWorkForceDataReadingOrderActionKind? Action { get; set; }

        public WorkOrderContentV1 Content { get; set; }

        public HandHeldInfoV1 HandHeldInfo { get; set; }
    }
}
