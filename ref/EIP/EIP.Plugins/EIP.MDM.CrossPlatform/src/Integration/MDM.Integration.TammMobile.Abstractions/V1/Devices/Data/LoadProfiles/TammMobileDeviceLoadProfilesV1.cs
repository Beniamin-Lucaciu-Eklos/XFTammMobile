using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Data.LoadProfiles
{
    [ExcludeFromCodeCoverage]
    public class TammMobileDeviceLoadProfilesV1
    {
        public TammMobileLoadProfilesRawContentFormat Format { get; set; }

        public Dictionary<string, object> QuarterHourSamplesCompact { get; set; }
    }
}
