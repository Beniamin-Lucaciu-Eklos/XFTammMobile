using SACObjects.Communications;
using SACObjects.Communications.Devices;
using System.Collections.Generic;

namespace TammMobile.Comm.Shared.Sac;

public class TMSacModemPoolManagerProxy : IModemPoolManager
{
    public List<ModemDeviceConfData> ModemDevicesConfDataList => null;

    public List<SMSFileDeviceConfData> SmsFileDevicesConfDataList => null;

    public List<AdaModuleDeviceConfData> AdaModuleDevicesConfDataList => null;
}
