using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Configuration;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics.Health;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.VirtualService;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.LoadProfiles.QuarterHour
{
    public partial class QuarterHourLoadProfileV1Service
    {
        public async Task WorkFlowManager_PerformInsertIntoProcessingTableAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            try
            {
                Func<string, string> GetCompleteLogMessage = (message) => { return $"Import Quarter-hour load profiles in Processing table: {message}"; };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START Scheduler"));

                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
                maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

                CleanupMarkedItemsExternalTable();

                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    long marker = GetNewNumericProcessingMarker();

                    int itemsCount = _repoBufQuarterHourLoadProfiles.MarkNewItems(marker, maxItems);
                    if (itemsCount > 0)
                    {
                        _repoBufQuarterHourLoadProfiles.InsertIntoProcessingTable(marker);
                        _repoBufQuarterHourLoadProfiles.DeleteProcessedItems(marker);
                    }
                    return Task.FromResult(itemsCount);
                };

                await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, cancellationToken).ConfigureAwait(false);

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END Scheduler"));
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public async Task WorkFlowManager_PerformPrevalidationBaseAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"QuarterHourLoadProfileV1Service::WorkFlowManager_PerformPrevalidationBase: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START Scheduler Instance"));

            maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
            maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

            cancellationToken.ThrowIfCancellationRequested();

            CleanupMarkedItemsProcessingAndExportingTable();

            try
            {
                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    UnitOfWork.Health.HealthInfo.UpdateLastExecutionIfExists(MdmHealthTaskExecutionKeys.LoadProfilePrevalidationTaskName);

                    long marker = GetNewNumericProcessingMarker();

                    int itemsCount = _repoQuarterHourLoadProfiles.MarkForPrevalidationBase(marker, maxItems);
                    if (itemsCount > 0)
                    {
                        _repoQuarterHourLoadProfiles.PerformPrevalidationBase(marker);
                    }
                    return Task.FromResult(itemsCount);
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

        public async Task WorkFlowManager_PerformImportQuarterHourLoadProfileElaboratedAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"QuarterHourLoadProfileV1Service::WorkFlowManager_PerformExportQuarterHourLoadProfileElaborated: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START Scheduler Instance"));

            maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
            maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

            CleanupMarkedItemsProcessingAndExportingTable();
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    long marker = GetNewNumericProcessingMarker();

                    int itemsCount = _repoQuarterHourLoadProfiles.MarkForInsertIntoReportingTable(marker, maxItems);
                    if (itemsCount > 0)
                    {
                        _repoQuarterHourLoadProfiles.InsertIntoReportingTable(marker);
                    }
                    return Task.FromResult(itemsCount);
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


        public async Task WorkFlowManager_PerformExportQuarterHourLoadProfileElaboratedAsync(int maxItemsPerIteration, int maxIterations, int cutOffMinutesThresholdForExport, uint monthsBackward, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"QuarterHourLoadProfileV1Service::WorkFlowManager_PerformPrevalidationBase: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START Scheduler Instance"));

            maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
            maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

            if (cutOffMinutesThresholdForExport <= 0)
                cutOffMinutesThresholdForExport = MdmConstants.DefaultLoadProfileCutOffMinutesThresholdForExport;

            if (monthsBackward <= 0)
                monthsBackward = MdmConstants.DefaultMonthsBackwardSearchForQuarterHourLoadProfileErpNotification;

            CleanupMarkedItemsProcessingAndExportingTable();
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    long marker = GetNewNumericProcessingMarker();

                    int itemsCount = _repoQuarterHourLoadProfiles.MarkForInsertIntoExportingTable(marker, maxItems);

                    if (itemsCount > 0)
                    {
                        _repoQuarterHourLoadProfiles.InsertIntoExportingTable(marker, cutOffMinutesThresholdForExport, monthsBackward);
                    }
                    return Task.FromResult(itemsCount);
                };

                Func<int, CancellationToken, Task<int>> getProcessFunctionMcdm = (maxItems, ct) =>
                {
                    long marker = GetNewNumericProcessingMarker();

                    int itemsCount = _repoQuarterHourLoadProfiles.MarkForInsertIntoExportingTableOnlyExportMcdm(marker, maxItems);

                    if (itemsCount > 0)
                    {
                        _repoQuarterHourLoadProfiles.InsertIntoExportingTableOnlyExportMcdm(marker, cutOffMinutesThresholdForExport);
                    }
                    return Task.FromResult(itemsCount);
                };

                Func<int, CancellationToken, Task<int>> getProcessFunctionMdmm = (maxItems, ct) =>
                {
                    long marker = GetNewNumericProcessingMarker();

                    int itemsCount = _repoQuarterHourLoadProfiles.MarkForInsertIntoExportingTableOnlyExportMdmm(marker, maxItems);

                    if (itemsCount > 0)
                    {
                        _repoQuarterHourLoadProfiles.InsertIntoExportingTableOnlyExportMdmm(marker, monthsBackward);
                    }
                    return Task.FromResult(itemsCount);
                };

                await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, cancellationToken)
                    .ConfigureAwait(false);

                await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunctionMcdm, cancellationToken)
                    .ConfigureAwait(false);

                await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunctionMdmm, cancellationToken)
                    .ConfigureAwait(false);

            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage("An error occurred"));
            }

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END Scheduler Instance"));
        }

        public async Task WorkFlowManager_SendQuarterHourLoadProfileToMCDMAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"QuarterHourLoadProfileV1Service::WorkFlowManager_SendToValidationAndReconstructionModule: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START Scheduler Instance"));

            maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
            maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

            try
            {
                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    UnitOfWork.Health.HealthInfo.UpdateLastExecutionIfExists(MdmHealthTaskExecutionKeys.SendQuarterHourLoadProfileToMCDMTaskName);

                    var companies = UnitOfWork.Framework.SearchCompanies(false, new CompanyV1Filters(), new TrnSearchSettingsV1());
                    var companyValidityConfiguration = new List<KeyValuePair<string, MdmLoadProfileValidityRawData>>();

                    bool anyCompanyValidityConfigurationExists = BuildCompanyValidityConfigurations(companies, companyValidityConfiguration);

                    // if there is no validity configuration for any company, the process can be simplified
                    if (!anyCompanyValidityConfigurationExists)
                        companyValidityConfiguration = null;

                    long marker = GetNewNumericProcessingMarker();

                    int itemsCount = _repoExportQuarterHourLoadProfiles.MarkForSendToMcdm(marker, maxItems);

                    if (itemsCount > 0)
                    {
                        var sentItemsCount = _repoExportQuarterHourLoadProfiles.SendToMcdm(marker, companyValidityConfiguration);

                        try
                        {
                            (string internalId, string mode) = GetDefaultCompanyInternalIdAndMode();

                            UnitOfWork.Metrics.LoadProfiles.McdmProcessedItems.Add
                            (
                                sentItemsCount,
                                DateTimeOffset.Now,
                                UnitOfWork.Context.Settings.HostId,
                                internalId,
                                mode
                            );
                        }
                        catch (Exception ex)
                        {
                            UnitOfWork.Logger.WriteError(ex, $"Cannot update metrics for {sentItemsCount} exported load profiles");
                        }
                    }
                    return Task.FromResult(itemsCount);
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

        private bool BuildCompanyValidityConfigurations(List<CompanyV1> companies, List<KeyValuePair<string, MdmLoadProfileValidityRawData>> companyValidityConfiguration)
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
                        if (configuration.LoadProfilesConfiguration.SendOutOfRangeLoadProfileSamplesToCDM)
                        {
                            companyValidityConfiguration.Add(new KeyValuePair<string, MdmLoadProfileValidityRawData>(company.Id, MdmLoadProfileValidityRawData.OutOfRange));

                            anyCompanyValidityConfigurationExists = true;
                        }

                        if (configuration.LoadProfilesConfiguration.SendInvalidLoadProfileSamplesToCDM)
                        {
                            companyValidityConfiguration.Add(new KeyValuePair<string, MdmLoadProfileValidityRawData>(company.Id, MdmLoadProfileValidityRawData.Invalid));

                            anyCompanyValidityConfigurationExists = true;
                        }
                    }
                }
            }
            return anyCompanyValidityConfigurationExists;
        }

        private void AddDefaultValidityConfiguration(string companyId, List<KeyValuePair<string, MdmLoadProfileValidityRawData>> companyValidityConfiguration)
        {
            companyValidityConfiguration.Add(new KeyValuePair<string, MdmLoadProfileValidityRawData>(companyId, MdmLoadProfileValidityRawData.Ok));
            companyValidityConfiguration.Add(new KeyValuePair<string, MdmLoadProfileValidityRawData>(companyId, MdmLoadProfileValidityRawData.OutageOfLessThan1Minute));
            companyValidityConfiguration.Add(new KeyValuePair<string, MdmLoadProfileValidityRawData>(companyId, MdmLoadProfileValidityRawData.OutageLongerThan1Minute));
        }

        public async Task WorkFlowManager_SendQuarterHourLoadProfileToMDMMAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"QuarterHourLoadProfileV1Service::WorkFlowManager_SendToValidationAndReconstructionModule: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START Scheduler Instance"));

            maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
            maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

            try
            {
                Func<int, CancellationToken, Task<int>> getProcessFunction = async (maxItems, ct) =>
                {
                    UnitOfWork.Health.HealthInfo.UpdateLastExecutionIfExists(MdmHealthTaskExecutionKeys.SendQuarterHourLoadProfileToMDMMTaskName);

                    long marker = GetNewNumericProcessingMarker();

                    int itemsCount = _repoExportQuarterHourLoadProfiles.MarkForSendToMdmm(marker, maxItems);

                    var quarterHourLoadProfiles = _repoExportQuarterHourLoadProfiles.GetMarkedItemsForMdmm(marker);

                    if (quarterHourLoadProfiles.Count == 0)
                    {
                        return quarterHourLoadProfiles.Count;
                    }

                    UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Marked {quarterHourLoadProfiles.Count} Quarter Hour Load Profile items with marker {marker}"));

                    var sentQuarterHourLoadProfiles = await NotifyToTerranovaReadingsAsync(quarterHourLoadProfiles, ct).ConfigureAwait(false);

                    if (sentQuarterHourLoadProfiles.Count > 0)
                    {
                        _repoExportQuarterHourLoadProfiles.FinalizeExportedItemsToMdmm(marker);
                    }
                    return sentQuarterHourLoadProfiles.Count;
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



        public async Task WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(int maxItemsPerIteration, int maxIterations, MeasurementAlarmSettingsHelperV1 measurementAlarmSettings, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"ReadingV1Service::WorkFlowElaboratedManager_PerformFinalizeAsync: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START Scheduler Instance"));

            maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
            maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

            CleanupMarkedItemsProcessingAndExportingTable();

            try
            {
                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    long marker = GetNewNumericProcessingMarker();

                    int itemsCount = _repoQuarterHourLoadProfiles.MarkForFinalizeProcessedItems(marker, maxItems);

                    Dictionary<string, List<MdmServiceKind>> enabledServicesByIdn = measurementAlarmSettings.GetServicesWithEnabledLoadProfileAlarmSettingByIdn();

                    if (!enabledServicesByIdn.IsNullOrEmpty())
                    {
                        _repoQuarterHourLoadProfiles.InsertIntoProcessingForAlarms(marker, enabledServicesByIdn);

                        _repoQuarterHourLoadProfiles.FinalizeProcessedItemsForAlarms(marker, enabledServicesByIdn);
                    }

                    // processing items not already deleted/logged are deleted and logged
                    _repoQuarterHourLoadProfiles.FinalizeProcessedItems(marker);

                    return Task.FromResult(itemsCount);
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
        public async Task WorkFlowElaboratedManager_PerfomDeleteProcessedItemsAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"ReadingV1Service::WorkFlowElaboratedManager_DeleteProcessedItemsAsync: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START Scheduler Instance"));

            maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
            maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);
            CleanupMarkedItemsProcessingAndExportingTable();
            try
            {
                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    long marker = GetNewNumericProcessingMarker();

                    int itemsCount = _repoQuarterHourLoadProfiles.MarkForDeleteProcessedItems(marker, maxItems);
                    _repoQuarterHourLoadProfiles.DeleteProcessedItems(marker);
                    return Task.FromResult(itemsCount);
                };

                await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, cancellationToken)
                        .ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage("An error occurred"));
            }

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END Instance"));
        }

        public async Task WorkFlowElaboratedManager_CleanupQuarterHourLoadProfileHistoryAsync(int maxItemsPerIteration, int maxIterations, uint thresholdDays, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                Func<string, string> GetCompleteLogMessage = (message) => { return $"{nameof(WorkFlowElaboratedManager_CleanupQuarterHourLoadProfileHistoryAsync)}: {message}"; };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
                maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    int itemsCount = _repoQuarterHourLoadProfiles.ProcessingHistoryCleanup(thresholdDays, maxItems);
                    itemsCount += _repoQuarterHourLoadProfiles.ExportHistoryCleanup(thresholdDays, maxItems);
                    itemsCount += _repoQuarterHourLoadProfiles.RejectedHistoryCleanup(thresholdDays, maxItems);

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

        public async Task VerifyRejectedForImportAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                Func<string, string> GetCompleteLogMessage = (message) => { return $"{nameof(VerifyRejectedForImportAsync)} (Load Profiles): {message}"; };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
                maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

                CleanupMarkedItemsRejectedTable();

                try
                {
                    Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                    {
                        long marker = GetNewNumericProcessingMarker();

                        int itemsCount = _repoQuarterHourLoadProfiles.MarkForImportMobileRejectedData(marker, maxItems);

                        if (itemsCount > 0)
                        {
                            _repoQuarterHourLoadProfiles.TryImportMobileRejectedData(marker, maxItems);

                            _repoQuarterHourLoadProfiles.UpdateVerificationDateAndUnmark(marker);
                        }

                        return Task.FromResult(itemsCount);
                    };

                    await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, cancellationToken).ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage("An error occurred"));
                }

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private async Task<List<InternalSentQuarterHourLoadProfileV1>> NotifyToTerranovaReadingsAsync(
                                                                   List<InternalQuarterHourLoadProfileV1> quarterHourLoadProfiles,
                                                                   CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"SendQuarterHourLoadProfileV1ToTerranovaReadings:NotifyToTerranovaReadings: {message}";
            };

            List<InternalSentQuarterHourLoadProfileV1> overallSentItems = new List<InternalSentQuarterHourLoadProfileV1>();

            string token = UnitOfWork.Framework.GetEipAuthToken();
            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Got Token: {token}"));

            // group by CompanyId
            IEnumerable<IGrouping<string, InternalQuarterHourLoadProfileV1>> quarterHourLoadProfilesGroupedByCompanyId = quarterHourLoadProfiles.GroupBy(x => x.CompanyId);

            // for each CompanyId: 
            foreach (IGrouping<string, InternalQuarterHourLoadProfileV1> quarterHourLoadProfilesOfCompanyId in quarterHourLoadProfilesGroupedByCompanyId)
            {
                try
                {
                    string companyId = quarterHourLoadProfilesOfCompanyId.Key;

                    // 1. load communication parameters
                    UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Load communication parameters for CompanyId: {quarterHourLoadProfilesOfCompanyId.Key}"));
                    var pluginParameters = LoadCommunicationParameters(companyId, null, MdmErpCode.TerranovaReadings);

                    if (!pluginParameters.IsValid())
                    {
                        throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmErrorCode.InvalidConfiguration, $"Could not retrieve plugin settings for CompanyId: {companyId}, ErpCode: {MdmErpCode.TerranovaReadings}{Environment.NewLine}{pluginParameters.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}", null);
                    }

                    // 2. send to TerranovaReadings
                    UnitOfWork.Logger.WriteDebug($"Start sending a block of {quarterHourLoadProfilesOfCompanyId?.Count() ?? 0} Quarter Hour Load Profile items to MDMM");

                    //DISPOSING TO BE TESTED NotifyToTerranovaReadingsAsync
                    var outcome = await _repoMdmMMeasures.SendQuarterHourLoadProfilesAsync(pluginParameters.ApiUrl,
                                                                                            pluginParameters.EIPMode,
                                                                                            token,
                                                                                            quarterHourLoadProfilesOfCompanyId.ToList(),
                                                                                            cancellationToken)
                                    .ConfigureAwait(false);

                    UnitOfWork.Logger.WriteDebug($"End sending a block of {quarterHourLoadProfilesOfCompanyId?.Count() ?? 0} Quarter Hour Load Profile items to MDMM");

                    if (!outcome.IsSuccess || !outcome.Response.IsSuccessStatusCode)
                    {
                        throw new TrnCommunicationException(outcome?.ErrorOutcome.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger));
                    }

                    var dtNow = DateTime.Now;

                    List<InternalSentQuarterHourLoadProfileV1> sentItemsForCompanyId = new List<InternalSentQuarterHourLoadProfileV1>();

                    // assuming if mdmMOutcome.IsSuccess == true all items were sent to MDMM
                    quarterHourLoadProfilesOfCompanyId.ToList().ForEach(x =>
                    {
                        sentItemsForCompanyId.Add(new InternalSentQuarterHourLoadProfileV1()
                        {
                            Id = x.Id,
                            SendDate = dtNow
                        });
                    });

                    overallSentItems.AddRange(sentItemsForCompanyId);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex, $"Failed to send Quarter Hour Load Profile items to MDMM: {ex.Message}");
                }
            }

            return overallSentItems;
        }

        public void CleanupMarkedItemsExternalTable()
        {
            long cleanupMarker = GetCleanupNumericProcessingMarker();
            try
            {
                _repoBufQuarterHourLoadProfiles.UnmarkForCleanup(cleanupMarker);
                UnitOfWork.Logger.WriteDebug($"Removed buffered quarter-hour load profile markers older than \"{cleanupMarker}\"");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Failed Removed buffered quarter-hour load profile markers older than \"{cleanupMarker}\": {ex.Message} ");
                throw;
            }
        }

        private void CleanupMarkedItemsProcessingAndExportingTable()
        {
            long cleanupMarker = GetCleanupNumericProcessingMarker();
            try
            {
                _repoQuarterHourLoadProfiles.UnmarkProcessingAndExportingForCleanup(cleanupMarker);
                UnitOfWork.Logger.WriteDebug($"Removed buffered quarter-hour load profile markers older than \"{cleanupMarker}\"");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Failed Removed buffered quarter-hour load profile markers older than \"{cleanupMarker}\": {ex.Message} ");
                throw;
            }
        }

        private void CleanupMarkedItemsRejectedTable()
        {
            long cleanupMarker = GetCleanupNumericProcessingMarker();
            try
            {
                int affectedItems = _repoQuarterHourLoadProfiles.UnmarkRejectedForCleanup(cleanupMarker);
                UnitOfWork.Logger.WriteDebug($"Removed {affectedItems} rejected buffered quarter-hour load profile markers older than \"{cleanupMarker}\"");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Failed removing rejected buffered quarter-hour load profile markers older than \"{cleanupMarker}\": {ex.Message} ");
                throw;
            }
        }
    }
}
