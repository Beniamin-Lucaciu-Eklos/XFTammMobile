using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.Massive
{
    /// <summary>
    /// Web request of massive local or remote work order
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WebMassiveWorkOrderRequestV1 : MassiveWorkOrderRequestV1
    {
        /// <summary>
        /// Company Id
        /// </summary>
        public string CompanyId { get; set; }
    }
}
