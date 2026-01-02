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
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.Massive;
using Terranova.EIP.Plugin.MDM.Abstractions.VirtualService;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders
{
    public partial class WorkOrderV1Service
    {
        private const int DefaultMinutesThresholdForCleanInProgressEmptyMassiveWorkOrder = 120;
        private const int DefaultMinutesThresholdForProcessingInProgressMassiveWorkOrder = 5;
        private const int DefaultMaxItemsForProcessingInProgressMassiveWorkOrder = 1;

        private async Task ProcessInProgressMassiveWorkForceWorkOrdersAsync(int maxItemsPerIteration, CancellationToken cancellationToken)
        {
            Func<InternalMassiveWorkOrderV1, string, string> GetCompleteLogMessage = (imwo, message) =>
            {
                var imwoDetails = imwo != null ? $"( {imwo.CleanId} )" : "";
                return $"ProcessInProgressMassiveWorkForceWorkOrders:{imwoDetails} Message: {message}";
            };

            Func<string, string> GetLogMessage = (message) =>
            {
                return GetCompleteLogMessage(null, message);
            };

            Func<InternalWorkOrderV1, string, string> GetCompleteWorkOrderLogMessage = (iwo, message) =>
            {
                var iwoDetails = iwo != null ? $"( {iwo.CleanId} )" : "";
                return $"ProcessInProgressMassiveWorkForceWorkOrders:{iwoDetails} Message: {message}";
            };

            var massiveFilters = new InternalMassiveWorkOrderV1Filters();
            massiveFilters.Status = new TrnEnumFilter<MdmMassiveWorkOrderStatus>(MdmMassiveWorkOrderStatus.InProgress);
            massiveFilters.ExecutionMode = new TrnEnumArrayFilter<MdmWorkOrderExecutionMode>(MdmWorkOrderExecutionMode.WorkForce);

            var imwoItems = _repoMassiveWorkOrders.Search(massiveFilters, new TrnSearchSettingsV1());

            int imwoCount = imwoItems?.Count() ?? 0;

            UnitOfWork.Logger.WriteDebug(GetLogMessage($"found {imwoCount} in progress massive work orders"));

            if (imwoItems != null && imwoItems.Count > 0)
            {
                List<string> processingMarkers = new List<string>();

                foreach (InternalMassiveWorkOrderV1 imwo in imwoItems)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    var filters = new WorkOrderV1Filters();
                    filters.Status = new TrnEnumArrayFilter<MdmWorkOrderStatus>(MdmWorkOrderStatus.InProgress);
                    filters.RequestMacroPhaseStatus = new TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus>(MdmWorkOrderMacroPhaseStatus.Completed);
                    filters.ExecutionMacroPhaseStatus = new TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus>(MdmWorkOrderMacroPhaseStatus.New, MdmWorkOrderMacroPhaseStatus.InProgress);
                    filters.ExecutionMode = new TrnEnumArrayFilter<MdmWorkOrderExecutionMode>(MdmWorkOrderExecutionMode.WorkForce);
                    filters.MassiveWorkOrderId = new TrnStringFilter(imwo.Id);

                    Func<int, CancellationToken, Task<MarkedData<InternalWorkOrderV1>>> getDataToBeProcessed = (maxItems, ct) =>
                    {
                        var searchSettings = new TrnSearchSettingsV1() { MaxItems = maxItems };

                        var markedWorkOrders = MarkWorkOrders(filters, searchSettings);
                        return Task.FromResult(markedWorkOrders);
                    };

                    Func<InternalWorkOrderV1, CancellationToken, Task> onProcessItem = (iwo, ct) =>
                    {
                        ApplyStandardProcessingStrategyForInProgressWorkOrder(iwo, GetCompleteWorkOrderLogMessage);
                        return Task.CompletedTask;
                    };

                    Func<CancellationToken, Task> onFinishWithoutDataToBeProcessed = ct =>
                    {
                        UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage(imwo, "No work orders in progress found! Exiting..."));
                        return Task.CompletedTask;
                    };

                    Func<List<string>, CancellationToken, Task> onFinishProcessing = (markers, ct) =>
                    {
                        processingMarkers.AddRange(markers);
                        return Task.CompletedTask;
                    };

                    await ApplyCompletedProcessingStrategyAsync(maxItemsPerIteration, getDataToBeProcessed, onProcessItem, onFinishWithoutDataToBeProcessed, onFinishProcessing, cancellationToken)
                        .ConfigureAwait(false);
                }

                cancellationToken.ThrowIfCancellationRequested();

                UnmarkWorkOrders(processingMarkers, GetLogMessage);
            }
        }

        [Obsolete]
        public void ApplyTerranovaMassiveWorkOrdersValidationStrategy(CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"ApplyTerranovaMassiveWorkOrdersValidationStrategy: {message}";
            };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START massive validation"));

            try
            {
                var code = new TrnEnumArrayFilter<MdmInternalWorkOrderCode>(MdmInternalWorkOrderCode.Installation, MdmInternalWorkOrderCode.EmergencySubstitution, MdmInternalWorkOrderCode.HesUpdate, MdmInternalWorkOrderCode.UnplannedSubstitution) { Mode = TrnFilterMode.NotEqual };

                _repoWorkOrders.TerranovaMassiveWorkOrdersSupplyPointMeterCoherenceValidation(code);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(GetCompleteLogMessage($"Error: {ex.Message}"));
            }

            try
            {
                var code = new TrnEnumArrayFilter<MdmInternalWorkOrderCode>(MdmInternalWorkOrderCode.Installation, MdmInternalWorkOrderCode.EmergencySubstitution, MdmInternalWorkOrderCode.UnplannedSubstitution);

                _repoWorkOrders.TerranovaMassiveWorkOrdersSupplyPointValidation(code);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(GetCompleteLogMessage($"Error: {ex.Message}"));
            }

            var filtersMassiveWo = new InternalMassiveWorkOrderV1Filters()
            {
                Status = new TrnEnumFilter<MdmMassiveWorkOrderStatus>(MdmMassiveWorkOrderStatus.InProgress),
                Code = new TrnStringArrayFilter(MdmWorkOrderCode.HesUpdate),
            };

            var massiveWorkOrders = _repoMassiveWorkOrders.Search(filtersMassiveWo, new TrnSearchSettingsV1());

            if (massiveWorkOrders != null)
                foreach (var imwo in massiveWorkOrders)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    var content = WorkOrderContentV1Extensions.DeserializeWorkOrderContent(imwo.Service, imwo.Code, imwo.ExternalContent.RequestBaseInfo.Content, UnitOfWork.Context);
                    switch (imwo.Service)
                    {
                        case MdmServiceKind.Electric:
                            {
                                var specializedContent = (WorkOrderHesUpdateElectricContentExtendedV1)content;
                                if (specializedContent.Command?.Code == MdmCommandCode.RemoveDeviceFromHes)
                                    _repoWorkOrders.TerranovaMassiveWorkOrdersSupplyPointValidation(null, imwo.Id);
                                else
                                    _repoWorkOrders.TerranovaMassiveWorkOrdersSupplyPointMeterCoherenceValidation(null, imwo.Id);
                            }
                            break;
                        default:
                            continue;
                    }
                }

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END massive validation"));
        }

        private async Task ApplyRemoteMassiveDataReadingWorkOrderBuildCommandsStrategyAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Dictionary<string, DefaultWorkOrderCommandSettingsV1> dictCmdSettings = new Dictionary<string, DefaultWorkOrderCommandSettingsV1>();

            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"ApplyRemoteMassiveDataReadingWorkOrderBuildCommandsStrategy: {message}";
            };

            if (maxItemsPerIteration > MdmConstants.DefaultMaxBulkInsertItems)
                maxItemsPerIteration = MdmConstants.DefaultMaxBulkInsertItems;


            var filtersMassiveWo = new InternalMassiveWorkOrderV1Filters()
            {
                Status = new TrnEnumFilter<MdmMassiveWorkOrderStatus>(MdmMassiveWorkOrderStatus.InProgress),
                Code = new TrnStringArrayFilter(MdmWorkOrderCode.DataReading),
                ExecutionMode = new TrnEnumArrayFilter<MdmWorkOrderExecutionMode>(MdmWorkOrderExecutionMode.Remote),
            };

            cancellationToken.ThrowIfCancellationRequested();

            var massiveWorkOrders = _repoMassiveWorkOrders.Search(filtersMassiveWo, new TrnSearchSettingsV1());

            foreach (var imwo in massiveWorkOrders)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var executionStrategyCode = ExtractExecutionStrategyCode(imwo.Service, imwo.Code, imwo.ExternalContent.RequestBaseInfo.Content);
                var content = WorkOrderContentV1Extensions.DeserializeWorkOrderContent(imwo.Service, imwo.Code, imwo.ExternalContent.RequestBaseInfo.Content, UnitOfWork.Context);

                var filtersWo = new WorkOrderV1Filters();
                filtersWo.RequestMacroPhaseStatus = new TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus>(MdmWorkOrderMacroPhaseStatus.Completed);
                filtersWo.ExecutionMacroPhaseStatus = new TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus>(MdmWorkOrderMacroPhaseStatus.Disabled);
                filtersWo.Status = new TrnEnumArrayFilter<MdmWorkOrderStatus>(MdmWorkOrderStatus.New);
                filtersWo.Code = new TrnStringArrayFilter(MdmWorkOrderCode.DataReading);
                filtersWo.MassiveWorkOrderId = new TrnStringFilter(imwo.Id);
                filtersWo.ExecutionMode = new TrnEnumArrayFilter<MdmWorkOrderExecutionMode>(MdmWorkOrderExecutionMode.Remote);

                Func<int, CancellationToken, Task<MarkedData<InternalWorkOrderV1>>> getDataToBeProcessed = (maxItems, ct) =>
                {
                    var searchSettings = new TrnSearchSettingsV1() { MaxItems = maxItems };

                    var markedWorkOrders = MarkWorkOrders(filtersWo, searchSettings);
                    return Task.FromResult(markedWorkOrders);
                };

                Func<MarkedData<InternalWorkOrderV1>, CancellationToken, Task> onProcessData = (markedData, ct) =>
                {
                    string marker = markedData.Marker;
                    var markedItems = markedData.Items;

                    if (executionStrategyCode == MdmWorkOrderExecutionStrategyCode.RetrieveDataFromStorageOrDefault)
                    {
                        var readingFilters = BuildReadingFiltersForDataReadingWorkOrder(imwo.Service, imwo.StartDate, imwo.DueDate, imwo.ExternalContent.RequestBaseInfo.Content);
                        readingFilters.Service = new TrnEnumFilter<MdmServiceKind>(imwo.Service);

                        int affectedItems = _repoWorkOrders.MassiveUpdateOfRemoteDataReadingWorkOrderByReadingsInStorage(marker, readingFilters);

                        if (affectedItems > 0)
                        {
                            var filtersIWo = new InternalWorkOrderV1Filters()
                            {
                                ProcessingMarker = new TrnStringFilter(marker),
                                Status = new TrnEnumArrayFilter<MdmWorkOrderStatus>(MdmWorkOrderStatus.New),
                                Code = new TrnStringArrayFilter(MdmWorkOrderCode.DataReading),
                            };

                            markedItems = _repoWorkOrders.Search(filtersIWo, new TrnSearchSettingsV1());
                        }
                    }

                    if (markedItems != null && markedItems.Count() > 0)
                    {
                        List<InternalCommandV1> builtCommands = new List<InternalCommandV1>();
                        List<InternalWorkOrderStatusInfoV1> woStatusInfo = new List<InternalWorkOrderStatusInfoV1>();

                        foreach (InternalWorkOrderV1 iwo in markedItems)
                        {
                            ct.ThrowIfCancellationRequested();

                            dictCmdSettings = UpdateCompanySettingsIfNeeded(iwo.Company.Id, dictCmdSettings);
                            var defaultCmdSettings = dictCmdSettings.ContainsKey(iwo.Company.Id) ? dictCmdSettings[iwo.Company.Id] : new DefaultWorkOrderCommandSettingsV1();

                            ct.ThrowIfCancellationRequested();

                            try
                            {
                                var command = BuildDefaultCommandForMassiveRemoteWorkOrder(iwo, defaultCmdSettings, null);
                                command.Status = MdmCommandStatus.New;

                                builtCommands.Add(command);

                                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Build remote data reading command {command.CleanId}"));

                                iwo.SetExecutionStatus(MdmWorkOrderMacroPhaseStatus.New);
                                iwo.SetStatus(MdmWorkOrderStatus.InProgress);
                            }
                            catch (Exception ex)
                            {
                                UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage($"Unable to create commands for work order ({iwo.CleanId})"));

                                iwo.SetFinalStatus(MdmWorkOrderStatus.Failed);
                                iwo.FailureInfo = new WorkOrderFailureInfoV1() { Code = MdmWorkOrderErrorCode.CommandCreationFailed, Message = ex.Message };
                                iwo.SetExecutionStatus(MdmWorkOrderMacroPhaseStatus.Failed);
                                iwo.SetCommunicationStatusIfApplicable(MdmWorkOrderMacroPhaseStatus.New);
                            }

                            woStatusInfo.Add(iwo.ToInternalWorkOrderStatusInfoV1(MdmConstants.DefaultOperatorDescriptionForScheduler));

                            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Processing completed for work order ({iwo.CleanId})"));
                        }

                        ct.ThrowIfCancellationRequested();

                        BulkCreateCommandsWithDegradeIfNeeded(builtCommands, GetCompleteLogMessage);

                        _repoWorkOrders.BulkUpdateStatusInfo(woStatusInfo);
                    }

                    return Task.CompletedTask;
                };

                Func<CancellationToken, Task> onFinishWithoutDataToBeProcessed = ct =>
                {
                    UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("No new work orders found! Exiting..."));
                    return Task.CompletedTask;
                };

                Func<List<string>, CancellationToken, Task> onFinishProcessing = (markers, ct) =>
                {
                    UnmarkWorkOrders(markers, GetCompleteLogMessage);
                    return Task.CompletedTask;
                };

                await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getDataToBeProcessed, onProcessData, onFinishWithoutDataToBeProcessed, onFinishProcessing, cancellationToken)
                    .ConfigureAwait(false);
            }
        }

        private void BulkCreateCommandsWithDegradeIfNeeded(List<InternalCommandV1> builtCommands, Func<string, string> GetCompleteLogMessage)
        {
            try
            {
                _repoCommands.BulkCreate(builtCommands);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage($"Error in bulk create commands"));

                UnitOfWork.ThrowIfNotConnected();

                foreach (var command in builtCommands)
                {
                    try
                    {
                        _repoCommands.Create(command);
                    }
                    catch (Exception exi)
                    {
                        UnitOfWork.Logger.WriteError(exi, GetCompleteLogMessage($"Error in create single command strategy"));

                        UnitOfWork.ThrowIfNotConnected();
                    }
                }
            }
        }

        private Dictionary<string, DefaultWorkOrderCommandSettingsV1> UpdateCompanySettingsIfNeeded(string companyId, Dictionary<string, DefaultWorkOrderCommandSettingsV1> dictCmdSettings)
        {
            if (!dictCmdSettings.ContainsKey(companyId))
            {
                var companySettings = _repoSwSettings.SearchForCompanyDefaultWorkOrderCommandSettings(companyId);
                if (companySettings != null)
                    dictCmdSettings.Add(companyId, companySettings);
            }

            return dictCmdSettings;
        }

        private Task ApplyRemoteMassiveStandardWorkOrderBuildCommandsStrategyAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Dictionary<string, DefaultWorkOrderCommandSettingsV1> dictCmdSettings = new Dictionary<string, DefaultWorkOrderCommandSettingsV1>();
            Dictionary<string, MdmHesPluginKind?> dictHesPluginKind = new Dictionary<string, MdmHesPluginKind?>();

            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"ApplyRemoteMassiveStandardWorkOrderBuildCommandsStrategyAsync: {message}";
            };

            if (maxItemsPerIteration > MdmConstants.DefaultMaxBulkInsertItems)
                maxItemsPerIteration = MdmConstants.DefaultMaxBulkInsertItems;

            WorkOrderV1Filters filters = new WorkOrderV1Filters
            {
                RequestMacroPhaseStatus = new TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus>(MdmWorkOrderMacroPhaseStatus.Completed),
                ExecutionMacroPhaseStatus = new TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus>(MdmWorkOrderMacroPhaseStatus.Disabled),
                Status = new TrnEnumArrayFilter<MdmWorkOrderStatus>(MdmWorkOrderStatus.New),
                Code = new TrnStringArrayFilter(MdmWorkOrderCode.DataReading) { Mode = TrnFilterMode.NotEqual },
                MassiveWorkOrderId = new TrnStringFilter() { Mode = TrnFilterMode.NotNull },
                ExecutionMode = new TrnEnumArrayFilter<MdmWorkOrderExecutionMode>(MdmWorkOrderExecutionMode.Remote)
            };

            Func<int, CancellationToken, Task<MarkedData<InternalWorkOrderV1>>> getDataToBeProcessed = (maxItems, ct) =>
            {
                var searchSettings = new TrnSearchSettingsV1() { MaxItems = maxItems };

                var markedWorkOrders = MarkWorkOrders(filters, searchSettings);
                return Task.FromResult(markedWorkOrders);
            };

            Func<MarkedData<InternalWorkOrderV1>, CancellationToken, Task> onProcessData = (markedData, ct) =>
            {
                List<InternalCommandV1> builtCommands = new List<InternalCommandV1>();
                List<InternalWorkOrderStatusInfoV1> woStatusInfo = new List<InternalWorkOrderStatusInfoV1>();

                foreach (InternalWorkOrderV1 iwo in markedData.Items)
                {
                    ct.ThrowIfCancellationRequested();

                    try
                    {
                        dictCmdSettings = UpdateCompanySettingsIfNeeded(iwo.Company.Id, dictCmdSettings);
                        var defaultCmdSettings = dictCmdSettings.ContainsKey(iwo.Company.Id) ? dictCmdSettings[iwo.Company.Id] : new DefaultWorkOrderCommandSettingsV1();

                        MdmHesPluginKind? hesPlugin = null;
                        if (!iwo.MassiveWorkOrderId.IsNullOrEmpty() && dictHesPluginKind.ContainsKey(iwo.MassiveWorkOrderId))
                            hesPlugin = dictHesPluginKind[iwo.MassiveWorkOrderId];
                        else
                        {
                            hesPlugin = GetHesPluginForWorkOrder(iwo.Code, iwo.Company.Id, iwo.DeviceSerialNumber);
                            if (!iwo.MassiveWorkOrderId.IsNullOrEmpty())
                                dictHesPluginKind.Add(iwo.MassiveWorkOrderId, hesPlugin);
                        }

                        var command = BuildDefaultCommandForMassiveRemoteWorkOrder(iwo, defaultCmdSettings, hesPlugin);
                        command.Status = MdmCommandStatus.New;

                        builtCommands.Add(command);

                        UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Build remote command {command.CleanId}"));

                        iwo.SetExecutionStatus(MdmWorkOrderMacroPhaseStatus.New);
                        iwo.SetStatus(MdmWorkOrderStatus.InProgress);
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage($"Unable to create commands for work order ({iwo.CleanId})"));

                        iwo.SetFinalStatus(MdmWorkOrderStatus.Failed);
                        iwo.FailureInfo = new WorkOrderFailureInfoV1() { Code = MdmWorkOrderErrorCode.CommandCreationFailed, Message = ex.Message };
                        iwo.SetExecutionStatus(MdmWorkOrderMacroPhaseStatus.Failed);
                        iwo.SetCommunicationStatusIfApplicable(MdmWorkOrderMacroPhaseStatus.New);
                    }

                    woStatusInfo.Add(iwo.ToInternalWorkOrderStatusInfoV1(MdmConstants.DefaultOperatorDescriptionForScheduler));

                    UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Processing completed for work order ({iwo.CleanId})"));
                }

                ct.ThrowIfCancellationRequested();

                BulkCreateCommandsWithDegradeIfNeeded(builtCommands, GetCompleteLogMessage);

                _repoWorkOrders.BulkUpdateStatusInfo(woStatusInfo);

                return Task.CompletedTask;
            };

            Func<CancellationToken, Task> onFinishWithoutDataToBeProcessed = ct =>
            {
                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("No new work orders found! Exiting..."));
                return Task.CompletedTask;
            };

            Func<List<string>, CancellationToken, Task> onFinishProcessing = (markers, ct) =>
            {
                UnmarkWorkOrders(markers, GetCompleteLogMessage);
                return Task.CompletedTask;
            };

            return ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getDataToBeProcessed, onProcessData, onFinishWithoutDataToBeProcessed, onFinishProcessing, cancellationToken);
        }

        public async Task ApplyMassiveWorkOrdersUpdateProceduresAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            const string logPrefix = "ApplyMassiveWorkOrdersUpdateProcedures";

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
                    cancellationToken.ThrowIfCancellationRequested();
                    UnitOfWork.ThrowIfNotConnected();
                    return Task.CompletedTask;
                }
            };

            UnitOfWork.Logger.WriteInfo($"{logPrefix}: START Scheduler Instance");

            maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
            maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

            //Data reading
            await SafeExecuteIfConnected(ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, (maxItems, ct) =>
                                            Task.FromResult(_repoWorkOrders.MassiveUpdateOfDataReadingMassiveWorkOrderExecutionStatusByCommandOutcome(maxItems)), cancellationToken), nameof(_repoWorkOrders.MassiveUpdateOfDataReadingMassiveWorkOrderExecutionStatusByCommandOutcome))
                .ConfigureAwait(false);

            await SafeExecuteIfConnected(ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, (maxItems, ct) =>
                                            Task.FromResult(_repoWorkOrders.MassiveUpdateOfDataReadingMassiveWorkOrderCommunicationStatusByExecutionStatus(maxItems)), cancellationToken), nameof(_repoWorkOrders.MassiveUpdateOfDataReadingMassiveWorkOrderCommunicationStatusByExecutionStatus))
                .ConfigureAwait(false);

            await SafeExecuteIfConnected(ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, (maxItems, ct) =>
                                            Task.FromResult(_repoWorkOrders.MassiveUpdateOfDataReadingWorkForceMassiveWorkOrderWithStandardFlowStatusByExecutionStatus(maxItems)), cancellationToken), nameof(_repoWorkOrders.MassiveUpdateOfDataReadingWorkForceMassiveWorkOrderWithStandardFlowStatusByExecutionStatus))
                .ConfigureAwait(false);

            await SafeExecuteIfConnected(ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, (maxItems, ct) =>
                                            Task.FromResult(_repoWorkOrders.MassiveUpdateOfExpiredDataReadingRemoteMassiveWorkOrder(maxItems)), cancellationToken), nameof(_repoWorkOrders.MassiveUpdateOfExpiredDataReadingRemoteMassiveWorkOrder))
                .ConfigureAwait(false);

            await SafeExecuteIfConnected(ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, (maxItems, ct) =>
                                            Task.FromResult(_repoWorkOrders.MassiveUpdateOfExpiredDataReadingWorkForceMassiveWorkOrder(maxItems)), cancellationToken), nameof(_repoWorkOrders.MassiveUpdateOfExpiredDataReadingWorkForceMassiveWorkOrder))
                .ConfigureAwait(false);

            await SafeExecuteIfConnected(ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, (maxItems, ct) =>
                                            Task.FromResult(_repoWorkOrders.MassiveUpdateOfDataReadingMassiveWorkOrderExecutionStatusByCommandsStatus(maxItems)), cancellationToken), nameof(_repoWorkOrders.MassiveUpdateOfDataReadingMassiveWorkOrderExecutionStatusByCommandsStatus))
                .ConfigureAwait(false);

            //Standard
            await SafeExecuteIfConnected(ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, (maxItems, ct) =>
                                            Task.FromResult(_repoWorkOrders.MassiveUpdateOfStandardRemoteMassiveWorkOrderByCommandOutcome(maxItems)), cancellationToken), nameof(_repoWorkOrders.MassiveUpdateOfStandardRemoteMassiveWorkOrderByCommandOutcome))
                .ConfigureAwait(false);

            await SafeExecuteIfConnected(ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, (maxItems, ct) =>
                                            Task.FromResult(_repoWorkOrders.MassiveUpdateOfStandardMassiveWorkOrderExecutionStatusByCommandsStatus(maxItems)), cancellationToken), nameof(_repoWorkOrders.MassiveUpdateOfStandardMassiveWorkOrderExecutionStatusByCommandsStatus))
                .ConfigureAwait(false);

            await SafeExecuteIfConnected(ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, (maxItems, ct) =>
                                            Task.FromResult(_repoWorkOrders.MassiveUpdateOfExpiredStandardMassiveWorkOrder(maxItems)), cancellationToken), nameof(_repoWorkOrders.MassiveUpdateOfExpiredStandardMassiveWorkOrder))
                .ConfigureAwait(false);

            //All
            await SafeExecuteIfConnected(ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, (maxItems, ct) =>
                                Task.FromResult(_repoWorkOrders.MassiveUpdateOfWorkOrderStatusByExecutionStatusAndCommandCreation(maxItems)), cancellationToken), nameof(_repoWorkOrders.MassiveUpdateOfWorkOrderStatusByExecutionStatusAndCommandCreation))
                .ConfigureAwait(false);

            //Statistiche
            await ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken)
                .ConfigureAwait(false);

            UnitOfWork.Logger.WriteInfo($"{logPrefix}: END Scheduler Instance");
        }

        public async Task ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(CancellationToken cancellationToken)
        {
            CleanupMarkedMassiveWorkOrders(cancellationToken);

            await UpdateMassiveWorkOrderStatisticsAsync(cancellationToken)
                .ConfigureAwait(false);

            await CleanEmptyMassiveWorkOrdersAsync(cancellationToken)
                .ConfigureAwait(false);
        }

        private void CleanupMarkedMassiveWorkOrders(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            string cleanupTag = GetCleanupProcessingMarker();

            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                int cleanedUpWorkOrders = _repoMassiveWorkOrders.UnmarkForCleanup(cleanupTag);
                UnitOfWork.Logger.WriteDebug($"Removed processing markers older than \"{cleanupTag}\" for {cleanedUpWorkOrders} Massive Work Orders");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Failed to remove processing markers older than \"{cleanupTag}\": {ex.Message} ");
            }
        }

        public class MarkedMassiveWorkOrders
        {
            public MarkedMassiveWorkOrders(string marker)
            {
                Marker = marker;
            }
            public string Marker { get; private set; }
            public List<InternalMassiveWorkOrderV1> MassiveWorkOrders { get; set; }
        }

        private Task UpdateMassiveWorkOrderStatisticsAsync(CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"UpdateMassiveWorkOrderStatistics: {message}";
            };

            Func<int, CancellationToken, Task<MarkedData<InternalMassiveWorkOrderV1>>> getDataToBeProcessed = (maxItems, ct) =>
            {
                var searchSettings = new TrnSearchSettingsV1() { MaxItems = maxItems };

                var markedMasssiveWorkOrders = MarkInProgressMassiveWorkOrders(null, searchSettings);
                return Task.FromResult(markedMasssiveWorkOrders);
            };

            Func<InternalMassiveWorkOrderV1, CancellationToken, Task> onProcessItem = (imwo, ct) =>
            {
                _repoMassiveWorkOrders.ComputeAndUpdateStatistics(imwo.Id);

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Compute and update statistics for massive work order ({imwo.CleanId})"));
                return Task.CompletedTask;
            };

            Func<CancellationToken, Task> onFinishWithoutDataToBeProcessed = ct =>
            {
                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("No new massive work orders found! Exiting..."));
                return Task.CompletedTask;
            };

            Func<List<string>, CancellationToken, Task> onFinishProcessing = (markers, ct) =>
            {
                UnmarkMassiveWorkOrders(markers, GetCompleteLogMessage);
                return Task.CompletedTask;
            };

            return ApplyCompletedProcessingStrategyAsync(DefaultMaxItemsForProcessingInProgressMassiveWorkOrder, getDataToBeProcessed, onProcessItem, onFinishWithoutDataToBeProcessed, onFinishProcessing, cancellationToken);
        }

        private Task CleanEmptyMassiveWorkOrdersAsync(CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"CleanEmptyMassiveWorkOrders: {message}";
            };

            Func<int, CancellationToken, Task<MarkedData<InternalMassiveWorkOrderV1>>> getDataToBeProcessed = (maxItems, ct) =>
            {
                var searchSettings = new TrnSearchSettingsV1() { MaxItems = maxItems };

                DateTime threshold = DateTime.Now.AddMinutes(-DefaultMinutesThresholdForCleanInProgressEmptyMassiveWorkOrder);

                var markedMasssiveWorkOrders = MarkInProgressMassiveWorkOrders(threshold, searchSettings);
                return Task.FromResult(markedMasssiveWorkOrders);
            };

            Func<InternalMassiveWorkOrderV1, CancellationToken, Task> onProcessItem = (imwo, ct) =>
            {
                if ((imwo.SupplyPointsInvolvedCounter ?? 0) == 0)
                {
                    _repoMassiveWorkOrders.UpdateStatusInfo(imwo.Id, MdmMassiveWorkOrderStatus.Finished, DateTime.Now, MdmConstants.DefaultOperatorDescriptionForScheduler);

                    UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Set finish status for empty massive work order ({imwo.CleanId})"));
                }

                return Task.CompletedTask;
            };

            Func<CancellationToken, Task> onFinishWithoutDataToBeProcessed = ct =>
            {
                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("No new massive work orders found! Exiting..."));
                return Task.CompletedTask;
            };

            Func<List<string>, CancellationToken, Task> onFinishProcessing = (markers, ct) =>
            {
                UnmarkMassiveWorkOrders(markers, GetCompleteLogMessage);
                return Task.CompletedTask;
            };

            return ApplyCompletedProcessingStrategyAsync(DefaultMaxItemsForProcessingInProgressMassiveWorkOrder, getDataToBeProcessed, onProcessItem, onFinishWithoutDataToBeProcessed, onFinishProcessing, cancellationToken);
        }

        private MarkedData<InternalMassiveWorkOrderV1> MarkInProgressMassiveWorkOrders(DateTime? creationDateThreshold, TrnSearchSettingsV1 settings)
        {
            string processingMarker = GetNewProcessingMarker();

            var markedMassiveWorkOrders = new MarkedData<InternalMassiveWorkOrderV1>() { Marker = processingMarker };

            try
            {
                DateTime threshold = creationDateThreshold ?? DateTime.Now.AddMinutes(-DefaultMinutesThresholdForProcessingInProgressMassiveWorkOrder);

                markedMassiveWorkOrders.Items = _repoMassiveWorkOrders.MarkInProgressItems(processingMarker, threshold, settings);
                UnitOfWork.Logger.WriteDebug($"Marked for processing with tag \"{processingMarker}\" {markedMassiveWorkOrders.Items?.Count()} in progress massive work orders");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Failed to mark massive work orders procedure with tag \"{processingMarker}\": {ex.Message}");
            }

            return markedMassiveWorkOrders;
        }

        private void UnmarkMassiveWorkOrders(List<string> tags, Func<string, string> logMessage)
        {
            try
            {
                int unmarkedWorkOrders = _repoMassiveWorkOrders.Unmark(tags);
                UnitOfWork.Logger.WriteDebug(logMessage($"Removed processing markers \"{tags.SafeJoin(TrnSeparators.PropertiesSeparator)}\" for {unmarkedWorkOrders} Massive Work Orders"));
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(logMessage($"Failed Removed processing markers \"{tags.SafeJoin(TrnSeparators.PropertiesSeparator)}\": {ex.Message} "));
            }
        }

        public async Task ApplyTerranovaMassiveWorkOrdersMasterfilesValidationStrategyAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"ApplyTerranovaMassiveWorkOrdersMasterfilesValidationStrategyAsync: {message}";
            };

            Func<TrnEnumArrayFilter<MdmInternalWorkOrderCode>, string, Func<int, CancellationToken, Task<int>>> getSupplyPointMeterCoherenceProcessingFunction = (workOrderCode, massiveWorkOrderId) =>
            {
                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    UnitOfWork.Health.HealthInfo.UpdateLastExecutionIfExists(MdmHealthTaskExecutionKeys.WorkOrdersValidationTaskName);

                    int itemsCount = _repoWorkOrders.TerranovaMassiveWorkOrdersSupplyPointMeterCoherenceValidation(workOrderCode, massiveWorkOrderId, maxItems);

                    return Task.FromResult(itemsCount);
                };

                return getProcessFunction;
            };

            Func<TrnEnumArrayFilter<MdmInternalWorkOrderCode>, string, Func<int, CancellationToken, Task<int>>> getSupplyPointProcessingFunction = (workOrderCode, massiveWorkOrderId) =>
            {
                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    int itemsCount = _repoWorkOrders.TerranovaMassiveWorkOrdersSupplyPointValidation(workOrderCode, massiveWorkOrderId, maxItems);

                    return Task.FromResult(itemsCount);
                };

                return getProcessFunction;
            };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START massive validation"));

            try
            {
                var code = new TrnEnumArrayFilter<MdmInternalWorkOrderCode>(MdmInternalWorkOrderCode.Installation, MdmInternalWorkOrderCode.EmergencySubstitution, MdmInternalWorkOrderCode.HesUpdate, MdmInternalWorkOrderCode.Substitution, MdmInternalWorkOrderCode.UnplannedSubstitution, MdmInternalWorkOrderCode.SubstitutionWithoutReprogramming, MdmInternalWorkOrderCode.EmergencyInstallation) { Mode = TrnFilterMode.NotEqual };

                await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getSupplyPointMeterCoherenceProcessingFunction(code, null), cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(GetCompleteLogMessage($"Error: {ex.Message}"));
            }

            try
            {
                var code = new TrnEnumArrayFilter<MdmInternalWorkOrderCode>(MdmInternalWorkOrderCode.Installation, MdmInternalWorkOrderCode.EmergencySubstitution, MdmInternalWorkOrderCode.Substitution, MdmInternalWorkOrderCode.UnplannedSubstitution, MdmInternalWorkOrderCode.SubstitutionWithoutReprogramming, MdmInternalWorkOrderCode.EmergencyInstallation);

                await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getSupplyPointProcessingFunction(code, null), cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(GetCompleteLogMessage($"Error: {ex.Message}"));
            }

            var filtersMassiveWo = new InternalMassiveWorkOrderV1Filters()
            {
                Status = new TrnEnumFilter<MdmMassiveWorkOrderStatus>(MdmMassiveWorkOrderStatus.InProgress),
                Code = new TrnStringArrayFilter(MdmWorkOrderCode.HesUpdate),
            };

            var massiveWorkOrders = _repoMassiveWorkOrders.Search(filtersMassiveWo, new TrnSearchSettingsV1());

            if (massiveWorkOrders != null)
                foreach (var imwo in massiveWorkOrders)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    var content = WorkOrderContentV1Extensions.DeserializeWorkOrderContent(imwo.Service, imwo.Code, imwo.ExternalContent.RequestBaseInfo.Content, UnitOfWork.Context);
                    switch (imwo.Service)
                    {
                        case MdmServiceKind.Electric:
                            {
                                var specializedContent = (WorkOrderHesUpdateElectricContentExtendedV1)content;
                                if (specializedContent.Command?.Code == MdmCommandCode.RemoveDeviceFromHes)
                                    await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getSupplyPointProcessingFunction(null, imwo.Id), cancellationToken)
                                        .ConfigureAwait(false);
                                else
                                    await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getSupplyPointMeterCoherenceProcessingFunction(null, imwo.Id), cancellationToken)
                                        .ConfigureAwait(false);
                            }
                            break;
                        default:
                            continue;
                    }
                }

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END massive validation"));
        }


        public Task ApplyRemoteMassiveDataReadingWorkOrderSecondLevelValidationStrategyAsync(CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"ApplyRemoteMassiveDataReadingWorkOrderSecondLevelValidationStrategy: {message}";
            };

            UnitOfWork.Logger.WriteInfo(GetCompleteLogMessage("START second level validation"));

            try
            {
                int validatedItems = _repoWorkOrders.MassiveSecondLevelValidationOfRemoteMassiveDataReadingWorkOrders();

                UnitOfWork.Logger.WriteInfo(GetCompleteLogMessage($"Second level validation applied to {(validatedItems > 0 ? "some": "0")} elements"));
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage($"Error: {ex.Message}"));
            }

            UnitOfWork.Logger.WriteInfo(GetCompleteLogMessage("END second level validation"));

            return Task.CompletedTask;
        }
    }
}