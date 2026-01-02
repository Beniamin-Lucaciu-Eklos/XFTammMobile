using System;
using TammMobile.Comm.Fiorentini.Nfc.SSMAquo.Helpers;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes.Events
{
    public class FiorentiniAquoIceEventEndDateAttribute : FiorentiniAquoAttribute<DateTime?>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.ICE_INFO };

        public FiorentiniAquoIceEventEndDateAttribute(ITMDevice device)
            : base(0x4C, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FiorentiniAquoIceEventEndDateAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            byte[] datetime = (byte[])value;

            SetValue(FiorentiniAquoHelper.SafeConvertByteArrayValueToDateTime(datetime));
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.Water.IceEventEndDate.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Water.IceEventEndDate.Invalidate(exInvalidate);
        }
    }
}