using System;
using System.Globalization;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Cewe.Clock
{
    public class IEC21CeweClockObisAttribute : IEC21TMDeviceField<DateTime>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.CLOCK_DATE_TIME };

        public IEC21CeweClockObisAttribute(ITMDevice device)
            : base("100C00", "1", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21CeweClockObisAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(string[] value)
        {
            string rawDate = value[0].Replace("(", "").Replace(")", "");
            //yyyyMMdd,HHmmss
            DateTime dtValue;
            bool b = DateTime.TryParseExact(rawDate, "yyyyMMdd,HHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out dtValue);

            if (b)
            {
                Value = dtValue;
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.LocalDateTime.Value);
        }

        public override IEC21TypedValue TypedValue
        {
            get
            {
                //DateTime -> yyyymmdd,hhmmss
                string dt = Value.Year.ToString() +
                            Value.Month.ToString("00") +
                            Value.Day.ToString("00") +
                            "," +
                            Value.Hour.ToString("00") +
                            Value.Minute.ToString("00") +
                            Value.Second.ToString("00");

                IEC21TypedValue tv = new IEC21TypedValue();
                tv.Add(Register, dt);

                return tv;
            }
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.LocalDateTime.SetValue(Value, this.ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.LocalDateTime.SetValue(valuesForWriting.LocalDateTime.Value, valuesForWriting.LocalDateTime.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.LocalDateTime.Invalidate(exInvalidate);
        }

        protected string convertToCeweIEC21DateTime(DateTime dt)
        {
            return null;
        }

        public override DateTime Value { get; protected set; }
    }
}