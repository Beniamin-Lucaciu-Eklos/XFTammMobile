using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Settings
{
    public interface ITammMobileSettingV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDto> LoadForWebApi(string companyId, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForWfmApi(string wfmId);

        uint GetAssignedLicensesTotalNumber(string wfmId);

        TammMobileLicenseAssignmentMode GetLicenseAssignmentMode(string wfmId);

        TrnDataOutcome<TammMobileSettingsV1> UpdateForWebApi(string companyId, TammMobileSettingsEditV1 tammMobileSettingsEdit);

        TammMobileSettingsV1 Load(string companyId, MdmWebApiInterface? webApiInterface);

        TammMobileSettingsV1 LoadForWfm(string wfmId);

        TrnDataOutcome<string> BuildWfmIdForApi(string companyProfileId, string companyId);

        uint GetNumberOfTokenLicenseValidityDays(string wfmId);

        List<SwSettingV1> SearchForWfm(string wfmId);

        TammMobileSettingsV1 Update(string companyId, TammMobileSettingsEditV1 dto, MdmWebApiInterface webApiInterface = MdmWebApiInterface.Web);
    }
}