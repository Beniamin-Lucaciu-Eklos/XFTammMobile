using System;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.Hourly
{
    public class InternalTammMobileHourlyLoadProfileRawDataV1 : TammMobileHourlyLoadProfileRawDataV1
    {
        public DateTime ReceivingDate { get; set; }

        public MdmExternalDataSource Source { get; set; }
    }
}
