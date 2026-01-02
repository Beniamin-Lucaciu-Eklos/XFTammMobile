using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators
{
    public interface IOperatorV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        OperatorV1 Load(string id);

        List<OperatorV1> Search(OperatorV1Filters filters, TrnSearchSettingsV1 settings);
        List<OperatorV1> SearchByUser(string userId);
        List<OperatorV1> SearchForWfm(string wfmId);
        OperatorV1 Create(OperatorV1 dto);

        OperatorV1 Update(OperatorV1 dto);
        OperatorV1 Update(string id, string description, string swProfileId, IEnumerable<MdmServiceKind> smartMeteringEnabledServices, IEnumerable<MdmServiceKind> smartGridEnabledServices, IEnumerable<MdmServiceKind> smartThingsEnabledServices, IEnumerable<MdmServiceKind> smartLightingEnabledServices, IEnumerable<MdmServiceKind> smartNetworkEnabledServices);

        void LinkToUser(string operatorId, string userId);

        string ExtractCompanyId(string id);

        int Delete(string id);
    }
}