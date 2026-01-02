using TammMobile.Comm.Dlms.Types.NBioT;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSWaterTech.Communication
{
    public class PLMNForNBioTUniTSWatertechAttribute : DLMSAttribute<DLMSPlmnInfoWatertech>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.PLMN_WATERTECH_NBIOT };
        private static object[] _changeRawValue = new object[8];

        public PLMNForNBioTUniTSWatertechAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 94, 39, 58, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PLMNForNBioTUniTSWatertechAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue { get { return Value.ToDLMSStructure(); } }

        protected override void OnAcquireValue(object value)
        {
            Value = DLMSPlmnInfoWatertech.FromRawValue(value);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            var newValue = DLMSPlmnInfoWatertech.ToNewRawValue(valuesForWriting.PLMN.Value ?? 0);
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

        public override DLMSPlmnInfoWatertech Value { get; protected set; }

        public override bool IsValid { get { return ValueException is null && Value is not null; } }
    }
}
