using System;
using System.Globalization;
using TammMobile.Comm.Dlms.Attributes.UniTS.Readings.Events;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSMetersit.Reading.Events
{
    public class MetrologicalEventCounterForMetersitDnGprsAttribute : MetrologicalEventCounterForUniTSAttribute
    {
        protected static readonly new TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.METROLOGICAL_EVENT_CURRENT_COUNTER_METERSIT_GPRS_DLMS };

        public MetrologicalEventCounterForMetersitDnGprsAttribute(ITMDevice device)
            : base(device)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MetrologicalEventCounterForMetersitDnGprsAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            short lastUsedCounter = (short)((short)Convert.ToUInt16(value, CultureInfo.InvariantCulture) - 1);
            if (lastUsedCounter < 0)
                lastUsedCounter = 0;
            SetValue((ushort)lastUsedCounter);
        }
    }
}