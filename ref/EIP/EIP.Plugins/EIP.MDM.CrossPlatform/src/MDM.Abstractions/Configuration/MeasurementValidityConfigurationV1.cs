using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Configuration
{
    [ExcludeFromCodeCoverage, TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface)]
    public class MeasurementValidityConfigurationV1
    {
        public TotalizerValidityConfigurationV1 TotalizersConfiguration { get; set; }

        public LoadProfileValidityConfigurationV1 LoadProfilesConfiguration { get; set; }
    }
}
