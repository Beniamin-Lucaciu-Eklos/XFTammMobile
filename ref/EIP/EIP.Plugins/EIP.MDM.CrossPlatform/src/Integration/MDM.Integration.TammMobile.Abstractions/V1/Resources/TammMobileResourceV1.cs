using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Resources
{
    /// <summary>
    /// A Tamm resource
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class TammMobileResourceV1 : ITrnDto
    {
        [TrnMap(MdmProperty.Key)]
        public string Key { get; set; }

        [TrnMap(MdmProperty.Value)]
        public string Value { get; set; }
    }
}
