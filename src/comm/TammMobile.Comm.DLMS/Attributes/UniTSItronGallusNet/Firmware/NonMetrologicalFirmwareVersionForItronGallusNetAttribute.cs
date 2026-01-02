using System.Globalization;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Firmware;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.UniTSItronGallusNet.Firmware
{
    public class NonMetrologicalFirmwareVersionForItronGallusNetAttribute : NonMetrologicalFirmwareVersionAttribute
    {
        protected static readonly new MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly new TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.FW_NM_ITRON_GALLUS_NET };

        public NonMetrologicalFirmwareVersionForItronGallusNetAttribute(ITMDevice device)
            : base(new byte[] { 7, 1, 0, 2, 1, 255 }, 1, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(NonMetrologicalFirmwareVersionForItronGallusNetAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            byte[] byValue = (byte[])value;
            string firmwareVersion = string.Format(CultureInfo.InvariantCulture, "{000}", byValue[0]);
            if (!firmwareVersion.IsNullOrWhiteSpace())
                SetValue(firmwareVersion.PadLeft(3, '0'));
            else
                SetValue("000");
        }
    }
}