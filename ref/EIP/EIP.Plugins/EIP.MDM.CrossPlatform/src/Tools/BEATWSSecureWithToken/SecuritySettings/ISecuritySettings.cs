namespace BEATWSSecure
{
    public interface ISecuritySettings
    {
        public string CertificatePath { get; }
        public string AccessTokenUserId { get; }
        public string TokenRequestServiceCertificateFileName { get; }
        public string TokenRequestServiceCertificatePasswordEncrypted { get; }
        public string TokenRequestClientCertificateFileName { get; }
        public string TokenRequestClientCertificatePasswordEncrypted { get; }
        public string AccessTokenUrlEncrypted { get; }
        public string ClientCertificateDnsIdentity { get; }


        public string QueryMeterKeyCompany { get; }
        public string QueryMeterSerialNumber { get; }
        public string QueryMeterServiceCertificateFileName { get; }
        public string QueryMeterServiceCertificatePasswordEncrypted { get; }
        public string QueryMeterClientCertificateFileName { get; }
        public string QueryMeterClientCertificatePasswordEncrypted { get; }
        public string QueryMeterServiceUrlEncrypted { get; }
        public string ServiceCertificateDnsIdentity { get; }
    }

}
