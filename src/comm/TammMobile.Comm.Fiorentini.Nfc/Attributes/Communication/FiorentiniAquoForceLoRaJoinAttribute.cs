using TammMobile.Core.Devices;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes.Communication
{
    public class FiorentiniAquoForceLoRaJoinAttribute : FiorentiniAquoAttribute<byte>
    {
        private static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.FORCE_LORA_JOIN };

        public FiorentiniAquoForceLoRaJoinAttribute(ITMDevice device)
            : base(0x94, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FiorentiniAquoForceLoRaJoinAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
        }
    }
}
