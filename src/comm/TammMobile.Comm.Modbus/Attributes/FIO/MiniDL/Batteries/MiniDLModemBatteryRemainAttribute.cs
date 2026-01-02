using System;
using System.Globalization;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Modbus.Attributes.FIO.MiniDL.Batteries
{
    public class MiniDLModemBatteryRemainAttribute : MiniDLBatteryRemainBaseAttribute
    {
        public MiniDLModemBatteryRemainAttribute(IDevice device)
            : base(239, device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLModemBatteryRemainAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(ITMDeviceData valuesForReading)
        {
            long valueInSeconds = ValueInSecondsByFirmwareVersion(valuesForReading);
            valuesForReading.Battery1.SetValue(new BatteryInfo(new EstimatedSeconds(valueInSeconds)), ValueException);
        }

        protected override void InvalidateReading(ValueException exInvalidate, ITMDeviceData valuesForReading)
        {
            valuesForReading.Battery1.Invalidate(exInvalidate);
        }
    }
}