using TammMobile.Comm.Dlms.Methods.UniTS.Valve;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsm;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Methods.LLSCP.Janz
{
    public class ValveReconnectForJanzMethod: ValveReconnectForUniTSMethod
    {
        public ValveReconnectForJanzMethod(ITMDevice device)
            : base(device)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ValveReconnectForJanzMethod), SupportedMicroOpeParam, SupportedModelParams);
        }        

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.ValveControlState.SetValue(ValveControlStateValue.Connected);
            valuesForReading.ValveState.SetValue(true);
        }
    }
}
