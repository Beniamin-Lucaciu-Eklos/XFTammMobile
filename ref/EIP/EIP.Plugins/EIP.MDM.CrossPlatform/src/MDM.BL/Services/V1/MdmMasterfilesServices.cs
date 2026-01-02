using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.MasterfilesManagementSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ServedMunicipalities;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ServedMunicipalitiesStreets;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.ServedMunicipalities;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.ServedMunicipalitiesStreets;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseDevices;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1
{
    public class MdmMasterfilesServices : IMdmMasterfilesServices
    {
        private Lazy<IWarehouseDeviceV1Service> _svcWarehouseDeviceV1;
        private Lazy<ISupplyPointMeterV1Service> _svcSupplyPointMeterV1;
        private Lazy<ISupplyPointV1Service> _svcSupplyPointV1;
        private Lazy<IHesPluginV1Service> _svcHesPluginV1;

        public void Use(Lazy<IMdmUnitOfWork> dependency)
        {
            var repoWarehouseDevice = new Lazy<IWarehouseDeviceV1Repository>(() => new WarehouseDeviceV1DbRepository());
            var repoFileStorage = new Lazy<IFileStorageV1Repository>(() => new FileStorageV1FileSystemRepository());
            var repoSupplyPointMeter = new Lazy<ISupplyPointMeterV1Repository>(() => new SupplyPointMeterV1DbRepository());
            var repoSupplyPoint = new Lazy<ISupplyPointV1Repository>(() => new SupplyPointV1DbRepository());
            var repoServedMunicipality = new Lazy<IServedMunicipalityV1Repository>(() => new ServedMunicipalityV1DbRepository());
            var repoServedMunicipalityStreet = new Lazy<IServedMunicipalityStreetV1Repository>(() => new ServedMunicipalityStreetV1DbRepository());
            var repoHesPlugin = new Lazy<IHesPluginV1Repository>(() => new HesPluginV1DbRepository());
            var repoEventTrigger = new Lazy<IEventTriggerRepository>(() => new EventTriggerV1DBRepository());
            var repoCompany = new Lazy<ICompanyV1Repository>(() => new CompanyV1DbRepository());
            var repoSwSetting = new Lazy<ISwSettingV1Repository>(() => new SwSettingV1DbRepository());

            _svcWarehouseDeviceV1 = new Lazy<IWarehouseDeviceV1Service>(() =>
            {
                var service = new WarehouseDeviceV1Service(repoWarehouseDevice.Value, repoFileStorage.Value, repoEventTrigger.Value, repoHesPlugin.Value)
                { UnitOfWork = dependency.Value };
                return service;
            });

            _svcSupplyPointMeterV1 = new Lazy<ISupplyPointMeterV1Service>(() =>
            {
                var service = new SupplyPointMeterV1Service(repoSupplyPointMeter.Value, repoFileStorage.Value, repoEventTrigger.Value)
                { UnitOfWork = dependency.Value };
                return service;
            });

            _svcSupplyPointV1 = new Lazy<ISupplyPointV1Service>(() =>
            {
                var service = new SupplyPointV1Service(repoSupplyPoint.Value, repoServedMunicipality.Value, repoServedMunicipalityStreet.Value, repoEventTrigger.Value)
                { UnitOfWork = dependency.Value };
                return service;
            });

            _svcHesPluginV1 = new Lazy<IHesPluginV1Service>(() =>
            {
                var service = new HesPluginV1Service(repoHesPlugin.Value, repoEventTrigger.Value)
                { UnitOfWork = dependency.Value };
                return service;
            });
        }

        public void Use(IMdmUnitOfWork dependency)
        {
            Use(dependency.AsLazy());
        }

        public SupplyPointReducedV1 LoadSupplyPointByCode(MdmServiceKind service, string supplyPointCode)
        {
            var item = _svcSupplyPointV1.Value.LoadByCode(service, supplyPointCode);
            return item;
        }

        public WarehouseDeviceV1 LoadWarehouseDeviceByExternalIdentifier(TrnStringFilter serialNumber, TrnStringFilter remoteReadingId)
        {
            var item = _svcWarehouseDeviceV1.Value.LoadByExternalIdentifier(serialNumber, remoteReadingId);
            return item;
        }

        public List<WarehouseDeviceV1> SearchWarehouseDevices(WarehouseDeviceV1Constraints constraints, WarehouseDeviceV1Filters filters, TrnSearchSettingsV1 settings, bool applyLoggedUserRules)
        {
            var items = _svcWarehouseDeviceV1.Value.Search(constraints, filters, settings, applyLoggedUserRules);
            return items;
        }

        public List<WarehouseDeviceV1> SearchByExternalIdentifier(MdmServiceKind service, string companyId, TrnStringFilter serialNumberFilter, TrnStringFilter remoteReadingIdFilter, TrnSearchSettingsV1 searchSettings)
        {
            var items = _svcWarehouseDeviceV1.Value.SearchByExternalIdentifier(service, companyId, serialNumberFilter, remoteReadingIdFilter, searchSettings);
            return items;
        }

        public InternalSupplyPointMeterV1 SearchForCurrentSupplyPointMeterOrDefault(TrnStringFilter deviceId, TrnStringFilter supplyPointId, TrnStringFilter supplyPointCode, TrnSearchSettingsV1 settings)
        {
            settings = settings ?? new TrnSearchSettingsV1();

            var item = _svcSupplyPointMeterV1.Value.SearchForCurrentOrDefault(deviceId, supplyPointId, supplyPointCode, settings);
            return item;
        }

        public InternalHesPluginV1 LoadDefaultCompanyHesPlugin(string companyId)
        {
            var item = _svcHesPluginV1.Value.LoadCompanyDefault(companyId);
            return item;
        }

        public InternalHesPluginV1 LoadHesPluginByDeviceSerialNumberOrCompanyDefault(string deviceSerialNumber, string companyId)
        {
            var item = _svcHesPluginV1.Value.LoadOrCompanyDefault(deviceSerialNumber, null, null, companyId);
            return item;
        }

        public InternalHesPluginV1 LoadHesPluginByDeviceIdOrCompanyDefault(string deviceId, string companyId)
        {
            var item = _svcHesPluginV1.Value.LoadByDeviceIdOrCompanyDefault(deviceId, companyId);
            return item;
        }

        public InternalHesPluginV1 LoadHesPluginByRemoteReadingIdOrCompanyDefault(string remoteReadingId, string companyId)
        {
            var item = _svcHesPluginV1.Value.LoadOrCompanyDefault(null, null, remoteReadingId, companyId);
            return item;
        }

        public InternalHesPluginV1 LoadHesPluginBySupplyPointCodeOrCompanyDefault(string supplyPointCode, string companyId)
        {
            var item = _svcHesPluginV1.Value.LoadOrCompanyDefault(null, supplyPointCode, null, companyId);
            return item;
        }

        public InternalHesPluginV1 LoadHesPlugin(string id)
        {
            var item = _svcHesPluginV1.Value.Load(id);
            return item;
        }

        public InternalHesPluginV1 LoadHesPluginOrCompanyDefault(string id, string companyId)
        {
            var item = _svcHesPluginV1.Value.LoadOrCompanyDefault(id, companyId);
            return item;
        }

        public List<InternalHesPluginV1> SearchHesPlugins(bool applyLoggedUserRules, HesPluginV1Constraints constraints, HesPluginV1Filters filters, TrnSearchSettingsV1 settings)
        {
            var items = _svcHesPluginV1.Value.SearchForInternal(applyLoggedUserRules, constraints, filters, settings);
            return items;
        }

        public Tuple<Dictionary<string, SupplyPointMasterfilesManagementSettingsV1>, Dictionary<string, DeviceMasterfilesManagementSettingsV1>, Dictionary<string, SupplyPointDeviceMasterfilesManagementSettingsV1>> GetMasterFileTriggerSettingsForCompanies(IMdmContext context, List<CompanyV1> companies, Func<string, TrnStringArrayFilter, List<SwSettingBaseInfoV1>> searchForCompanySwSettingBaseInfo)
        {
            var result = new Tuple<Dictionary<string, SupplyPointMasterfilesManagementSettingsV1>, Dictionary<string, DeviceMasterfilesManagementSettingsV1>, Dictionary<string, SupplyPointDeviceMasterfilesManagementSettingsV1>>
                (new(), new(), new());

            var supplyPointSettingsByCompany = result.Item1;
            var warehouseDeviceSettingsByCompany = result.Item2;
            var supplyPointMeterSettingsByCompany = result.Item3;

            foreach (var company in companies)
            {
                var settings = searchForCompanySwSettingBaseInfo(company.Id, new TrnStringArrayFilter()
                {
                    Value = new List<string>() {
                        MdmSwSettingConstants.ParamCodeForMasterfileManagementDevice,
                        MdmSwSettingConstants.ParamCodeForMasterfileManagementSupplyPoint
                    }
                });

                foreach (var item in settings)
                {
                    if (item.Key == MdmSwSettingConstants.ParamCodeForMasterfileManagementDevice)
                    {
                        MasterfileDeviceTriggersFilter(context, item.Value, company.Id, warehouseDeviceSettingsByCompany);
                    }
                    if (item.Key == MdmSwSettingConstants.ParamCodeForMasterfileManagementSupplyPoint)
                    {
                        MasterfileSupplyPointTriggersFilter(context, item.Value, company.Id, supplyPointSettingsByCompany, supplyPointMeterSettingsByCompany);
                    }
                }
            }

            return result;
        }

        private void MasterfileDeviceTriggersFilter(IMdmContext context, string masterfileDeviceSwSettings, string companyId, Dictionary<string, DeviceMasterfilesManagementSettingsV1> deviceMasterfilesSettings)
        {
            var settings = masterfileDeviceSwSettings.TryDeserializeJson<DeviceMasterfilesManagementSettingsV1>(context);

            if (settings != null && settings.IsEnabled)
            {
                if (!settings.IsElectricServiceEnabled && settings.ElectricServiceEnabledTriggers != null)
                    settings.ElectricServiceEnabledTriggers.Clear();

                if (!settings.IsGasServiceEnabled && settings.GasServiceEnabledTriggers != null)
                    settings.GasServiceEnabledTriggers.Clear();

                if (!settings.IsWaterServiceEnabled && settings.WaterServiceEnabledTriggers != null)
                    settings.WaterServiceEnabledTriggers.Clear();

                deviceMasterfilesSettings.Add(companyId, settings);
            }
        }

        private void MasterfileSupplyPointTriggersFilter(IMdmContext context, string masterfileSupplyPointSwSettings, string companyId, Dictionary<string, SupplyPointMasterfilesManagementSettingsV1> supplyPointSettings, Dictionary<string, SupplyPointDeviceMasterfilesManagementSettingsV1> supplyPointMeterSettings)
        {
            var settings = masterfileSupplyPointSwSettings.TryDeserializeJson<SupplyPointMasterfilesManagementSettingsV1>(context);

            if (settings != null)
            {
                if (settings.IsEnabled)
                {
                    if (!settings.IsElectricServiceEnabled && settings.ElectricServiceEnabledTriggers != null)
                        settings.ElectricServiceEnabledTriggers.Clear();

                    if (!settings.IsGasServiceEnabled && settings.GasServiceEnabledTriggers != null)
                        settings.GasServiceEnabledTriggers.Clear();

                    if (!settings.IsWaterServiceEnabled && settings.WaterServiceEnabledTriggers != null)
                        settings.WaterServiceEnabledTriggers.Clear();

                    supplyPointSettings.Add(companyId, settings);
                }

                if (settings.SupplyPointDeviceSettings != null)
                {
                    if (!settings.IsEnabled)
                        settings.SupplyPointDeviceSettings.IsEnabled = false;

                    if (settings.SupplyPointDeviceSettings.IsEnabled)
                    {
                        if (!settings.SupplyPointDeviceSettings.IsElectricServiceEnabled && settings.SupplyPointDeviceSettings.ElectricServiceEnabledTriggers != null)
                            settings.SupplyPointDeviceSettings.ElectricServiceEnabledTriggers.Clear();

                        if (!settings.SupplyPointDeviceSettings.IsGasServiceEnabled && settings.SupplyPointDeviceSettings.GasServiceEnabledTriggers != null)
                            settings.SupplyPointDeviceSettings.GasServiceEnabledTriggers.Clear();

                        if (!settings.SupplyPointDeviceSettings.IsWaterServiceEnabled && settings.SupplyPointDeviceSettings.WaterServiceEnabledTriggers != null)
                            settings.SupplyPointDeviceSettings.WaterServiceEnabledTriggers.Clear();

                        supplyPointMeterSettings.Add(companyId, settings.SupplyPointDeviceSettings);
                    }
                    else
                    {
                        settings.SupplyPointDeviceSettings.IsElectricServiceEnabled = false;
                        if (settings.SupplyPointDeviceSettings.ElectricServiceEnabledTriggers != null)
                            settings.SupplyPointDeviceSettings.ElectricServiceEnabledTriggers.Clear();

                        settings.SupplyPointDeviceSettings.IsGasServiceEnabled = false;
                        if (settings.SupplyPointDeviceSettings.GasServiceEnabledTriggers != null)
                            settings.SupplyPointDeviceSettings.GasServiceEnabledTriggers.Clear();

                        settings.SupplyPointDeviceSettings.IsWaterServiceEnabled = false;
                        if (settings.SupplyPointDeviceSettings.WaterServiceEnabledTriggers != null)
                            settings.SupplyPointDeviceSettings.WaterServiceEnabledTriggers.Clear();
                    }
                }
            }
        }

        public Dictionary<string, List<string>> GetEnabledWorkforceTriggersForCompanies(IMdmContext context, List<CompanyV1> companies, Func<string, TrnStringArrayFilter, List<SwSettingBaseInfoV1>> searchForCompanySwSettingBaseInfo)
        {
            try
            {
                var result = new Dictionary<string, List<string>>();

                foreach (var company in companies)
                {
                    var companyTriggers = new List<string>();

                    var settings = searchForCompanySwSettingBaseInfo(company.Id, new TrnStringArrayFilter()
                    {
                        Value = new List<string>() {
                            MdmSwSettingConstants.ParamCodeForMasterfileManagementOperationalUnit,
                            MdmSwSettingConstants.ParamCodeForMasterfileManagementWorkforceOperator
                        }
                    });

                    foreach (var setting in settings)
                    {
                        switch (setting.Key)
                        {
                            case MdmSwSettingConstants.ParamCodeForMasterfileManagementOperationalUnit:
                                MasterfileOperationalUnitEnabledTriggersFilter(context, setting.Value, companyTriggers);
                                break;
                            case MdmSwSettingConstants.ParamCodeForMasterfileManagementWorkforceOperator:
                                MasterfileOperatorEnabledTriggersFilter(context, setting.Value, companyTriggers);
                                break;
                            default:
                                break;
                        }
                    }

                    if (!companyTriggers.IsNullOrEmpty())
                    {
                        result.Add(company.Id, companyTriggers);
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("Cannot get enabled workforce triggers for companies", ex);
            }
        }

        public void MasterfileOperationalUnitEnabledTriggersFilter(IMdmContext context, string masterfileOperationalUnitSwSettings, List<string> triggers)
        {

            var operationalUnitTriggers = masterfileOperationalUnitSwSettings.TryDeserializeJson<OperationalUnitMasterfilesManagementSettingsV1>(context);

            if ((operationalUnitTriggers?.IsEnabled ?? false) && !operationalUnitTriggers.EnabledTriggers.IsNullOrEmpty())
            {
                triggers.AddRange(operationalUnitTriggers.EnabledTriggers);
            }
        }

        public void MasterfileOperatorEnabledTriggersFilter(IMdmContext context, string masterfileOperatorSwSettings, List<string> triggers)
        {
            var operatorTriggers = masterfileOperatorSwSettings.TryDeserializeJson<OperatorMasterfilesManagementSettingsV1>(context);
            if ((operatorTriggers?.IsEnabled ?? false) && !operatorTriggers.EnabledTriggers.IsNullOrEmpty())
            {
                triggers.AddRange(operatorTriggers.EnabledTriggers);
            }
        }

        public Dictionary<string, List<MdmServiceKind>> GetManagedMasterfileSupplyPointOfAllCompanies(IMdmContext context, List<CompanyV1> companies, Func<string, TrnStringArrayFilter, List<SwSettingBaseInfoV1>> searchForCompanySwSettingBaseInfo)
        {
            var res = new Dictionary<string, List<MdmServiceKind>>();
            var triggerSettings = GetMasterFileTriggerSettingsForCompanies(context, companies, searchForCompanySwSettingBaseInfo);

            var supplyPointSettings = triggerSettings.Item1;
            var companyIds = supplyPointSettings?.Keys;

            if (companyIds == null)
                return res;

            foreach (var company in companyIds)
            {
                var services = new List<MdmServiceKind>();
                var setting = supplyPointSettings[company];

                services = setting.GetEnabledServices();

                res.Add(company, services);
            }

            return res;
        }

        public Dictionary<string, List<MdmServiceKind>> GetManagedMasterfileDeviceOfAllCompanies(IMdmContext context, List<CompanyV1> companies, Func<string, TrnStringArrayFilter, List<SwSettingBaseInfoV1>> searchForCompanySwSettingBaseInfo)
        {
            var triggerSettings = GetMasterFileTriggerSettingsForCompanies(context, companies, searchForCompanySwSettingBaseInfo);

            var deviceTriggerSettings = triggerSettings.Item2;
            var res = GetManagedMasterfileDeviceOfAllCompanies(context, deviceTriggerSettings);

            return res;
        }

        public Dictionary<string, List<MdmServiceKind>> GetManagedMasterfileDeviceOfAllCompanies(IMdmContext context, Dictionary<string, DeviceMasterfilesManagementSettingsV1> deviceTriggerSettings)
        {
            var res = new Dictionary<string, List<MdmServiceKind>>();

            var companyIds = deviceTriggerSettings?.Keys;

            if (companyIds == null)
                return res;

            foreach (var company in companyIds)
            {
                var services = new List<MdmServiceKind>();
                var setting = deviceTriggerSettings[company];

                if (setting.IsEnabled)
                {
                    if (setting.IsElectricServiceEnabled && !setting.ElectricServiceEnabledTriggers.IsNullOrEmpty())
                        services.Add(MdmServiceKind.Electric);

                    if (setting.IsGasServiceEnabled && !setting.GasServiceEnabledTriggers.IsNullOrEmpty())
                        services.Add(MdmServiceKind.Gas);

                    if (setting.IsWaterServiceEnabled && !setting.WaterServiceEnabledTriggers.IsNullOrEmpty())
                        services.Add(MdmServiceKind.Water);
                }

                res.Add(company, services);
            }

            return res;
        }

        public Dictionary<string, List<MdmServiceKind>> GetManagedMasterfileSupplyPointDeviceOfAllCompanies(IMdmContext context, List<CompanyV1> companies, Func<string, TrnStringArrayFilter, List<SwSettingBaseInfoV1>> searchForCompanySwSettingBaseInfo)
        {
            var res = new Dictionary<string, List<MdmServiceKind>>();
            var triggerSettings = GetMasterFileTriggerSettingsForCompanies(context, companies, searchForCompanySwSettingBaseInfo);

            var supplyPointSettings = triggerSettings.Item1;
            var supplyPointDeviceSettings = triggerSettings.Item3;

            var companyIds = supplyPointDeviceSettings?.Keys;

            if (companyIds == null)
                return res;

            foreach (var company in companyIds)
            {
                var services = new List<MdmServiceKind>();
                var setting = supplyPointDeviceSettings[company];

                // Supply Point settings must be enabled to enable the Supply Point/Device settings 
                var supplyPointEnabled = supplyPointSettings.ContainsKey(company) && supplyPointSettings[company].IsEnabled;

                if (supplyPointEnabled && setting.IsEnabled)
                {
                    // check also the supply point settings enable check
                    var isElectricSupplyPointEnabled = supplyPointSettings[company].IsElectricServiceEnabled;
                    var isGasSupplyPointEnabled = supplyPointSettings[company].IsGasServiceEnabled;
                    var isWaterSupplyPointEnabled = supplyPointSettings[company].IsWaterServiceEnabled;

                    if (isElectricSupplyPointEnabled && setting.IsElectricServiceEnabled && !setting.ElectricServiceEnabledTriggers.IsNullOrEmpty())
                        services.Add(MdmServiceKind.Electric);

                    if (isGasSupplyPointEnabled && setting.IsGasServiceEnabled && !setting.GasServiceEnabledTriggers.IsNullOrEmpty())
                        services.Add(MdmServiceKind.Gas);

                    if (isWaterSupplyPointEnabled && setting.IsWaterServiceEnabled && !setting.WaterServiceEnabledTriggers.IsNullOrEmpty())
                        services.Add(MdmServiceKind.Water);
                }

                res.Add(company, services);
            }

            return res;
        }
    }
}
