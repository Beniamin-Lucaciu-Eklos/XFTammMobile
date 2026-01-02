using TammMobile.Core.Devices;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes.Communication
{
    public class FiorentiniAquoEnableWMbusCommand : FiorentiniAquoAttribute<bool>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.WMBUS_RADIO_MODULE };

        public FiorentiniAquoEnableWMbusCommand(ITMDevice device)
            : base(0x86, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FiorentiniAquoEnableWMbusCommand), SupportedModelParams);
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
            valuesForReading.Water.WMbusRadioModuleEnabled.SetValue(true, ValueException);
        }
    }
}
