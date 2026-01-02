using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WfmMassiveWorkForceDataReadingOrderActionRequestV1
    {
        public string Id { get; set; }

        public MdmMassiveWorkForceDataReadingOrderActionKind? Action { get; set; }

        public MdmMassiveWorkForceDataReadingOrderRequestedStatus? Status { get; set; }

        public WfmMassiveWorkForceDataReadingOrderFinalizeActionContentV1 Finalize { get; set; }

        public List<string> DownloadedOrders { get; set; }
        public string Note { get; set; }
    }
}