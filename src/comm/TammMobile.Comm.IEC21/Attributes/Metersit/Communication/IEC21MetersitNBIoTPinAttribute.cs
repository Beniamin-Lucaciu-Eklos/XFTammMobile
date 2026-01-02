using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.Communication
{
    public class IEC21MetersitNBIoTPinAttribute : IEC21MetersitPinAttribute
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.PIN_NBIOT };

        public IEC21MetersitNBIoTPinAttribute(ITMDevice device)
            : base("4240", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitNBIoTPinAttribute), SupportedModelParams);
        }
    }
}
