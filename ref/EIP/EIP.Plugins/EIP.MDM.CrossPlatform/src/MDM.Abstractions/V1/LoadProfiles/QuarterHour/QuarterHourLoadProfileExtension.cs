using System;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.QuarterHour
{
    public static class QuarterHourLoadProfileExtension
    {
        public static InternalDeviceLoadProfileForProcessingV1 ToDeviceLoadProfileForProcessing(this InternalQuarterHourLoadProfileRawDataV1 loadProfile, string companyId, string deviceId, Guid? hesTicket)
        {
            var deviceLoadProfile = new InternalDeviceLoadProfileForProcessingV1()
            {
                HesTicket = hesTicket,
                LoadProfile = loadProfile,
                CompanyId = companyId,
                DeviceId = deviceId,
            };

            return deviceLoadProfile;
        }
    }
}
