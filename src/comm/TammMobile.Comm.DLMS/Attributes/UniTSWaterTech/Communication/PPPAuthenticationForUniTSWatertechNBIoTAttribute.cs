using TammMobile.Comm.Dlms.Attributes.UniTS.General;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.UniTSWaterTech.Communication
{
    public class PPPAuthenticationForUniTSWatertechNBIoTAttribute : PPPAuthenticationForUniTSAttribute
    {
        protected static readonly new TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.APN_USN_PWD_WATERTECH_NBIOT };

        private const int OctetLength = 32;

        public PPPAuthenticationForUniTSWatertechNBIoTAttribute(ITMDevice device)
            : base(device)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PPPAuthenticationForUniTSWatertechNBIoTAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                if (!Value.Username.IsNullOrWhiteSpace())
                {
                    return new Tsm.Dlms.Type.DlmsStruct(
                                                        Value.Username.ToWatertechOctetString(OctetLength),
                                                        Value.Password.ToWatertechOctetString(OctetLength)
                                                        );
                }
                else
                {
                    string nullString = null;
                    return new Tsm.Dlms.Type.DlmsStruct(
                                                         nullString.ToWatertechOctetString(OctetLength),
                                                         nullString.ToWatertechOctetString(OctetLength)
                                                         );
                }
            }
        }
    }
}
