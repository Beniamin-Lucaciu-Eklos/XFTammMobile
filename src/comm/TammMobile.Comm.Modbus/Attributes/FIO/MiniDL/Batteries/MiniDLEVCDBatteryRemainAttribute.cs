using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL.Batteries
{
    public class MiniDLEVCDBatteryRemainAttribute : MiniDLBatteryRemainBaseAttribute
    {
        public MiniDLEVCDBatteryRemainAttribute(IDevice device)
            : base(240, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLEVCDBatteryRemainAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(ITMDeviceData valuesForReading)
        {
            long valueInSeconds = ValueInSecondsByFirmwareVersion(valuesForReading);
            valuesForReading.Battery0.SetValue(new BatteryInfo(new EstimatedSeconds(valueInSeconds)), ValueException);
        }

        protected override void InvalidateReading(ValueException exInvalidate, ITMDeviceData valuesForReading)
        {
            valuesForReading.Battery0.Invalidate(exInvalidate);
        }
    }
}