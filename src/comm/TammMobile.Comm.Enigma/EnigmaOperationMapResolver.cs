using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Activities;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;

namespace TammMobile.Comm.Enigma
{
    public static class EnigmaOperationMapResolver
    {
        public static TMDeviceOperationMap DoIt(DeviceModelKind modelKind)
        {
            switch (modelKind)
            {
                case DeviceModelKind.TecnosystemDroneKompact:
                case DeviceModelKind.TecnosystemNext:
                default:
                    return EnigmaDeviceOperationMap.Instance;
            }
        }
    }
}
