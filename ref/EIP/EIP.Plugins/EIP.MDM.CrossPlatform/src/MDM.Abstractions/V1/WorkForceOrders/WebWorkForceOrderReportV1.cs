using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders
{
    /// <summary>
    /// A workforce order report for web interface
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WebWorkForceOrderReportV1 : WebWorkForceOrderV1
    {
        [TrnMap(MdmProperty.Reading1)]
        public WebWorkForceOrderReadingReportV1 Reading1 { get; set; }

        [TrnMap(MdmProperty.Reading2)]
        public WebWorkForceOrderReadingReportV1 Reading2 { get; set; }
    }
}