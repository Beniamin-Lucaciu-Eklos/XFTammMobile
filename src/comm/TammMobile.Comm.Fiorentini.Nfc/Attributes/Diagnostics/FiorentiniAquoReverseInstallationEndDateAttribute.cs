using System;
using TammMobile.Comm.Fiorentini.Nfc.SSMAquo.Helpers;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes.Events
{
    public class FiorentiniAquoReverseInstallationEndDateAttribute : FiorentiniAquoAttribute<DateTime?>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.REVERSE_INSTALLATION_INFO };

        public FiorentiniAquoReverseInstallationEndDateAttribute(ITMDevice device)
            : base(0x4D, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FiorentiniAquoReverseInstallationEndDateAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            byte[] datetime = (byte[])value;

            SetValue(FiorentiniAquoHelper.SafeConvertByteArrayValueToDateTime(datetime));
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.Water.ReverseInstallationEventEndDate.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Water.ReverseInstallationEventEndDate.Invalidate(exInvalidate);
        }
    }
}