using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CoreTablesExtension;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTrigger;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointMeters
{
    public partial class SupplyPointMeterV1Service
    {
        public async Task SynchronizeFromMasterTableToTammExtendedTableAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"SupplyPointMeterV1Service::SynchronizeFromMasterTableToTammExtendedTable: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

            var companies = UnitOfWork.Framework.SearchCompanies(false, null, null);
            var managedMasterfiles = UnitOfWork.Masterfiles.GetManagedMasterfileSupplyPointDeviceOfAllCompanies(UnitOfWork.Context, companies, (companyId, searchParams) => UnitOfWork.Framework.SearchForCompanySwSettingBaseInfo(companyId, searchParams));

            Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
            {
                long marker = GetNewNumericProcessingMarker();
                var itemsCount = _repoSupplyPointMeters.CreateMissingRowsFromMasterTableToTammExtendedTable(maxItemsPerIteration, managedMasterfiles);

                return Task.FromResult(itemsCount);
            };

            await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, cancellationToken)
                    .ConfigureAwait(false);

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
        }

        public async Task CheckDataChangeForTriggerCreationAsync(int maxItemsPerIteration, int maxIterations, int updateTresholdInHours, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"SupplyPointMeterV1Service::CheckDataChangeForTriggerCreation: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

            // NOTE: ProductionPhotovoltaic and Production are both mapped to ElectricProduction
            var sendablesCategories = new List<MdmPhysicalDeliveryPointsCategory>() {
                    MdmPhysicalDeliveryPointsCategory.ElectricOutput,
                    MdmPhysicalDeliveryPointsCategory.ElectricOutputInterconnection,
                    MdmPhysicalDeliveryPointsCategory.ElectricProduction,
                    MdmPhysicalDeliveryPointsCategory.ElectricCabinMeasure,
                    MdmPhysicalDeliveryPointsCategory.ElectricChargingStation
                };

            var companies = UnitOfWork.Framework.SearchCompanies(false, null, null);
            var masterfileSettings = UnitOfWork.Masterfiles.GetMasterFileTriggerSettingsForCompanies(UnitOfWork.Context, companies, (companyId, searchParams) => UnitOfWork.Framework.SearchForCompanySwSettingBaseInfo(companyId, searchParams));
            var managedMasterfileServices = UnitOfWork.Masterfiles.GetManagedMasterfileSupplyPointDeviceOfAllCompanies(UnitOfWork.Context, companies, (companyId, searchParams) => UnitOfWork.Framework.SearchForCompanySwSettingBaseInfo(companyId, searchParams));

            Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
            {
                int processedSupplyPointsWithNewItems = ProcessSupplyPointsWithNewItems(maxItemsPerIteration, managedMasterfileServices, masterfileSettings.Item3, sendablesCategories);

                int processedSupplyPointsWithExistingItems = ProcessedSupplyPointsWithExistingItems(maxItemsPerIteration, updateTresholdInHours, managedMasterfileServices, masterfileSettings.Item3, sendablesCategories);

                return Task.FromResult(processedSupplyPointsWithNewItems + processedSupplyPointsWithExistingItems);
            };

            try
            {
                await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, cancellationToken)
                        .ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, "Error while creating triggers for supply point meters data change");
                UnitOfWork.ThrowIfNotConnected();
            }

            try
            {
                long cleanupTag = GetCleanupNumericProcessingMarker();
                _repoSupplyPointMeters.UnmarkForCleanupForMMU(cleanupTag);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, "Error on tag cleanup for supply point meters on MMU data change");
                UnitOfWork.ThrowIfNotConnected();
            }

            try
            {
                long cleanupTag = GetCleanupNumericProcessingMarker();
                _repoSupplyPointMeters.UnmarkForCleanup(cleanupTag);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, "Error on tag cleanup for supply point meters data change");
                throw;
            }

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
        }

        private int ProcessedSupplyPointsWithExistingItems(int maxItemsPerIteration, int updateTresholdInHours, Dictionary<string, List<MdmServiceKind>> managedServices, Dictionary<string, SupplyPointDeviceMasterfilesManagementSettingsV1> supplyPointDeviceSettings, List<MdmPhysicalDeliveryPointsCategory> sendablesCategories)
        {
            long marker = GetNewNumericProcessingMarker();
            var markedData = _repoSupplyPointMeters.MarkChangedItemsBySupplyPoint(marker, maxItemsPerIteration, updateTresholdInHours, managedServices);

            if (markedData.Items.IsNullOrEmpty())
                return 0;

            List<InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1>> changedItems = new();
            List<EventTriggerForCreationV1> eventTriggerItems = new();
            var markedItems = markedData.Items.ToList();

            foreach (var item in markedItems)
            {
                AnalyzeExistingItemsForTriggerCreation(supplyPointDeviceSettings, sendablesCategories, changedItems, eventTriggerItems, item);
            }

            string updateDate = DateTime.Now.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);

            _repoEventTrigger.CreateForDataSet(eventTriggerItems);

            _repoSupplyPointMeters.UpdateForDataChange(changedItems, updateDate);

            _repoSupplyPointMeters.UnmarkSupplyPointForMMU(marker, updateDate);

            return markedData?.MarkedCount ?? 0;
        }

        private int ProcessSupplyPointsWithNewItems(int maxItemsPerIteration, Dictionary<string, List<MdmServiceKind>> managedServices, Dictionary<string, SupplyPointDeviceMasterfilesManagementSettingsV1> supplyPointDeviceSettings, List<MdmPhysicalDeliveryPointsCategory> sendablesCategories)
        {
            long marker = GetNewNumericProcessingMarker();
            var markedData = _repoSupplyPointMeters.MarkNewItemsBySupplyPoint(marker, maxItemsPerIteration, managedServices);

            if (markedData.Items.IsNullOrEmpty())
                return 0;

            IEnumerable<IGrouping<string, InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1>>> itemsBySupplyPoint = markedData.Items.GroupBy(item => item.ActualFields?.SupplyPointId);

            List<InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1>> changedItems = new();
            List<EventTriggerForCreationV1> eventTriggerItems = new();

            InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1> installationItem;
            InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1> substitutedItem;

            foreach (var itemsGroup in itemsBySupplyPoint)
            {
                installationItem = null;
                substitutedItem = null;

                var supplyPointId = itemsGroup.Key;
                IOrderedEnumerable<InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1>> orderedItemsForSupplyPoint = itemsGroup.OrderByDescending(item => item.ActualFields.InstallationDate);

                // get the first row that is a new item in M_MMUEX
                installationItem = orderedItemsForSupplyPoint.FirstOrDefault(item => item.IsNewRow());
                if (installationItem != null)
                {
                    changedItems.Add(installationItem);

                    // check if it is a substitution, i.e. if there is some removal
                    substitutedItem = orderedItemsForSupplyPoint.FirstOrDefault(
                        item => item != installationItem && HasBeenRemoved(item) && item.ActualFields.RemovalDate.HasValue && installationItem.ActualFields.InstallationDate.HasValue && item.ActualFields.RemovalDate <= installationItem.ActualFields.InstallationDate);
                    if (substitutedItem != null)
                    {
                        changedItems.Add(substitutedItem);

                        AddTriggersForSubstitution(supplyPointDeviceSettings, sendablesCategories, eventTriggerItems, substitutedItem, installationItem);
                    }
                    else
                    {
                        AddTriggersForInstallation(supplyPointDeviceSettings, sendablesCategories, eventTriggerItems, installationItem);
                    }
                }

                // check the other items not involved in the substitution/installation
                foreach (var item in orderedItemsForSupplyPoint)
                {
                    // Note: substitutedItem may be null in case of simple installations
                    if (!item.IsNewRow() && item != substitutedItem)
                    {
                        AnalyzeExistingItemsForTriggerCreation(supplyPointDeviceSettings, sendablesCategories, changedItems, eventTriggerItems, item);
                    }
                }
            }

            string updateDate = DateTime.Now.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);

            _repoEventTrigger.CreateForDataSet(eventTriggerItems);

            _repoSupplyPointMeters.UpdateForDataChange(changedItems, updateDate);

            _repoSupplyPointMeters.UnmarkSupplyPointForMMU(marker, updateDate);

            return markedData?.MarkedCount ?? 0;
        }

        private void AnalyzeExistingItemsForTriggerCreation(Dictionary<string, SupplyPointDeviceMasterfilesManagementSettingsV1> supplyPointDeviceSettings, List<MdmPhysicalDeliveryPointsCategory> sendablesCategories, List<InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1>> changedItems, List<EventTriggerForCreationV1> eventTriggerItems, InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1> item)
        {
            if (!item.HasChanged())
                return;

            var service = (item.ActualFields?.ServiceKind ?? item.StoredFields?.ServiceKind) ?? MdmServiceKind.Undefined;
            var trnDeviceUpdateEnabled = IsTriggerEnabled(supplyPointDeviceSettings, item.CompanyId, service, MdmEventTriggerAction.TrnMasterfilesDeviceUpdate);
            var enelSupplyPointDeviceUpdateEnabled = IsTriggerEnabled(supplyPointDeviceSettings, item.CompanyId, service, MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceUpdate);
            var enelSupplyPointDeviceRemoveEnabled = IsTriggerEnabled(supplyPointDeviceSettings, item.CompanyId, service, MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceRemove);
            var trnDeviceRemoveEnabled = IsTriggerEnabled(supplyPointDeviceSettings, item.CompanyId, service, MdmEventTriggerAction.TrnMasterfilesDeviceRemove);
            var dailyCommunicationEnabled = IsTriggerEnabled(supplyPointDeviceSettings, item.CompanyId, service, MdmEventTriggerAction.DailyDeviceCommunication);
            var alarmDeviceInstallationEnabled = IsTriggerEnabled(supplyPointDeviceSettings, item.CompanyId, service, MdmEventTriggerAction.AlarmDeviceInstallation);
            var alarmDeviceRemovalEnabled = IsTriggerEnabled(supplyPointDeviceSettings, item.CompanyId, service, MdmEventTriggerAction.AlarmDeviceRemoval);

            changedItems.Add(item);

            List<EventTriggerForCreationV1> tmpTriggerItems = new();
            List<EventTriggerForCreationV1> tmpAlarmTriggerItems = new();
            if (IsRemovalDateChanged(item))
            {
                if (IsFirstRemoval(item))
                {
                    AddTriggersForChangedItem(sendablesCategories, enelSupplyPointDeviceRemoveEnabled, trnDeviceRemoveEnabled, dailyCommunicationEnabled, MdmEventTriggerType.DeviceRemoval, MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceRemove, MdmEventTriggerAction.TrnMasterfilesDeviceRemove, item, tmpTriggerItems);

                    AddTriggersForAlarmIfNecessary(alarmDeviceRemovalEnabled, MdmEventTriggerType.DeviceRemoval, MdmEventTriggerAction.AlarmDeviceRemoval, item, tmpAlarmTriggerItems);
                }
                else if (HasBeenRemoved(item))
                {
                    // update of DMOF
                    AddTriggersForChangedItem(sendablesCategories, enelSupplyPointDeviceUpdateEnabled, trnDeviceUpdateEnabled, dailyCommunicationEnabled, MdmEventTriggerType.DeviceRemoval, MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceUpdate, MdmEventTriggerAction.TrnMasterfilesDeviceUpdate, item, tmpTriggerItems);

                    AddTriggersForAlarmIfNecessary(alarmDeviceRemovalEnabled, MdmEventTriggerType.DeviceRemoval, MdmEventTriggerAction.AlarmDeviceRemoval, item, tmpAlarmTriggerItems);
                }
                else if (HasBeenReinstalled(item))
                {
                    AddTriggersForChangedItem(sendablesCategories, enelSupplyPointDeviceUpdateEnabled, trnDeviceUpdateEnabled, dailyCommunicationEnabled, MdmEventTriggerType.DeviceInstallation, MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceUpdate, MdmEventTriggerAction.TrnMasterfilesDeviceUpdate, item, tmpTriggerItems);

                    AddTriggersForAlarmIfNecessary(alarmDeviceInstallationEnabled, MdmEventTriggerType.DeviceInstallation, MdmEventTriggerAction.AlarmDeviceInstallation, item, tmpAlarmTriggerItems);
                }
            }
            else if (IsInstallationDateChanged(item))
            {
                AddTriggersForChangedItem(sendablesCategories, enelSupplyPointDeviceUpdateEnabled, trnDeviceUpdateEnabled, dailyCommunicationEnabled, MdmEventTriggerType.DeviceInstallation, MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceUpdate, MdmEventTriggerAction.TrnMasterfilesDeviceUpdate, item, tmpTriggerItems);

                AddTriggersForAlarmIfNecessary(alarmDeviceInstallationEnabled, MdmEventTriggerType.DeviceInstallation, MdmEventTriggerAction.AlarmDeviceInstallation, item, tmpAlarmTriggerItems);
            }
            else if (IsManagedByHes(item))
            {
                if (!IsActualHesProtocolCodeTypeOfEnel(item) && IsPhysicalDeliveryPointsCategoryToSend(item, sendablesCategories) && trnDeviceUpdateEnabled)
                {
                    tmpTriggerItems.Add(new EventTriggerForCreationV1()
                    {
                        Type = MdmEventTriggerType.DeviceConfiguration,
                        Action = MdmEventTriggerAction.TrnMasterfilesDeviceUpdate,
                    });
                }
            }

            if (tmpTriggerItems.Count > 0)
            {
                tmpTriggerItems.ForEach(e =>
                {
                    e.SourceId = item.Id;
                    e.AdditionalInfo = EventTriggerV1MappingHelper.BuildAdditionalInfo(e.Type, item, UnitOfWork.Context);
                });
                eventTriggerItems.AddRange(tmpTriggerItems);
            }

            if (tmpAlarmTriggerItems.Count > 0)
            {
                eventTriggerItems.AddRange(tmpAlarmTriggerItems);
            }
        }

        private void AddTriggersForAlarmIfNecessary(bool alarmTriggerEnabled, string triggerType, string triggerAction, InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1> item, List<EventTriggerForCreationV1> alarmTriggerItems)
        {
            if (alarmTriggerEnabled)
            {
                alarmTriggerItems.Add(new EventTriggerForCreationV1()
                {
                    SourceId = item.Id,
                    Type = triggerType,
                    Action = triggerAction,
                    AdditionalInfo = EventTriggerV1MappingHelper.BuildAdditionalInfo(triggerType, item, UnitOfWork.Context)
                });
            }
        }

        private void AddTriggersForChangedItem(List<MdmPhysicalDeliveryPointsCategory> sendablesCategories, bool enelTriggerEnabled, bool trnTriggerEnabled, bool dailyCommunicationEnabled, string triggerType, string enelAction, string trnAction, InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1> item, List<EventTriggerForCreationV1> tmpTriggerItems)
        {
            if (IsManagedByHes(item))
            {
                if (IsActualHesProtocolCodeTypeOfEnel(item))
                {
                    if (enelTriggerEnabled)
                    {
                        tmpTriggerItems.Add(new EventTriggerForCreationV1()
                        {
                            Type = triggerType,
                            Action = enelAction,
                        });
                    }
                }
                else if (IsPhysicalDeliveryPointsCategoryToSend(item, sendablesCategories))
                {
                    if (trnTriggerEnabled)
                    {
                        tmpTriggerItems.Add(new EventTriggerForCreationV1()
                        {
                            Type = triggerType,
                            Action = trnAction,
                        });
                    }
                }
            }

            if (dailyCommunicationEnabled)
            {
                tmpTriggerItems.Add(new EventTriggerForCreationV1()
                {
                    Type = triggerType,
                    Action = MdmEventTriggerAction.DailyDeviceCommunication,
                });
            }
        }

        private void AddTriggersForSubstitution(Dictionary<string, SupplyPointDeviceMasterfilesManagementSettingsV1> supplyPointDeviceSettings, List<MdmPhysicalDeliveryPointsCategory> sendablesCategories, List<EventTriggerForCreationV1> eventTriggerItems, InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1> substitutedItem, InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1> installationItem)
        {
            if (!supplyPointDeviceSettings.ContainsKey(installationItem.CompanyId))
                return;

            var service = (installationItem.ActualFields?.ServiceKind ?? installationItem.StoredFields?.ServiceKind) ?? MdmServiceKind.Undefined;
            var dailyCommunicationEnabled = IsTriggerEnabled(supplyPointDeviceSettings, installationItem.CompanyId, service, MdmEventTriggerAction.DailyDeviceCommunication);
            var enelSubstitutionEnabled = IsTriggerEnabled(supplyPointDeviceSettings, installationItem.CompanyId, service, MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceSubstitute);
            var trnSubstitutionEnabled = IsTriggerEnabled(supplyPointDeviceSettings, installationItem.CompanyId, service, MdmEventTriggerAction.TrnMasterfilesDeviceSubstitute);
            var alarmDeviceInstallationEnabled = IsTriggerEnabled(supplyPointDeviceSettings, installationItem.CompanyId, service, MdmEventTriggerAction.AlarmDeviceInstallation);
            var alarmDeviceRemovalEnabled = IsTriggerEnabled(supplyPointDeviceSettings, installationItem.CompanyId, service, MdmEventTriggerAction.AlarmDeviceRemoval);

            if (dailyCommunicationEnabled)
            {
                eventTriggerItems.Add(new EventTriggerForCreationV1()
                {
                    SourceId = installationItem.Id,
                    Type = MdmEventTriggerType.DeviceSubstitution,
                    Action = MdmEventTriggerAction.DailyDeviceCommunication,
                    AdditionalInfo = EventTriggerV1MappingHelper.BuildAdditionalInfo(MdmEventTriggerType.DeviceSubstitution, installationItem, UnitOfWork.Context, substitutedItem)
                });
            }

            if (IsManagedByHes(installationItem))
            {
                if (IsActualHesProtocolCodeTypeOfEnel(installationItem))
                {
                    if (enelSubstitutionEnabled)
                    {
                        eventTriggerItems.Add(new EventTriggerForCreationV1()
                        {
                            SourceId = installationItem.Id,
                            Type = MdmEventTriggerType.DeviceSubstitution,
                            Action = MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceSubstitute,
                            AdditionalInfo = EventTriggerV1MappingHelper.BuildAdditionalInfo(MdmEventTriggerType.DeviceSubstitution, installationItem, UnitOfWork.Context, substitutedItem)
                        });
                    }
                }
                else if (IsPhysicalDeliveryPointsCategoryToSend(installationItem, sendablesCategories))
                {
                    if (trnSubstitutionEnabled)
                    {
                        eventTriggerItems.Add(new EventTriggerForCreationV1()
                        {
                            SourceId = installationItem.Id,
                            Type = MdmEventTriggerType.DeviceSubstitution,
                            Action = MdmEventTriggerAction.TrnMasterfilesDeviceSubstitute,
                            AdditionalInfo = EventTriggerV1MappingHelper.BuildAdditionalInfo(MdmEventTriggerType.DeviceSubstitution, installationItem, UnitOfWork.Context, substitutedItem)
                        });
                    }
                }
            }

            if (alarmDeviceInstallationEnabled)
            {
                eventTriggerItems.Add(new EventTriggerForCreationV1()
                {
                    SourceId = installationItem.Id,
                    Type = MdmEventTriggerType.DeviceInstallation,
                    Action = MdmEventTriggerAction.AlarmDeviceInstallation,
                    AdditionalInfo = EventTriggerV1MappingHelper.BuildAdditionalInfo(MdmEventTriggerType.DeviceInstallation, installationItem, UnitOfWork.Context)
                });
            }
            if (alarmDeviceRemovalEnabled)
            {
                eventTriggerItems.Add(new EventTriggerForCreationV1()
                {
                    SourceId = substitutedItem.Id,
                    Type = MdmEventTriggerType.DeviceRemoval,
                    Action = MdmEventTriggerAction.AlarmDeviceRemoval,
                    AdditionalInfo = EventTriggerV1MappingHelper.BuildAdditionalInfo(MdmEventTriggerType.DeviceRemoval, substitutedItem, UnitOfWork.Context)
                });
            }
        }

        private void AddTriggersForInstallation(Dictionary<string, SupplyPointDeviceMasterfilesManagementSettingsV1> supplyPointDeviceSettings, List<MdmPhysicalDeliveryPointsCategory> sendablesCategories, List<EventTriggerForCreationV1> eventTriggerItems, InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1> item)
        {
            if (!supplyPointDeviceSettings.ContainsKey(item.CompanyId))
                return;

            var service = (item.ActualFields?.ServiceKind ?? item.StoredFields?.ServiceKind) ?? MdmServiceKind.Undefined;
            var dailyCommunicationEnabled = IsTriggerEnabled(supplyPointDeviceSettings, item.CompanyId, service, MdmEventTriggerAction.DailyDeviceCommunication);
            var enelInstallationEnabled = IsTriggerEnabled(supplyPointDeviceSettings, item.CompanyId, service, MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceInstallation);
            var trnInstallationEnabled = IsTriggerEnabled(supplyPointDeviceSettings, item.CompanyId, service, MdmEventTriggerAction.TrnMasterfilesDeviceInstallation);
            var alarmDeviceInstallationEnabled = IsTriggerEnabled(supplyPointDeviceSettings, item.CompanyId, service, MdmEventTriggerAction.AlarmDeviceInstallation);

            if (dailyCommunicationEnabled)
            {
                eventTriggerItems.Add(new EventTriggerForCreationV1()
                {
                    SourceId = item.Id,
                    Type = MdmEventTriggerType.DeviceInstallation,
                    Action = MdmEventTriggerAction.DailyDeviceCommunication,
                    AdditionalInfo = EventTriggerV1MappingHelper.BuildAdditionalInfo(MdmEventTriggerType.DeviceInstallation, item, UnitOfWork.Context)
                });
            }

            if (IsManagedByHes(item))
            {
                if (IsActualHesProtocolCodeTypeOfEnel(item))
                {
                    if (enelInstallationEnabled)
                    {
                        eventTriggerItems.Add(new EventTriggerForCreationV1()
                        {
                            SourceId = item.Id,
                            Type = MdmEventTriggerType.DeviceInstallation,
                            Action = MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceInstallation,
                            AdditionalInfo = EventTriggerV1MappingHelper.BuildAdditionalInfo(MdmEventTriggerType.DeviceInstallation, item, UnitOfWork.Context)
                        });
                    }
                }
                else if (IsPhysicalDeliveryPointsCategoryToSend(item, sendablesCategories))
                {
                    if (trnInstallationEnabled)
                    {
                        eventTriggerItems.Add(new EventTriggerForCreationV1()
                        {
                            SourceId = item.Id,
                            Type = MdmEventTriggerType.DeviceInstallation,
                            Action = MdmEventTriggerAction.TrnMasterfilesDeviceInstallation,
                            AdditionalInfo = EventTriggerV1MappingHelper.BuildAdditionalInfo(MdmEventTriggerType.DeviceInstallation, item, UnitOfWork.Context)
                        });
                    }
                }
            }

            if (alarmDeviceInstallationEnabled)
            {
                eventTriggerItems.Add(new EventTriggerForCreationV1()
                {
                    SourceId = item.Id,
                    Type = MdmEventTriggerType.DeviceInstallation,
                    Action = MdmEventTriggerAction.AlarmDeviceInstallation,
                    AdditionalInfo = EventTriggerV1MappingHelper.BuildAdditionalInfo(MdmEventTriggerType.DeviceInstallation, item, UnitOfWork.Context)
                });
            }
        }

        private bool IsTriggerEnabled(Dictionary<string, SupplyPointDeviceMasterfilesManagementSettingsV1> supplyPointSettings, string companyId, MdmServiceKind service, string triggerAction)
        {
            if (!supplyPointSettings.ContainsKey(companyId))
                return false;

            var companySettings = supplyPointSettings[companyId];
            if (!companySettings.IsEnabled)
                return false;

            bool triggerEnabled;
            switch (service)
            {
                case MdmServiceKind.Electric:
                    triggerEnabled = companySettings.IsElectricServiceEnabled && companySettings.ElectricServiceEnabledTriggers.Contains(triggerAction);
                    break;
                case MdmServiceKind.Gas:
                    triggerEnabled = companySettings.IsGasServiceEnabled && companySettings.GasServiceEnabledTriggers.Contains(triggerAction);
                    break;
                case MdmServiceKind.Water:
                    triggerEnabled = companySettings.IsWaterServiceEnabled && companySettings.WaterServiceEnabledTriggers.Contains(triggerAction);
                    break;
                default:
                    triggerEnabled = false;
                    break;
            }

            return triggerEnabled;
        }

        private bool IsPhysicalDeliveryPointsCategoryToSend(InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1> item, List<MdmPhysicalDeliveryPointsCategory> sendablesItems)
        {
            if (!item.ActualFields.PhysicalDeliveryPointsCategory.HasValue)
                return true;

            return sendablesItems.Contains(item.ActualFields.PhysicalDeliveryPointsCategory.Value);
        }

        private bool IsManagedByHes(InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1> item)
        {
            var isManagedByHes = 
                !item.ActualFields.HesProtocolCode.IsNullOrWhiteSpace() && 
                (IsActualHesProtocolCodeTypeOfEnel(item) || !item.ActualFields.RemoteReadingId.IsNullOrWhiteSpace());
            return isManagedByHes;
        }

        private bool IsActualHesProtocolCodeTypeOfEnel(InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1> item)
        {
            var actualHesProtocolCodeIsEnel = !item.ActualFields.HesProtocolCode.IsNullOrWhiteSpace() &&
                                item.ActualFields.HesProtocolCode.StartsWith(MdmConstants.EnelHesProtocolCodePrefix);
            return actualHesProtocolCodeIsEnel;
        }

        private bool HasBeenRemoved(InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1> item)
        {
            DateTime? maxDate = DateTime.MaxValue;
            var currentlyInstalledDate = maxDate.TryPackDate("yyyyMMdd");
            var actualRemDate = item.ActualFields.RemovalDate.TryPackDate("yyyyMMdd");
            var storedRemDate = item.StoredFields.RemovalDate.TryPackDate("yyyyMMdd");

            var hasBeenRemoved =
                (actualRemDate != storedRemDate) &&
                (actualRemDate != currentlyInstalledDate);

            return hasBeenRemoved;
        }

        private bool HasBeenReinstalled(InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1> item)
        {
            DateTime? maxDate = DateTime.MaxValue;
            var currentlyInstalledDate = maxDate.TryPackDate("yyyyMMdd");
            var actualRemDate = item.ActualFields.RemovalDate.TryPackDate("yyyyMMdd");
            var storedRemDate = item.StoredFields.RemovalDate.TryPackDate("yyyyMMdd");

            var hasBeenReinstalled =
                (actualRemDate != storedRemDate) &&
                (storedRemDate != currentlyInstalledDate) &&
                (actualRemDate == currentlyInstalledDate);

            return hasBeenReinstalled;
        }

        private bool IsInstallationDateChanged(InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1> item)
        {
            var actualInsDate = item.ActualFields.InstallationDate.TryPackDate("yyyyMMdd");
            var storedInsDate = item.StoredFields.InstallationDate.TryPackDate("yyyyMMdd");

            var isChanged = actualInsDate != storedInsDate;
            return isChanged;
        }

        private bool IsRemovalDateChanged(InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1> item)
        {
            var actualRemDate = item.ActualFields.RemovalDate.TryPackDate("yyyyMMdd");
            var storedRemDate = item.StoredFields.RemovalDate.TryPackDate("yyyyMMdd");

            var isChanged = actualRemDate != storedRemDate;
            return isChanged;
        }

        private bool IsFirstRemoval(InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1> item)
        {
            DateTime? maxDate = DateTime.MaxValue;
            var currentlyInstalledDate = maxDate.TryPackDate("yyyyMMdd");
            var actualRemDate = item.ActualFields.RemovalDate.TryPackDate("yyyyMMdd");
            var storedRemDate = item.StoredFields.RemovalDate.TryPackDate("yyyyMMdd");

            var isFirstRemoval =
                (actualRemDate != storedRemDate) &&
                (storedRemDate == currentlyInstalledDate) &&
                (actualRemDate != currentlyInstalledDate);

            return isFirstRemoval;
        }
    }
}
