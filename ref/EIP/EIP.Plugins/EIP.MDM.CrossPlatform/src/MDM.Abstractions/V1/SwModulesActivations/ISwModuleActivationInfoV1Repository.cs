using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModulesActivations
{
    public interface ISwModuleActivationInfoV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        SwModuleActivationInfoV1 Load(string id);

        List<SwModuleActivationInfoV1> Search(SwModuleActivationInfoV1Filters filters, TrnEnumArrayFilter<TrnLanguage> language, TrnSearchSettingsV1 settings);

        List<SwModuleActivationInfoV1> SearchForWfm(string wfmId);

        List<CompanyMainInfoV1> SearchForCompaniesWithModuleEnabled(string moduleCode, TrnSearchSettingsV1 settings);

        SwModuleActivationInfoV1 Update(SwModuleActivationInfoV1 dto);

        bool IsModuleCodeEnabled(string companyId, string moduleCode);

        List<string> SearchForEnabledModuleCodes(string companyId, params string[] moduleCodes);

        List<string> SearchForCompanyIdsWithModulesEnabled(string[] moduleCodes, TrnSearchSettingsV1 settings);
    }
}
