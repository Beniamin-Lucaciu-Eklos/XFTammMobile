using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Atlantica;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.IBM;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.MdmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TerranovaHesIntegration;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperationalUnit;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperator;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceSynchronization;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Zecca;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Alarms;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Atlantica;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Commands;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Companies;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.CompanyProfiles;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Customers;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Customers.Attachments;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceCommunicationPeriod;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceEvents;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.IBM;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Interruptions;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.LoadProfiles.QuarterHour;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.LoadProfiles.Rejected;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Operators;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Plants;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.PrepaidBalance;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.PrepaidSupplyPoints;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.PrepaymentThresholds;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Queues;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Readings;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.RegisteredConnectedEquipments;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.RegisteredMeters;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.ServedMunicipalities;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.ServedMunicipalitiesStreets;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointBillingSystems;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointConditions;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointConnectedEquipments;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointContracts;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointCustomers;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointMeterCommissioning;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointPlants;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointStatus;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwChangeLogs;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwControlSettings;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwCustomReports;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwFeatures;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwMenuItems;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwModules;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwNotifications;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwPreferences;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwProfiles;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwResources;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.TammResources;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.TerranovaHesIntegration;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.UserFiles;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Users;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Users.AccessLog;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Users.Auth;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.VirtualServiceConfiguration;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WarehouseConnectedEquipments;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WarehouseMeters;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WfmPackages;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkForceOperationalUnit;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkForceOperator;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkForceSynchronization;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Zecca;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;

namespace Terranova.EIP.Plugin.MDM
{
    [ExcludeFromCodeCoverage]
    public static class DependencyResolverV1
    {
        public static MdmV1UnitOfWork GetMdmV1UnitOfWork(IMdmContext context)
        {
            return new MdmV1UnitOfWork(context);
        }

        public static CompanyV1UnitOfWork GetCompanyV1UnitOfWork(IMdmContext context)
        {
            var uow = new CompanyV1UnitOfWork(context);
            return uow;
        }
        public static CompanyV1UnitOfWork GetCompanyV1UnitOfWork(IMdmUnitOfWork uowParent)
        {
            var uow = new CompanyV1UnitOfWork(uowParent);
            return uow;
        }

        public static PrepaymentThresholdV1UnitOfWork GetPrepaymentThresholdV1UnitOfWork(IMdmContext context)
        {
            var uow = new PrepaymentThresholdV1UnitOfWork(context);
            return uow;
        }

        public static PrepaidSupplyPointV1UnitOfWork GetPrepaidSupplyPointV1UnitOfWork(IMdmContext context)
        {
            var uow = new PrepaidSupplyPointV1UnitOfWork(context);
            return uow;
        }
        public static PrepaidBalanceV1UnitOfWork GetPrepaidBalanceV1UnitOfWork(IMdmContext context)
        {
            var uow = new PrepaidBalanceV1UnitOfWork(context);
            return uow;
        }

        public static CompanyProfileV1UnitOfWork GetCompanyProfileV1UnitOfWork(IMdmUnitOfWork parent)
        {
            var uow = new CompanyProfileV1UnitOfWork(parent);
            return uow;
        }

        public static CompanyProfileV1UnitOfWork GetCompanyProfileV1UnitOfWork(IMdmContext context)
        {
            var uow = new CompanyProfileV1UnitOfWork(context);
            return uow;
        }

        public static SwModuleV1UnitOfWork GetSwModuleV1UnitOfWork(IMdmContext context)
        {
            var uow = new SwModuleV1UnitOfWork(context);
            return uow;
        }

        public static SwModuleActivationInfoV1UnitOfWork GetSwModuleActivationInfoV1UnitOfWork(IMdmContext context)
        {
            var uow = new SwModuleActivationInfoV1UnitOfWork(context);
            return uow;
        }

        public static OperatorV1UnitOfWork GetOperatorV1UnitOfWork(IMdmContext context)
        {
            var uow = new OperatorV1UnitOfWork(context);
            return uow;
        }

        public static AuthV1UnitOfWork GetAuthV1UnitOfWork(IMdmContext context)
        {
            var uow = new AuthV1UnitOfWork(context);
            return uow;
        }

        public static UserAccessLogV1UnitOfWork GetUserAccessLogV1UnitOfWork(IMdmContext context)
        {
            var uow = new UserAccessLogV1UnitOfWork(context);
            return uow;
        }

