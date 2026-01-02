using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Settings
{
    public interface ITammMobileSettingV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        SwSettingV1 Load(string id);
        SwSettingV1 Load(string wfmId, string setting);

        List<SwSettingV1> Search(InternalTammMobileSettingV1Filters filters, TrnSearchSettingsV1 settings);

        List<SwSettingV1> Search(string wfmId, params string[] settingsParameters);

        SwSettingV1 Create(SwSettingV1 dto);
        SwSettingV1 Create(string wfmId, SwSettingV1 dto);

        SwSettingV1 Update(SwSettingV1 dto);

        string BuildWfmId(string companyProfileId, string companyId);

        string EnabledParameterFlag { get; }

        string ExtractCompanyId(string wfmId);

        string ExtractCompanyProfileId(string wfmId);

        SwSettingV1 Build(SwSettingBaseInfoV1 dto, CompanyMainInfoV1 company);
    }
}
