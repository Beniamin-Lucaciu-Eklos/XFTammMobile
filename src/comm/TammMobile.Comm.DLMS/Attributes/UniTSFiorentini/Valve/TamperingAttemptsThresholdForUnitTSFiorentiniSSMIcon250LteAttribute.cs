using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSFiorentini.Valve
{
    public class TamperingAttemptsThresholdForUnitTSFiorentiniSSMIcon250LteAttribute : DLMSUIntAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.VALVE_TAMPERING_ATTEMPTS_THRESHOLD_FIORENTINI_SSM_ICON250_LTE };

        public TamperingAttemptsThresholdForUnitTSFiorentiniSSMIcon250LteAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 94, 39, 25, 255 }, 21, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(TamperingAttemptsThresholdForUnitTSFiorentiniSSMIcon250LteAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue { get { return new Tsm.Dlms.Type.DlmsArray(new Tsm.Dlms.Type.DlmsData[] { new Tsm.Dlms.Type.DlmsDoubleLongUnsigned(this.Value) }); } }

        protected override void OnAcquireValue(object value)
        {
            Tsm.Dlms.Type.DlmsData[] dlmsData = ((object[])value) as Tsm.Dlms.Type.DlmsData[];
            base.OnAcquireValue(dlmsData[0].Value);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.ValveTamperingAttemptsThreshold.Value ?? 0);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.ValveTamperingAttemptsThreshold.SetValue(Value != 0 ? Value : (uint?)null, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.ValveTamperingAttemptsThreshold.SetValue(valuesForWriting.ValveTamperingAttemptsThreshold.Value, valuesForWriting.ValveTamperingAttemptsThreshold.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ValveTamperingAttemptsThreshold.Invalidate(exInvalidate);
        }
    }
}