        public static SwProfileV1UnitOfWork GetSwProfileV1UnitOfWork(IMdmContext context)
        {
            var uow = new SwProfileV1UnitOfWork(context);
            return uow;
        }

        public static SwChangeLogV1UnitOfWork GetSwChangeLogV1UnitOfWork(IMdmContext context)
        {
            var uow = new SwChangeLogV1UnitOfWork(context);
            return uow;
        }

        public static UserV1UnitOfWork GetUserV1UnitOfWork(IMdmContext context)
        {
            var uow = new UserV1UnitOfWork(context);
            return uow;
        }

        public static SwResourcesV1UnitOfWork GetSwResourcesV1UnitOfWork(IMdmContext context)
        {
            var uow = new SwResourcesV1UnitOfWork(context);
            return uow;
        }

        public static SwMenuItemV1UnitOfWork GetSwMenuItemV1UnitOfWork(IMdmContext context)
        {
            var uow = new SwMenuItemV1UnitOfWork(context);
            return uow;
        }

        public static SwPreferenceV1UnitOfWork GetSwPreferenceV1UnitOfWork(IMdmContext context)
        {
            var uow = new SwPreferenceV1UnitOfWork(context);
            return uow;
        }

        public static SwControlSettingV1UnitOfWork GetSwControlSettingV1UnitOfWork(IMdmContext context)
        {
            var uow = new SwControlSettingV1UnitOfWork(context);
            return uow;
        }

        public static SwMassiveOperationV1UnitOfWork GetSwMassiveOperationV1UnitOfWork(IMdmContext context)
        {
            var uow = new SwMassiveOperationV1UnitOfWork(context);
            return uow;
        }

        public static SwMassiveOperationV1UnitOfWork GetSwMassiveOperationV1UnitOfWork(IMdmUnitOfWork uowParent)
        {
            var uow = new SwMassiveOperationV1UnitOfWork(uowParent);
            return uow;
        }

        public static SwNotificationV1UnitOfWork GetSwNotificationV1UnitOfWork(IMdmContext context)
        {
            var uow = new SwNotificationV1UnitOfWork(PluginSettings.TAMMPluginCode, context);
            return uow;
        }

        public static SwFeatureV1UnitOfWork GetSwFeatureV1UnitOfWork(IMdmContext context)
        {
            var uow = new SwFeatureV1UnitOfWork(context);
            return uow;
        }

        public static SupplyPointV1UnitOfWork GetSupplyPointV1UnitOfWork(IMdmContext context)
        {
            var uow = new SupplyPointV1UnitOfWork(context);
            return uow;
        }
        public static SupplyPointV1UnitOfWork GetSupplyPointV1UnitOfWork(IMdmUnitOfWork uowParent)
        {
            var uow = new SupplyPointV1UnitOfWork(uowParent);
            return uow;
        }
        public static SupplyPointDataV1UnitOfWork GetSupplyPointDataV1UnitOfWork(IMdmContext context)
        {
            var uow = new SupplyPointDataV1UnitOfWork(context);
            return uow;
        }

        public static CustomerV1UnitOfWork GetCustomerV1UnitOfWork(IMdmContext context)
        {
            var uow = new CustomerV1UnitOfWork(context);
            return uow;
        }

        public static CustomerAttachmentV1UnitOfWork GetCustomerAttachmentV1UnitOfWork(IMdmContext context)
        {
            var uow = new CustomerAttachmentV1UnitOfWork(context);
            return uow;
        }

        public static SwCustomReportV1UnitOfWork GetSwCustomReportV1UnitOfWork(IMdmContext context)
        {
            var uow = new SwCustomReportV1UnitOfWork(context);
            return uow;
        }

        public static SupplyPointCustomerV1UnitOfWork GetSupplyPointCustomerV1UnitOfWork(IMdmContext context)
        {
            var uow = new SupplyPointCustomerV1UnitOfWork(context);
            return uow;
        }

        public static SupplyPointMeterV1UnitOfWork GetSupplyPointMeterV1UnitOfWork(IMdmContext context)
        {
            var uow = new SupplyPointMeterV1UnitOfWork(context);
            return uow;
        }
        public static SupplyPointMeterV1UnitOfWork GetSupplyPointMeterV1UnitOfWork(IMdmUnitOfWork uowParent)
        {
            var uow = new SupplyPointMeterV1UnitOfWork(uowParent);
            return uow;
        }
        public static SupplyPointBillingSystemV1UnitOfWork GetSupplyPointBillingSystemV1UnitOfWork(IMdmContext context)
        {
            var uow = new SupplyPointBillingSystemV1UnitOfWork(context);
            return uow;
        }

