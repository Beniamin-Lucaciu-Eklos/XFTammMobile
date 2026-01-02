using TammMobile.Comm.Dlms.Attributes;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.DLMS.Attributes.UniTS.Readings.Enrolling
{
    public class EnrolledDetectedListProfileEntriesForUniTSGatewayAttribute : DLMSNumericAttribute<uint>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.ENROLLED_DETECTED_LIST_STORAGE_MAX_DEPTH };

        public EnrolledDetectedListProfileEntriesForUniTSGatewayAttribute(ITMDevice device)
            : base(new byte[] { 0, 1, 21, 0, 1, 255 }, 7, 8, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(EnrolledDetectedListProfileEntriesForUniTSGatewayAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.EnrolledDetectedListEntriesCount.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.EnrolledDetectedListEntriesCount.Invalidate(exInvalidate);
        }
    }
}
