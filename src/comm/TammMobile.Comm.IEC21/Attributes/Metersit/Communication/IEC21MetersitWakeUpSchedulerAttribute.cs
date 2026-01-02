using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.Communication
{
    public class IEC21MetersitWakeUpSchedulerAttribute : IEC21MetersitWakeUpAttribute
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.WAKE_UP1 };

        public IEC21MetersitWakeUpSchedulerAttribute(ITMDevice device)
            : base("7100", 2, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitWakeUpSchedulerAttribute), SupportedModelParams);
        }
    }
}