        public static SupplyPointConnectedEquipmentV1UnitOfWork GetSupplyPointConnectedEquipmentV1UnitOfWork(IMdmContext context)
        {
            var uow = new SupplyPointConnectedEquipmentV1UnitOfWork(context);
            return uow;
        }

        public static TammResourceV1UnitOfWork GetTammResourceV1UnitOfWork(IMdmContext context)
        {
            var uow = new TammResourceV1UnitOfWork(context);
            return uow;
        }

        public static SupplyPointStatusV1UnitOfWork GetSupplyPointStatusV1UnitOfWork(IMdmContext context)
        {
            var uow = new SupplyPointStatusV1UnitOfWork(context);
            return uow;
        }

        public static SupplyPointPlantV1UnitOfWork GetSupplyPointPlantsV1UnitOfWork(IMdmContext context)
        {
            var uow = new SupplyPointPlantV1UnitOfWork(context);
            return uow;
        }

        public static SupplyPointContractV1UnitOfWork GetSupplyPointContractsV1UnitOfWork(IMdmContext context)
        {
            var uow = new SupplyPointContractV1UnitOfWork(context);
            return uow;
        }

        public static SupplyPointConditionV1UnitOfWork GetSupplyPointConditionsV1UnitOfWork(IMdmContext context)
        {
            var uow = new SupplyPointConditionV1UnitOfWork(context);
            return uow;
        }

        public static SwSettingV1UnitOfWork GetSwSettingV1UnitOfWork(IMdmContext context)
        {
            var uow = new SwSettingV1UnitOfWork(context);
            return uow;
        }

        public static SwSettingV1UnitOfWork GetSwSettingV1UnitOfWork(IMdmUnitOfWork uowParent)
        {
            var uow = new SwSettingV1UnitOfWork(uowParent);
            return uow;
        }

        public static WorkOrderV1UnitOfWork GetWorkOrdersV1UnitOfWork(IMdmUnitOfWork uowParent)
        {
            var uow = new WorkOrderV1UnitOfWork(uowParent);
            return uow;
        }

        public static WorkOrderV1UnitOfWork GetWorkOrdersV1UnitOfWork(IMdmContext context)
        {
            var uow = new WorkOrderV1UnitOfWork(context);
            return uow;
        }

        public static MassiveWorkOrderV1UnitOfWork GetMassiveWorkOrdersV1UnitOfWork(IMdmContext context)
        {
            var uow = new MassiveWorkOrderV1UnitOfWork(context);
            return uow;
        }

        public static WorkForceOrderV1UnitOfWork GetWorkForceOrdersV1UnitOfWork(IMdmContext context)
        {
            var uow = new WorkForceOrderV1UnitOfWork(context);
            return uow;
        }

        public static IMassiveWorkForceDataReadingOrderV1UnitOfWork GetMassiveWorkForceDataReadingOrderV1UnitOfWork(IMdmContext context)
        {
            var uow = new MassiveWorkForceDataReadingOrderV1UnitOfWork(context);
            return uow;
        }

        public static IMassiveWorkForceDataReadingOrderV1UnitOfWork GetMassiveWorkForceDataReadingOrderV1UnitOfWork(IMdmUnitOfWork uowParent)
        {
            var uow = new MassiveWorkForceDataReadingOrderV1UnitOfWork(uowParent);
            return uow;
        }

        public static WorkForceOrderV1UnitOfWork GetWorkForceOrdersV1UnitOfWork(IMdmUnitOfWork uowParent)
        {
            var uow = new WorkForceOrderV1UnitOfWork(uowParent);
            return uow;
        }

        public static ReadingV1UnitOfWork GetReadingsV1UnitOfWork(IMdmContext context)
        {
            var uow = new ReadingV1UnitOfWork(context);
            return uow;
        }

        public static ReadingV1UnitOfWork GetReadingsV1UnitOfWork(IMdmUnitOfWork uowParent)
        {
            var uow = new ReadingV1UnitOfWork(uowParent);
            return uow;
        }

        public static QuarterHourLoadProfileV1UnitOfWork GetQuarterHourLoadProfileV1UnitOfWork(IMdmContext context)
        {
            var uow = new QuarterHourLoadProfileV1UnitOfWork(context);
            return uow;
        }

