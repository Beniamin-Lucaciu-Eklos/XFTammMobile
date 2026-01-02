using System;
using System.Globalization;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.Communication
{
    public class IEC21MetersitPM1RandomisationOffsetAttribute : IEC21TMDeviceField<TimeSpan>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.RF_WAKE_UP_RANDOMISATION_START_INTERVAL };

        public IEC21MetersitPM1RandomisationOffsetAttribute(ITMDevice device)
            : base("7613", "1", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitPM1RandomisationOffsetAttribute), SupportedModelParams);
        }

        public override IEC21TypedValue TypedValue => GetTypedValue();

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.PM1RandomAwakeningTime.Value.Value);
        }

        protected override void OnAcquireValue(string[] value)
        {
            int intVal = value[0].TryParseAsInt() ?? 0;

            int min = intVal / 60;

            int hour = min / 60;

            min = (intVal - hour * 3600) / 60;

            SetValue(new TimeSpan(hour, min, 0));
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.PM1RandomAwakeningTime.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.PM1RandomAwakeningTime.SetValue(valuesForWriting.PM1RandomAwakeningTime.Value, valuesForWriting.PM1RandomAwakeningTime.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.PM1RandomAwakeningTime.Invalidate(exInvalidate);
        }

        public override TimeSpan Value { get; protected set; }

        private IEC21TypedValue GetTypedValue()
        {
            int seconds = (Value.Hours * 3600) + (Value.Minutes * 60);

            return new IEC21TypedValue() { { Register, seconds.ToString(CultureInfo.InvariantCulture) } };
        }
    }
}
