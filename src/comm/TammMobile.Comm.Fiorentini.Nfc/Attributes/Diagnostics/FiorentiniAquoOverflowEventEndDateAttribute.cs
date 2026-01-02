using System;
using TammMobile.Comm.Fiorentini.Nfc.SSMAquo.Helpers;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes.Events
{
    public class FiorentiniAquoOverflowEventEndDateAttribute : FiorentiniAquoAttribute<DateTime?>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.OVERFLOW_INFO };

        public FiorentiniAquoOverflowEventEndDateAttribute(ITMDevice device)
            : base(0x49, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FiorentiniAquoOverflowEventEndDateAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            byte[] datetime = (byte[])value;

            SetValue(FiorentiniAquoHelper.SafeConvertByteArrayValueToDateTime(datetime));
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.Water.OverflowEventEndDate.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Water.OverflowEventEndDate.Invalidate(exInvalidate);
        }
    }
}