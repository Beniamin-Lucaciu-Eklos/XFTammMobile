using System;
using System.Globalization;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Firmware;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using static System.FormattableString;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Actaris.Firmware
{
    public class NonMetrologicalFirmwareVersionForActarisSL7000Attribute : NonMetrologicalFirmwareVersionAttribute
    {
        protected static readonly new MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly new TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.FW_NM };

        public NonMetrologicalFirmwareVersionForActarisSL7000Attribute(ITMDevice device)
            : base(new byte[] { 0, 0, 142, 1, 1, 255 }, 1, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(NonMetrologicalFirmwareVersionForActarisSL7000Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            Tsm.Dlms.Type.DlmsData[] dlmsData = value as Tsm.Dlms.Type.DlmsData[];

            byte major = Convert.ToByte(dlmsData[0].Value, CultureInfo.InvariantCulture);
            byte minor = Convert.ToByte(dlmsData[1].Value, CultureInfo.InvariantCulture);

            SetValue(Invariant($"{major}.{minor}"));
        }
    }
}
