using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    /// <summary>
    /// Web request of local or remote Work order
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WebWorkOrderRequestV1 : WorkOrderRequestV1
    {
        /// <summary>
        /// Company Id
        /// </summary>
        public string CompanyId { get; set; }

        /// <summary>
        /// Supply Point Id
        /// </summary>
        public string SupplyPointId { get; set; }

        /// <summary>
        /// Device Id
        /// </summary>
        public string DeviceId { get; set; }
    }
}
