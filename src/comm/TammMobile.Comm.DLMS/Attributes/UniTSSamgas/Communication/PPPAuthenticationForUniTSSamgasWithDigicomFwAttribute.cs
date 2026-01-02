using TammMobile.Comm.Dlms.Attributes.UniTS.General;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.UniTSSamgas.Communication
{
    public class PPPAuthenticationForUniTSSamgasWithDigicomFwAttribute : PPPAuthenticationForUniTSAttribute
    {
        protected static readonly new TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.APN_USN_PWD_SAMGAS_WITH_DIGICOM_FW };

        public PPPAuthenticationForUniTSSamgasWithDigicomFwAttribute(ITMDevice device)
            : base(device)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PPPAuthenticationForUniTSSamgasWithDigicomFwAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                if (!Value.Username.IsNullOrEmpty())
                {



                    return new Tsm.Dlms.Type.DlmsStruct(new Tsm.Dlms.Type.DlmsData[] {
                                                        Value.Username.ToSamgasOctetString(),
                                                        Value.Password.ToSamgasOctetString()
                    });
                }
                else
                {
                    string nullString = null;
                    return new Tsm.Dlms.Type.DlmsStruct(new Tsm.Dlms.Type.DlmsData[] {
                                                         nullString.ToSamgasOctetString(),
                                                         nullString.ToSamgasOctetString()
                    });
                }
            }
        }
    }
}