using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Atlantica;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTrigger;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Atlantica
{
    public class AtlanticaMasterfileCommandsV1Service : MdmV1Service<IMdmUnitOfWork>, IAtlanticaMasterfileCommandsV1Service
    {
        private static readonly List<string> TriggerActionsToProcess = new List<string>()
        {
            MdmEventTriggerAction.EnelMasterfileDeviceCreate,
            MdmEventTriggerAction.EnelMasterfileDeviceUpdate,
            MdmEventTriggerAction.EnelMasterfileDeviceDelete,
            MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceInstallation,
            MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceUpdate,
            MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceRemove,
            MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceSubstitute,

            MdmEventTriggerAction.ExtMasterfileSupplyPointCreate,
            MdmEventTriggerAction.ExtMasterfileSupplyPointUpdate,
            MdmEventTriggerAction.ExtMasterfileSupplyPointDelete,
            MdmEventTriggerAction.ExtMasterfileWorkforceOperatorCreate,
            MdmEventTriggerAction.ExtMasterfileWorkforceOperatorUpdate,
            MdmEventTriggerAction.ExtMasterfileWorkforceOperatorDelete,
            MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitCreate,
            MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitUpdate,
            MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitDelete
        };

        private readonly IEventTriggerRepository _repoEventTrigger;
        private readonly ICompanyV1Repository _repoCompanies;
        private readonly Dictionary<string, InternalHesPluginV1> _hesPluginByCompanyId = new Dictionary<string, InternalHesPluginV1>();

        public AtlanticaMasterfileCommandsV1Service(IEventTriggerRepository repoEventTrigger, ICompanyV1Repository repoCompanies)
        {
            _repoEventTrigger = repoEventTrigger;
            _repoCompanies = repoCompanies;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoEventTrigger.UnitOfWork = UnitOfWork;
            _repoCompanies.UnitOfWork = UnitOfWork;
        }

        public async Task ProcessTriggersForCommandCreationAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"AtlanticaMasterfileCommandsV1Service::ProcessTriggersForCommandCreation: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

            Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
            {
                long marker = GetNewNumericProcessingMarker();

                var companies = UnitOfWork.Framework.SearchForCompaniesWithModuleEnabled(MdmSwSettingConstants.ModuleCodeForAtlanticaMasterDataInterfaceVsRemoteManagementSystem, new TrnSearchSettingsV1());

                if (companies.IsNullOrEmpty())
                    return Task.FromResult(0);

                var markedItems = _repoEventTrigger.MarkNewItemsByID(marker, companies.Select(x => x.Id).ToList(), TriggerActionsToProcess, maxItemsPerIteration);

                if (!markedItems.IsNullOrEmpty())
                {
                    foreach (var item in markedItems)
                    {
                        string triggerInfoForLog = $"{item.Id}, action: {item.Action}, type: {item.Type}, sourceId: {item.SourceId}";

                        try
                        {
                            var alignmentInfo = GetAlignmentInfo(item);
                            
                            if (alignmentInfo.TriggerAlignmentMode == MdmHesMasterfilesTriggerAlignmentMode.Skip)
                            {
                                UnitOfWork.Logger.WriteInfo($@"Skipped trigger: {triggerInfoForLog}");

                                continue;
                            }

                            if (alignmentInfo.TriggerAlignmentMode == MdmHesMasterfilesTriggerAlignmentMode.Delete)
                            {
                                _repoEventTrigger.ChangeStatus(item.Id, MdmEventTriggerStatus.Skipped, null);
                                
                                UnitOfWork.Logger.WriteInfo($@"Deleted trigger: {triggerInfoForLog}"); 

                                continue;
                            }

                            CreateStandAloneCommands(item, alignmentInfo.DeviceIds);                            
                            
                            _repoEventTrigger.ChangeStatus(item.Id, MdmEventTriggerStatus.Completed, null);

                            UnitOfWork.Logger.WriteInfo($@"Processed trigger: {triggerInfoForLog}");
                        }
                        catch (Exception ex)
                        {
                            UnitOfWork.Logger.WriteError(ex, $@"Error while processing trigger: {triggerInfoForLog}");

                            _repoEventTrigger.ChangeStatus(item.Id, MdmEventTriggerStatus.Error, ex.Message);
                        }

                    }

                    _repoEventTrigger.Archiviate(marker);
                }

                return Task.FromResult(markedItems.Count);
            };

            try
            {
                await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, cancellationToken)
                        .ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, "Error while creating masterfile commands for Atlantica");

                UnitOfWork.ThrowIfNotConnected();
            }

            try
            {
                long cleanupTag = GetCleanupNumericProcessingMarker();
                _repoEventTrigger.UnmarkForCleanup(cleanupTag, cancellationToken);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, "Error on tag cleanup after masterfile commands creation for Atlantica");
                throw;
            }

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
        }

        private EventTriggerAlignmentInfoV1 GetAlignmentInfo(EventTriggerV1 eventTrigger)
        {
            try
            {
                EventTriggerAlignmentInfoV1 result = new EventTriggerAlignmentInfoV1()
                {
                    TriggerAlignmentMode = MdmHesMasterfilesTriggerAlignmentMode.Skip,
                    DeviceIds = new List<string>()
                };

                var companyId = EventTriggerV1MappingHelper.GetCompanyId(eventTrigger, UnitOfWork.Context);
                var deviceIds = AtlanticaMasterfileCommandsV1Helper.GetDeviceIds(eventTrigger, UnitOfWork.Context);

                if (deviceIds.IsNullOrEmpty())
                {
                    // deviceIds may be unavailable for triggers not related to devices
                    InternalHesPluginV1 plugin;
                    if (_hesPluginByCompanyId.ContainsKey(companyId) && _hesPluginByCompanyId[companyId] != null)
                    {
                        plugin = _hesPluginByCompanyId[companyId];
                    }
                    else
                    {
                        plugin = UnitOfWork.Masterfiles.LoadDefaultCompanyHesPlugin(companyId);
                        _hesPluginByCompanyId.Add(companyId, plugin);
                    }

                    if (plugin?.Kind == MdmHesPluginKind.Atlantica)
                    {
                        result.TriggerAlignmentMode = GetValueOrDefault(plugin?.MasterfilesTriggerAlignmentMode);
                    }
                }
                else
                {
                    // 2 deviceIds may be returned in case of substitution triggers. In that case select the deviceIds of
                    // devices associated to Atlantica and get the alignment mode from them. Note that they are all the same for the
                    // same Kind Atlantica: here the last one is taken, i.e. mode retrieved from the installed device plugin.
                    foreach (var deviceId in deviceIds)
                    {
                        InternalHesPluginV1 plugin = UnitOfWork.Masterfiles.LoadHesPluginByDeviceIdOrCompanyDefault(deviceId, companyId);
                        if (plugin?.Kind == MdmHesPluginKind.Atlantica)
                        {
                            result.DeviceIds.Add(deviceId);
                            result.TriggerAlignmentMode = GetValueOrDefault(plugin?.MasterfilesTriggerAlignmentMode);
                        }
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Unable to get trigger alignment mode for Atlantica masterfile command");
                throw;
            }
        }

        private MdmHesMasterfilesTriggerAlignmentMode GetValueOrDefault(MdmHesMasterfilesTriggerAlignmentMode? alignmentMode)
        {
            return alignmentMode ?? MdmHesMasterfilesTriggerAlignmentMode.Skip;
        }

        private void CreateStandAloneCommands(EventTriggerV1 eventTrigger, List<string> deviceIds)
        {
            int totCommands = 0;
            int currentCreatingCommand = 0;
            try
            {
                var now = DateTime.Now;
                var companyId = EventTriggerV1MappingHelper.GetCompanyId(eventTrigger, UnitOfWork.Context);

                var commandsRequestInfo = AtlanticaMasterfileCommandsV1Helper.CreateCommandRequestInfo(eventTrigger, deviceIds, UnitOfWork.Context);

                if (commandsRequestInfo?.IsNullOrEmpty() ?? true)
                    return;

                totCommands = commandsRequestInfo.Count();

                if (commandsRequestInfo.Exists(el => el.ContentExtended?.CommandCode.IsNullOrEmpty() ?? true))
                    throw new Exception($"Cannot get all command codes from trigger with action {eventTrigger.Action}");

                if (commandsRequestInfo.Exists(el => el.TargetExternalId.IsNullOrEmpty()))
                    throw new Exception($"Cannot get all target external IDs from trigger with action {eventTrigger.Action}");

                if (commandsRequestInfo.Exists(el => el.ContentExtended?.CommandContent == null))
                    throw new Exception($"Cannot get all command contents from trigger with action {eventTrigger.Action}");

                string previousCommandId = null;
                currentCreatingCommand = 1;
                foreach (var commandRequestInfo in commandsRequestInfo)
                {
                    var commandRequest = new InternalStandAloneCommandRequestV1()
                    {
                        RequestId = Guid.NewGuid().ToString(),
                        SupplyPointCode = commandRequestInfo.SupplyPointCode,
                        TargetExternalId = commandRequestInfo.TargetExternalId,
                        ExternalId = null,
                        Code = commandRequestInfo.ContentExtended.CommandCode,
                        Service = commandRequestInfo.ServiceKind,
                        StartDate = now,
                        DueDate = now.AddDays(MdmConstants.AtlanticaMasterfileCommandExpiringDays),
                        OperatorDescription = MdmConstants.MdmOperatorDescription,
                        ExternalCompanyCode = null,
                        CompanyId = companyId,
                        ErpCode = MdmErpCode.Tamm,
                        Content = new StandAloneCommandContentV1()
                        {
                            Format = TrnStringRawContentFormat.Json,
                            Raw = commandRequestInfo.ContentExtended.CommandContent.SerializeAsJson(UnitOfWork.Context),
                        },
                        CreationStrategy = MdmStandAloneCommandCreationStrategy.Default,

                        PreparatoryId = previousCommandId,
                    };

                    var standAloneCommand = UnitOfWork.Telemanagement.Command.EnqueueInternal(commandRequest);

                    previousCommandId = standAloneCommand.Id;
                    currentCreatingCommand++;
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Unable to create new Atlantica masterfile command ({currentCreatingCommand}/{totCommands}) from trigger {eventTrigger?.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}");
                throw;
            }
        }
    }
}
