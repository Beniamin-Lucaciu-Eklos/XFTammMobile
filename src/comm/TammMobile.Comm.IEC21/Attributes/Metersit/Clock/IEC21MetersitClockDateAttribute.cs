using System;
using TammMobile.Core.Devices;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.Clock
{
    public class IEC21MetersitClockDateAttribute : IEC21TMDeviceField<DateTime>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.CLOCK_DATE_TIME };

        public IEC21MetersitClockDateAttribute(ITMDevice device) 
            : base("7", "1", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitClockDateAttribute), SupportedModelParams);
        }

        public override DateTime Value { get; protected set; }

        protected override void OnAcquireValue(string[] value)
        {
            //TODO: set value
        }
    }
}
