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
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanySettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointData;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.Massive;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointData;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.Devices;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;
using Terranova.WebApi.Query.V1;


namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders
{
    public partial class WorkOrderV1Service
    {
        public List<QueueCommandV1> EnqueueForHes()
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"EnqueueForHes: {message}";
            };

            List<QueueCommandV1> commandResponses = new List<QueueCommandV1>();

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START Scheduler Instance"));

            //Comandi singoli di Processi

            List<InternalCommandHesV1> singleCommands = SearchForSingleCommandStrategy();

            if (singleCommands == null || singleCommands.Count == 0)
            {
                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("No single commands found! Exiting..."));
            }
            else
            {
                List<QueueCommandV1> commandResponsesSingle = EnqueueForSingleCommandStrategy(singleCommands);

                commandResponses.AddRange(commandResponsesSingle);
            }

            //Comandi singoli di attività locali

            List<InternalCommandHesV1> workForceOrderCommands = SearchForWorkForceOrderCommandStrategy();

            if (workForceOrderCommands == null || workForceOrderCommands.Count == 0)
            {
                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("No work force order commands found! Exiting..."));
            }
            else
            {
                List<QueueCommandV1> commandResponsesWorkForceOrder = EnqueueForSingleCommandStrategy(workForceOrderCommands);

                commandResponses.AddRange(commandResponsesWorkForceOrder);
            }

            //Comandi a gruppi di campagne

            List<InternalCommandHesV1> groupedCommands = SearchForGroupedCommandsStrategy();

            if (groupedCommands == null || groupedCommands.Count == 0)
            {
                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("No grouped commands found! Exiting..."));
            }
            else
            {
                //TODO: attualmente gestiamo l'invio a blocchi solo per enel, va generalizzato

                List<QueueCommandV1> commandResponsesGrouped = BuildQueueCommandsForEnelTwoBeatGroupedCommandsStrategy(groupedCommands);

                commandResponses.AddRange(commandResponsesGrouped);
            }

            //Comandi singoli stand-alone
            //NOTA: pezza momentanea per gestione LVN, uno scheduler che invia comandi NON deve essere dei processi!!!!

            List<InternalCommandHesV1> standAloneCommands = SearchForStandAloneCommandStrategy(); //Comandi singoli OK

            if (standAloneCommands == null || standAloneCommands.Count == 0)
            {
                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("No stand-alone commands found! Exiting..."));
            }
            else
            {
                List<QueueCommandV1> commandResponsesStandAlone = EnqueueForSingleCommandStrategy(standAloneCommands);

                commandResponses.AddRange(commandResponsesStandAlone);
            }

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END Scheduler Instance"));

            return commandResponses;
        }

        private List<InternalCommandHesV1> SearchForSingleCommandStrategy()
        {
            var commandStatus = new TrnEnumArrayFilter<MdmCommandStatus>(MdmCommandStatus.New);
            var commandToSent = new TrnBooleanFilter(true);
            var workOrderStatus = new TrnEnumArrayFilter<MdmWorkOrderStatus>(MdmWorkOrderStatus.New, MdmWorkOrderStatus.InProgress);
            var workOrderExecutionStatus = new TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus>(MdmWorkOrderMacroPhaseStatus.New, MdmWorkOrderMacroPhaseStatus.InProgress);
            var commandCode = new TrnStringArrayFilter(MdmCommandCode.TotalizersReading) { Mode = TrnFilterMode.NotEqual };

            List<InternalCommandHesV1> dtoItems = _repoCommands.Search(null, workOrderStatus, workOrderExecutionStatus, commandStatus, commandToSent, commandCode, new TrnSearchSettingsV1() { MaxItems = MdmConstants.DefaultMaxItemsForSearchSettingsScheduler }, true, true);

            return dtoItems;
        }

        private List<InternalCommandHesV1> SearchForGroupedCommandsStrategy()
        {
            var commandStatus = new TrnEnumArrayFilter<MdmCommandStatus>(MdmCommandStatus.New);
            var commandToSent = new TrnBooleanFilter(true);
            var workOrderStatus = new TrnEnumArrayFilter<MdmWorkOrderStatus>(MdmWorkOrderStatus.New, MdmWorkOrderStatus.InProgress);
            var workOrderExecutionStatus = new TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus>(MdmWorkOrderMacroPhaseStatus.New, MdmWorkOrderMacroPhaseStatus.InProgress);
            var commandCode = new TrnStringArrayFilter(MdmCommandCode.TotalizersReading) { Mode = TrnFilterMode.Equal };

            List<InternalCommandHesV1> dtoItems = _repoCommands.Search(null, workOrderStatus, workOrderExecutionStatus, commandStatus, commandToSent, commandCode, new TrnSearchSettingsV1() { MaxItems = MdmConstants.DefaultMaxItemsForSearchSettingsScheduler }, true, true);

            return dtoItems;
        }

        private List<InternalCommandHesV1> SearchForWorkForceOrderCommandStrategy()
        {
            var commandStatus = new TrnEnumArrayFilter<MdmCommandStatus>(MdmCommandStatus.New);
            var commandToSent = new TrnBooleanFilter(true);
            var searchSettings = new TrnSearchSettingsV1() { MaxItems = MdmConstants.DefaultMaxItemsForSearchSettingsScheduler };
            var workForceOrderStatus = new TrnEnumArrayFilter<MdmWorkForceOrderStatus>(MdmWorkForceOrderStatus.HesCommandToBeSent);

            List<InternalCommandHesV1> dtoItems = _repoCommands.SearchForWorkForceOrder(workForceOrderStatus, commandStatus, commandToSent, null, searchSettings);

            return dtoItems;
        }

        private List<InternalCommandHesV1> SearchForStandAloneCommandStrategy()
        {
            var commandStatus = new TrnEnumArrayFilter<MdmCommandStatus>(MdmCommandStatus.New);
            var commandToSent = new TrnBooleanFilter(true);
            var searchSettings = new TrnSearchSettingsV1() { MaxItems = MdmConstants.DefaultMaxItemsForSearchSettingsScheduler };
            var standAloneCommandStatus = new TrnEnumArrayFilter<MdmStandAloneCommandStatus>(MdmStandAloneCommandStatus.Created);

            List<InternalCommandHesV1> dtoItems = _repoCommands.SearchForStandAloneCommands(standAloneCommandStatus, commandStatus, commandToSent, null, searchSettings);

            return dtoItems;
        }

        public async Task NotifyOutcomeToRetiEnergiaAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            try
            {
                string logPrefix = "Notify work order outcome to RETI ENERGIA:";

                UnitOfWork.Logger.WriteDebug($"{logPrefix} START");

                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);

                maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

                cancellationToken.ThrowIfCancellationRequested();

                var token = UnitOfWork.Framework.GetEipAuthToken();

                await NotifyStandardWorkOrderOutcomeToTerranovaWorkForceAsync(token, maxItemsPerIteration, maxIterations, cancellationToken)
                    .ConfigureAwait(false);

                await NotifyHesUnplannedWorkOrderOutcomeToTerranovaWorkForceAsync(token, maxItemsPerIteration, maxIterations, cancellationToken)
                    .ConfigureAwait(false);

                await NotifyStandarWorkOrderOutcomeToTerranovaReadingsAsync(token, maxItemsPerIteration, maxIterations, cancellationToken)
                    .ConfigureAwait(false);

                await NotifyTammAutomaticDataReadingWorkOrderOutcomeToTerranovaReadingsAsync(token, maxItemsPerIteration, maxIterations, cancellationToken)
                    .ConfigureAwait(false);

                UnitOfWork.Logger.WriteDebug($"{logPrefix} END");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private Task NotifyStandardWorkOrderOutcomeToTerranovaWorkForceAsync(string token, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> logFunc = (message) =>
            {
                return $"NotifyStandardWorkOrderOutcomeToTerranovaWorkForceAsync: {message}";
            };

            Func<int, CancellationToken, Task<MarkedData<InternalWorkOrderV1>>> getDataToBeProcessed = (maxItems, ct) =>
            {
                UnitOfWork.Health.HealthInfo.UpdateLastExecutionIfExists(MdmHealthTaskExecutionKeys.NotifyStandardWorkOrderOutcomeTaskName);

                var markedData = MarkWorkOrdersToNotify(MdmErpCode.TerranovaWorkForce, null, null, null, maxItems);

                return Task.FromResult(markedData);
            };

            Func<MarkedData<InternalWorkOrderV1>, CancellationToken, Task> onProcessData = (markedData, ct) =>
            {
                return NotifyOutcomeToTerranovaWorkForceAsync(token, markedData.Items, ct);
            };

            Func<CancellationToken, Task> onFinishWithoutDataToBeProcessed = ct =>
            {
                UnitOfWork.Logger.WriteDebug(logFunc($"No work orders to notify!"));
                return Task.CompletedTask;
            };

            Func<List<string>, CancellationToken, Task> onFinishProcessing = (markers, ct) =>
            {
                UnmarkWorkOrders(markers, logFunc);
                return Task.CompletedTask;
            };

            return ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getDataToBeProcessed, onProcessData, onFinishWithoutDataToBeProcessed, onFinishProcessing, cancellationToken);
        }

        private Task NotifyHesUnplannedWorkOrderOutcomeToTerranovaWorkForceAsync(string token, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            var companiesAllowedForHesUnplannedWorkOrder = UnitOfWork.Framework.SearchForCompanyIdsWithModulesEnabled(HesUnplannedWorkOrderModuleCodes, new TrnSearchSettingsV1());

            if (companiesAllowedForHesUnplannedWorkOrder == null || companiesAllowedForHesUnplannedWorkOrder.Count == 0)
                return Task.CompletedTask;

            Func<string, string> logFunc = (message) =>
            {
                return $"NotifyHesUnplannedWorkOrderOutcomeToTerranovaWorkForceAsync: {message}";
            };

            Func<int, CancellationToken, Task<MarkedData<InternalWorkOrderV1>>> getDataToBeProcessed = (maxItems, ct) =>
            {
                var flowItems = new List<MdmWorkOrderFlow>() { MdmWorkOrderFlow.Reti };
                var workOrderCode = new TrnStringArrayFilter(MdmWorkOrderCode.HesUnplannedWorkOrderCodes.ToArray());
                var companies = new TrnStringArrayFilter(companiesAllowedForHesUnplannedWorkOrder.ToArray());
                var markedData = MarkWorkOrdersToNotify(MdmWorkOrderSoftwareCode.HesGeneric, companies, workOrderCode, flowItems, maxItems);

                return Task.FromResult(markedData);
            };

            Func<MarkedData<InternalWorkOrderV1>, CancellationToken, Task> onProcessData = (markedData, ct) =>
            {
                return NotifyOutcomeToTerranovaWorkForceAsync(token, markedData.Items, ct);
            };

            Func<CancellationToken, Task> onFinishWithoutDataToBeProcessed = ct =>
            {
                UnitOfWork.Logger.WriteDebug(logFunc($"No work orders to notify!"));
                return Task.CompletedTask;
            };

            Func<List<string>, CancellationToken, Task> onFinishProcessing = (markers, ct) =>
            {
                UnmarkWorkOrders(markers, logFunc);
                return Task.CompletedTask;
            };

            return ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getDataToBeProcessed, onProcessData, onFinishWithoutDataToBeProcessed, onFinishProcessing, cancellationToken);
        }



        private Task NotifyTammAutomaticDataReadingWorkOrderOutcomeToTerranovaReadingsAsync(string token, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> logFunc = (message) =>
            {
                return $"NotifyTammAutomaticDataReadingWorkOrderOutcomeToTerranovaReadingsAsync: {message}";
            };

            Func<int, CancellationToken, Task<MarkedData<InternalWorkOrderV1>>> getDataToBeProcessed = (maxItems, ct) =>
            {
                var markedData = MarkWorkOrdersToNotify(MdmErpCode.Tamm, null, new TrnStringArrayFilter(MdmWorkOrderCode.DataReading),
                    new List<MdmWorkOrderFlow>() { MdmWorkOrderFlow.Reti }
                    , maxItems);

                return Task.FromResult(markedData);
            };

            Func<MarkedData<InternalWorkOrderV1>, CancellationToken, Task> onProcessData = (markedData, ct) =>
            {
                return NotifyOutcomeToTerranovaReadingsAsync(token, markedData.Items, ct);
            };

            Func<CancellationToken, Task> onFinishWithoutDataToBeProcessed = ct =>
            {
                UnitOfWork.Logger.WriteDebug(logFunc($"No work orders to notify!"));
                return Task.CompletedTask;
            };

            Func<List<string>, CancellationToken, Task> onFinishProcessing = (markers, ct) =>
            {
                UnmarkWorkOrders(markers, logFunc);
                return Task.CompletedTask;
            };

            return ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getDataToBeProcessed, onProcessData, onFinishWithoutDataToBeProcessed, onFinishProcessing, cancellationToken);
        }


        private Task NotifyStandarWorkOrderOutcomeToTerranovaReadingsAsync(string token, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> logFunc = (message) =>
            {
                return $"NotifyStandarWorkOrderOutcomeToTerranovaReadingsAsync: {message}";
            };

            Func<int, CancellationToken, Task<MarkedData<InternalWorkOrderV1>>> getDataToBeProcessed = (maxItems, ct) =>
            {
                var markedData = MarkWorkOrdersToNotify(MdmErpCode.TerranovaReadings, null, null, null, maxItems);

                return Task.FromResult(markedData);
            };

            Func<MarkedData<InternalWorkOrderV1>, CancellationToken, Task> onProcessData = (markedData, ct) =>
            {
                return NotifyOutcomeToTerranovaReadingsAsync(token, markedData.Items, ct);
            };

            Func<CancellationToken, Task> onFinishWithoutDataToBeProcessed = ct =>
            {
                UnitOfWork.Logger.WriteDebug(logFunc($"No work orders to notify!"));
                return Task.CompletedTask;
            };

            Func<List<string>, CancellationToken, Task> onFinishProcessing = (markers, ct) =>
            {
                UnmarkWorkOrders(markers, logFunc);
                return Task.CompletedTask;
            };

            return ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getDataToBeProcessed, onProcessData, onFinishWithoutDataToBeProcessed, onFinishProcessing, cancellationToken);
        }

        public MarkedData<InternalWorkOrderV1> MarkWorkOrdersToNotify(string sourceCode, TrnStringArrayFilter companyId, TrnStringArrayFilter workOrderCode, IEnumerable<MdmWorkOrderFlow> flowItems, int maxItems)
        {
            var filters = new WorkOrderV1Filters
            {
                Status = new TrnEnumArrayFilter<MdmWorkOrderStatus>(MdmWorkOrderStatus.InProgress, MdmWorkOrderStatus.Completed, MdmWorkOrderStatus.Failed, MdmWorkOrderStatus.Canceled),
                CommunicationMacroPhaseStatus = new TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus>(MdmWorkOrderMacroPhaseStatus.New, MdmWorkOrderMacroPhaseStatus.InProgress),
                ErpCode = new TrnStringArrayFilter(sourceCode),
                CompanyId = companyId,
                Code = workOrderCode,
            };

            var searchSettings = new TrnSearchSettingsV1
            {
                MaxItems = maxItems
            };

            var markedData = MarkWorkOrders(filters, searchSettings, flowItems);
            return markedData;
        }

        private PluginCommunicationParameters LoadCommunicationParameters(string companyId, string erpCode)
        {
            string apiUrlParam;
            string eipModeParam;

            switch (erpCode)
            {
                case MdmErpCode.TerranovaReadings:
                    apiUrlParam = MdmSwSettingConstants.ParamCodeForTerranovaReadingsApiUrl;
                    eipModeParam = MdmSwSettingConstants.ParamCodeForTerranovaReadingsEipMode;
                    break;

                case MdmErpCode.TerranovaWorkForce:
                    apiUrlParam = MdmSwSettingConstants.ParamCodeForTerranovaWorkWorceApiUrl;
                    eipModeParam = MdmSwSettingConstants.ParamCodeForTerranovaWorkWorceEipMode;
                    break;

                default:
                    throw new ArgumentException($"ErpCode: {erpCode}");
            }

            var companySettings = GetCompanySetting(companyId, apiUrlParam, eipModeParam);

            var parameters = new PluginCommunicationParameters()
            {
                ApiUrl = companySettings.SingleOrDefault(x => x.Param == apiUrlParam)?.Value,
                EIPMode = companySettings.SingleOrDefault(x => x.Param == eipModeParam)?.Value
            };

            return parameters;
        }

        private List<CompanySettingV1> GetCompanySetting(string companyId, params string[] parameters)
        {
            var filters = new CompanySettingV1Filters
            {
                CompanyId = new TrnStringFilter(companyId),
                Param = new TrnStringArrayFilter(parameters),
            };

            var companySettings = _repoCompanySettings.Search(filters, new TrnSearchSettingsV1());

            return companySettings;
        }

        [Obsolete]
        public async Task ObsoleteValidateAndProcessIncomingRequestsAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"(Obsolete)ValidateAndProcessIncomingRequests: {message}";
            };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START Scheduler Instance"));

            maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);

            maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

            ApplyTerranovaMassiveWorkOrdersValidationStrategy(cancellationToken);

            await ApplyRemoteMassiveDataReadingWorkOrderBuildCommandsStrategyAsync(maxItemsPerIteration, maxIterations, cancellationToken)
                .ConfigureAwait(false);

            await ApplyRemoteMassiveStandardWorkOrderBuildCommandsStrategyAsync(maxItemsPerIteration, maxIterations, cancellationToken)
                .ConfigureAwait(false);

            await ApplyStandardWorkOrderValidationStrategyAsync(maxItemsPerIteration, maxIterations, cancellationToken)
                .ConfigureAwait(false);

            await ApplyStandardWorkOrderBuildCommandsStrategyAsync(maxItemsPerIteration, maxIterations, cancellationToken)
                .ConfigureAwait(false);

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END Scheduler Instance"));
        }

        public Task ApplyStandardWorkOrderValidationStrategyAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"ApplyStandardWorkOrderValidationStrategy: {message}";
            };

            WorkOrderV1Filters filters = new WorkOrderV1Filters();
            filters.RequestMacroPhaseStatus = new TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus>(MdmWorkOrderMacroPhaseStatus.New);
            filters.Status = new TrnEnumArrayFilter<MdmWorkOrderStatus>(MdmWorkOrderStatus.New);
            filters.MassiveWorkOrderId = new TrnStringFilter() { Mode = TrnFilterMode.Null };

            Func<int, CancellationToken, Task<MarkedData<InternalWorkOrderV1>>> getDataToBeProcessed = (maxItems, ct) =>
            {
                var searchSettings = new TrnSearchSettingsV1() { MaxItems = maxItems };

                var markedWorkOrders = MarkWorkOrders(filters, searchSettings);
                return Task.FromResult(markedWorkOrders);
            };

            Func<InternalWorkOrderV1, CancellationToken, Task> onProcessItem = (wo, ct) =>
            {
                try
                {
                    var processedWorkOrder = ProcessWorkOrderInRequestMacroPhase(wo);

                    UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Validation completed for work order ( {processedWorkOrder.CleanId} )"));
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(GetCompleteLogMessage($"Failed to validate work order: ( {wo.CleanId} ) . Error: {ex.Message}{Environment.NewLine}{ex.StackTrace}"));
                }
                ;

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

            return ApplyStandardProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getDataToBeProcessed, onProcessItem, onFinishWithoutDataToBeProcessed, onFinishProcessing, cancellationToken);
        }

        public async Task ApplyStrategyForExpiredWorkOrdersAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"ProcessExpiredWorkOrders: {message}";
            };

            UnitOfWork.Logger.WriteInfo(GetCompleteLogMessage("START Scheduler Instance"));

            maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);

            maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

            try
            {
                await ProcessExpiredWorkOrdersAsync(MdmWorkOrderExecutionMode.Remote, DateTime.Now, new TrnStringArrayFilter(MdmWorkOrderCode.DataReading) { Mode = TrnFilterMode.NotEqual }, new TrnStringFilter() { Mode = TrnFilterMode.Null }, GetCompleteLogMessage, maxItemsPerIteration, maxIterations, cancellationToken)
                    .ConfigureAwait(false);

                await ProcessExpiredWorkOrdersAsync(MdmWorkOrderExecutionMode.WorkForce, DateTime.Now, new TrnStringArrayFilter(MdmWorkOrderCode.DataReading) { Mode = TrnFilterMode.NotEqual }, new TrnStringFilter() { Mode = TrnFilterMode.Null }, GetCompleteLogMessage, maxItemsPerIteration, maxIterations, cancellationToken)
                    .ConfigureAwait(false);

                await ProcessExpiredWorkOrdersAsync(MdmWorkOrderExecutionMode.Remote, DateTime.Now.AddHours(-MdmConstants.DefaultHoursThresholdForExpiredDataReadingRemoteWorkOrder), new TrnStringArrayFilter(MdmWorkOrderCode.DataReading), new TrnStringFilter() { Mode = TrnFilterMode.Null }, GetCompleteLogMessage, maxItemsPerIteration, maxIterations, cancellationToken)
                    .ConfigureAwait(false);

                await ProcessExpiredWorkOrdersAsync(MdmWorkOrderExecutionMode.WorkForce, DateTime.Now.AddHours(-MdmConstants.DefaultHoursThresholdForExpiredDataReadingWorkForceWorkOrder), new TrnStringArrayFilter(MdmWorkOrderCode.DataReading), new TrnStringFilter() { Mode = TrnFilterMode.Null }, GetCompleteLogMessage, maxItemsPerIteration, maxIterations, cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
            }

            UnitOfWork.Logger.WriteInfo(GetCompleteLogMessage("END Scheduler Instance"));
        }

        private Task ProcessExpiredWorkOrdersAsync(MdmWorkOrderExecutionMode executionMode, DateTime threshold, TrnStringArrayFilter filterCode, TrnStringFilter filterMassiveWorkOrderId, Func<string, string> logFunc, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                WorkOrderV1Filters filters = new WorkOrderV1Filters();
                filters.ExecutionMode = new TrnEnumArrayFilter<MdmWorkOrderExecutionMode>(executionMode);
                filters.DueDate = new TrnDateTimeFilter() { Value = threshold, Mode = TrnFilterMode.LesserOrEqual };
                filters.Status = new TrnEnumArrayFilter<MdmWorkOrderStatus>(MdmWorkOrderStatus.New, MdmWorkOrderStatus.InProgress, MdmWorkOrderStatus.InCancellation);
                if (filterCode.IsApplicable())
                    filters.Code = filterCode;
                filters.MassiveWorkOrderId = filterMassiveWorkOrderId;

                Func<int, CancellationToken, Task<MarkedData<InternalWorkOrderV1>>> getDataToBeProcessed = (maxItems, ct) =>
                {
                    var searchSettings = new TrnSearchSettingsV1() { MaxItems = maxItems };

                    var markedWorkOrders = MarkWorkOrders(filters, searchSettings);
                    return Task.FromResult(markedWorkOrders);
                };

                Func<InternalWorkOrderV1, CancellationToken, Task> onProcessItem = (wo, ct) =>
                {
                    ProcessExpiredWorkOrder(wo);
                    return Task.CompletedTask;
                };

                Func<CancellationToken, Task> onFinishWithoutDataToBeProcessed = ct =>
                {
                    UnitOfWork.Logger.WriteDebug(logFunc($"No expired work orders found with filters {filters.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}!"));
                    return Task.CompletedTask;
                };

                Func<List<string>, CancellationToken, Task> onFinishProcessing = (markers, ct) =>
                {
                    UnmarkWorkOrders(markers, logFunc);
                    return Task.CompletedTask;
                };

                return ApplyStandardProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getDataToBeProcessed, onProcessItem, onFinishWithoutDataToBeProcessed, onFinishProcessing, cancellationToken);
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
            }
        }

        private void ProcessExpiredWorkOrder(InternalWorkOrderV1 wo)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"ProcessExpiredWorkOrder (Clean Id: {wo?.CleanId}, Request id: {wo?.RequestId}) Message: {message}";
            };

            try
            {
                wo.SetFinalStatus(MdmWorkOrderStatus.Failed);

                wo.FailureInfo = new WorkOrderFailureInfoV1() { Code = MdmWorkOrderErrorCode.Expired };

                if (wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.New || wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.InProgress)
                    wo.SetRequestStatus(MdmWorkOrderMacroPhaseStatus.Failed);

                if (wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New || wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress)
                    wo.SetExecutionStatus(MdmWorkOrderMacroPhaseStatus.Failed);

                if (wo.IsCommunicationMacroPhaseApplicable())
                    wo.SetCommunicationStatus(MdmWorkOrderMacroPhaseStatus.New);
                else
                    wo.SetCommunicationStatus(MdmWorkOrderMacroPhaseStatus.Disabled);

                _repoWorkOrders.Update(wo);

                var logItem = InternalWorkOrderLogV1.Create(MdmWorkOrderPhaseKind.WorkOrderOutcomeComputed, null, wo.Id, DateTime.Now, null, wo.ErpCode, MdmWorkOrderSoftwareCode.Tamm, false, new WorkOrderFailureInfoV1() { Code = MdmWorkOrderErrorCode.Expired }, MdmConstants.DefaultOperatorDescriptionForScheduler);
                SafeCreateLogIfAllowed(logItem, wo);

                CommandFailureInfoV1 failureInfo = new CommandFailureInfoV1() { Code = MdmCommandErrorCode.Expired };

                try
                {
                    _repoCommands.UpdateCommandsForExpiredWorkOrder(wo.Id, failureInfo);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage($"unable to set expired commands"));
                }
                ;

                try
                {
                    _repoCommands.UpdateAdditionalCommandsForExpiredWorkOrder(wo.Id, failureInfo);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage($"unable to set expired additional commands"));
                }
                ;

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Updated status to expired"));

            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage($"an error occurred"));
            }
            ;
        }

        public async Task WorkFlowManagerAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"WorkFlowManager: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START Scheduler Instance"));

            maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);

            maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

            await ProcessReceivedDataReadingCommandsAsync(maxItemsPerIteration, maxIterations, cancellationToken)
                .ConfigureAwait(false);

            await ProcessReceivedStandardCommandsAsync(maxItemsPerIteration, maxIterations, cancellationToken)
                .ConfigureAwait(false);

            await ProcessReceivedCancellationCommandsAsync(maxItemsPerIteration, maxIterations, cancellationToken)
                .ConfigureAwait(false);

            await ProcessInCancellationStandardWorkOrdersAsync(maxItemsPerIteration, cancellationToken)
                .ConfigureAwait(false);

            await ProcessInProgressStandardWorkOrdersAsync(maxItemsPerIteration, cancellationToken)
                .ConfigureAwait(false);

            await ProcessInProgressMassiveWorkForceWorkOrdersAsync(maxItemsPerIteration, cancellationToken)
                .ConfigureAwait(false);

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END Scheduler Instance"));
        }

        private Task ApplyStandardWorkOrderBuildCommandsStrategyAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"ApplyStandardWorkOrderBuildCommandsStrategy: {message}";
            };

            WorkOrderV1Filters filters = new WorkOrderV1Filters();
            filters.RequestMacroPhaseStatus = new TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus>(MdmWorkOrderMacroPhaseStatus.Completed);
            filters.ExecutionMacroPhaseStatus = new TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus>(MdmWorkOrderMacroPhaseStatus.Disabled);
            filters.Status = new TrnEnumArrayFilter<MdmWorkOrderStatus>(MdmWorkOrderStatus.New);
            filters.MassiveWorkOrderId = new TrnStringFilter() { Mode = TrnFilterMode.Null };

            Func<int, CancellationToken, Task<MarkedData<InternalWorkOrderV1>>> getDataToBeProcessed = (maxItems, ct) =>
            {
                var searchSettings = new TrnSearchSettingsV1() { MaxItems = maxItems };

                var markedWorkOrders = MarkWorkOrders(filters, searchSettings);
                return Task.FromResult(markedWorkOrders);
            };

            Func<InternalWorkOrderV1, CancellationToken, Task> onProcessItem = (iwo, ct) =>
            {
                try
                {
                    ApplyBuildCommandsStrategy(iwo);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex, $"Unable to create default commands for work order ({iwo.CleanId})");
                }

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Processing completed for work order ({iwo.CleanId})"));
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

            return ApplyStandardProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getDataToBeProcessed, onProcessItem, onFinishWithoutDataToBeProcessed, onFinishProcessing, cancellationToken);
        }

        private async Task ApplyWorkForceMassiveWorkOrderBuildCommandsStrategyAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"ApplyWorkForceMassiveWorkOrderBuildCommandsStrategyAsync: {message}";
            };

            var filtersMassiveWo = new InternalMassiveWorkOrderV1Filters()
            {
                Status = new TrnEnumFilter<MdmMassiveWorkOrderStatus>(MdmMassiveWorkOrderStatus.InProgress),
                ExecutionMode = new TrnEnumArrayFilter<MdmWorkOrderExecutionMode>(MdmWorkOrderExecutionMode.WorkForce),
            };

            cancellationToken.ThrowIfCancellationRequested();

            var massiveWorkOrders = _repoMassiveWorkOrders.Search(filtersMassiveWo, new TrnSearchSettingsV1());

            foreach (var imwo in massiveWorkOrders)
            {
                cancellationToken.ThrowIfCancellationRequested();

                WorkOrderV1Filters filters = new WorkOrderV1Filters();
                filters.RequestMacroPhaseStatus = new TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus>(MdmWorkOrderMacroPhaseStatus.Completed);
                filters.ExecutionMacroPhaseStatus = new TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus>(MdmWorkOrderMacroPhaseStatus.Disabled);
                filters.Status = new TrnEnumArrayFilter<MdmWorkOrderStatus>(MdmWorkOrderStatus.New);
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
                    try
                    {
                        ApplyBuildCommandsStrategy(iwo);
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex, $"Unable to create default commands for work order ({iwo.CleanId})");
                    }

                    UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Processing completed for work order ({iwo.CleanId})"));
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

                await ApplyStandardProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getDataToBeProcessed, onProcessItem, onFinishWithoutDataToBeProcessed, onFinishProcessing, cancellationToken);
            }
        }

        private void ApplyBuildCommandsStrategy(InternalWorkOrderV1 iwo)
        {
            bool skipBuildCommandsStep = HasAppliedSpecialStrategyForDataReadingWorkOrderHavingReadingsInStorage(iwo);

            if (!skipBuildCommandsStep)
            {
                CreateDefaultWorkOrderCommands(iwo);

                FillWorkOrderHavingDefaultCommands(iwo);
            }

            _repoWorkOrders.Update(iwo);
        }


        private int ComputeExpectedReadingsInStorageForDataReadingWorkOrder(InternalWorkOrderV1 iwo, ReadingV1Filters filters)
        {
            filters = filters ?? new ReadingV1Filters();

            int expectedReadingsCount = 0;

            switch (iwo.Service)
            {
                case MdmServiceKind.Electric:
                    expectedReadingsCount = DefaultReadingMeasureTypeForElectricStorageDataReadingSearch.Length;
                    break;
            }

            if (filters.PhysicalQuantity.IsApplicable() && filters.PhysicalQuantity.Mode == TrnFilterMode.Equal)
                expectedReadingsCount = filters.PhysicalQuantity.Value.Count;

            return expectedReadingsCount;
        }

        private bool HasReadingsInStorageForDataReadingWorkOrder(InternalWorkOrderV1 iwo, ReadingV1Filters filters)
        {
            filters = filters ?? new ReadingV1Filters();

            int expectedReadingsCount = ComputeExpectedReadingsInStorageForDataReadingWorkOrder(iwo, filters);

            var constraints = new ReadingV1Constraints() { Service = iwo.Service };
            var readings = _repoReadings.Search(constraints, filters, new TrnSearchSettingsV1());

            bool hasExpectedReadings = readings != null && readings.Count() >= expectedReadingsCount;
            return hasExpectedReadings;
        }


        public Task ProcessReceivedStandardCommandsAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"ProcessReceivedStandardCommands: {message}";
            };

            var workOrdeCodeFilter = new TrnStringArrayFilter(MdmWorkOrderCode.DataReading) { Mode = TrnFilterMode.NotEqual };
            var workOrderStatus = new TrnEnumArrayFilter<MdmWorkOrderStatus>(MdmWorkOrderStatus.InProgress, MdmWorkOrderStatus.InCancellation);

            Func<int, CancellationToken, Task<MarkedData<InternalCommandV1>>> getDataToBeProcessed = (maxItems, ct) =>
            {
                var searchSettings = new TrnSearchSettingsV1() { MaxItems = maxItems };

                var markedCommands = MarkCommandsWorkOrders(workOrdeCodeFilter, workOrderStatus, MdmCommandStatus.Received, null, null, null, searchSettings);
                return Task.FromResult(markedCommands);
            };

            Func<InternalCommandV1, CancellationToken, Task> onProcessItem = (command, ct) =>
            {
                ProcessReceivedCommandForStandardWorkOrder(command);
                return Task.CompletedTask;
            };

            Func<CancellationToken, Task> onFinishWithoutDataToBeProcessed = ct =>
            {
                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("No new work orders found! Exiting..."));
                return Task.CompletedTask;
            };

            Func<List<string>, CancellationToken, Task> onFinishProcessing = (markers, ct) =>
            {
                UnmarkCommands(markers, GetCompleteLogMessage);
                return Task.CompletedTask;
            };

            return ApplyStandardProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getDataToBeProcessed, onProcessItem, onFinishWithoutDataToBeProcessed, onFinishProcessing, cancellationToken);
        }


        private Task ProcessReceivedDataReadingCommandsAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"ProcessReceivedDataReadingTotalizersCommands: {message}";
            };

            if (maxItemsPerIteration > MdmConstants.DefaultMaxBulkUpdateItems)
                maxItemsPerIteration = MdmConstants.DefaultMaxBulkUpdateItems;

            var workOrdeCodeFilter = new TrnStringArrayFilter(MdmWorkOrderCode.DataReading);
            var commandCodeFilter = new TrnStringArrayFilter(MdmCommandCode.TotalizersReading, MdmCommandCode.DataReadingTotalizers, MdmCommandCode.LoadProfilesReading, MdmCommandCode.DataReadingLoadCurves, MdmCommandCode.CompleteMeasuresReading);
            var workOrderStatus = new TrnEnumArrayFilter<MdmWorkOrderStatus>(MdmWorkOrderStatus.InProgress, MdmWorkOrderStatus.InCancellation);

            Func<int, CancellationToken, Task<MarkedData<InternalCommandV1>>> getDataToBeProcessed = (maxItems, ct) =>
            {
                var searchSettings = new TrnSearchSettingsV1() { MaxItems = maxItems };

                var markedCommands = MarkCommandsWorkOrders(workOrdeCodeFilter, workOrderStatus, MdmCommandStatus.Received, commandCodeFilter, null, null, searchSettings);

                return Task.FromResult(markedCommands);
            };

            Func<MarkedData<InternalCommandV1>, CancellationToken, Task> onProcessData = (markedData, ct) =>
            {
                var processedCommandsInfo = new List<InternalProcessedCommandInfoV1>();
                var commandsReadings = new List<InternalDeviceReadingForProcessingV1>();
                var tammMobileReadings = new List<InternalDeviceReadingForProcessingV1>();
                var commandsLoadProfiles = new List<InternalDeviceLoadProfileForProcessingV1>();
                var tammMobileLoadProfiles = new List<InternalDeviceLoadProfileForProcessingV1>();

                foreach (InternalCommandV1 command in markedData.Items)
                {
                    ct.ThrowIfCancellationRequested();

                    try
                    {
                        var processingOutcome = ProcessReceivedCommandForDataReadingWorkOrder(command);
                        processedCommandsInfo.Add(processingOutcome);

                        if (processingOutcome.Command.Status == MdmCommandStatus.Completed)
                        {
                            if (processingOutcome.Readings != null && processingOutcome.Readings.Count > 0)
                            {
                                foreach (InternalReadingRawDataV1 reading in processingOutcome.Readings)
                                {
                                    var commandReading = reading.ToDeviceReadingForProcessing(command.CompanyId, command.DeviceId, command.HesTicket);
                                    commandsReadings.Add(commandReading);
                                }
                            }

                            if (processingOutcome.TammMobileReadings != null && processingOutcome.TammMobileReadings.Count > 0)
                            {
                                foreach (InternalReadingRawDataV1 reading in processingOutcome.TammMobileReadings)
                                {
                                    var tammMobileReading = reading.ToDeviceReadingForProcessing(command.CompanyId, command.DeviceId, command.HesTicket);
                                    tammMobileReadings.Add(tammMobileReading);
                                }
                            }

                            if (processingOutcome.QuarterHourLoadProfiles != null && processingOutcome.QuarterHourLoadProfiles.Count > 0)
                            {
                                foreach (InternalQuarterHourLoadProfileRawDataV1 loadProfile in processingOutcome.QuarterHourLoadProfiles)
                                {
                                    var commandLoadProfile = loadProfile.ToDeviceLoadProfileForProcessing(command.CompanyId, command.DeviceId, command.HesTicket);
                                    commandsLoadProfiles.Add(commandLoadProfile);
                                }
                            }

                            if (processingOutcome.TammMobileQuarterHourLoadProfiles != null && processingOutcome.TammMobileQuarterHourLoadProfiles.Count > 0)
                            {
                                foreach (InternalQuarterHourLoadProfileRawDataV1 loadProfile in processingOutcome.TammMobileQuarterHourLoadProfiles)
                                {
                                    var tammMobileLoadProfile = loadProfile.ToDeviceLoadProfileForProcessing(command.CompanyId, command.DeviceId, command.HesTicket);
                                    tammMobileLoadProfiles.Add(tammMobileLoadProfile);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage($"Unable to process received command with clean id {command.CleanId}. Error: {ex.Message}"));
                    }
                    ;
                }

                bool mustUpdateCommands = true;

                if (commandsReadings.Count > 0)
                {
                    IEnumerable<IEnumerable<InternalDeviceReadingForProcessingV1>> readingsGroups = commandsReadings.Partition(MdmConstants.DefaultMaxBulkInsertItems);
                    foreach (List<InternalDeviceReadingForProcessingV1> readingGroup in readingsGroups)
                    {
                        ct.ThrowIfCancellationRequested();

                        bool readingsBulkCreateResult = false;
                        try
                        {
                            _repoReadings.BulkCreateForProcessing(readingGroup);
                            readingsBulkCreateResult = true;
                        }
                        catch (Exception ex)
                        {
                            readingsBulkCreateResult = false;
                            UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage($"Unable to execute readings bulk insert. Error: {ex.Message}"));
                        }

                        if (!readingsBulkCreateResult)
                        {
                            foreach (var reading in readingGroup)
                            {
                                ct.ThrowIfCancellationRequested();
                                try
                                {
                                    _repoReadings.CreateForProcessing(reading);

                                    UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Imported reading: {reading.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}"));
                                }
                                catch (Exception ex)
                                {
                                    mustUpdateCommands = false;
                                    UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage($"Failed to import reading: {reading.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}"));
                                    continue;
                                }
                            }
                        }
                    }
                }

                TrySaveTammMobileReadings(tammMobileReadings, GetCompleteLogMessage);

                TrySaveLoadProfiles(commandsLoadProfiles, GetCompleteLogMessage);

                TrySaveLoadProfiles(tammMobileLoadProfiles, GetCompleteLogMessage);

                if (mustUpdateCommands && processedCommandsInfo.Count > 0)
                    _repoCommands.BulkUpdateForProcessedCommandsIfAllowed(processedCommandsInfo);

                return Task.CompletedTask;
            };

            Func<CancellationToken, Task> onFinishWithoutDataToBeProcessed = ct =>
            {
                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("No received commands found! Exiting..."));
                return Task.CompletedTask;
            };

            Func<List<string>, CancellationToken, Task> onFinishProcessing = (markers, ct) =>
            {
                UnmarkCommands(markers, GetCompleteLogMessage);
                return Task.CompletedTask;
            };

            return ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getDataToBeProcessed, onProcessData, onFinishWithoutDataToBeProcessed, onFinishProcessing, cancellationToken);
        }

        public Task ProcessReceivedCancellationCommandsAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"ProcessReceivedCancellationCommands: {message}";
            };

            var commandCodeFilter = new TrnStringArrayFilter(MdmCommandCode.Cancellation) { Mode = TrnFilterMode.Equal };

            Func<int, CancellationToken, Task<MarkedData<InternalCommandV1>>> getDataToBeProcessed = (maxItems, ct) =>
            {
                var searchSettings = new TrnSearchSettingsV1() { MaxItems = maxItems };

                var markedCommands = MarkAdditionalCommandsWorkOrders(null, MdmCommandStatus.Received, commandCodeFilter, null, searchSettings);
                return Task.FromResult(markedCommands);
            };

            Func<InternalCommandV1, CancellationToken, Task> onProcessItem = (command, ct) =>
            {
                ProcessReceivedCancellationCommand(command);
                return Task.CompletedTask;
            };

            Func<CancellationToken, Task> onFinishWithoutDataToBeProcessed = ct =>
            {
                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("No new work order commands found! Exiting..."));
                return Task.CompletedTask;
            };

            Func<List<string>, CancellationToken, Task> onFinishProcessing = (markers, ct) =>
            {
                UnmarkAdditionalCommands(markers, GetCompleteLogMessage);
                return Task.CompletedTask;
            };

            return ApplyStandardProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getDataToBeProcessed, onProcessItem, onFinishWithoutDataToBeProcessed, onFinishProcessing, cancellationToken);
        }

        private class CommandProcessingOutcome
        {
            public List<InternalReadingRawDataV1> Readings { get; set; }
            public InternalCommandV1 Command { get; set; }
            public List<InternalReadingRawDataV1> TammMobileReadings { get; set; }
            public List<InternalQuarterHourLoadProfileRawDataV1> QuarterHourLoadProfiles { get; set; }
            public List<InternalQuarterHourLoadProfileRawDataV1> TammMobileQuarterHourLoadProfiles { get; set; }

            public CommandProcessingOutcome(InternalCommandV1 command)
            {
                Readings = new List<InternalReadingRawDataV1>();
                Command = command;
                TammMobileReadings = new List<InternalReadingRawDataV1>();
                QuarterHourLoadProfiles = new List<InternalQuarterHourLoadProfileRawDataV1>();
                TammMobileQuarterHourLoadProfiles = new List<InternalQuarterHourLoadProfileRawDataV1>();
            }

            public static implicit operator InternalProcessedCommandInfoV1(CommandProcessingOutcome processingOutcome)
            {
                return new InternalProcessedCommandInfoV1()
                {
                    Id = processingOutcome.Command.Id,
                    Status = processingOutcome.Command.Status,
                    ExecutionDate = processingOutcome.Command.ExecutionDate,
                    FailureInfo = processingOutcome.Command.FailureInfo,
                };
            }
        }

        private CommandProcessingOutcome ProcessReceivedCommandForDataReadingWorkOrder(InternalCommandV1 command)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"ProcessReceivedCommandForDataReadingWorkOrder: CleanId {command.CleanId}: Source: {command.OutcomeContent?.Source}: {message}";
            };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Processing Content: {command?.OutcomeContent?.Raw}"));

            var outcomeInfo = GetCommandOutcomeInfo(command, false);

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Processed content: {outcomeInfo.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}"));

            var processingOutcome = new CommandProcessingOutcome(command);
            processingOutcome.Command.Status = outcomeInfo.Status;
            processingOutcome.Command.ExecutionDate = outcomeInfo.ExecutionDate;
            processingOutcome.Command.FailureInfo = outcomeInfo.FailureInfo;
            processingOutcome.Readings = outcomeInfo.Data?.Readings;
            processingOutcome.TammMobileReadings = outcomeInfo.Data?.TammMobileReadings;
            processingOutcome.QuarterHourLoadProfiles = outcomeInfo.Data?.QuarterHourLoadProfiles;
            processingOutcome.TammMobileQuarterHourLoadProfiles = outcomeInfo.Data?.TammMobileQuarterHourLoadProfiles;

            return processingOutcome;
        }

        private CommandOutcomeInfoV1 GetCommandOutcomeInfo(InternalCommandV1 command, bool isCmoCommandForBillingReadings)
        {
            if (command == null || command.OutcomeContent == null)
                return null;

            string errorMessage = null;
            InternalCommandV1 parsedCommand = null;

            var outcomeContent = command.OutcomeContent;

            try
            {
                if (!command.IsCancellationCommand)
                {

                    switch (outcomeContent.Source)
                    {
                        case MdmCommandOutcomeSource.EnelTwoBeatPublishRRO:
                            {
                                parsedCommand = ParseEnelTwoBeatPublishRROForInternalCommand(outcomeContent.Raw);
                            }
                            break;

                        case MdmCommandOutcomeSource.EnelTwoBeatPublishCMO:
                            {
                                parsedCommand = ParseEnelTwoBeatPublishCMOForInternalCommand(outcomeContent.Raw);
                            }
                            break;

                        case MdmCommandOutcomeSource.WorkForceFinalize:
                            {
                                parsedCommand = BuildCommandFromRawWorkForceOutcomeContent(outcomeContent.Raw);
                            }
                            break;

                        case MdmCommandOutcomeSource.TammHesUpdate:
                            {
                                parsedCommand = ParseTammHesOutcomeContentForInternalCommand(outcomeContent.Raw);
                            }
                            break;

                        case MdmCommandOutcomeSource.EnelTwoBeatEnterMeterResponse:
                            {
                                parsedCommand = ParseEnelTwoBeatEnterMeterResponse(outcomeContent.Raw);
                            }
                            break;

                        case MdmCommandOutcomeSource.EnelTwoBeatEnterLPResponse:
                            {
                                parsedCommand = ParseEnelTwoBeatEnterLPResponse(outcomeContent.Raw);
                            }
                            break;

                        case MdmCommandOutcomeSource.EnelTwoBeatWriteMeterRegistersResponse:
                            {
                                parsedCommand = ParseEnelTwoBeatWriteMeterRegistersResponse(outcomeContent.Raw);
                            }
                            break;

                        case MdmCommandOutcomeSource.TammHesResponse:
                            {
                                parsedCommand = ParseTammHesResponseAsOutcomeForInternalCommand(outcomeContent.Raw);
                            }
                            break;

                        case MdmCommandOutcomeSource.DeviceCommunicationSessionStatistics:
                            {
                                parsedCommand = ParseDeviceCommunicationSessionStatisticsAsOutcomeForInternalCommand(outcomeContent.Raw);
                            }
                            break;

                        case MdmCommandOutcomeSource.StandardXmlHesIntegrationPublishReadingOrder:
                            {
                                parsedCommand = ParseStandardXmlHesIntegrationPublishReadingOrderForInternalCommand(outcomeContent.Raw);
                            }
                            break;

                        case MdmCommandOutcomeSource.StandardXmlHesIntegrationPublishCustomerManagementOrder:
                            {
                                parsedCommand = ParseStandardXmlHesIntegrationPublishCustomerManagementOrderForInternalCommand(outcomeContent.Raw);
                            }
                            break;

                        default:
                            throw new TrnNotSupportedException($"GetCommandOutcomeInfo for source {outcomeContent.Source} not supported");
                    }

                }
                else
                {
                    switch (outcomeContent.Source)
                    {
                        case MdmCommandOutcomeSource.StandardXmlHesIntegrationCustomerManagementOrderResponse:
                            {
                                parsedCommand = ParseStandardXmlHesIntegrationCustomerManagementOrderResponseForInternalCommand(outcomeContent.Raw);
                            }
                            break;

                        case MdmCommandOutcomeSource.EnelTwoBeatEnterCMOResponse:
                            {
                                parsedCommand = ParseCancellationCmoResponseForInternalCommands(outcomeContent.Raw);
                            }
                            break;

                        case MdmCommandOutcomeSource.StandardXmlHesIntegrationReadingOrderResponse:
                            {
                                parsedCommand = ParseStandardXmlHesIntegrationReadingOrderResponseForInternalCommand(outcomeContent.Raw);
                            }
                            break;

                        default:
                            throw new TrnNotSupportedException($"GetCommandOutcomeInfo for source {outcomeContent.Source} not supported");
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                UnitOfWork.Logger.WriteError(ex, $"Unable to process received command with Data {outcomeContent.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}. Error: {ex.Message}");
            }

            var commandInfo = new CommandOutcomeInfoV1()
            {
                Source = outcomeContent.Source,
            };

            if (parsedCommand != null)
            {
                commandInfo.Status = parsedCommand.Status;
                commandInfo.ExecutionDate = parsedCommand.ExecutionDate;
                commandInfo.Data.Readings = GetCommandOutcomeReadings(command, isCmoCommandForBillingReadings);
                commandInfo.Data.TammMobileReadings = GetTammMobileBillingPeriodReadings(command);
                commandInfo.Data.QuarterHourLoadProfiles = GetCommandOutcomeQuarterHourLoadProfiles(command);
                commandInfo.Data.TammMobileQuarterHourLoadProfiles = GetTammMobileQuarterHourLoadProfiles(command);

                if (parsedCommand.Status != MdmCommandStatus.Completed)
                {
                    commandInfo.FailureInfo = parsedCommand.FailureInfo;
                }
            }
            else
            {
                commandInfo.Status = MdmCommandStatus.Failed;
                commandInfo.FailureInfo = new CommandFailureInfoV1()
                {
                    Code = MdmCommandErrorCode.WrongFormat,
                    Message = errorMessage,
                };
            }

            return commandInfo;
        }

        private WorkForceCommandOutcomeContentV1 GetWorkForceCommandOutcomeContent(InternalCommandV1 command)
        {
            if (command == null || command.OutcomeContent == null)
                return null;

            WorkForceCommandOutcomeContentV1 commandOutcome = null;
            try
            {
                switch (command.OutcomeContent.Source)
                {

                    case MdmCommandOutcomeSource.StandardXmlHesIntegrationPublishCustomerManagementOrder:
                        {
                            commandOutcome = ParseStandardXmlHesIntegrationPublishCustomerManagementOrderForWorkForceOutcome(command.OutcomeContent.Raw);
                        }
                        break;

                    case MdmCommandOutcomeSource.StandardXmlHesIntegrationUnplannedOrderRequest:
                        {
                            commandOutcome = ParseStandardXmlHesIntegrationUnplannedOrderRequestForWorkForceOutcome(command.OutcomeContent.Raw);
                        }
                        break;

                    default:
                        {
                            commandOutcome = ParseRawWorkForceOutcomeContent(command.OutcomeContent.Raw);
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                string errorMessage = ex.Message;
                UnitOfWork.Logger.WriteError(ex, $"Unable to process received command for WorkForceCommandOutcomeContentV1 with Data {command.OutcomeContent.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}. Error: {ex.Message}");
            }

            return commandOutcome;
        }

        private List<InternalQuarterHourLoadProfileRawDataV1> GetCommandOutcomeQuarterHourLoadProfiles(InternalCommandV1 command)
        {
            var loadProfiles = new List<InternalQuarterHourLoadProfileRawDataV1>();
            var outcomeContent = command.OutcomeContent;

            if (outcomeContent != null)
            {
                try
                {
                    switch (outcomeContent.Source)
                    {
                        case MdmCommandOutcomeSource.StandardXmlHesIntegrationPublishCustomerManagementOrder:
                            {
                                loadProfiles = ParseStandardXmlHesIntegrationPublishCustomerManagementOrderForLoadProfiles(outcomeContent.Raw);
                            }
                            break;

                        default:
                            {
                                //Nothing to do
                            }
                            break;
                    }
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex, $"Unable to process load profiles from received command with Data {outcomeContent.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}.");
                }
            }
            else
            {
                UnitOfWork.Logger.WriteError($"Unable to process load profiles from received command {command.CleanId} : outcome content IS NULL");
            }

            if (!loadProfiles.IsNullOrEmpty())
            {
                UnitOfWork.Logger.WriteInfo($"Got {loadProfiles.Count} load profiles from command outcome. WorkOrder Id: {command.WorkOrder?.Id}");
            }

            return loadProfiles;
        }

        private List<InternalReadingRawDataV1> GetCommandOutcomeReadings(InternalCommandV1 command, bool isCmoCommandForBillingReadings)
        {
            var readings = new List<InternalReadingRawDataV1>();
            var outcomeContent = command.OutcomeContent;

            if (outcomeContent != null)
            {
                try
                {
                    switch (outcomeContent.Source)
                    {
                        case MdmCommandOutcomeSource.EnelTwoBeatPublishRRO:
                            {
                                readings = ParsePublishRroForReadings(outcomeContent.Raw);
                            }
                            break;

                        case MdmCommandOutcomeSource.EnelTwoBeatPublishCMO:
                            {
                                readings = ParsePublishCmoForReadings(outcomeContent.Raw, isCmoCommandForBillingReadings);
                            }
                            break;

                        case MdmCommandOutcomeSource.WorkForceFinalize:
                            {
                                readings = ParseWorkForceOutcomeContentForReadings(outcomeContent.Raw);
                                try
                                {
                                    FillReadingsWithDefaulDataIfApplicable(readings, command.DeviceSerialNumber);
                                }
                                catch (Exception ex)
                                {
                                    UnitOfWork.Logger.WriteError(ex, $"Command ({command.CleanId}): unable to fill Finalize Readings with default data (if needed). Error: {ex.Message}");
                                }
                            }
                            break;

                        case MdmCommandOutcomeSource.StandardXmlHesIntegrationPublishReadingOrder:
                            {
                                readings = ParseStandardXmlHesIntegrationPublishReadingOrderForReadings(outcomeContent.Raw);
                            }
                            break;

                        case MdmCommandOutcomeSource.StandardXmlHesIntegrationPublishCustomerManagementOrder:
                            {
                                readings = ParseStandardXmlHesIntegrationPublishCustomerManagementOrderForReadings(outcomeContent.Raw);
                            }
                            break;

                        case MdmCommandOutcomeSource.StandardXmlHesIntegrationUnplannedOrderRequest:
                            {
                                readings = ParseStandardXmlHesIntegrationUnplannedOrderRequestForReadings(outcomeContent.Raw);
                            }
                            break;

                        default:
                            {
                                //Nothing to do
                            }
                            break;
                    }

                    CommandOutcomeHelper.SetWorkOrderReadingsInfoByCommandCodeIfNeeded(readings, command.Code);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex, $"Unable to process readings from received command with Data {outcomeContent.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}.");
                }
            }
            else
            {
                UnitOfWork.Logger.WriteError($"Unable to process readings from received command {command.CleanId} : outcome content IS NULL");
            }

            return readings;
        }

        private List<InternalReadingRawDataV1> GetTammMobileBillingPeriodReadings(InternalCommandV1 command)
        {
            var readings = new List<InternalReadingRawDataV1>();
            var outcomeContent = command.OutcomeContent;

            if (outcomeContent != null && outcomeContent.Source == MdmCommandOutcomeSource.WorkForceFinalize)
            {
                try
                {
                    var tammMobileOutcome = GetTammMobileOutcome(outcomeContent);
                    if (tammMobileOutcome != null)
                    {
                        var mobileReadings = _tammMobileRepository.TryExtractRawReadings(tammMobileOutcome);
                        readings = mobileReadings?.Where(x => x.ReadingType == MdmReadingType.BillingPeriod).ToList() ?? new List<InternalReadingRawDataV1>();
                    }
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex, $"Unable to process tamm mobile readings from received command with Data {outcomeContent.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}.");
                }
            }

            return readings;
        }


        private List<InternalQuarterHourLoadProfileRawDataV1> GetTammMobileQuarterHourLoadProfiles(InternalCommandV1 command)
        {
            var loadProfiles = new List<InternalQuarterHourLoadProfileRawDataV1>();
            var outcomeContent = command.OutcomeContent;

            if (outcomeContent != null && outcomeContent.Source == MdmCommandOutcomeSource.WorkForceFinalize && !outcomeContent.Raw.IsNullOrEmpty())
            {
                try
                {
                    WorkForceCommandOutcomeContentV1 outcome = ParseRawWorkForceOutcomeContent(outcomeContent.Raw);
                    if (outcome != null && outcome.TammMobileOutcome != null)
                    {
                        loadProfiles = _tammMobileRepository.TryExtractRawQuarterHourLoadProfiles(outcome.TammMobileOutcome);
                        if (!loadProfiles.IsNullOrEmpty())
                        {
                            foreach (var loadProfile in loadProfiles)
                            {
                                if (loadProfile.DeviceSerialNumber.IsNullOrEmpty())
                                    loadProfile.DeviceSerialNumber = command.TargetExternalId.IfNullOrEmpty(()=>command.DeviceSerialNumber);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex, $"Unable to process tamm mobile load profiles from received command with Data {outcomeContent.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}.");
                }
            }

            return loadProfiles;
        }

        private void TrySaveTammMobileReadings(List<InternalDeviceReadingForProcessingV1> tammMobileReadings, Func<string, string> getCompleteLogMessage)
        {
            if (tammMobileReadings != null && tammMobileReadings.Count > 0)
            {
                bool readingsBulkCreateResult = false;
                try
                {
                    _repoReadings.BulkCreateForProcessing(tammMobileReadings);
                    readingsBulkCreateResult = true;
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteDebug(ex, getCompleteLogMessage($"Unable to execute tamm mobile readings bulk insert. Error: {ex.Message}"));
                    readingsBulkCreateResult = false;
                }

                if (!readingsBulkCreateResult)
                {
                    foreach (var reading in tammMobileReadings)
                    {
                        try
                        {
                            _repoReadings.CreateForProcessing(reading);

                            UnitOfWork.Logger.WriteDebug(getCompleteLogMessage($"Imported tamm mobile reading: {reading.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}"));
                        }
                        catch (Exception ex)
                        {
                            UnitOfWork.Logger.WriteError(ex, getCompleteLogMessage($"Failed to import tamm mobile reading: {reading.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}"));
                            continue;
                        }
                    }
                }
            }
        }

        private void TrySaveLoadProfiles(List<InternalDeviceLoadProfileForProcessingV1> loadProfiles, Func<string, string> getCompleteLogMessage)
        {
            if (loadProfiles != null && loadProfiles.Count > 0)
            {
                bool loadProfilesBulkCreateResult;
                try
                {
                    _repoLoadProfiles.BulkCreateForProcessing(loadProfiles, DateTime.Now);
                    loadProfilesBulkCreateResult = true;
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteDebug(ex, getCompleteLogMessage($"Unable to execute load profiles bulk insert. Error: {ex.Message}"));
                    loadProfilesBulkCreateResult = false;
                }

                if (!loadProfilesBulkCreateResult)
                {
                    var dtNow = DateTime.Now;
                    foreach (var loadProfile in loadProfiles)
                    {
                        try
                        {
                            _repoLoadProfiles.CreateForProcessing(loadProfile, dtNow);

                            UnitOfWork.Logger.WriteDebug(getCompleteLogMessage($"Imported load profile: {loadProfile.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}"));
                        }
                        catch (Exception ex)
                        {
                            UnitOfWork.Logger.WriteError(ex, getCompleteLogMessage($"Failed to import load profile: {loadProfile.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}"));
                            continue;
                        }
                    }
                }
            }
        }

        private bool HasApplicableFeature(string commandCode, CommandFeature feature, InternalWorkOrderV1 iwo)
        {
            var cmdSettings = commandCode?.GetCommandCodeSettings();

            MdmHesPluginKind? hesPlugin = null;

            if (iwo.Code == MdmWorkOrderCode.DeviceDataReading && iwo.ExecutionMode == MdmWorkOrderExecutionMode.Remote && feature == CommandFeature.TariffConfigurationStoring)
            {
                try
                {
                    hesPlugin = UnitOfWork.Masterfiles.LoadHesPluginByDeviceIdOrCompanyDefault(iwo.DeviceId, iwo.Company.Id)?.Kind;
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex);
                }
            }

            if (cmdSettings != null)
            {
                if (iwo.ExecutionMode == MdmWorkOrderExecutionMode.Remote)
                {
                    return cmdSettings.HasApplicableFeatureForRemoteExecutionMode(feature, iwo.Service, hesPlugin);
                }
                else
                    return cmdSettings.HasApplicableFeatureForWorkForceExecutionMode(feature, iwo.Service, hesPlugin);
            }
            else
                return false;
        }

        private void SaveOutboundCallingSlotsConfigurationIfNeeded(InternalCommandV1 command, InternalWorkOrderV1 iwo)
        {
            bool storing = HasApplicableFeature(command.Code, CommandFeature.OutboundCallingSlotsConfigurationStoring, iwo);

            if (storing)
            {
                IOutboundCallingSlotsConfigurationV1 outboundConfiguration = command.Content.TryDeserializeJson<OutboundCallingSlotsConfigurationV1>(UnitOfWork.Context);

                var supplyPointRawData = new InternalSupplyPointRawDataV1()
                {
                    Code = MdmSupplyPointDataCode.OutboundCallingSlotsConfiguration,
                    CompanyId = iwo.Company.Id,
                    SupplyPointId = iwo.SupplyPointId,
                    DeviceId = command.DeviceId,
                    Source = iwo.ExecutionMode.GetExternalDataSource(iwo.Flow),
                    PeriodFrom = command.OutcomeDate ?? DateTime.Now,
                    ReceivingDate = command.OutcomeDate ?? DateTime.Now,
                    RawValue = SupplyPointRawDataV1MappingHelper.BuildRawOutboundCallingSlotsConfigurationInfoValue(outboundConfiguration, UnitOfWork.Context),
                    DataSourceKind = MdmDataSourceKind.Assumed,
                };

                try
                {
                    UnitOfWork.SupplyPointInformations.Create(supplyPointRawData);

                    UnitOfWork.Logger.WriteInfo($"Update the outbound calling slots configuration associated with the supply point by command {command.CleanId}");
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex, $"Unable to update the outbound calling slots configuration associated with the supply point by command {command.CleanId}");
                    throw;
                }
            }
        }

        private void SaveTariffConfigurationIfNeeded(InternalCommandV1 command, InternalWorkOrderV1 iwo)
        {
            IWeekTariffConfigurationV1 tariffConfiguration = null;

            bool storing = HasApplicableFeature(command.Code, CommandFeature.TariffConfigurationStoring, iwo);

            if (storing)
            {
                if (iwo.ExecutionMode == MdmWorkOrderExecutionMode.Remote ||
                    (iwo.ExecutionMode == MdmWorkOrderExecutionMode.WorkForce && iwo.Flow == MdmWorkOrderFlow.ExternalHes))
                {
                    tariffConfiguration = command.Content.TryDeserializeJson<WeekTariffConfigurationV1>(UnitOfWork.Context);
                }
                else if (iwo.ErpCode == MdmWorkOrderSoftwareCode.HesGeneric && MdmWorkOrderCode.HesUnplannedWorkOrderCodes.Contains(iwo.Code))
                {
                    string tariffCode = iwo.ExternalContent?.UnplannedRequest?.ExecutionParameters?.TariffCode;
                    if (!tariffCode.IsNullOrEmpty())
                    {
                        tariffConfiguration = new WeekTariffConfigurationV1()
                        {
                            TariffCode = tariffCode,
                        };
                    }
                }
                else
                {
                    var programmingParameters = iwo.ExternalContent?.WorkForceOrder?.GetProgrammingParameters(command.Code);
                    if (programmingParameters != null)
                    {
                        tariffConfiguration = new WeekTariffConfigurationV1();
                        tariffConfiguration.Acquire(programmingParameters);
                    }
                }
            }

            if (tariffConfiguration != null)
            {
                Func<DateTime?> getDeviceCommunicationDate = () => iwo.ExecutionMode == MdmWorkOrderExecutionMode.Remote ? command.OutcomeDate : command.ExecutionDate;
                Func<DateTime?> getReceivingDate = () => command.OutcomeDate;

                try
                {
                    var deviceId = GetDeviceIdForInstallationActivityOrDefault(command, iwo);

                    var supplyPointRawData = new InternalSupplyPointRawDataV1()
                    {
                        Code = MdmSupplyPointDataCode.TariffConfiguration,
                        CompanyId = iwo.Company.Id,
                        SupplyPointId = iwo.SupplyPointId,
                        DeviceId = deviceId,
                        Source = iwo.ExecutionMode.GetExternalDataSource(iwo.Flow),
                        PeriodFrom = WeekTariffConfigurationExtensions.BuildStartDate(command.ExecutionDate ?? command.OutcomeDate ?? DateTime.Now),
                        DeviceCommunicationDate = getDeviceCommunicationDate(),
                        ReceivingDate = getReceivingDate(),
                        RawValue = SupplyPointRawDataV1MappingHelper.BuildRawTariffConfigurationInfoValue(tariffConfiguration, UnitOfWork.Context),
                        DataSourceKind = MdmDataSourceKind.Assumed,
                    };

                    UnitOfWork.SupplyPointInformations.Create(supplyPointRawData);

                    UnitOfWork.Logger.WriteInfo($"Update the tariff configuration associated with the supply point by command {command.CleanId}", TariffConfigurationLogTags.UpdateSupplyPointData);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex, $"Unable to update the tariff configuration associated with the supply point by command {command.CleanId}", TariffConfigurationLogTags.UpdateSupplyPointData);
                    throw;
                }

                try
                {
                    var deviceSerialNumber = GetDeviceSerialNumberForInstallationActivityOrDefault(command, iwo);

                    var deviceRawData = new DeviceRawDataV1()
                    {
                        AcquisitionDate = command.ExecutionDate,
                        DeviceCommunicationDate = getDeviceCommunicationDate(),
                        DeviceSerialNumber = deviceSerialNumber,
                        Kind = MdmDeviceRawDataKind.TariffConfiguration,
                        SupplyPointCode = iwo.SupplyPointCode,
                        RawValue = DeviceRawDataV1MappingHelper.BuildRawTariffConfigurationInfoValue(tariffConfiguration, UnitOfWork.Context),
                    };

                    var enabledEnelTbModules = UnitOfWork.Framework.SearchForEnabledModuleCodes(iwo.Company.Id, EnelTwoBeatWorkOrdersManagementModuleCodes);
                    MdmExternalSoftware source = MdmExternalSoftware.StandardIntegrationHes;

                    if (enabledEnelTbModules != null && enabledEnelTbModules.Count > 0)
                    {
                        source = iwo.ExecutionMode == MdmWorkOrderExecutionMode.Remote ? MdmExternalSoftware.EnelTwoBeatHes : MdmExternalSoftware.TammMobile;
                    }

                    var receivingDate = getReceivingDate();

                    var dataSourceKind = MdmDataSourceKind.Assumed;

                    UnitOfWork.DeviceDiagnostic.CreateDeviceRawData(deviceRawData, source, receivingDate, dataSourceKind);

                    UnitOfWork.Logger.WriteInfo($"Update the tariff configuration associated with the device by command {command.CleanId}", TariffConfigurationLogTags.UpdateDeviceData);
                }
                catch (Exception ex)
                {
                    _ = ex;
                    UnitOfWork.Logger.WriteWarning($"Unable to update the tariff configuration associated with the device by command {command.CleanId}", TariffConfigurationLogTags.UpdateDeviceData);
                }
            }
        }

        private void SaveConfigurationsIfNeeded(InternalCommandV1 command, InternalWorkOrderV1 iwo)
        {
            SaveTariffConfigurationIfNeeded(command, iwo);
            SaveOutboundCallingSlotsConfigurationIfNeeded(command, iwo);
        }

        private void ProcessReceivedCommandForStandardWorkOrder(InternalCommandV1 command)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"ProcessReceivedCommandForStandardWorkOrder: CleanId {command.CleanId}: Source: {command.OutcomeContent?.Source}: {message}";
            };

            Func<InternalWorkOrderV1> loadSourceWorkOrder = () =>
            {
                var item = _repoWorkOrders.Search(new InternalWorkOrderV1Filters() { Id = new TrnStringFilter(command.WorkOrder.Id) }, new TrnSearchSettingsV1() { MaxItems = 1 }).First();
                return item;
            };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Processing Content: {command?.OutcomeContent?.Raw}"));

            InternalWorkOrderV1 workOrder = loadSourceWorkOrder();
            WorkForceCommandOutcomeContentV1 workForceOutcome = null;

            switch (command.Code)
            {
                case MdmCommandCode.Installation:
                case MdmCommandCode.EmergencyInstallation:
                    {
                        InternalWarehouseDeviceInfoV1 device = null;

                        workForceOutcome = GetWorkForceCommandOutcomeContent(command);

                        if (workForceOutcome != null && workForceOutcome.Result)
                        {
                            string installedSerialNumber = GetInstalledDeviceSerialNumber(command);
                            if (!installedSerialNumber.IsNullOrWhiteSpace())
                            {
                                device = SearchWarehouseDeviceInfo(installedSerialNumber, workOrder.Service, workOrder.Company.Id);

                                if (device != null && !device.Id.IsNullOrWhiteSpace())
                                {
                                    command.DeviceId = device.Id;
                                    command.DeviceSerialNumber = device.SerialNumber;

                                    _repoCommands.UpdateDeviceInfo(command.Id, device.Id);

                                    UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Apply installed info {device.TrySerializeAsJson(UnitOfWork.Context)} to command ({command.CleanId})"));
                                }
                            }
                        }

                        if (device != null && !device.Id.IsNullOrWhiteSpace() && !device.SerialNumber.IsNullOrWhiteSpace())
                        {
                            workOrder.DeviceId = device.Id;
                            workOrder.DeviceSerialNumber = device.SerialNumber;

                            _repoWorkOrders.UpdateDeviceInfo(workOrder.Id, workOrder.DeviceId, workOrder.DeviceSerialNumber);

                            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Apply installed info {device.TrySerializeAsJson(UnitOfWork.Context)} to work order ({workOrder.CleanId})"));
                        }
                    }
                    break;

                case MdmCommandCode.Substitution:
                case MdmCommandCode.SubstitutionWithoutReprogramming:
                case MdmCommandCode.EmergencySubstitution:
                case MdmCommandCode.UnplannedSubstitution:
                    {
                        if (workOrder.Flow == MdmWorkOrderFlow.ExternalHes)
                        {
                            workForceOutcome = GetWorkForceCommandOutcomeContent(command);

                            if (workForceOutcome != null && workForceOutcome.Result)
                            {
                                string installedSerialNumber = GetInstalledDeviceSerialNumber(command);
                                if (!installedSerialNumber.IsNullOrWhiteSpace())
                                {
                                    var device = SearchWarehouseDeviceInfo(installedSerialNumber, workOrder.Service, workOrder.Company.Id);

                                    if (device != null && !device.Id.IsNullOrWhiteSpace())
                                    {
                                        command.AdditionalDeviceId = device.Id;
                                        command.AdditionalDeviceSerialNumber = device.SerialNumber;

                                        _repoCommands.UpdateAdditionalDeviceInfo(command.Id, device.Id);

                                        UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Apply additional device info {device.TrySerializeAsJson(UnitOfWork.Context)} to command ({command.CleanId})"));
                                    }
                                }
                            }

                        }
                    }
                    break;

                default:
                    //Nothing to do yet
                    break;
            }

            if (workOrder.Flow == MdmWorkOrderFlow.ExternalHes && workOrder.ExecutionMode == MdmWorkOrderExecutionMode.WorkForce)
            {
                if (workForceOutcome == null)
                    workForceOutcome = GetWorkForceCommandOutcomeContent(command);

                workOrder.ExternalContent.FinalizeReceivedDate = command.OutcomeDate ?? DateTime.Now;
                workOrder.ExternalContent.Finalize = new WorkOrderFinalizeActionContentV1()
                {
                    FinalizeDate = command.OutcomeDate ?? DateTime.Now,
                    DeviceInstallationDate = workForceOutcome?.DeviceInstallationDate,
                    DeviceRemovalDate = workForceOutcome?.DeviceRemovalDate,
                    InstalledDeviceSerialNumber = GetInstalledDeviceSerialNumber(command),
                    RemovedDeviceSerialNumber = workForceOutcome?.RemovedSerialNumber,
                    Note = workForceOutcome?.Note,
                    Outcome = workForceOutcome?.Result,
                };

                _repoWorkOrders.UpdateExternalContent(workOrder.Id, workOrder.ExternalContent);
            }

            bool isCmoForBillingReadings = IsCmoCommandForBillingReadings(command, workOrder);

            var outcomeInfo = GetCommandOutcomeInfo(command, isCmoForBillingReadings);

            var logDate = command.OutcomeDate ?? DateTime.Now;
            var log = InternalWorkOrderLogV1.Create(MdmWorkOrderPhaseKind.OutcomeReceived, command.Code, command.WorkOrder?.Id, logDate, MdmWorkOrderSoftwareCode.HesGeneric, MdmWorkOrderSoftwareCode.Tamm, true, null, MdmConstants.DefaultOperatorDescriptionForScheduler);

            command.Status = outcomeInfo.Status;
            command.ExecutionDate = outcomeInfo.ExecutionDate;

            if (command.Status == MdmCommandStatus.Completed)
            {
                if (workOrder == null)
                    workOrder = loadSourceWorkOrder();

                SaveConfigurationsIfNeeded(command, workOrder);

                log.Outcome = true;

                var readings = outcomeInfo.Data?.Readings;
                var tammMobileReadings = outcomeInfo.Data?.TammMobileReadings;
                var tammMobileToSaveReadings = new List<InternalDeviceReadingForProcessingV1>();

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Found {readings?.Count ?? 0} readings"));

                bool throwIfFails = outcomeInfo.Source.Value != MdmCommandOutcomeSource.WorkForceFinalize;
                SaveCommandReadings(command, workOrder?.DeviceSerialNumber, readings, throwIfFails, GetCompleteLogMessage);

                if (tammMobileReadings != null && tammMobileReadings.Count > 0)
                {
                    foreach (InternalReadingRawDataV1 reading in tammMobileReadings)
                    {
                        var tammMobileReading = reading.ToDeviceReadingForProcessing(command.CompanyId, command.DeviceId, command.HesTicket);
                        tammMobileToSaveReadings.Add(tammMobileReading);
                    }
                }

                TrySaveTammMobileReadings(tammMobileToSaveReadings, GetCompleteLogMessage);

                if(command.Code == MdmCommandCode.LoadProfilesReading || command.Code == MdmCommandCode.DataReadingLoadCurves)
                {
                    var tammMobileToSaveQuarterHourLoadProfiles = new List<InternalDeviceLoadProfileForProcessingV1>();
                    var tammMobileQuarterHourLoadProfiles = outcomeInfo.Data?.TammMobileQuarterHourLoadProfiles;

                    if (tammMobileQuarterHourLoadProfiles != null && tammMobileQuarterHourLoadProfiles.Count > 0)
                    {
                        foreach (InternalQuarterHourLoadProfileRawDataV1 loadProfile in tammMobileQuarterHourLoadProfiles)
                        {
                            var tammMobileToSaveQuarterHourLoadProfile = loadProfile.ToDeviceLoadProfileForProcessing(command.CompanyId, command.DeviceId, command.HesTicket);
                            tammMobileToSaveQuarterHourLoadProfiles.Add(tammMobileToSaveQuarterHourLoadProfile);
                        }
                    }

                    TrySaveLoadProfiles(tammMobileToSaveQuarterHourLoadProfiles, GetCompleteLogMessage);
                }                
            }
            else
            {
                command.FailureInfo = outcomeInfo.FailureInfo;

                log.Outcome = false;
                log.FailureInfo = outcomeInfo.FailureInfo;
            }

            SafeCreateLog(log);

            var processedCommandInfo = new InternalProcessedCommandInfoV1()
            {
                Id = command.Id,
                ExecutionDate = command.ExecutionDate,
                FailureInfo = command.FailureInfo,
                Status = command.Status,
            };

            _repoCommands.UpdateForProcessedCommandIfAllowed(processedCommandInfo);
        }

        private void SaveCommandReadings(InternalCommandV1 command, string iwoSerialNumber, List<InternalReadingRawDataV1> readings, bool throwIfFails, Func<string, string> logFunc)
        {
            if (readings != null && readings.Count > 0)
            {
                Func<string, string> getReadingDeviceId = (serialNumber) =>
                {
                    switch (command.Code)
                    {
                        case MdmCommandCode.Substitution:
                        case MdmCommandCode.SubstitutionWithoutReprogramming:
                        case MdmCommandCode.EmergencySubstitution:
                        case MdmCommandCode.UnplannedSubstitution:
                            {
                                return serialNumber == iwoSerialNumber ? command.DeviceId : command.AdditionalDeviceId;
                            }

                        default:
                            return command.DeviceId;
                    }
                };

                foreach (InternalReadingRawDataV1 reading in readings)
                {
                    try
                    {
                        string deviceId = getReadingDeviceId(reading.DeviceSerialNumber);

                        if (deviceId.IsNullOrEmpty())
                        {
                            UnitOfWork.Logger.WriteInfo(logFunc($"Unable to import reading: {reading.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}: device id not found"));
                            continue;
                        }

                        var commandReading = reading.ToDeviceReadingForProcessing(command.CompanyId, deviceId, command.HesTicket);

                        _repoReadings.CreateForProcessing(commandReading);
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex, logFunc($"Failed to import reading: {reading.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}"));
                        if (throwIfFails)
                            throw;
                    }
                }
            }
        }

        private Task ProcessInProgressStandardWorkOrdersAsync(int maxItemsPerIteration, CancellationToken cancellationToken)
        {
            Func<InternalWorkOrderV1, string, string> GetCompleteLogMessage = (iwo, message) =>
            {
                var iwoDetails = iwo != null ? $"( {iwo.CleanId} )" : "";
                return $"ProcessInProgressStandardWorkOrders:{iwoDetails} Message: {message}";
            };

            Func<string, string> GetLogMessage = (message) =>
            {
                return GetCompleteLogMessage(null, message);
            };

            var filters = new WorkOrderV1Filters();
            filters.Status = new TrnEnumArrayFilter<MdmWorkOrderStatus>(MdmWorkOrderStatus.InProgress);
            filters.RequestMacroPhaseStatus = new TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus>(MdmWorkOrderMacroPhaseStatus.Completed);
            filters.ExecutionMacroPhaseStatus = new TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus>(MdmWorkOrderMacroPhaseStatus.New, MdmWorkOrderMacroPhaseStatus.InProgress);
            filters.MassiveWorkOrderId = new TrnStringFilter() { Mode = TrnFilterMode.Null };

            Func<int, CancellationToken, Task<MarkedData<InternalWorkOrderV1>>> getDataToBeProcessed = (maxItems, ct) =>
            {
                var searchSettings = new TrnSearchSettingsV1() { MaxItems = maxItems };

                var markedWorkOrders = MarkWorkOrders(filters, searchSettings);
                return Task.FromResult(markedWorkOrders);
            };

            Func<InternalWorkOrderV1, CancellationToken, Task> onProcessItem = (iwo, ct) =>
            {
                ApplyStandardProcessingStrategyForInProgressWorkOrder(iwo, GetCompleteLogMessage);
                return Task.CompletedTask;
            };

            Func<CancellationToken, Task> onFinishWithoutDataToBeProcessed = ct =>
            {
                UnitOfWork.Logger.WriteDebug(GetLogMessage("No work orders in progress found! Exiting..."));
                return Task.CompletedTask;
            };

            Func<List<string>, CancellationToken, Task> onFinishProcessing = (markers, ct) =>
            {
                UnmarkWorkOrders(markers, GetLogMessage);
                return Task.CompletedTask;
            };

            return ApplyCompletedProcessingStrategyAsync(maxItemsPerIteration, getDataToBeProcessed, onProcessItem, onFinishWithoutDataToBeProcessed, onFinishProcessing, cancellationToken);
        }

        private void ApplyStandardProcessingStrategyForInProgressWorkOrder(InternalWorkOrderV1 iwo, Func<InternalWorkOrderV1, string, string> getCompleteLogMessage)
        {
            var remoteThreshold = DateTime.Now.AddHours(-MdmConstants.DefaultHoursThresholdForExpiredDataReadingRemoteWorkOrder);

            if (iwo.IsRemoteDataReading && iwo.DueDate <= remoteThreshold)
            {
                FillDataForEndedDataReadingWorkOrder(iwo);

                _repoWorkOrders.Update(iwo);
            }
            else
            {
                List<InternalCommandV1> commands = _repoCommands.SearchForCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, null, new TrnSearchSettingsV1());

                bool atLeastOneCommandInFailedStatus = false;
                bool atLeastOneCommandInReceivedStatus = false;
                bool atLeastOneCommandInNewStatus = false;
                bool atLeastOneCommandInPendingStatus = false;
                bool noCommandsOrAllCompleted = false;
                bool noCommands = false;

                if (commands?.Count() > 0)
                {
                    atLeastOneCommandInFailedStatus = commands.Any(x => x.Status == MdmCommandStatus.Failed);
                    atLeastOneCommandInReceivedStatus = commands.Any(x => x.Status == MdmCommandStatus.Received);
                    atLeastOneCommandInNewStatus = commands.Any(x => x.Status == MdmCommandStatus.New);
                    atLeastOneCommandInPendingStatus = commands.Any(x => x.Status == MdmCommandStatus.Pending);

                    noCommandsOrAllCompleted = commands.All(x => x.Status == MdmCommandStatus.Completed);
                }
                else
                {
                    noCommandsOrAllCompleted = noCommands = true;
                }

                List<InternalCommandV1> newBuiltCommands = new List<InternalCommandV1>();

                bool mustUpdateWorkOrder = true;
                bool mustUpdateWorkOrderDeviceInfo = false;

                if (noCommandsOrAllCompleted)
                {
                    if (commands?.Count() > 0)
                    {
                        switch (iwo.Code)
                        {
                            case MdmWorkOrderCode.Installation:
                                {
                                    var insCommand = commands.Where(x => x.Code == MdmCommandCode.Installation).First();

                                    if (insCommand.DeviceId.IsNullOrWhiteSpace())
                                    {
                                        string installedSerialNumber = GetInstalledDeviceSerialNumber(iwo, insCommand);

                                        var installedDevice = !installedSerialNumber.IsNullOrWhiteSpace() ? SearchWarehouseDeviceInfo(installedSerialNumber, iwo.Service, iwo.Company.Id) : null;

                                        if (installedDevice != null && !installedDevice.Id.IsNullOrWhiteSpace())
                                        {
                                            insCommand.DeviceId = installedDevice.Id;
                                            insCommand.DeviceSerialNumber = installedSerialNumber;
                                            _repoCommands.UpdateDeviceInfo(insCommand.Id, installedDevice.Id);
                                        }
                                        else
                                            UnitOfWork.Logger.WriteError(getCompleteLogMessage(iwo, $"Unable to retrieve uniquely warehouse meter info for installed serial number {installedSerialNumber} of work order ( {iwo.CleanId} )."));

                                    }

                                    if ((iwo.DeviceId.IsNullOrWhiteSpace() && !insCommand.DeviceId.IsNullOrWhiteSpace()) || (iwo.DeviceSerialNumber.IsNullOrWhiteSpace() && !insCommand.DeviceSerialNumber.IsNullOrWhiteSpace()))
                                    {
                                        if (iwo.DeviceSerialNumber.IsNullOrWhiteSpace())
                                            iwo.DeviceSerialNumber = insCommand.DeviceSerialNumber;

                                        if (iwo.DeviceId.IsNullOrWhiteSpace())
                                            iwo.DeviceId = insCommand.DeviceId;

                                        mustUpdateWorkOrderDeviceInfo = true;
                                    }
                                }
                                break;
                            case MdmWorkOrderCode.Removal:
                                {
                                    //nothing to do yet                                            
                                }
                                break;
                            case MdmWorkOrderCode.Substitution:
                            case MdmWorkOrderCode.EmergencySubstitution:
                            case MdmWorkOrderCode.UnplannedSubstitution:
                            case MdmWorkOrderCode.SubstitutionWithoutReprogramming:
                                {
                                    switch (iwo.Flow)
                                    {
                                        case MdmWorkOrderFlow.ExternalHes:
                                            {
                                                //nothing to do yet                                            
                                            }
                                            break;

                                        case MdmWorkOrderFlow.Standard:
                                        default:
                                            {
                                                var installedDeviceCommandsWithoutDeviceInfo = commands.Where(x => x.DeviceId.IsNullOrWhiteSpace() && x.Code != MdmCommandCode.Removal && x.Code != MdmCommandCode.RemoveDeviceFromHes);
                                                if (installedDeviceCommandsWithoutDeviceInfo?.Count() > 0)
                                                {
                                                    var insCommand = commands.Where(x => x.Code == MdmCommandCode.Installation).FirstOrDefault();

                                                    if (insCommand != null)
                                                    {
                                                        UpdateInstallationCommandDeviceInfoIfNeeded(insCommand, iwo);

                                                        if (!insCommand.DeviceId.IsNullOrWhiteSpace())
                                                        {
                                                            var insNextCommandsWithoutDeviceInfo = installedDeviceCommandsWithoutDeviceInfo.Where(x => x.Code != MdmCommandCode.Installation);
                                                            insNextCommandsWithoutDeviceInfo.Each(x =>
                                                            {
                                                                x.DeviceId = insCommand.DeviceId;
                                                                _repoCommands.UpdateDeviceInfo(x.Id, x.DeviceId);
                                                            });
                                                        }
                                                    }
                                                }
                                            }
                                            break;
                                    }
                                }
                                break;
                            default:
                                {
                                    //nothing to do yet
                                }
                                break;
                        }
                    }

                    var defaultWoSettings = _repoSwSettings.SearchForCompanyDefaultWorkOrderCommandSettings(iwo.Company.Id);
                    var hesPlugin = GetHesPluginForWorkOrder(iwo.Code, iwo.Company.Id, iwo.DeviceSerialNumber);

                    newBuiltCommands = BuildNewCommands(iwo, commands, defaultWoSettings, hesPlugin);

                    bool isCompletedWorkOrder = newBuiltCommands?.Count() == 0;

                    if (isCompletedWorkOrder)
                        FillDataForCompletedWorkOrder(iwo);
                    else
                        mustUpdateWorkOrder = false || mustUpdateWorkOrderDeviceInfo;

                }
                else if (atLeastOneCommandInFailedStatus)
                {
                    var failedCommand = commands.FirstOrDefault(x => x.Status == MdmCommandStatus.Failed);
                    if (IsCommandRetryEnabled(failedCommand))
                    {
                        UpdateCommandForRetryIfNecessary(failedCommand);

                        mustUpdateWorkOrder = false;
                    }
                    else
                    {
                        FillDataForAtLeastOneCommandInFailedStatusWorkOrder(iwo);
                    }
                }
                else if ((atLeastOneCommandInPendingStatus || atLeastOneCommandInReceivedStatus) && iwo.ExecutionStatus != MdmWorkOrderMacroPhaseStatus.InProgress)
                {
                    FillDataForInProgressWorkOrder(iwo);
                }
                else
                    mustUpdateWorkOrder = false || mustUpdateWorkOrderDeviceInfo;

                //aggiornamento stati
                try
                {
                    //Salvataggio nuovi comandi
                    if (newBuiltCommands?.Count() > 0)
                    {
                        bool areDefaultWorkForceCommands = noCommands && iwo.ExecutionMode == MdmWorkOrderExecutionMode.WorkForce;

                        foreach (var newBuiltCommand in newBuiltCommands)
                        {
                            try
                            {
                                if (areDefaultWorkForceCommands)
                                {
                                    ApplyDefaultStatusToBuiltCommandIfAllowed(newBuiltCommand, iwo.ExecutionMode, iwo.Flow);
                                }

                                var createdCommand = _repoCommands.Create(newBuiltCommand);
                                UnitOfWork.Logger.WriteDebug(getCompleteLogMessage(iwo, $"Create new command ({newBuiltCommand.Code}) in ({newBuiltCommand.Status}) status"));
                            }
                            catch (Exception ex)
                            {
                                UnitOfWork.Logger.WriteError(getCompleteLogMessage(iwo, $"Unable to create command for work order ( {iwo.CleanId} ). Error: {ex.Message}"));
                                //Poichè sono state rimosse le transazioni potrebbe essere già stato creato, verifico
                                ThrowIfNotFoundWorkOrderCommand(iwo, newBuiltCommand.Code);
                            }
                        }

                        bool atLeastOneNewBuiltCommandInFailedStatus = newBuiltCommands.Any(x => x.Status == MdmCommandStatus.Failed);
                        if (atLeastOneNewBuiltCommandInFailedStatus)
                        {
                            FillDataForAtLeastOneCommandInFailedStatusWorkOrder(iwo, MdmWorkOrderErrorCode.CommandCreationFailed);
                            mustUpdateWorkOrder = true;
                        }
                    }

                    if (iwo.Status == MdmWorkOrderStatus.Completed || iwo.Status == MdmWorkOrderStatus.Failed)
                    {
                        if (iwo.Flow == MdmWorkOrderFlow.Standard)
                        {
                            //TODO: entry point dove calcolare le difformità tra mobile e finalize 
                        }
                    }

                    if (mustUpdateWorkOrder)
                        _repoWorkOrders.Update(iwo);

                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(getCompleteLogMessage(iwo, $"Unable to update in progress work order ({iwo?.CleanId}). Error: {ex.Message}"));
                    throw;
                }
                ;
            }
        }

        private void UpdateCommandForRetryIfNecessary(InternalCommandV1 failedCommand)
        {
            try
            {
                if (failedCommand == null || failedCommand.RequestSentDate == null)
                    return;
                var requestSentDate = failedCommand.RequestSentDate.Value;

                var woSettings = _repoSwSettings.SearchForCompanyDefaultWorkOrderCommandSettings(failedCommand.CompanyId);

                var retryIntervalMinutes = woSettings?.RetryIntervalMinutes ?? DefaultCommandRetryIntervalMinutes;

                var now = DateTime.Now;
                if (requestSentDate.AddMinutes(retryIntervalMinutes) <= now)
                {
                    UnitOfWork.Logger.WriteInfo($"Updating command {failedCommand.CleanId} for retry");

                    var affectedItems = _repoCommands.UpdateFailedStatusForRetry(failedCommand);
                    if (affectedItems != 1)
                    {
                        UnitOfWork.Logger.WriteError($"Error updating command status for retry. Updated items: {affectedItems}");
                    }
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Error updating command status to Pending for command {failedCommand.CleanId}");
            }
        }

        private bool IsCommandRetryEnabled(InternalCommandV1 command)
        {
            if (command?.Code == null)
                return false;

            if (!RetryableCommandCodes.Contains(command.Code))
                return false;

            bool isModuleEnabled = UnitOfWork.Framework.IsModuleCodeEnabled(command.CompanyId, MdmSwSettingConstants.ModuleCodeForAutomaticSchedulerForNonMassiveProcesses);

            if (isModuleEnabled)
                return true;

            return false;
        }

        private void FillDataForInProgressWorkOrder(InternalWorkOrderV1 iwo)
        {
            iwo.SetExecutionStatus(MdmWorkOrderMacroPhaseStatus.InProgress);
        }

        private void FillDataForAtLeastOneCommandInFailedStatusWorkOrder(InternalWorkOrderV1 iwo, string failureCode = MdmWorkOrderErrorCode.ExecutionMacroPhaseFailed)
        {
            iwo.FailureInfo = new WorkOrderFailureInfoV1() { Code = failureCode };
            iwo.SetExecutionStatus(MdmWorkOrderMacroPhaseStatus.Failed);
            if (!iwo.IsRemoteDataReading && !iwo.IsWorkForceDataReadingWithExternalHesFlow)
            {
                iwo.SetFinalStatus(MdmWorkOrderStatus.Failed);
                iwo.SetCommunicationStatusIfApplicable(MdmWorkOrderMacroPhaseStatus.New);
            }
            else
            {
                FillDataForEndedDataReadingWorkOrder(iwo);
            }
        }

        private void FillDataForCompletedWorkOrder(InternalWorkOrderV1 iwo)
        {
            iwo.SetExecutionStatus(MdmWorkOrderMacroPhaseStatus.Completed);
            if (!iwo.IsRemoteDataReading && !iwo.IsWorkForceDataReadingWithExternalHesFlow)
            {
                iwo.SetFinalStatus(MdmWorkOrderStatus.Completed);
                iwo.SetCommunicationStatusIfApplicable(MdmWorkOrderMacroPhaseStatus.New);
            }
            else
            {
                FillDataForEndedDataReadingWorkOrder(iwo);
            }
        }

        private void FillDataForEndedDataReadingWorkOrder(InternalWorkOrderV1 iwo)
        {
            if (iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New || iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress)
            {
                iwo.SetExecutionStatus(MdmWorkOrderMacroPhaseStatus.Failed);
                iwo.FailureInfo = new WorkOrderFailureInfoV1() { Code = MdmWorkOrderErrorCode.Expired };
            }

            if (iwo.IsCommunicationMacroPhaseApplicable())
                iwo.SetCommunicationStatus(MdmWorkOrderMacroPhaseStatus.New);
            else
            {
                iwo.Status = iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed ? MdmWorkOrderStatus.Completed : MdmWorkOrderStatus.Failed;
            }
        }

        /// <summary>
        /// Process remote data reading work orders to check if it is necessary to communicate the outcome to the erp
        /// </summary>
        private void ProcessRemoteDataReadingWorkOrders(int maxItemsPerIteration)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"ProcessRemoteDataReadingWorkOrders: {message}";
            };

            List<string> processingMarkers = new List<string>();

            bool allWorkOrdersProcessed = false;

            while (!allWorkOrdersProcessed)
            {
                try
                {
                    UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("Search for remote data reading work orders ..."));

                    WorkOrderV1Filters filters = new WorkOrderV1Filters();
                    filters.Code = new TrnStringArrayFilter(MdmWorkOrderCode.DataReading);
                    filters.ExecutionMode = new TrnEnumArrayFilter<MdmWorkOrderExecutionMode>(MdmWorkOrderExecutionMode.Remote);
                    filters.CommunicationMacroPhaseStatus = new TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus>(MdmWorkOrderMacroPhaseStatus.Disabled);
                    filters.DueDate = new TrnDateTimeFilter() { Value = DateTime.Now, Mode = TrnFilterMode.LesserOrEqual };

                    var searchSettings = new TrnSearchSettingsV1() { MaxItems = maxItemsPerIteration };

                    var markedWorkOrders = MarkWorkOrders(filters, searchSettings);
                    var iwoItems = markedWorkOrders.Items;

                    if (iwoItems == null || iwoItems.Count() == 0)
                    {
                        UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("No remote data reading work orders found! Exiting..."));
                        allWorkOrdersProcessed = true;
                        continue;
                    }

                    UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Found {iwoItems.Count()} remote data reading work orders"));

                    processingMarkers.Add(markedWorkOrders.Marker);

                    // 2) Processing items
                    foreach (InternalWorkOrderV1 iwo in iwoItems)
                    {
                        try
                        {
                            FillDataForEndedDataReadingWorkOrder(iwo);

                            _repoWorkOrders.Update(iwo);

                            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Processing completed for work order ( {iwo.CleanId} )"));

                        }
                        catch (Exception ex)
                        {
                            UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage($"An error occurred with work order ( {iwo.CleanId} )"));
                        }

                    }
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage("An error occurred"));
                }
            }

            // 3) Removing mark after processing
            UnmarkWorkOrders(processingMarkers, GetCompleteLogMessage);
        }

        private Task ProcessInCancellationStandardWorkOrdersAsync(int maxItemsPerIteration, CancellationToken cancellationToken)
        {
            Func<InternalWorkOrderV1, string, string> GetCompleteLogMessage = (iwo, message) =>
            {
                var iwoDetails = iwo != null ? $"( {iwo.CleanId} )" : "";
                return $"ProcessInCancellationStandardWorkOrders:{iwoDetails} Message: {message}";
            };

            Func<string, string> GetLogMessage = (message) =>
            {
                return GetCompleteLogMessage(null, message);
            };

            var filters = new WorkOrderV1Filters();
            filters.Status = new TrnEnumArrayFilter<MdmWorkOrderStatus>(MdmWorkOrderStatus.InCancellation);
            filters.MassiveWorkOrderId = new TrnStringFilter() { Mode = TrnFilterMode.Null };

            Func<int, CancellationToken, Task<MarkedData<InternalWorkOrderV1>>> getDataToBeProcessed = (maxItems, ct) =>
            {
                var searchSettings = new TrnSearchSettingsV1() { MaxItems = maxItems };

                var markedWorkOrders = MarkWorkOrders(filters, searchSettings);
                return Task.FromResult(markedWorkOrders);
            };

            Func<InternalWorkOrderV1, CancellationToken, Task> onProcessItem = (iwo, ct) =>
            {
                ApplyStandardProcessingStrategyForInCancellationWorkOrder(iwo, GetCompleteLogMessage);
                return Task.CompletedTask;
            };

            Func<CancellationToken, Task> onFinishWithoutDataToBeProcessed = ct =>
            {
                UnitOfWork.Logger.WriteDebug(GetLogMessage("No work orders in cancellation found! Exiting..."));
                return Task.CompletedTask;
            };

            Func<List<string>, CancellationToken, Task> onFinishProcessing = (markers, ct) =>
            {
                UnmarkWorkOrders(markers, GetLogMessage);
                return Task.CompletedTask;
            };

            return ApplyCompletedProcessingStrategyAsync(maxItemsPerIteration, getDataToBeProcessed, onProcessItem, onFinishWithoutDataToBeProcessed, onFinishProcessing, cancellationToken);
        }


        private void ApplyStandardProcessingStrategyForInCancellationWorkOrder(InternalWorkOrderV1 iwo, Func<InternalWorkOrderV1, string, string> getCompleteLogMessage)
        {
            List<InternalCommandV1> woCommands = _repoCommands.SearchForCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, null, new TrnSearchSettingsV1());

            bool atLeastOneCommandInReceivedStatus = false;

            if (woCommands?.Count() > 0)
            {
                atLeastOneCommandInReceivedStatus = woCommands.Any(x => x.Status == MdmCommandStatus.Received);
            }

            if (atLeastOneCommandInReceivedStatus)
            {
                UnitOfWork.Logger.WriteInfo(getCompleteLogMessage(iwo, $"Waiting received command outcome to be processed"));

                return;
            }

            if (iwo.ExecutionMode == MdmWorkOrderExecutionMode.WorkForce && iwo.Flow == MdmWorkOrderFlow.Standard)
            {
                bool result = false;

                var canceledInfo = GetParametersForCanceledWorkOrder();

                UnitOfWork.Transactional(inTransaction =>
                {
                    result = _repoWorkOrders.CancelIfNotInFinalStatus(iwo.Id, true, canceledInfo.WoFailureInfo, canceledInfo.EndDate, null, canceledInfo.NewExecutionStatus, null, canceledInfo.CancellationRequest, null, null) > 0;
                    if (result)
                    {
                        CreateCanceledLog(iwo, canceledInfo.WoFailureInfo, null);
                    }
                });

                if (result)
                {
                    FillForCanceledWorkOrder(iwo, canceledInfo.WoFailureInfo, canceledInfo.NewExecutionStatus, canceledInfo.EndDate);

                    UnitOfWork.Logger.WriteInfo(getCompleteLogMessage(iwo, $"Updated to {iwo.Status} status"), WorkOrderLogTags.Cancellation, iwo.CleanId);
                }
                else
                {
                    UnitOfWork.Logger.WriteError(getCompleteLogMessage(iwo, $"Unable to cancel, work order already in final status?"), WorkOrderLogTags.Cancellation, iwo.CleanId);
                }

                return;
            }

            if (iwo.ExecutionMode == MdmWorkOrderExecutionMode.Remote || iwo.Flow == MdmWorkOrderFlow.ExternalHes)
            {
                var cancellationCommand = _repoCommands.SearchForAdditionalCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters() { Code = new TrnStringFilter(MdmCommandCode.Cancellation) }, new TrnSearchSettingsV1()).LastOrDefault();

                if (!woCommands.IsNullOrEmpty() && woCommands.Any(x => x.Status is MdmCommandStatus.Completed or MdmCommandStatus.Failed))
                {
                    if (cancellationCommand != null)
                    {
                        bool updateCancellationCommand = false;

                        switch (cancellationCommand.Status)
                        {
                            case MdmCommandStatus.New:
                                {
                                    cancellationCommand.Status = MdmCommandStatus.Canceled;
                                    cancellationCommand.FailureInfo = new CommandFailureInfoV1()
                                    {
                                        Code = MdmCommandErrorCode.Canceled
                                    };
                                    updateCancellationCommand = true;
                                }
                                break;

                            case MdmCommandStatus.Pending:
                                {
                                    cancellationCommand.Status = MdmCommandStatus.Failed;
                                    cancellationCommand.FailureInfo = new CommandFailureInfoV1()
                                    {
                                        Code = MdmCommandErrorCode.Canceled
                                    };
                                    updateCancellationCommand = true;
                                }
                                break;

                            default:
                                //Nothing to do
                                updateCancellationCommand = false;
                                break;
                        }

                        if (updateCancellationCommand)
                            _repoCommands.UpdateAdditionalCommandStatusInfo(cancellationCommand.Id, cancellationCommand.Status, cancellationCommand.FailureInfo);

                    }

                    iwo.Status = MdmWorkOrderStatus.InProgress;
                    bool result = _repoWorkOrders.UpdateStatusInfo(iwo.Id, iwo.Status, iwo.RequestStatus, iwo.ExecutionStatus, iwo.CommunicationStatus) > 0;

                    if (result)
                    {
                        CreateCancellationFailedLog(iwo);

                        UnitOfWork.Logger.WriteInfo(getCompleteLogMessage(iwo, $"Unable to cancel work order: cancellation command failed. Updated to {iwo.Status} status."), WorkOrderLogTags.Cancellation, iwo.CleanId);
                    }
                    else
                    {
                        UnitOfWork.Logger.WriteError(getCompleteLogMessage(iwo, $"Unable to update to {iwo.Status} status"), WorkOrderLogTags.Cancellation, iwo.CleanId);
                    }

                    return;
                }


                if (cancellationCommand != null)
                {
                    if (cancellationCommand.Status == MdmCommandStatus.Completed)
                    {
                        var canceledInfo = GetParametersForCanceledWorkOrder();

                        iwo.SetFinalStatus(MdmWorkOrderStatus.Canceled);
                        iwo.ExecutionStatus = MdmWorkOrderMacroPhaseStatus.Failed;
                        iwo.SetCommunicationStatusIfApplicable(MdmWorkOrderMacroPhaseStatus.New);
                        iwo.FailureInfo = canceledInfo.WoFailureInfo;

                        bool result = false;
                        int canceledcommandsCount = 0;

                        UnitOfWork.Transactional(inTransaction =>
                        {
                            result = _repoWorkOrders.CancelIfNotInFinalStatus(iwo.Id, true, canceledInfo.WoFailureInfo, canceledInfo.EndDate, null, iwo.ExecutionStatus, iwo.CommunicationStatus, null, null, null) > 0;
                            if (result)
                            {
                                canceledcommandsCount = _repoCommands.CancelAllWorkOrderCommandsNotInFinalStatus(iwo.Id, canceledInfo.CmdFailureInfo);

                                CreateCanceledLog(iwo, canceledInfo.WoFailureInfo, null);
                            }
                        });

                        if (result)
                        {
                            UnitOfWork.Logger.WriteInfo(getCompleteLogMessage(iwo, $"Updated to {iwo.Status} status"), WorkOrderLogTags.Cancellation, iwo.CleanId);
                        }
                        else
                        {
                            UnitOfWork.Logger.WriteError(getCompleteLogMessage(iwo, $"Unable to cancel, work order already in final status?"), WorkOrderLogTags.Cancellation, iwo.CleanId);
                        }

                        return;
                    }

                    if (cancellationCommand.Status == MdmCommandStatus.Failed)
                    {
                        iwo.Status = MdmWorkOrderStatus.InProgress;

                        bool result = _repoWorkOrders.UpdateStatusInfo(iwo.Id, iwo.Status, iwo.RequestStatus, iwo.ExecutionStatus, iwo.CommunicationStatus) > 0;

                        if (result)
                        {
                            CreateCancellationFailedLog(iwo);

                            UnitOfWork.Logger.WriteInfo(getCompleteLogMessage(iwo, $"Unable to cancel work order: cancellation command failed. Updated to {iwo.Status} status."), WorkOrderLogTags.Cancellation, iwo.CleanId);
                        }
                        else
                        {
                            UnitOfWork.Logger.WriteError(getCompleteLogMessage(iwo, $"Unable to update to {iwo.Status} status"), WorkOrderLogTags.Cancellation, iwo.CleanId);
                        }

                        return;
                    }
                }
            }
        }

        private void ProcessReceivedCancellationCommand(InternalCommandV1 command)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"ProcessReceivedCancellationCommand: CleanId {command.CleanId}: Source: {command.OutcomeContent?.Source}: {message}";
            };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Processing Content: {command?.OutcomeContent?.Raw}"));

            var outcomeInfo = GetCommandOutcomeInfo(command, false);

            command.Status = outcomeInfo.Status;
            command.ExecutionDate = outcomeInfo.ExecutionDate;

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

            _repoCommands.UpdateForProcessedAdditionalCommandIfAllowed(processedCommandInfo);
        }


        private void CleanupMarkedWorkOrders(CancellationToken cancellationToken)
        {
            string cleanupTag = GetCleanupProcessingMarker();

            int cleanedUpWorkOrders = _repoWorkOrders.UnmarkForCleanup(cleanupTag);

            UnitOfWork.Logger.WriteDebug($"Removed processing markers older than \"{cleanupTag}\" for {cleanedUpWorkOrders} Work Orders");
        }

        private void CleanupMarkedWorkOrderActions(CancellationToken cancellationToken)
        {
            long cleanupTag = GetCleanupNumericProcessingMarker();

            int cleanedUpWorkOrders = _repoWorkOrders.UnmarkActionsForCleanup(cleanupTag);

            UnitOfWork.Logger.WriteDebug($"Removed processing markers older than \"{cleanupTag}\" for {cleanedUpWorkOrders} Work Order Actions");
        }

        private void CleanupMarkedCommands(CancellationToken cancellationToken)
        {
            string cleanupTag = GetCleanupProcessingMarker();

            int cleanedUpCommands = _repoCommands.UnmarkWorkOrderCommandsForCleanup(cleanupTag);

            UnitOfWork.Logger.WriteDebug($"Removed processing markers older than \"{cleanupTag}\" for {cleanedUpCommands} Commands");
        }

        private void CleanupMarkedCommandsRawData(CancellationToken cancellationToken)
        {
            long cleanupMarker = GetCleanupNumericProcessingMarker();

            int cleanedUpItems = _repoCommandsRawData.UnmarkForCleanup(cleanupMarker);

            UnitOfWork.Logger.WriteDebug($"Removed processing markers older than \"{cleanupMarker}\" for {cleanedUpItems} Raw Commands");
        }

        private void CleanupMarkedAdditionalCommands(CancellationToken cancellationToken)
        {
            string cleanupTag = GetCleanupProcessingMarker();

            int cleanedUpCommands = _repoCommands.UnmarkWorkOrderAdditionalCommandsForCleanup(cleanupTag);

            UnitOfWork.Logger.WriteDebug($"Removed processing markers older than \"{cleanupTag}\" for {cleanedUpCommands} Additional Commands");
        }

        private void UnmarkWorkOrders(List<string> tags, Func<string, string> logMessage)
        {
            int unmarkedWorkOrders = _repoWorkOrders.Unmark(tags);
            UnitOfWork.Logger.WriteDebug(logMessage($"Removed processing markers \"{tags.SafeJoin(TrnSeparators.PropertiesSeparator)}\" for {unmarkedWorkOrders} Work Orders"));
        }

        private void UnmarkCommands(IEnumerable<string> tags, Func<string, string> logMessage)
        {
            int unmarkedCommands = _repoCommands.UnmarkWorkOrderCommands(tags.ToList());
            UnitOfWork.Logger.WriteDebug(logMessage($"Removed processing markers \"{tags.SafeJoin(TrnSeparators.PropertiesSeparator)}\" for {unmarkedCommands} Commands"));
        }

        private void UnmarkAdditionalCommands(IEnumerable<string> tags, Func<string, string> logMessage)
        {
            int unmarkedCommands = _repoCommands.UnmarkWorkOrderAdditionalCommands(tags.ToList());
            UnitOfWork.Logger.WriteDebug(logMessage($"Removed processing markers \"{tags.SafeJoin(TrnSeparators.PropertiesSeparator)}\" for {unmarkedCommands}  Additional Commands"));
        }

        private MarkedData<InternalCommandV1> MarkCommandsWorkOrders(TrnStringArrayFilter workOrderCode, TrnEnumArrayFilter<MdmWorkOrderStatus> workOrderStatus, MdmCommandStatus commandStatus, TrnStringArrayFilter commandCode, TrnStringArrayFilter erpCode, TrnEnumFilter<MdmWorkOrderExecutionMode> executionMode, TrnSearchSettingsV1 settings)
        {
            string processingMarker = GetNewProcessingMarker();

            workOrderCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.NotEqual }, TrnFilterMode.Equal);
            workOrderStatus?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.NotEqual }, TrnFilterMode.Equal);
            commandCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.NotEqual }, TrnFilterMode.Equal);
            erpCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.NotEqual }, TrnFilterMode.Equal);
            executionMode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.NotEqual }, TrnFilterMode.Equal);

            var markedCommmands = new MarkedData<InternalCommandV1>() { Marker = processingMarker };

            markedCommmands.Items = _repoCommands.Mark(processingMarker, workOrderCode, workOrderStatus, commandStatus, commandCode, erpCode, executionMode, settings);

            UnitOfWork.Logger.WriteDebug($"Marked for processing with tag \"{processingMarker}\" {markedCommmands.Items?.Count()} commands of pending work orders");

            return markedCommmands;
        }

        private MarkedData<InternalCommandV1> MarkAdditionalCommandsWorkOrders(TrnEnumArrayFilter<MdmWorkOrderStatus> workOrderStatus, MdmCommandStatus commandStatus, TrnStringArrayFilter commandCode, TrnEnumFilter<MdmWorkOrderExecutionMode> executionMode, TrnSearchSettingsV1 settings)
        {
            string processingMarker = GetNewProcessingMarker();

            workOrderStatus?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.NotEqual }, TrnFilterMode.Equal);
            commandCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.NotEqual }, TrnFilterMode.Equal);
            executionMode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.NotEqual }, TrnFilterMode.Equal);

            var markedCommmands = new MarkedData<InternalCommandV1>() { Marker = processingMarker };

            markedCommmands.Items = _repoCommands.MarkWorkOrderAdditionalCommands(processingMarker, workOrderStatus, commandStatus, commandCode, executionMode, settings);

            UnitOfWork.Logger.WriteDebug($"Marked for processing with tag \"{processingMarker}\" {markedCommmands.Items?.Count()} additional commands of pending work orders");

            return markedCommmands;
        }

        private MarkedData<InternalWorkOrderV1> MarkWorkOrders(WorkOrderV1Filters filters, TrnSearchSettingsV1 settings, IEnumerable<MdmWorkOrderFlow> flowItems = null)
        {
            string processingMarker = GetNewProcessingMarker();

            var markedWorkOrders = new MarkedData<InternalWorkOrderV1>() { Marker = processingMarker };
            markedWorkOrders.Items = _repoWorkOrders.Mark(processingMarker, filters, flowItems, settings);
            UnitOfWork.Logger.WriteDebug($"Marked for processing with tag \"{processingMarker}\" {markedWorkOrders.Items?.Count()} wo items");

            return markedWorkOrders;
        }

        public async Task ImportCommandsRawDataAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"ImportCommandsRawData: {message}"; };

            Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
            {
                long marker = GetNewNumericProcessingMarker();

                int markedCount = _repoCommandsRawData.Mark(marker, maxItems);
                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"marked {markedCount} items"));

                int importedCount = _repoCommandsRawData.Import(marker);
                UnitOfWork.Logger.WriteInfo(GetCompleteLogMessage($"imported {importedCount} items"));


                int deletedCount = _repoCommandsRawData.Delete(marker);
                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"deleted {deletedCount} items"));

                return Task.FromResult(markedCount);
            };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START PROCEDURE"));

            try
            {
                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);

                maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

                await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage($"An error occurred while Importing commands raw data"));
            }

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END PROCEDURE"));
        }

        public async Task ValidateAndProcessIncomingRequestsAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"ValidateAndProcessIncomingRequests: {message}";
            };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START Scheduler Instance"));

            maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);

            maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

            await ApplyTerranovaMassiveWorkOrdersMasterfilesValidationStrategyAsync(maxItemsPerIteration, maxIterations, cancellationToken)
                .ConfigureAwait(false);

            await ApplyRemoteMassiveDataReadingWorkOrderSecondLevelValidationStrategyAsync(cancellationToken)
              .ConfigureAwait(false);

            await ApplyRemoteMassiveDataReadingWorkOrderBuildCommandsStrategyAsync(maxItemsPerIteration, maxIterations, cancellationToken)
                .ConfigureAwait(false);

            await ApplyRemoteMassiveStandardWorkOrderBuildCommandsStrategyAsync(maxItemsPerIteration, maxIterations, cancellationToken)
                .ConfigureAwait(false);

            await ApplyWorkForceMassiveWorkOrderBuildCommandsStrategyAsync(maxItemsPerIteration, maxIterations, cancellationToken)
                .ConfigureAwait(false);

            await ApplyStandardWorkOrderValidationStrategyAsync(maxItemsPerIteration, maxIterations, cancellationToken)
                .ConfigureAwait(false);

            await ApplyStandardWorkOrderBuildCommandsStrategyAsync(maxItemsPerIteration, maxIterations, cancellationToken)
                .ConfigureAwait(false);

            await ApplyHesUnplannedWorkOrderRequestProcessingStrategyAsync(maxItemsPerIteration, maxIterations, cancellationToken)
                .ConfigureAwait(false);

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END Scheduler Instance"));
        }

        private Task ApplyHesUnplannedWorkOrderRequestProcessingStrategyAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"ApplyHesUnplannedWorkOrderRequestProcessingStrategyAsync: {message}";
            };

            WorkOrderV1Filters filters = new WorkOrderV1Filters();
            filters.RequestMacroPhaseStatus = new TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus>(MdmWorkOrderMacroPhaseStatus.Disabled);
            filters.ExecutionMacroPhaseStatus = new TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus>(MdmWorkOrderMacroPhaseStatus.Disabled);
            filters.CommunicationMacroPhaseStatus = new TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus>(MdmWorkOrderMacroPhaseStatus.Disabled);
            filters.Status = new TrnEnumArrayFilter<MdmWorkOrderStatus>(MdmWorkOrderStatus.New);
            filters.Code = new TrnStringArrayFilter(MdmWorkOrderCode.HesUnplannedWorkOrderCodes.ToArray());
            filters.ErpCode = new TrnStringArrayFilter(MdmWorkOrderSoftwareCode.HesGeneric);

            Func<int, CancellationToken, Task<MarkedData<InternalWorkOrderV1>>> getDataToBeProcessed = (maxItems, ct) =>
            {
                var searchSettings = new TrnSearchSettingsV1() { MaxItems = maxItems };

                var markedWorkOrders = MarkWorkOrders(filters, searchSettings);
                return Task.FromResult(markedWorkOrders);
            };

            Func<InternalWorkOrderV1, CancellationToken, Task> onProcessItem = (iwo, ct) =>
            {
                try
                {
                    var processedWorkOrder = ProcessHesUnplannedWorkOrderRequest(iwo);

                    UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Processing completed for hes unplanned work order ( {processedWorkOrder.CleanId} )"));
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(GetCompleteLogMessage($"Failed to process hes unplanned work order: ( {iwo.CleanId} ) . Error: {ex.Message}{Environment.NewLine}{ex.StackTrace}"));
                }
                ;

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

            return ApplyStandardProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getDataToBeProcessed, onProcessItem, onFinishWithoutDataToBeProcessed, onFinishProcessing, cancellationToken);
        }

        private InternalWorkOrderV1 ProcessHesUnplannedWorkOrderRequest(InternalWorkOrderV1 wo)
        {
            try
            {
                var supplyPoint = UnitOfWork.Masterfiles.LoadSupplyPointByCode(wo.Service, wo.SupplyPointCode);
                wo.SupplyPointId = supplyPoint?.Id;
            }
            catch (Exception ex)
            {
                _ = ex;
                UnitOfWork.Logger.WriteInfo($"Supply point code {wo.SupplyPointCode} not found for Hes unplanned work order ({wo.CleanId})");
            }

            try
            {
                if (!wo.DeviceSerialNumber.IsNullOrEmpty())
                {
                    var device = UnitOfWork.Masterfiles.LoadWarehouseDeviceByExternalIdentifier(new TrnStringFilter(wo.DeviceSerialNumber), null);
                    wo.DeviceId = device?.Id;
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                UnitOfWork.Logger.WriteInfo($"Device serial number {wo.DeviceSerialNumber} not found for Hes unplanned work order ({wo.CleanId})");
            }

            string additionalDeviceId = null;
            string additionalDeviceSerialNumber = null;

            var unplannedRequest = wo.ExternalContent.UnplannedRequest;

            bool executionResult = unplannedRequest.Result;

            if (executionResult)
            {
                wo.SetFinalStatus(MdmWorkOrderStatus.Completed);
                wo.ExecutionStatus = MdmWorkOrderMacroPhaseStatus.Completed;
                wo.SetCommunicationStatusIfApplicable(MdmWorkOrderMacroPhaseStatus.New);

                if (wo.Code == MdmWorkOrderCode.EmergencySubstitution)
                {
                    string installedDeviceSerialNumber = null;

                    try
                    {
                        installedDeviceSerialNumber = GetInstalledDeviceSerialNumber(unplannedRequest);

                        if (!installedDeviceSerialNumber.IsNullOrEmpty())
                        {
                            var device = UnitOfWork.Masterfiles.LoadWarehouseDeviceByExternalIdentifier(new TrnStringFilter(installedDeviceSerialNumber), null);
                            additionalDeviceId = device?.Id;
                            additionalDeviceSerialNumber = installedDeviceSerialNumber;
                        }
                    }
                    catch (Exception ex)
                    {
                        _ = ex;
                        UnitOfWork.Logger.WriteInfo($"Device serial number {installedDeviceSerialNumber} not found for Hes unplanned work order ({wo.CleanId})");
                    }
                }
            }
            else
            {
                wo.SetFinalStatus(MdmWorkOrderStatus.Failed);
                wo.FailureInfo = unplannedRequest.FailureInfo;
                wo.ExecutionStatus = MdmWorkOrderMacroPhaseStatus.Failed;
            }

            wo.RequestStatus = MdmWorkOrderMacroPhaseStatus.Completed;

            try
            {
                wo.ExternalContent.FinalizeReceivedDate = unplannedRequest.ReceivedTimestamp ?? DateTime.Now;
                wo.ExternalContent.Finalize = new WorkOrderFinalizeActionContentV1()
                {
                    FinalizeDate = unplannedRequest.RequestTimestamp ?? unplannedRequest.ReceivedTimestamp ?? DateTime.Now,
                    DeviceInstallationDate = unplannedRequest.DeviceInstallationDate,
                    DeviceRemovalDate = unplannedRequest.DeviceRemovalDate,
                    InstalledDeviceSerialNumber = GetInstalledDeviceSerialNumber(unplannedRequest),
                    RemovedDeviceSerialNumber = unplannedRequest.RemovedDeviceSerialNumber,
                    Note = unplannedRequest.WorkForceExecutionInfo?.OperatorNotes,
                    Outcome = executionResult,
                };
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Unable to build Finalize content for Hes unplanned work order ({wo.CleanId})");
            }

            var commands = BuildDefaultCommandsForHesUnplannedWorkOrder(wo);
            if (!commands.IsNullOrEmpty())
            {
                commands.Each(x =>
                {
                    x.CompanyId = wo.Company?.Id;
                    x.RequestContent = unplannedRequest.RequestContent;
                    x.RequestSentDate = unplannedRequest.RequestTimestamp ?? unplannedRequest.ReceivedTimestamp ?? DateTime.Now;
                    x.OutcomeContent = unplannedRequest.OutcomeContent;
                    x.OutcomeDate = unplannedRequest.RequestTimestamp ?? unplannedRequest.ReceivedTimestamp ?? DateTime.Now;
                    x.ExecutionDate = unplannedRequest.ExecutionDate;
                    x.DeviceSerialNumber = wo.DeviceSerialNumber;

                    if (x.Code == MdmCommandCode.EmergencySubstitution)
                    {
                        x.AdditionalDeviceId = additionalDeviceId;
                        x.AdditionalDeviceSerialNumber = additionalDeviceSerialNumber;
                    }

                    if (executionResult)
                    {
                        x.Status = MdmCommandStatus.Completed;
                    }
                    else
                    {
                        x.Status = MdmCommandStatus.Failed;
                        x.FailureInfo = new CommandFailureInfoV1()
                        {
                            Code = MdmCommandErrorCode.GenericError,
                            Message = unplannedRequest.FailureInfo?.Message,
                        };
                    }
                });
            }

            string responseCompanyCode = unplannedRequest.ExternalCompanyCode;

            if (responseCompanyCode.IsNullOrEmpty())
            {
                try
                {
                    var cmdSettings = UnitOfWork.Framework.LoadDefaultCommandSettings(wo.Company.Id);
                    responseCompanyCode = cmdSettings.CompanyCode;
                }
                catch (Exception ex)
                {
                    _ = ex;
                    UnitOfWork.Logger.WriteError(ex, $"Unable to build company code for Hes unplanned work order response ({wo.CleanId})");
                }
            }

            var response = new WorkOrderResponseV1()
            {
                CompanyCode = responseCompanyCode,
                RequestId = unplannedRequest.RequestId,
                Result = true,
                WorkOrderId = wo.Id,
                ResponseId = Guid.NewGuid().ToString(),
            };

            string commandId = null;

            if (!commands.IsNullOrEmpty())
            {
                var firstCmd = commands.First();
                try
                {
                    var createdCmd = _repoCommands.Create(firstCmd);
                    commandId = createdCmd.Id;
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex, "Error creating command for Hes Unplanned work order request");

                    if (UnitOfWork.Context.Data.IsUniqueConstraintViolatedException(ex))
                    {
                        commandId = firstCmd.Id;

                        UnitOfWork.Logger.WriteWarning($"Continuing processing Hes Unplanned work order request after unique contraint error on command Id {commandId}");
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            else
            {
                UnitOfWork.Logger.WriteWarning("No command found while processing Hes Unplanned work order request");
            }

            response.CommandId = commandId;

            CreateHesUnplannedWorkOrderResponse(wo.Company.Id, unplannedRequest.HesPlugin, response);

            _repoWorkOrders.Update(wo);

            if (executionResult)
            {
                commands = _repoCommands.SearchForCommandInfo(new CommandV1Constraints() { WorkOrderId = wo.Id }, null, new TrnSearchSettingsV1());

                var primaryCommand = !commands.IsNullOrEmpty() ? commands.First() : null;

                try
                {
                    if (primaryCommand != null)
                    {
                        SaveConfigurationsIfNeeded(primaryCommand, wo);
                    }
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex, $"Unable to save configurations for Hes unplanned work order ({wo.CleanId})");
                }

                Func<string, string> logForReadingsProcessing = (message) =>
                {
                    return $"Process readings for Hes unplanned work order ({wo.CleanId}): {message}";
                };

                try
                {
                    var readings = unplannedRequest.Readings;

                    UnitOfWork.Logger.WriteDebug(logForReadingsProcessing($"Found {readings?.Count ?? 0} readings"));

                    SaveCommandReadings(primaryCommand, wo.DeviceSerialNumber, readings, false, logForReadingsProcessing);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex, logForReadingsProcessing($"Unable to import readings"));
                }
            }

            UnitOfWork.Logger.WriteInfo($"Enqueued Hes unplanned work order response: {response}");

            var logRequestValidated = InternalWorkOrderLogV1.Create(MdmWorkOrderPhaseKind.RequestValidated, null, wo.Id, DateTime.Now, null, wo.ErpCode, MdmWorkOrderSoftwareCode.Tamm, true, null, null);
            SafeCreateLogIfAllowed(logRequestValidated, wo);

            return wo;
        }

        public Task UnmarkAllWorkOrderDataForCleanupAsync(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                CleanupMarkedWorkOrders(cancellationToken);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
            }

            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                CleanupMarkedWorkOrderActions(cancellationToken);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
            }

            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                CleanupMarkedCommands(cancellationToken);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
            }

            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                CleanupMarkedAdditionalCommands(cancellationToken);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
            }

            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                CleanupMarkedCommandsRawData(cancellationToken);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
            }


            return Task.CompletedTask;
        }

    }
}