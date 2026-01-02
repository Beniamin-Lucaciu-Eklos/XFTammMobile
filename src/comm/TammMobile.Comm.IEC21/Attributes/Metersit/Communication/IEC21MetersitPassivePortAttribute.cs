using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.Communication
{
    public class IEC21MetersitPassivePortAttribute : IEC21MetersitPortAttribute
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.SAC_PORT_METERSIT_NBIOT_IEC };

        public IEC21MetersitPassivePortAttribute(ITMDevice device)
            : base("4250", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitPassivePortAttribute), SupportedModelParams);
        }
    }
}