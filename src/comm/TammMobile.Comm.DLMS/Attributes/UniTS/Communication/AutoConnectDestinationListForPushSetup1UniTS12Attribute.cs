using TammMobile.Comm.Dlms.Types;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.Communication
{
    public class AutoConnectDestinationListForPushSetup1UniTS12Attribute : AutoConnectDestinationListForPushSetupBaseUniTS12Attribute
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.SAC_IP_PUSH_SETUP1_UNITS_12 };

        public AutoConnectDestinationListForPushSetup1UniTS12Attribute(ITMDevice device)
            : base(new byte[] { 0, 1, 25, 9, 0, 255 }, 40, 3, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new DLMSDestinationParameters();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AutoConnectDestinationListForPushSetup1UniTS12Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}

