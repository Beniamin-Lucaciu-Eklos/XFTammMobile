using TammMobile.Core.Devices;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes.Communication
{
    public class MonitoringCommunicationDataForAquoNBIoTAttribute : FiorentiniAquoAttribute<byte[]>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.MONITORING_COMMUNICATION_DATA };

        public MonitoringCommunicationDataForAquoNBIoTAttribute(ITMDevice device)
            : base(0x71, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MonitoringCommunicationDataForAquoNBIoTAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            byte[] arrayValue = (byte[])value;

            SetValue(arrayValue);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
        }
    }
}
