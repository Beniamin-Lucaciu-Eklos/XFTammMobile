using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies
{
    public interface ICompanyV1Service : IMdmService<IMdmUnitOfWork>
    {
        CompanyV1 Load(string id);

        TrnDataOutcome<TrnDto> LoadForApi(string id, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForApi(CompanyV1Filters filters, TrnSearchSettingsV1 settings);

        List<CompanyV1> Search(bool applyLoggedUserRules, CompanyV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDtoCollection SearchForReport(CompanyV1Filters filters, TrnReportSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForWfm(string wfmId);

        void ValidateSearchFilters(CompanyV1Filters filters);

        TrnDataOutcome<CompanyV1> Create(CompanyV1 dto);

        TrnDataOutcome<CompanyV1> Update(CompanyV1 dto);

        TrnDataOutcome<TrnDtoCollection> SearchAvailableCompaniesForLoggedUserApi(CompanyV1Filters filters, TrnSearchSettingsV1 settings);

        List<CompanyV1> SearchAvailableCompaniesForLoggedUser(CompanyV1Filters filters, TrnSearchSettingsV1 settings);

        string GetCleanId(string companyId);

        string GetIdFromInternalId(string companyInternalId);

        string GetIdFromExternalId(string companyExternalId);

        string GetInternalIdFromId(string id);
    }
}