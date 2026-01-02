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
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TerranovaReadings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TerranovaWorkForce;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.Tamm.Abstractions.Devices;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceData
{
    public partial class DeviceDataV1Service : MdmV1Service<IMdmUnitOfWork>, IDeviceDataV1Service
    {
        private readonly IDeviceDataV1Repository _repo;
        private readonly IDeviceRawDataV1Repository _repoRaw;
        private readonly ITerranovaReadingsV1Repository _repoTerranovaReadings;
        private readonly ITerranovaWorkForceV1Repository _repoTerranovaWorkForce;

        public DeviceDataV1Service(IDeviceDataV1Repository repo, IDeviceRawDataV1Repository repoRaw, ITerranovaReadingsV1Repository repoTerranovaReadings, ITerranovaWorkForceV1Repository repoTerranovaWorkForce)
        {
            _repo = repo;
            _repoRaw = repoRaw;
            _repoTerranovaReadings = repoTerranovaReadings;
            _repoTerranovaWorkForce = repoTerranovaWorkForce;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repo.UnitOfWork = UnitOfWork;
            _repoRaw.UnitOfWork = UnitOfWork;
            _repoTerranovaReadings.UnitOfWork = UnitOfWork;
            _repoTerranovaWorkForce.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDto> LoadForApi(DeviceDataV1Constraints constraints, string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                DeviceDataV1 item = Load(constraints, id);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDto> LoadForExtendedApi(DeviceDataV1Constraints constraints, string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                DeviceDataExtendedV1 item = LoadForExtended(constraints, id);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(DeviceDataV1Constraints constraints, DeviceDataV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<DeviceDataV1> items = Search(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForExtendedApi(DeviceDataV1Constraints constraints, DeviceDataExtendedV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<DeviceDataExtendedV1> items = SearchForExtended(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private DeviceDataV1 Load(DeviceDataV1Constraints constraints, string id)
        {
            try
            {
                ValidateSearchConstraints(constraints);

                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SupplyPointCode);

                var items = _repo.Load(constraints.Service, id);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private DeviceDataExtendedV1 LoadForExtended(DeviceDataV1Constraints constraints, string id)
        {
            try
            {
                ValidateSearchConstraints(constraints);

                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SupplyPointCode);

                var items = _repo.LoadForExtended(constraints.Service, id);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<DeviceDataV1> Search(DeviceDataV1Constraints constraints, DeviceDataV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchConstraints(constraints);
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

        private List<DeviceDataExtendedV1> SearchForExtended(DeviceDataV1Constraints constraints, DeviceDataExtendedV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchConstraints(constraints);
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

        public TrnDtoCollection SearchForReport(DeviceDataV1Constraints constraints, DeviceDataV1Filters filters, TrnReportSettingsV1 settings)
        {
            try
            {
                IEnumerable<DeviceDataV1> items = Search(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchConstraints(DeviceDataV1Constraints constraints)
        {
            if (!constraints.Service.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(constraints.Service));
        }

        public void ValidateSearchFilters(DeviceDataV1Filters filters)
        {
            filters.Id?.Validate(TrnFilterMode.Equal);
            filters.DeviceId?.Validate(TrnFilterMode.Equal);
            filters.DeviceSerialNumber?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like, TrnFilterMode.NotEqual }, TrnFilterMode.Like);
            filters.DeviceBrand?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.DeviceModel?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.DeviceSizeClass?.Validate(TrnFilterMode.Equal);
            filters.DeviceStatus?.Validate(TrnFilterMode.Equal);
            filters.Code?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like, TrnFilterMode.NotEqual }, TrnFilterMode.Like);
            filters.PeriodFrom?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
            filters.PeriodTo?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Between }, TrnFilterMode.LesserOrEqual);
            filters.Source?.Validate(TrnFilterMode.Equal);
            filters.Category?.Validate(TrnFilterMode.Equal);
            filters.CompanyId = ApplyAllowedCompanies(filters.CompanyId, UnitOfWork.Context);
            filters.CompanyDescription?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like, TrnFilterMode.NotEqual }, TrnFilterMode.Like);
        }

        public void ValidateSearchFilters(DeviceDataExtendedV1Filters filters)
        {
            filters.Id?.Validate(TrnFilterMode.Equal);
            filters.DeviceId?.Validate(TrnFilterMode.Equal);
            filters.DeviceSerialNumber?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.DeviceBrand?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.DeviceModel?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.DeviceSizeClass?.Validate(TrnFilterMode.Equal);
            filters.DeviceStatus?.Validate(TrnFilterMode.Equal);
            filters.SupplyPointId?.Validate(TrnFilterMode.Equal);
            filters.SupplyPointCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.CustomerId?.Validate(TrnFilterMode.Equal);
            filters.CustomerDescription?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like, TrnFilterMode.NotEqual }, TrnFilterMode.Like);
            filters.CustomerCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.Code?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like, TrnFilterMode.NotEqual }, TrnFilterMode.Like);
            filters.Period?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
            filters.Source?.Validate(TrnFilterMode.Equal);
            filters.Category?.Validate(TrnFilterMode.Equal);
            filters.CompanyId = ApplyAllowedCompanies(filters.CompanyId, UnitOfWork.Context);
            filters.CompanyDescription?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like, TrnFilterMode.NotEqual }, TrnFilterMode.Like);
        }

        public DeviceRawDataV1 Create(DeviceRawDataV1 dto, MdmExternalSoftware source, DateTime? receivingDate, MdmDataSourceKind dataSourceKind)
        {
            try
            {
                var timestamp = receivingDate ?? DateTime.Now;
                var iDeviceData = dto.ToInternalDeviceRawDataV1(timestamp, source, dataSourceKind);

                Validate(iDeviceData);

                iDeviceData.SetDefaultValues(UnitOfWork.Context);

                InternalDeviceRawDataV1 createdItem = _repoRaw.Create(iDeviceData);

                return createdItem;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private Tuple<bool, string, string, string> GetMainInfoForErpNotification(InternalDeviceRawDataV1 dto, MdmExternalSoftware source)
        {
            bool mustNotify = false;
            string companyId = null;
            string deviceId = null;
            string supplyPointMeterId = null;

            if ((source == MdmExternalSoftware.EnelTwoBeatHes || source == MdmExternalSoftware.StandardIntegrationHes) && (dto.Kind == MdmDeviceRawDataKind.InstallationStatus || dto.Kind == MdmDeviceRawDataKind.ReachabilityStatus))
            {
                WarehouseDeviceV1 device = null;

                try
                {
                    device = UnitOfWork.Masterfiles.LoadWarehouseDeviceByExternalIdentifier(new TrnStringFilter(dto.DeviceSerialNumber), null);
                }
                catch (Exception ex)
                {
                    _ = ex;
                    UnitOfWork.Logger.WriteWarning($"Unable to retrieve Device id by device serial number {dto.DeviceSerialNumber} for erp notification");
                }

                if (device != null && device.Company != null && !device.Company.Id.IsNullOrEmpty())
                {
                    companyId = device.Company.Id;
                    deviceId = device.Id;
                    mustNotify = UnitOfWork.Framework.IsModuleCodeEnabled(device.Company.Id, MdmSwSettingConstants.ModuleCodeForRetiEnergiaCommandsAndOtherDataInterface);

                    if (mustNotify)
                    {
                        try
                        {
                            var ispm = UnitOfWork.Masterfiles.SearchForCurrentSupplyPointMeterOrDefault(new TrnStringFilter(device.Id), null, new TrnStringFilter(dto.SupplyPointCode), new TrnSearchSettingsV1());
                            supplyPointMeterId = ispm?.Id;
                        }
                        catch (Exception ex)
                        {
                            _ = ex;
                            UnitOfWork.Logger.WriteWarning($"Unable to retrieve Supply point id by device serial number {dto.DeviceSerialNumber} , device id {device.Id} , supply point code {dto.SupplyPointCode} for erp notification");
                        }
                    }
                }
            }

            return new Tuple<bool, string, string, string>(mustNotify, companyId, deviceId, supplyPointMeterId);
        }

        public TrnDataOutcome<List<TrnDataItemOutcome<DeviceRawDataV1>>> CreateForDataSetApi(IEnumerable<DeviceRawDataV1> dtoItems, MdmExternalSoftware source, TrnDataItemOutcomeSettings settings)
        {
            try
            {
                if (dtoItems == null || dtoItems.Count() == 0)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceData);

                var itemsOutcome = new List<TrnDataItemOutcome<DeviceRawDataV1>>();

                var dtNow = DateTime.Now;

                var dataSourceKind = MdmDataSourceKind.Read;

                //To make more efficient
                foreach (var dtoItem in dtoItems)
                {
                    TrnDataItemOutcome<DeviceRawDataV1> itemOutcome = null;
                    try
                    {
                        var createdItem = Create(dtoItem, source, dtNow, dataSourceKind);
                        string id = dtoItem.Id.IfNullOrWhiteSpace(() => dtoItem.SerializeAsJson(UnitOfWork.Context));
                        itemOutcome = (settings.DataItemIncluded ? createdItem : null).AsSuccess<DeviceRawDataV1>(id);
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex);
                        itemOutcome = ex.AsError<DeviceRawDataV1>(dtoItem.Id.IfNullOrWhiteSpace(() => dtoItem.TrySerializeAsJson(UnitOfWork.Context)));
                    }

                    itemsOutcome.Add(itemOutcome);
                }

                int successedCounter = itemsOutcome.Where(x => x.Status == TrnDataOutcomeStatus.Success).Count();
                TrnDataOutcomeStatus outcomeStatus = successedCounter == itemsOutcome.Count ? TrnDataOutcomeStatus.Success : (successedCounter > 0 ? TrnDataOutcomeStatus.PartialSuccess : TrnDataOutcomeStatus.Error);

                int itemsCount = itemsOutcome.Count;

                if (settings.ResultKind == TrnDataItemOutcomeResultKind.Failed)
                    itemsOutcome.RemoveAll(x => x.Status != TrnDataOutcomeStatus.Error);
                else if (settings.ResultKind == TrnDataItemOutcomeResultKind.Successful)
                    itemsOutcome.RemoveAll(x => x.Status != TrnDataOutcomeStatus.Success);
                else if (settings.ResultKind == TrnDataItemOutcomeResultKind.Nothing)
                    itemsOutcome.Clear();

                var outcome = new TrnDataOutcome<List<TrnDataItemOutcome<DeviceRawDataV1>>>(itemsOutcome, itemsCount, 0, true, outcomeStatus);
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
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                CleanupMarkedItems();

                Func<string, string> GetCompleteLogMessage = (message) => { return $"Import new device raw data: {message}"; };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
                maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    string ptag = GetNewProcessingMarker();

                    int itemsCount = _repoRaw.MarkNewItems(ptag, maxItems);

                    _repoRaw.ImportRunningItems(ptag);
                    _repoRaw.DeleteProcessedItems(ptag);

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

        public async Task ImportForReportingAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                CleanupMarkedElaboratedItems();

                Func<string, string> GetCompleteLogMessage = (message) => { return $"Import reporting device data: {message}"; };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
                maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    long ptag = GetNewNumericProcessingMarker();

                    int itemsCount = _repo.MarkForInsertIntoReportingTable(ptag, maxItems);

                    _repo.InsertHistoryIntoReportingTable(ptag);
                    _repo.InsertChangesIntoReportingTable(ptag);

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

        public async Task PrepareExportAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                Func<string, string> GetCompleteLogMessage = (message) => { return $"Export preparation of device data: {message}"; };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
                maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    long ptag = GetNewNumericProcessingMarker();

                    int itemsCount = _repo.MarkForExportPreparation(ptag, maxItems);

                    var enabledCompanieIds = GetCompanyIdsForRetiEnergiaCommandsAndOtherDataInterface();
                    var internalEnabledCompanyIds = enabledCompanieIds.Select(x => CompanyV1MappingHelper.MapToInternalId(x, UnitOfWork.Context));

                    //TODO: REMOVE EXPORT TO MDMM AFTER TESTING EXPORT TO MDMW
                    _ = _repo.PrepareExport(ptag, internalEnabledCompanyIds, MdmDeviceDataDestinationType.MDMM);

                    _ = _repo.PrepareExport(ptag, internalEnabledCompanyIds, MdmDeviceDataDestinationType.MDMW);

                    _ = _repo.ChangeStatusAndLog(ptag, MdmInternalDeviceDataStatus.Imported, MdmInternalDeviceDataStatus.Exported);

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

        public async Task ProcessForAlarmGenerationAsync(int maxItemsPerIteration, int maxIterations, DeviceAlarmSettingsHelperV1 deviceAlarmSettingsHelper, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                Func<string, string> GetCompleteLogMessage = (message) => { return $"{nameof(ProcessForAlarmGenerationAsync)}: {message}"; };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
                maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    long ptag = GetNewNumericProcessingMarker();

                    int itemsCount = _repo.MarkForAlarmsProcessing(ptag, maxItems);

                    // Insert the processing table for alarms, including only device data belonging to companies with at least one device alarm enabled
                    Dictionary<string, List<MdmServiceKind>> enabledServicesByIdn = deviceAlarmSettingsHelper.GetServicesWithEnabledDeviceDataAlarmSettingByIdn();

                    List<string> allConfiguredDataCodes = deviceAlarmSettingsHelper.GetAllConfiguredDataCodes();

                    _ = _repo.InsertIntoProcessingForAlarms(ptag, enabledServicesByIdn, allConfiguredDataCodes);

                    _ = _repo.DeleteProcessedAndLog(ptag, MdmInternalDeviceDataStatus.Exported, MdmInternalDeviceDataStatus.ProcessedForAlarmsGeneration, enabledServicesByIdn);

                    _ = _repo.DeleteProcessedAndLog(ptag, MdmInternalDeviceDataStatus.Exported, MdmInternalDeviceDataStatus.FinalStatus);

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

        public async Task CleanProcessedDataAsync(int maxItemsPerIteration, int maxIterations, uint processedChangesDataCleanupDays, uint processedDataCleanupExportDays, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                Func<string, string> GetCompleteLogMessage = (message) => { return $"Cleanup device processed data: {message}"; };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
                maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    int itemsCount = _repo.CleanupHistoryProcessedData(maxItems);
                    itemsCount += _repo.CleanupChangesProcessedData(maxItems, processedChangesDataCleanupDays);

                    itemsCount += _repo.CleanupExportedData(maxItems, processedDataCleanupExportDays);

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

        private void CleanupMarkedElaboratedItems()
        {
            long cleanupTag = GetCleanupNumericProcessingMarker();

            try
            {
                int cleanedUpItems = _repo.UnmarkElaboratedForCleanup(cleanupTag);
                UnitOfWork.Logger.WriteDebug($"Removed processing device data markers older than \"{cleanupTag}\" for {cleanedUpItems} Readings");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Failed Removed processing device data markers older than \"{cleanupTag}\": {ex.Message} ");
            }
        }

        public void CleanupMarkedItems()
        {
            string cleanupTag = GetCleanupProcessingMarker();
            try
            {
                _repoRaw.UnmarkForCleanup(cleanupTag);
                UnitOfWork.Logger.WriteDebug($"Removed device parameters markers older than \"{cleanupTag}\"");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Failed Removed device parameters markers older than \"{cleanupTag}\": {ex.Message} ");
                throw;
            }
        }

        private void Validate(InternalDeviceRawDataV1 item)
        {
            if (item == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceData);

            if (item.DeviceSerialNumber.IsNullOrWhiteSpace() && item.RemoteReadingId.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, new string[] { MdmProperty.DeviceSerialNumber, MdmProperty.RemoteReadingId });

            if (!item.Kind.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Kind);

            if (!item.Kind.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Kind.ToKvp(item.Kind.Value));

            if (item.Kind.Value == MdmDeviceRawDataKind.Custom)
            {
                if (item.CustomInfo == null)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CustomInfo);

                if (item.CustomInfo.Code.IsNullOrEmpty())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, new string[] { MdmProperty.CustomInfo, MdmProperty.Code });

                string customCodePrefix = _repoRaw.GetCustomCodePrefix();

                if (!item.CustomInfo.Code.StartsWith(customCodePrefix))
                {
                    string message = $"Custom code must start with this prefix:  {customCodePrefix}";
                    throw new TrnWrongParameterException(UnitOfWork.Resources, message, message, MdmProperty.Code.ToKvp(item.CustomInfo.Code));
                }

                if (!item.CustomInfo.StorageKind.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, new string[] { MdmProperty.CustomInfo, MdmProperty.StorageKind });

                if (!item.CustomInfo.Category.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, new string[] { MdmProperty.CustomInfo, MdmProperty.Category });
            }

            if (item.RawValue.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.RawValue);

            if (!item.AcquisitionDate.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AcquisitionDate);
        }

        private List<string> GetCompanyIdsForRetiEnergiaCommandsAndOtherDataInterface()
        {
            var companies = UnitOfWork.Framework.SearchForCompanyIdsWithModuleEnabled(MdmSwSettingConstants.ModuleCodeForRetiEnergiaCommandsAndOtherDataInterface, new TrnSearchSettingsV1());
            return companies;
        }
    }
}