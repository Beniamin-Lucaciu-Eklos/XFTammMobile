using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders
{
    /// <summary>
    /// Massive Import DSO
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WebWorkForceOrderImportRequestV1
    {
        /// <summary>
        /// File Id
        /// </summary>
        public string FileId { get; set; }
        /// <summary>
        /// Service
        /// </summary>
        public MdmServiceKind? Service { get; set; }
        /// <summary>
        /// Company Id
        /// </summary>
        public string CompanyId { get; set; }
    }
}