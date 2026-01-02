using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Activities;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;

namespace TammMobile.Comm.Modbus
{
    public static class ModbusOperationMapResolver
    {
        public static TMDeviceOperationMap DoIt(DeviceModelKind modelKind)
        {
            switch (modelKind)
            {
                case DeviceModelKind.FiorentiniExplorerMiniDL:
                case DeviceModelKind.FiorentiniExplorerMiniEvcd:
                    return MiniDLDeviceOperationMap.Instance;

                default:
                    throw new NotImplementedException("No Modbus map available for " + modelKind.ToString());
            }
        }
    }
}
