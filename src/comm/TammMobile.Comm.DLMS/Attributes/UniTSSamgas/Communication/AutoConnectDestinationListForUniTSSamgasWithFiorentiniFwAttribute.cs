using TammMobile.Comm.Dlms.Attributes.UniTS.Communication;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSSamgas.Communication
{
    public class AutoConnectDestinationListForUniTSSamgasWithFiorentiniFwAttribute : AutoConnectDestinationListForUniTSAttribute
    {
        protected static readonly new TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.SAC_IP_SAMGAS_WITH_FIORENTINI_FW };

        public AutoConnectDestinationListForUniTSSamgasWithFiorentiniFwAttribute(ITMDevice device)
            : base(device)
        {
            UseOctets = false;
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AutoConnectDestinationListForUniTSSamgasWithFiorentiniFwAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
