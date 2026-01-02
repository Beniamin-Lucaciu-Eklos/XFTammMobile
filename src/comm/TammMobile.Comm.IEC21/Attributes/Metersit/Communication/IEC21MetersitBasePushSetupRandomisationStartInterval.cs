using System;
using System.Globalization;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.Communication
{
    public abstract class IEC21MetersitBasePushSetupRandomisationStartInterval : IEC21TMDeviceField<TimeSpan>
    {
        protected IEC21MetersitBasePushSetupRandomisationStartInterval(string register, ITMDevice device, params TammDeviceFieldModelParam[] modelParams)
            : base(register, "1", device, modelParams)
        {
        }

        public override IEC21TypedValue TypedValue => GetTypedValue();

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            var interval = GetValueForWriting(valuesForWriting).Value;

            SetValue(interval.Value);
        }

        protected override void OnAcquireValue(string[] value)
        {
            int seconds = value[0].TryParseAsInt() ?? 0;

            TimeSpan time = TimeSpan.FromSeconds(seconds);

            SetValue(time);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            GetValueForReading(valuesForReading)?.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            GetValueForReading(valuesForReading).SetValue(GetValueForWriting(valuesForWriting)?.Value);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            GetValueForReading(valuesForReading).Invalidate(exInvalidate);
        }

        public override TimeSpan Value { get; protected set; }

        protected abstract IDeviceValue<TimeSpan?> GetValueForReading(IDeviceValues valuesForReading);

        protected abstract IDeviceValue<TimeSpan?> GetValueForWriting(IDeviceValues valuesForWriting);

        private IEC21TypedValue GetTypedValue()
        {
            int seconds = (Value.Hours * 3600) + (Value.Minutes * 60);

            return new IEC21TypedValue() { { Register, seconds.ToString(CultureInfo.InvariantCulture) } };
        }
    }
}
