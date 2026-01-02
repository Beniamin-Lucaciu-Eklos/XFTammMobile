using TammMobile.Comm.Dlms.Attributes.DlmsBase.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.ItronCommon.General
{
    public class ApnForItronLLSCPAttribute : ApnBaseAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.APN };

        public ApnForItronLLSCPAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 25, 1, 128, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ApnForItronLLSCPAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            string formattedValue = valuesForWriting.Apn.Value.PadRight(64, '\0');
            SetValue(formattedValue);
        }
    }
}
