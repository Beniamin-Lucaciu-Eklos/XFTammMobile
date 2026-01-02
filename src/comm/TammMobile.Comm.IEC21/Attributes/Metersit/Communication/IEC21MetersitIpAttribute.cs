using System.Text;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.Communication
{
    public abstract class IEC21MetersitIpAttribute : IEC2116BytesRegistriesAttribute
    {
        protected IEC21MetersitIpAttribute(string register, string registerArgument, ITMDevice device, params TammDeviceFieldModelParam[] modelParams)
            : this(register, registerArgument, DefaultRegistersCount, device, modelParams)
        {
        }

        protected IEC21MetersitIpAttribute(string register, int registersCount, ITMDevice device, params TammDeviceFieldModelParam[] modelParams)
            : this(register, DefaultRegisterArgument, registersCount, device, modelParams)
        {
        }

        protected IEC21MetersitIpAttribute(string register, string registerArgument, int registersCount, ITMDevice device, params TammDeviceFieldModelParam[] modelParams)
            : base(register, registerArgument, registersCount, device, modelParams)
        {
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            string[] value = BuildRawValueFor16BytesRegistries(valuesForWriting.IPAddress.Value);

            SetValue(value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            var sb = new StringBuilder();
            foreach (var value in Value)
                sb.Append(value);

            valuesForReading.IPAddress.SetValue(sb.ToString(), ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.IPAddress.SetValue(valuesForWriting.IPAddress.Value, valuesForWriting.IPAddress.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.IPAddress.Invalidate(exInvalidate);
        }
    }
}