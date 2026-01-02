using TammMobile.Core.Devices;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes.Communication
{
    public class FiorentiniAquoDisableWMbusCommand : FiorentiniAquoAttribute<bool>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.WMBUS_RADIO_MODULE };

        public FiorentiniAquoDisableWMbusCommand(ITMDevice device)
            : base(0x85, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FiorentiniAquoDisableWMbusCommand), SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            SetValue(false);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(false);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.Water.WMbusRadioModuleEnabled.SetValue(false, ValueException);
        }
    }
}
