using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics.Health;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Interruptions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.VirtualService;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands.Hes;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Commands
{
    public partial class CommandV1Service
    {
        public async Task ProcessStandAloneCommandsV1Async(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"ProcessStandAloneCommandsV1: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START Scheduler Instance"));

            maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);

            maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

            cancellationToken.ThrowIfCancellationRequested();

            await ValidateNewStandAloneCommandsAsync(maxItemsPerIteration, maxIterations, cancellationToken)
                .ConfigureAwait(false);

            await ProcessValidationInProgressStandAloneCommandsAsync(maxItemsPerIteration, maxIterations, cancellationToken)
                .ConfigureAwait(false);

            await ProcessStandAloneCommandsReadyToBeCreatedHesCommandAsync(maxItemsPerIteration, maxIterations, cancellationToken)
                .ConfigureAwait(false);

            await ProcessReceivedStandAloneCommandsAsync(maxItemsPerIteration, maxIterations, cancellationToken)
                .ConfigureAwait(false);

            await ProcessInProgressStandAloneCommandsAsync(maxItemsPerIteration, maxIterations, cancellationToken)
                .ConfigureAwait(false);

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END Scheduler Instance"));
        }

        private async Task ValidateNewStandAloneCommandsAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"ValidateIncomingRequests: {message}"; };

            var markers = new List<string>();
            var filters = new MarkStandAloneCommandV1Filters()
            {
                Status = new TrnEnumArrayFilter<MdmStandAloneCommandStatus>(MdmStandAloneCommandStatus.New),
            };

            Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
            {
                var searchSettings = new TrnSearchSettingsV1() { MaxItems = maxItems };

                var markedInfo = MarkStandAloneCommands(filters, searchSettings);
                markers.Add(markedInfo.Marker);

                if (markedInfo.ItemsCount > 0)
                {
                    //First level validation
                    var commandWithDeviceIdValidation = CommandExtensions.SearchForMdmCommand(new List<MdmCommandTargetKind> { MdmCommandTargetKind.Meter }, true, true, false);

                    var commandWithDeviceIdAndFirstLevelValidation = commandWithDeviceIdValidation.Where(x => !x.Settings.IsSecondLevelValidationNeeded);
                    var commandWithDeviceIdAndSecondLevelValidation = commandWithDeviceIdValidation.Where(x => x.Settings.IsSecondLevelValidationNeeded);

                    _repoCommands.MassiveDeviceIdValidationForStandAloneCommands(markedInfo.Marker, MdmStandAloneCommandStatus.Validated, new TrnStringArrayFilter(commandWithDeviceIdAndFirstLevelValidation.Select(x => x.Code).ToArray()));
                    _repoCommands.MassiveDeviceIdValidationForStandAloneCommands(markedInfo.Marker, MdmStandAloneCommandStatus.ValidationInProgress, new TrnStringArrayFilter(commandWithDeviceIdAndSecondLevelValidation.Select(x => x.Code).ToArray()));

                    var commandWithSupplyPointIdIdValidation = CommandExtensions.SearchForMdmCommand(Enum.GetValues(typeof(MdmCommandTargetKind)).Cast<MdmCommandTargetKind>().ToList(), true, false, true);

                    var commandWithSupplyPointIdAndFirstLevelValidation = commandWithSupplyPointIdIdValidation.Where(x => !x.Settings.IsSecondLevelValidationNeeded);
                    var commandWithSupplyPointIdAndSecondLevelValidation = commandWithSupplyPointIdIdValidation.Where(x => x.Settings.IsSecondLevelValidationNeeded);

                    _repoCommands.MassiveSupplyPointIdValidationForStandAloneCommands(markedInfo.Marker, MdmStandAloneCommandStatus.Validated, new TrnStringArrayFilter(commandWithSupplyPointIdAndFirstLevelValidation.Select(x => x.Code).ToArray()));
                    _repoCommands.MassiveSupplyPointIdValidationForStandAloneCommands(markedInfo.Marker, MdmStandAloneCommandStatus.ValidationInProgress, new TrnStringArrayFilter(commandWithSupplyPointIdAndSecondLevelValidation.Select(x => x.Code).ToArray()));

                    var commandWithTargetIdAndSupplyPointIdIdValidation = CommandExtensions.SearchForMdmCommand(new List<MdmCommandTargetKind> { MdmCommandTargetKind.Meter }, true, true, true);

                    var commandWithTargetIdAndSupplyPointIdIdAndFirstLevelValidation = commandWithTargetIdAndSupplyPointIdIdValidation.Where(x => !x.Settings.IsSecondLevelValidationNeeded);
                    var commandWithTargetIdAndSupplyPointIdIdAndSecondLevelValidation = commandWithTargetIdAndSupplyPointIdIdValidation.Where(x => x.Settings.IsSecondLevelValidationNeeded);

                    _repoCommands.MassiveTargetIdSupplyPointIdValidationForStandAloneCommands(markedInfo.Marker, MdmStandAloneCommandStatus.Validated, new TrnStringArrayFilter(commandWithTargetIdAndSupplyPointIdIdAndFirstLevelValidation.Select(x => x.Code).ToArray()));
                    _repoCommands.MassiveTargetIdSupplyPointIdValidationForStandAloneCommands(markedInfo.Marker, MdmStandAloneCommandStatus.ValidationInProgress, new TrnStringArrayFilter(commandWithTargetIdAndSupplyPointIdIdAndSecondLevelValidation.Select(x => x.Code).ToArray()));
                }

                return Task.FromResult(markedInfo.ItemsCount);
            };

            await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, cancellationToken)
                    .ConfigureAwait(false);

            UnmarkStandAloneCommands(markers, GetCompleteLogMessage);
        }

        private async Task ProcessValidationInProgressStandAloneCommandsAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"rocessValidationInProgressStandAloneCommands: {message}"; };

            var markers = new List<string>();
            var filters = new MarkStandAloneCommandV1Filters()
            {
                Status = new TrnEnumArrayFilter<MdmStandAloneCommandStatus>(MdmStandAloneCommandStatus.ValidationInProgress),
            };

            Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
            {
                var searchSettings = new TrnSearchSettingsV1() { MaxItems = maxItems };

                var markedInfo = MarkStandAloneCommands(filters, searchSettings);
                markers.Add(markedInfo.Marker);

                if (markedInfo.ItemsCount > 0)
                {
                    _repoCommands.MassiveSecondLevelValidationForClockSynchronizationStandAloneCommand(markedInfo.Marker, MdmStandAloneCommandStatus.Validated);
                }

                return Task.FromResult(markedInfo.ItemsCount);
            };

            await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, cancellationToken)
                    .ConfigureAwait(false);

            UnmarkStandAloneCommands(markers, GetCompleteLogMessage);
        }

        private Task ProcessStandAloneCommandsReadyToBeCreatedHesCommandAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"ProcessStandAloneCommandsReadyToBeCreatedHesCommandAsync: {message}"; };

            Dictionary<string, DefaultWorkOrderCommandSettingsV1> dictCmdSettings = new Dictionary<string, DefaultWorkOrderCommandSettingsV1>();

            var filters = new MarkForProcessingStandAloneCommandV1Filters()
            {
                Status = new TrnEnumArrayFilter<MdmStandAloneCommandStatus>(MdmStandAloneCommandStatus.Validated, MdmStandAloneCommandStatus.WaitingForLinkedCommandOutcome),
                LoadHesCommandInfo = false,
            };

            Func<int, CancellationToken, Task<MarkedData<InternalStandAloneCommandV1>>> getDataToBeProcessed = (maxItems, ct) =>
            {
                UnitOfWork.Health.HealthInfo.UpdateLastExecutionIfExists(MdmHealthTaskExecutionKeys.ProcessStandaloneCommandsTaskName);

                var searchSettings = new TrnSearchSettingsV1() { MaxItems = maxItems };

                var markedWorkOrders = MarkForProcessingStandAloneCommands(filters, searchSettings);
                return Task.FromResult(markedWorkOrders);
            };

            Func<InternalStandAloneCommandV1, CancellationToken, Task> onProcessItem = (iscmd, ct) =>
            {
                string companyId = iscmd.Company.Id;
                DefaultWorkOrderCommandSettingsV1 defaultCmdSettings = null;

                if (dictCmdSettings.ContainsKey(companyId))
                    defaultCmdSettings = dictCmdSettings[companyId];
                else
                {
                    var companySettings = _repoSwSettings.SearchForCompanyDefaultWorkOrderCommandSettings(companyId);
                    if (companySettings != null)
                        dictCmdSettings.Add(companyId, companySettings);
                    defaultCmdSettings = companySettings;
                }

                bool waitingForPreparatoryId = false;
                bool saveWaitingForPreparatoryIdStatus = false;

                if (iscmd.Status == MdmStandAloneCommandStatus.Validated && !iscmd.PreparatoryId.IsNullOrEmpty())
                {
                    iscmd.Status = MdmStandAloneCommandStatus.WaitingForLinkedCommandOutcome;
                    saveWaitingForPreparatoryIdStatus = true;
                }

                if (iscmd.Status == MdmStandAloneCommandStatus.WaitingForLinkedCommandOutcome && !iscmd.PreparatoryId.IsNullOrEmpty())
                {
                    var preparatoryCommand = _repoCommands.LoadStandAloneCommand(iscmd.PreparatoryId);

                    var finalStatuses = new List<MdmStandAloneCommandStatus>() { MdmStandAloneCommandStatus.Completed, MdmStandAloneCommandStatus.Failed, MdmStandAloneCommandStatus.Canceled };

                    if (preparatoryCommand != null && !finalStatuses.Contains(preparatoryCommand.Status))
                    {
                        waitingForPreparatoryId = true;
                    }
                }

                if (!waitingForPreparatoryId)
                {
                    var hesCommand = CommandBuilder.Build(iscmd, defaultCmdSettings, UnitOfWork.Context);

                    var createdCommand = _repoCommands.Create(hesCommand, MdmCommandSource.Standalone);
                    _repoCommands.UpdateStandAloneCommandStatusInfo(iscmd.Id, MdmStandAloneCommandStatus.Created, null, MdmConstants.DefaultOperatorDescriptionForScheduler);

                    UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Created Hes command ({createdCommand.CleanId}) for stand-alone command ({iscmd.CleanId})"));

                }
                else
                {
                    if (saveWaitingForPreparatoryIdStatus)
                    {
                        _repoCommands.UpdateStandAloneCommandStatusInfo(iscmd.Id, MdmStandAloneCommandStatus.WaitingForLinkedCommandOutcome, null, MdmConstants.DefaultOperatorDescriptionForScheduler);

                        UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Updated stand-alone command ({iscmd.CleanId}) in Waiting for linked commadn outcome status"));
                    }
                    else
                    {
                        UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Skip stand-alone command ({iscmd.CleanId}) in Waiting for linked commadn outcome status"));
                    }
                }

                return Task.CompletedTask;
            };

            Func<List<string>, CancellationToken, Task> onFinishProcessing = (markers, ct) =>
            {
                UnmarkStandAloneCommands(markers, GetCompleteLogMessage);
                return Task.CompletedTask;
            };

            return ApplyStandardProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getDataToBeProcessed, onProcessItem, null, onFinishProcessing, cancellationToken);
        }

        private Task ProcessReceivedStandAloneCommandsAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"ProcessReceivedStandAloneCommands: {message}"; };

            Func<int, CancellationToken, Task<MarkedData<InternalCommandV1>>> getDataToBeProcessed = (maxItems, ct) =>
            {
                var searchSettings = new TrnSearchSettingsV1() { MaxItems = maxItems };

                var markedCommands = MarkCommands(MdmCommandStatus.Received, MdmCommandSource.Standalone, searchSettings);
                return Task.FromResult(markedCommands);
            };

            Func<InternalCommandV1, CancellationToken, Task> onProcessItem = (command, ct) =>
            {
                ProcessReceivedCommand(command);
                return Task.CompletedTask;
            };

            Func<List<string>, CancellationToken, Task> onFinishProcessing = (markers, ct) =>
            {
                UnmarkCommands(markers, GetCompleteLogMessage);
                return Task.CompletedTask;
            };

            return ApplyStandardProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getDataToBeProcessed, onProcessItem, null, onFinishProcessing, cancellationToken);
        }

        private async Task ProcessInProgressStandAloneCommandsAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            const string logPrefix = "ProcessInProgressStandAloneCommands";

            Func<Task, string, Task> SafeExecuteIfConnected = (doWork, methodName) =>
            {
                cancellationToken.ThrowIfCancellationRequested();
                try
                {
                    return doWork;
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex, $"Error while process {logPrefix}-{methodName}");
                    UnitOfWork.ThrowIfNotConnected();
                    return Task.CompletedTask;
                }
            };

            await SafeExecuteIfConnected(ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, (maxItems, ct) =>
                                        Task.FromResult(_repoCommands.MassiveUpdateForPendingStandAloneCommands(maxItems)), cancellationToken), nameof(_repoCommands.MassiveUpdateForPendingStandAloneCommands))
                .ConfigureAwait(false);

            await SafeExecuteIfConnected(ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, (maxItems, ct) =>
                                        Task.FromResult(_repoCommands.MassiveUpdateForEndedStandAloneCommands(maxItems)), cancellationToken), nameof(_repoCommands.MassiveUpdateForEndedStandAloneCommands))
                .ConfigureAwait(false);

            await SafeExecuteIfConnected(ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, (maxItems, ct) =>
                                        Task.FromResult(_repoCommands.MassiveUpdateForExpiredStandAloneCommands(maxItems)), cancellationToken), nameof(_repoCommands.MassiveUpdateForExpiredStandAloneCommands))
                .ConfigureAwait(false);
        }

        private void ProcessReceivedCommand(InternalCommandV1 command)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"ProcessReceivedCommand: CleanId {command.CleanId}: Source: {command.OutcomeContent?.Source}: {message}";
            };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Processing Content: {command?.OutcomeContent?.Raw}"));

            var outcomeInfo = GetCommandOutcomeInfo(command);

            command.Status = outcomeInfo.Status;
            command.ExecutionDate = outcomeInfo.ExecutionDate;

            SaveDataIfNeeded(command, outcomeInfo, GetCompleteLogMessage);

            if (command.Status == MdmCommandStatus.Failed)
            {
                command.FailureInfo = outcomeInfo.FailureInfo;
            }

            var processedCommandInfo = new InternalProcessedCommandInfoV1()
            {
                Id = command.Id,
                ExecutionDate = command.ExecutionDate,
                FailureInfo = command.FailureInfo,
                Status = command.Status,
            };

            _repoCommands.UpdateForProcessedCommandIfAllowed(processedCommandInfo);
        }

        private void SaveDataIfNeeded(InternalCommandV1 command, CommandOutcomeInfoV1 outcomeInfo, Func<string, string> getCompleteLogMessage)
        {
            if (outcomeInfo.Status == MdmCommandStatus.Completed)
            {
                var readings = outcomeInfo.Data?.Readings;
                var interruptions = outcomeInfo.Data?.ElectricInterruptions;

                SaveReadingsIfNeeded(readings, command, getCompleteLogMessage);

                SaveElectricInterruptionsIfNeeded(interruptions, command, getCompleteLogMessage);
            }
        }

        private void SaveReadingsIfNeeded(List<InternalReadingRawDataV1> readings, InternalCommandV1 command, Func<string, string> getCompleteLogMessage)
        {
            UnitOfWork.Logger.WriteDebug(getCompleteLogMessage($"Found {readings?.Count ?? 0} readings"));

            if (readings != null && readings.Count > 0)
            {
                foreach (InternalReadingRawDataV1 reading in readings)
                {
                    try
                    {
                        var commandReading = reading.ToDeviceReading(command.CompanyId, command.TargetId);

                        _repoReadings.Create(commandReading);
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex, getCompleteLogMessage($"Failed to import reading: {reading.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}"));
                        throw;
                    }
                }
            }
        }

        private void SaveElectricInterruptionsIfNeeded(List<ElectricInterruptionRawDataV1> interruptions, InternalCommandV1 command, Func<string, string> getCompleteLogMessage)
        {
            UnitOfWork.Logger.WriteDebug(getCompleteLogMessage($"Found {interruptions?.Count ?? 0} electric interruptions"));

            if (!interruptions.IsNullOrEmpty())
            {
                var iscmd = _repoCommands.LoadStandAloneCommandByHesCommandId(command.Id);
                var iintr = interruptions.ToInternalElectricInterruption(iscmd);

                var result = UnitOfWork.SupplyPointInformations.CreateForDataSet(iintr);

                int createdItems = result.Where(x => !x.Id.IsNullOrEmpty()).Count();

                UnitOfWork.Logger.WriteInfo(getCompleteLogMessage($"Saved {createdItems} of {iintr.Count()} electric interruptions"));
            }
        }

        public virtual async Task NotifyStandAloneCommandsOutcomeToRetiEnergiaV1Async(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"{nameof(NotifyStandAloneCommandsOutcomeToRetiEnergiaV1Async)}: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START Scheduler Instance"));

            maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);

            maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

            Func<string> getEipAuthToken = () => UnitOfWork.Framework.GetEipAuthToken();

            await NotifyStandAloneCommandsOutcomeToTerranovaWorkForceAsync(maxItemsPerIteration, maxIterations, cancellationToken, getEipAuthToken)
                    .ConfigureAwait(false);

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END Scheduler Instance"));
        }

        protected Task NotifyStandAloneCommandsOutcomeToTerranovaWorkForceAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken, Func<string> getEipAuthToken)
        {
            var token = getEipAuthToken();
            var filters = new MarkForProcessingStandAloneCommandV1Filters
            {
                Status = new TrnEnumArrayFilter<MdmStandAloneCommandStatus>(MdmStandAloneCommandStatus.Completed, MdmStandAloneCommandStatus.Failed, MdmStandAloneCommandStatus.Canceled),
                ErpCode = new TrnStringArrayFilter(MdmErpCode.TerranovaWorkForce),
                ErpCommunicationStatus = new TrnEnumArrayFilter<MdmCommandErpCommunicationStatus>(MdmCommandErpCommunicationStatus.New, MdmCommandErpCommunicationStatus.InProgress),
                LoadHesCommandInfo = true
            };

            Func<string, string> GetCompleteLogMessage = message => { return $"NotifyStandAloneCommandsOutcomeToTerranovaWorkForce: {message}"; };

            Dictionary<string, PluginCommunicationParameters> dictPluginParameters = new Dictionary<string, PluginCommunicationParameters>();
            PluginCommunicationParameters pluginParameters = null;

            Func<int, CancellationToken, Task<MarkedData<InternalStandAloneCommandV1>>> getDataToBeProcessed = (maxItems, ct) =>
            {
                UnitOfWork.Health.HealthInfo.UpdateLastExecutionIfExists(MdmHealthTaskExecutionKeys.NotifyStandaloneCommandsOutcomeTaskName);

                var searchSettings = new TrnSearchSettingsV1() { MaxItems = maxItems };

                var markedCommands = MarkForProcessingStandAloneCommands(filters, searchSettings);
                return Task.FromResult(markedCommands);
            };

            Func<InternalStandAloneCommandV1, CancellationToken, Task> onProcessItem = (command, ct) =>
            {
                string companyId = command.Company.Id;

                if (dictPluginParameters.ContainsKey(companyId))
                    pluginParameters = dictPluginParameters[companyId];
                else
                {
                    pluginParameters = LoadPluginCommunicationParameters(companyId, MdmErpCode.TerranovaWorkForce);
                    if (pluginParameters != null)
                        dictPluginParameters.Add(companyId, pluginParameters);
                }

                return NotifyStandAloneCommandOutcomeToTerranovaWorkForceAsync(token, pluginParameters, command, ct);
            };

            Func<List<string>, CancellationToken, Task> onFinishProcessing = (markers, ct) =>
             {
                 UnmarkStandAloneCommands(markers, GetCompleteLogMessage);
                 return Task.CompletedTask;
             };

            return ApplyStandardProcessingStrategyAsync<InternalStandAloneCommandV1>(maxItemsPerIteration, maxIterations, getDataToBeProcessed, onProcessItem, null, onFinishProcessing, cancellationToken);
        }

        private async Task NotifyStandAloneCommandOutcomeToTerranovaWorkForceAsync(string token, PluginCommunicationParameters pluginParameters, InternalStandAloneCommandV1 iscmd, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"NotifyStandAloneCommandOutcomeToTerranovaWorkForce: CleanId {iscmd.CleanId}: {message}";
            };

            var iscmdEx = new InternalStandAloneCommandExtendedV1();
            iscmdEx.Acquire(iscmd);

            InternalErpRequestNotificationOutcomeV1 notificationOutcome = null;

            if (pluginParameters == null)
            {
                string message = $"Could not find plugin parameters for Company Id {iscmd.Company.Id}";

                notificationOutcome = new InternalErpRequestNotificationOutcomeV1
                {
                    Result = MdmErpRequestNotificationResult.UnableToExecute,
                    FailureInfo = new FailureInfoV1
                    {
                        Code = MdmErpCommunicationErrorCode.CommunicationError,
                        Message = message
                    }
                };

                UnitOfWork.Logger.WriteError(GetCompleteLogMessage($"{message}"));
            }
            else
            {
                if (iscmdEx.HesCommand != null && iscmdEx.HesCommand.Status == MdmCommandStatus.Completed)
                    iscmdEx.OutcomeData = GetCommandOutcomeExtraData(iscmdEx.HesCommand?.OutcomeContent);

                notificationOutcome = await _repoTerranovaWorkForce.SendStandAloneCommandNotificationAsync(pluginParameters.ApiUrl, pluginParameters.EIPMode, token, iscmdEx, cancellationToken)
                                                .ConfigureAwait(false);
            }

            switch (notificationOutcome.Result)
            {
                case MdmErpRequestNotificationResult.Success:
                case MdmErpRequestNotificationResult.Failed:
                case MdmErpRequestNotificationResult.AttemptFailed:
                    {
                        int affectedRows = _repoCommands.UpdateStandAloneCommandErpCommunicationStatusInfo(iscmd.Id, notificationOutcome);
                        if (affectedRows == 0)
                        {
                            string message = $"Unable to update erp communication status, affected rows = {affectedRows}";
                            UnitOfWork.Logger.WriteError(GetCompleteLogMessage($"{message}"));
                        }
                    }
                    break;

                default:
                    {
                        string message = $"No erp communication info updates are needed, failure message = {notificationOutcome.FailureInfo?.Message}";
                        UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"{message}"));
                    }
                    break;
            }
        }

        private MarkedData<InternalCommandV1> MarkCommands(MdmCommandStatus commandStatus, MdmCommandSource source, TrnSearchSettingsV1 settings)
        {
            string processingMarker = GetNewProcessingMarker();

            var filters = new MarkForProcessingCommandV1Filters()
            {
                Source = new TrnEnumArrayFilter<MdmCommandSource>(source),
                Status = new TrnEnumArrayFilter<MdmCommandStatus>(commandStatus),
            };

            var markedCommmands = new MarkedData<InternalCommandV1>() { Marker = processingMarker };

            markedCommmands.Items = _repoCommands.MarkGenericCommandsForProcessing(processingMarker, filters, settings);

            UnitOfWork.Logger.WriteDebug($"Marked for processing with tag \"{processingMarker}\" {markedCommmands.Items?.Count()} commands");

            return markedCommmands;
        }

        private MarkedData<InternalStandAloneCommandV1> MarkForProcessingStandAloneCommands(MarkForProcessingStandAloneCommandV1Filters filters, TrnSearchSettingsV1 settings)
        {
            string processingMarker = GetNewProcessingMarker();

            var markedItems = new MarkedData<InternalStandAloneCommandV1>() { Marker = processingMarker };
            markedItems.Items = _repoCommands.MarkStandAloneCommandsForProcessing(processingMarker, filters, settings);
            UnitOfWork.Logger.WriteDebug($"Marked for processing with tag \"{processingMarker}\" {markedItems.Items?.Count()} stand-alone commands");

            return markedItems;
        }

        private MarkedInfo MarkStandAloneCommands(MarkStandAloneCommandV1Filters filters, TrnSearchSettingsV1 settings)
        {
            string processingMarker = GetNewProcessingMarker();

            var markedInfo = new MarkedInfo { Marker = processingMarker };
            markedInfo.ItemsCount = _repoCommands.MarkStandAloneCommands(processingMarker, filters, settings);
            UnitOfWork.Logger.WriteDebug($"Marked with tag \"{processingMarker}\" {markedInfo.ItemsCount} stand-alone commands");

            return markedInfo;
        }

        private void CleanupMarkedStandAloneCommands()
        {
            string cleanupTag = GetCleanupProcessingMarker();

            int cleanedUpCommands = _repoCommands.UnmarkStandAloneCommandsForCleanup(cleanupTag);

            if (cleanedUpCommands > 0)
                UnitOfWork.Logger.WriteDebug($"Removed processing markers older than \"{cleanupTag}\" for {cleanedUpCommands} Stand-alone commands");
        }

        private void CleanupMarkedGenericCommands()
        {
            string cleanupTag = GetCleanupProcessingMarker();

            int cleanedUpCommands = _repoCommands.UnmarkGenericCommandsForCleanup(cleanupTag);

            if (cleanedUpCommands > 0)
                UnitOfWork.Logger.WriteDebug($"Removed processing markers older than \"{cleanupTag}\" for {cleanedUpCommands} Generic commands");
        }

        public Task UnmarkStandAloneAndGenericCommandsForCleanupAsync(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                CleanupMarkedStandAloneCommands();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
            }

            try
            {
                CleanupMarkedGenericCommands();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
            }

            return Task.CompletedTask;
        }

        private void UnmarkStandAloneCommands(List<string> tags, Func<string, string> logMessage)
        {
            if (tags.IsNullOrEmpty())
                return;

            int unmarkedItems = _repoCommands.UnmarkStandAloneCommands(tags);

            if (unmarkedItems > 0)
                UnitOfWork.Logger.WriteDebug(logMessage($"Removed {tags.Count} processing markers for {unmarkedItems} stand-alone commands"));
        }

        private void UnmarkCommands(List<string> tags, Func<string, string> logMessage)
        {
            int unmarkedItems = _repoCommands.UnmarkGenericCommands(tags);

            if (unmarkedItems > 0)
                UnitOfWork.Logger.WriteDebug(logMessage($"Removed {tags.Count} processing markers for {unmarkedItems} commands"));
        }

        public async Task SendCommandsToTerranovaHesAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"SendCommandsToTerranovaHes: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

            maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);

            maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

            cancellationToken.ThrowIfCancellationRequested();

            await SendWorkOrderCommandsToTerranovaHesAsync(maxItemsPerIteration, maxIterations, GetCompleteLogMessage, cancellationToken)
                .ConfigureAwait(false);

            cancellationToken.ThrowIfCancellationRequested();

            await SendStandAloneCommandsToTerranovaHesAsync(maxItemsPerIteration, maxIterations, GetCompleteLogMessage, cancellationToken)
                .ConfigureAwait(false);

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
        }

        private async Task SendWorkOrderCommandsToTerranovaHesAsync(int maxItemsPerIteration, int maxIterations, Func<string, string> GetParentLogMessage, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return GetParentLogMessage($"WorkOrderCommands: {message}"); };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

            cancellationToken.ThrowIfCancellationRequested();

            const MdmCommandSource commandSource = MdmCommandSource.WorkOrder;

            Func<int, CancellationToken, Task<MarkedData<InternalCommandHesV1>>> getDataToBeProcessed = (maxItems, ct) =>
            {
                string marker = GetNewProcessingMarker();
                var markedItems = _repoCommands.MarkWorkOrderCommandsToSend(marker, MdmHesPluginKind.Terranova, null, null, null, null, false, maxItems);

                var markedData = new MarkedData<InternalCommandHesV1>() { Items = markedItems, Marker = marker };
                return Task.FromResult(markedData);
            };

            Func<MarkedData<InternalCommandHesV1>, CancellationToken, Task> onProcessData = (markedData, ct) =>
            {
                return SendMarkedCommandsToTerranovaHesAsync(markedData, commandSource, GetCompleteLogMessage, ct);
            };

            Func<CancellationToken, Task> onFinishWithoutDataToBeProcessed = ct =>
            {
                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"No commands to send!"));
                return Task.CompletedTask;
            };

            Func<List<string>, CancellationToken, Task> onFinishProcessing = (markers, ct) =>
            {
                _repoCommands.Unmark(commandSource, markers);
                return Task.CompletedTask;
            };

            await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getDataToBeProcessed, onProcessData, onFinishWithoutDataToBeProcessed, onFinishProcessing, cancellationToken)
                .ConfigureAwait(false);


            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
        }

        private async Task SendStandAloneCommandsToTerranovaHesAsync(int maxItemsPerIteration, int maxIterations, Func<string, string> GetParentLogMessage, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return GetParentLogMessage($"StandAloneCommands: {message}"); };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

            cancellationToken.ThrowIfCancellationRequested();

            const MdmCommandSource commandSource = MdmCommandSource.Standalone;

            Func<int, CancellationToken, Task<MarkedData<InternalCommandHesV1>>> getDataToBeProcessed = (maxItems, ct) =>
            {
                string marker = GetNewProcessingMarker();
                var markedItems = _repoCommands.MarkStandAloneCommandsToSend(marker, MdmHesPluginKind.Terranova, null, maxItems);

                var markedData = new MarkedData<InternalCommandHesV1>() { Items = markedItems, Marker = marker };
                return Task.FromResult(markedData);
            };

            Func<MarkedData<InternalCommandHesV1>, CancellationToken, Task> onProcessData = (markedData, ct) =>
            {
                return SendMarkedCommandsToTerranovaHesAsync(markedData, commandSource, GetCompleteLogMessage, ct);
            };

            Func<CancellationToken, Task> onFinishWithoutDataToBeProcessed = ct =>
            {
                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"No commands to send!"));
                return Task.CompletedTask;
            };

            Func<List<string>, CancellationToken, Task> onFinishProcessing = (markers, ct) =>
            {
                _repoCommands.Unmark(commandSource, markers);
                return Task.CompletedTask;
            };

            await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getDataToBeProcessed, onProcessData, onFinishWithoutDataToBeProcessed, onFinishProcessing, cancellationToken)
                .ConfigureAwait(false);


            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
        }

        private void FillMainInfo(ISentCommandMainInfoV1 mi, QueueCommandV1 qc)
        {
            mi.Id = qc.Command.Id;
            mi.FailureInfo = qc.EnqueuingResponse.FailureInfo;
            mi.RequestContent = qc.EnqueuingResponse.RequestContent;
            mi.RequestDate = qc.EnqueuingResponse.RequestSentDate;
            mi.ResponseContent = qc.EnqueuingResponse.RequestAnswerContent;
            mi.ResponseDate = qc.EnqueuingResponse.RequestAnswerDate;
        }

        private void FillInfo(ISentCommandInfoV1 mi, QueueCommandV1 qc)
        {
            FillMainInfo(mi, qc);

            mi.Ticket = qc.Command.HesTicket ?? qc.EnqueuingResponse.HesTicket;
            mi.TicketGroup = qc.Command.HesTicketForGroup ?? qc.EnqueuingResponse.HesTicketForGroup;
            mi.OutcomeContent = qc.EnqueuingResponse.OutcomeContent;
            mi.OutcomeDate = qc.EnqueuingResponse.OutcomeDate;
        }

        private Tuple<List<QueueCommandV1>, List<InternalSentCommandInfoV1>> BuildDataForSuccessfullySentCommands(List<QueueCommandV1> queueCommands)
        {
            var sentQueue = queueCommands.Where(x => x.EnqueuingResponse.Status == MdmCommandRequestedStatus.Completed || x.EnqueuingResponse.Status == MdmCommandRequestedStatus.Delivered).ToList();
            var sentItems = sentQueue.Select(y =>
            {
                var cmi = new InternalSentCommandInfoV1()
                {
                    Status = y.EnqueuingResponse.Status == MdmCommandRequestedStatus.Completed ? MdmCommandStatus.Received : MdmCommandStatus.Pending,
                };

                FillInfo(cmi, y);

                return cmi;
            }).ToList();

            return new Tuple<List<QueueCommandV1>, List<InternalSentCommandInfoV1>>(sentQueue, sentItems);
        }

        private Tuple<List<QueueCommandV1>, List<InternalSentCommandInfoV1>> BuildDataForRejectedCommands(List<QueueCommandV1> queueCommands)
        {
            var rejectedQueue = queueCommands.Where(x => x.EnqueuingResponse.Status == MdmCommandRequestedStatus.Failed).ToList();
            var rejectedItems = rejectedQueue.Select(y =>
            {
                var cmi = new InternalSentCommandInfoV1()
                {
                    Status = MdmCommandStatus.Failed,
                };

                FillInfo(cmi, y);

                return cmi;
            }).ToList();

            return new Tuple<List<QueueCommandV1>, List<InternalSentCommandInfoV1>>(rejectedQueue, rejectedItems);
        }

        private Tuple<List<QueueCommandV1>, List<InternalUndeliveredCommandInfoV1>> BuildDataForUndeliveredCommands(List<QueueCommandV1> queueCommands)
        {
            var undeliveredQueue = queueCommands.Where(x => x.EnqueuingResponse.Status == null).ToList();
            var undeliveredItems = undeliveredQueue.Select(y =>
            {
                var ui = new InternalUndeliveredCommandInfoV1();

                FillMainInfo(ui, y);

                return ui;
            }).ToList();

            return new Tuple<List<QueueCommandV1>, List<InternalUndeliveredCommandInfoV1>>(undeliveredQueue, undeliveredItems);
        }

        private void CreateWorkOrderLogsForSentItemsToTerranovaHesIfNeeded(List<QueueCommandV1> qcItems)
        {
            if (!qcItems.IsNullOrEmpty())
                qcItems.ForEach(x => CreateWorkOrderLogsForSentItemToTerranovaHesIfNeeded(x));
        }

        public List<InternalWorkOrderLogV1> CreateWorkOrderLogsForSentItemToTerranovaHesIfNeeded(QueueCommandV1 qc)
        {
            Func<WorkOrderFailureInfoV1, InternalWorkOrderLogV1> buildForUndelivered = (failureInfo) =>
            {
                var woLog = InternalWorkOrderLogV1.Create(MdmWorkOrderPhaseKind.RequestSent, qc.Command.Code, qc.Command.WorkOrder.Id, DateTime.Now, null, MdmWorkOrderSoftwareCode.Tamm, MdmWorkOrderSoftwareCode.HesGeneric, false, failureInfo, MdmConstants.DefaultOperatorDescriptionForScheduler);
                return woLog;
            };

            Func<InternalWorkOrderLogV1> buildForSent = () =>
            {
                var woLog = InternalWorkOrderLogV1.Create(MdmWorkOrderPhaseKind.RequestSent, qc.Command.Code, qc.Command.WorkOrder.Id, DateTime.Now, null, MdmWorkOrderSoftwareCode.Tamm, MdmWorkOrderSoftwareCode.HesGeneric, true, null, MdmConstants.DefaultOperatorDescriptionForScheduler);
                return woLog;
            };

            Func<WorkOrderFailureInfoV1, InternalWorkOrderLogV1> buildForRejected = (failureInfo) =>
            {
                var woLog = InternalWorkOrderLogV1.Create(MdmWorkOrderPhaseKind.OutcomeReceived, qc.Command.Code, qc.Command.WorkOrder.Id, DateTime.Now, null, MdmWorkOrderSoftwareCode.HesGeneric, MdmWorkOrderSoftwareCode.Tamm, false, failureInfo, MdmConstants.DefaultOperatorDescriptionForScheduler);
                return woLog;
            };

            var createdItems = new List<InternalWorkOrderLogV1>();

            if (qc != null && qc.Command != null && qc.Command.WorkOrder != null && !qc.Command.WorkOrder.Id.IsNullOrEmpty() && qc.EnqueuingResponse != null)
            {
                var failureInfo = new WorkOrderFailureInfoV1()
                {
                    Code = qc.EnqueuingResponse.FailureInfo?.Code,
                    Message = qc.EnqueuingResponse.FailureInfo?.Message,
                };

                if (qc.EnqueuingResponse.Status == null)
                {
                    var woLog = buildForUndelivered(failureInfo);
                    var item = UnitOfWork.Telemanagement.WorkOrder.SafeCreateLog(woLog);
                    if (item != null)
                        createdItems.Add(item);
                }
                else
                {
                    if (qc.EnqueuingResponse.Status == MdmCommandRequestedStatus.Delivered || qc.EnqueuingResponse.Status == MdmCommandRequestedStatus.Completed)
                    {
                        var woLog = buildForSent();
                        var item = UnitOfWork.Telemanagement.WorkOrder.SafeCreateLog(woLog);
                        if (item != null)
                            createdItems.Add(item);
                    }
                    else
                    {
                        var woSentLog = buildForSent();
                        var item1 = UnitOfWork.Telemanagement.WorkOrder.SafeCreateLog(woSentLog);
                        if (item1 != null)
                            createdItems.Add(item1);

                        var woRejectedLog = buildForRejected(failureInfo);
                        var item2 = UnitOfWork.Telemanagement.WorkOrder.SafeCreateLog(woRejectedLog);
                        if (item2 != null)
                            createdItems.Add(item2);
                    }
                }
            }

            return createdItems;
        }

        private Task SendMarkedCommandsToTerranovaHesAsync(MarkedData<InternalCommandHesV1> markedData, MdmCommandSource commandSource, Func<string, string> GetCompleteLogMessage, CancellationToken ct)
        {
            if (!markedData.Items.IsNullOrEmpty())
            {
                var markedItems = markedData.Items;
                var markedCommandsGroupByPluginId = markedItems.GroupBy(tt => tt.HesPluginId);

                List<QueueCommandV1> queueCommands = new();

                foreach (var markedCommandsForPluginId in markedCommandsGroupByPluginId)
                {
                    var plugin = UnitOfWork.Masterfiles.LoadHesPlugin(markedCommandsForPluginId.Key);

                    ICommandV1HesRepository commandRepository = null;
                    try
                    {
                        commandRepository = CommandV1HesResolver.LoadHesCommandV1Repository(plugin, UnitOfWork);
                    }
                    catch (Exception ex)
                    {
                        string message = plugin == null ? "Unable to resolve plugin: IS NULL!!" : $"Unable to resolve plugin id {plugin.Id} and kind {plugin.Kind}";
                        message += $" Unable to send {markedCommandsForPluginId.Count()} commands";
                        UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage(message));
                        continue;
                    }

                    ct.ThrowIfCancellationRequested();

                    queueCommands = commandRepository.EnqueueForDataset(markedCommandsForPluginId.ToList(), markedData.Marker, plugin.PrimaryAddressFeatures);

                    var successfullySentData = BuildDataForSuccessfullySentCommands(queueCommands);
                    var undeliveredData = BuildDataForUndeliveredCommands(queueCommands);
                    var rejectedData = BuildDataForRejectedCommands(queueCommands);

                    Action<int, int> LogBulkUpdateOperation = (expected, affected) =>
                    {
                        if (expected != affected)
                            UnitOfWork.Logger.WriteWarning($"Something went wrong: update only {affected} of total {expected} commands!", TerranovaHesLogTags.EnqueueCommand);
                        else
                            UnitOfWork.Logger.WriteInfo($"Update {affected}/{expected} commands", TerranovaHesLogTags.EnqueueCommand);
                    };
                    int affectedItems = 0;

                    if (successfullySentData != null && !successfullySentData.Item2.IsNullOrEmpty())
                    {
                        affectedItems = _repoCommands.BulkUpdateForSentCommandsIfAllowed(commandSource, successfullySentData.Item2, true);

                        if (commandSource == MdmCommandSource.WorkOrder)
                            CreateWorkOrderLogsForSentItemsToTerranovaHesIfNeeded(successfullySentData.Item1);

                        LogBulkUpdateOperation(successfullySentData.Item2.Count, affectedItems);
                    }

                    if (undeliveredData != null && !undeliveredData.Item2.IsNullOrEmpty())
                    {
                        affectedItems = _repoCommands.BulkUpdateForUndeliveredCommandsIfAllowed(commandSource, undeliveredData.Item2, false);

                        if (commandSource == MdmCommandSource.WorkOrder)
                            CreateWorkOrderLogsForSentItemsToTerranovaHesIfNeeded(undeliveredData.Item1);

                        LogBulkUpdateOperation(undeliveredData.Item2.Count, affectedItems);
                    }

                    if (rejectedData != null && !rejectedData.Item2.IsNullOrEmpty())
                    {
                        affectedItems = _repoCommands.BulkUpdateForSentCommandsIfAllowed(commandSource, rejectedData.Item2, true);

                        if (commandSource == MdmCommandSource.WorkOrder)
                            CreateWorkOrderLogsForSentItemsToTerranovaHesIfNeeded(rejectedData.Item1);

                        LogBulkUpdateOperation(rejectedData.Item2.Count, affectedItems);
                    }
                }
            }

            return Task.CompletedTask;
        }

    }
}