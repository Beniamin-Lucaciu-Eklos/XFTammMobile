using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceCommunication
{
    public partial class DeviceCommunicationSessionStatisticsV1Service
    {
        public async Task ImportDailyDeviceCommunicationStatisticItemsAsync(int maxItemsPerIteration, int maxIterations, uint dailyDeviceCommunicationStatisticsThreshold, CancellationToken cancellationToken)
        {
            try
            {
                Func<string, string> GetCompleteLogMessage = (message) => { return $"{nameof(ImportDailyDeviceCommunicationStatisticItemsAsync)}: {message}"; };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
                maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    long ptag = GetNewNumericProcessingMarker();

                    int itemsCount = _repoRaw.MarkDeviceCommunicationsForStatistics(ptag, dailyDeviceCommunicationStatisticsThreshold, maxItems);

                    _repoRaw.ImportDailyDeviceCommunicationStatisticItems(ptag);
                    _repoRaw.DeleteProcessedDailyDeviceCommunicationStatisticItems(ptag);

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

        public void CleanupMarkedDailyDeviceCommunicationStatisticItems()
        {
            var cleanupTag = GetCleanupNumericProcessingMarker();

            try
            {
                _repoRaw.UnmarkDailyDeviceCommunicationStatisticForCleanup(cleanupTag);
                UnitOfWork.Logger.WriteDebug($"Removed device communication session statistics markers older than \"{cleanupTag}\"");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Failed removing device communication session statistics markers older than \"{cleanupTag}\": {ex.Message} ");
                throw;
            }
        }

        public async Task CalculatesExpectedDailyDeviceCommunicationsAsync(int maxItemsPerIteration, int maxIterations, uint numberOfDaysToGenerate, CancellationToken cancellationToken)
        {
            try
            {
                Func<string, string> GetCompleteLogMessage = (message) => { return $"{nameof(CalculatesExpectedDailyDeviceCommunicationsAsync)}: {message}"; };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START Scheduler"));

                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
                maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

                UnmarkExpectedDailyDeviceCommunicationsForCleanup();

                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    long ptag = GetNewNumericProcessingMarker();

                    var markedData = _repoWarehouse.MarkForExpectedDailyDeviceCommunicationsCalculation(ptag, maxItems, numberOfDaysToGenerate);

                    if (!markedData.Items.IsNullOrEmpty())
                    {
                        List<InternalExpectedDeviceComunication> itemsC = markedData.Items.ToList();

                        foreach (var item in itemsC)
                        {
                            var expectedCommunications = new List<InternalDeviceExpectedCommunicationSessionStatisticsV1>();

                            DateTime processFrom = (item.LastDayComputation ?? DateTime.Now.AddDays(-1)).AddDays(1).Date;
                            DateTime processTo = DateTime.Now.AddDays(numberOfDaysToGenerate).Date;

                            int totalDays = Convert.ToInt32((processTo - processFrom).TotalDays);
                            item.SupplyPointMeterRemovalDate = item.SupplyPointMeterRemovalDate ?? DateTime.MinValue;
                            item.SupplyPointMeterInstallationDate = item.SupplyPointMeterInstallationDate ?? DateTime.MinValue;
                            switch (item.ServiceKind)
                            {
                                case MdmServiceKind.Electric:
                                    if (!item.ActualFields.HesProtocolCode.StartsWith(MdmConstants.EnelHesProtocolCodePrefix))
                                    {
                                        for (int i = 0; i <= totalDays; i++)
                                        {
                                            DateTime currentDate = processFrom.AddDays(i);

                                            bool isInstalled = _repoWarehouse.CheckIsInstalled(currentDate, item);

                                            var expected = ExpectedDeviceCommunicationInfoHelper.ComputeForElectricDevice(currentDate, isInstalled);
                                            uint expectedCommunicationsCount = ExpectedDeviceCommunicationInfoHelper.ComputeTotalCount(expected);

                                            var communication = new InternalDeviceExpectedCommunicationSessionStatisticsV1();
                                            communication.ReceivingDate = currentDate;
                                            communication.CompanyId = item.CompanyId;
                                            communication.WarehouseDeviceId = item.Id;
                                            communication.ExpectedDeviceCommunications = expectedCommunicationsCount;

                                            communication.InformationsExpectedCommunications = new InternalDailyDeviceCommunicationsComputationInfoV1();
                                            communication.InformationsExpectedCommunications.Configuration = null;
                                            communication.InformationsExpectedCommunications.ExpectedCommunicationInfos = expected;
                                            communication.InformationsExpectedCommunications.IsDefaultConfiguration = null;
                                            communication.InformationsExpectedCommunications.IsDeviceInstalled = isInstalled;
                                            communication.InformationsExpectedCommunications.IsOrphanStatus = null;
                                            communication.InformationsExpectedCommunications.IsValveOpened = null;

                                            expectedCommunications.Add(communication);
                                        }
                                    }
                                    break;
                                default:
                                    break;
                            }

                            try
                            {
                                _repoRaw.CreateExpectedDailyDeviceCommunications(expectedCommunications);
                            }
                            catch (Exception ex)
                            {
                                if (UnitOfWork.Context.Data.IsUniqueConstraintViolatedException(ex))
                                {
                                    _repoRaw.DeleteExpectedDailyDeviceCommunicationsGreaterOrEqualThanDay(item.Id, processFrom);
                                    _repoRaw.CreateExpectedDailyDeviceCommunications(expectedCommunications);
                                }
                                else
                                {
                                    throw;
                                }
                            }

                            _repoWarehouse.UnmarkAndUpdateCalculatedExpectedDailyDeviceCommunications(item.Id, processTo);
                        }

                    }

                    return Task.FromResult(markedData?.MarkedCount ?? 0);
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

        public void UnmarkExpectedDailyDeviceCommunicationsForCleanup()
        {
            var cleanupTag = GetCleanupNumericProcessingMarker();

            try
            {
                _repoWarehouse.UnmarkForCleanup(cleanupTag);
                UnitOfWork.Logger.WriteDebug($"Expected daily device communications calculation: Removed markers older than \"{cleanupTag}\"");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Expected daily device communications calculation: Failed cleanup markers older than \"{cleanupTag}\": {ex.Message} ");
                throw;
            }
        }
    }
}