using SACObjects.Communications;
using SACObjects.Communications.Devices;
using System.Collections.Generic;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public class ModemPoolManagerProxyFake : IModemPoolManager
{
    public List<ModemDeviceConfData> ModemDevicesConfDataList => null;

    public List<SMSFileDeviceConfData> SmsFileDevicesConfDataList => null;

    public List<AdaModuleDeviceConfData> AdaModuleDevicesConfDataList => null;
}
