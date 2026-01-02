using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.Unit;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Attachments;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanyProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Diagnostics.Metrics;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.MdmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RetiAmmProxy;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwFeatures;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMenuItems;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammResources;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.UserFiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.Auth;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Companies;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.CompanyProfiles;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Diagnostics.Metrics;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Operators;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwFeatures;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwMenuItems;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwProfiles;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.TammResources;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.UserFiles;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Users;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Users.Auth;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.VirtualServiceConfiguration;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Attachments;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CompanyProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.MdmSetting;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Operators;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwFeatures;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwMassiveOperation;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwMenuItems;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammResources;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Users;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Users.Auth;
using Terranova.WebApi;
using Terranova.WebApi.IO;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Tobin;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1
{
    public class MdmFrameworkServices : IMdmFrameworkServices
    {
        private Lazy<ICompanyV1Service> _svcCompanyV1;
        private Lazy<ICompanyProfileV1Service> _svcCompanyProfileV1;
        private Lazy<IOperatorV1Service> _svcOperatorV1;
        private Lazy<ISwFeatureV1Service> _svcSwFeatureV1;
        private Lazy<ISwModuleActivationInfoV1Service> _svcSwModuleActivationInfoV1;
        private Lazy<ISwSettingV1Service> _svcSwSettingV1;
        private Lazy<ISwProfileV1Service> _svcSwProfileV1;
        private Lazy<IUserV1Service> _svcUserV1;
        private Lazy<IAuthV1Service> _svcAuthV1;
        private Lazy<IUserFileV1Service> _svcUserFileV1;
        private Lazy<ISwMassiveOperationV1Service> _svcSwMassiveOperationV1;
        private Lazy<IMdmSettingV1Service> _svcMdmSettings;
        private Lazy<ISwMenuItemV1Service> _svcSwMenuItemV1;
        private Lazy<ITammResourceV1Service> _svcTammResourceV1;
        private Lazy<IMetricsV1Service> _svcMetricsV1;
        private IMdmUnitOfWork _unitOfWork;

        public EipAuthenticationConfigurationV1 LoadEipAuthenticationParameters(bool decryptPassword)
        {
            EipAuthenticationConfigurationV1 result = _svcMdmSettings.Value.LoadEipAuthenticationParameters(decryptPassword);
            return result;
        }

        public void SaveEipAuthenticationParameters(EipAuthenticationConfigurationV1 authConfiguration)
        {
            if (authConfiguration == null)
                throw new TrnMissingParameterException(_unitOfWork.Context.Resources, MdmProperty.AuthInfo);

            _svcMdmSettings.Value.SaveEipAuthenticationParameters(authConfiguration);
        }

        public MdmMetricsSettings LoadMetricsSettings(string hostId = MdmConstants.AllHostsId)
        {
            if (hostId.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(_unitOfWork.Context.Resources, nameof(hostId));

            MdmMetricsSettings result = _svcMdmSettings.Value.LoadMetricsSettings(hostId);
            return result;
        }

        public void ReloadMetricsSettingsIfNeeded(string hostId = MdmConstants.AllHostsId)
        {
            if (hostId.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(_unitOfWork.Context.Resources, nameof(hostId));

            _svcMdmSettings.Value.ReloadMetricsSettingsIfNeeded(hostId);
        }

        public void SaveMetricsSettings(MdmMetricsSettings settings, string serverName)
        {
            if (settings == null)
                throw new TrnMissingParameterException(_unitOfWork.Context.Resources, MdmProperty.MetricsSettings);

            _svcMdmSettings.Value.SaveMetricsSettings(settings, serverName);
        }

        public List<string> GetCustomMetricsConfigurationServers()
        {
            return _svcMdmSettings.Value.GetCustomMetricsConfigurationServers();
        }

        public List<string> GetCustomVSConfigurationServers(string virtualServiceName)
        {
            return _svcMdmSettings.Value.GetCustomVirtualServiceConfigurationServers(virtualServiceName);
        }

        public void ResetMetricsSettings(string hostId)
        {
            _svcMdmSettings.Value.InvalidateMetricsSettings(hostId);
        }

        public void UpdateMetaMetricsCounters()
        {
            _svcMetricsV1.Value.UpdateMetaMetricsCounters();
        }

        public void RecreateMetricsExporters()
        {
            _svcMetricsV1.Value.RecreateExporters();
        }

        public void AddZeroToMetricsCounters()
        {
            _svcMetricsV1.Value.AddZeroToMetricsCounters();
        }

        public MdmTracesSettings LoadTracesSettings(string hostId = MdmConstants.AllHostsId)
        {
            if (hostId.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(_unitOfWork.Context.Resources, nameof(hostId));

            MdmTracesSettings result = _svcMdmSettings.Value.LoadTracesSettings(hostId);
            return result;
        }

        public InternalMdmTracesSettingsOutcomeV1 TryLoadTracesSettings(string hostId = MdmConstants.AllHostsId)
        {
            if (hostId.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(_unitOfWork.Context.Resources, nameof(hostId));

            InternalMdmTracesSettingsOutcomeV1 result = _svcMdmSettings.Value.TryLoadTracesSettings(hostId);
            return result;
        }

        public void ReloadTracesSettingsIfNeeded(string hostId = MdmConstants.AllHostsId)
        {
            if (hostId.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(_unitOfWork.Context.Resources, nameof(hostId));

            _svcMdmSettings.Value.ReloadTracesSettingsIfNeeded(hostId);
        }

        public void SaveTracesSettings(MdmTracesSettings settings, string serverName, bool disableSavedConfiguration = false)
        {
            if (!disableSavedConfiguration && settings == null)
                throw new TrnMissingParameterException(_unitOfWork.Context.Resources, MdmProperty.TracesSettings);

            _svcMdmSettings.Value.SaveTracesSettings(settings, serverName, disableSavedConfiguration);
        }

        public MdmHealthSettings LoadHealthSettings(string hostId = MdmConstants.AllHostsId)
        {
            if (hostId.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(_unitOfWork.Context.Resources, nameof(hostId));

            MdmHealthSettings result = _svcMdmSettings.Value.LoadHealthSettings(hostId);
            return result;
        }

        public InternalMdmHealthSettings TryLoadHealthSettings(string hostId = MdmConstants.AllHostsId)
        {
            if (hostId.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(_unitOfWork.Context.Resources, nameof(hostId));

            InternalMdmHealthSettings result = _svcMdmSettings.Value.TryLoadHealthSettings(hostId);
            return result;
        }

        public void ReloadHealthSettingsIfNeeded(string hostId = MdmConstants.AllHostsId)
        {
            if (hostId.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(_unitOfWork.Context.Resources, nameof(hostId));

            _svcMdmSettings.Value.ReloadHealthSettingsIfNeeded(hostId);
        }

        public List<OperatorV1> SearchForLinkedOperators(string companyProfileId, string companyId)
        {
            var filters = new OperatorV1Filters()
            {
                CompanyId = new TrnStringArrayFilter(companyId),
                CompanyProfileId = new TrnStringFilter(companyProfileId)
            };

            var items = _svcOperatorV1.Value.Search(false, filters, new TrnSearchSettingsV1());
            return items;
        }

        public SwProfileReducedV1 LoadSwProfileByOperator(string operatorId)
        {
            var ope = _svcOperatorV1.Value.Load(operatorId);
            return ope?.SwProfile;
        }

        public List<CompanyV1> SearchCompanies(bool applyLoggedUserRules, CompanyV1Filters filters, TrnSearchSettingsV1 settings)
        {
            filters = filters ?? new CompanyV1Filters();
            settings = settings ?? new TrnSearchSettingsV1();

            var items = _svcCompanyV1.Value.Search(applyLoggedUserRules, filters, settings);
            return items;
        }

        public CompanyV1 LoadCompany(string id)
        {
            var item = _svcCompanyV1.Value.Load(id);
            return item;
        }

        public string BuildMasterCompanyProfileIdForLoggedUser()
        {
            var id = _svcCompanyProfileV1.Value.BuildMasterCompanyProfileIdForLoggedUser();
            return id;
        }

        public List<CompanyProfileV1> SearchCompanyProfiles(string masterCompanyProfileId, CompanyProfileV1Filters filters, TrnSearchSettingsV1 settings)
        {
            settings = settings ?? new TrnSearchSettingsV1();
            filters = filters ?? new CompanyProfileV1Filters();

            var items = _svcCompanyProfileV1.Value.Search(masterCompanyProfileId, filters, settings);
            return items;
        }

        public List<CompanyProfileV1> SearchForLoggedUserCompanyProfiles(CompanyProfileV1Filters filters, TrnSearchSettingsV1 settings)
        {
            settings = settings ?? new TrnSearchSettingsV1();
            filters = filters ?? new CompanyProfileV1Filters();

            var items = _svcCompanyProfileV1.Value.Search(true, filters, settings);
            return items;
        }

        public List<CompanyV1> SearchForLoggedUserAvailableCompanies(CompanyV1Filters filters, TrnSearchSettingsV1 settings)
        {
            filters = filters ?? new CompanyV1Filters();
            settings = settings ?? new TrnSearchSettingsV1();

            var items = _svcCompanyV1.Value.SearchAvailableCompaniesForLoggedUser(filters, settings);
            return items;
        }

        public List<UserV1> SearchUsers(bool applyLoggedUserRules, UserV1Filters filters, TrnSearchSettingsV1 settings)
        {
            filters = filters ?? new UserV1Filters();
            settings = settings ?? new TrnSearchSettingsV1();

            var items = _svcUserV1.Value.Search(applyLoggedUserRules, filters, settings);
            return items;
        }

        public List<SwMenuItemV1> SearchForLoggedUserEnabledSwMenuItems(SwMenuItemV1Filters filters, TrnSearchSettingsV1 settings)
        {
            filters = filters ?? new SwMenuItemV1Filters();
            settings = settings ?? new TrnSearchSettingsV1();

            var items = _svcSwProfileV1.Value.SearchForLoggedUserEnabledSwMenus(filters, settings);
            return items;
        }

        public List<SwMenuItemV1> SearchForCompanyAllowedMenus(SwMenuItemV1Filters filters, TrnSearchSettingsV1 settings)
        {
            filters = filters ?? new SwMenuItemV1Filters();
            settings = settings ?? new TrnSearchSettingsV1();

            var items = _svcSwProfileV1.Value.SearchForCompanyAllowedMenus(filters, settings);
            return items;
        }

        public List<SwFeatureV1> SearchForCompanyAllowedFeatures(SwFeatureV1Filters filters, TrnSearchSettingsV1 settings)
        {
            filters = filters ?? new SwFeatureV1Filters();
            settings = settings ?? new TrnSearchSettingsV1();

            var items = _svcSwProfileV1.Value.SearchForCompanyAllowedFeatures(filters, settings);
            return items;
        }

        public List<string> SearchForEnabledModuleCodes(string companyId, params string[] codes)
        {
            var items = _svcSwModuleActivationInfoV1.Value.SearchForEnabledModuleCodes(companyId, codes);
            return items;
        }

        public List<CompanyMainInfoV1> SearchForCompaniesWithModuleEnabled(string moduleCode, TrnSearchSettingsV1 settings)
        {
            settings = settings ?? new TrnSearchSettingsV1();

            var items = _svcSwModuleActivationInfoV1.Value.SearchForCompaniesWithModuleEnabled(moduleCode, settings);
            return items;
        }

        public List<string> SearchForCompanyIdsWithModuleEnabled(string moduleCode, TrnSearchSettingsV1 settings)
        {
            var companies = SearchForCompaniesWithModuleEnabled(moduleCode, settings);

            var companyIdItems = companies?.Select(x => x.Id)?.ToList() ?? new List<string>();
            return companyIdItems;
        }

        public List<string> SearchForCompanyIdsWithModulesEnabled(string[] moduleCodes, TrnSearchSettingsV1 settings)
        {
            var companyIdItems = _svcSwModuleActivationInfoV1.Value.SearchForCompanyIdsWithModulesEnabled(moduleCodes, settings);

            return companyIdItems;
        }

        public bool IsModuleCodeEnabled(string companyId, string code)
        {
            var items = _svcSwModuleActivationInfoV1.Value.SearchForEnabledModuleCodes(companyId, new string[] { code });
            return items != null && items.Contains(code);
        }

        public string GetEipAuthToken()
        {
            var eipAuthParameters = LoadEipAuthenticationParameters(true);
            var token = _svcAuthV1.Value.GetEipAuthToken(eipAuthParameters);
            return token;
        }

        public List<SwSettingBaseInfoV1> SearchForCompanySwSettingBaseInfo(string companyId, TrnStringArrayFilter parameters)
        {
            var items = _svcSwSettingV1.Value.Search(companyId, parameters);
            return items;
        }

        public string LoadCompanySwSetting(string companyId, string swSettingKey)
        {
            string value = null;

            if (!swSettingKey.IsNullOrEmpty())
            {
                var items = SearchForCompanySwSettingBaseInfo(companyId, new TrnStringArrayFilter(swSettingKey));
                if (!items.IsNullOrEmpty() && items.Count == 1)
                    value = items.First().Value;
            }

            return value;
        }

        public DefaultWorkOrderCommandSettingsV1 LoadDefaultCommandSettings(string companyId)
        {
            var item = _svcSwSettingV1.Value.LoadDefaultCommandSettings(companyId);
            return item;
        }

        public DefaultWorkOrderCommandSettingsV1 CreateDefaultCommandSettings(string companyId, DefaultWorkOrderCommandSettingsV1 dto)
        {
            var item = _svcSwSettingV1.Value.CreateDefaultCommandSettings(companyId, dto);
            return item;
        }

        public string GetCompanyCleanId(string companyId)
        {
            string cleanId = _svcCompanyV1.Value.GetCleanId(companyId);
            return cleanId;
        }

        public string GetCompanyIdFromInternalId(string companyInternalId)
        {
            string cleanId = _svcCompanyV1.Value.GetIdFromInternalId(companyInternalId);
            return cleanId;
        }

        public string GetCompanyInternalIdFromId(string companyId)
        {
            string cleanId = _svcCompanyV1.Value.GetInternalIdFromId(companyId);
            return cleanId;
        }

        public string GetCompanyIdFromExternalId(string companyExternalId)
        {
            string cleanId = _svcCompanyV1.Value.GetIdFromExternalId(companyExternalId);
            return cleanId;
        }

        public CultureInfo TryGetCompanyCultureInfoFromInternalId(string companyInternalId)
        {
            CultureInfo result = null;
            try
            {
                var externalId = GetCompanyIdFromInternalId(companyInternalId);
                var company = LoadCompany(externalId);

                result = company?.Language?.Value?.ToCultureInfo();
            }
            catch (Exception ex)
            {
                _ = ex;
            }

            return result;
        }

        public UserFileV1 LoadUserFile(string id)
        {
            return _svcUserFileV1.Value.Load(id);
        }

        public UserFileV1 SaveUserFile(TrnWebApiFile file)
        {
            return _svcUserFileV1.Value.SaveFile(file);
        }

        public InternalSwMassiveOperationInfoV1 EnqueueSoftwareMassiveOperation(string pluginName, TrnOperationKind kind, TrnOperationTarget target,
                                                                                UploadedUserFileInfoV1 fileInfo,
                                                                                string dataType, MdmServiceKind? service,
                                                                                string requestUserId,
                                                                                string requestOperatorId)
        {
            return _svcSwMassiveOperationV1.Value.Enqueue(pluginName, kind, target, fileInfo, dataType, service, requestUserId, requestOperatorId);
        }

        public InternalSwMassiveOperationInfoV1 EnqueueSoftwareMassiveOperation<T>(string pluginName, TrnOperationKind kind, TrnOperationTarget target,
                                                                                   UploadedUserFileInfoV1 fileInfo,
                                                                                   string dataType, MdmServiceKind? service,
                                                                                   string requestUserId,
                                                                                   string requestOperatorId,
                                                                                   T entities) where T : class
        {
            return _svcSwMassiveOperationV1.Value.Enqueue(pluginName, kind, target, fileInfo, dataType, service, requestUserId, requestOperatorId, entities);
        }

        public List<SwModuleActivationInfoV1> UpdateForDataSet(List<SwModuleActivationInfoV1> dtoItems)
        {
            List<SwModuleActivationInfoV1> moduleItems = _svcSwModuleActivationInfoV1.Value.UpdateForDataSet(dtoItems);
            return moduleItems;
        }

        public List<SwModuleActivationInfoV1> SearchSwModuleActivationInfo(SwModuleActivationInfoV1Filters filters, TrnSearchSettingsV1 settings)
        {
            List<SwModuleActivationInfoV1> moduleItems = _svcSwModuleActivationInfoV1.Value.Search(filters, settings);
            return moduleItems;
        }

        public T GetVirtualServiceConfigurationByHostIdOrDefault<T>(string param, string hostId = MdmConstants.AllHostsId)
        {
            return _svcMdmSettings.Value.GetConfigurationByHostIdOrDefault<T>(param, hostId);
        }

        public List<SwFeatureV1> SearchSwFeatures(string swProfileId, TrnSearchSettingsV1 settings)
        {
            settings = settings ?? new TrnSearchSettingsV1();

            var swFeatures = _svcSwFeatureV1.Value.SearchBySwProfile(swProfileId, settings);
            return swFeatures;
        }

        public SwSettingV1 CreateOrUpdateCompanySwSetting(string companyId, string param, string value)
        {
            var swSetting = _svcSwSettingV1.Value.CreateOrUpdate(companyId, param, value);
            return swSetting;
        }

        public RetiAmmProxySettingsV1 LoadRetiAmmProxySettings(string companyId)
        {
            return _svcSwSettingV1.Value.LoadRetiAmmProxySettings(companyId);
        }

        public List<AppDictionaryV1> SearchAppDictionariesForSuggestionEngine(TrnLanguage language, string code = null)
        {
            var dictionaries = new List<AppDictionaryV1>();

            if (code.IsNullOrEmpty() || code == MdmConstants.AppDictionaryHesProtocols)
            {
                AppDictionaryV1 dictionary = _svcTammResourceV1.Value.SearchForHesProtocolCodeSuggestionEngine(language);

                if (dictionary != null)
                    dictionaries.Add(dictionary);
            }

            if (code.IsNullOrEmpty() || code == MdmConstants.AppDictionaryMenu)
            {
                AppDictionaryV1 dictionary = _svcSwMenuItemV1.Value.SearchForSuggestionEngine(language);

                if (dictionary != null)
                    dictionaries.Add(dictionary);
            }

            if (code.IsNullOrEmpty() || code == MdmConstants.AppDictionaryMunicipalities)
            {
                AppDictionaryV1 dictionary = _svcTammResourceV1.Value.SearchForMunicipalitySuggestionEngine();

                if (dictionary != null)
                    dictionaries.Add(dictionary);
            }

            return dictionaries;
        }

        public bool IsMCDMEnabled(string companyId)
        {
            var settings = SearchForCompanySwSettingBaseInfo(companyId, new TrnStringArrayFilter(MdmSwSettingConstants.ParamCodeForMCDM));
            var mcdmSetting = settings.Find(el => el.Key == MdmSwSettingConstants.ParamCodeForMCDM) ?? new SwSettingBaseInfoV1();

            bool isEnabled = settings.IsNullOrEmpty() || !mcdmSetting.Value.IsNullOrEmpty();
            return isEnabled;
        }

        public string LoadCompanyIdFromOperatorId(string operatorId)
        {
            string companyId = _svcOperatorV1.Value.LoadCompanyIdFromOperatorId(operatorId);
            return companyId;
        }

        public bool IsRetiErpMode(string companyId)
        {
            var erpCode = LoadCompanySwSetting(companyId, MdmSwSettingConstants.ParamCodeForErpMode);

            bool isReti = erpCode.IsNullOrEmpty() || erpCode == MdmErpCode.ErpTerranovaReti;
            return isReti;
        }

        public void ThrowForAbsenceOfModule(string moduleDescription = null)
        {
            string errorMessage = null;

            try
            {
                errorMessage = _unitOfWork.Resources.GetResource("ModuleDisabled", _unitOfWork.Context.User.GetCultureInfo());
            }
            catch (Exception ex)
            {
                _ = ex;
            }

            string moduleMessage = !moduleDescription.IsNullOrEmpty() ? $"({moduleDescription})" : null;

            throw new TrnUnauthorizedResourceException(_unitOfWork.Resources, $"{errorMessage} {moduleMessage}");
        }

        public void Setup(IMdmUnitOfWork setup)
        {
            var repoCompany = new Lazy<ICompanyV1Repository>(() => new CompanyV1DbRepository());
            var repoCompanyProfile = new Lazy<ICompanyProfileV1Repository>(() => new CompanyProfileV1DbRepository());
            var repoSwProfile = new Lazy<ISwProfileV1Repository>(() => new SwProfileV1DbRepository());
            var repoOperator = new Lazy<IOperatorV1Repository>(() => new OperatorV1DbRepository());
            var repoSwFeature = new Lazy<ISwFeatureV1Repository>(() => new SwFeatureV1DbRepository());
            var repoSwModuleActivation = new Lazy<ISwModuleActivationInfoV1Repository>(() => new SwModuleActivationInfoV1DbRepository());
            var repoSwSetting = new Lazy<ISwSettingV1Repository>(() => new SwSettingV1DbRepository());
            var repoAuth = new Lazy<IAuthV1Repository>(() => new AuthV1EIPRepository());
            var repoUser = new Lazy<IUserV1Repository>(() => new UserV1DbRepository());
            var repoAttachments = new Lazy<IAttachmentV1Repository>(() => new AttachmentV1DbRepository());
            var repoFirmware = new Lazy<IDeviceFirmwareV1Repository>(() => new DeviceFirmwareV1DbRepository());
            var repoFileStorage = new Lazy<IFileStorageV1Repository>(() => new FileStorageV1FileSystemRepository());
            var repoSwMassiveOperation = new Lazy<ISwMassiveOperationV1Repository>(() => new SwMassiveOperationV1DbRepository());
            var repoSettings = new Lazy<IMdmSettingV1Repository>(() => new MdmSettingV1DbRepository());
            var repoSwMenuItem = new Lazy<ISwMenuItemV1Repository>(() => new SwMenuItemV1DbRepository());
            var repoTammUserResources = new Lazy<ITammUserResourceV1Repository>(() => new TammResourceV1DbRepository());
            var repoTammGeneralResources = new Lazy<ITammGeneralResourceV1Repository>(() => new TammResourceV1EnumRepository());

            _unitOfWork = setup;

            _svcCompanyV1 = new Lazy<ICompanyV1Service>(() => new CompanyV1Service(repoCompany.Value)
            { UnitOfWork = setup });

            _svcCompanyProfileV1 = new Lazy<ICompanyProfileV1Service>(() => new CompanyProfileV1Service(repoCompanyProfile.Value, repoCompany.Value)
            { UnitOfWork = setup });

            _svcOperatorV1 = new Lazy<IOperatorV1Service>(() => new OperatorV1Service(repoOperator.Value, repoSwProfile.Value)
            { UnitOfWork = setup });

            _svcSwFeatureV1 = new Lazy<ISwFeatureV1Service>(() => new SwFeatureV1Service(repoSwFeature.Value, repoSwProfile.Value)
            { UnitOfWork = setup });

            _svcSwModuleActivationInfoV1 = new Lazy<ISwModuleActivationInfoV1Service>(() => new SwModuleActivationInfoV1Service(repoSwModuleActivation.Value)
            { UnitOfWork = setup });

            _svcSwSettingV1 = new Lazy<ISwSettingV1Service>(() => new SwSettingV1Service(repoSwSetting.Value)
            { UnitOfWork = setup });

            _svcSwProfileV1 = new Lazy<ISwProfileV1Service>(() => new SwProfileV1Service(repoSwProfile.Value)
            { UnitOfWork = setup });

            _svcUserV1 = new Lazy<IUserV1Service>(() => new UserV1Service(repoUser.Value, repoAuth.Value, repoCompany.Value, repoOperator.Value)
            { UnitOfWork = setup });

            _svcAuthV1 = new Lazy<IAuthV1Service>(() => new AuthV1Service(repoUser.Value, repoAuth.Value, repoOperator.Value)
            { UnitOfWork = setup });

            _svcUserFileV1 = new Lazy<IUserFileV1Service>(() => new UserFileV1Service(repoAttachments.Value, repoFileStorage.Value, repoSwMassiveOperation.Value, repoFirmware.Value)
            { UnitOfWork = setup });

            _svcSwMassiveOperationV1 = new Lazy<ISwMassiveOperationV1Service>(() => new SwMassiveOperationV1Service(repoSwMassiveOperation.Value)
            { UnitOfWork = setup });

            _svcMdmSettings = new Lazy<IMdmSettingV1Service>(() => new MdmSettingV1Service(repoSettings.Value)
            { UnitOfWork = setup });

            _svcSwMenuItemV1 = new Lazy<ISwMenuItemV1Service>(() => new SwMenuItemV1Service(repoSwMenuItem.Value)
            { UnitOfWork = setup });

            _svcTammResourceV1 = new Lazy<ITammResourceV1Service>(() => new TammResourceV1Service(repoTammGeneralResources.Value, repoTammUserResources.Value)
            { UnitOfWork = setup });

            _svcMetricsV1 = new Lazy<IMetricsV1Service>(() => new MetricsV1Service()
            { UnitOfWork = setup });
        }

        public void LoadCompanyModes(ConcurrentDictionary<string, string> companyInternalIdEipModeMapping)
        {
            try
            {
                companyInternalIdEipModeMapping.Clear();

                var companies = SearchCompanies(false, null, new TrnSearchSettingsV1());
                foreach (var company in companies)
                {
                    var companyMode = LoadCompanySwSetting(company.Id, MdmSwSettingConstants.ParamCodeForMetricsEipMode);

                    if (!companyMode.IsNullOrEmpty() && !companyInternalIdEipModeMapping.ContainsKey(company.InternalId))
                    {
                        companyInternalIdEipModeMapping.TryAdd(company.InternalId, companyMode);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error loading company modes: {ex.Message}");
            }
        }
    }
}
