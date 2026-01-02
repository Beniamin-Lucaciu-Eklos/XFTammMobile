using TammMobile.Comm.Dlms.Attributes.DlmsBase.Firmware;
using TammMobile.Comm.Dlms.Attributes.LLSCP.Iskra.Helpers;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Iskra.Firmware
{
    public class NonMetrologicalFirmwareVersionForIskraMT880Attribute : NonMetrologicalFirmwareVersionAttribute
    {
        protected static readonly new MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly new TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.FW_NM };

        public NonMetrologicalFirmwareVersionForIskraMT880Attribute(ITMDevice device)
            : base(new byte[] { 1, 1, 0, 2, 0, 255 }, 1, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(NonMetrologicalFirmwareVersionForIskraMT880Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            SetValue(IskraMT880FirmwareHelper.Convert((byte[])value));
        }
    }
}
