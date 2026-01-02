using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Cewe.General
{
    public class IEC21CeweSerialNumberAttribute : IEC21StringAttribute
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.SERIAL_NUMBER };

        public IEC21CeweSerialNumberAttribute(ITMDevice device)
            : base("108700", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21CeweSerialNumberAttribute), SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.SerialNumber.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.SerialNumber.Invalidate(exInvalidate);
        }
    }
}