        public static QuarterHourLoadProfileV1UnitOfWork GetQuarterHourLoadProfileV1UnitOfWork(IMdmUnitOfWork uowParent)
        {
            var uow = new QuarterHourLoadProfileV1UnitOfWork(uowParent);
            return uow;
        }

        public static MonthlyLoadProfileV1UnitOfWork GetMonthlyLoadProfileV1UnitOfWork(IMdmContext context)
        {
            var uow = new MonthlyLoadProfileV1UnitOfWork(context);
            return uow;
        }

        public static LoadProfileV1UnitOfWork GetLoadProfileV1UnitOfWork(IMdmContext context)
        {
            var uow = new LoadProfileV1UnitOfWork(context);
            return uow;
        }

        public static LoadProfileRejectedV1UnitOfWork GetLoadProfileRejectedV1UnitOfWork(IMdmContext context)
        {
            var uow = new LoadProfileRejectedV1UnitOfWork(context);
            return uow;
        }

        public static RegisteredMeterV1UnitOfWork GetRegisteredMeterV1UnitOfWork(IMdmContext context)
        {
            var uow = new RegisteredMeterV1UnitOfWork(context);
            return uow;
        }

        public static WarehouseMeterV1UnitOfWork GetWarehouseMeterV1UnitOfWork(IMdmContext context)
        {
            var uow = new WarehouseMeterV1UnitOfWork(context);
            return uow;
        }

        public static WarehouseMeterV1UnitOfWork GetWarehouseMeterV1UnitOfWork(IMdmUnitOfWork uowParent)
        {
            var uow = new WarehouseMeterV1UnitOfWork(uowParent);
            return uow;
        }

        public static WarehouseDeviceV1UnitOfWork GetWarehouseDeviceV1UnitOfWork(IMdmUnitOfWork uowParent)
        {
            var uow = new WarehouseDeviceV1UnitOfWork(uowParent);
            return uow;
        }

        public static WarehouseDeviceV1UnitOfWork GetWarehouseDeviceV1UnitOfWork(IMdmContext context)
        {
            var uow = new WarehouseDeviceV1UnitOfWork(context);
            return uow;
        }

        public static WarehouseConnectedEquipmentV1UnitOfWork GetWarehouseConnectedEquipmentV1UnitOfWork(IMdmContext context)
        {
            var uow = new WarehouseConnectedEquipmentV1UnitOfWork(context);
            return uow;
        }

        public static WfmPackageInfoV1UnitOfWork GetWfmPackageInfoV1UnitOfWork(IMdmContext context)
        {
            var uow = new WfmPackageInfoV1UnitOfWork(context);
            return uow;
        }

        public static RegisteredConnectedEquipmentV1UnitOfWork GetRegisteredConnectedEquipmentV1UnitOfWork(IMdmContext context)
        {
            var uow = new RegisteredConnectedEquipmentV1UnitOfWork(context);
            return uow;
        }

        public static PlantV1UnitOfWork GetPlantV1UnitOfWork(IMdmContext context)
        {
            var uow = new PlantV1UnitOfWork(context);
            return uow;
        }

        public static ServedMunicipalityV1UnitOfWork GetServedMunicipalityV1UnitOfWork(IMdmContext context)
        {
            var uow = new ServedMunicipalityV1UnitOfWork(context);
            return uow;
        }

        public static ServedMunicipalityStreetV1UnitOfWork GetServedMunicipalityStreetV1UnitOfWork(IMdmContext context)
        {
            var uow = new ServedMunicipalityStreetV1UnitOfWork(context);
            return uow;
        }

        public static WorkOrderLogV1UnitOfWork GetWorkOrderLogV1UnitOfWork(IMdmContext context)
        {
            var uow = new WorkOrderLogV1UnitOfWork(context);
            return uow;
        }

        public static CommandV1UnitOfWork GetCommandV1UnitOfWork(IMdmContext context)
        {
            var uow = new CommandV1UnitOfWork(context);
            return uow;
        }

        public static AlarmV1UnitOfWork GetAlarmV1UnitOfWork(IMdmContext context)
        {
            var uow = new AlarmV1UnitOfWork(context);
            return uow;
        }

        public static AlarmV1UnitOfWork GetAlarmV1UnitOfWork(IMdmUnitOfWork uowParent)
        {
            var uow = new AlarmV1UnitOfWork(uowParent);
            return uow;
        }

