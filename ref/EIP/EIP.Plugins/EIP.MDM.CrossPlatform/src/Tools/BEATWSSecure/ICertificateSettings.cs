namespace BEATWSSecure
{
    public interface ICertificateSettings
    {
        string CompanyName { get; }
        string SerialNumber { get; }
        string CertificateDnsIdentity { get; }
        string CERT_PATH { get; }
        string CLI_CERT { get; }
        string SERVER_CERT { get; }
        string SERVER_CERT_PASSWORD_ENCRYPTED { get; }
        string TOKEN_CERT_PASSWORD_ENCRYPTED { get; }
        string URL_QUERY_METER_KEY_ENCRYPTED { get; }
    }
}