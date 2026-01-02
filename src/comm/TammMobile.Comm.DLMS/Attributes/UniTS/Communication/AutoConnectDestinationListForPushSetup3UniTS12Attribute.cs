using TammMobile.Comm.Dlms.Types;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.Communication
{
    public class AutoConnectDestinationListForPushSetup3UniTS12Attribute : AutoConnectDestinationListForPushSetupBaseUniTS12Attribute
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.SAC_IP_PUSH_SETUP3_UNITS_12 };

        public AutoConnectDestinationListForPushSetup3UniTS12Attribute(ITMDevice device)
            : base(new byte[] { 0, 3, 25, 9, 0, 255 }, 40, 3, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new DLMSDestinationParameters();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AutoConnectDestinationListForPushSetup3UniTS12Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}

