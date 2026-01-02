using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.General
{
    public abstract class IEC21MetersitUsernameAttribute : IEC21StringAttribute
    {

        public IEC21MetersitUsernameAttribute(string register, ITMDevice device, params TammDeviceFieldModelParam[] modelParams)
            :base(register, device, modelParams) 
        { 
        }

        public override IEC21TypedValue TypedValue => new IEC21TypedValue() { { Register, Value } };

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.Username.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.Username.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.Username.SetValue(valuesForWriting.Username.Value, valuesForWriting.Username.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Username.Invalidate(exInvalidate);
        }
    }
}