using TammMobile.Comm.Dlms.Attributes;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.DLMS.Attributes.UniTS.Readings.Enrolling
{
    public class BlackListDevicesEntriesInUseForUniTSGatewayAttribute : DLMSNumericAttribute<uint>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.BLACK_LIST_DEVICES_DOWNLOADABLE_RECORDS };

        public BlackListDevicesEntriesInUseForUniTSGatewayAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 21, 0, 3, 255 }, 7, 7, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(BlackListDevicesEntriesInUseForUniTSGatewayAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.BlackListDevicesDownloadableRecords.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.BlackListDevicesDownloadableRecords.Invalidate(exInvalidate);
        }
    }
}
