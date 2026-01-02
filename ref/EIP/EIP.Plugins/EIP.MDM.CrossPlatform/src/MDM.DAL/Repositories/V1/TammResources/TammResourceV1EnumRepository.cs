using AjaxControlToolkit.HTMLEditor.ToolbarButton;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EndDevice;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammResources;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM.CSE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.XLUT;
using Terranova.Tamm.Abstractions;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammResources
{
    public class TammResourceV1EnumRepository : MdmV1Repository<IMdmUnitOfWork>, ITammGeneralResourceV1Repository
    {
        private static bool PerformSearch(TammResourceSetKind resourceSet, TrnEnumArrayFilter<TammResourceSetKind> resourceSetFilter)
        {
            return resourceSetFilter == null || resourceSetFilter.Value == null || resourceSetFilter.Value.Contains(resourceSet);
        }

        private static bool AddResource(TrnEnumArrayFilter<MdmServiceKind> servicesFilter, List<MdmServiceKind> resourceServices)
        {
            if (servicesFilter == null || servicesFilter.Value == null)
                return true;

            foreach (MdmServiceKind service in resourceServices)
                if (servicesFilter.Value.Contains(service))
                    return true;

            return false;
        }

        private static bool AddResource(TrnEnumArrayFilter<MdmServiceKind> servicesFilter, MdmServiceKind resourceService)
        {
            return AddResource(servicesFilter, new List<MdmServiceKind>() { resourceService });
        }

        private static List<MdmServiceKind> GetServicesFilterOrDefault(TrnEnumArrayFilter<MdmServiceKind> servicesFilter, MdmEnvironmentKind environment)
        {
            var environmentServices = environment.GetAvailableServices();
            var services = servicesFilter != null && servicesFilter.Value != null && servicesFilter.Value.Count() > 0 ? servicesFilter.Value : environmentServices;
            return services;
        }

        public List<TammResourceV1> Search(MdmEnvironmentKind environment, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<TammResourceV1> items = new List<TammResourceV1>();

                if (PerformSearch(TammResourceSetKind.TrnAuthenticationKind, filters.Kind))
                {
                    List<TammResourceV1> enumItems = SearchForTrnAuthenticationKind(environment, filters, settings);
                    items.AddRange(enumItems);
                }

                if (PerformSearch(TammResourceSetKind.MdmPhysicalQuantityRangeKind, filters.Kind))
                {
                    List<TammResourceV1> enumItems = SearchForMdmPhysicalQuantityRangeKind(environment, filters, settings);
                    items.AddRange(enumItems);
                }

                if (PerformSearch(TammResourceSetKind.MdmPhysicalDeliveryPointsCategory, filters.Kind))
                {
                    List<TammResourceV1> enumItems = SearchForMdmPhysicalDeliveryPointsCategory(environment, filters, settings);
                    items.AddRange(enumItems);
                }

                if (PerformSearch(TammResourceSetKind.MdmSupplyPointStatusKind, filters.Kind))
                {
                    List<TammResourceV1> enumItems = SearchForMdmSupplyPointStatusKind(environment, filters, settings);
                    items.AddRange(enumItems);
                }

                if (PerformSearch(TammResourceSetKind.MdmExternalSizeClassKind, filters.Kind))
                {
                    List<TammResourceV1> enumItems = SearchForMdmExternalSizeClassKind(environment, filters, settings);
                    items.AddRange(enumItems);
                }

                if (PerformSearch(TammResourceSetKind.MdmConnectedEquipmentKind, filters.Kind))
                {
                    List<TammResourceV1> enumItems = SearchForMdmConnectedEquipmentKind(environment, filters, settings);
                    items.AddRange(enumItems);
                }

                if (PerformSearch(TammResourceSetKind.MdmWorkOrderCode, filters.Kind))
                {
                    List<TammResourceV1> enumItems = SearchForMdmWorkOrderCode(environment, filters, settings);
                    items.AddRange(enumItems);
                }

                if (PerformSearch(TammResourceSetKind.MdmWorkForceOrderCode, filters.Kind))
                {
                    List<TammResourceV1> enumItems = SearchForMdmWorkForceOrderCode(environment, filters, settings);
                    items.AddRange(enumItems);
                }

                if (PerformSearch(TammResourceSetKind.MdmLoadProfileMeasureType, filters.Kind))
                {
                    List<TammResourceV1> enumItems = SearchForMdmQuarterHourLoadProfileMeasureType(environment, filters, settings, true);
                    items.AddRange(enumItems);
                }

                if (PerformSearch(TammResourceSetKind.MdmQuarterHourLoadProfileMeasureType, filters.Kind))
                {
                    List<TammResourceV1> enumItems = SearchForMdmQuarterHourLoadProfileMeasureType(environment, filters, settings);
                    items.AddRange(enumItems);
                }

                if (PerformSearch(TammResourceSetKind.MdmReadingMeasureType, filters.Kind))
                {
                    List<TammResourceV1> enumItems = SearchForMdmReadingMeasureType(environment, filters, settings);
                    items.AddRange(enumItems);
                }

                if (PerformSearch(TammResourceSetKind.MdmDeviceDataCode, filters.Kind))
                {
                    List<TammResourceV1> enumItems = SearchForMdmDeviceDataCode(environment, filters, settings);
                    items.AddRange(enumItems);
                }

                if (PerformSearch(TammResourceSetKind.MdmCommandCode, filters.Kind))
                {
                    List<TammResourceV1> enumItems = SearchForMdmCommandCode(environment, filters, settings);
                    items.AddRange(enumItems);
                }

                if (PerformSearch(TammResourceSetKind.MdmMeterCategoryForElectricServiceKind, filters.Kind))
                {
                    List<TammResourceV1> enumItems = MeterCategoryForElectricService(environment, filters, settings);
                    items.AddRange(enumItems);
                }

                if (PerformSearch(TammResourceSetKind.MdmDeviceEvent, filters.Kind))
                {
                    List<TammResourceV1> enumItems = SearchForMdmDeviceEvent(environment, filters, settings);
                    items.AddRange(enumItems);
                }

                if (PerformSearch(TammResourceSetKind.HesProtocolCode, filters.Kind))
                {
                    List<TammResourceV1> protocolCodeItems = SearchForHesProtocolCode(environment, filters, settings);

                    items.AddRange(protocolCodeItems);
                }

                if (PerformSearch(TammResourceSetKind.MdmDailyDeviceCommunicationOutcome, filters.Kind))
                {
                    List<TammResourceV1> CommunicationOutcome = SearchForDailyDeviceCommunicationOutcome(environment, filters, settings);

                    items.AddRange(CommunicationOutcome);
                }

                if (PerformSearch(TammResourceSetKind.MdmDailyDeviceCommunicationOutcomeCriteria, filters.Kind))
                {
                    List<TammResourceV1> OutcomeCriteria = SearchForDailyCommunicationOutcomeCriteria(environment, filters, settings);

                    items.AddRange(OutcomeCriteria);
                }
                if (PerformSearch(TammResourceSetKind.MdmMeterKind, filters.Kind))
                {
                    List<TammResourceV1> enumItems = SearchForMdmMeterKind(environment, filters, settings);
                    items.AddRange(enumItems);
                }
                if (PerformSearch(TammResourceSetKind.MdmCommunicationModeForElectricService, filters.Kind))
                {
                    List<TammResourceV1> enumItems = SearchForMdmCommunicationModeForElectricService(environment, filters, settings);
                    items.AddRange(enumItems);
                }

                if (PerformSearch(TammResourceSetKind.MdmAlarmCategory, filters.Kind))
                {
                    List<TammResourceV1> enumItems = SearchForMdmAlarmCategory(environment, filters, settings);
                    items.AddRange(enumItems);
                }

                if (PerformSearch(TammResourceSetKind.MdmAlarmValue, filters.Kind))
                {
                    List<TammResourceV1> enumItems = SearchForMdmAlarmValue(environment, filters, settings);
                    items.AddRange(enumItems);
                }

                if (PerformSearch(TammResourceSetKind.MdmAlarmSource, filters.Kind))
                {
                    List<TammResourceV1> enumItems = SearchForMdmAlarmSource(environment, filters, settings);
                    items.AddRange(enumItems);
                }

                if (PerformSearch(TammResourceSetKind.MdmAlarmStatus, filters.Kind))
                {
                    List<TammResourceV1> enumItems = SearchForMdmAlarmStatus(environment, filters, settings);
                    items.AddRange(enumItems);
                }

                if (PerformSearch(TammResourceSetKind.City, filters.Kind))
                {
                    List<TammResourceV1> enumItems = SearchForMunicipalities(environment, filters, settings);
                    items.AddRange(enumItems);
                }

                if (PerformSearch(TammResourceSetKind.MdmEndDeviceConfigurationCode, filters.Kind))
                {
                    List<TammResourceV1> enumItems = SearchForMdmEndDeviceConfigurationCode(environment, filters, settings);
                    items.AddRange(enumItems);
                }

                if (PerformSearch(TammResourceSetKind.MdmEndDeviceConfigurationProfileCode, filters.Kind))
                {
                    List<TammResourceV1> enumItems = SearchForMdmEndDeviceConfigurationProfileCode(environment, filters, settings);
                    items.AddRange(enumItems);
                }

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<TammResourceV1> SearchForDailyCommunicationOutcomeCriteria(MdmEnvironmentKind environment, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            List<TammResourceV1> items = new List<TammResourceV1>();

            var availableServices = GetServicesFilterOrDefault(filters.Services, environment);
            var context = UnitOfWork.Context;

            foreach (MdmDailyDeviceCommunicationOutcomeCriteria item in Enum.GetValues(typeof(MdmDailyDeviceCommunicationOutcomeCriteria)))
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1(item.Wrap(context), TammResourceSetKind.MdmDailyDeviceCommunicationOutcomeCriteria, availableServices, UnitOfWork.Context));
            return items;
        }

        private List<TammResourceV1> SearchForMdmCommunicationModeForElectricService(MdmEnvironmentKind environment, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            List<TammResourceV1> items = new List<TammResourceV1>();

            var availableServices = GetServicesFilterOrDefault(filters.Services, environment);
            var context = UnitOfWork.Context;

            foreach (MdmCommunicationModeForElectricService item in Enum.GetValues(typeof(MdmCommunicationModeForElectricService)))
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1(item.Wrap(context), TammResourceSetKind.MdmCommunicationModeForElectricService, availableServices, UnitOfWork.Context));
            return items;
        }

        private List<TammResourceV1> SearchForDailyDeviceCommunicationOutcome(MdmEnvironmentKind environment, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            List<TammResourceV1> items = new List<TammResourceV1>();

            var availableServices = GetServicesFilterOrDefault(filters.Services, environment);
            var context = UnitOfWork.Context;

            foreach (MdmDailyDeviceCommunicationOutcome item in Enum.GetValues(typeof(MdmDailyDeviceCommunicationOutcome)))
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1(item.Wrap(context), TammResourceSetKind.MdmDailyDeviceCommunicationOutcome, availableServices, UnitOfWork.Context));
            return items;
        }

        private List<TammResourceV1> SearchForHesProtocolCode(MdmEnvironmentKind environment, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            List<TammResourceV1> items = new List<TammResourceV1>();

            TrnEnumArrayFilter<MdmServiceKind> services = new TrnEnumArrayFilter<MdmServiceKind>();

            if (filters.Services != null && filters.Services.Value != null)
            {
                services.Value = filters.Services.Value;
                services.Mode = TrnFilterMode.Equal;
            }

            List<XLUT> xlutItems = XLUTDB.SearchForHesProtocolCode(services, null, true, settings.MaxItems, UnitOfWork);

            foreach (XLUT xlut in xlutItems)
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1HesProtocolCode(xlut, UnitOfWork.Context));

            return items;
        }

        private List<TammResourceV1> SearchForMdmDeviceEvent(MdmEnvironmentKind environment, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            List<TammResourceV1> items = new List<TammResourceV1>();

            var context = UnitOfWork.Context;
            var availableServices = GetServicesFilterOrDefault(filters.Services, environment);

            var categories = filters.Categories ?? new TrnStringArrayFilter();


            var events = AlarmExtensions.GetDeviceEventsSettings(filters.Services, categories);

            foreach (MdmDeviceEvent item in events.Select(t => t.Key))
            {
                if (categories.Value.Count == 0 || categories.Value.Contains(item.GetDeviceEventSettings()?.ToString()))
                    items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmDeviceEvent(item.Wrap(context), TammResourceSetKind.MdmDeviceEvent, availableServices, UnitOfWork.Context));
            }

            return items;
        }

        private List<TammResourceV1> SearchForMdmAlarmCategory(MdmEnvironmentKind environment, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            List<TammResourceV1> items = new List<TammResourceV1>();

            var resourceSet = TammResourceSetKind.MdmAlarmCategory;

            if (environment == MdmEnvironmentKind.SmartMetering)
            {
                var context = UnitOfWork.Context;
                List<MdmServiceKind> services = GetServicesFilterOrDefault(filters.Services, environment);

                foreach (MdmServiceKind service in services)
                {
                    var serviceDbValue = service.GetDbValue();

                    List<MdmAlarmCategory> categories = serviceDbValue.GetTaggedEntries<MdmAlarmCategory>();

                    foreach (MdmAlarmCategory category in categories)
                    {
                        items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmAlarmCategory(category.Wrap(serviceDbValue, context), resourceSet, service, UnitOfWork.Context));
                    }
                }
            }

            return items;
        }

        private List<TammResourceV1> SearchForMdmAlarmValue(MdmEnvironmentKind environment, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            var items = new List<TammResourceV1>();

            var resourceSet = TammResourceSetKind.MdmAlarmValue;

            var availableServices = GetServicesFilterOrDefault(filters.Services, environment);

            if (environment == MdmEnvironmentKind.SmartMetering)
            {
                var context = UnitOfWork.Context;

                foreach (MdmServiceKind service in availableServices)
                {
                    var alarms = AlarmExtensions.GetAlarmValueSettings();

                    foreach (var alarm in alarms)
                    {
                        if (alarm.Value.Services.Contains(service))
                            items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmAlarmValue(alarm.Key, resourceSet, availableServices, context));
                    }
                }
            }

            return items;
        }

        private List<TammResourceV1> SearchForMdmAlarmSource(MdmEnvironmentKind environment, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            var items = new List<TammResourceV1>();

            var context = UnitOfWork.Context;

            var availableServices = GetServicesFilterOrDefault(filters.Services, environment);

            foreach (MdmAlarmSource item in Enum.GetValues(typeof(MdmAlarmSource)))
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1(item.Wrap(context), TammResourceSetKind.MdmAlarmSource, availableServices, UnitOfWork.Context));

            return items;
        }

        private List<TammResourceV1> SearchForMdmAlarmStatus(MdmEnvironmentKind environment, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            var items = new List<TammResourceV1>();

            var context = UnitOfWork.Context;

            var availableServices = GetServicesFilterOrDefault(filters.Services, environment);

            foreach (MdmAlarmStatus item in Enum.GetValues(typeof(MdmAlarmStatus)))
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1(item.Wrap(context), TammResourceSetKind.MdmAlarmStatus, availableServices, UnitOfWork.Context));

            return items;
        }

        private List<TammResourceV1> SearchForTrnAuthenticationKind(MdmEnvironmentKind environment, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            List<TammResourceV1> items = new List<TammResourceV1>();

            var context = UnitOfWork.Context;
            var availableServices = environment.GetAvailableServices();

            foreach (TrnAuthenticationKind item in Enum.GetValues(typeof(TrnAuthenticationKind)))
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1(item.Wrap(context), TammResourceSetKind.TrnAuthenticationKind, availableServices, UnitOfWork.Context));

            return items;
        }

        private List<TammResourceV1> SearchForMdmPhysicalQuantityRangeKind(MdmEnvironmentKind environment, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            List<TammResourceV1> items = new List<TammResourceV1>();

            var resourceSet = TammResourceSetKind.MdmPhysicalQuantityRangeKind;

            if (environment == MdmEnvironmentKind.SmartMetering)
            {
                var context = UnitOfWork.Context;
                List<MdmServiceKind> services = GetServicesFilterOrDefault(filters.Services, environment);

                foreach (MdmServiceKind service in services)
                {
                    var serviceDbValue = service.GetDbValue();
                    List<MdmPhysicalQuantityRangeKind> serviceItems = serviceDbValue.GetTaggedEntries<MdmPhysicalQuantityRangeKind>();
                    foreach (MdmPhysicalQuantityRangeKind serviceItem in serviceItems)
                    {
                        items.Add(TammResourceV1MappingHelper.MapTammResourceV1(serviceItem.Wrap(serviceDbValue, context), resourceSet, service, UnitOfWork.Context));
                    }
                }
            }

            return items;
        }

        private List<TammResourceV1> SearchForMdmPhysicalDeliveryPointsCategory(MdmEnvironmentKind environment, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            List<TammResourceV1> items = new List<TammResourceV1>();

            var resourceSet = TammResourceSetKind.MdmPhysicalDeliveryPointsCategory;

            if (environment == MdmEnvironmentKind.SmartMetering)
            {
                var context = UnitOfWork.Context;
                List<MdmServiceKind> services = GetServicesFilterOrDefault(filters.Services, environment);

                foreach (MdmServiceKind service in services)
                {
                    var serviceDbValue = service.GetDbValue();
                    List<MdmPhysicalDeliveryPointsCategory> serviceItems = serviceDbValue.GetTaggedEntries<MdmPhysicalDeliveryPointsCategory>();
                    foreach (MdmPhysicalDeliveryPointsCategory serviceItem in serviceItems)
                    {
                        items.Add(TammResourceV1MappingHelper.MapTammResourceV1(serviceItem.Wrap(serviceDbValue, context), resourceSet, service, UnitOfWork.Context));
                    }
                }
            }

            return items;
        }

        private List<TammResourceV1> SearchForMdmSupplyPointStatusKind(MdmEnvironmentKind environment, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            List<TammResourceV1> items = new List<TammResourceV1>();

            var resourceSet = TammResourceSetKind.MdmSupplyPointStatusKind;

            if (environment == MdmEnvironmentKind.SmartMetering)
            {
                var context = UnitOfWork.Context;
                List<MdmServiceKind> services = GetServicesFilterOrDefault(filters.Services, environment);

                foreach (MdmServiceKind service in services)
                {
                    var serviceDbValue = service.GetDbValue();
                    List<MdmSupplyPointStatusKind> serviceItems = serviceDbValue.GetTaggedEntries<MdmSupplyPointStatusKind>();
                    foreach (MdmSupplyPointStatusKind serviceItem in serviceItems)
                    {
                        items.Add(TammResourceV1MappingHelper.MapTammResourceV1(serviceItem.Wrap(serviceDbValue, context), resourceSet, service, UnitOfWork.Context));
                    }
                }
            }

            return items;
        }

        //private List<TammResourceV1> SearchForMdmSizeClassKind(MdmEnvironmentKind environment, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        //{
        //    List<TammResourceV1> items = new List<TammResourceV1>();

        //    var resourceSet = TammResourceSetKind.MdmSizeClassKind;

        //    if (environment == MdmEnvironmentKind.SmartMetering)
        //    {
        //        var context = UnitOfWork.Context;
        //        List<MdmServiceKind> services = GetServicesFilterOrDefault(filters.Services, environment);

        //        foreach (MdmServiceKind service in services)
        //        {
        //            var serviceDbValue = service.GetDbValue();
        //            List<MdmSizeClassKind> serviceItems = serviceDbValue.GetTaggedEntries<MdmSizeClassKind>();
        //            foreach (MdmSizeClassKind serviceItem in serviceItems)
        //            {
        //                items.Add(TammResourceV1MappingHelper.MapTammResourceV1(serviceItem.Wrap(serviceDbValue, context), resourceSet, service, UnitOfWork.Context));
        //            }
        //        }
        //    }

        //    return items;
        //}

        private List<TammResourceV1> SearchForMdmExternalSizeClassKind(MdmEnvironmentKind environment, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            List<TammResourceV1> items = new List<TammResourceV1>();

            var resourceSet = TammResourceSetKind.MdmExternalSizeClassKind;

            if (environment == MdmEnvironmentKind.SmartMetering)
            {
                var context = UnitOfWork.Context;
                List<MdmServiceKind> services = GetServicesFilterOrDefault(filters.Services, environment);

                foreach (MdmServiceKind service in services)
                {
                    var serviceDbValue = service.GetDbValue();
                    List<MdmExternalSizeClassKind> serviceItems = serviceDbValue.GetTaggedEntries<MdmExternalSizeClassKind>();
                    foreach (MdmExternalSizeClassKind serviceItem in serviceItems)
                    {
                        items.Add(TammResourceV1MappingHelper.MapTammResourceV1(serviceItem.Wrap(serviceDbValue, context), resourceSet, service, UnitOfWork.Context));
                    }
                }
            }

            return items;
        }

        private List<TammResourceV1> SearchForMdmMeterKind(MdmEnvironmentKind environment, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            List<TammResourceV1> items = new List<TammResourceV1>();

            var resourceSet = TammResourceSetKind.MdmMeterKind;

            if (environment == MdmEnvironmentKind.SmartMetering)
            {
                var context = UnitOfWork.Context;
                List<MdmServiceKind> services = GetServicesFilterOrDefault(filters.Services, environment);

                foreach (MdmServiceKind service in services)
                {
                    var serviceDbValue = service.GetDbValue();
                    List<MdmMeterKind> serviceItems = serviceDbValue.GetTaggedEntries<MdmMeterKind>();
                    foreach (MdmMeterKind serviceItem in serviceItems)
                    {
                        items.Add(TammResourceV1MappingHelper.MapTammResourceV1(serviceItem.Wrap(serviceDbValue, context), resourceSet, service, UnitOfWork.Context));
                    }
                }
            }

            return items;
        }

        private List<TammResourceV1> SearchForMdmConnectedEquipmentKind(MdmEnvironmentKind environment, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            List<TammResourceV1> items = new List<TammResourceV1>();

            var resourceSet = TammResourceSetKind.MdmConnectedEquipmentKind;

            if (environment == MdmEnvironmentKind.SmartMetering)
            {
                var context = UnitOfWork.Context;
                List<MdmServiceKind> services = GetServicesFilterOrDefault(filters.Services, environment);

                foreach (MdmServiceKind service in services)
                {
                    var serviceDbValue = service.GetDbValue();
                    List<MdmConnectedEquipmentKind> serviceItems = serviceDbValue.GetTaggedEntries<MdmConnectedEquipmentKind>();
                    foreach (MdmConnectedEquipmentKind serviceItem in serviceItems)
                    {
                        items.Add(TammResourceV1MappingHelper.MapTammResourceV1(serviceItem.Wrap(serviceDbValue, context), resourceSet, service, UnitOfWork.Context));
                    }
                }
            }

            return items;
        }

        private List<TammResourceV1> SearchForMunicipalities(MdmEnvironmentKind environment, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            List<TammResourceV1> items = new();

            var cseItems = CSEDB.DistinctSearch(UnitOfWork);

            foreach (CSE cse in cseItems)
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1City(cse, UnitOfWork.Context));

            return items;
        }

        private List<TammResourceV1> SearchForMdmWorkOrderCode(MdmEnvironmentKind environment, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            List<TammResourceV1> items = new List<TammResourceV1>();

            List<MdmServiceKind> services = GetServicesFilterOrDefault(filters.Services, environment);

            if (services.Contains(MdmServiceKind.Electric))
            {
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmWorkOrderCode(MdmWorkOrderCode.SupplyActivation, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmWorkOrderCode(MdmWorkOrderCode.SupplyDisconnection, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmWorkOrderCode(MdmWorkOrderCode.ContractDataVariations, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmWorkOrderCode(MdmWorkOrderCode.AccountTransfer, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmWorkOrderCode(MdmWorkOrderCode.DeviceReprogramming, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmWorkOrderCode(MdmWorkOrderCode.DataReading, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmWorkOrderCode(MdmWorkOrderCode.DeviceDataReading, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmWorkOrderCode(MdmWorkOrderCode.SupplyReductionForArrearage, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmWorkOrderCode(MdmWorkOrderCode.SupplyDisconnectionForArrearage, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmWorkOrderCode(MdmWorkOrderCode.SupplyActivationPostArrearage, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmWorkOrderCode(MdmWorkOrderCode.Installation, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmWorkOrderCode(MdmWorkOrderCode.Removal, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmWorkOrderCode(MdmWorkOrderCode.Shifting, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmWorkOrderCode(MdmWorkOrderCode.Substitution, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmWorkOrderCode(MdmWorkOrderCode.UnplannedSubstitution, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmWorkOrderCode(MdmWorkOrderCode.SubstitutionWithoutReprogramming, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmWorkOrderCode(MdmWorkOrderCode.EmergencySubstitution, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmWorkOrderCode(MdmWorkOrderCode.HesUpdate, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmWorkOrderCode(MdmWorkOrderCode.OutboundCallingSlotsConfiguration, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmWorkOrderCode(MdmWorkOrderCode.EndDeviceConfiguration, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
            }

            if (services.Contains(MdmServiceKind.Gas))
            {
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmWorkOrderCode(MdmWorkOrderCode.DeviceReprogramming, new MdmServiceKind[] { MdmServiceKind.Gas }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmWorkOrderCode(MdmWorkOrderCode.DeviceReprogrammingCustom, new MdmServiceKind[] { MdmServiceKind.Gas }, UnitOfWork.Context));
            }

            return items;
        }

        private List<TammResourceV1> SearchForMdmWorkForceOrderCode(MdmEnvironmentKind environment, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            List<TammResourceV1> items = new List<TammResourceV1>();

            List<MdmServiceKind> services = GetServicesFilterOrDefault(filters.Services, environment);

            if (services.Contains(MdmServiceKind.Electric))
            {
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmWorkOrderCode(MdmWorkOrderCode.SupplyActivation, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmWorkOrderCode(MdmWorkOrderCode.SupplyDisconnection, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmWorkOrderCode(MdmWorkOrderCode.ContractDataVariations, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmWorkOrderCode(MdmWorkOrderCode.AccountTransfer, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmWorkOrderCode(MdmWorkOrderCode.DeviceReprogramming, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmWorkOrderCode(MdmWorkOrderCode.DataReading, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmWorkOrderCode(MdmWorkOrderCode.SupplyReductionForArrearage, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmWorkOrderCode(MdmWorkOrderCode.SupplyDisconnectionForArrearage, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmWorkOrderCode(MdmWorkOrderCode.SupplyActivationPostArrearage, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmWorkOrderCode(MdmWorkOrderCode.Installation, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmWorkOrderCode(MdmWorkOrderCode.EmergencyInstallation, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmWorkOrderCode(MdmWorkOrderCode.Removal, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
            }

            if (services.Contains(MdmServiceKind.Gas))
            {
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmWorkOrderCode(MdmWorkOrderCode.DeviceReprogramming, new MdmServiceKind[] { MdmServiceKind.Gas }, UnitOfWork.Context));
            }

            return items;
        }

        private List<TammResourceV1> SearchForMdmQuarterHourLoadProfileMeasureType(MdmEnvironmentKind environment, TammResourceV1Filters filters, TrnSearchSettingsV1 settings, bool useDBDescriptionAsKey = false)
        {
            List<TammResourceV1> items = new List<TammResourceV1>();

            var resourceSet = TammResourceSetKind.MdmQuarterHourLoadProfileMeasureType;

            if (environment == MdmEnvironmentKind.SmartMetering)
            {
                var context = UnitOfWork.Context;
                List<MdmServiceKind> services = GetServicesFilterOrDefault(filters.Services, environment);

                foreach (MdmServiceKind service in services)
                {
                    var serviceDbValue = service.GetDbValue();
                    List<MdmQuarterHourLoadProfileMeasureType> serviceItems = serviceDbValue.GetTaggedEntries<MdmQuarterHourLoadProfileMeasureType>();
                    foreach (MdmQuarterHourLoadProfileMeasureType serviceItem in serviceItems)
                    {
                        items.Add(TammResourceV1MappingHelper.MapTammResourceV1(serviceItem.Wrap(serviceDbValue, context), resourceSet, service, UnitOfWork.Context, useDBDescriptionAsKey));
                    }
                }
            }

            return items;
        }

        private List<TammResourceV1> SearchForMdmReadingMeasureType(MdmEnvironmentKind environment, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            List<TammResourceV1> items = new List<TammResourceV1>();

            var resourceSet = TammResourceSetKind.MdmReadingMeasureType;

            if (environment == MdmEnvironmentKind.SmartMetering)
            {
                var context = UnitOfWork.Context;
                List<MdmServiceKind> services = GetServicesFilterOrDefault(filters.Services, environment);

                foreach (MdmServiceKind service in services)
                {
                    var serviceDbValue = service.GetDbValue();
                    List<MdmReadingMeasureType> serviceItems = serviceDbValue.GetTaggedEntries<MdmReadingMeasureType>();
                    foreach (MdmReadingMeasureType serviceItem in serviceItems)
                    {
                        if (serviceItem == MdmReadingMeasureType.ActiveEn_Wit)
                            //NOTA: analizzando il sac questo valore veniva utilizzato solo nei JANZ, il cui significato sembrerebbe essere in realtà una potenza istantanea e non una energia.
                            //Per evitare posssibili errori orm per ora il valore nell'enum lo manteniamo, eliminandolo tra i filtri di ricerca del web (vedi task roadmap #49668).
                            continue;

                        items.Add(TammResourceV1MappingHelper.MapTammResourceV1(serviceItem.Wrap(serviceDbValue, context), resourceSet, service, UnitOfWork.Context));
                    }
                }
            }

            return items;
        }

        private List<TammResourceV1> SearchForMdmDeviceDataCode(MdmEnvironmentKind environment, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            List<TammResourceV1> items = new List<TammResourceV1>();

            items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmDeviceDataCode(MdmDeviceDataCode.SupplyPointCode, UnitOfWork.Context));
            items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmDeviceDataCode(MdmDeviceDataCode.EndOfDay, UnitOfWork.Context));
            items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmDeviceDataCode(MdmDeviceDataCode.GprsApn, UnitOfWork.Context));
            items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmDeviceDataCode(MdmDeviceDataCode.PhoneNumber, UnitOfWork.Context));
            items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmDeviceDataCode(MdmDeviceDataCode.PrimayHesReference, UnitOfWork.Context));
            items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmDeviceDataCode(MdmDeviceDataCode.SecondaryHesReference, UnitOfWork.Context));
            items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmDeviceDataCode(MdmDeviceDataCode.FirmwareVersion, UnitOfWork.Context));
            items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmDeviceDataCode(MdmDeviceDataCode.AutomaticWakeUp, UnitOfWork.Context));
            items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmDeviceDataCode(MdmDeviceDataCode.RadioSignalStrength, UnitOfWork.Context));
            items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmDeviceDataCode(MdmDeviceDataCode.RadioChannel, UnitOfWork.Context));
            items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmDeviceDataCode(MdmDeviceDataCode.PushSetup, UnitOfWork.Context));
            items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmDeviceDataCode(MdmDeviceDataCode.GasParameters, UnitOfWork.Context));
            items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmDeviceDataCode(MdmDeviceDataCode.ModemConfiguration, UnitOfWork.Context));
            items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmDeviceDataCode(MdmDeviceDataCode.ValveConfiguration, UnitOfWork.Context));
            items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmDeviceDataCode(MdmDeviceDataCode.BatteryStatus, UnitOfWork.Context));
            items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmDeviceDataCode(MdmDeviceDataCode.Diagnostics, UnitOfWork.Context));
            items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmDeviceDataCode(MdmDeviceDataCode.FirmwareUpdateStatus, UnitOfWork.Context));
            items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmDeviceDataCode(MdmDeviceDataCode.ClockMisalignment, UnitOfWork.Context));
            items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmDeviceDataCode(MdmDeviceDataCode.InstallationStatus, UnitOfWork.Context));
            items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmDeviceDataCode(MdmDeviceDataCode.ReachabilityStatus, UnitOfWork.Context));
            items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmDeviceDataCode(MdmDeviceDataCode.ValveState, UnitOfWork.Context));

            return items;
        }

        private List<TammResourceV1> SearchForMdmCommandCode(MdmEnvironmentKind environment, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            List<TammResourceV1> items = new List<TammResourceV1>();

            List<MdmServiceKind> services = GetServicesFilterOrDefault(filters.Services, environment);

            if (services.Contains(MdmServiceKind.Electric))
            {
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmCommandCode(MdmCommandCode.AddSubstationToHes, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmCommandCode(MdmCommandCode.UpdateSubstationToHes, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmCommandCode(MdmCommandCode.RemoveSubstationFromHes, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmCommandCode(MdmCommandCode.AddTransformerToHes, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmCommandCode(MdmCommandCode.RemoveTransformerFromHes, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmCommandCode(MdmCommandCode.AddSupplyPointToTransformerLinkToHes, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmCommandCode(MdmCommandCode.RemoveSupplyPointToTransformerLinkFromHes, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmCommandCode(MdmCommandCode.AddLineToTransformerLinkToHes, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmCommandCode(MdmCommandCode.RemoveLineToTransformerLinkFromHes, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));

                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmCommandCode(MdmCommandCode.InterruptionsReading, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmCommandCode(MdmCommandCode.VoltageVariationsReading, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmCommandCode(MdmCommandCode.OutboundCallingSlotsConfiguration, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmCommandCode(MdmCommandCode.ClockSynchronization, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmCommandCode(MdmCommandCode.OutboundCall, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmCommandCode(MdmCommandCode.PartialLoadProfileRecovery, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));

                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmCommandCode(MdmCommandCode.AddDeviceToHes, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmCommandCode(MdmCommandCode.UpdateDeviceToHes, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmCommandCode(MdmCommandCode.RemoveDeviceFromHes, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmCommandCode(MdmCommandCode.AddSupplyPointToHes, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmCommandCode(MdmCommandCode.UpdateSupplyPointToHes, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmCommandCode(MdmCommandCode.RemoveSupplyPointFromHes, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmCommandCode(MdmCommandCode.AddDeviceToSupplyPointLinkToHes, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmCommandCode(MdmCommandCode.UpdateDeviceToSupplyPointLinkToHes, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmCommandCode(MdmCommandCode.RemoveDeviceToSupplyPointLinkFromHes, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmCommandCode(MdmCommandCode.AddOperationalUnitToHes, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmCommandCode(MdmCommandCode.UpdateOperationalUnitToHes, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmCommandCode(MdmCommandCode.RemoveOperationalUnitFromHes, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmCommandCode(MdmCommandCode.AddWorkForceOperatorToHes, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmCommandCode(MdmCommandCode.UpdateWorkForceOperatorToHes, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmCommandCode(MdmCommandCode.RemoveWorkForceOperatorFromHes, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                 
            }

            return items;
        }

        private List<TammResourceV1> MeterCategoryForElectricService(MdmEnvironmentKind environment, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            List<TammResourceV1> items = new List<TammResourceV1>();

            List<MdmServiceKind> services = GetServicesFilterOrDefault(filters.Services, environment);
            var context = UnitOfWork.Context;

            var resourceSet = TammResourceSetKind.MdmMeterCategoryForElectricServiceKind;
            if (services.Contains(MdmServiceKind.Electric))
            {
                var serviceDbValue = MdmServiceKind.Electric.GetDbValue();
                List<MdmMeterCategoryForElectricServiceKind> serviceItems = serviceDbValue.GetTaggedEntries<MdmMeterCategoryForElectricServiceKind>();
                foreach (MdmMeterCategoryForElectricServiceKind serviceItem in serviceItems)
                {
                    items.Add(TammResourceV1MappingHelper.MapTammResourceV1(serviceItem.Wrap(serviceDbValue, context), resourceSet, MdmServiceKind.Electric, UnitOfWork.Context));
                }
            }

            return items;
        }

        private List<TammResourceV1> SearchForMdmEndDeviceConfigurationCode(MdmEnvironmentKind environment, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            List<TammResourceV1> items = new List<TammResourceV1>();

            List<MdmServiceKind> services = GetServicesFilterOrDefault(filters.Services, environment);

            if (services.Contains(MdmServiceKind.Electric))
            {
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmEndDeviceConfigurationCode(MdmEndDeviceConfigurationCode.Pair, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmEndDeviceConfigurationCode(MdmEndDeviceConfigurationCode.Reinitialize, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmEndDeviceConfigurationCode(MdmEndDeviceConfigurationCode.EditPairing, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmEndDeviceConfigurationCode(MdmEndDeviceConfigurationCode.Unpair, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
            }

            return items;
        }

        private List<TammResourceV1> SearchForMdmEndDeviceConfigurationProfileCode(MdmEnvironmentKind environment, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            List<TammResourceV1> items = new List<TammResourceV1>();

            List<MdmServiceKind> services = GetServicesFilterOrDefault(filters.Services, environment);

            if (services.Contains(MdmServiceKind.Electric))
            {
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmEndDeviceConfigurationProfileCode(MdmEndDeviceConfigurationProfileCode.ECD_P1, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmEndDeviceConfigurationProfileCode(MdmEndDeviceConfigurationProfileCode.ECD_P1U, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmEndDeviceConfigurationProfileCode(MdmEndDeviceConfigurationProfileCode.ECD_P2, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmEndDeviceConfigurationProfileCode(MdmEndDeviceConfigurationProfileCode.ECD_P2U, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmEndDeviceConfigurationProfileCode(MdmEndDeviceConfigurationProfileCode.ECD_P3, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmEndDeviceConfigurationProfileCode(MdmEndDeviceConfigurationProfileCode.ECD_P3U, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmEndDeviceConfigurationProfileCode(MdmEndDeviceConfigurationProfileCode.ECD_P4, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmEndDeviceConfigurationProfileCode(MdmEndDeviceConfigurationProfileCode.ECD_P4U, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmEndDeviceConfigurationProfileCode(MdmEndDeviceConfigurationProfileCode.ECD_P5, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmEndDeviceConfigurationProfileCode(MdmEndDeviceConfigurationProfileCode.ECD_P5U, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmEndDeviceConfigurationProfileCode(MdmEndDeviceConfigurationProfileCode.ECD_P6, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmEndDeviceConfigurationProfileCode(MdmEndDeviceConfigurationProfileCode.ECD_P6U, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmEndDeviceConfigurationProfileCode(MdmEndDeviceConfigurationProfileCode.ECD_P6_2, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmEndDeviceConfigurationProfileCode(MdmEndDeviceConfigurationProfileCode.ECD_P6_3, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmEndDeviceConfigurationProfileCode(MdmEndDeviceConfigurationProfileCode.ECD_P6_4, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmEndDeviceConfigurationProfileCode(MdmEndDeviceConfigurationProfileCode.ECD_P6_5, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmEndDeviceConfigurationProfileCode(MdmEndDeviceConfigurationProfileCode.ECD_P7, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmEndDeviceConfigurationProfileCode(MdmEndDeviceConfigurationProfileCode.ECD_P7U, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmEndDeviceConfigurationProfileCode(MdmEndDeviceConfigurationProfileCode.ECD_P7_2, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmEndDeviceConfigurationProfileCode(MdmEndDeviceConfigurationProfileCode.ECD_P7_3, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmEndDeviceConfigurationProfileCode(MdmEndDeviceConfigurationProfileCode.ECD_P7_4, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmEndDeviceConfigurationProfileCode(MdmEndDeviceConfigurationProfileCode.ECD_P7_5, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1MdmEndDeviceConfigurationProfileCode(MdmEndDeviceConfigurationProfileCode.ECD_DIS, new MdmServiceKind[] { MdmServiceKind.Electric }, UnitOfWork.Context));
            }

            return items;
        }
    }
}