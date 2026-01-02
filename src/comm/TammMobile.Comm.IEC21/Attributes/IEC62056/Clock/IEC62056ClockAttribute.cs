using System;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.IEC62056.Clock
{
    public abstract class IEC62056ClockAttribute : IEC21TMDeviceField<DateTime>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.CLOCK_DATE_TIME };

        protected IEC62056ClockAttribute(string register, char commandTypeId, ITMDevice device)
            : this(register, DefaultRegisterArgument, commandTypeId, device)
        {
        }

        protected IEC62056ClockAttribute(string register, string registerArgument, char commandTypeId, ITMDevice device)
            : base(register, registerArgument, commandTypeId, device, SupportedModelParams)
        {
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.LocalDateTime.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.LocalDateTime.Invalidate(exInvalidate);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.LocalDateTime.SetValue(valuesForWriting.LocalDateTime.Value, valuesForWriting.LocalDateTime.ValueException);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.LocalDateTime.Value);
        }

        public override DateTime Value { get; protected set; }
    }
}
