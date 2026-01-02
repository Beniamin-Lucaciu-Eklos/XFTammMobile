using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Devices.Security
{
    public static class DeviceSecurityKeysV1EnelTwoBeatMappingHelper
    {
        public static string MapToRemoteReadingId(DeviceSecurityKeysV1Filters filters)
        {
            filters = filters ?? new DeviceSecurityKeysV1Filters();

            string deviceSerialNumber = filters.DeviceSerialNumber.IsApplicable() && filters.DeviceSerialNumber.Mode == TrnFilterMode.Equal ? filters.DeviceSerialNumber.Value : (filters.RemoteReadingId.IsApplicable() && filters.RemoteReadingId.Mode == TrnFilterMode.Equal ? filters.RemoteReadingId.Value : null);

            return deviceSerialNumber;
        }

        public static string MapToRemoteReadingId(string deviceSerialNumber, string protocolCode)
        {
            return deviceSerialNumber;
        }
    }
}
