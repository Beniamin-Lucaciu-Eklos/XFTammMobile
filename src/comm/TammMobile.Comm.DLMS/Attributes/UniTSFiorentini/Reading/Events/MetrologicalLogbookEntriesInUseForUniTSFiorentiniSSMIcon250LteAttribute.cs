using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSFiorentini.Reading.Events
{
    public class MetrologicalLogbookEntriesInUseForUniTSFiorentiniSSMIcon250LteAttribute : DLMSUIntAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS_FIORENTINI_SSM_ICON250_LTE };

        public MetrologicalLogbookEntriesInUseForUniTSFiorentiniSSMIcon250LteAttribute(ITMDevice device)
            : base(new byte[] { 7, 0, 99, 98, 128, 2 }, 7, 7, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MetrologicalLogbookEntriesInUseForUniTSFiorentiniSSMIcon250LteAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.MetrologicalEventDownloadableRecords.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.MetrologicalEventDownloadableRecords.Invalidate(exInvalidate);
        }
    }
}
