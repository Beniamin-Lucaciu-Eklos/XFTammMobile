using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.CrossPlatform.Core.Web
{
    public class TrnWCFClientSettings : ITrnDto
    {
        /// <summary>
        /// Address
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// ClientCertificate
        /// </summary>
        public byte[] ClientCertificate { get; set; }

        /// <summary>
        /// ClientPasswordCertificate
        /// </summary>
        public string ClientPasswordCertificate { get; set; }

        /// <summary>
        /// ServiceCertificate
        /// </summary>
        public byte[] ServiceCertificate { get; set; }

        /// <summary>
        /// ServicePasswordCertificate
        /// </summary>
        public string ServicePasswordCertificate { get; set; }

        /// <summary>
        /// DNS name, if not null it is used for server identity check.
        /// </summary>
        public string DnsServerIdentity { get; set; }
    }
}
