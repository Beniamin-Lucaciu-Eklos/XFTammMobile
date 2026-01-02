using System;
using TammMobile.Comm.Fiorentini.Nfc.SSMAquo.Helpers;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes.Events
{
    public class FiorentiniAquoIceEventStartDateAttribute : FiorentiniAquoAttribute<DateTime?>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.ICE_INFO };

        public FiorentiniAquoIceEventStartDateAttribute(ITMDevice device)
            : base(0x3E, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FiorentiniAquoIceEventStartDateAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            byte[] datetime = (byte[])value;

            SetValue(FiorentiniAquoHelper.SafeConvertByteArrayValueToDateTime(datetime));
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.Water.IceEventStartDate.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Water.IceEventStartDate.Invalidate(exInvalidate);
        }
    }
}