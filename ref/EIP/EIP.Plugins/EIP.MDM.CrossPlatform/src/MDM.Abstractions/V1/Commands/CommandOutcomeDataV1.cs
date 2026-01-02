using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Interruptions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.VoltageVariations;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    [ExcludeFromCodeCoverage]
    public class CommandOutcomeDataV1
    {
        public List<InternalReadingRawDataV1> Readings { get; set; }
        public List<InternalReadingRawDataV1> TammMobileReadings { get; set; }
        public List<ElectricInterruptionRawDataV1> ElectricInterruptions { get; set; }
        public List<ElectricVoltageVariationRawDataV1> ElectricVoltageVariations { get; set; }
        public List<InternalQuarterHourLoadProfileRawDataV1> QuarterHourLoadProfiles { get; set; }
        public List<InternalQuarterHourLoadProfileRawDataV1> TammMobileQuarterHourLoadProfiles { get; set; }
    }
}
