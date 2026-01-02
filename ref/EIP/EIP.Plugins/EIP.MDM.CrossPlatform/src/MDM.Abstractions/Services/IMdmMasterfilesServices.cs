using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Services
{
    public interface IMdmMasterfilesServices : ITrnDIDependent<IMdmUnitOfWork>
    {
        WarehouseDeviceV1 LoadWarehouseDeviceByExternalIdentifier(TrnStringFilter serialNumber, TrnStringFilter remoteReadingId);
        List<WarehouseDeviceV1> SearchWarehouseDevices(WarehouseDeviceV1Constraints constraints, WarehouseDeviceV1Filters filters, TrnSearchSettingsV1 settings, bool applyLoggedUserRules);
        List<WarehouseDeviceV1> SearchByExternalIdentifier(MdmServiceKind service, string companyId, TrnStringFilter serialNumberFilter, TrnStringFilter remoteReadingIdFilter, TrnSearchSettingsV1 settings);
        InternalSupplyPointMeterV1 SearchForCurrentSupplyPointMeterOrDefault(TrnStringFilter deviceId, TrnStringFilter supplyPointId, TrnStringFilter supplyPointCode, TrnSearchSettingsV1 settings);
        SupplyPointReducedV1 LoadSupplyPointByCode(MdmServiceKind service, string supplyPointCode);
        InternalHesPluginV1 LoadHesPluginByDeviceSerialNumberOrCompanyDefault(string deviceSerialNumber, string companyId);
        InternalHesPluginV1 LoadHesPluginByRemoteReadingIdOrCompanyDefault(string remoteReadingId, string companyId);
        InternalHesPluginV1 LoadHesPluginBySupplyPointCodeOrCompanyDefault(string supplyPointCode, string companyId);
        InternalHesPluginV1 LoadHesPluginByDeviceIdOrCompanyDefault(string deviceId, string companyId);
        InternalHesPluginV1 LoadDefaultCompanyHesPlugin(string companyId);
        InternalHesPluginV1 LoadHesPlugin(string id);
        InternalHesPluginV1 LoadHesPluginOrCompanyDefault(string id, string companyId);
        List<InternalHesPluginV1> SearchHesPlugins(bool applyLoggedUserRules, HesPluginV1Constraints constraints, HesPluginV1Filters filters, TrnSearchSettingsV1 settings);

        Tuple<Dictionary<string, SupplyPointMasterfilesManagementSettingsV1>, Dictionary<string, DeviceMasterfilesManagementSettingsV1>, Dictionary<string, SupplyPointDeviceMasterfilesManagementSettingsV1>> GetMasterFileTriggerSettingsForCompanies(IMdmContext context, List<CompanyV1> companies, Func<string, TrnStringArrayFilter, List<SwSettingBaseInfoV1>> searchForCompanySwSettingBaseInfo);

        Dictionary<string, List<MdmServiceKind>> GetManagedMasterfileSupplyPointOfAllCompanies(IMdmContext context, List<CompanyV1> companies, Func<string, TrnStringArrayFilter, List<SwSettingBaseInfoV1>> searchForCompanySwSettingBaseInfo);
        Dictionary<string, List<MdmServiceKind>> GetManagedMasterfileDeviceOfAllCompanies(IMdmContext context, List<CompanyV1> companies, Func<string, TrnStringArrayFilter, List<SwSettingBaseInfoV1>> searchForCompanySwSettingBaseInfo);
        Dictionary<string, List<MdmServiceKind>> GetManagedMasterfileDeviceOfAllCompanies(IMdmContext context, Dictionary<string, DeviceMasterfilesManagementSettingsV1> deviceTriggerSettings);
        Dictionary<string, List<MdmServiceKind>> GetManagedMasterfileSupplyPointDeviceOfAllCompanies(IMdmContext context, List<CompanyV1> companies, Func<string, TrnStringArrayFilter, List<SwSettingBaseInfoV1>> searchForCompanySwSettingBaseInfo);

        Dictionary<string, List<string>> GetEnabledWorkforceTriggersForCompanies(IMdmContext context, List<CompanyV1> companies, Func<string, TrnStringArrayFilter, List<SwSettingBaseInfoV1>> searchForCompanySwSettingBaseInfo);
    }
}
