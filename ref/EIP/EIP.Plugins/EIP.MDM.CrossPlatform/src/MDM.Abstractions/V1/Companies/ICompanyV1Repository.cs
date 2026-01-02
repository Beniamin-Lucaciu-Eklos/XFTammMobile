using System;
using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies
{
    public interface ICompanyV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        CompanyV1 Load(string id);
        List<CompanyV1> Search(CompanyV1Filters filters, TrnSearchSettingsV1 settings);
        List<CompanyV1> SearchForWfm(string wfmId);

        CompanyV1 Create(CompanyV1 dto);
        CompanyV1 Update(CompanyV1 dto);

        string GetCleanId(string id);

        string GetIdFromInternalId(string companyInternalId);

        string GetIdFromExternalId(string companyExternalId);

        string GetInternalIdFromId(string id);
    }
}
