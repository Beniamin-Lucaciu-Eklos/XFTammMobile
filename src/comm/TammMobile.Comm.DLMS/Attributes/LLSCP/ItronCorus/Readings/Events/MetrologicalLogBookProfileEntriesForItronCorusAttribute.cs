using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.ItronCorus.Readings.Events
{
    public class MetrologicalLogBookProfileEntriesForItronCorusAttribute : DLMSNumericAttribute<uint>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.METROLOGICAL_EVENT_STORAGE_MAX_DEPTH };

        public MetrologicalLogBookProfileEntriesForItronCorusAttribute(ITMDevice device)
            : base(new byte[] { 7, 0, 99, 99, 0, 255 }, 7, 8, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MetrologicalLogBookProfileEntriesForItronCorusAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.MetrologicalEventLogbookEntriesCount.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.MetrologicalEventLogbookEntriesCount.Invalidate(exInvalidate);
        }
    }
}
