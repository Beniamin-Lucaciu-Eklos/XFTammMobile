using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.DlmsBase.General
{
    public abstract class MeteringPointIdBaseAttribute : DLMSStringAttribute
    {
        public int MaxLength = 14;

        public MeteringPointIdBaseAttribute(byte[] obis, ushort classId, byte id, ITMDevice device, MicroOperationParam SupportedMicroOpeParam, TammDeviceFieldModelParam[] SupportedModelParams)
            : base(obis, classId, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public abstract override Tsm.Dlms.Type.DlmsData TypedValue { get; }

        protected override void OnAcquireValue(object value)
        {
            var parsedValue = ParseStringOrByteValue(value).RemoveNullTerminator();

            if (!parsedValue.IsNullOrEmpty())
                parsedValue = parsedValue.Trim().PadLeft(MaxLength, '0');

            SetValue(parsedValue);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.SupplyPointCode.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.SupplyPointCode.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.SupplyPointCode.SetValue(valuesForWriting.SupplyPointCode.Value, valuesForWriting.SupplyPointCode.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.SupplyPointCode.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return Value;
        }
    }
}