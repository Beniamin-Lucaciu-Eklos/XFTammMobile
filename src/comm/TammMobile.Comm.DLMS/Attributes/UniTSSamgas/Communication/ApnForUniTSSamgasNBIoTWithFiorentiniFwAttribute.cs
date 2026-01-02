using TammMobile.Comm.Dlms.Attributes.UniTS.General;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSSamgas.Communication
{
    public class ApnForUniTSSamgasNBIoTWithFiorentiniFwAttribute : ApnForUniTSAttribute
    {
        protected static readonly new TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.APN_SAMGAS_NBIOT_FIORENTINI_FW };

        private const int OctetLength = 64;

        public ApnForUniTSSamgasNBIoTWithFiorentiniFwAttribute(ITMDevice device)
            : base(new byte[] { 0, 1, 25, 4, 0, 255 }, 45, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ApnForUniTSSamgasNBIoTWithFiorentiniFwAttribute), SupportedMicroOpeParam, SupportedModelParams);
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
