using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Web;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TerranovaReadings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDMM.Domain.V1;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders
{
    public partial class WorkOrderV1Service
    {
        private async Task NotifyOutcomeToTerranovaReadingsAsync(string token, IEnumerable<InternalWorkOrderV1> workOrders, CancellationToken cancellationToken)
        {
            try
            {
                var outcomeReadings = GetWorkOrderReadingsAndWorkOrderNotificationsOutcomes(workOrders);
                var workOrdersNotificationsOutcomes = outcomeReadings.Item1;
                var readingsData = outcomeReadings.Item2;

                string companyId = workOrders.First().Company.Id;
                string erpCode = MdmErpCode.TerranovaReadings;

                var pluginParameters = LoadCommunicationParameters(companyId, erpCode);

                if (!pluginParameters.IsValid())
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmErrorCode.InvalidConfiguration,
                                                            $"Could not retrieve plugin settings for CompanyId: {companyId}, ErpCode: {erpCode}" +
                                                            $"{Environment.NewLine}{pluginParameters.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}", null);

                UnitOfWork.Logger.WriteDebug($"Start sending a block of {readingsData?.Count ?? 0} readings to MDMM");

                TrnHttpClientOutcome<OutcomeImportReading> mdmMOutcome = null;
                if (readingsData?.Count > 0)
                {
                    mdmMOutcome = await _repoMdmMMeasures.SendTotalizersAsync(pluginParameters.ApiUrl,
                                                                                pluginParameters.EIPMode,
                                                                                token,
                                                                                readingsData,
                                                                                cancellationToken)
                                    .ConfigureAwait(false);

                    UnitOfWork.Logger.WriteDebug($"End sending a block of {readingsData?.Count ?? 0} readings to MDMM");

                    if (!mdmMOutcome.IsSuccess || !mdmMOutcome.Response.IsSuccessStatusCode)
                        throw new TrnCommunicationException(mdmMOutcome?.ErrorOutcome.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger));
                }

                foreach (var workOrderNotificationOutcome in workOrdersNotificationsOutcomes)
                {
                    FillNotificationOutcomeInfo(workOrderNotificationOutcome);

                    FillCommunicationOutcomeInfo(mdmMOutcome, workOrderNotificationOutcome);
                }

                _repoWorkOrders.UpdateForNotificationsOutcomes(workOrdersNotificationsOutcomes);

            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
            }
        }

        private void FillNotificationOutcomeInfo(InternalSentWorkOrderNotificationOutcomeV1 workOrderNotificationOutcome)
        {
            var dtNow = DateTime.Now;

            workOrderNotificationOutcome.LastEditingDate = dtNow;
            workOrderNotificationOutcome.EndDate = dtNow;
            workOrderNotificationOutcome.SentDate = dtNow;
            workOrderNotificationOutcome.OutcomeDate = dtNow;
        }

        private void FillCommunicationOutcomeInfo(TrnHttpClientOutcome<OutcomeImportReading> mdmMOutcome, InternalSentWorkOrderNotificationOutcomeV1 workOrderNotificationOutcome)
        {
            try
            {
                if (mdmMOutcome == null || mdmMOutcome.IsSuccess)
                {
                    workOrderNotificationOutcome.CommunicationStatus = workOrderNotificationOutcome.HasReadings ?? true ? MdmWorkOrderMacroPhaseStatus.Completed : MdmWorkOrderMacroPhaseStatus.Disabled;
                    workOrderNotificationOutcome.Result = true;

                    if (workOrderNotificationOutcome.Status != MdmWorkOrderStatus.Completed)
                    {
                        workOrderNotificationOutcome.FailureInfo = new WorkOrderFailureInfoV1
                        {
                            Code = MdmWorkOrderErrorCode.NoDataRetrieved
                        };
                    }
                }
                else
                {
                    var res = mdmMOutcome.Outcome.ToString();

                    TrnDataOutcome<TrnErrorOutcome> errorResult = res.DeserializeJson<TrnDataOutcome<TrnErrorOutcome>>(UnitOfWork.Context);

                    workOrderNotificationOutcome.CommunicationStatus = MdmWorkOrderMacroPhaseStatus.Failed;
                    workOrderNotificationOutcome.Result = false;
                    workOrderNotificationOutcome.FailureInfo = new WorkOrderFailureInfoV1()
                    {
                        Code = MdmWorkOrderErrorCode.NotificationFailed,
                        Message = $"Received Outcome \"{errorResult.Data.ErrorMessage}: {errorResult.Data.DetailsMessage}\" from TerranovaReadings"
                    };
                }
            }
            catch (Exception ex)
            {
                workOrderNotificationOutcome.CommunicationStatus = MdmWorkOrderMacroPhaseStatus.Failed;
                workOrderNotificationOutcome.Result = false;
                workOrderNotificationOutcome.FailureInfo = new WorkOrderFailureInfoV1()
                {
                    Code = MdmWorkOrderErrorCode.NotificationFailed,
                    Message = $"Exception while sending to TerranovaReadings: {ex.Message}"
                };

                UnitOfWork.Logger.WriteError(ex);
            }

            var outcomeBaseInfo = new OutcomeImportReadingBaseInfoV1(mdmMOutcome?.Outcome?.Data);
            workOrderNotificationOutcome.OutcomeRawContent = outcomeBaseInfo.TrySerializeAsJson(UnitOfWork.Context);
        }

        private Tuple<List<InternalSentWorkOrderNotificationOutcomeV1>, List<ReadingData>> GetWorkOrderReadingsAndWorkOrderNotificationsOutcomes(IEnumerable<InternalWorkOrderV1> workOrders)
        {
            try
            {
                var workOrderNotificationsOutcomes = new List<InternalSentWorkOrderNotificationOutcomeV1>();
                var readingsData = new List<ReadingData>();

                foreach (var workOrder in workOrders)
                {
                    try
                    {
                        var workOrderDataReadingContent = BuildWorkOrderDataReadingContent(workOrder);

                        var outcome = GetReadingsData(workOrder, workOrderDataReadingContent);

                        var workOrderNotificationOutcome = new InternalSentWorkOrderNotificationOutcomeV1
                        {
                            Id = workOrder.Id,
                            Status = outcome.WorkOrderResult ? MdmWorkOrderStatus.Completed : MdmWorkOrderStatus.Failed,
                            SentRawContent = outcome?.ReadingsData.TrySerializeAsJson(UnitOfWork.Context),
                            HasReadings = outcome?.ReadingsData.Count > 0,
                        };

                        workOrderNotificationsOutcomes.Add(workOrderNotificationOutcome);

                        readingsData.AddRange(outcome.ReadingsData);
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex, $"Id({workOrder.CleanId}) ErpCode ({workOrder.ErpCode}) RequestId ({workOrder.RequestId}) => Error: {ex.Message}");
                    }
                }

                return new Tuple<List<InternalSentWorkOrderNotificationOutcomeV1>, List<ReadingData>>(workOrderNotificationsOutcomes, readingsData);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return null;
            }
        }

        private WorkOrderDataReadingElectricContentV1 BuildWorkOrderDataReadingContent(InternalWorkOrderV1 workOrder)
        {
            var workOrderDataReadingContent = workOrder.ExternalContent.Request.Content.Raw.DeserializeJson<WorkOrderDataReadingElectricContentExtendedV1>(UnitOfWork.Context);

            workOrderDataReadingContent.FillSpecializedContentWithDefaultData(workOrder.RequestedStartDate, workOrder.StartDate, workOrder.DueDate);

            return workOrderDataReadingContent;
        }

        public WorkOrderReadingsDataResult GetReadingsData(InternalWorkOrderV1 workOrder, WorkOrderDataReadingElectricContentV1 workOrderDataReadingContent)
        {
            UnitOfWork.Logger.WriteDebug($"Work order({workOrder.CleanId}): START Creation of List of ReadingData");

            WorkOrderReadingsDataResult checkingOutcome = null;

            if (workOrder.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed)
            {
                List<ReadingData> rawReadingData = null;

                if ((workOrder.ExecutionMode == MdmWorkOrderExecutionMode.Remote && workOrderDataReadingContent.ExecutionStrategyCode == MdmWorkOrderExecutionStrategyCode.RetrieveDataFromDeviceOnly) || workOrder.IsWorkForceDataReadingWithExternalHesFlow)
                {
                    if (workOrder.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed)
                    {
                        List<InternalCommandV1> commands = _repoCommands.SearchForCommandInfo(new CommandV1Constraints() { WorkOrderId = workOrder.Id }, null, new TrnSearchSettingsV1(), true, true);

                        if (commands != null && commands.Count > 0)
                        {
                            var command = commands.First();

                            if (command.Status == MdmCommandStatus.Completed)
                            {
                                var commandReadings = GetCommandOutcomeReadings(command, false);

                                var readingDataFilters = GetReadingDataFilters(workOrder, workOrderDataReadingContent);

                                List<InternalReadingRawDataV1> filteredReadings;
                                if (!workOrderDataReadingContent.Criteria.HasValue)
                                    filteredReadings = commandReadings;
                                else
                                    filteredReadings = FilterReadings(commandReadings, readingDataFilters, workOrderDataReadingContent.Criteria.Value);

                                rawReadingData = _repoReadingsRawData.BuildReadingData(filteredReadings, workOrder.SupplyPointCode, UnitOfWork.Context, workOrder.DeviceSerialNumber);
                            }
                        }
                    }
                }
                else
                {
                    var readingDataFilters = GetReadingDataFilters(workOrder, workOrderDataReadingContent);

                    var readingsConstraints = new ReadingV1Constraints { Service = workOrder.Service };

                    rawReadingData = _repoReadings.SearchForTerranovaReadings(readingsConstraints, readingDataFilters, new TrnSearchSettingsV1());
                }

                if (rawReadingData?.Count > 0)
                {
                    if (workOrderDataReadingContent.Criteria.HasValue)
                        rawReadingData = GetOrderedReadingsDataByFilterMode(workOrderDataReadingContent.Criteria.Value, rawReadingData);
                }
                checkingOutcome = CheckReadingsOnRepositoryAndCompleteAnswer(rawReadingData, workOrder, workOrderDataReadingContent.Sign);
            }
            else
            {
                var rejectedData = BuildFailedReadingData(workOrder, null);
                if (workOrder.FailureInfo?.Code == MdmWorkOrderErrorCode.DuplicateWorkOrder)
                    rejectedData.ErrorReason = "D";
                else
                    rejectedData.ErrorReason = "M";
                checkingOutcome = new WorkOrderReadingsDataResult(false, new List<ReadingData>() { rejectedData });
            }

            bool workOrderResult = checkingOutcome.WorkOrderResult;
            List<ReadingData> readingsData = checkingOutcome.ReadingsData;

            foreach (var readingData in readingsData)
            {
                FillFromWorkOrder(readingData, workOrder);
                NormalizeForTerranovaReadings(readingData);
            }

            return new WorkOrderReadingsDataResult(workOrderResult, readingsData);
        }

        private void FillFromWorkOrder(ReadingData readingData, InternalWorkOrderV1 workOrder)
        {
            if (workOrder.IsTammDataReadingWorkOrderWithRetiFlow)
            {
                readingData.Origin = ReadingData.OriginValue.RROAutomatiche;
                readingData.MassiveRequestId = null;
                readingData.RequestId = null;
            }
            else if (workOrder.IsWorkForceDataReadingWithExternalHesFlow)
            {
                readingData.Origin = ReadingData.OriginValue.RROCampoTelegestore;
                readingData.MassiveRequestId = null;
                readingData.RequestId = workOrder.RequestId;
            }
            else
            {
                readingData.Origin = ReadingData.OriginValue.RROTelegestione;
                readingData.MassiveRequestId = workOrder.ExternalId;
                readingData.RequestId = workOrder.RequestId;
            }
        }

        private void NormalizeForTerranovaReadings(ReadingData readingData)
        {
            readingData.Fascia1Attiva = readingData.Fascia1Attiva.ReadingValueFromWattToKilowatt();
            readingData.Fascia1Picco = readingData.Fascia1Picco.ReadingValueFromWattToKilowatt();
            readingData.Fascia1Reattiva = readingData.Fascia1Reattiva.ReadingValueFromWattToKilowatt();
            readingData.Fascia2Attiva = readingData.Fascia2Attiva.ReadingValueFromWattToKilowatt();
            readingData.Fascia2Picco = readingData.Fascia2Picco.ReadingValueFromWattToKilowatt();
            readingData.Fascia2Reattiva = readingData.Fascia2Reattiva.ReadingValueFromWattToKilowatt();
            readingData.Fascia3Attiva = readingData.Fascia3Attiva.ReadingValueFromWattToKilowatt();
            readingData.Fascia3Picco = readingData.Fascia3Picco.ReadingValueFromWattToKilowatt();
            readingData.Fascia3Reattiva = readingData.Fascia3Reattiva.ReadingValueFromWattToKilowatt();
        }

        private List<ReadingData> GetMoreOldReadings(List<ReadingData> readingsData)
        {
            var items = new List<ReadingData>();

            var readingTimestamp = GetDatetimeNow();

            foreach (var reading in readingsData)
            {
                if (reading.DataEsecuzione.HasValue && DateTime.Compare(reading.DataEsecuzione.Value, readingTimestamp) <= 0)
                {
                    readingTimestamp = reading.DataEsecuzione.Value;

                    items.Add(reading);
                }
            }

            return items;
        }

        private WorkOrderReadingsDataResult CheckReadingsOnRepositoryAndCompleteAnswer(List<ReadingData> readingsFromRepository, InternalWorkOrderV1 workOrder, MdmElectricReadingSign? signOfRequestedReadings)
        {
            if (readingsFromRepository?.Any() != true)
            {
                //if automatic data reading work order the method BuildFailedReadingsDataForRequestedSign return zero reading
                var failedReadings = BuildFailedReadingsDataForRequestedSign(workOrder, signOfRequestedReadings);

                return new WorkOrderReadingsDataResult(false, failedReadings);
            }
            else if (!signOfRequestedReadings.HasValue && readingsFromRepository.Count == 1)
            {
                var requestedReadings = AddReadingOfMissingSign(readingsFromRepository, workOrder, signOfRequestedReadings);

                return new WorkOrderReadingsDataResult(true, requestedReadings);
            }
            else if (signOfRequestedReadings.HasValue && readingsFromRepository.Count == 2)
            {
                readingsFromRepository = RemoveReadingOfNotRequestedSign(readingsFromRepository, signOfRequestedReadings);

                return new WorkOrderReadingsDataResult(true, readingsFromRepository);
            }
            else
            {
                return new WorkOrderReadingsDataResult(true, readingsFromRepository);
            }
        }

        private List<ReadingData> AddReadingOfMissingSign(List<ReadingData> readingsFromRepository, InternalWorkOrderV1 workOrder, MdmElectricReadingSign? signOfRequestedReadings)
        {
            var readingDataOnDb = readingsFromRepository.FirstOrDefault();

            var signOfFailedReading = readingDataOnDb.SignOfMeasure == ReadingData.FSMValue.Negative
                                                    ? ReadingData.FSMValue.Positive
                                                    : ReadingData.FSMValue.Negative;

            var failedReadingData = BuildFailedReadingData(workOrder, signOfFailedReading);

            var readingsData = new List<ReadingData> { failedReadingData };

            readingsData.AddRange(readingsFromRepository);

            return readingsData;
        }

        private List<ReadingData> RemoveReadingOfNotRequestedSign(List<ReadingData> readingsFromRepository, MdmElectricReadingSign? signOfRequestedReadings)
        {
            var signOfMeasure = signOfRequestedReadings.Value.GetSignOfMeasure();

            var readingToRemove = readingsFromRepository.Single(x => x.SignOfMeasure != signOfMeasure);

            readingsFromRepository.Remove(readingToRemove);

            return readingsFromRepository;
        }

        private List<ReadingData> GetOrderedReadingsDataByFilterMode(MdmDataReadingFilterMode filterMode, List<ReadingData> readingsData)
        {
            switch (filterMode)
            {
                case MdmDataReadingFilterMode.First:
                    var readingsFromRepositoryGroupedByDataEsecuzione = readingsData
                                                        .GroupBy(item => item.DataEsecuzione, (key, group) => new { DataEsecuzione = key, Items = group.ToList() })
                                                        .ToList()
                                                        .OrderBy(t => t.DataEsecuzione)
                                                        .First();

                    return readingsFromRepositoryGroupedByDataEsecuzione.Items;

                case MdmDataReadingFilterMode.Last:
                    var readingsFromRepositoryGroupedByDataEsecuzioneDesc = readingsData
                                                        .GroupBy(item => item.DataEsecuzione, (key, group) => new { DataEsecuzione = key, Items = group.ToList() })
                                                        .ToList()
                                                        .OrderByDescending(t => t.DataEsecuzione)
                                                        .First();

                    return readingsFromRepositoryGroupedByDataEsecuzioneDesc.Items;

                case MdmDataReadingFilterMode.Equal:
                case MdmDataReadingFilterMode.Billing:
                    var oldestReading = GetMoreOldReadings(readingsData);

                    return oldestReading;

                default:
                    throw new TrnNotSupportedException($"Requested readings data filter mode {filterMode} not implemented!");
            }
        }

        private List<ReadingData> BuildFailedReadingsDataForRequestedSign(InternalWorkOrderV1 workOrder, MdmElectricReadingSign? signOfRequestedReadings)
        {
            var readingsData = new List<ReadingData>();

            if (workOrder.IsTammDataReadingWorkOrderWithRetiFlow)
            {
                return readingsData;
            }

            if (signOfRequestedReadings.HasValue)
            {
                var signOfMeasure = signOfRequestedReadings.Value.GetSignOfMeasure();

                var readingData = BuildFailedReadingData(workOrder, signOfMeasure);

                readingsData.Add(readingData);
            }
            else
            {
                var readingDataPositive = BuildFailedReadingData(workOrder, ReadingData.FSMValue.Positive);
                readingsData.Add(readingDataPositive);

                var readingDataNegative = BuildFailedReadingData(workOrder, ReadingData.FSMValue.Negative);
                readingsData.Add(readingDataNegative);
            }

            return readingsData;
        }

        private ReadingData BuildFailedReadingData(InternalWorkOrderV1 workOrder, ReadingData.FSMValue? signOfMeasure)
        {
            return new ReadingData
            {
                Esito = Esito.TentativoFallito.GetDbValue(),
                CodePDR = workOrder.SupplyPointCode,
                MeterSerialNumber = workOrder.DeviceSerialNumber,
                SignOfMeasure = signOfMeasure,
                Origin = ReadingData.OriginValue.RROTelegestione,
                ReadingId = Guid.NewGuid().ToString(),
            };
        }

        public ReadingDataFilters GetReadingDataFilters(InternalWorkOrderV1 iwo, WorkOrderDataReadingElectricContentV1 woFilters)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"NotifyOutcomeForErp::SendToTerranovaReadings::GetReadingDataFilters::Work order: ({iwo.CleanId}): {message}";
            };

            Func<InternalWorkOrderV1, DateTime> BuildLastBillingPeriodDateTime = (wo) =>
            {
                DateTime startDate = wo.StartDate ?? DateTime.Now;
                DateTime lastBillingPeriodDateTime = new DateTime(startDate.Year, startDate.Month, 1, 0, 0, 0, DateTimeKind.Local);
                return lastBillingPeriodDateTime;
            };

            Func<InternalWorkOrderV1, DateTime> BuildPreviousBillingPeriodDateTime = (wo) =>
            {
                DateTime startDate = wo.StartDate ?? DateTime.Now;
                DateTime previousDate = startDate.AddMonths(-1);
                DateTime previousBillingPeriodDateTime = new DateTime(previousDate.Year, previousDate.Month, 1, 0, 0, 0, DateTimeKind.Local);
                return previousBillingPeriodDateTime;
            };

            var readingDataFilter = new ReadingDataFilters();

            readingDataFilter.PhysicalQuantities = new TrnEnumArrayFilter<MdmReadingMeasureType>
            (
                MdmReadingMeasureType.Tot_EnActive_Wit,
                MdmReadingMeasureType.Tot_EnActive_Exc,
                MdmReadingMeasureType.Tot_IndReactiveEn_Wit,
                MdmReadingMeasureType.Tot_IndReactiveEn_Exc,
                MdmReadingMeasureType.PeakPower_Active_Wit,
                MdmReadingMeasureType.PeakPower_Active_Exc
            );

            readingDataFilter.DeviceSerialNumber = new TrnStringFilter(iwo.DeviceSerialNumber);
            readingDataFilter.SupplyPointCode = new TrnStringFilter(iwo.SupplyPointCode);

            if (woFilters.Criteria.HasValue)
            {
                switch (woFilters.Criteria.Value)
                {
                    case MdmDataReadingFilterMode.Equal:
                        readingDataFilter.Period = new TrnDateTimeFilter(woFilters.Day);
                        readingDataFilter.Period.Mode = TrnFilterMode.Equal;
                        break;

                    case MdmDataReadingFilterMode.Billing:
                        if (woFilters.BillingPeriod.Value == MdmDataReadingBillingPeriod.Last)
                        {
                            DateTime day = BuildLastBillingPeriodDateTime(iwo);
                            readingDataFilter.Period = new TrnDateTimeFilter(day);
                            readingDataFilter.Period.Mode = TrnFilterMode.Equal;
                        }
                        else if (woFilters.BillingPeriod.Value == MdmDataReadingBillingPeriod.Previous)
                        {
                            DateTime day = BuildPreviousBillingPeriodDateTime(iwo);
                            readingDataFilter.Period = new TrnDateTimeFilter(day);
                            readingDataFilter.Period.Mode = TrnFilterMode.Equal;
                        }
                        break;

                    case MdmDataReadingFilterMode.First:
                    case MdmDataReadingFilterMode.Last:
                        readingDataFilter.Period = new TrnDateTimeFilter(woFilters.FromPeriod, woFilters.ToPeriod);
                        readingDataFilter.Period.Mode = TrnFilterMode.Between;
                        break;

                    default:
                        throw new TrnNotSupportedException(GetCompleteLogMessage($"Search for Readings with Criteria {woFilters.Criteria.Value} not supported"));
                }
            }

            if (woFilters.Sign.HasValue)
            {
                switch (woFilters.Sign.Value)
                {
                    case MdmElectricReadingSign.Input:
                        readingDataFilter.PhysicalQuantities = new TrnEnumArrayFilter<MdmReadingMeasureType>(MdmReadingMeasureType.Tot_EnActive_Wit, MdmReadingMeasureType.Tot_IndReactiveEn_Wit, MdmReadingMeasureType.PeakPower_Active_Wit);
                        break;

                    case MdmElectricReadingSign.Output:
                        readingDataFilter.PhysicalQuantities = new TrnEnumArrayFilter<MdmReadingMeasureType>(MdmReadingMeasureType.Tot_EnActive_Exc, MdmReadingMeasureType.Tot_IndReactiveEn_Exc, MdmReadingMeasureType.PeakPower_Active_Exc);
                        break;

                    default:
                        throw new TrnNotSupportedException(GetCompleteLogMessage($"Search for Readings with Sign {woFilters.Sign.Value} not supported"));
                }
            }
            else
            {
                readingDataFilter.PhysicalQuantities = new TrnEnumArrayFilter<MdmReadingMeasureType>(MdmReadingMeasureType.Tot_EnActive_Wit, MdmReadingMeasureType.Tot_IndReactiveEn_Wit, MdmReadingMeasureType.PeakPower_Active_Wit, MdmReadingMeasureType.Tot_EnActive_Exc, MdmReadingMeasureType.Tot_IndReactiveEn_Exc, MdmReadingMeasureType.PeakPower_Active_Exc);
            }

            return readingDataFilter;
        }

        private List<InternalReadingRawDataV1> FilterReadings(List<InternalReadingRawDataV1> commandReadings, ReadingDataFilters readingDataFilters, MdmDataReadingFilterMode criteria)
        {
            var result = new List<InternalReadingRawDataV1>();

            if (commandReadings.IsNullOrEmpty())
                return result;

            foreach (var reading in commandReadings)
            {

                var deviceSerialNumberFilter = readingDataFilters.DeviceSerialNumber;
                if (deviceSerialNumberFilter.IsApplicable())
                {
                    if (!FilterMatchingReadings(deviceSerialNumberFilter, reading.DeviceSerialNumber))
                        continue;
                }

                var physicalQuantitiesFilter = readingDataFilters.PhysicalQuantities;
                if (physicalQuantitiesFilter.IsApplicable())
                {
                    if (!FilterMatchingReadings(physicalQuantitiesFilter, reading.PhysicalQuantity))
                        continue;
                }

                var periodFilter = readingDataFilters.Period;
                if (periodFilter.IsApplicable())
                {
                    if (!FilterMatchingReadings(criteria, periodFilter, reading.Timestamp))
                        continue;
                }

                result.Add(reading);
            }

            if (criteria == MdmDataReadingFilterMode.First && !result.IsNullOrEmpty())
                result = new List<InternalReadingRawDataV1>() { result.OrderBy(x => x.Timestamp).First() };
            else if (criteria == MdmDataReadingFilterMode.Last && !result.IsNullOrEmpty())
                result = new List<InternalReadingRawDataV1>() { result.OrderBy(x => x.Timestamp).Last() };

            return result;
        }

        private bool FilterMatchingReadings(MdmDataReadingFilterMode criteria, TrnDateTimeFilter filter, DateTime? timestamp)
        {
            if (filter == null)
                return false;

            Func<DateTime, DateTime> StartOfDay = (timestamp) =>
            {
                DateTime startOfDay = new DateTime(timestamp.Year, timestamp.Month, timestamp.Day, 0, 0, 0, DateTimeKind.Local);
                return startOfDay;
            };

            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"{nameof(FilterMatchingReadings)}: {message}";
            };

            switch (criteria)
            {
                case MdmDataReadingFilterMode.Equal:
                    if (filter.Mode != TrnFilterMode.Equal)
                        throw new TrnNotSupportedException(GetCompleteLogMessage($"Filter mode {filter.Mode} with criteria {criteria} not supported"));
                    // do not consider time
                    return timestamp.HasValue && filter.Value.HasValue && StartOfDay(timestamp.Value) == StartOfDay(filter.Value.Value);

                case MdmDataReadingFilterMode.Billing:
                    if (filter.Mode != TrnFilterMode.Equal)
                        throw new TrnNotSupportedException(GetCompleteLogMessage($"Filter mode {filter.Mode} with criteria {criteria} not supported"));
                    // consider the time (00:00) already set
                    return timestamp.HasValue && filter.Value.HasValue && timestamp.Value == filter.Value.Value;

                case MdmDataReadingFilterMode.First:
                case MdmDataReadingFilterMode.Last:
                    if (filter.Mode != TrnFilterMode.Between)
                        throw new TrnNotSupportedException(GetCompleteLogMessage($"Filter mode {filter.Mode} with criteria {criteria} not supported"));
                    // consider the time
                    return timestamp.HasValue && filter.FromValue.HasValue && filter.ToValue.HasValue && timestamp >= filter.FromValue.Value && timestamp <= filter.ToValue.Value;

                default:
                    throw new TrnNotSupportedException(GetCompleteLogMessage($"Criteria {criteria} not supported"));
            }
        }

        private bool FilterMatchingReadings(TrnEnumArrayFilter<MdmReadingMeasureType> filter, MdmReadingMeasureType? physicalQuantity)
        {
            if (filter == null)
                return false;

            switch (filter.Mode)
            {
                case TrnFilterMode.Equal:
                    return physicalQuantity.HasValue && !filter.Value.IsNullOrEmpty() && filter.Value.Contains(physicalQuantity.Value);

                case TrnFilterMode.NotEqual:
                    return physicalQuantity.HasValue && !filter.Value.IsNullOrEmpty() && filter.Value.Contains(physicalQuantity.Value);

                case TrnFilterMode.Null:
                    return physicalQuantity == null;

                case TrnFilterMode.NotNull:
                    return physicalQuantity != null;

                default:
                    return false;
            }
        }

        private bool FilterMatchingReadings(TrnStringFilter filter, string value)
        {
            if (filter == null)
                return false;

            switch (filter.Mode)
            {
                case TrnFilterMode.Equal:
                    return filter.Value == value;

                case TrnFilterMode.NotEqual:
                    return filter.Value != value;

                case TrnFilterMode.Null:
                    return value == null;

                case TrnFilterMode.NotNull:
                    return value != null;

                case TrnFilterMode.Like:
                    return value != null && filter.Value != null && value.Contains(filter.Value);

                case TrnFilterMode.StartsWith:
                    return value != null && filter.Value != null && value.StartsWith(filter.Value);

                case TrnFilterMode.EndsWith:
                    return value != null && filter.Value != null && value.EndsWith(filter.Value);

                default: return false;
            }
        }
    }
}
