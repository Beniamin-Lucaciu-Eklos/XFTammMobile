using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Methods.UniTS.General
{
    public class AutoConnectForUniTSMethod : AutoConnectMethod
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.SAC_COMMUNICATION_TEST };

        public AutoConnectForUniTSMethod(ITMDevice device)
            : base(new byte[] { 0, 0, 2, 1, 0, 255 }, 29, 1, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = 0;
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AutoConnectForUniTSMethod), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
