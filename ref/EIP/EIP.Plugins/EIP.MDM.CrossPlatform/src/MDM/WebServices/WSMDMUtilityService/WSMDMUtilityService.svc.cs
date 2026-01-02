using System.ServiceModel.Activation;
using System.Web.Services;
using Terranova.EIP.Model.WebService;

namespace Terranova.EIP.Plugin.MDM.WebServices.WSMDMUtilityService
{
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Allowed)]
    public class WSMDMUtilityService : WebServiceBase, IWSMDMUtilityService
    {
        public string VersionPlugin()
        {
            return typeof(WSMDMUtilityService).Assembly.GetName().Version.ToString();
        }
    }
}