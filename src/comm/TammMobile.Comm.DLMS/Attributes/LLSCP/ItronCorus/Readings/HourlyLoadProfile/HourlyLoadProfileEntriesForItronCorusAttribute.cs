using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.ItronCorus.Readings.HourlyLoadProfile
{
    public class HourlyLoadProfileEntriesForItronCorusAttribute : DLMSNumericAttribute<uint>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.QB_TRACE_STORAGE_MAX_DEPTH_ITRON_CORUS };

        public HourlyLoadProfileEntriesForItronCorusAttribute(ITMDevice device)
            : base(new byte[] { 7, 0, 99, 99, 2, 255 }, 7, 8, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(HourlyLoadProfileEntriesForItronCorusAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
