using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.General
{
    public class IEC21MetersitActivePasswordAttribute : IEC21MetersitPasswordAttribute
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.APN_PWD };

        public IEC21MetersitActivePasswordAttribute(ITMDevice device)
            : base("4120", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitActivePasswordAttribute), SupportedModelParams);
        }
    }
}
