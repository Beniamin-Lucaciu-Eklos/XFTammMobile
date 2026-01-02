using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.DlmsBase.General
{
    public abstract class StartOfConventionalGasDayBaseAttribute : DLMSTimeAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.GAS_HOD };

        public StartOfConventionalGasDayBaseAttribute(DLMSDateTimeProtocolMode protocolMode, byte[] obis, ushort classId, byte id, ITMDevice device)
            : this(protocolMode, obis, classId, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public StartOfConventionalGasDayBaseAttribute(DLMSDateTimeProtocolMode protocolMode, byte[] obis, ushort classId, byte id, ITMDevice device,
                                                        MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(protocolMode, obis, classId, id, device, microOpeParam, modelParams)
        {
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.StartOfConventionalGasDay.Value.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.StartOfConventionalGasDay.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.StartOfConventionalGasDay.SetValue(valuesForWriting.StartOfConventionalGasDay.Value, valuesForWriting.StartOfConventionalGasDay.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.StartOfConventionalGasDay.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return DLMSDescriptionsHelper.GetValueAsString(values.StartOfConventionalGasDay.Value);
        }
    }
}