using System;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.DlmsBase.Clock
{
    public abstract class ClockTimeZoneBaseAttribute : DLMSShortAttribute
    {
        public ClockTimeZoneBaseAttribute(byte[] obis, ushort classId, byte id, ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(obis, classId, id, device, microOpeParam, modelParams)
        {
        }

        public void SetValue(TimeSpan value)
        {
            base.SetValue((short)value.TotalMinutes);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            TimeSpan tsOffset = valuesForWriting.TimeZone.Value.ToBaseUtcOffset();
            SetValue(tsOffset);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            short tzMinutes = Value;
            KnownTimeZoneValue? knownTimeZone = tzMinutes.ToKnownTimeZone();
            valuesForReading.TimeZone.SetValue(knownTimeZone, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.TimeZone.SetValue(valuesForWriting.TimeZone.Value, valuesForWriting.TimeZone.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.TimeZone.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            KnownTimeZoneValue? knownTimeZone = this.Value.ToKnownTimeZone();
            return DLMSDescriptionsHelper.GetValueAsString(knownTimeZone is not null
                                                            ? knownTimeZone.Value.GetDbValue<KnownTimeZoneValue>()
                                                            : string.Empty, false);
        }
    }
}