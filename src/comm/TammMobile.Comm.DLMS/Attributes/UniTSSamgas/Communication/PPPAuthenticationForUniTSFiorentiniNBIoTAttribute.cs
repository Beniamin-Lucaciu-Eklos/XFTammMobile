using TammMobile.Comm.Dlms.Attributes.UniTS.General;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.UniTSSamgas.Communication
{
    public class PPPAuthenticationForUniTSFiorentiniNBIoTAttribute : PPPAuthenticationForUniTSAttribute
    {
        protected static readonly new TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.APN_USN_PWD_FIORENTINI_NBIOT };

        private const int OctetLength = 32;

        public PPPAuthenticationForUniTSFiorentiniNBIoTAttribute(ITMDevice device)
            : base(new byte[] { 0, 1, 25, 3, 0, 255 }, 44, 5, device)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PPPAuthenticationForUniTSFiorentiniNBIoTAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }


        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                if (!Value.Username.IsNullOrWhiteSpace())
                {
                    return new Tsm.Dlms.Type.DlmsStruct(
                                                        Value.Username.ToSamgasOctetString(OctetLength),
                                                        Value.Password.ToSamgasOctetString(OctetLength)
                                                        );
                }
                else
                {
                    string nullString = null;
                    return new Tsm.Dlms.Type.DlmsStruct(
                                                         nullString.ToSamgasOctetString(OctetLength),
                                                         nullString.ToSamgasOctetString(OctetLength)
                                                         );
                }
            }
        }
    }
}