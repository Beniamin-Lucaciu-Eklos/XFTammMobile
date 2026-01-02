using System.Globalization;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.Clock
{
    public class IEC21MetersitClockDaylightSavingsEnabledAttribute : IEC21TMDeviceField<bool>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.AUTO_DLS };

        public IEC21MetersitClockDaylightSavingsEnabledAttribute(ITMDevice device)
            : base("20", 3, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitClockDaylightSavingsEnabledAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(string[] value)
        {
            Value = value[2].Contains("1"); //la documentazione parla di 0/1, leggendo viene 0100 o 0000, nel dubbio che vari con le versione fw cerchiamo la presenza di 1
        }

        public override IEC21TypedValue TypedValue
        {
            get
            {
                int registerNumber = int.Parse(Register, CultureInfo.InvariantCulture) + 2;
                var tv = new IEC21TypedValue();
                tv.Add(registerNumber.ToString(CultureInfo.InvariantCulture), Value ? "1" : "0"); //anche se alla lettura torna 0000 o 01000  gli va bene, come da documentazione, 0 o 1
                return tv;
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.DaylightSavingsEnabled.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.DaylightSavingsEnabled.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.DaylightSavingsEnabled.SetValue(valuesForWriting.DaylightSavingsEnabled.Value, valuesForWriting.DaylightSavingsEnabled.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.DaylightSavingsEnabled.Invalidate(exInvalidate);
        }

        public override bool Value { get; protected set; }
    }
}