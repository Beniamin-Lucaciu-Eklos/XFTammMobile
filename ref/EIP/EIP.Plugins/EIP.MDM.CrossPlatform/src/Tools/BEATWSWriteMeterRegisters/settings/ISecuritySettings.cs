namespace BEATWSWriteMeterRegisters
{
    public interface ISecuritySettings
    {
        public string MessageId { get; set; }
        public string MeterSerialNumber { get; set; }
        public string SupplyPointCode { get; set; }
        public string ConfigurationCode { get; set; }

        public string CertificatePath { get; }

        public string AccessTokenUserId { get; set; }
        public string TokenRequestServiceCertificateFileName { get; }
        public string TokenRequestServiceCertificatePasswordEncrypted { get; }
        public string TokenRequestClientCertificateFileName { get; }
        public string TokenRequestClientCertificatePasswordEncrypted { get; }
        public string AccessTokenUrl { get; }
        public string ClientCertificateDnsIdentity { get; }

        public string WriteMeterRegistersServiceCertificateFileName { get; }
        public string WriteMeterRegistersServiceCertificatePasswordEncrypted { get; }
        public string WriteMeterRegistersClientCertificateFileName { get; }
        public string WriteMeterRegistersClientCertificatePasswordEncrypted { get; }
        public string WriteMeterRegistersServiceUrl { get; }
        public string ServiceCertificateDnsIdentity { get; }
    }

}