        public static AlarmSettingsV1UnitOfWork GetAlarmSettingsV1UnitOfWork(IMdmContext context)
        {
            var uow = new AlarmSettingsV1UnitOfWork(context);
            return uow;
        }
        public static AlarmSettingsV1UnitOfWork GetAlarmSettingsV1UnitOfWork(IMdmUnitOfWork uowParent)
        {
            var uow = new AlarmSettingsV1UnitOfWork(uowParent);
            return uow;
        }

        public static HesPluginV1UnitOfWork GetHesPluginV1UnitOfWork(IMdmContext context)
        {
            var uow = new HesPluginV1UnitOfWork(context);
            return uow;
        }

        public static DailyLoadProfileV1UnitOfWork GetDailyLoadProfileV1UnitOfWork(IMdmContext context)
        {
            var uow = new DailyLoadProfileV1UnitOfWork(context);
            return uow;
        }

        public static HourlyLoadProfileV1UnitOfWork GetHourlyLoadProfileV1UnitOfWork(IMdmContext context)
        {
            var uow = new HourlyLoadProfileV1UnitOfWork(context);
            return uow;
        }

        public static SupplyPointMeterNotificationsV1UnitOfWork GetSupplyPointMeterNotificationsV1UnitOfWork(IMdmContext context)
        {
            var uow = new SupplyPointMeterNotificationsV1UnitOfWork(context);
            return uow;
        }

        public static DeviceFirmwareV1UnitOfWork GetDeviceFirmwareV1UnitOfWork(IMdmContext context)
        {
            var uow = new DeviceFirmwareV1UnitOfWork(context);
            return uow;
        }

        public static UserFileV1UnitOfWork GetUserFileV1UnitOfWork(IMdmContext context)
        {
            var uow = new UserFileV1UnitOfWork(context);
            return uow;
        }

        public static UserFileV1UnitOfWork GetUserFileV1UnitOfWork(IMdmUnitOfWork uowParent)
        {
            var uow = new UserFileV1UnitOfWork(uowParent);
            return uow;
        }

        public static DeviceDataV1UnitOfWork GetDeviceDataV1UnitOfWork(IMdmContext context)
        {
            var uow = new DeviceDataV1UnitOfWork(context);
            return uow;
        }
        public static DeviceDataV1UnitOfWork GetDeviceDataV1UnitOfWork(IMdmUnitOfWork uowParent)
        {
            var uow = new DeviceDataV1UnitOfWork(uowParent);
            return uow;
        }
        public static DeviceEventV1UnitOfWork GetDeviceEventV1UnitOfWork(IMdmContext context)
        {
            var uow = new DeviceEventV1UnitOfWork(context);
            return uow;
        }
        public static DeviceEventV1UnitOfWork GetDeviceEventV1UnitOfWork(IMdmUnitOfWork uowParent)
        {
            var uow = new DeviceEventV1UnitOfWork(uowParent);
            return uow;
        }

        public static InterruptionV1UnitOfWork GetInterruptionV1UnitOfWork(IMdmContext context)
        {
            var uow = new InterruptionV1UnitOfWork(context);
            return uow;
        }

        public static DeviceCommunicationPeriodInfoV1UnitOfWork GetDeviceCommunicationPeriodInfoV1UnitOfWork(IMdmContext context)
        {
            var uow = new DeviceCommunicationPeriodInfoV1UnitOfWork(context);
            return uow;
        }
        public static DeviceCommunicationPeriodInfoV1UnitOfWork GetDeviceCommunicationPeriodInfoV1UnitOfWork(IMdmUnitOfWork uowParent)
        {
            var uow = new DeviceCommunicationPeriodInfoV1UnitOfWork(uowParent);
            return uow;
        }

        public static DeviceCommunicationSessionStatisticsV1UnitOfWork GetDeviceCommunicationSessionStatisticsV1UnitOfWork(IMdmContext context)
        {
            var uow = new DeviceCommunicationSessionStatisticsV1UnitOfWork(context);
            return uow;
        }

        public static DeviceCommunicationSessionStatisticsTestV1UnitOfWork GetDeviceCommunicationSessionStatisticsTestV1UnitOfWork(IMdmContext context)
        {
            var uow = new DeviceCommunicationSessionStatisticsTestV1UnitOfWork(context);
            return uow;
        }

