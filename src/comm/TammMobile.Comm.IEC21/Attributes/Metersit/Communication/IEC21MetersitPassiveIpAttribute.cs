using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.Communication
{
    public class IEC21MetersitPassiveIpAttribute : IEC21MetersitIpAttribute
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.SAC_IP_METERSIT_NBIOT_IEC };

        public IEC21MetersitPassiveIpAttribute(ITMDevice device)
            : base("4230", 10, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitPassiveIpAttribute), SupportedModelParams);
        }
    }
}
