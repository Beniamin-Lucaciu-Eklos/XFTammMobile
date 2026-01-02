using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.General
{
    public class IEC21MetersitActiveUsernameAttribute : IEC21MetersitUsernameAttribute
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.APN_USN };

        public IEC21MetersitActiveUsernameAttribute(ITMDevice device)
            : base("4110", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitActiveUsernameAttribute), SupportedModelParams);
        }
    }
}
