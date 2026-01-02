using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSNBIoT.Communication
{
    public class AutoConnectDestinationListForPushSetup4SamgasNBioTGen2UniTSAttribute : AutoConnectDestinationListForPushSetupBaseSamgasNBioTGen2UniTSAttribute
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.SAC_IP_PUSH_SETUP4_SAMGAS_NBIOT_GEN2 };

        public AutoConnectDestinationListForPushSetup4SamgasNBioTGen2UniTSAttribute(ITMDevice device)
            : base(new byte[] { 0, 4, 25, 9, 0, 255 }, 40, 3, device, SupportedMicroOpeParam, SupportedModelParams)
        { }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AutoConnectDestinationListForPushSetup4SamgasNBioTGen2UniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}

