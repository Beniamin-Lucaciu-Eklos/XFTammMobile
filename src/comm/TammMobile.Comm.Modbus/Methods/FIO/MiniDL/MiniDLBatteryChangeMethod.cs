using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Comm.Modbus.Types.FIO.MiniDL;
using System.Globalization;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Modbus.Methods.FIO.MiniDL
{
    public class MiniDLBatteryChangeMethod : MiniDLMasterCommandMethod
    {
        public MiniDLBatteryChangeMethod(IDevice device)
            : base(device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLBatteryChangeMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            BatteryChangeSettings settings = valuesForWriting.BatteryChangeSettings.Value;

            if (settings.ContainsKey(TMDeviceBattery.M1) && settings[TMDeviceBattery.M1].Authorization)
                SetValue((ushort)MiniDLCommandValue.EVCDBatteryChange);
            else if (settings.ContainsKey(TMDeviceBattery.M4) && settings[TMDeviceBattery.M4].Authorization)
            {
                if (settings[TMDeviceBattery.M4].BatteryType == BatteryType.Single)
                    SetValue((ushort)MiniDLCommandValue.ModemBatteryChange1);
                else
                    SetValue((ushort)MiniDLCommandValue.ModemBatteryChange2);
            }
            else
                throw new ArgumentException("BatteryChange settings not specified");
        }
    }
}