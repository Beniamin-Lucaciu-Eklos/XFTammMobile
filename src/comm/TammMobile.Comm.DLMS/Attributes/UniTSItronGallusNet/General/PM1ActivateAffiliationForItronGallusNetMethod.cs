using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Methods.UniTS.General
{
    public class PM1ActivateAffiliationForItronGallusNetMethod : PM1ActivateAffiliationMethod
    {

        protected static readonly new MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly new TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.RF_AFFILIATION_ITRON_GALLUS_NET };

        public PM1ActivateAffiliationForItronGallusNetMethod(ITMDevice device)
            : base(device)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PM1ActivateAffiliationForItronGallusNetMethod), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
