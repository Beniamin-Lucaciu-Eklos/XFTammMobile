using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;
namespace Terranova.EIP.Plugin.MDM.Tests.TriggerSettings
{
    public static class TriggerDefaultSettings
    {
        public static void SetDefaultSettings(string companyId, IMdmUnitOfWork uow, bool supplyPointEnabled = true, bool deviceEnabled = true)
        {
            uow.Framework.CreateOrUpdateCompanySwSetting(companyId, MdmSwSettingConstants.ParamCodeForMasterfileManagementDevice,
                CreateDefaultDeviceMasterfilesManagementSettings(new string[] { companyId }, deviceEnabled)[companyId].TrySerializeAsJson(uow.Context));

            uow.Framework.CreateOrUpdateCompanySwSetting(companyId, MdmSwSettingConstants.ParamCodeForMasterfileManagementSupplyPoint,
                CreateSupplyPointMasterfilesManagementSettings(new string[] { companyId }, supplyPointEnabled)[companyId].TrySerializeAsJson(uow.Context));
        }

        private static SupplyPointDeviceMasterfilesManagementSettingsV1 CreateDefaultSupplyPointDeviceMasterfiles(bool isEnabled = true)
        {
            return new SupplyPointDeviceMasterfilesManagementSettingsV1()
            {
                IsEnabled = true,
                IsElectricServiceEnabled = true,
                ElectricServiceEnabledTriggers = new List<string>() {
                        MdmEventTriggerAction.DailyDeviceCommunication, 
                        MdmEventTriggerAction.TrnMasterfilesDeviceInstallation, 
                        MdmEventTriggerAction.TrnMasterfilesDeviceUpdate, 
                        MdmEventTriggerAction.TrnMasterfilesDeviceRemove,
                        MdmEventTriggerAction.TrnMasterfilesDeviceSubstitute, 
                        MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceInstallation,
                        MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceUpdate, 
                        MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceRemove,
                        MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceSubstitute
                    }
            };
        }
        

        public static Dictionary<string, DeviceMasterfilesManagementSettingsV1> CreateDefaultDeviceMasterfilesManagementSettings(string[] companyIds, bool isEnabled = true)
        {
            Dictionary<string, DeviceMasterfilesManagementSettingsV1> companiesSettings = new Dictionary<string, DeviceMasterfilesManagementSettingsV1>();
            foreach (var item in companyIds)
            {
                companiesSettings.Add(item, new DeviceMasterfilesManagementSettingsV1()
                {
                    IsEnabled = isEnabled,
                    IsElectricServiceEnabled = true,
                    ElectricServiceEnabledTriggers = new List<string>() {
                        MdmEventTriggerAction.HesConfiguration , MdmEventTriggerAction.TrnMasterfilesDeviceInstallation, MdmEventTriggerAction.TrnMasterfilesDeviceUpdate, MdmEventTriggerAction.EnelMasterfileDeviceCreate, MdmEventTriggerAction.EnelMasterfileDeviceUpdate, MdmEventTriggerAction.EnelMasterfileDeviceDelete
                    }
                });
            }
            return companiesSettings;
        }

        public static Dictionary<string, SupplyPointMasterfilesManagementSettingsV1> CreateSupplyPointMasterfilesManagementSettings(string[] companyIds,
             bool supplyPointEnabled = true)
        {
            Dictionary<string, SupplyPointMasterfilesManagementSettingsV1> companiesSettings = new Dictionary<string, SupplyPointMasterfilesManagementSettingsV1>();
            foreach (var item in companyIds)
            {
                companiesSettings.Add(item, new SupplyPointMasterfilesManagementSettingsV1()
                {
                    IsEnabled = supplyPointEnabled,
                    IsElectricServiceEnabled = true,
                    ElectricServiceEnabledTriggers = new List<string>() {
                    MdmEventTriggerAction.ExtMasterfileSupplyPointCreate, MdmEventTriggerAction.ExtMasterfileSupplyPointUpdate , MdmEventTriggerAction.ExtMasterfileSupplyPointDelete
                    },
                    SupplyPointDeviceSettings = CreateDefaultSupplyPointDeviceMasterfiles(supplyPointEnabled)

                }); ;
            }
            return companiesSettings;
        }

    }
}
