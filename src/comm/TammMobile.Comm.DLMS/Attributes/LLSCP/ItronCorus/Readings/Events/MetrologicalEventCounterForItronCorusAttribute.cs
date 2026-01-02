using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.ItronCorus.Readings.Events
{
    public class MetrologicalEventCounterForItronCorusAttribute : DLMSNumericAttribute<uint>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.METROLOGICAL_EVENT_CURRENT_COUNTER };

        public MetrologicalEventCounterForItronCorusAttribute(ITMDevice device)
            : base(new byte[] { 7, 0, 96, 49, 1, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MetrologicalEventCounterForItronCorusAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}