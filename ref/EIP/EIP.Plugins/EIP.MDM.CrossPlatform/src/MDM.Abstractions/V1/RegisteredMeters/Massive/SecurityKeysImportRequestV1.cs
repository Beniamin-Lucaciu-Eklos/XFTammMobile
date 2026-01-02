using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.RegisteredMeters.Massive
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SecurityKeysImportRequestV1
    {
        /// <summary>
        /// File Id
        /// </summary>
        [TrnMap(MdmProperty.FileId)]
        public string FileId { get; set; }

        /// <summary>
        /// Company Id
        /// </summary>
        [TrnMap(MdmProperty.CompanyId)] 
        public string CompanyId { get; set; }
    }
}
