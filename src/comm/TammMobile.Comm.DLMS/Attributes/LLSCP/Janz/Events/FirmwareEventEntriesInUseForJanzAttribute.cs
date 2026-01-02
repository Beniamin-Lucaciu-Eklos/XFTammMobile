using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.Tamm.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Janz.Events
{
    public class FirmwareEventEntriesInUseForJanzAttribute : DLMSNumericAttribute<uint>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.FIRMWARE_EVENT_ENTRIES_IN_USE };

        public FirmwareEventEntriesInUseForJanzAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 99, 98, 4, 255 }, 7, 7, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FirmwareEventEntriesInUseForJanzAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.FirmwareEventEntriesInUse.SetValue(Value, ValueException);
        }

        protected override void InvalidateReading(TammValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.FirmwareEventEntriesInUse.Invalidate(exInvalidate);
        }
    }
}