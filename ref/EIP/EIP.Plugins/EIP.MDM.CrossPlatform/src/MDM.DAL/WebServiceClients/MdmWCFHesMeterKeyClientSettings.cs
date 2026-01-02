using Terranova.CrossPlatform.Core.Web;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace Terranova.EIP.Plugin.MDM.DAL.WebServiceClients
{
    public class MdmWCFHesMeterKeyClientSettings : TrnWCFClientSettings
    {
        public MdmHesMeterKeyClientSecurityImplementationKind? SecurityImplementationKind { get; set; }
    }
}
