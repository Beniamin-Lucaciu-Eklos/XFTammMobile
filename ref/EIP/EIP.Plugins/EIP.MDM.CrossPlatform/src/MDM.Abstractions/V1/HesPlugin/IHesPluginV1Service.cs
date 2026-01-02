using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin
{
    public interface IHesPluginV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDto> LoadCompanySettingsForApi(HesPluginV1Constraints constraints, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDto> LoadDefaultCompanyHesPluginForApi(HesPluginV1Constraints constraints, TrnSearchSettingsV1 settings);

        TrnDataOutcome<HesPluginCompanySettingsV1> UpdateForApi(HesPluginCompanySettingsV1 hesPluginCompanySettings);

        void ValidateSearchConstraints(bool applyLoggedUserRules, HesPluginV1Constraints constraints);

        TrnDataOutcome<TrnDto> LoadByDeviceSerialNumberForApi(string deviceSerialNumber, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForApi(HesPluginV1Constraints constraints, HesPluginV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForWfmApi(HesPluginV1Constraints constraints, HesPluginV1Filters filters, TrnSearchSettingsV1 settings);

        InternalHesPluginV1 LoadOrCompanyDefault(string deviceSerialNumber, string supplyPointCode, string remoteReadingId, string companyId);

        InternalHesPluginV1 LoadCompanyDefault(string companyId);

        InternalHesPluginV1 Load(string id);

        InternalHesPluginV1 LoadOrCompanyDefault(string id, string companyId);

        List<InternalHesPluginV1> SearchForInternal(bool applyLoggedUserRules, HesPluginV1Constraints constraints, HesPluginV1Filters filters, TrnSearchSettingsV1 settings);

        List<HesPluginV1> Search(bool applyLoggedUserRules, HesPluginV1Constraints constraints, HesPluginV1Filters filters, TrnSearchSettingsV1 settings);

        InternalHesPluginV1 LoadByDeviceIdOrCompanyDefault(string deviceId, string companyId);

        TrnDataOutcome<TrnDto> LoadByDeviceIdOrCompanyDefaultForApi(string deviceId, string companyId, TrnSearchSettingsV1 settings);
    }
}