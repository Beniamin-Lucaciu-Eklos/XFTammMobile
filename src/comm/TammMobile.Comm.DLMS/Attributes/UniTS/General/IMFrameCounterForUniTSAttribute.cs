using TammMobile.Comm.Dlms.Attributes.DlmsBase.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.General
{
    public class IMFrameCounterForUniTSAttribute : IMFrameCounterBaseAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.IM_FRAME_COUNTER };

        public IMFrameCounterForUniTSAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 43, 1, 3, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        { }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IMFrameCounterForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}