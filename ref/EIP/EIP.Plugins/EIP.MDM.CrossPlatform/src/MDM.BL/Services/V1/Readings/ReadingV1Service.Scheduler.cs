using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Configuration;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics.Health;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TerranovaRetiAMM;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Readings
{
    public partial class ReadingV1Service : MdmV1Service<IMdmUnitOfWork>, IReadingV1Service
    {
        public async Task WorkFlowElaboratedManagerAsync(int maxItemsPerIteration, int maxIterations, MeasurementAlarmSettingsHelperV1 measurementAlarmSettings, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"ReadingV1Service::WorkFlowManager: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START Scheduler Instance"));

            maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
            maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

            cancellationToken.ThrowIfCancellationRequested();

            CleanupMarkedProcessingAndExporting();

            try
            {
                await PerformPrevalidationReadingElaboratedAsync(maxItemsPerIteration, maxIterations, cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage("An error occurred"));
            }

            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                await WorkFlowElaboratedManager_PerformImportReadingElaboratedAsync(maxItemsPerIteration, maxIterations, cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage("An error occurred"));
            }

            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                await WorkFlowElaboratedManager_PerformExportReadingElaboratedAsync(maxItemsPerIteration, maxIterations, cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage("An error occurred"));
            }

            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                await SendToValidationAndReconstructionModuleAsync(maxItemsPerIteration, maxIterations, cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage("An error occurred"));
            }

            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                await WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(maxItemsPerIteration, maxIterations, measurementAlarmSettings, cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage("An error occurred"));
            }

            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                await WorkFlowElaboratedManager_PerfomDeleteProcessedItemsAsync(maxItemsPerIteration, maxIterations, cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage("An error occurred"));
            }

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END Scheduler Instance"));
        }

        public async Task WorkFlowElaboratedManager_PerformPrevalidationReadingElaboratedAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"ReadingV1Service::WorkFlowElaboratedManager_PerformPrevalidationReadingElaborated: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START Scheduler Instance"));

            maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
            maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

            CleanupMarkedProcessingAndExporting();

            try
            {
                await PerformPrevalidationReadingElaboratedAsync(maxItemsPerIteration, maxIterations, cancellationToken)
                     .ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage("An error occurred"));
            }

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END Scheduler Instance"));
        }

        public async Task WorkFlowElaboratedManager_PerformImportReadingElaboratedAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"ReadingV1Service::WorkFlowElaboratedManager_PerformImportReadingElaboratedAsync: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START Scheduler Instance"));

            maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
            maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

            CleanupMarkedProcessingAndExporting();

            try
            {
                await PerformImportReadingElaboratedAsync(maxItemsPerIteration, maxIterations, cancellationToken)
                     .ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage("An error occurred"));
            }

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END Scheduler Instance"));
        }

        public async Task WorkFlowElaboratedManager_PerformExportReadingElaboratedAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"ReadingV1Service::WorkFlowElaboratedManager_PerformExportReadingElaboratedAsync: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START Scheduler Instance"));

            maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
            maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

            CleanupMarkedProcessingAndExporting();

            try
            {
                await PerformExportReadingElaboratedAsync(maxItemsPerIteration, maxIterations, cancellationToken)
                     .ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage("An error occurred"));
            }

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END Scheduler Instance"));
        }

        public async Task WorkFlowElaboratedManager_SendToValidationAndReconstructionModuleAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"ReadingV1Service::WorkFlowElaboratedManager_SendToValidationAndReconstructionModule: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START Scheduler Instance"));

            maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
            maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

            CleanupMarkedProcessingAndExporting();

            try
            {
                await SendToValidationAndReconstructionModuleAsync(maxItemsPerIteration, maxIterations, cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage("An error occurred"));
            }

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END Scheduler Instance"));
        }

        public async Task WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(int maxItemsPerIteration, int maxIterations, MeasurementAlarmSettingsHelperV1 measurementAlarmSettings, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"ReadingV1Service::WorkFlowElaboratedManager_PerformFinalizeAsync: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START Scheduler Instance"));

            maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
            maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

            CleanupMarkedProcessingAndExporting();

            try
            {
                await PerformFinalizeProcessedItemsAsync(maxItemsPerIteration, maxIterations, measurementAlarmSettings, cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage("An error occurred"));
            }
            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END Scheduler Instance"));
        }

        public async Task WorkFlowElaboratedManager_PerfomDeleteProcessedItemsAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"ReadingV1Service::WorkFlowElaboratedManager_DeleteProcessedItemsAsync: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START Scheduler Instance"));

            maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
            maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

            CleanupMarkedProcessingAndExporting();

            try
            {
                await DeleteProcessedItemsAsync(maxItemsPerIteration, maxIterations, cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage("An error occurred"));
            }

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END Scheduler Instance"));
        }

        public async Task WorkFlowElaboratedManager_PerfomCleanupReadingHistoryItemsAsync(int maxItemsPerIteration, int maxIterations, uint thresholdDays, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                Func<string, string> GetCompleteLogMessage = (message) => { return $"{nameof(WorkFlowElaboratedManager_PerfomCleanupReadingHistoryItemsAsync)}: {message}"; };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
                maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    int itemsCount = _repoReadings.ProcessingHistoryCleanup(thresholdDays, maxItems);
                    itemsCount += _repoReadings.ExportHistoryCleanup(thresholdDays, maxItems);
                    itemsCount += _repoReadings.RejectedHistoryCleanup(thresholdDays, maxItems);

                    return Task.FromResult(itemsCount);
                };

                await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, cancellationToken)
                    .ConfigureAwait(false);

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public async Task WorkFlowManager_SendUnknownReadingsExportedToTammAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"ReadingV1Service::WorkFlowManager_SendUnknownReadingsExportedToTammAsync: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START Scheduler Instance"));

            maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
            maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

            try
            {
                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    long marker = GetNewNumericProcessingMarker();

                    int itemsCount = _repoUnknownExportReadings.MarkForSendToMdm2(marker, maxItems);

                    var unknownReadingsExported = _repoUnknownExportReadings.GetMarkedItemsForMdm2(marker);

                    if (unknownReadingsExported.IsNullOrEmpty())
                    {
                        return Task.FromResult(0);
                    }

                    UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Marked {unknownReadingsExported.Count} Unknown Readings Exported items with marker {marker}"));

                    var sentUnknownReadingsExported = NotifyToTerranovaRetiAMMReadings(unknownReadingsExported);

                    if (sentUnknownReadingsExported.Count > 0)
                    {
                        _repoUnknownExportReadings.FinalizeExportedItemsToMdm2(marker, sentUnknownReadingsExported);
                    }

                    return Task.FromResult(sentUnknownReadingsExported.Count);
                };

                await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage("An error occurred"));
            }

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END Scheduler Instance"));
        }

        private Dictionary<long, InternalUnknownReadingExportedSentToMDM2V1> NotifyToTerranovaRetiAMMReadings(List<InternalUnknownReadingExportedV1> unknownReadingsExported)
        {
            var overallSentItems = new Dictionary<long, InternalUnknownReadingExportedSentToMDM2V1>();

            var internalCompanyIdItems = unknownReadingsExported.Select(x => x.InternalCompanyId).Distinct().ToList();

            foreach (var internalCompanyId in internalCompanyIdItems)
            {
                try
                {
                    var unknownReadingsExportedForCompany = unknownReadingsExported.Where(x => x.InternalCompanyId == internalCompanyId).ToList();

                    var externalId = CompanyV1MappingHelper.MapToExternalId(internalCompanyId, UnitOfWork.Context);

                    var retiAmmProxySettingsV1 = UnitOfWork.Framework.LoadRetiAmmProxySettings(externalId);

                    var mdm2Repository = TerranovaRetiAMMV1HesResolver.LoadTerranovaRetiAMMV1Repository(MdmHesPluginKind.Terranova, retiAmmProxySettingsV1, UnitOfWork);

                    var outcome = mdm2Repository.PushErpReadings(unknownReadingsExportedForCompany);

                    if (outcome.Count == 0)
                        continue;

                    overallSentItems = overallSentItems.Union(outcome).ToDictionary(x => x.Key, x => x.Value);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex, $"Failed to send Unknown Readings Exported items to MDM2 for company {internalCompanyId}: {ex.Message}");
                }
            }

            return overallSentItems;
        }

        public async Task WorkFlowElaboratedManager_PerfomCleanupUnknownHistoricalReadingsExportedItemsAsync(int maxItemsPerIteration, uint thresholdDays, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                Func<string, string> GetCompleteLogMessage = (message) => { return $"{nameof(WorkFlowElaboratedManager_PerfomCleanupUnknownHistoricalReadingsExportedItemsAsync)}: {message}"; };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);

                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    int itemsCount = _repoUnknownExportReadings.UnknownHistoricalReadingsExported(thresholdDays, maxItems);
                    return Task.FromResult(itemsCount);
                };

                await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, getProcessFunction, cancellationToken)
                    .ConfigureAwait(false);

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private async Task PerformPrevalidationReadingElaboratedAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"PerformPrevalidationBase: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

            Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
            {
                UnitOfWork.Health.HealthInfo.UpdateLastExecutionIfExists(MdmHealthTaskExecutionKeys.ReadingPrevalidationTaskName);

                long marker = GetNewNumericProcessingMarker();
                int itemsCount = _repoReadings.MarkForPrevalidationBase(marker, maxItems);
                _repoReadings.PerformPrevalidationBase(marker);
                return Task.FromResult(itemsCount);
            };

            await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, cancellationToken)
                    .ConfigureAwait(false);

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
        }

        private async Task PerformImportReadingElaboratedAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"PerformImportBase: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

            Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
            {
                long marker = GetNewNumericProcessingMarker();
                int itemsCount = _repoReadings.MarkForInsertIntoReportingTable(marker, maxItems);
                _repoReadings.InsertIntoReportingTable(marker);
                return Task.FromResult(itemsCount);
            };

            await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, cancellationToken)
                    .ConfigureAwait(false);

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
        }

        private async Task PerformExportReadingElaboratedAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"PerformExportBase: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

            Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
            {
                var companies = UnitOfWork.Framework.SearchCompanies(false, new CompanyV1Filters(), new TrnSearchSettingsV1());
                var companyValidityConfiguration = new List<KeyValuePair<string, MdmReadingValidity>>();

                bool anyCompanyValidityConfigurationExists = BuildCompanyValidityConfigurations(companies, companyValidityConfiguration);

                // if there is no validity configuration for any company, the process can be simplified
                if (!anyCompanyValidityConfigurationExists)
                    companyValidityConfiguration = null;

                long marker = GetNewNumericProcessingMarker();
                int itemsCount = _repoReadings.MarkForInsertIntoExportTable(marker, maxItems);
                _repoReadings.InsertIntoExportTable(marker, companyValidityConfiguration);

                return Task.FromResult(itemsCount);
            };

            await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, cancellationToken)
                    .ConfigureAwait(false);

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
        }

        private bool BuildCompanyValidityConfigurations(List<CompanyV1> companies, List<KeyValuePair<string, MdmReadingValidity>> companyValidityConfiguration)
        {
            if (companies.IsNullOrEmpty())
                return false;

            bool anyCompanyValidityConfigurationExists = false;
            foreach (var company in companies)
            {
                var validityConfig = UnitOfWork.Framework.LoadCompanySwSetting(company.Id, MdmSwSettingConstants.ParamCodeForMeasurementValidityConfiguration);
                AddDefaultValidityConfiguration(company.Id, companyValidityConfiguration);
                if (!validityConfig.IsNullOrEmpty())
                {
                    var configuration = validityConfig.DeserializeJson<MeasurementValidityConfigurationV1>(UnitOfWork.Context);
                    if (configuration != null)
                    {
                        if (configuration.TotalizersConfiguration.SendInvalidTotalizersToCDM)
                        {
                            companyValidityConfiguration.Add(new KeyValuePair<string, MdmReadingValidity>(company.Id, MdmReadingValidity.Invalid));

                            anyCompanyValidityConfigurationExists = true;
                        }
                    }
                }
            }
            return anyCompanyValidityConfigurationExists;
        }

        private void AddDefaultValidityConfiguration(string companyId, List<KeyValuePair<string, MdmReadingValidity>> companyValidityConfiguration)
        {
            companyValidityConfiguration.Add(new KeyValuePair<string, MdmReadingValidity>(companyId, MdmReadingValidity.Ok));
        }

        private async Task PerformFinalizeProcessedItemsAsync(int maxItemsPerIteration, int maxIterations, MeasurementAlarmSettingsHelperV1 measurementAlarmSettings, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"PerformPrevalidationBase: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

            Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
            {
                long marker = GetNewNumericProcessingMarker();

                int itemsCount = _repoReadings.MarkForFinalizeProcessedItems(marker, maxItems);

                Dictionary<string, List<MdmServiceKind>> enabledServicesByIdn = measurementAlarmSettings.GetServicesWithEnabledTotalizerAlarmSettingByIdn();

                if (!enabledServicesByIdn.IsNullOrEmpty())
                {
                    _repoReadings.InsertIntoProcessingForAlarms(marker, enabledServicesByIdn);

                    _repoReadings.FinalizeProcessedItemsForAlarms(marker, enabledServicesByIdn);
                }

                // processing items not already deleted/logged are deleted and logged
                _repoReadings.FinalizeProcessedItems(marker);

                return Task.FromResult(itemsCount);
            };

            await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, cancellationToken)
                    .ConfigureAwait(false);

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
        }

        private async Task DeleteProcessedItemsAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"PerformPrevalidationBase: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

            Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
            {
                long marker = GetNewNumericProcessingMarker();

                int itemsCount = _repoReadings.MarkForDeleteProcessedItems(marker, maxItems);
                if (itemsCount > 0)
                {
                    _repoReadings.DeleteProcessedItems(marker);
                }

                return Task.FromResult(itemsCount);
            };

            await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, cancellationToken)
                    .ConfigureAwait(false);

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
        }

        private async Task SendToValidationAndReconstructionModuleAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"SendToValidationAndReconstructionModule: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

            Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
            {
                UnitOfWork.Health.HealthInfo.UpdateLastExecutionIfExists(MdmHealthTaskExecutionKeys.SendReadingsToMCDMTaskName);

                long marker = GetNewNumericProcessingMarker();

                int itemsCount = _repoExportReadings.MarkForSendToValidationAndReconstructionModule(marker, maxItems);

                var exportedReadingsCount = _repoExportReadings.SendToValidationAndReconstructionModule(marker);

                try
                {
                    (string companyInternalId, string companyMode) = GetDefaultCompanyInternalIdAndMode();

                    UnitOfWork.Metrics.Readings.McdmProcessedItems.Add
                    (
                        exportedReadingsCount,
                        DateTimeOffset.Now,
                        UnitOfWork.Context.Settings.HostId,
                        companyInternalId,
                        companyMode
                    );
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex, $"Cannot update metrics for {exportedReadingsCount} exported reading items");
                }

                return Task.FromResult(itemsCount);
            };

            await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, cancellationToken)
                .ConfigureAwait(false);

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
        }

        /// <summary>
        /// Removes tag for "locked" items. It is consider "locked" an item with tag older than 2 hours.
        /// </summary>
        private void CleanupMarkedProcessingAndExporting()
        {
            long cleanupTag = GetCleanupNumericProcessingMarker();

            try
            {
                int cleanedUpWorkOrders = _repoReadings.UnmarkProcessingAndExportingForCleanup(cleanupTag);
                UnitOfWork.Logger.WriteDebug($"Removed processing markers older than \"{cleanupTag}\" for {cleanedUpWorkOrders} Readings");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Failed Removed processing markers older than \"{cleanupTag}\": {ex.Message} ");
            }
        }
    }
}