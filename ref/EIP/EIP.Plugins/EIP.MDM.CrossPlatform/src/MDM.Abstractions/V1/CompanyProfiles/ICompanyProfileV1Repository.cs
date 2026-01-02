using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanyProfiles
{
    public interface ICompanyProfileV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        CompanyProfileV1 Load(string id);

        List<CompanyProfileV1> Search(string masterCompanyProfileId, CompanyProfileV1Filters filters, TrnSearchSettingsV1 settings);

        List<CompanyProfileV1> SearchForWfm(string wfmId);

        CompanyProfileV1 Create(CompanyProfileV1 dto);

        CompanyProfileV1 Update(CompanyProfileV1 dto);
    }
}
