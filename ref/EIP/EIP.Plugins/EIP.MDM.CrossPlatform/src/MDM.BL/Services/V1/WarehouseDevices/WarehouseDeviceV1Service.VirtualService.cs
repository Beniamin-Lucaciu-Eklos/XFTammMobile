using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CoreTablesExtension;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTrigger;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WarehouseDevices
{
    public partial class WarehouseDeviceV1Service
    {
        public async Task SynchronizeFromMasterTableToTammExtendedTableAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"WarehouseDeviceV1Service::SynchronizeFromMasterTableToTammExtendedTable: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

            var companies = UnitOfWork.Framework.SearchCompanies(false, null, null);
            var managedMasterfiles = UnitOfWork.Masterfiles.GetManagedMasterfileDeviceOfAllCompanies(UnitOfWork.Context, companies, (companyId, searchParams) => UnitOfWork.Framework.SearchForCompanySwSettingBaseInfo(companyId, searchParams));

            Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
            {
                var itemsCount = _repoWarehouseDevices.CreateMissingRowsFromMasterTableToTammExtendedTable(maxItemsPerIteration, managedMasterfiles);

                return Task.FromResult(itemsCount);
            };

            await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, cancellationToken)
                    .ConfigureAwait(false);

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
        }

        public async Task CheckDataChangeForTriggerCreationAsync(int maxItemsPerIteration, int maxIterations, int updateTresholdInHours, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"WarehouseDeviceV1Service::{nameof(CheckDataChangeForTriggerCreationAsync)}: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

            var companies = UnitOfWork.Framework.SearchCompanies(false, null, null);
            var masterfileSettings = UnitOfWork.Masterfiles.GetMasterFileTriggerSettingsForCompanies(UnitOfWork.Context, companies, (companyId, searchParams) => UnitOfWork.Framework.SearchForCompanySwSettingBaseInfo(companyId, searchParams));
            var deviceTriggerSettings = masterfileSettings.Item2;

            var managedMasterfileServices = UnitOfWork.Masterfiles.GetManagedMasterfileDeviceOfAllCompanies(UnitOfWork.Context, deviceTriggerSettings);

            Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
            {
                long marker = GetNewNumericProcessingMarker();
                var markedData = _repoWarehouseDevices.MarkNewItems(marker, maxItemsPerIteration, updateTresholdInHours, managedMasterfileServices);

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Marked for processing with tag \"{marker}\" {markedData?.MarkedCount} elements. Elements to be processed: {markedData?.Items?.Count()}"));

                if (!markedData.Items.IsNullOrEmpty())
                {
                    List<InternalCoreTablesExtension<InternalWarehouseDeviceForTammSynchronizationV1>> changedItems = new();
                    List<InternalCoreTablesExtension<InternalWarehouseDeviceForTammSynchronizationV1>> deletedItems = new();
                    List<EventTriggerForCreationV1> eventTriggerItems = new();

                    var markedItems = markedData.Items.ToList();

                    foreach (var item in markedItems)
                    {
                        List<EventTriggerForCreationV1> tmpTriggerItems = new();

                        if (item.IsNewRow() || item.HasChanged())
                        {
                            changedItems.Add(item);
                        }
                        else if (item.IsDeletedRow())
                        {
                            deletedItems.Add(item);
                        }

                        if (item.IsNewRow())
                        {
                            AddTriggersForNewItemIfNecessary(item, tmpTriggerItems, deviceTriggerSettings);
                        }
                        else if (item.IsDeletedRow())
                        {
                            AddTriggersForDeletedItemIfNecessary(item, tmpTriggerItems, deviceTriggerSettings);
                        }
                        else if (item.HasChanged())
                        {
                            AddTriggersForUpdatedItemIfNecessary(item, tmpTriggerItems, deviceTriggerSettings);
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
                    }

                    _repoEventTrigger.CreateForDataSet(eventTriggerItems);

                    _repoWarehouseDevices.UpdateForDataChange(changedItems);

                    _repoWarehouseDevices.Delete(deletedItems, marker);

                    _repoWarehouseDevices.Unmark(marker);
                }

                return Task.FromResult(markedData?.MarkedCount ?? 0);
            };

            try
            {
                await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, cancellationToken)
                        .ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, "Error while creating triggers for warehouse devices data change");

                UnitOfWork.ThrowIfNotConnected();
            }

            try
            {
                long cleanupTag = GetCleanupNumericProcessingMarker();
                _repoWarehouseDevices.UnmarkForCleanup(cleanupTag);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, "Error on tag cleanup for warehouse devices data change");
                throw;
            }

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
        }

        private void AddTriggersForNewItemIfNecessary(InternalCoreTablesExtension<InternalWarehouseDeviceForTammSynchronizationV1> item, List<EventTriggerForCreationV1> tmpTriggerItems, Dictionary<string, DeviceMasterfilesManagementSettingsV1> deviceTriggerSettings)
        {
            try
            {
                if (!deviceTriggerSettings.ContainsKey(item.CompanyId))
                    return;

                var service = (item.ActualFields?.Service ?? item.StoredFields?.Service) ?? MdmServiceKind.Undefined;
                var configureEnabled = IsTriggerEnabled(deviceTriggerSettings, item.CompanyId, service, MdmEventTriggerAction.HesConfiguration);
                var createEnelEnabled = IsTriggerEnabled(deviceTriggerSettings, item.CompanyId, service, MdmEventTriggerAction.EnelMasterfileDeviceCreate);
                var createTrnEnabled = IsTriggerEnabled(deviceTriggerSettings, item.CompanyId, service, MdmEventTriggerAction.TrnMasterfilesDeviceCreate);

                if (configureEnabled)
                {
                    tmpTriggerItems.Add(new EventTriggerForCreationV1()
                    {
                        Type = MdmEventTriggerType.DeviceConfiguration,
                        Action = MdmEventTriggerAction.HesConfiguration,
                    });
                }

                if (IsManagedByHes(item))
                {
                    if (IsActualHesProtocolCodeTypeOfEnel(item))
                    {
                        if (createEnelEnabled)
                        {
                            tmpTriggerItems.Add(new EventTriggerForCreationV1()
                            {
                                Type = MdmEventTriggerType.DeviceConfiguration,
                                Action = MdmEventTriggerAction.EnelMasterfileDeviceCreate,
                            });
                        }
                    }
                    else
                    {
                        if (createTrnEnabled)
                        {
                            tmpTriggerItems.Add(new EventTriggerForCreationV1()
                            {
                                Type = MdmEventTriggerType.DeviceConfiguration,
                                Action = MdmEventTriggerAction.TrnMasterfilesDeviceCreate,
                            });
                        }
                    }
                }
            } catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Cannot add device triggers for new item with Id {item.Id}");
                throw ex;
            }
        }

        private void AddTriggersForDeletedItemIfNecessary(InternalCoreTablesExtension<InternalWarehouseDeviceForTammSynchronizationV1> item, List<EventTriggerForCreationV1> tmpTriggerItems, Dictionary<string, DeviceMasterfilesManagementSettingsV1> deviceTriggerSettings)
        {
            try
            {
                if (!deviceTriggerSettings.ContainsKey(item.CompanyId))
                    return;

                var service = item.StoredFields?.Service ?? MdmServiceKind.Undefined;
                var deleteEnabled = IsTriggerEnabled(deviceTriggerSettings, item.CompanyId, service, MdmEventTriggerAction.EnelMasterfileDeviceDelete);

                if (IsStoredHesProtocolCodeTypeOfEnel(item))
                {
                    if (deleteEnabled)
                    {
                        tmpTriggerItems.Add(new EventTriggerForCreationV1()
                        {
                            Type = MdmEventTriggerType.DeviceConfiguration,
                            Action = MdmEventTriggerAction.EnelMasterfileDeviceDelete,
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Cannot add device triggers for deleted item with Id {item.Id}");
                throw ex;
            }
        }

        private void AddTriggersForUpdatedItemIfNecessary(InternalCoreTablesExtension<InternalWarehouseDeviceForTammSynchronizationV1> item, List<EventTriggerForCreationV1> tmpTriggerItems, Dictionary<string, DeviceMasterfilesManagementSettingsV1> deviceTriggerSettings)
        {
            try
            {
                if (!deviceTriggerSettings.ContainsKey(item.CompanyId))
                    return;

                var service = (item.ActualFields?.Service ?? item.StoredFields?.Service) ?? MdmServiceKind.Undefined;
                var configureEnabled = IsTriggerEnabled(deviceTriggerSettings, item.CompanyId, service, MdmEventTriggerAction.HesConfiguration);
                var updateEnelEnabled = IsTriggerEnabled(deviceTriggerSettings, item.CompanyId, service, MdmEventTriggerAction.EnelMasterfileDeviceUpdate);
                var createEnelEnabled = IsTriggerEnabled(deviceTriggerSettings, item.CompanyId, service, MdmEventTriggerAction.EnelMasterfileDeviceCreate);
                var updateTrnEnabled = IsTriggerEnabled(deviceTriggerSettings, item.CompanyId, service, MdmEventTriggerAction.TrnMasterfilesDeviceUpdate);
                var createTrnEnabled = IsTriggerEnabled(deviceTriggerSettings, item.CompanyId, service, MdmEventTriggerAction.TrnMasterfilesDeviceCreate);

                if (IsHesProtocolCodeChanged(item))
                {
                    if (configureEnabled)
                    {
                        tmpTriggerItems.Add(new EventTriggerForCreationV1()
                        {
                            Type = MdmEventTriggerType.DeviceConfiguration,
                            Action = MdmEventTriggerAction.HesConfiguration,
                        });
                    }
                }

                if (IsManagedByHes(item))
                {
                    if (IsActualHesProtocolCodeTypeOfEnel(item))
                    {
                        if (IsStoredHesProtocolCodeTypeOfEnel(item))
                        {
                            if (updateEnelEnabled)
                            {
                                tmpTriggerItems.Add(new EventTriggerForCreationV1()
                                {
                                    Type = MdmEventTriggerType.DeviceConfiguration,
                                    Action = MdmEventTriggerAction.EnelMasterfileDeviceUpdate,
                                });
                            }
                        }
                        else
                        {
                            if (createEnelEnabled)
                            {
                                tmpTriggerItems.Add(new EventTriggerForCreationV1()
                                {
                                    Type = MdmEventTriggerType.DeviceConfiguration,
                                    Action = MdmEventTriggerAction.EnelMasterfileDeviceCreate,
                                });
                            }
                        }
                    }
                    else
                    {
                        if (IsStoredHesProtocolCodeTypeOfEnel(item))
                        {
                            if (createTrnEnabled)
                            {
                                tmpTriggerItems.Add(new EventTriggerForCreationV1()
                                {
                                    Type = MdmEventTriggerType.DeviceConfiguration,
                                    Action = MdmEventTriggerAction.TrnMasterfilesDeviceCreate,
                                });
                            }
                        }
                        else
                        {
                            if (updateTrnEnabled)
                            {
                                tmpTriggerItems.Add(new EventTriggerForCreationV1()
                                {
                                    Type = MdmEventTriggerType.DeviceConfiguration,
                                    Action = MdmEventTriggerAction.TrnMasterfilesDeviceUpdate,
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Cannot add device triggers for updated item with Id {item.Id}");
                throw ex;
            }
        }

        private bool IsTriggerEnabled(Dictionary<string, DeviceMasterfilesManagementSettingsV1> deviceTriggerSettings, string companyId, MdmServiceKind service, string triggerAction)
        {
            if (!deviceTriggerSettings.ContainsKey(companyId))
                return false;

            var companySettings = deviceTriggerSettings[companyId];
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

        private bool IsManagedByHes(InternalCoreTablesExtension<InternalWarehouseDeviceForTammSynchronizationV1> item)
        {
            var isManagedByHes =
                !item.ActualFields.HesProtocolCode.IsNullOrWhiteSpace() &&
                (IsActualHesProtocolCodeTypeOfEnel(item) || !item.ActualFields.RemoteReadingId.IsNullOrWhiteSpace());
            return isManagedByHes;
        }

        private bool IsActualHesProtocolCodeTypeOfEnel(InternalCoreTablesExtension<InternalWarehouseDeviceForTammSynchronizationV1> item)
        {
            var actualHesProtocolCodeIsEnel = !item.ActualFields.HesProtocolCode.IsNullOrWhiteSpace() &&
                                item.ActualFields.HesProtocolCode.StartsWith(MdmConstants.EnelHesProtocolCodePrefix);
            return actualHesProtocolCodeIsEnel;
        }

        private bool IsStoredHesProtocolCodeTypeOfEnel(InternalCoreTablesExtension<InternalWarehouseDeviceForTammSynchronizationV1> item)
        {
            var storedHesProtocolCodeIsEnel = !item.StoredFields.HesProtocolCode.IsNullOrWhiteSpace() &&
                                item.StoredFields.HesProtocolCode.StartsWith(MdmConstants.EnelHesProtocolCodePrefix);
            return storedHesProtocolCodeIsEnel;
        }

        private bool IsRemoteReadingIdChanged(InternalCoreTablesExtension<InternalWarehouseDeviceForTammSynchronizationV1> item)
        {
            if (item.ActualFields.RemoteReadingId.IsNullOrWhiteSpace() && item.StoredFields.RemoteReadingId.IsNullOrWhiteSpace())
                return false;

            var remoteReadingIdIsChanged = !item.ActualFields.RemoteReadingId.Equals(item.StoredFields?.RemoteReadingId);
            return remoteReadingIdIsChanged;
        }

        private bool IsHesProtocolCodeChanged(InternalCoreTablesExtension<InternalWarehouseDeviceForTammSynchronizationV1> item)
        {
            if (item.ActualFields.HesProtocolCode.IsNullOrWhiteSpace() && item.StoredFields.HesProtocolCode.IsNullOrWhiteSpace())
                return false;

            var hesProtocolCodeIsChanged = !item.ActualFields.HesProtocolCode.Equals(item.StoredFields?.HesProtocolCode);
            return hesProtocolCodeIsChanged;
        }

        private bool IsDisableClockSynchronizationChanged(InternalCoreTablesExtension<InternalWarehouseDeviceForTammSynchronizationV1> item)
        {
            if (item.ActualFields.DisableClockSynchronization.IsNullOrWhiteSpace() && item.StoredFields.DisableClockSynchronization.IsNullOrWhiteSpace())
                return false;

            var disabledClockIsChanged = !item.ActualFields.DisableClockSynchronization.Equals(item.StoredFields?.DisableClockSynchronization);
            return disabledClockIsChanged;
        }

        private bool IsSerialNumberChanged(InternalCoreTablesExtension<InternalWarehouseDeviceForTammSynchronizationV1> item)
        {
            if (item.ActualFields.SerialNumber.IsNullOrWhiteSpace() && item.StoredFields.SerialNumber.IsNullOrWhiteSpace())
                return false;

            var serialNumberIsChanged = !item.ActualFields.SerialNumber.Equals(item.StoredFields?.SerialNumber);
            return serialNumberIsChanged;
        }

        public async Task ElaborateTriggerHesConfigurationAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"WarehouseDeviceV1Service::{nameof(ElaborateTriggerHesConfigurationAsync)}: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

            Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
            {
                long marker = GetNewNumericProcessingMarker();
                var markedItems = _repoEventTrigger.MarkNewItems(marker, new List<string>() { MdmEventTriggerAction.HesConfiguration }, null, maxItemsPerIteration);

                var hesPlugins = _repoHesPlugins.Search(new InternalHesPluginV1Filters());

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

                            var companyId = EventTriggerV1MappingHelper.GetCompanyId(item, UnitOfWork.Context);

                            var additionalInfo = item.AdditionalInfo.TryDeserializeJson<InternalDeviceConfigurationTriggerInfo>(UnitOfWork.Context);
                            var hesProtocolCode = additionalInfo.HesProtocolCode;
                            string deviceId = additionalInfo.WarehouseDeviceId;

                            InternalHesPluginV1 hesPlugin = GetHesPlugin(companyId, hesProtocolCode);
                            if (hesPlugin == null)
                            {
                                var internalCompanyId = CompanyV1MappingHelper.MapToInternalId(companyId, UnitOfWork.Context);
                                var msg = $"No Hes plugins for IDN {internalCompanyId} with protocol code {hesProtocolCode}";
                                UnitOfWork.Logger.WriteError(msg);
                                _repoEventTrigger.ChangeStatus(item.Id, MdmEventTriggerStatus.Error, msg);
                                continue;
                            }

                            var hesPluginDevice = new InternalHesPluginDeviceV1()
                            {
                                DeviceId = deviceId,
                                HesPluginId = hesPlugin.Id
                            };

                            _repoHesPlugins.DeleteHesPluginForDevice(deviceId);
                            _repoHesPlugins.CreateHesPluginDevice(hesPluginDevice);

                            _repoWarehouseDevices.UpdateHesPluginDeviceComputationDay(deviceId, DateTime.Today);

                            _repoEventTrigger.ChangeStatus(item.Id, MdmEventTriggerStatus.Completed, null);
                        }
                        catch (Exception ex)
                        {
                            UnitOfWork.Logger.WriteError(ex);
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

        private InternalHesPluginV1 GetHesPlugin(string companyId, string hesProtocolCode)
        {
            InternalHesPluginV1 plugin = null;

            if (!hesProtocolCode.IsNullOrEmpty())
            {
                InternalHesPluginV1Filters filters = new InternalHesPluginV1Filters()
                {
                    CompanyId = new TrnStringArrayFilter(companyId)
                };

                if (hesProtocolCode.StartsWith(MdmConstants.EnelHesProtocolCodePrefix))
                {
                    filters.Kind = new TrnEnumArrayFilter<MdmHesPluginKind>(MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM);
                }
                else
                {
                    filters.Kind = new TrnEnumArrayFilter<MdmHesPluginKind>(MdmHesPluginKind.Terranova);
                }

                plugin = _repoHesPlugins.Search(filters).FirstOrDefault();
            }

            return plugin;
        }
    }
}