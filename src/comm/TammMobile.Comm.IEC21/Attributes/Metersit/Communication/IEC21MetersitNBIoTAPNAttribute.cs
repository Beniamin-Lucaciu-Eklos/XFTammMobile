using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.Communication
{
    public class IEC21MetersitNBIoTAPNAttribute : IEC21MetersitAPNAttribute
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.APN_METERSIT_NBIOT };

        public IEC21MetersitNBIoTAPNAttribute(ITMDevice device)
            : base("4200", "1", 10, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitNBIoTAPNAttribute), SupportedModelParams);
        }
    }
}
