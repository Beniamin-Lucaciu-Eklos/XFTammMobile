using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanyProfiles
{
    public interface ICompanyProfileV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDto> LoadForApi(string id, TrnSearchSettingsV1 settings);

        CompanyProfileV1 Load(string id);

        TrnDataOutcome<TrnDtoCollection> SearchForApi(CompanyProfileV1Filters filters, TrnSearchSettingsV1 settings);

        List<CompanyProfileV1> Search(bool applyLoggedUserRules, CompanyProfileV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDtoCollection SearchForReport(CompanyProfileV1Filters filters, TrnReportSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForWfm(string wfmId);

        TrnDataOutcome<TrnDtoCollection> SearchForUnlinkedForApi(string companyProfileId, UnlinkedCompanyV1Filters filters, TrnSearchSettingsV1 settings);

        void ValidateSearchFilters(CompanyProfileV1Filters filters);

        TrnDataOutcome<CompanyProfileV1> Create(CompanyProfileV1 dto);

        TrnDataOutcome<CompanyProfileV1> Update(CompanyProfileV1 dto);

        List<CompanyProfileV1> Search(string masterCompanyProfileId, CompanyProfileV1Filters filters, TrnSearchSettingsV1 settings);

        string BuildMasterCompanyProfileIdForLoggedUser();
    }
}