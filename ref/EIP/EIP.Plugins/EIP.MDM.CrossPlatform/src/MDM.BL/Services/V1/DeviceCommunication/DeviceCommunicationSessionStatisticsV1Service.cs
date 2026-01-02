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
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceCommunication
{
    public partial class DeviceCommunicationSessionStatisticsV1Service : MdmV1Service<IMdmUnitOfWork>, IDeviceCommunicationSessionStatisticsV1Service
    {
        private readonly IDeviceCommunicationSessionStatisticsV1Repository _repo;
        private readonly IDeviceCommunicationSessionStatisticsRawDataV1Repository _repoRaw;
        private readonly IDeviceCommunicationSessionStatisticsProcessingDataV1Repository _repoProcessingData;
        private readonly IWarehouseDeviceV1Repository _repoWarehouse;
        private readonly IHesPluginV1Repository _repoPlugins;
        private readonly IHesCommandFactoryV1 _hesFactory;

        public DeviceCommunicationSessionStatisticsV1Service(IDeviceCommunicationSessionStatisticsV1Repository repo, IDeviceCommunicationSessionStatisticsRawDataV1Repository repoRaw, IDeviceCommunicationSessionStatisticsProcessingDataV1Repository repoProcessing,
            IWarehouseDeviceV1Repository repowarehouse, IHesPluginV1Repository repoPlugins, IHesCommandFactoryV1 hesFactory)
        {
            _repo = repo;
            _repoRaw = repoRaw;
            _repoProcessingData = repoProcessing;
            _repoWarehouse = repowarehouse;
            _repoPlugins = repoPlugins;
            _hesFactory = hesFactory;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repo.UnitOfWork = UnitOfWork;
            _repoRaw.UnitOfWork = UnitOfWork;
            _repoWarehouse.UnitOfWork = UnitOfWork;
            _repoPlugins.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDto> LoadForApi(DeviceCommunicationSessionStatisticsV1Constraints constraints, string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                DeviceCommunicationSessionStatisticsV1 item = Load(constraints, id);

                TrnDto apiDto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return apiDto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDto> LoadExtendedForApi(DeviceCommunicationSessionStatisticsV1Constraints constraints, string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                DeviceCommunicationSessionStatisticsExtendedV1 item = LoadForExtended(constraints, id);

                TrnDto apiDto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return apiDto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDto> LoadForApi(DeviceCommunicationSessionStatisticsTestV1Constraints constraints, string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                DeviceCommunicationTestV1 item = LoadTest(constraints, id);

                TrnDto apiDto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return apiDto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(DeviceCommunicationSessionStatisticsV1Constraints constraints, DeviceCommunicationSessionStatisticsV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<DeviceCommunicationSessionStatisticsV1> items = Search(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchExtendedForApi(DeviceCommunicationSessionStatisticsV1Constraints constraints, DeviceCommunicationSessionStatisticsExtendedV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<DeviceCommunicationSessionStatisticsExtendedV1> items = SearchForExtended(constraints, filters, settings);

                TrnDtoCollection apiDtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return apiDtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(DeviceCommunicationSessionStatisticsTestV1Constraints constraints, DeviceCommunicationTestV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<DeviceCommunicationTestV1> items = SearchForTests(constraints, filters, settings);

                TrnDtoCollection apiDtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return apiDtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private DeviceCommunicationSessionStatisticsV1 Load(DeviceCommunicationSessionStatisticsV1Constraints constraints, string id)
        {
            try
            {
                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                DeviceCommunicationSessionStatisticsV1 dto = _repo.Load(id);

                if (dto == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.Id.ToKvp(id));

                return dto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private DeviceCommunicationTestV1 LoadTest(DeviceCommunicationSessionStatisticsTestV1Constraints constraints, string id)
        {
            try
            {
                ValidateSearchConstraints(constraints);

                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                DeviceCommunicationTestV1 dto = _repo.LoadTest(id);

                if (dto == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.Id.ToKvp(id));

                return dto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private DeviceCommunicationSessionStatisticsExtendedV1 LoadForExtended(DeviceCommunicationSessionStatisticsV1Constraints constraints, string id)
        {
            try
            {
                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                DeviceCommunicationSessionStatisticsExtendedV1 dto = _repo.LoadForExtended(id);

                if (dto == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.Id.ToKvp(id));

                return dto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<DeviceCommunicationSessionStatisticsV1> Search(DeviceCommunicationSessionStatisticsV1Constraints constraints, DeviceCommunicationSessionStatisticsV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchFilters(filters);

                var items = _repo.Search(constraints, filters, settings);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<DeviceCommunicationSessionStatisticsExtendedV1> SearchForExtended(DeviceCommunicationSessionStatisticsV1Constraints constraints, DeviceCommunicationSessionStatisticsExtendedV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchFilters(filters);

                var items = _repo.SearchForExtended(constraints, filters, settings);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<DeviceCommunicationTestV1> SearchForTests(DeviceCommunicationSessionStatisticsTestV1Constraints constraints, DeviceCommunicationTestV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchConstraints(constraints);

                ValidateSearchFilters(filters);

                var items = _repo.SearchForTests(constraints, filters, settings);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDtoCollection SearchForReport(DeviceCommunicationSessionStatisticsV1Constraints constraints, DeviceCommunicationSessionStatisticsV1Filters filters, TrnReportSettingsV1 settings)
        {
            try
            {
                IEnumerable<DeviceCommunicationSessionStatisticsV1> items = Search(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDtoCollection SearchForDeviceCommunicationSessionStatisticsTestReport(DeviceCommunicationSessionStatisticsTestV1Constraints constraints, DeviceCommunicationTestV1Filters filters, TrnReportSettingsV1 settings)
        {
            try
            {
                IEnumerable<DeviceCommunicationTestV1> items = SearchForTests(constraints, filters, settings);

                TrnDtoCollection apiDtoItems = items.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return apiDtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchConstraints(DeviceCommunicationSessionStatisticsV1Constraints constraints)
        { }

        public void ValidateSearchConstraints(DeviceCommunicationSessionStatisticsTestV1Constraints constraints)
        {
            ValidateConstraintsForCommunicationTest(constraints);
        }

        public void ValidateSearchFilters(DeviceCommunicationSessionStatisticsV1Filters filters)
        {
            filters.Id?.Validate(TrnFilterMode.Equal);
            filters.DeviceId?.Validate(TrnFilterMode.Equal);
            filters.DeviceSerialNumber?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like, TrnFilterMode.NotEqual }, TrnFilterMode.Like);
            filters.DeviceService?.Validate(TrnFilterMode.Equal);
            filters.DeviceBrand?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.DeviceModel?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.DeviceSizeClass?.Validate(TrnFilterMode.Equal);
            filters.DeviceStatus?.Validate(TrnFilterMode.Equal);
            filters.Source?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like, TrnFilterMode.NotEqual }, TrnFilterMode.Like);
            filters.Date?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
            filters.Result?.Validate(TrnFilterMode.Equal);
            filters.FailReason?.Validate(TrnFilterMode.Equal);
            filters.Mode?.Validate(TrnFilterMode.Equal);
            filters.LastHesStrategyStep?.Validate(TrnFilterMode.Equal);
            filters.CompanyId = ApplyAllowedCompanies(filters.CompanyId, UnitOfWork.Context);
            filters.CompanyDescription?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like, TrnFilterMode.NotEqual }, TrnFilterMode.Like);
        }

        public void ValidateSearchFilters(DeviceCommunicationTestV1Filters filters)
        {
            filters.Id?.Validate(TrnFilterMode.Equal);
            filters.CompanyId = ApplyAllowedCompanies(filters.CompanyId, UnitOfWork.Context);
            filters.RemoteReadingId?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.Status?.Validate(TrnFilterMode.Equal);
            filters.DeviceCommunicationInfoFailReason?.Validate(TrnFilterMode.Equal);
            filters.Source?.Validate(TrnFilterMode.Equal);
            filters.Date?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
        }

        public void ValidateSearchFilters(DeviceCommunicationSessionStatisticsExtendedV1Filters filters)
        {
            filters.Id?.Validate(TrnFilterMode.Equal);
            filters.DeviceId?.Validate(TrnFilterMode.Equal);
            filters.DeviceSerialNumber?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like, TrnFilterMode.NotEqual }, TrnFilterMode.Like);
            filters.DeviceService?.Validate(TrnFilterMode.Equal);
            filters.DeviceBrand?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.DeviceModel?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.DeviceSizeClass?.Validate(TrnFilterMode.Equal);
            filters.DeviceStatus?.Validate(TrnFilterMode.Equal);
            filters.SupplyPointId?.Validate(TrnFilterMode.Equal);
            filters.SupplyPointCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.CustomerId?.Validate(TrnFilterMode.Equal);
            filters.CustomerDescription?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like, TrnFilterMode.NotEqual }, TrnFilterMode.Like);
            filters.CustomerCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.Source?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like, TrnFilterMode.NotEqual }, TrnFilterMode.Like);
            filters.Date?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
            filters.Result?.Validate(TrnFilterMode.Equal);
            filters.FailReason?.Validate(TrnFilterMode.Equal);
            filters.Mode?.Validate(TrnFilterMode.Equal);
            filters.LastHesStrategyStep?.Validate(TrnFilterMode.Equal);
            filters.CompanyId = ApplyAllowedCompanies(filters.CompanyId, UnitOfWork.Context);
            filters.CompanyDescription?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like, TrnFilterMode.NotEqual }, TrnFilterMode.Like);
        }

        public TrnDataOutcome<List<TrnDataItemOutcome<DeviceCommunicationSessionStatisticsRawDataV1>>> CreateForDataSet(IEnumerable<DeviceCommunicationSessionStatisticsRawDataV1> dtoItems, TrnDataItemOutcomeSettings settings)
        {
            try
            {
                if (dtoItems == null || dtoItems.Count() == 0)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceCommunicationSessionStatistics);

                var itemsOutcome = new List<TrnDataItemOutcome<DeviceCommunicationSessionStatisticsRawDataV1>>();

                var dtNow = DateTime.Now;

                //To make more efficient
                foreach (var dtoItem in dtoItems)
                {
                    TrnDataItemOutcome<DeviceCommunicationSessionStatisticsRawDataV1> itemOutcome = null;
                    try
                    {
                        Validate(dtoItem);

                        var internalDto = new InternalDeviceCommunicationSessionStatisticsRawDataV1()
                        {
                            RawData = dtoItem,
                            ReceivingDate = DateTime.Now
                        };

                        try
                        {
                            UpdateOriginResultIfNeeded(internalDto);
                        }
                        catch (Exception exc)
                        {
                            UnitOfWork.Logger.WriteError(exc, $"Cannot update origin result");
                        }

                        var createdItem = _repoRaw.Create(internalDto);

                        string id = createdItem.RawData.Id.IfNullOrWhiteSpace(() => createdItem.RawData.SerializeAsJson(UnitOfWork.Context));
                        itemOutcome = (settings.DataItemIncluded ? createdItem.RawData : null).AsSuccess(id);
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex);
                        itemOutcome = ex.AsError<DeviceCommunicationSessionStatisticsRawDataV1>(dtoItem.Id.IfNullOrWhiteSpace(() => dtoItem.TrySerializeAsJson(UnitOfWork.Context)));
                    }

                    itemsOutcome.Add(itemOutcome);
                }

                var outcome = BuildDataOutcome(itemsOutcome, settings);
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public async Task ImportNewItemsAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            try
            {
                Func<string, string> GetCompleteLogMessage = (message) => { return $"{nameof(ImportNewItemsAsync)}: {message}"; };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
                maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

                CleanupMarkedItems();

                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    long ptag = GetNewNumericProcessingMarker();

                    int itemsCount = _repoRaw.MarkNewItems(ptag, maxItems);

                    _repoRaw.ImportItemsForProcessing(ptag);
                    _repoRaw.DeleteProcessedItems(ptag);

                    return Task.FromResult(itemsCount);
                };

                await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, cancellationToken).ConfigureAwait(false);

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public async Task ImportItemsForReportingAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            try
            {
                Func<string, string> GetCompleteLogMessage = (message) => { return $"{nameof(ImportItemsForReportingAsync)}: {message}"; };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
                maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

                CleanupMarkedDailyDeviceCommunicationStatisticItems();

                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    long ptag = GetNewNumericProcessingMarker();

                    int itemsCount = _repoProcessingData.MarkItemsForReporting(ptag, maxItems);
                    _repoProcessingData.InsertIntoReportingTable(ptag);
                    _repoProcessingData.Unmark(ptag);

                    return Task.FromResult(itemsCount);
                };

                await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, cancellationToken).ConfigureAwait(false);

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public async Task ProcessAlarmsAsync(int maxItemsPerIteration, int maxIterations, DeviceAlarmSettingsHelperV1 deviceAlarmSettingsHelper, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                Func<string, string> GetCompleteLogMessage = (message) => { return $"{nameof(ProcessAlarmsAsync)}: {message}"; };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
                maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    long ptag = GetNewNumericProcessingMarker();

                    int itemsCount = _repoProcessingData.MarkForAlarmsProcessing(ptag, maxItems);

                    // Once imported, unrecognized items are not processed for alarms nor used for statistics
                    _ = _repoProcessingData.ChangeStatusAndLog(ptag, MdmDeviceCommunicationStatus.Imported, MdmDeviceCommunicationStatus.Final, onlyUnrecognizedDevices: true, clearPtag: false);
                    _ = _repoProcessingData.DeleteProcessedItems(ptag, MdmDeviceCommunicationStatus.Final);

                    // Insert remaining records in the processing table for alarms, including only the communications of devices belonging to companies with at least one communications alarm enabled
                    Dictionary<string, List<MdmServiceKind>> enabledServicesByIdn = deviceAlarmSettingsHelper.GetServicesWithEnabledCommunicationAlarmSettingByIdn();
                    _repoProcessingData.InsertIntoProcessingForAlarms(ptag, enabledServicesByIdn);

                    _repoProcessingData.ChangeStatusAndLog(ptag, MdmDeviceCommunicationStatus.Imported, MdmDeviceCommunicationStatus.ProcessedAlarms);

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

        public async Task CleanupDeviceCommunicationHistoryAsync(int maxItemsPerIteration, int maxIterations, uint thresholdDays, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                Func<string, string> GetCompleteLogMessage = (message) => { return $"{nameof(CleanupDeviceCommunicationHistoryAsync)}: {message}"; };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
                maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    int itemsCount = _repoProcessingData.HistoryCleanup(thresholdDays, maxItems);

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

        public TrnDataOutcome<DeviceCommunicationTestV1> EnqueueForApi(DeviceCommunicationSessionStatisticsTestV1Constraints constraints, DeviceCommunicationTestRequestV1 request)
        {
            try
            {
                ValidateSearchConstraints(constraints);
                ValidateRequest(request);

                string hesTicket = Guid.NewGuid().ToString();

                var hesOutcome = SendCommunicationTestHesRequest(request, hesTicket);

                if (hesOutcome == null || hesOutcome.ResponseTicket.IsNullOrEmpty())
                    throw new Exception($"Response communication test ticket from HES is null or empty");

                if (hesOutcome.ResponseTicket != hesTicket)
                {
                    UnitOfWork.Logger.WriteWarning($"Sent communication test ticket {hesTicket} differs from the ticket returned by HES {hesOutcome.ResponseTicket}");
                    hesTicket = hesOutcome.ResponseTicket;
                }

                var internalRequest = new InternalDeviceCommunicationTestV1()
                {
                    Info = new InternalDeviceCommunicationTestRequestInfoV1() { SourceRequest = request, HesResponse = hesOutcome },
                    Source = constraints.Source.Value,
                    HesTicket = hesTicket,
                    Status = MdmDeviceCommunicationTestStatus.Pending,
                    CreationDate = DateTime.Now,
                    CreationOperatorDescription = UnitOfWork.Context.User?.OperatorDescription.IfNullOrEmpty(() => MdmConstants.MdmOperatorDescription)
                };

                DeviceCommunicationTestV1 commTestCreated = _repo.Create(internalRequest);

                var outcome = commTestCreated.AsCompleted();

                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public async Task MarkAsFailedPendingCommunicationTestsAsync(int maxItemsPerIteration, int maxIterations, uint pendingDaysThreshold, CancellationToken cancellationToken)
        {
            try
            {
                Func<string, string> GetCompleteLogMessage = (message) => { return $"{nameof(MarkAsFailedPendingCommunicationTestsAsync)}: {message}"; };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START Scheduler"));

                if (pendingDaysThreshold == 0)
                {
                    pendingDaysThreshold = MdmConstants.DefaultDaysThresholdForPendingDeviceCommunicationTest;
                    UnitOfWork.Logger.WriteInfo(GetCompleteLogMessage($"Threshold not applicable, use default parameter ({pendingDaysThreshold})"));
                }

                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
                maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

                Func<int, CancellationToken, Task<int>> processingFunction = (maxItems, ct) =>
                {
                    int itemsCount = _repo.MarkAsFailedPendingCommunicationTests(pendingDaysThreshold, maxItems);

                    return Task.FromResult(itemsCount);
                };

                await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, processingFunction, cancellationToken).ConfigureAwait(false);

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END Scheduler"));
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private DeviceCommunicationTestOutcomeV1 SendCommunicationTestHesRequest(DeviceCommunicationTestRequestV1 request, string hesTicket)
        {
            DeviceCommunicationTestOutcomeV1 testResult = null;
            string requestInfoForLog = request.TrySerializeAsJson(UnitOfWork.Context);
            try
            {
                InternalHesPluginV1 plugin = _repoPlugins.Load(request.HesPluginId);
                ICommandV1HesRepository commandRepository = _hesFactory.CreateHesCommandRepository(plugin, UnitOfWork);

                UnitOfWork.Logger.WriteDebug($"Sending communication test request to Hes {plugin.Id} - {plugin.Kind} with parameters {requestInfoForLog}");
                testResult = commandRepository.SendCommunicationTestRequest(hesTicket, request);

                UnitOfWork.Logger.WriteDebug($"Sent communication test request: {testResult.TrySerializeAsJson(UnitOfWork.Context)}");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Error sending communication test request to Hes with parameters {requestInfoForLog}");
                throw;
            }

            return testResult;
        }

        /// <summary>
        /// If the given HES data refers to a communication test or "Outbound call" command, update the origin with the communication result info.
        /// </summary>
        /// <param name="internalDto"></param>
        private void UpdateOriginResultIfNeeded(InternalDeviceCommunicationSessionStatisticsRawDataV1 internalDto)
        {
            if (internalDto != null && internalDto.RawData != null && !internalDto.RawData.CommandExternalId.IsNullOrEmpty() && internalDto.RawData.Result.HasValue)
            {
                //Responses may include the HES ticket string (External ID)
                //but the presence of the External ID may originate from a communication test or a "Outbound call" command

                //Let's try to update the communication tests first
                bool isCommunicationTestUpdated = UpdateCommunicationTestIfNeeded(internalDto);
                if (!isCommunicationTestUpdated)
                {
                    //Let's try to update the "Outbound call" command
                    UpdateOutboundCallCommandIfNeeded(internalDto);
                }
            }
        }

        private bool UpdateCommunicationTestIfNeeded(InternalDeviceCommunicationSessionStatisticsRawDataV1 internalDto)
        {
            bool isUpdated = false;

            if (internalDto != null && internalDto.RawData != null && !internalDto.RawData.CommandExternalId.IsNullOrEmpty() && internalDto.RawData.Result.HasValue)
            {
                MdmDeviceCommunicationTestStatus newStatus = internalDto.RawData.Result.Value == MdmDeviceCommunicationResult.Success || internalDto.RawData.Result.Value == MdmDeviceCommunicationResult.PartialSuccess ? MdmDeviceCommunicationTestStatus.Completed : MdmDeviceCommunicationTestStatus.Failed;

                int affectedRowsCount = _repo.UpdateCommunicationTestByCommunicationInfo(internalDto.RawData.CommandExternalId, newStatus, internalDto.ReceivingDate, internalDto.RawData);
                // if affectedRowsCount is 0 it means that the internalDto refers to another command, not a communication test
                isUpdated = affectedRowsCount > 0;
                if (isUpdated)
                    UnitOfWork.Logger.WriteInfo($"Device statistics raw data updated communication test with external id {internalDto.RawData.CommandExternalId}");
                else
                    UnitOfWork.Logger.WriteInfo($"Device statistics raw data did not update any communication test with external id {internalDto.RawData.CommandExternalId}");
            }

            return isUpdated;
        }

        private bool UpdateOutboundCallCommandIfNeeded(InternalDeviceCommunicationSessionStatisticsRawDataV1 internalDto)
        {
            bool isUpdated = false;

            if (internalDto != null && internalDto.RawData != null && !internalDto.RawData.CommandExternalId.IsNullOrEmpty() && internalDto.RawData.Result.HasValue)
            {
                var outcomeContent = new CommandOutcomeContentV1()
                {
                    Source = MdmCommandOutcomeSource.DeviceCommunicationSessionStatistics,
                    Raw = internalDto.RawData.SerializeAsJson(UnitOfWork.Context),
                };

                string hesTicket = internalDto.RawData.CommandExternalId;
                var allowedCommandCodes = new TrnStringArrayFilter(MdmCommandCode.OutboundCall);

                isUpdated = UnitOfWork.Telemanagement.Command.UpdateOutcomeReceivedInfoFromHes(hesTicket, allowedCommandCodes, DateTime.Now, outcomeContent);
                if (isUpdated)
                    UnitOfWork.Logger.WriteInfo($"Device statistics raw data updated outbound call command with external id {hesTicket}");
                else
                    UnitOfWork.Logger.WriteInfo($"Device statistics raw data did not update any outbound call with external id {hesTicket}");
            }

            return isUpdated;
        }

        public void CleanupMarkedItems()
        {
            long cleanupTag = GetCleanupNumericProcessingMarker();
            try
            {
                _repoRaw.UnmarkForCleanup(cleanupTag);
                UnitOfWork.Logger.WriteDebug($"Removed device communication session statistics markers older than \"{cleanupTag}\"");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Failed to remove device communication session statistics markers older than \"{cleanupTag}\": {ex.Message} ");
                throw;
            }
        }

        private void Validate(DeviceCommunicationSessionStatisticsRawDataV1 item)
        {
            if (item == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceCommunicationSessionStatistics);

            if (!item.Date.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Date);

            if (item.Source.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Source);

            if (!item.Result.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Result);

            if (!item.Result.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Result.ToKvp(item.Result.Value));
        }

        private void ValidateRequest(DeviceCommunicationTestRequestV1 dto)
        {
            if (dto == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceCommunicationTest);

            if (dto.CompanyId.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

            UnitOfWork.Context.User.ThrowIfCannotAccessByCompanyId(dto.CompanyId);

            if (dto.HesPluginId.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.HesPluginId);

            if (dto.HesProtocolCode.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.HesProtocol);

            if (dto.RemoteReadingId.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.RemoteReadingId);

            if (!dto.Mode.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Mode);

            if (!dto.Mode.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Mode.ToKvp(dto.Mode.Value));

            if ((MdmOutboundCallCommunicationMode.GPRS == dto.Mode.Value) && dto.DeviceNetworkAddress.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceNetworkAddress);

            if ((MdmOutboundCallCommunicationMode.GSM == dto.Mode.Value) && dto.DevicePhoneNumber.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DevicePhoneNumber);

            if ((MdmOutboundCallCommunicationMode.AccessServer == dto.Mode.Value) && dto.DevicePhoneNumber.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DevicePhoneNumber);

            if ((dto.ApplyDeviceClockSynchronizationStrategy ?? false) && dto.DeviceSecurityKey.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceSecurityKey);
        }

        private void ValidateConstraintsForCommunicationTest(DeviceCommunicationSessionStatisticsTestV1Constraints constraints)
        {
            if (!constraints.Service.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Service);

            if (!constraints.Service.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(constraints.Service.Value));

            if (constraints.Service != MdmServiceKind.Electric)
            {
                string message = "The communication test is not supported for the requested service";
                throw new TrnWrongParameterException(UnitOfWork.Resources, message, message, MdmProperty.Service.ToKvp(constraints.Service));
            }
        }
    }
}