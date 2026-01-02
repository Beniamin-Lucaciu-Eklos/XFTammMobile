using System;
using System.Globalization;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Siemens.Clock
{
    public class IECSiemensClockDateAttribute : IEC21TMDeviceField<DateTime>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.CLOCK_DATE };

        public IECSiemensClockDateAttribute(ITMDevice device)
            : base("0A20", "1", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IECSiemensClockDateAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(string[] value)
        {
            //YYMMDD
            int year = Convert.ToInt32(value[0].Substring(0, 2), CultureInfo.InvariantCulture) + 2000;
            int month = Convert.ToInt32(value[0].Substring(2, 2), CultureInfo.InvariantCulture);
            int day = Convert.ToInt32(value[0].Substring(4, 2), CultureInfo.InvariantCulture);
            Value = new DateTime(year, month, day);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.LocalDateTime.Value);
        }

        public override IEC21TypedValue TypedValue
        {
            get
            {
                string dt = (Value.Year - 2000).ToString() +
                             Value.Month.ToString("00") +
                             Value.Day.ToString("00");

                IEC21TypedValue tv = new IEC21TypedValue();
                tv.Add(Register, dt);

                return tv;
            }
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.LocalDateTime.SetValue(Value, this.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.LocalDateTime.Invalidate(exInvalidate);
        }

        public override DateTime Value { get; protected set; }
    }
}
