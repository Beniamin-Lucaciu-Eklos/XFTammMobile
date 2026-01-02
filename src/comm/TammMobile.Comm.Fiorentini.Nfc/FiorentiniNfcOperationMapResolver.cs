using System;
using TammMobile.Comm.Fiorentini.Nfc.SSMAquo.Maps;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices.Models;

namespace TammMobile.Comm.Fiorentini.Nfc.SSMAquo
{
    public static class FiorentiniNfcOperationMapResolver
    {
        public static DeviceOperationMap DoIt(DeviceModelKind modelKind)
        {
            switch (modelKind)
            {
                case DeviceModelKind.FiorentiniSsmAquoEv:
                case DeviceModelKind.FiorentiniAquoLora:
                case DeviceModelKind.FiorentiniAquoNBIoT:
                    return FiorentiniAquoDeviceOperationMap.Instance;

                default:
                    throw new NotImplementedException();
            }
        }
    }
}
