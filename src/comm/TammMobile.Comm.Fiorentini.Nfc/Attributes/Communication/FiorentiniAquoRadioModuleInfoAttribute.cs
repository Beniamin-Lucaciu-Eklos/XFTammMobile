using TammMobile.Core.Devices;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes.Communication
{
    public class FiorentiniAquoRadioModuleInfoAttribute : FiorentiniAquoAttribute<byte[]>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.RADIO_INFO_FIORENTINI_AQUO };

        public FiorentiniAquoRadioModuleInfoAttribute(ITMDevice device)
            : base(0x55, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FiorentiniAquoRadioModuleInfoAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            var values = (byte[])value;

            SetValue(values);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.Water.LoRaRssi.SetValue(Value[0]);
            valuesForReading.Water.LoRaSpreadingFactor.SetValue(Value[1]);
        }
    }
}