        public static DeviceCommunicationSessionStatisticsRejectedV1UnitOfWork GetDeviceCommunicationSessionStatisticsRejectedV1UnitOfWork(IMdmContext context)
        {
            var uow = new DeviceCommunicationSessionStatisticsRejectedV1UnitOfWork(context);
            return uow;
        }

        public static DeviceCommunicationSessionStatisticsV1UnitOfWork GetDeviceCommunicationSessionStatisticsV1UnitOfWork(IMdmUnitOfWork uowParent)
        {
            var uow = new DeviceCommunicationSessionStatisticsV1UnitOfWork(uowParent);
            return uow;
        }

        public static CurrentDeviceDataV1UnitOfWork GetCurrentDeviceDataV1UnitOfWork(IMdmContext context)
        {
            var uow = new CurrentDeviceDataV1UnitOfWork(context);
            return uow;
        }

        public static IMdmSettingV1UnitOfWork GetMdmSettingUnitOfWorkV1UnitOfWork(IMdmContext context)
        {
            var uow = new MdmSettingV1UnitOfWork(context);
            return uow;
        }

        public static IEventTriggerV1UnitOfWork GetEventTriggerV1UnitOfWork(IMdmContext context)
        {
            var uow = new EventTriggerV1UnitOfWork(context);
            return uow;
        }

        public static EventTriggerV1UnitOfWork GetEventTriggerV1UnitOfWork(IMdmUnitOfWork uowParent)
        {
            var uow = new EventTriggerV1UnitOfWork(uowParent);
            return uow;
        }

        public static ITerranovaHesIntegrationV1UnitOfWork GetTerranovaHesIntegrationV1UnitOfWork(IMdmContext context)
        {
            var uow = new TerranovaHesIntegrationV1UnitOfWork(context);
            return uow;
        }

        public static ITerranovaHesIntegrationV1UnitOfWork GetTerranovaHesIntegrationV1UnitOfWork(IMdmUnitOfWork uowParent)
        {
            var uow = new TerranovaHesIntegrationV1UnitOfWork(uowParent);
            return uow;
        }

        public static ITammMobileV1UnitOfWork GetTammMobileV1UnitOfWork(IMdmContext context)
        {
            var uow = new TammMobileV1UnitOfWork(context);
            return uow;
        }

        public static IWorkForceSynchronizationV1UnitOfWork GetWorkForceSynchronizationV1UnitOfWork(IMdmContext context)
        {
            var uow = new WorkForceSynchronizationV1UnitOfWork(context);
            return uow;
        }

        public static IWorkForceOperationalUnitV1UnitOfWork GetWorkForceOperationalUnitV1UnitOfWork(IMdmContext context)
        {
            var uow = new WorkForceOperationalUnitV1UnitOfWork(context);
            return uow;
        }

        public static IWorkForceOperatorV1UnitOfWork GetWorkForceOperatorV1UnitOfWork(IMdmContext context)
        {
            var uow = new WorkForceOperatorV1UnitOfWork(context);
            return uow;
        }

        public static IAtlanticaMasterfileCommandsV1UnitOfWork GetAtlMasterfileCommandsV1UnitOfWork(IMdmContext context)
        {
            var uow = new AtlanticaMasterfileCommandsV1UnitOfWork(context);
            return uow;
        }

        public static ICommunicationsTraceLoggedV1UnitOfWork GetCommunicationsTraceLoggedV1UnitOfWork(IMdmContext context)
        {
            var uow = new CommunicationsTraceLoggedV1UnitOfWork(context);
            return uow;
        }

        public static CommunicationsTraceLoggedV1UnitOfWork GetCommunicationsTraceLoggedV1UnitOfWork(IMdmUnitOfWork uowParent)
        {
            var uow = new CommunicationsTraceLoggedV1UnitOfWork(uowParent.Context);
            return uow;
        }

        public static IQueueV1UnitOfWork GetQueueV1UnitOfWork(IMdmContext context)
        {
            var uow = new RabbitMQQueueV1UnitOfWork(context);
            return uow;
        }

        public static IZeccaMasterfileCommandsV1UnitOfWork GetZecMasterfileCommandsV1UnitOfWork(IMdmContext context)
        {
            var uow = new ZeccaMasterfileCommandsV1UnitOfWork(context);
            return uow;
        }

        public static IIBMMasterfileCommandsV1UnitOfWork GetIBMMasterfileCommandsV1UnitOfWork(IMdmContext context)
        {
            var uow = new IBMMasterfileCommandsV1UnitOfWork(context);
            return uow;
        }
    }
}