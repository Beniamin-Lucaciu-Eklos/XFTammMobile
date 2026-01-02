using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WebMassiveWorkForceDataReadingOrderRequestV1 : MassiveWorkForceDataReadingOrderRequestBaseInfoV1
    {
        public string CompanyId { get; set; }

        public string WorkForceOperatorId { get; set; }

        public string RequestOperatorId { get; set; }

        public string FileId { get; set; }
    }
}