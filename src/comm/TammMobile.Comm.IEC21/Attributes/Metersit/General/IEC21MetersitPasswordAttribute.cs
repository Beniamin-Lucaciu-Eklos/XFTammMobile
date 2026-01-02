using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.General
{
    public abstract class IEC21MetersitPasswordAttribute : IEC21StringAttribute
    {
        public IEC21MetersitPasswordAttribute(string register, ITMDevice device, params TammDeviceFieldModelParam[] modelParams)
            : base(register, device, modelParams)
        {
        }

        public override IEC21TypedValue TypedValue => new IEC21TypedValue() { { Register, Value } };

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.Password.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.Password.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.Password.SetValue(valuesForWriting.Password.Value, valuesForWriting.Password.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Password.Invalidate(exInvalidate);
        }
    }
}
