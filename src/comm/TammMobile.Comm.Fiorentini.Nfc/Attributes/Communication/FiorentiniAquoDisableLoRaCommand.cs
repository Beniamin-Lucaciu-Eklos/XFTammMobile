using TammMobile.Core.Devices;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes.Communication
{
    public class FiorentiniAquoDisableLoRaCommand : FiorentiniAquoAttribute<bool>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.LORA_RADIO_MODULE };

        public FiorentiniAquoDisableLoRaCommand(ITMDevice device)
            : base(0x8C, device, SupportedModelParams)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            SetValue(false);
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FiorentiniAquoDisableLoRaCommand), SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(false);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.Water.LoRaRadioModuleEnabled.SetValue(false);
        }
    }
}
