using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.Tamm.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Janz.Billing
{
    public class LoadProfilePeriod1CapturePeriodForJanzAttribute : DLMSUIntAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.LOAD_PROFILE_PERIOD };

        public LoadProfilePeriod1CapturePeriodForJanzAttribute(ITMDevice device)
            : base(new byte[] { 1, 0, 99, 1, 0, 255 }, 7, 4, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(LoadProfilePeriod1CapturePeriodForJanzAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.TraceLoadProfilePeriod.SetValue(Value, ValueException);
        }

        protected override void InvalidateReading(TammValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.TraceLoadProfilePeriod.Invalidate(exInvalidate);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.TraceLoadProfilePeriod.Value.Value);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.TraceLoadProfilePeriod.SetValue(valuesForWriting.TraceLoadProfilePeriod.Value, valuesForWriting.TraceLoadProfilePeriod.ValueException);
        }
    }
}