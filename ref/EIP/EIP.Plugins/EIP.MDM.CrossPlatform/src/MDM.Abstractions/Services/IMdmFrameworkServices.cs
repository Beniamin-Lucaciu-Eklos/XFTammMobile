using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanyProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RetiAmmProxy;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwFeatures;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMenuItems;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.UserFiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users;
using Terranova.WebApi;
using Terranova.WebApi.IO;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Tobin;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Services
{
    public interface IMdmFrameworkServices : ITrnDIDependent<IMdmUnitOfWork>
    {
        EipAuthenticationConfigurationV1 LoadEipAuthenticationParameters(bool decryptPassword);

        void SaveEipAuthenticationParameters(EipAuthenticationConfigurationV1 authConfiguration);

        MdmMetricsSettings LoadMetricsSettings(string hostId = MdmConstants.AllHostsId);
        void ReloadMetricsSettingsIfNeeded(string hostId = MdmConstants.AllHostsId);
        void SaveMetricsSettings(MdmMetricsSettings settings, string hostId);
        List<string> GetCustomMetricsConfigurationServers();
        void ResetMetricsSettings(string hostId);
        void UpdateMetaMetricsCounters();
        void RecreateMetricsExporters();
        void AddZeroToMetricsCounters();
        List<string> GetCustomVSConfigurationServers(string virtualServiceName);

        MdmTracesSettings LoadTracesSettings(string hostId = MdmConstants.AllHostsId);
        InternalMdmTracesSettingsOutcomeV1 TryLoadTracesSettings(string hostId = MdmConstants.AllHostsId);
        void ReloadTracesSettingsIfNeeded(string hostId = MdmConstants.AllHostsId);
        void SaveTracesSettings(MdmTracesSettings settings, string hostId, bool disableSavedConfiguration = false);

        MdmHealthSettings LoadHealthSettings(string hostId = MdmConstants.AllHostsId);
        InternalMdmHealthSettings TryLoadHealthSettings(string hostId = MdmConstants.AllHostsId);
        void ReloadHealthSettingsIfNeeded(string hostId = MdmConstants.AllHostsId);

        List<OperatorV1> SearchForLinkedOperators(string companyProfileId, string companyId);

        CompanyV1 LoadCompany(string id);

        List<CompanyV1> SearchCompanies(bool applyLoggedUserRules, CompanyV1Filters filters, TrnSearchSettingsV1 settings);

        List<CompanyProfileV1> SearchCompanyProfiles(string masterCompanyProfileId, CompanyProfileV1Filters filters, TrnSearchSettingsV1 settings);

        string BuildMasterCompanyProfileIdForLoggedUser();

        List<CompanyProfileV1> SearchForLoggedUserCompanyProfiles(CompanyProfileV1Filters filters, TrnSearchSettingsV1 settings);

        List<CompanyV1> SearchForLoggedUserAvailableCompanies(CompanyV1Filters filters, TrnSearchSettingsV1 settings);

        List<UserV1> SearchUsers(bool applyLoggedUserRules, UserV1Filters filters, TrnSearchSettingsV1 settings);

        List<SwMenuItemV1> SearchForLoggedUserEnabledSwMenuItems(SwMenuItemV1Filters filters, TrnSearchSettingsV1 settings);

        List<SwMenuItemV1> SearchForCompanyAllowedMenus(SwMenuItemV1Filters filters, TrnSearchSettingsV1 settings);

        List<SwFeatureV1> SearchForCompanyAllowedFeatures(SwFeatureV1Filters filters, TrnSearchSettingsV1 settings);

        List<string> SearchForEnabledModuleCodes(string companyId, params string[] codes);

        bool IsModuleCodeEnabled(string companyId, string code);

        List<CompanyMainInfoV1> SearchForCompaniesWithModuleEnabled(string moduleCode, TrnSearchSettingsV1 settings);

        List<string> SearchForCompanyIdsWithModuleEnabled(string moduleCode, TrnSearchSettingsV1 settings);

        List<string> SearchForCompanyIdsWithModulesEnabled(string[] moduleCode, TrnSearchSettingsV1 settings);

        string GetEipAuthToken();

        List<SwSettingBaseInfoV1> SearchForCompanySwSettingBaseInfo(string companyId, TrnStringArrayFilter parameters);

        string GetCompanyCleanId(string companyId);

        string GetCompanyIdFromInternalId(string companyInternalId);

        string GetCompanyInternalIdFromId(string companyId);

        string GetCompanyIdFromExternalId(string companyExternalId);

        CultureInfo TryGetCompanyCultureInfoFromInternalId(string companyInternalId);

        UserFileV1 LoadUserFile(string id);

        UserFileV1 SaveUserFile(TrnWebApiFile file);

        InternalSwMassiveOperationInfoV1 EnqueueSoftwareMassiveOperation(string pluginName, TrnOperationKind kind, TrnOperationTarget target,
                                                                            UploadedUserFileInfoV1 fileInfo,
                                                                            string dataType,
                                                                            MdmServiceKind? service,
                                                                            string requestUserId,
                                                                            string requestOperatorId);

        InternalSwMassiveOperationInfoV1 EnqueueSoftwareMassiveOperation<T>(string pluginName, TrnOperationKind kind, TrnOperationTarget target,
                                                                            UploadedUserFileInfoV1 fileInfo,
                                                                            string dataType,
                                                                            MdmServiceKind? service,
                                                                            string requestUserId,
                                                                            string requestOperatorId,
                                                                            T entities) where T : class;

        DefaultWorkOrderCommandSettingsV1 LoadDefaultCommandSettings(string companyId);

        DefaultWorkOrderCommandSettingsV1 CreateDefaultCommandSettings(string companyId, DefaultWorkOrderCommandSettingsV1 dto);

        List<SwModuleActivationInfoV1> UpdateForDataSet(List<SwModuleActivationInfoV1> dtoItems);

        List<SwModuleActivationInfoV1> SearchSwModuleActivationInfo(SwModuleActivationInfoV1Filters filters, TrnSearchSettingsV1 settings);

        T GetVirtualServiceConfigurationByHostIdOrDefault<T>(string param, string hostId = MdmConstants.AllHostsId);

        string LoadCompanySwSetting(string companyId, string mdmSwSettingConstants);

        List<SwFeatureV1> SearchSwFeatures(string swProfileId, TrnSearchSettingsV1 settings);

        SwProfileReducedV1 LoadSwProfileByOperator(string operatorId);

        SwSettingV1 CreateOrUpdateCompanySwSetting(string companyId, string param, string value);

        RetiAmmProxySettingsV1 LoadRetiAmmProxySettings(string companyId);

        List<AppDictionaryV1> SearchAppDictionariesForSuggestionEngine(TrnLanguage language, string code = null);

        bool IsMCDMEnabled(string companyId);

        string LoadCompanyIdFromOperatorId(string operatorId);

        bool IsRetiErpMode(string companyId);

        void ThrowForAbsenceOfModule(string moduleDescription = null);

        void LoadCompanyModes(ConcurrentDictionary<string, string> companyInternalIdEipModeMapping);
    }
}