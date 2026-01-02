using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.Tamm.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Janz.Events
{
    public class PowerQualityEventEntriesInUseForJanzAttribute : DLMSNumericAttribute<uint>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.POWER_FAILURES_EVENT_ENTRIES_IN_USE };

        public PowerQualityEventEntriesInUseForJanzAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 99, 98, 5, 255 }, 7, 7, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PowerQualityEventEntriesInUseForJanzAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.PowerQualityEventEntriesInUse.SetValue(Value, ValueException);
        }

        protected override void InvalidateReading(TammValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.PowerQualityEventEntriesInUse.Invalidate(exInvalidate);
        }
    }
}