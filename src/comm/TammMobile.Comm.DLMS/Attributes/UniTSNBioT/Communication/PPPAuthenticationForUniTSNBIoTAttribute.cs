using TammMobile.Comm.Dlms.Attributes.UniTS.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSNBIoT.Communication
{
    public class PPPAuthenticationForUniTSNBIoTAttribute : PPPAuthenticationForUniTSAttribute
    {
        protected static new readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static new readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.APN_USN_PWD_NBIOT };

        public PPPAuthenticationForUniTSNBIoTAttribute(ITMDevice device)
            : base(new byte[] { 0, 1, 25, 3, 0, 255 }, 44, 5, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PPPAuthenticationForUniTSNBIoTAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}