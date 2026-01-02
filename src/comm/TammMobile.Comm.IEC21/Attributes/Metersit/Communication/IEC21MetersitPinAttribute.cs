using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.Communication
{
    public abstract class IEC21MetersitPinAttribute : IEC21StringAttribute
    {
        public IEC21MetersitPinAttribute(string register, ITMDevice device, params TammDeviceFieldModelParam[] modelParams)
            : base(register, device, modelParams)
        {
        }

        public override IEC21TypedValue TypedValue
        {
            get
            {
                IEC21TypedValue tv = new IEC21TypedValue() { { Register, Value } };
                return tv;
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.SimPin.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.SimPin.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.SimPin.SetValue(valuesForWriting.SimPin.Value, valuesForWriting.SimPin.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.SimPin.Invalidate(exInvalidate);
        }
    }
}