using TammMobile.Comm.Dlms.Attributes.UniTS.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSNBIoT.Communication
{
    public class ApnForUniTSNBIoTAttribute : ApnForUniTSAttribute
    {
        protected static new readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static new readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.APN_NBIOT };

        public ApnForUniTSNBIoTAttribute(ITMDevice device)
            : base(new byte[] { 0, 1, 25, 4, 0, 255 }, 45, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ApnForUniTSNBIoTAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }

}
