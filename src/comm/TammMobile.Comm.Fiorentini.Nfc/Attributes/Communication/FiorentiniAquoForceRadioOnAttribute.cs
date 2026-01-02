using TammMobile.Core.Devices;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes.Communication
{
    public class FiorentiniAquoForceRadioOnAttribute : FiorentiniAquoAttribute<byte>
    {
        private static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.FORCE_RADIO_ON };

        public FiorentiniAquoForceRadioOnAttribute(ITMDevice device)
            : base(0x96, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FiorentiniAquoForceRadioOnAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
        }
    }
}
