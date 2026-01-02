using TammMobile.Comm.Dlms.Attributes;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.DLMS.Attributes.UniTS.Readings.Enrolling
{
    public class EnrolledDetectedListEntriesInUseForUniTSGatewayAttribute : DLMSNumericAttribute<uint>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.ENROLLED_DETECTED_LIST_DOWNLOADABLE_RECORDS };

        public EnrolledDetectedListEntriesInUseForUniTSGatewayAttribute(ITMDevice device)
            : base(new byte[] { 0, 1, 21, 0, 1, 255 }, 7, 7, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(EnrolledDetectedListEntriesInUseForUniTSGatewayAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.EnrolledDetectedListDownloadableRecords.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.EnrolledDetectedListDownloadableRecords.Invalidate(exInvalidate);
        }
    }
}
