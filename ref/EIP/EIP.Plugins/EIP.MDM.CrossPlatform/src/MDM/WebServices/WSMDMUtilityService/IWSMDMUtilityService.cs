using System.ServiceModel;
using Terranova.EIP.Model.WebService;

namespace Terranova.EIP.Plugin.MDM.WebServices.WSMDMUtilityService
{
    [ServiceContract(Namespace = "http://EIP//MDM//WSMDMUtilityService")]
    public interface IWSMDMUtilityService : IWebServiceBase
    {
        [OperationContract]
        string VersionPlugin();
    }
}
