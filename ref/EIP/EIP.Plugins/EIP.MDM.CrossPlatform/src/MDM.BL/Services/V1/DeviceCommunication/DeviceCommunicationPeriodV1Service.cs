using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunicationPeriod;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;
using static System.FormattableString;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceCommunicationPeriod
{
    public class DeviceCommunicationPeriodV1Service : MdmV1Service<IMdmUnitOfWork>, IDeviceCommunicationPeriodInfoV1Service
    {
        private readonly IDeviceCommunicationPeriodInfoV1Repository _repo;
        private readonly IEventTriggerRepository _repoEventTrigger;
        private readonly IDeviceCommunicationSessionStatisticsRawDataV1Repository _repoSessionStatistic;
        private readonly IWarehouseDeviceV1Repository _repoWarehouse;

        public DeviceCommunicationPeriodV1Service(IDeviceCommunicationPeriodInfoV1Repository repo, IEventTriggerRepository repoEventTrigger,
             IWarehouseDeviceV1Repository repowarehouse, IDeviceCommunicationSessionStatisticsRawDataV1Repository repoSessionStatistic)
        {
            _repo = repo;
            _repoEventTrigger = repoEventTrigger;
            _repoWarehouse = repowarehouse;
            _repoSessionStatistic = repoSessionStatistic;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repo.UnitOfWork = UnitOfWork;
            _repoEventTrigger.UnitOfWork = UnitOfWork;
            _repoSessionStatistic.UnitOfWork = UnitOfWork;
            _repoWarehouse.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(MdmServiceKind service, WebDeviceCommunicationPeriodInfoV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<WebDeviceCommunicationPeriodInfoV1> items = Search(service, filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<WebDeviceCommunicationPeriodInfoV1> Search(MdmServiceKind service, WebDeviceCommunicationPeriodInfoV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchFilters(filters);

                var items = _repo.Search(service, filters, settings);
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<TammDeviceCommunicationDashboardV1> SearchForDashboard(MdmServiceKind service, string companyId, TammDeviceCommunicationDashboardV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                var item = _repo.SearchForDashboard(service, companyId, filters, settings);
                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDtoCollection SearchForReport(DeviceCommunicationPeriodInfoV1Constraints constraints, WebDeviceCommunicationPeriodInfoV1Filters filters, TrnReportSettingsV1 settings)
        {
            /**
             ** TODO:
             *
             ** This method is necessary for exporting calculated fields that are not part of the DTO.
             ** It is currently in a temporary location for a specific case,
             ** needs to be redesigned and relocated to meet various requirements such as other reports.
             **/

            try
            {
                Func<IDictionary<string, object>, IEnumerable<TrnPropertyInfo>, IDictionary<string, object>> orderExpandoAction = (expandoDict, properties) =>
                {
                    IDictionary<string, object> orderedExpando = new ExpandoObject();

                    foreach (var prop in properties)
                    {
                        foreach (var item in expandoDict)
                        {
                            if (item.Key.Equals(prop.UniqueName, StringComparison.OrdinalIgnoreCase))
                            {
                                orderedExpando[item.Key] = expandoDict[item.Key];
                            }
                        }
                    }

                    return orderedExpando;
                };

                ValidateSearchConstraints(constraints);

                List<WebDeviceCommunicationPeriodInfoV1> items = Search(constraints.Service, filters, settings);

                if (items.Count() == 0)
                {
                    TrnDtoCollection emptyList = items.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                    return emptyList;
                }

                var extendedItems = new List<IDictionary<string, object>>();

                TrnDtoCollection mainDtoItems = items.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                foreach (var mainDtoItem in mainDtoItems)
                {
                    IDictionary<string, object> expandoDict = new ExpandoObject();

                    foreach (var key in mainDtoItem.Keys)
                    {
                        object obj = string.Empty;

                        if (mainDtoItem.TryGetValue(key, out obj))
                        {
                            if (obj is bool value)
                            {
                                if (value == true)
                                {
                                    obj = UnitOfWork.Context.Resources.GetResource("Yes");
                                }
                                else
                                {
                                    obj = UnitOfWork.Context.Resources.GetResource("No");
                                }
                            }
                            expandoDict.Add(key, obj);
                        }
                    }

                    expandoDict = orderExpandoAction(expandoDict, settings.Properties);

                    WebDeviceCommunicationPeriodInfoV1 dalItem = items[mainDtoItems.IndexOf(mainDtoItem)];

                    foreach (var info in dalItem.DailyInformations)
                    {
                        if (info.Date != null)
                        {
                            var key = Invariant($"{info.Date:dd MMM}");
                            var value = info.CommunicationsCount.ToString() + "/" + info.ExpectedCommunicationsCount.ToString();

                            expandoDict.Add(key, value);
                        }
                    }

                    extendedItems.Add(expandoDict);
                }

                var dtoItems = new TrnDtoCollection(extendedItems, UnitOfWork.Context.Data.Settings.Dto);

                foreach (var item in dtoItems.Properties)
                {
                    var settingsProp = settings.Properties.Where(el => el.UniqueName.ToLower() == item.UniqueName.ToLower()).FirstOrDefault();

                    if (settingsProp != null && !settingsProp.Text.IsNullOrEmpty())
                    {
                        item.Text = settingsProp.Text;
                    }
                }

                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchConstraints(DeviceCommunicationPeriodInfoV1Constraints constraints)
        {
            if (!constraints.Service.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(constraints.Service));
        }

        public TrnDataOutcome<TrnDto> LoadForApi(MdmServiceKind service, string day, string deviceId, TrnSearchSettingsV1 settings)
        {
            try
            {
                WebDailyDeviceCommunicationInfoV1 item = Load(service, day, deviceId, settings);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public WebDailyDeviceCommunicationInfoV1 Load(MdmServiceKind service, string day, string deviceId, TrnSearchSettingsV1 settings)
        {
            try
            {
                var items = _repo.Load(service, day, deviceId, settings);
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchFilters(WebDeviceCommunicationPeriodInfoV1Filters filters)
        {
            filters.CompanyId = ApplyAllowedCompanies(filters.CompanyId, UnitOfWork.Context);
            filters.CompanyId.Validate(new TrnFilterMode[] { TrnFilterMode.Equal }, TrnFilterMode.Equal);
            filters.DeviceSerialNumber?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.SupplyPointCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.HesProtocolCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Equal);
            filters.PhysicalDeliveryPointsCategory?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal }, TrnFilterMode.Equal);
            filters.ElectricMeterCategory?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal }, TrnFilterMode.Equal);
            filters.DailyDeviceCommunicationDate?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
            filters.DailyDeviceCommunicationOutcome?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal }, TrnFilterMode.Equal);
            filters.DailyDeviceCommunicationIsExpected?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal }, TrnFilterMode.Equal);
            filters.DailyDeviceCommunicationOutcomeCriteria?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal }, TrnFilterMode.Equal);
            filters.IsSupplyActive?.Validate(TrnFilterMode.Equal);
        }

        public async Task ElaborateTriggerDailyDeviceCommunicationAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"DeviceCommunicationPeriodV1Service::{nameof(ElaborateTriggerDailyDeviceCommunicationAsync)}: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

            Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
            {
                long marker = GetNewNumericProcessingMarker();
                var markedItems = _repoEventTrigger.MarkNewItems(marker, new List<string>() { MdmEventTriggerAction.DailyDeviceCommunication }, null, maxItemsPerIteration);

                if (markedItems.Count > 0)
                {
                    foreach (var item in markedItems)
                    {
                        try
                        {
                            if (!item.IsLastTrigger)
                            {
                                _repoEventTrigger.ChangeStatus(item.Id, MdmEventTriggerStatus.Skipped, null);
                                continue;
                            }

                            switch (item.Type)
                            {
                                case MdmEventTriggerType.DeviceInstallation:
                                    {
                                        var additionalInfo = item.AdditionalInfo.TryDeserializeJson<InternalDeviceInstallationTriggerInfo>(UnitOfWork.Context);

                                        if (additionalInfo.InstallationDate.HasValue)
                                        {
                                            var referenceDay = additionalInfo.InstallationDate.Value;

                                            _repoSessionStatistic.DeleteExpectedDailyDeviceCommunicationsGreaterOrEqualThanDay(additionalInfo.WarehouseDeviceId, referenceDay);
                                            _repoWarehouse.UpdateImportExpectedDailyDeviceCommunicationsItems(additionalInfo.WarehouseDeviceId, referenceDay.AddDays(-1));
                                        }
                                    }
                                    break;

                                case MdmEventTriggerType.DeviceRemoval:
                                    {
                                        var additionalInfo = item.AdditionalInfo.TryDeserializeJson<InternalDeviceRemovalTriggerInfo>(UnitOfWork.Context);

                                        if (additionalInfo.RemovalDate.HasValue)
                                        {
                                            var referenceDay = additionalInfo.RemovalDate.Value;

                                            _repoSessionStatistic.DeleteExpectedDailyDeviceCommunicationsGreaterOrEqualThanDay(additionalInfo.WarehouseDeviceId, referenceDay.AddDays(1));
                                            _repoWarehouse.UpdateImportExpectedDailyDeviceCommunicationsItems(additionalInfo.WarehouseDeviceId, referenceDay);
                                        }
                                    }
                                    break;

                                case MdmEventTriggerType.DeviceSubstitution:
                                    {
                                        var additionalInfo = item.AdditionalInfo.TryDeserializeJson<InternalDeviceSubstitutionTriggerInfo>(UnitOfWork.Context);

                                        if (additionalInfo.InstallationInfo != null && additionalInfo.RemovalInfo != null)
                                        {
                                            // removal
                                            if (additionalInfo.RemovalInfo.RemovalDate.HasValue)
                                            {
                                                var removalDay = additionalInfo.RemovalInfo.RemovalDate.Value;

                                                _repoSessionStatistic.DeleteExpectedDailyDeviceCommunicationsGreaterOrEqualThanDay(additionalInfo.RemovalInfo.WarehouseDeviceId, removalDay.AddDays(1));
                                                _repoWarehouse.UpdateImportExpectedDailyDeviceCommunicationsItems(additionalInfo.RemovalInfo.WarehouseDeviceId, removalDay);
                                            }

                                            // installation
                                            if (additionalInfo.InstallationInfo.InstallationDate.HasValue)
                                            {
                                                var installationDay = additionalInfo.InstallationInfo.InstallationDate.Value;

                                                _repoSessionStatistic.DeleteExpectedDailyDeviceCommunicationsGreaterOrEqualThanDay(additionalInfo.InstallationInfo.WarehouseDeviceId, installationDay);
                                                _repoWarehouse.UpdateImportExpectedDailyDeviceCommunicationsItems(additionalInfo.InstallationInfo.WarehouseDeviceId, installationDay.AddDays(-1));
                                            }
                                        }
                                    }
                                    break;

                                default:
                                    break;
                            }

                            _repoEventTrigger.ChangeStatus(item.Id, MdmEventTriggerStatus.Completed, null);
                        }
                        catch (Exception ex)
                        {
                            _repoEventTrigger.ChangeStatus(item.Id, MdmEventTriggerStatus.Error, ex.Message);
                        }
                    }
                    _repoEventTrigger.Archiviate(marker);
                }

                return Task.FromResult(markedItems.Count);
            };

            await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, cancellationToken)
                    .ConfigureAwait(false);

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
        }
    }
}