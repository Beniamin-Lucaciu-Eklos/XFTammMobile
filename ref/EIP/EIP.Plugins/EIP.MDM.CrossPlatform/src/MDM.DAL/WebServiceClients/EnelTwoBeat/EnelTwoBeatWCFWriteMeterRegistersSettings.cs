using Terranova.CrossPlatform.Core.Web;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace Terranova.EIP.Plugin.MDM.DAL.WebServiceClients.EnelTwoBeat
{
    public class EnelTwoBeatWCFWriteMeterRegistersSettings : TrnWCFClientSettings
    {
        public MdmHesMeterKeyClientSecurityImplementationKind? SecurityImplementationKind { get; set; }

        public EnelTwoBeatWCFWriteMeterRegistersSettings Acquire()
        {
            var result = new EnelTwoBeatWCFWriteMeterRegistersSettings();

            result.Address = this.Address;
            result.ClientCertificate = this.ClientCertificate;
            result.ClientPasswordCertificate = this.ClientPasswordCertificate;
            result.ServiceCertificate = this.ServiceCertificate;
            result.ServicePasswordCertificate = this.ServicePasswordCertificate;
            result.DnsServerIdentity = this.DnsServerIdentity;

            result.SecurityImplementationKind = this.SecurityImplementationKind;

            return result;
        }
    }
}
