using TammMobile.Comm.Dlms.Attributes.DlmsBase.Firmware;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.DLMS.Attributes.UniTSGatewayDigicom.Firmware
{
    public class ActivePackageForUniTSDigicomGatewaysAttribute : FirmwareVersionAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.FW_NM_DIGICOM_GATEWAY };

        public ActivePackageForUniTSDigicomGatewaysAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 0, 2, 0, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ActivePackageForUniTSDigicomGatewaysAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.NonMetrologicalFirmwareVersion.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.NonMetrologicalFirmwareVersion.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return values.NonMetrologicalFirmwareVersion.Value;
        }
    }
}
