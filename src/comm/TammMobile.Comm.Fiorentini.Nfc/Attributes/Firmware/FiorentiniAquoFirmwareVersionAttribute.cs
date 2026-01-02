using TammMobile.Core.Devices;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes.Firmware
{
    public class FiorentiniAquoFirmwareVersionAttribute : FiorentiniAquoAttribute<string>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.FW };

        public FiorentiniAquoFirmwareVersionAttribute(ITMDevice device)
            : base(0x08, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FiorentiniAquoFirmwareVersionAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            var bytes = (byte[])value;

            SetValue($"{bytes[1]}.{bytes[0]}-{bytes[3]}.{bytes[2]}");
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.FirmwareVersion.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.FirmwareVersion.Invalidate(exInvalidate);
        }
    }
}
