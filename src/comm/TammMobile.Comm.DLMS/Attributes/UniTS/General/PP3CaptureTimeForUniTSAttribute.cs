using TammMobile.Comm.Dlms.Attributes.UniTS.Clock;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.General
{
    public class PP3CaptureTimeForUniTSAttribute : ClockTimeForUniTSAttribute
    {
        protected static new readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static new readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.GSM_SIGNAL_DATETIME };

        public PP3CaptureTimeForUniTSAttribute(ITMDevice device, MicroOperationParam SupportedMicroOpeParam, TammDeviceFieldModelParam[] SupportedModelParams)
            : base(new byte[] { 0, 0, 25, 6, 0, 255 }, 47, 8, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public PP3CaptureTimeForUniTSAttribute(ITMDevice device)
            : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PP3CaptureTimeForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}