using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.IEC21Base
{
    public abstract class IECSerialNumberAttribute : IEC21StringAttribute
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.SERIAL_NUMBER };

        protected IECSerialNumberAttribute(string register, ITMDevice device)
            : base(register, device, SupportedModelParams)
        {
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
