using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModules
{
    /// <summary>
    /// A Sw Module base info
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SwModuleBaseInfoV1 : ITrnDto
    {
        /// <summary>
        /// Internal Code code
        /// </summary>
        [TrnMap(MdmProperty.InternalCode)]
        public string InternalCode { get; set; }
    }
}