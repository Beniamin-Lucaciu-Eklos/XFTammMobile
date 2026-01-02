using TammMobile.Core.Devices;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes.Communication
{
    public class FiorentiniAquoEnableLoRaCommand : FiorentiniAquoAttribute<bool>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.LORA_RADIO_MODULE };

        public FiorentiniAquoEnableLoRaCommand(ITMDevice device)
            : base(0x94, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FiorentiniAquoEnableLoRaCommand), SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            SetValue(true);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(true);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.Water.LoRaRadioModuleEnabled.SetValue(true, ValueException);
        }
    }
}