using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.Readings.Events
{
    public class MetrologicalEventCounterForUniTSAttribute : DLMSNumericAttribute<ushort>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.METROLOGICAL_EVENT_CURRENT_COUNTER };

        public MetrologicalEventCounterForUniTSAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 96, 15, 1, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MetrologicalEventCounterForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}