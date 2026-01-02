using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.Communication
{
    public abstract class IEC21MetersitPushSchedulerBaseExecutionTimeAttribute : IEC21TMDeviceField<IEC21PushSchedulerExecutionTime>
    {
        protected IEC21MetersitPushSchedulerBaseExecutionTimeAttribute(string register, ITMDevice device, params TammDeviceFieldModelParam[] modelParams)
            : base(register, "1", device, modelParams)
        {
        }

        protected override void OnAcquireValue(string[] value)
        {
            var normalizeValue = value[0].RemoveNullTerminator();

            var ps = new IEC21PushSchedulerExecutionTime(normalizeValue);

            SetValue(ps);
        }

        public override IEC21TypedValue TypedValue => new IEC21TypedValue() { { Register, Value.GetStringTypedValue() } };

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            var value = new IEC21PushSchedulerExecutionTime(GetValueForWriting(valuesForWriting).Value);

            SetValue(value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            GetValueForReading(valuesForReading).SetValue(Value.ExecutionTime, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            GetValueForReading(valuesForReading).SetValue(GetValueForWriting(valuesForWriting).Value);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            GetValueForReading(valuesForReading).Invalidate(exInvalidate);
        }

        protected abstract IDeviceValue<PushSchedulerExecutionTime> GetValueForReading(IDeviceValues valuesForReading);

        protected abstract IDeviceValue<PushSchedulerExecutionTime> GetValueForWriting(IDeviceValues valuesForWriting);

        public override IEC21PushSchedulerExecutionTime Value { get; protected set; }
    }
}
