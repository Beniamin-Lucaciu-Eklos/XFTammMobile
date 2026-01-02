using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WebMassiveWorkForceDataReadingOrderExtendedV1 : WebMassiveWorkForceDataReadingOrderV1
    {
        [TrnMap(MdmProperty.Logs)]
        public List<WorkForceOrderLogV1> Logs { get; set; }

        [TrnMap(MdmProperty.FileId)]
        public string FileId { get; set; }
    }
}
