using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Configuration
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface)]
    public class MeasurementProgrammingConfigurationV1
    {
        public List<MeasurementProgrammingElectricConfigurationV1> ElectricConfigurations { get; set; }
    }
}
