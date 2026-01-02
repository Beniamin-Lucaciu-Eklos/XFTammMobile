using TammMobile.Comm.Dlms.Types.NBioT;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSSamgas.Communication
{
    public class PLMNForNBioTUniTSSamgasGen2Attribute : DLMSAttribute<DLMSPlmnInfoFiorentiniGen2>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.PLMN_SAMGAS_NBIOT_GEN2 };

        public PLMNForNBioTUniTSSamgasGen2Attribute(ITMDevice device)
            : base(new byte[] { 0, 0, 94, 39, 58, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PLMNForNBioTUniTSSamgasGen2Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue { get { return Value.ToDLMSStructure(); } }

        protected override void OnAcquireValue(object value)
        {
            Value = DLMSPlmnInfoFiorentiniGen2.FromRawValue(value);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            var newValue = DLMSPlmnInfoFiorentiniGen2.ToNewRawValue(valuesForWriting.PLMN.Value ?? 0);
            SetValue(newValue);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            TammDeviceValueException PlmnQualityException = null;

            if (Value is not null)
            {
                PlmnQualityException = ValueException ?? Value.PlmnQualityException;
                valuesForReading.PLMN.SetValue(Value.Plmn, ValueException);
            }
            else
                valuesForReading.PLMN.SetValue(null, null);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.PLMN.SetValue(valuesForWriting.PLMN.Value, valuesForWriting.PLMN.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.PLMN.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return DLMSDescriptionsHelper.GetValueAsString(values.PLMN.Value, false);
        }

        public override DLMSPlmnInfoFiorentiniGen2 Value { get; protected set; }

        public override bool IsValid { get { return ValueException is null && Value is not null; } }

    }
}

