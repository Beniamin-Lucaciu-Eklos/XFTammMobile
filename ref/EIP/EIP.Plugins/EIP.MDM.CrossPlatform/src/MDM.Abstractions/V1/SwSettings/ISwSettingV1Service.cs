using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.MasterfilesManagementSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RetiAmmProxy;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings
{
    public interface ISwSettingV1Service : IMdmService<IMdmUnitOfWork>, IMdmSwSettingsServices
    {
        List<SwSettingV1> SearchByParam(string companyId, string param);
        
        SwSettingV1 CreateOrUpdate(string companyId, string param, string value);
        TrnDataOutcome<List<SwSettingBaseInfoV1>> CreateForCompanyBaseInfoDataSet(string companyId, List<SwSettingBaseInfoV1> swSettingBaseInfo);
        TrnDataOutcome<TrnDtoCollection> SearchForCompanyBaseInfoApi(string companyId, TrnSearchSettingsV1 settings);
        
        TrnDataOutcome<TrnDto> LoadForDefaultCommandSettingsApi(string companyId, TrnSearchSettingsV1 settings);
        TrnDataOutcome<DefaultWorkOrderCommandSettingsV1> CreateForDefaultCommandSettingsApi(string companyId, DefaultWorkOrderCommandSettingsV1 dto);
        DefaultWorkOrderCommandSettingsV1 LoadDefaultCommandSettings(string companyId);
        DefaultWorkOrderCommandSettingsV1 CreateDefaultCommandSettings(string companyId, DefaultWorkOrderCommandSettingsV1 dto);

        TrnDataOutcome<TrnDto> LoadMasterfileSettingsDevicesForApi(string companyId, TrnSearchSettingsV1 settings);
        DeviceMasterfilesManagementSettingsV1 LoadMasterfilesettingsDevices(string companyId);
        TrnDataOutcome<DeviceMasterfilesManagementSettingsV1> CreateMasterfileSettingsDevicesForApi(string companyId, DeviceMasterfilesManagementSettingsV1 dto);

        TrnDataOutcome<TrnDto> LoadSupplyPointMasterfilesManagementSettingsForApi(string companyId, TrnSearchSettingsV1 settings);
        SupplyPointMasterfilesManagementSettingsV1 LoadForSupplyPointMasterfilesManagementSettings(string companyId);
        TrnDataOutcome<SupplyPointMasterfilesManagementSettingsV1> CreateSupplyPointMasterfilesManagementSettingsForApi(string companyId, SupplyPointMasterfilesManagementSettingsV1 dto);

        TrnDataOutcome<TrnDto> LoadOperationalUnitMasterfilesManagementSettingsForApi(string companyId, TrnSearchSettingsV1 settings);
        OperationalUnitMasterfilesManagementSettingsV1 LoadOperationalUnitMasterfilesManagementSettings(string companyId);
        TrnDataOutcome<OperationalUnitMasterfilesManagementSettingsV1> CreateOperationalUnitMasterfilesManagementSettingsForApi(string companyId, OperationalUnitMasterfilesManagementSettingsV1 dto);

        TrnDataOutcome<TrnDto> LoadOperatorMasterfilesManagementSettingsForApi(string companyId, TrnSearchSettingsV1 settings);
        OperatorMasterfilesManagementSettingsV1 LoadOperatorMasterfilesManagementSettings(string companyId);
        TrnDataOutcome<OperatorMasterfilesManagementSettingsV1> CreateOperatorMasterfilesManagementSettingsForApi(string companyId, OperatorMasterfilesManagementSettingsV1 dto);

        TrnDataOutcome<TrnDto> LoadTriggerManagementSettingsForApi(string companyId, TrnSearchSettingsV1 settings);
        TriggerManagementSettingsV1 LoadTriggerManagementSettings(string companyId);
        TrnDataOutcome<TriggerManagementSettingsV1> CreateTriggerManagementSettingsForApi(string companyId, TriggerManagementSettingsV1 dto);

        TrnDataOutcome<TrnDto> LoadAutomaticMassiveWorkOrderElectricSettingsForApi(string companyId, TrnSearchSettingsV1 settings);
        AutomaticMassiveWorkOrderElectricSettingsV1 LoadAutomaticMassiveWorkOrderElectricSettings(string companyId);
        TrnDataOutcome<AutomaticMassiveWorkOrderElectricSettingsV1> CreateAutomaticMassiveWorkOrderElectricSettingsForApi(string companyId, AutomaticMassiveWorkOrderElectricSettingsV1 dto, bool forceCheckRetiMode);
        TrnDataOutcome<int> DeleteAutomaticMassiveWorkOrderElectricSettingsForApi(string companyId, bool forceCheckRetiMode);

        RetiAmmProxySettingsV1 LoadRetiAmmProxySettings(string companyId);
    }
}