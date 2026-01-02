using TammMobile.Comm.Dlms.Attributes.UniTS.General;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.UniTSSamgas.Communication
{
    public class PPPAuthenticationForUniTSSamgasWithFiorentiniFwAttribute : PPPAuthenticationForUniTSAttribute
    {
        protected static readonly new TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.APN_USN_PWD_SAMGAS_WITH_FIORENTINI_FW };

        private const int OctetLength = 32;

        public PPPAuthenticationForUniTSSamgasWithFiorentiniFwAttribute(ITMDevice device)
            : base(device)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PPPAuthenticationForUniTSSamgasWithFiorentiniFwAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                if (!Value.Username.IsNullOrEmpty())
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