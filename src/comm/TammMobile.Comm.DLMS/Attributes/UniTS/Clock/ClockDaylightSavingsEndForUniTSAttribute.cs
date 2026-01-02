using TammMobile.Comm.Dlms.Attributes.DlmsBase.Clock;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.Clock
{
    public class ClockDaylightSavingsEndForUniTSAttribute : ClockDaylightSavingsEndAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.DLS_BEGIN_END };

        public ClockDaylightSavingsEndForUniTSAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 1, 0, 0, 255 }, 8, 6, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ClockDaylightSavingsEndForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
