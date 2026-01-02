using System;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.DlmsBase.General
{
    public abstract class PushSetupBaseRandomisationStartIntervalForUniTS12Attribute : DLMSTimeAttribute
    {
        public PushSetupBaseRandomisationStartIntervalForUniTS12Attribute
            (byte[] obis, ushort classID, byte id, ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(DLMSDateTimeProtocolMode.AsSecondsInUShort, obis, classID, id, device, microOpeParam, modelParams)
        {
        }

        public abstract IDeviceValue<TimeSpan?> GetRandomAwakeningTime(IDeviceValues values, bool forWriting);

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            var value = GetRandomAwakeningTime(valuesForWriting, true);
            TimeSpan tsRandomStart = value.Value is not null ? value.Value.Value : TimeSpan.Zero;
            SetValue(tsRandomStart);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            GetRandomAwakeningTime(valuesForReading, false).SetValue(this.IsValid ? this.Value : (TimeSpan?)null, this.ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            var readPM1RandomAwakeningTime = GetRandomAwakeningTime(valuesForReading, false);
            var writePM1RandomAwakeningTime = GetRandomAwakeningTime(valuesForWriting, true);

            readPM1RandomAwakeningTime.SetValue(writePM1RandomAwakeningTime.Value, writePM1RandomAwakeningTime.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            GetRandomAwakeningTime(valuesForReading, false).Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return DLMSDescriptionsHelper.GetValueAsString(GetRandomAwakeningTime(values, false).Value);
        }
    }
}