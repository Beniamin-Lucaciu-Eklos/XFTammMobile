using TammMobile.Comm.Dlms.Attributes.UniTS.General;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.DLMS.Attributes.UniTSGatewayDigicom.General
{
    public class CurrentDiagnosticsForUniTSDigicomGatewayAttribute : CurrentDiagnosticsForUniTSGatewaysAttribute
    {
        protected static readonly new TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS_DIGICOM_GATEWAY };

        public CurrentDiagnosticsForUniTSDigicomGatewayAttribute(ITMDevice device)
            : base(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(CurrentDiagnosticsForUniTSDigicomGatewayAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            ushort rawValue = (ushort)value;
            AcquireRawValue(rawValue);
        }
    }
}