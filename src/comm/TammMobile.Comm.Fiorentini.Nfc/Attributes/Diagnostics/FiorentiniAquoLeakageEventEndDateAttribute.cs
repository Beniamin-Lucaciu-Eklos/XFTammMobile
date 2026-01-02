using System;
using TammMobile.Comm.Fiorentini.Nfc.SSMAquo.Helpers;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes.Events
{
    public class FiorentiniAquoLeakageEventEndDateAttribute : FiorentiniAquoAttribute<DateTime?>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.LEAKAGE_INFO };

        public FiorentiniAquoLeakageEventEndDateAttribute(ITMDevice device)
            : base(0x47, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FiorentiniAquoLeakageEventEndDateAttribute), SupportedModelParams);
        }


        protected override void OnAcquireValue(object value)
        {
            byte[] datetime = (byte[])value;

            SetValue(FiorentiniAquoHelper.SafeConvertByteArrayValueToDateTime(datetime));
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.Water.LeakageEventEndDate.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Water.LeakageEventEndDate.Invalidate(exInvalidate);
        }
    }
}