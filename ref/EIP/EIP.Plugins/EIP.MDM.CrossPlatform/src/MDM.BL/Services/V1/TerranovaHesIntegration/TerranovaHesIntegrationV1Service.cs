using DBEnum;
using System;
using System.Collections.Generic;
using System.ServiceModel;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Defaults;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanySettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TerranovaHesIntegration;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTrigger;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.TerranovaHesIntegration
{
    public partial class TerranovaHesIntegrationV1Service : MdmV1Service<IMdmUnitOfWork>, ITerranovaHesIntegrationV1Service
    {
        private readonly IEventTriggerRepository _repoEventTrigger;
        private readonly ICompanySettingV1Repository _repoCompanySettings;
        private readonly IHesPluginV1Repository _repoHesPlugins;
        private readonly ICompanyV1Repository _repoCompanies;
        private readonly IHesFactoryV1 _hesFactory;
        private Dictionary<string, CompanyV1> _companiesDict;

        public TerranovaHesIntegrationV1Service(IEventTriggerRepository repoEventTrigger, ICompanySettingV1Repository repoCompanySettings, IHesPluginV1Repository repoPlugins, ICompanyV1Repository repoCompanies, IHesFactoryV1 hesFactory)
        {
            _repoEventTrigger = repoEventTrigger;
            _repoCompanySettings = repoCompanySettings;
            _repoHesPlugins = repoPlugins;
            _repoCompanies = repoCompanies;
            _hesFactory = hesFactory;
            _companiesDict = null;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoEventTrigger.UnitOfWork = UnitOfWork;
        }

        private MdmHesMasterfilesTriggerAlignmentMode GetValueOrDefault(MdmHesMasterfilesTriggerAlignmentMode? alignmentMode)
        {
            return alignmentMode ?? MdmHesMasterfilesTriggerAlignmentMode.Skip;
        }

        public async Task ElaborateTriggerMasterfilesCreateAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"TerranovaHesIntegrationV1Service::{nameof(ElaborateTriggerMasterfilesCreateAsync)}: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

            Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
            {
                long marker = GetNewNumericProcessingMarker();
                var propedeuticTriggerAction = EventTriggerV1Service.GetPropedeuticTrigger(MdmEventTriggerAction.TrnMasterfilesDeviceCreate);
                var markedItems = _repoEventTrigger.MarkNewItems(marker, new List<string>() { MdmEventTriggerAction.TrnMasterfilesDeviceCreate }, propedeuticTriggerAction, maxItemsPerIteration);

                if (markedItems.Count > 0)
                {
                    _companiesDict = UpdateCompaniesDictionaryIfNecessary(markedItems);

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
                            var company = _companiesDict[companyId];

                            var deviceInfo = MapHesDeviceMainInfoV1(item, company, true);
                            var warehouseDeviceId = GetWarehouseDeviceId(item);
                            var plugin = _repoHesPlugins.Load(warehouseDeviceId, null);

                            if (plugin == null)
                                throw new Exception($"Missing plugin for device Id {warehouseDeviceId} of company {company.InternalId}");

                            MdmHesMasterfilesTriggerAlignmentMode triggerAlign = GetValueOrDefault(plugin.MasterfilesTriggerAlignmentMode);

                            if (triggerAlign == MdmHesMasterfilesTriggerAlignmentMode.Skip)
                            {
                                UnitOfWork.Logger.WriteWarning($@"MasterfilesTriggerAlignmentMode is null or Skip for trigger id: {item.Id}, action: {item.Action}, type: {item.Type}, sourceId: {item.SourceId}");
                                continue;
                            }

                            if (triggerAlign == MdmHesMasterfilesTriggerAlignmentMode.Delete)
                            {
                                _repoEventTrigger.ChangeStatus(item.Id, MdmEventTriggerStatus.Skipped, null);
                                continue;
                            }

                            var creationOutcome = CreateDeviceOnHes(plugin, deviceInfo);
                            var triggerStatus = creationOutcome.Result ? MdmEventTriggerStatus.Completed : MdmEventTriggerStatus.Error;
                            _repoEventTrigger.ChangeStatus(item.Id, triggerStatus, creationOutcome.FailureInfo?.SerializeAsJson(UnitOfWork.Context));

                        }
                        catch (Exception ex)
                        {
                            UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage($"Error executing trigger for masterfile create. Id: {item.Id}"));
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

        public async Task ElaborateTriggerMasterfilesUpdateAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"TerranovaHesIntegrationV1Service::{nameof(ElaborateTriggerMasterfilesUpdateAsync)}: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

            Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
            {
                long marker = GetNewNumericProcessingMarker();
                var propedeuticTrigger = MdmEventTriggerAction.HesConfiguration;

                var triggerActions = new List<string>() {
                    MdmEventTriggerAction.TrnMasterfilesDeviceInstallation,
                    MdmEventTriggerAction.TrnMasterfilesDeviceUpdate,
                    MdmEventTriggerAction.TrnMasterfilesDeviceRemove,
                };

                var markedItems = _repoEventTrigger.MarkNewItems(marker, triggerActions, propedeuticTrigger, maxItemsPerIteration);

                if (markedItems.Count > 0)
                {
                    _companiesDict = UpdateCompaniesDictionaryIfNecessary(markedItems);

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
                            var company = _companiesDict[companyId];

                            var deviceInfo = MapHesDeviceUpdateInfoV1(item, company, false);
                            var warehouseDeviceId = GetWarehouseDeviceId(item);
                            var plugin = _repoHesPlugins.Load(warehouseDeviceId, null);

                            MdmHesMasterfilesTriggerAlignmentMode triggerAlign = GetValueOrDefault(plugin?.MasterfilesTriggerAlignmentMode);

                            if (triggerAlign == MdmHesMasterfilesTriggerAlignmentMode.Skip)
                            {
                                UnitOfWork.Logger.WriteWarning($@"MasterfilesTriggerAlignmentMode is null or Skip for trigger id: {item.Id}, action: {item.Action}, type: {item.Type}, sourceId: {item.SourceId}");
                                continue;
                            }

                            if (triggerAlign == MdmHesMasterfilesTriggerAlignmentMode.Delete)
                            {
                                _repoEventTrigger.ChangeStatus(item.Id, MdmEventTriggerStatus.Skipped, null);
                                continue;
                            }

                            var updateOutcome = UpdateDeviceOnHes(plugin, deviceInfo);

                            var triggerStatus = updateOutcome.Result ? MdmEventTriggerStatus.Completed : MdmEventTriggerStatus.Error;

                            _repoEventTrigger.ChangeStatus(item.Id, triggerStatus, updateOutcome.FailureInfo?.SerializeAsJson(UnitOfWork.Context));
                        }
                        catch (Exception ex)
                        {
                            UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage($"Error executing trigger for masterfile update. Id: {item.Id}"));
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

        public async Task ElaborateTriggerMasterfilesSubstituteAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"TerranovaHesIntegrationV1Service::{nameof(ElaborateTriggerMasterfilesSubstituteAsync)}: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

            Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
            {
                long marker = GetNewNumericProcessingMarker();
                var propedeuticTrigger = EventTriggerV1Service.GetPropedeuticTrigger(MdmEventTriggerAction.TrnMasterfilesDeviceSubstitute);

                var markedItems = _repoEventTrigger.MarkNewItems(marker, new List<string>() { MdmEventTriggerAction.TrnMasterfilesDeviceSubstitute }, propedeuticTrigger, maxItemsPerIteration);

                if (markedItems.Count > 0)
                {
                    _companiesDict = UpdateCompaniesDictionaryIfNecessary(markedItems);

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
                            var company = _companiesDict[companyId];

                            (HesDeviceUpdateInfoV1 removedDeviceInfo, HesDeviceUpdateInfoV1 installedDeviceInfo) = MapHesDeviceUpdateInfoV1ForSubstitution(item, company, false);

                            (string removedDeviceId, string installedDeviceId) = GetWarehouseDeviceIdForSubstitution(item);
                            
                            var removedDevicePlugin = _repoHesPlugins.Load(removedDeviceId, null);
                            var installedDevicePlugin = _repoHesPlugins.Load(installedDeviceId, null);

                            // Check alignment mode for removed device plugin
                            MdmHesMasterfilesTriggerAlignmentMode removedDeviceTriggerAlign = GetValueOrDefault(removedDevicePlugin?.MasterfilesTriggerAlignmentMode);
                            if (removedDeviceTriggerAlign == MdmHesMasterfilesTriggerAlignmentMode.Skip)
                            {
                                UnitOfWork.Logger.WriteWarning($@"MasterfilesTriggerAlignmentMode is null or Skip for trigger id: {item.Id}, action: {item.Action}, type: {item.Type}, sourceId: {item.SourceId} (substituted device)");
                                continue;
                            }
                            if (removedDeviceTriggerAlign == MdmHesMasterfilesTriggerAlignmentMode.Delete)
                            {
                                _repoEventTrigger.ChangeStatus(item.Id, MdmEventTriggerStatus.Skipped, null);
                                continue;
                            }

                            // Check alignment mode for installed device plugin
                            MdmHesMasterfilesTriggerAlignmentMode installedDeviceTriggerAlign = GetValueOrDefault(installedDevicePlugin?.MasterfilesTriggerAlignmentMode);
                            if (installedDeviceTriggerAlign == MdmHesMasterfilesTriggerAlignmentMode.Skip)
                            {
                                UnitOfWork.Logger.WriteWarning($@"MasterfilesTriggerAlignmentMode is null or Skip for trigger id: {item.Id}, action: {item.Action}, type: {item.Type}, sourceId: {item.SourceId} (substituting device)");
                                continue;
                            }
                            if (installedDeviceTriggerAlign == MdmHesMasterfilesTriggerAlignmentMode.Delete)
                            {
                                _repoEventTrigger.ChangeStatus(item.Id, MdmEventTriggerStatus.Skipped, null);
                                continue;
                            }

                            // Update the removed device info
                            var removedDeviceUpdateOutcome = UpdateDeviceOnHes(removedDevicePlugin, removedDeviceInfo);
                            var triggerStatus = removedDeviceUpdateOutcome.Result ? MdmEventTriggerStatus.Completed : MdmEventTriggerStatus.Error;
                            var message = removedDeviceUpdateOutcome.FailureInfo?.SerializeAsJson(UnitOfWork.Context);
                            if (!message.IsNullOrEmpty())
                                message += " (substituted device).";

                            if (triggerStatus == MdmEventTriggerStatus.Completed)
                            {
                                // Update the installed device info
                                var installedDeviceUpdateOutcome = UpdateDeviceOnHes(installedDevicePlugin, installedDeviceInfo);
                                triggerStatus = installedDeviceUpdateOutcome.Result ? MdmEventTriggerStatus.Completed : MdmEventTriggerStatus.Error;

                                message = installedDeviceUpdateOutcome.FailureInfo?.SerializeAsJson(UnitOfWork.Context);
                                if (!message.IsNullOrEmpty())
                                    message += " (substituting device).";
                            }

                            _repoEventTrigger.ChangeStatus(item.Id, triggerStatus, message);
                        }
                        catch (Exception ex)
                        {
                            UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage($"Error executing trigger for masterfile substitute. Id: {item.Id}"));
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

        public async Task ElaborateTriggerHesProtocolCodesUpdateAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"TerranovaHesIntegrationV1Service::{nameof(ElaborateTriggerHesProtocolCodesUpdateAsync)}: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

            Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
            {
                long marker = GetNewNumericProcessingMarker();

                var markedItems = _repoEventTrigger.MarkNewItems(marker, new List<string>() { MdmEventTriggerAction.TrnHesProtocolCodesUpdate }, null, maxItemsPerIteration);

                if (markedItems.Count > 0)
                {
                    _companiesDict = UpdateCompaniesDictionaryIfNecessary(markedItems);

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

                            if (!_companiesDict.ContainsKey(companyId))
                                throw new Exception($"Cannot get company info from companyId {companyId}");
                            var company = _companiesDict[companyId];

                            var protocolCodes = GetProtocolCodes(item) ?? new List<string>();
                            var plugin = _repoHesPlugins.Load(item.SourceId);

                            MdmHesMasterfilesTriggerAlignmentMode triggerAlign = GetValueOrDefault(plugin.MasterfilesTriggerAlignmentMode);

                            if (triggerAlign == MdmHesMasterfilesTriggerAlignmentMode.Skip)
                            {
                                UnitOfWork.Logger.WriteWarning($@"MasterfilesTriggerAlignmentMode is null or Skip for trigger id: {item.Id}, action: {item.Action}, type: {item.Type}, sourceId: {item.SourceId}");
                                continue;
                            }

                            if (triggerAlign == MdmHesMasterfilesTriggerAlignmentMode.Process)
                            {
                                var updateOutcome = SendEnabledProtocolCodes(company, plugin, protocolCodes);

                                if (!updateOutcome.Result)
                                    throw new Exception("Received negative response from Hes while saving protocol codes");
                            }

                            var nextStatus = (triggerAlign == MdmHesMasterfilesTriggerAlignmentMode.Delete) ? MdmEventTriggerStatus.Skipped : MdmEventTriggerStatus.Completed;
                            _repoEventTrigger.ChangeStatus(item.Id, nextStatus, null);
                        }
                        catch (Exception ex)
                        {
                            UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage($"Error executing trigger for protocol codes update. Id: {item.Id}"));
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

        private string GetWarehouseDeviceId(EventTriggerForProcessingV1 trigger)
        {
            switch (trigger.Type)
            {
                case MdmEventTriggerType.DeviceConfiguration:
                    var deviceConfiguration = trigger.AdditionalInfo.TryDeserializeJson<InternalDeviceConfigurationTriggerInfo>(UnitOfWork.Context);
                    return deviceConfiguration.WarehouseDeviceId;

                case MdmEventTriggerType.DeviceInstallation:
                    var deviceInstallation = trigger.AdditionalInfo.TryDeserializeJson<InternalDeviceConfigurationTriggerInfo>(UnitOfWork.Context);
                    return deviceInstallation.WarehouseDeviceId;

                case MdmEventTriggerType.DeviceRemoval:
                    var deviceRemoval = trigger.AdditionalInfo.TryDeserializeJson<InternalDeviceRemovalTriggerInfo>(UnitOfWork.Context);
                    return deviceRemoval.WarehouseDeviceId;

                default:
                    throw new TrnNotSupportedException($"Event trigger Additional info extraction for Type {trigger.Type} not supported. Additional info: [{trigger.AdditionalInfo}]");
            }
        }

        private (string removedDeviceId, string installedDeviceId) GetWarehouseDeviceIdForSubstitution(EventTriggerForProcessingV1 trigger)
        {
            switch (trigger.Type)
            {
                case MdmEventTriggerType.DeviceSubstitution:
                    if (trigger.AdditionalInfo.IsNullOrEmpty())
                        throw new Exception($"Additional Info not set in trigger {trigger?.Id}");

                    var deviceSubstitution = trigger.AdditionalInfo.TryDeserializeJson<InternalDeviceSubstitutionTriggerInfo>(UnitOfWork.Context);

                    if (deviceSubstitution == null)
                        throw new Exception($"Cannnot deserialize InternalDeviceSubstitutionTriggerInfo from trigger {trigger?.Id} with AdditionalInfo: {trigger.AdditionalInfo}");

                    return (deviceSubstitution.RemovalInfo.WarehouseDeviceId, deviceSubstitution.InstallationInfo.WarehouseDeviceId);

                default:
                    throw new TrnNotSupportedException($"Event trigger Additional info for substitution extraction for Type {trigger.Type} not supported. Additional info: [{trigger.AdditionalInfo}]");
            }
        }

        private IEnumerable<string> GetProtocolCodes(EventTriggerForProcessingV1 trigger)
        {
            switch (trigger.Action)
            {
                case MdmEventTriggerAction.TrnHesProtocolCodesUpdate:
                    var hesConfiguration = trigger.AdditionalInfo.TryDeserializeJson<InternalHesConfigurationTriggerInfo>(UnitOfWork.Context);
                    return hesConfiguration?.HesProtocolCodesEnabled;

                default:
                    throw new TrnNotSupportedException($"Event trigger Additional Protocol Codes extraction for Type {trigger.Type} not supported. Additional info: [{trigger.AdditionalInfo}]");
            }
        }

        private HesDeviceMainInfoV1 MapHesDeviceMainInfoV1ForSubstitution(EventTriggerForProcessingV1 trigger, CompanyV1 company, bool isEndOfConventionalMetrologicalDayRequired, bool getRemovedDeviceInfo)
        {
            HesDeviceMainInfoV1 deviceInfo = new();

            var remoteReadingId = string.Empty;
            var hesProtocolCode = string.Empty;
            var oldRemoteReadingId = string.Empty;
            var oldHesProtocolCode = string.Empty;
            DateTime? installationDate = null;
            DateTime? removalDate = null;
            MdmCommunicationModeForElectricDevices? communicationModeForElectricDevices = null;
            var ipAddressAndPort = string.Empty;
            var primaryPhoneNumber = string.Empty;
            var secondaryPhoneNumber = string.Empty;
            var disableClockSynchronization = false;
            int? pyhsicalAddress = null;
            TrnDaylightSavingTime daylightSavingTime = company.DaylightSavingTime?.Value ?? TrnDaylightSavingTime.Disabled;
            var oldSerialNumber = string.Empty;
            var serialNumber = string.Empty;
            MdmServiceKind? serviceKind = null;

            switch (trigger.Action)
            {
                case MdmEventTriggerAction.TrnMasterfilesDeviceSubstitute:
                    {
                        if (trigger.AdditionalInfo.IsNullOrEmpty())
                            throw new Exception($"Additional Info not set in trigger {trigger?.Id}");

                        var deviceSubstitution = trigger.AdditionalInfo.TryDeserializeJson<InternalDeviceSubstitutionTriggerInfo>(UnitOfWork.Context);

                        if (deviceSubstitution == null)
                            throw new Exception($"Cannot deserialize InternalDeviceSubstitutionTriggerInfo from trigger {trigger?.Id} with additional info: {trigger.AdditionalInfo}");

                        if (getRemovedDeviceInfo)
                        {
                            var removalInfo = deviceSubstitution.RemovalInfo;

                            remoteReadingId = removalInfo.RemoteReadingId;
                            hesProtocolCode = removalInfo.HesProtocolCode;
                            oldRemoteReadingId = removalInfo.OldRemoteReadingId;
                            oldHesProtocolCode = removalInfo.OldHesProtocolCode;
                            installationDate = removalInfo.InstallationDate;
                            communicationModeForElectricDevices = removalInfo.CommunicationModeForElectricService.IsNullOrWhiteSpace() ? null : DBEnum<MdmCommunicationModeForElectricDevices>.ParseDBValue(removalInfo.CommunicationModeForElectricService);
                            ipAddressAndPort = removalInfo.BuildFullIpAddress();
                            primaryPhoneNumber = removalInfo.PrimaryPhoneNumber;
                            secondaryPhoneNumber = removalInfo.SecondaryPhoneNumber;
                            removalDate = removalInfo.RemovalDate;
                            disableClockSynchronization = removalInfo.DisableClockSynchronization;
                            serialNumber = removalInfo.SerialNumber;
                            oldSerialNumber = removalInfo.OldSerialNumber;
                            serviceKind = removalInfo.ServiceKind;

                            pyhsicalAddress = BuildPhysicalAddressForDeviceConfiguration(removalInfo.OldPhysicalAddress, removalInfo.PhysicalAddress);
                        }
                        else
                        {
                            var installationInfo = deviceSubstitution.InstallationInfo;

                            remoteReadingId = installationInfo.RemoteReadingId;
                            hesProtocolCode = installationInfo.HesProtocolCode;
                            oldRemoteReadingId = installationInfo.OldRemoteReadingId;
                            oldHesProtocolCode = installationInfo.OldHesProtocolCode;
                            installationDate = installationInfo.InstallationDate;
                            communicationModeForElectricDevices = installationInfo.CommunicationModeForElectricService.IsNullOrWhiteSpace() ? null : DBEnum<MdmCommunicationModeForElectricDevices>.ParseDBValue(installationInfo.CommunicationModeForElectricService);
                            ipAddressAndPort = installationInfo.BuildFullIpAddress();
                            primaryPhoneNumber = installationInfo.PrimaryPhoneNumber;
                            secondaryPhoneNumber = installationInfo.SecondaryPhoneNumber;
                            removalDate = installationInfo.RemovalDate;
                            disableClockSynchronization = installationInfo.DisableClockSynchronization;
                            serialNumber = installationInfo.SerialNumber;
                            oldSerialNumber = installationInfo.OldSerialNumber;
                            serviceKind = installationInfo.ServiceKind;

                            pyhsicalAddress = BuildPhysicalAddressForDeviceConfiguration(installationInfo.OldPhysicalAddress, installationInfo.PhysicalAddress);
                        }
                    }
                    break;

                default:
                    throw new TrnNotSupportedException($"Event trigger Additional info extraction for substitution for Type {trigger.Type} not supported. Additional info: [{trigger.AdditionalInfo}]");
            }

            deviceInfo.RemoteReadingId = remoteReadingId;
            deviceInfo.HesProtocolCode = hesProtocolCode;
            deviceInfo.ActivationDate = installationDate.GetValueOrDefault(MdmConstants.DefaultActivationDateForWarehouseDevices);
            deviceInfo.CommunicationModeForElectricDevices = communicationModeForElectricDevices;
            deviceInfo.IpAddress = ipAddressAndPort;
            deviceInfo.PrimaryPhoneNumber = primaryPhoneNumber;
            deviceInfo.SecondaryPhoneNumber = secondaryPhoneNumber;
            deviceInfo.RemovalDate = removalDate;
            deviceInfo.OldRemoteReadingId = oldRemoteReadingId;
            deviceInfo.OldHesProtocolCode = oldHesProtocolCode;
            deviceInfo.DisableClockSynchronization = disableClockSynchronization;
            deviceInfo.PhysicalAddress = pyhsicalAddress;

            SetEndOfConventionalMetrologicalDayHour(deviceInfo, serviceKind, trigger, company, isEndOfConventionalMetrologicalDayRequired);

            deviceInfo.TimeZone = int.Parse(company.TimeZone.GetDbValue());
            deviceInfo.Disco = company.Code;

            deviceInfo.DaylightSavingTime = daylightSavingTime;
            deviceInfo.SerialNumber = serialNumber;
            deviceInfo.OldSerialNumber = oldSerialNumber;

            return deviceInfo;
        }

        private HesDeviceMainInfoV1 MapHesDeviceMainInfoV1(EventTriggerForProcessingV1 trigger, CompanyV1 company, bool isEndOfConventionalMetrologicalDayRequired)
        {
            HesDeviceMainInfoV1 deviceInfo = new();

            var remoteReadingId = string.Empty;
            var hesProtocolCode = string.Empty;
            var oldRemoteReadingId = string.Empty;
            var oldHesProtocolCode = string.Empty;
            DateTime? installationDate = null;
            DateTime? removalDate = null;
            MdmCommunicationModeForElectricDevices? communicationModeForElectricDevices = null;
            var ipAddressAndPort = string.Empty;
            var primaryPhoneNumber = string.Empty;
            var secondaryPhoneNumber = string.Empty;
            var disableClockSynchronization = false;
            int? pyhsicalAddress = null;
            TrnDaylightSavingTime daylightSavingTime = company.DaylightSavingTime?.Value ?? TrnDaylightSavingTime.Disabled;
            var oldSerialNumber = string.Empty;
            var serialNumber = string.Empty;
            MdmServiceKind? serviceKind = null;

            switch (trigger.Action)
            {
                case MdmEventTriggerAction.TrnMasterfilesDeviceUpdate:
                    {
                        var deviceConfiguration = trigger.AdditionalInfo.TryDeserializeJson<InternalDeviceConfigurationTriggerInfo>(UnitOfWork.Context);

                        remoteReadingId = deviceConfiguration.RemoteReadingId;
                        hesProtocolCode = deviceConfiguration.HesProtocolCode;
                        oldRemoteReadingId = deviceConfiguration.OldRemoteReadingId;
                        oldHesProtocolCode = deviceConfiguration.OldHesProtocolCode;
                        installationDate = deviceConfiguration.InstallationDate;
                        communicationModeForElectricDevices = deviceConfiguration.CommunicationModeForElectricService.IsNullOrWhiteSpace() ? null : DBEnum<MdmCommunicationModeForElectricDevices>.ParseDBValue(deviceConfiguration.CommunicationModeForElectricService);
                        ipAddressAndPort = deviceConfiguration.BuildFullIpAddress();
                        primaryPhoneNumber = deviceConfiguration.PrimaryPhoneNumber;
                        secondaryPhoneNumber = deviceConfiguration.SecondaryPhoneNumber;
                        removalDate = deviceConfiguration.RemovalDate;
                        disableClockSynchronization = deviceConfiguration.DisableClockSynchronization;
                        serialNumber = deviceConfiguration.SerialNumber;
                        oldSerialNumber = deviceConfiguration.OldSerialNumber;
                        serviceKind = deviceConfiguration.ServiceKind;

                        pyhsicalAddress = BuildPhysicalAddressForDeviceConfiguration(deviceConfiguration);
                    }
                    break;

                case MdmEventTriggerAction.TrnMasterfilesDeviceCreate:
                    {
                        var deviceConfiguration = trigger.AdditionalInfo.TryDeserializeJson<InternalDeviceConfigurationTriggerInfo>(UnitOfWork.Context);

                        remoteReadingId = deviceConfiguration.RemoteReadingId;
                        hesProtocolCode = deviceConfiguration.HesProtocolCode;
                        oldRemoteReadingId = deviceConfiguration.OldRemoteReadingId;
                        oldHesProtocolCode = deviceConfiguration.OldHesProtocolCode;
                        installationDate = deviceConfiguration.InstallationDate;
                        communicationModeForElectricDevices = deviceConfiguration.CommunicationModeForElectricService.IsNullOrWhiteSpace() ? null : DBEnum<MdmCommunicationModeForElectricDevices>.ParseDBValue(deviceConfiguration.CommunicationModeForElectricService);
                        ipAddressAndPort = deviceConfiguration.BuildFullIpAddress();
                        primaryPhoneNumber = deviceConfiguration.PrimaryPhoneNumber;
                        secondaryPhoneNumber = deviceConfiguration.SecondaryPhoneNumber;
                        removalDate = deviceConfiguration.RemovalDate;
                        disableClockSynchronization = deviceConfiguration.DisableClockSynchronization;
                        serialNumber = deviceConfiguration.SerialNumber;
                        oldSerialNumber = deviceConfiguration.OldSerialNumber;
                        serviceKind = deviceConfiguration.ServiceKind;
                    }
                    break;
                case MdmEventTriggerAction.TrnMasterfilesDeviceInstallation:
                    {
                        var deviceInstallation = trigger.AdditionalInfo.TryDeserializeJson<InternalDeviceInstallationTriggerInfo>(UnitOfWork.Context);

                        remoteReadingId = deviceInstallation.RemoteReadingId;
                        hesProtocolCode = deviceInstallation.HesProtocolCode;
                        oldRemoteReadingId = deviceInstallation.OldRemoteReadingId;
                        oldHesProtocolCode = deviceInstallation.OldHesProtocolCode;
                        installationDate = deviceInstallation.InstallationDate;
                        communicationModeForElectricDevices = deviceInstallation.CommunicationModeForElectricService.IsNullOrWhiteSpace() ? null : DBEnum<MdmCommunicationModeForElectricDevices>.ParseDBValue(deviceInstallation.CommunicationModeForElectricService);
                        ipAddressAndPort = deviceInstallation.BuildFullIpAddress();
                        primaryPhoneNumber = deviceInstallation.PrimaryPhoneNumber;
                        secondaryPhoneNumber = deviceInstallation.SecondaryPhoneNumber;
                        removalDate = deviceInstallation.RemovalDate;
                        disableClockSynchronization = deviceInstallation.DisableClockSynchronization;
                        serialNumber = deviceInstallation.SerialNumber;
                        oldSerialNumber = deviceInstallation.OldSerialNumber;
                        serviceKind = deviceInstallation.ServiceKind;
                    }
                    break;
                case MdmEventTriggerAction.TrnMasterfilesDeviceRemove:
                    {
                        var deviceInstallation = trigger.AdditionalInfo.TryDeserializeJson<InternalDeviceRemovalTriggerInfo>(UnitOfWork.Context);

                        remoteReadingId = deviceInstallation.RemoteReadingId;
                        hesProtocolCode = deviceInstallation.HesProtocolCode;
                        oldRemoteReadingId = deviceInstallation.OldRemoteReadingId;
                        oldHesProtocolCode = deviceInstallation.OldHesProtocolCode;
                        installationDate = deviceInstallation.InstallationDate;
                        communicationModeForElectricDevices = deviceInstallation.CommunicationModeForElectricService.IsNullOrWhiteSpace() ? null : DBEnum<MdmCommunicationModeForElectricDevices>.ParseDBValue(deviceInstallation.CommunicationModeForElectricService);
                        ipAddressAndPort = deviceInstallation.BuildFullIpAddress();
                        primaryPhoneNumber = deviceInstallation.PrimaryPhoneNumber;
                        secondaryPhoneNumber = deviceInstallation.SecondaryPhoneNumber;
                        removalDate = deviceInstallation.RemovalDate;
                        disableClockSynchronization = deviceInstallation.DisableClockSynchronization;
                        serialNumber = deviceInstallation.SerialNumber;
                        oldSerialNumber = deviceInstallation.OldSerialNumber;
                        serviceKind = deviceInstallation.ServiceKind;
                    }
                    break;

                default:
                    throw new TrnNotSupportedException($"Event trigger Additional info extraction for Type {trigger.Type} not supported. Additional info: [{trigger.AdditionalInfo}]");
            }

            deviceInfo.RemoteReadingId = remoteReadingId;
            deviceInfo.HesProtocolCode = hesProtocolCode;
            deviceInfo.ActivationDate = installationDate.GetValueOrDefault(MdmConstants.DefaultActivationDateForWarehouseDevices);
            deviceInfo.CommunicationModeForElectricDevices = communicationModeForElectricDevices;
            deviceInfo.IpAddress = ipAddressAndPort;
            deviceInfo.PrimaryPhoneNumber = primaryPhoneNumber;
            deviceInfo.SecondaryPhoneNumber = secondaryPhoneNumber;
            deviceInfo.RemovalDate = removalDate;
            deviceInfo.OldRemoteReadingId = oldRemoteReadingId;
            deviceInfo.OldHesProtocolCode = oldHesProtocolCode;
            deviceInfo.DisableClockSynchronization = disableClockSynchronization;
            deviceInfo.PhysicalAddress = pyhsicalAddress;

            SetEndOfConventionalMetrologicalDayHour(deviceInfo, serviceKind, trigger, company, isEndOfConventionalMetrologicalDayRequired);

            deviceInfo.TimeZone = int.Parse(company.TimeZone.GetDbValue());
            deviceInfo.Disco = company.Code;

            deviceInfo.DaylightSavingTime = daylightSavingTime;
            deviceInfo.SerialNumber = serialNumber;
            deviceInfo.OldSerialNumber = oldSerialNumber;

            return deviceInfo;
        }

        private void SetEndOfConventionalMetrologicalDayHour(HesDeviceMainInfoV1 deviceInfo, MdmServiceKind? serviceKind, EventTriggerForProcessingV1 trigger, CompanyV1 company, bool isEndOfConventionalMetrologicalDayRequired)
        {
            if (!serviceKind.HasValue || serviceKind == MdmServiceKind.Undefined)
            {
                // Deserialized serviceKind is undefined. Try to get it from the query on M_TRIG joined
                // with MSE/MMU depending on the table referred by M_TRIG.TSRC
                serviceKind = trigger.ServiceKind;
            }

            if (!serviceKind.HasValue)
            {
                if (isEndOfConventionalMetrologicalDayRequired)
                {
                    throw new Exception($"Service kind not found for event trigger with Id: [{trigger.Id}], SourceId: [{trigger.SourceId}], Type: [{trigger.Type}], Action: [{trigger.Action}]");
                }
                deviceInfo.EndOfConventionalMetrologicalDayHour = null;
            }
            else
            {
                deviceInfo.EndOfConventionalMetrologicalDayHour = MetrologicalDay.GetEndOfConventionalMetrologicalDayHour(serviceKind.Value, company);
            }
        }

        private HesDeviceUpdateInfoV1 MapHesDeviceUpdateInfoV1(EventTriggerForProcessingV1 trigger, CompanyV1 company, bool isEndOfConventionalMetrologicalDayRequired)
        {
            var deviceMainInfo = MapHesDeviceMainInfoV1(trigger, company, isEndOfConventionalMetrologicalDayRequired);

            var deviceInfo = new HesDeviceUpdateInfoV1(deviceMainInfo);
            return deviceInfo;
        }

        private (HesDeviceUpdateInfoV1 removedDeviceInfo, HesDeviceUpdateInfoV1 installedDeviceInfo) MapHesDeviceUpdateInfoV1ForSubstitution(EventTriggerForProcessingV1 trigger, CompanyV1 company, bool isEndOfConventionalMetrologicalDayRequired)
        {
            var removedDeviceMainInfo = MapHesDeviceMainInfoV1ForSubstitution(trigger, company, isEndOfConventionalMetrologicalDayRequired, true);
            var installedDeviceMainInfo = MapHesDeviceMainInfoV1ForSubstitution(trigger, company, isEndOfConventionalMetrologicalDayRequired, false);

            var removedDeviceInfo = new HesDeviceUpdateInfoV1(removedDeviceMainInfo);
            var installedDeviceInfo = new HesDeviceUpdateInfoV1(installedDeviceMainInfo);

            return (removedDeviceInfo, installedDeviceInfo);
        }

        private Dictionary<string, CompanyV1> UpdateCompaniesDictionaryIfNecessary(List<EventTriggerForProcessingV1> markedItems)
        {
            if (_companiesDict == null)
                _companiesDict = new Dictionary<string, CompanyV1>();

            markedItems.ForEach(x =>
            {
                var companyId = EventTriggerV1MappingHelper.GetCompanyId(x, UnitOfWork.Context);
                if (!_companiesDict.ContainsKey(companyId))
                {
                    var company = _repoCompanies.Load(companyId);
                    _companiesDict.Add(companyId, company);
                }
            });

            return _companiesDict;
        }

        public HesDeviceSaveOutcomeV1 CreateDeviceOnHes(InternalHesPluginV1 plugin, HesDeviceMainInfoV1 deviceInfo)
        {
            HesDeviceSaveOutcomeV1 outcome = new();

            try
            {
                IHesDeviceV1Repository hesDeviceRepository = _hesFactory.CreateHesDeviceRepository(plugin, UnitOfWork);

                outcome = hesDeviceRepository.CreateDevice(deviceInfo);

                if (outcome.Result == false)
                {
                    try
                    {
                        UnitOfWork.Logger.WriteWarning($"Trying backup save of deviceInfo with IDTLT {deviceInfo?.RemoteReadingId}, serial number: {deviceInfo?.SerialNumber} after CreateDevice error Code: {outcome?.FailureInfo?.Code} Message: {outcome?.FailureInfo?.Message}");
                        outcome = TryBackupSave(outcome, hesDeviceRepository, deviceInfo);
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex, $"Cannot perform Backup save on device. IDTLT: {deviceInfo?.RemoteReadingId}, serial number: {deviceInfo?.SerialNumber}, protocol: {plugin?.Description}");
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                var failureInfo = new FailureInfoV1() { Code = MdmErrorCode.CriticalServerError, Message = ex.Message };
                outcome = HesDeviceSaveOutcomeV1.BuildForFailedOutcome(failureInfo, null, null);
            }

            return outcome;
        }

        public HesDeviceSaveOutcomeV1 UpdateDeviceOnHes(InternalHesPluginV1 plugin, HesDeviceUpdateInfoV1 deviceInfo)
        {
            HesDeviceSaveOutcomeV1 outcome = new();

            try
            {
                IHesDeviceV1Repository hesDeviceRepository = _hesFactory.CreateHesDeviceRepository(plugin, UnitOfWork);

                outcome = hesDeviceRepository.UpdateDeviceInfo(deviceInfo);

                if (outcome.Result == false)
                {
                    try
                    {
                        UnitOfWork.Logger.WriteWarning($"Trying backup save of deviceInfo with IDTLT {deviceInfo?.RemoteReadingId}, serial number: {deviceInfo?.SerialNumber} after UpdateDeviceInfo error Code: {outcome?.FailureInfo?.Code} Message: {outcome?.FailureInfo?.Message}");
                        outcome = TryBackupSave(outcome, hesDeviceRepository, deviceInfo);
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex, $"Cannot perform Backup save on device. IDTLT: {deviceInfo?.RemoteReadingId}, serial number: {deviceInfo?.SerialNumber}, protocol: {plugin?.Description}");
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                var failureInfo = new FailureInfoV1() { Code = MdmErrorCode.CriticalServerError, Message = ex.Message };
                outcome = HesDeviceSaveOutcomeV1.BuildForFailedOutcome(failureInfo, null, null);
            }

            return outcome;
        }

        private HesProtocolCodesUpdateOutcomeV1 SendEnabledProtocolCodes(CompanyV1 company, InternalHesPluginV1 plugin, IEnumerable<string> protocolCodes)
        {
            HesProtocolCodesUpdateOutcomeV1 outcome;

            try
            {
                IHesDeviceV1Repository hesDeviceRepository = _hesFactory.CreateHesDeviceRepository(plugin, UnitOfWork);

                outcome = hesDeviceRepository.SaveHesProtocolCodes(company.Code, protocolCodes);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Cannot save new Hes protocol codes for plugin {plugin.Id}");
                throw;
            }

            return outcome;
        }

        private HesDeviceSaveOutcomeV1 TryBackupSave(HesDeviceSaveOutcomeV1 primaryOperationOutcome, IHesDeviceV1Repository hesDeviceRepository, HesDeviceMainInfoV1 deviceInfo)
        {
            var deviceUpdateInfo = new HesDeviceUpdateInfoV1(deviceInfo);
            var outcome = TryBackupSave(primaryOperationOutcome, hesDeviceRepository, deviceUpdateInfo);
            return outcome;
        }

        private HesDeviceSaveOutcomeV1 TryBackupSave(HesDeviceSaveOutcomeV1 primaryOperationOutcome, IHesDeviceV1Repository hesDeviceRepository, HesDeviceUpdateInfoV1 deviceInfo)
        {
            var outcome = primaryOperationOutcome;

            switch (primaryOperationOutcome.FailureInfo.Code)
            {
                case MdmErrorCode.AlreadyExistingDevice:
                    {
                        var updateDeviceInfo = new HesDeviceUpdateInfoV1(deviceInfo);
                        outcome = hesDeviceRepository.UpdateDeviceInfo(updateDeviceInfo);
                    }
                    break;

                case MdmErrorCode.UnknownDevice:
                    {
                        outcome = hesDeviceRepository.CreateDevice(deviceInfo);
                    }
                    break;

                default:
                    break;
            }

            return outcome;
        }

        private static int? BuildPhysicalAddressForDeviceConfiguration(InternalDeviceConfigurationTriggerInfo deviceConfiguration)
        {
            return BuildPhysicalAddressForDeviceConfiguration(deviceConfiguration?.OldPhysicalAddress, deviceConfiguration?.PhysicalAddress);
        }

        /// <summary>
        /// Build a codification for SAC to notify that the physical address has changed or has not changed and how.
        /// </summary>
        /// <returns>
        /// null for no variation
        /// -1   for physical address deletion
        /// a positive value to specify a physical address
        /// </returns>
        private static int? BuildPhysicalAddressForDeviceConfiguration(int? OldPhysicalAddress, int? PhysicalAddress)
        {
            int? res;

            if (OldPhysicalAddress == null)
            {
                if (PhysicalAddress == null)
                {
                    // not changed
                    res = null;
                }
                else
                {
                    // changed
                    res = PhysicalAddress;
                }
            }
            else
            {
                if (PhysicalAddress == null)
                {
                    // deleted
                    res = -1;
                }
                else
                {
                    if (OldPhysicalAddress != PhysicalAddress)
                    {
                        // changed
                        res = PhysicalAddress;
                    }
                    else
                    {
                        // not changed
                        res = null;
                    }
                }
            }

            return res;
        }
    }
}
