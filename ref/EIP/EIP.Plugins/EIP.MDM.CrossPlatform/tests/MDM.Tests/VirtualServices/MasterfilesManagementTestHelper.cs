using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.MasterfilesManagementSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.VirtualServices
{
    public static class MasterfilesManagementTestHelper
    {
        public static void ConfigureDefaultDeviceTriggers(IMdmUnitOfWork uow, string idn, List<MdmServiceKind> services = null, bool electricEnabled = true, bool waterEnabled = true, bool gasEnabled = true, List<string> enabledTriggers = null)
        {
            if (services == null)
                services = new List<MdmServiceKind>() { MdmServiceKind.Electric };

            ConfigureDeviceTriggers(uow, idn,
                            !enabledTriggers.IsNullOrEmpty() ? enabledTriggers : new List<string>()
                            {
                                MdmEventTriggerAction.HesConfiguration,
                                MdmEventTriggerAction.TrnMasterfilesDeviceCreate,
                                MdmEventTriggerAction.TrnMasterfilesDeviceUpdate,
                                MdmEventTriggerAction.TrnHesProtocolCodesUpdate,
                                MdmEventTriggerAction.EnelMasterfileDeviceCreate,
                                MdmEventTriggerAction.EnelMasterfileDeviceUpdate,
                                MdmEventTriggerAction.EnelMasterfileDeviceDelete,
                            },
                            services, electricEnabled, waterEnabled, gasEnabled);
        }

        public static void ConfigureDeviceTriggers(IMdmUnitOfWork uow, string idn, List<string> enabledTriggers, List<MdmServiceKind> services, bool electricEnabled, bool waterEnabled, bool gasEnabled)
        {
            var setting = new DeviceMasterfilesManagementSettingsV1()
            {
                IsEnabled = electricEnabled || waterEnabled || gasEnabled,
            };
            if (!services.IsNullOrEmpty() && services.Contains(MdmServiceKind.Electric))
            {
                setting.IsElectricServiceEnabled = electricEnabled;
                setting.ElectricServiceEnabledTriggers = enabledTriggers;
            };
            if (!services.IsNullOrEmpty() && services.Contains(MdmServiceKind.Gas))
            {
                setting.IsGasServiceEnabled = gasEnabled;
                setting.GasServiceEnabledTriggers = enabledTriggers;
            };
            if (!services.IsNullOrEmpty() && services.Contains(MdmServiceKind.Water))
            {
                setting.IsWaterServiceEnabled = waterEnabled;
                setting.WaterServiceEnabledTriggers = enabledTriggers;
            };
            var jsonSettings = setting.SerializeAsJson(uow.Context);
            ConfigureTriggers(uow, MdmSwSettingConstants.ParamCodeForMasterfileManagementDevice, idn, jsonSettings);
        }

        public static void ConfigureDefaultSupplyPointTriggers(IMdmUnitOfWork uow, string idn, List<MdmServiceKind> services = null, bool electricEnabled = true, bool waterEnabled = true, bool gasEnabled = true, bool noTrigger = false)
        {
            if (services == null)
                services = new List<MdmServiceKind>() { MdmServiceKind.Electric };

            ConfigureSupplyPointTriggers(uow, idn,
                            noTrigger ? new List<string>() : new List<string>()
                            {
                                MdmEventTriggerAction.ExtMasterfileSupplyPointCreate,
                                MdmEventTriggerAction.ExtMasterfileSupplyPointUpdate,
                                MdmEventTriggerAction.ExtMasterfileSupplyPointDelete
                            },
                            noTrigger ? new List<string>() : new List<string>()
                            {
                                MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceInstallation,
                                MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceUpdate,
                                MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceRemove,
                                MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceSubstitute,
                                MdmEventTriggerAction.TrnMasterfilesDeviceInstallation,
                                MdmEventTriggerAction.TrnMasterfilesDeviceUpdate,
                                MdmEventTriggerAction.TrnMasterfilesDeviceRemove,
                                MdmEventTriggerAction.TrnMasterfilesDeviceSubstitute,
                                MdmEventTriggerAction.DailyDeviceCommunication,
                                MdmEventTriggerAction.AlarmDeviceInstallation,
                                MdmEventTriggerAction.AlarmDeviceRemoval
                            },
                            electricEnabled, waterEnabled, gasEnabled, services);
        }

        public static void ConfigureDefaultSupplyPointTriggers(IMdmUnitOfWork uow, string idn, List<string> supplyPointTriggers, List<string> supplyPointDeviceTriggers, List<MdmServiceKind> services = null, bool electricEnabled = true, bool waterEnabled = true, bool gasEnabled = true)
        {
            if (services == null)
                services = new List<MdmServiceKind>() { MdmServiceKind.Electric };

            ConfigureSupplyPointTriggers(uow, idn,
                            supplyPointTriggers,
                            supplyPointDeviceTriggers,
                            electricEnabled, waterEnabled, gasEnabled, services);
        }

        public static void ConfigureSupplyPointTriggers(IMdmUnitOfWork uow, string idn, List<string> enabledSupplyPointTriggers, List<string> enabledSupplyPointDeviceTriggers, bool electricEnabled, bool waterEnabled, bool gasEnabled, List<MdmServiceKind> services)
        {
            var supplyPointSetting = new SupplyPointMasterfilesManagementSettingsV1()
            {
                IsEnabled = electricEnabled || gasEnabled || waterEnabled,
            };
            if (!services.IsNullOrEmpty() && services.Contains(MdmServiceKind.Electric))
            {
                supplyPointSetting.IsElectricServiceEnabled = electricEnabled;
                supplyPointSetting.ElectricServiceEnabledTriggers = enabledSupplyPointTriggers;
            };
            if (!services.IsNullOrEmpty() && services.Contains(MdmServiceKind.Gas))
            {
                supplyPointSetting.IsGasServiceEnabled = gasEnabled;
                supplyPointSetting.GasServiceEnabledTriggers = enabledSupplyPointTriggers;
            };
            if (!services.IsNullOrEmpty() && services.Contains(MdmServiceKind.Water))
            {
                supplyPointSetting.IsWaterServiceEnabled = waterEnabled;
                supplyPointSetting.WaterServiceEnabledTriggers = enabledSupplyPointTriggers;
            };

            var supplyPointDeviceSettings = new SupplyPointDeviceMasterfilesManagementSettingsV1()
            {
                IsEnabled = electricEnabled || gasEnabled || waterEnabled,
            };
            if (!services.IsNullOrEmpty() && services.Contains(MdmServiceKind.Electric))
            {
                supplyPointDeviceSettings.IsElectricServiceEnabled = electricEnabled;
                supplyPointDeviceSettings.ElectricServiceEnabledTriggers = enabledSupplyPointDeviceTriggers;
            };
            if (!services.IsNullOrEmpty() && services.Contains(MdmServiceKind.Gas))
            {
                supplyPointDeviceSettings.IsGasServiceEnabled = gasEnabled;
                supplyPointDeviceSettings.GasServiceEnabledTriggers = enabledSupplyPointDeviceTriggers;
            };
            if (!services.IsNullOrEmpty() && services.Contains(MdmServiceKind.Water))
            {
                supplyPointDeviceSettings.IsWaterServiceEnabled = waterEnabled;
                supplyPointDeviceSettings.WaterServiceEnabledTriggers = enabledSupplyPointDeviceTriggers;
            };

            supplyPointSetting.SupplyPointDeviceSettings = supplyPointDeviceSettings;

            var jsonSettings = supplyPointSetting.SerializeAsJson(uow.Context);
            ConfigureTriggers(uow, MdmSwSettingConstants.ParamCodeForMasterfileManagementSupplyPoint, idn, jsonSettings);
        }

        public static void ConfigureOperatorTriggers(IMdmUnitOfWork uow, string idn, List<string> enabledTriggers, bool isConfigEnabled)
        {
            var setting = new OperatorMasterfilesManagementSettingsV1()
            {
                IsEnabled = isConfigEnabled,
                EnabledTriggers = enabledTriggers
            };

            var jsonSettings = setting.SerializeAsJson(uow.Context);
            ConfigureTriggers(uow, MdmSwSettingConstants.ParamCodeForMasterfileManagementWorkforceOperator, idn, jsonSettings);
        }

        public static void ConfigureOperationalUnitTriggers(IMdmUnitOfWork uow, string idn, List<string> enabledTriggers, string param, bool isConfigEnabled)
        {
            var setting = new OperationalUnitMasterfilesManagementSettingsV1()
            {
                IsEnabled = isConfigEnabled,
                EnabledTriggers = enabledTriggers
            };

            var jsonSettings = setting.SerializeAsJson(uow.Context);
            ConfigureTriggers(uow, MdmSwSettingConstants.ParamCodeForMasterfileManagementOperationalUnit, idn, jsonSettings);
        }

        private static void ConfigureTriggers(IMdmUnitOfWork uow, string param, string idn, string jsonSettings)
        {
            ITrnQueryBuilder qb = uow.CreateQueryBuilder();
            qb.Append($"insert into M_SCFG (IDN, PARAM, VALPARAM) values (@IDN, @PARAM, @VALPARAM)");
            qb.AddParam("IDN", idn);
            qb.AddParam("PARAM", param);
            qb.AddParam("VALPARAM", jsonSettings);
            int affectedRows = qb.Execute();
            Assert.Equal(1, affectedRows);
        }
    }
}
