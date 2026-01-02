using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.Communication
{
    public abstract class IEC21MetersitAPNAttribute : IEC2116BytesRegistriesAttribute
    {
        protected IEC21MetersitAPNAttribute(string register, string registerArgument, ITMDevice device, params TammDeviceFieldModelParam[] modelParams)
            : this(register, registerArgument, DefaultRegistersCount, device, modelParams)
        {
        }

        protected IEC21MetersitAPNAttribute(string register, int registersCount, ITMDevice device, params TammDeviceFieldModelParam[] modelParams)
            : this(register, DefaultRegisterArgument, registersCount, device, modelParams)
        {
        }

        protected IEC21MetersitAPNAttribute(string register, string registerArgument, int registersCount, ITMDevice device, params TammDeviceFieldModelParam[] modelParams)
            : base(register, registerArgument, registersCount, device, modelParams)
        {
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            string[] value = BuildRawValueFor16BytesRegistries(valuesForWriting.Apn.Value);

            SetValue(value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.Apn.SetValue(string.Join("", Value), ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.Apn.SetValue(valuesForWriting.Apn.Value, valuesForWriting.Apn.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Apn.Invalidate(exInvalidate);
        }
    }
}