using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSFiorentini.General
{
    public class LeakageTestParametersForUniTSFiorentiniSSMIcon250LteAttribute : DLMSUShortAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.LEAKAGE_TEST_DURATION_FIORENTINI_SSM_ICON250_LTE };

        public LeakageTestParametersForUniTSFiorentiniSSMIcon250LteAttribute(ITMDevice device)
            : base(new byte[] { 7, 128, 93, 39, 255, 54 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(LeakageTestParametersForUniTSFiorentiniSSMIcon250LteAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.LeakageTestDuration.Value is not null && valuesForWriting.LeakageTestDuration.Value.HasValue
                     ? valuesForWriting.LeakageTestDuration.Value.Value
                     : (ushort)Device.Model.LeakageTestMinDurationSec);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.LeakageTestDuration.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.LeakageTestDuration.Invalidate(exInvalidate);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.LeakageTestDuration.SetValue(valuesForWriting.LeakageTestDuration.Value, valuesForWriting.LeakageTestDuration.ValueException);
        }
    }
}
