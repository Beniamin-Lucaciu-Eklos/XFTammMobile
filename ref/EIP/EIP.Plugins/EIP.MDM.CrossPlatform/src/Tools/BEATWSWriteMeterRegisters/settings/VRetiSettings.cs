using System;

namespace BEATWSWriteMeterRegisters
{
    internal class VRetiSettings : ISecuritySettings
    {
        public string CertificatePath => "C:\\Users\\nvaldambrini\\Desktop\\tmp\\writeMeterRegisters\\certificates";


        private string _messageId = "000100";
        public string MessageId
        {
            get => _messageId;
            set { _messageId = value; }
        }

        private string _meterSerialNumber = "08I4E5Q2104196501";
        public string MeterSerialNumber
        {
            get => _meterSerialNumber;
            set { _meterSerialNumber = value; }
        }

        private string _supplyPointCode = "IT250T19860625";
        public string SupplyPointCode
        {
            get => _supplyPointCode;
            set { _supplyPointCode = value; }
        }


        private string _userId = "aUIVZQljetiaF+0fTPWb4O/U9e9DeSQXrJ2fvCYQGg3J65fQl/T7zpu0gYWxKQM9";
        public string AccessTokenUserId
        {
            get => _userId;
            set { _userId = value; }
        }

        private string _configurationCode = MdmEndDeviceConfigurationCode.Pair;
        public string ConfigurationCode
        {
            get => _configurationCode;
            set { _configurationCode = value; }
        }

        public string TokenRequestServiceCertificateFileName => "TEST_SBB_SERVER_TwoBeatWScert.p12";

        public string TokenRequestServiceCertificatePasswordEncrypted => "P5/yhRN4VsgxFKnMTId7xTYom2TEltCfPCt7/mHUzYo=";

        public string TokenRequestClientCertificateFileName => "TEST_SBB_SERVER_TwoBeatWScert.p12";

        public string TokenRequestClientCertificatePasswordEncrypted => "P5/yhRN4VsgxFKnMTId7xTYom2TEltCfPCt7/mHUzYo=";

        public string AccessTokenUrl => "https://beat-suite-uat.webamm.it/SBBServicesWeb/services/GetSecurityTokenService";

        public string ClientCertificateDnsIdentity => ".";
        
        ///////////////////////////////////////////////////

        public string WriteMeterRegistersServiceCertificateFileName => "TEST_TB_SERVER_TwoBeatWScert.p12";

        public string WriteMeterRegistersServiceCertificatePasswordEncrypted => "P5/yhRN4VsgxFKnMTId7xTYom2TEltCfPCt7/mHUzYo=";

        public string WriteMeterRegistersClientCertificateFileName => "TEST_TB_SERVER_TwoBeatWScert.p12";

        public string WriteMeterRegistersClientCertificatePasswordEncrypted => "P5/yhRN4VsgxFKnMTId7xTYom2TEltCfPCt7/mHUzYo=";

        private string _writeMeterRegistersServiceUrl = "http://atwqas01.webamm.it:4201/AMMServicesWeb/services/WriteMeterRegistersService1.0";
        public string WriteMeterRegistersServiceUrl
        {
            get => _writeMeterRegistersServiceUrl;
            set { _writeMeterRegistersServiceUrl = value; }
        }

        public string ServiceCertificateDnsIdentity => ".";
    }
}
