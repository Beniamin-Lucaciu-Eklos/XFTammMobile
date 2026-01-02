using TammMobile.Core.Devices;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes.Communication
{
    public class FiorentiniAquoPushNBIoTAttribute : FiorentiniAquoAttribute<bool>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.PUSH_NBIOT_FIORENTINI_AQUO };

        public FiorentiniAquoPushNBIoTAttribute(ITMDevice device)
            : base(0x97, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FiorentiniAquoPushNBIoTAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
        }
    }
}
