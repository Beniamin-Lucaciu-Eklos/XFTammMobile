using SACObjects.Communications.Devices;
using System.Collections.Generic;

namespace SACObjects.Communications
{
    //TODO [SAC_SHARED] to be registered as Singleton ModemPoolManagerProxy
    public interface IModemPoolManager
    {
        List<ModemDeviceConfData> ModemDevicesConfDataList { get; }

        List<SMSFileDeviceConfData> SmsFileDevicesConfDataList { get; }

        List<AdaModuleDeviceConfData> AdaModuleDevicesConfDataList { get; }
    }
}
