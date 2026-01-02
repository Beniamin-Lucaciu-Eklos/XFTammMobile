using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModulesActivations
{
    public interface ISwModuleActivationInfoV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDto> LoadForApi(string id, TrnSearchSettingsV1 settings);

        TrnDtoCollection SearchForReport(SwModuleActivationInfoV1Filters filters, TrnReportSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForApi(SwModuleActivationInfoV1Filters filters, TrnSearchSettingsV1 settings);

        List<SwModuleActivationInfoV1> Search(SwModuleActivationInfoV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForWfmApi(string wfmId);

        List<CompanyMainInfoV1> SearchForCompaniesWithModuleEnabled(string moduleCode, TrnSearchSettingsV1 settings);

        List<string> SearchForCompanyIdsWithModulesEnabled(string[] moduleCodes, TrnSearchSettingsV1 settings);

        bool IsModuleCodeEnabled(string companyId, string moduleCode);

        void ValidateSearchFilters(SwModuleActivationInfoV1Filters filters);

        TrnDataOutcome<SwModuleActivationInfoV1> Update(SwModuleActivationInfoV1 dto);

        TrnDataOutcome<List<SwModuleActivationInfoV1>> UpdateForDataSetApi(List<SwModuleActivationInfoV1> dtoItems);

        List<SwModuleActivationInfoV1> UpdateForDataSet(List<SwModuleActivationInfoV1> dtoItems);

        List<string> SearchForEnabledModuleCodes(string companyId, params string[] codes);
    }
}