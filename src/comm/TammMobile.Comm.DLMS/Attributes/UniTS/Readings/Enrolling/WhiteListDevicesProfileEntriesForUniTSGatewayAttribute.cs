using TammMobile.Comm.Dlms.Attributes;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.DLMS.Attributes.UniTS.Readings.Enrolling
{
    public class WhiteListDevicesProfileEntriesForUniTSGatewayAttribute : DLMSNumericAttribute<uint>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.WHITE_LIST_DEVICES_STORAGE_MAX_DEPTH };

        public WhiteListDevicesProfileEntriesForUniTSGatewayAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 21, 0, 2, 255 }, 7, 8, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(WhiteListDevicesProfileEntriesForUniTSGatewayAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.WhiteListDevicesEntriesCount.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.WhiteListDevicesEntriesCount.Invalidate(exInvalidate);
        }
    }
}
