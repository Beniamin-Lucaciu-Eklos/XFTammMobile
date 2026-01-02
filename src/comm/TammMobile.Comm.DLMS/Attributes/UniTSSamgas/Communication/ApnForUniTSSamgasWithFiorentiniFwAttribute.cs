using TammMobile.Comm.Dlms.Attributes.UniTS.General;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSSamgas.Communication
{
    public class ApnForUniTSSamgasWithFiorentiniFwAttribute : ApnForUniTSAttribute
    {
        protected static readonly new TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.APN_SAMGAS_GSM_WITH_FIORENTINI_FW };

        private const int OctetLength = 64;

        public ApnForUniTSSamgasWithFiorentiniFwAttribute(ITMDevice device)
            : base(device)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ApnForUniTSSamgasWithFiorentiniFwAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                return Value.ToOctetString(OctetLength);
            }
        }
    }
}
