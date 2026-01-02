using System;
using System.Globalization;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Siemens.Clock
{
    public class IECSiemensClockTimeAttribute : IEC21TMDeviceField<DateTime>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.CLOCK_TIME };

        public IECSiemensClockTimeAttribute(ITMDevice device)
            : base("0A21", "1", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IECSiemensClockTimeAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(string[] value)
        {
            //HHmmss
            int hour = Convert.ToInt32(value[0].Substring(0, 2), CultureInfo.InvariantCulture);
            int minute = Convert.ToInt32(value[0].Substring(2, 2), CultureInfo.InvariantCulture);
            int second = Convert.ToInt32(value[0].Substring(4, 2), CultureInfo.InvariantCulture);
            Value = new DateTime(Value.Year, Value.Month, Value.Day, hour, minute, second);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            Value = new DateTime(valuesForReading.LocalDateTime.Value.Year,
                                 valuesForReading.LocalDateTime.Value.Month,
                                 valuesForReading.LocalDateTime.Value.Day,
                                 Value.Hour, Value.Minute, Value.Second);

            valuesForReading.LocalDateTime.SetValue(Value, this.ValueException);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.LocalDateTime.Value);
        }

        public override IEC21TypedValue TypedValue
        {
            get
            {
                string dt = Value.Hour.ToString("00") +
                            Value.Minute.ToString("00") +
                            Value.Second.ToString("00");

                IEC21TypedValue tv = new IEC21TypedValue();
                tv.Add(Register, dt);

                return tv;
            }
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.LocalDateTime.Invalidate(exInvalidate);
        }

        public override DateTime Value { get; protected set; }
    }
}
