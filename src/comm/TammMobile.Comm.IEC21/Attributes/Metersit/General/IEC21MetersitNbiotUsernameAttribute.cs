using System.Globalization;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.General
{
    public class IEC21MetersitNbiotUsernameAttribute : IEC2116BytesRegistriesAttribute
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.APN_USN_METERSIT_NBIOT };

        public IEC21MetersitNbiotUsernameAttribute(ITMDevice device)
            : base("4210", registersCount: 2, device, SupportedModelParams)
        {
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

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitNbiotUsernameAttribute), SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            string[] value = BuildRawValueFor16BytesRegistries(valuesForWriting.Username.Value);

            SetValue(value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.Username.SetValue(string.Join(string.Empty, Value), ValueException);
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
