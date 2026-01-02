using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Configuration
{
    [ExcludeFromCodeCoverage, TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface)]
    public class LoadProfileValidityConfigurationV1
    {
        public bool SendInvalidLoadProfileSamplesToCDM { get; set; }

        public bool SendOutOfRangeLoadProfileSamplesToCDM { get; set; }
    }
}
