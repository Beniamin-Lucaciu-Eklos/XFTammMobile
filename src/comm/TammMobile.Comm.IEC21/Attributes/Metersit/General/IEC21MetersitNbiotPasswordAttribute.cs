using System.Globalization;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.General
{
    public class IEC21MetersitNbiotPasswordAttribute : IEC2116BytesRegistriesAttribute
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.APN_PWD_METERSIT_NBIOT };

        public IEC21MetersitNbiotPasswordAttribute(ITMDevice device)
            : base("4220", registersCount: 2, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitNbiotPasswordAttribute), SupportedModelParams);
        }

        public override IEC21TypedValue TypedValue
        {
            get
            {
                IEC21TypedValue tv = new IEC21TypedValue();

                for (int i = 0; i < RegistersCount; i++)
                {
                    var registerNumber = int.Parse(Register, CultureInfo.InvariantCulture) + i;
                    tv.Add(registerNumber.ToString(CultureInfo.InvariantCulture), Value[i]);
                }
                return tv;
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            string[] value = BuildRawValueFor16BytesRegistries(valuesForWriting.Password.Value);

            SetValue(value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.Password.SetValue(string.Join(string.Empty, Value), ValueException);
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
