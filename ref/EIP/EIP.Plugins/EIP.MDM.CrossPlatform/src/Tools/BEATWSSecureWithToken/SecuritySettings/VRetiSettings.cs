namespace BEATWSSecure
{
    public class VRetiSettings : ISecuritySettings
    {
        public string CertificatePath => @"C:\Temp\MDM\GetToken\V-RETI";
        public string AccessTokenUserId => "aUIVZQljetiaF+0fTPWb4O/U9e9DeSQXrJ2fvCYQGg3J65fQl/T7zpu0gYWxKQM9";
        public string TokenRequestServiceCertificateFileName => "SBB_WS_privkey.p12";
        public string TokenRequestServiceCertificatePasswordEncrypted => "P5/yhRN4VsgxFKnMTId7xTYom2TEltCfPCt7/mHUzYo=";
        public string TokenRequestClientCertificateFileName => "SBB_WS_privkey.p12";
        public string TokenRequestClientCertificatePasswordEncrypted => "P5/yhRN4VsgxFKnMTId7xTYom2TEltCfPCt7/mHUzYo=";
        public string AccessTokenUrlEncrypted => "+GiHBqOGPUXux61BVvDJ+/3yb5HN0aPnIo9a7Sec4oX7fooOocpBOs7t6cz2kk+ehEvIb04vmIxTsnfH51HRBTlDFbSvUe41I1sGMXEJ3AOaxPIHcYo0M5I9iwzRnxo7K5Tr/E47S5CsSGb55uv/NtCLB13le0+1xTMt2UOYjsmgsB/HzG2umLlux99fIOkp+nPXR9HLeEXrSHWjlsU7dg==";
        public string ClientCertificateDnsIdentity => ".";

        public string QueryMeterKeyCompany => "VRETI";
        public string QueryMeterSerialNumber => "TBD";
        public string QueryMeterServiceCertificateFileName => "TBD";
        public string QueryMeterServiceCertificatePasswordEncrypted => "s/lqcvXcemFDHrB9/kxFSg==";
        public string QueryMeterClientCertificateFileName => "NOTUSED?";
        public string QueryMeterClientCertificatePasswordEncrypted => "NFHaD+G/yeHEQ0h7v0I3qywRKpMb/kiL5VUEEJW2tS0=";
        public string QueryMeterServiceUrlEncrypted => "s/lqcvXcemFDHrB9/kxFSg==";
        public string ServiceCertificateDnsIdentity => ".";
    }

}
