using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.Data;
using TammMobile.Core.Devices;
using TammMobile.Core.Diagnostics;
using TammMobile.Core.Services.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Web;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;

namespace TammMobile.Core.Services.Web
{
    //TMBL App Synchronize Data Archive
    public class SynchronizeDataArchiveWithMdmServiceTask : TrnTask
    {
        private readonly IDeviceUnitOfWork _uow;

        public SynchronizeDataArchiveWithMdmServiceTask(IDeviceUnitOfWork uow)
            : base("General_Synchronization".GetClientResource(), uow.Logger)
        {
            _uow = uow;
        }

        private async Task<TrnTaskOutcome<bool>> PerformOperation<T>(string title, int progressPercentage,
                                                                        Func<IMdmWebApiRepository, CancellationToken, Task<TrnHttpClientOutcome<T>>> query,
                                                                        Func<T, Task> save, ITrnActivity activity)
        {
            try
            {
                title = title.GetClientResource();

                ThrowIfCanceled();

                if (!CanPerform(title, progressPercentage))
                    throw new TaskCanceledException();

                TrnTaskOutcome<bool> taskOutcome;

                var queryOutcome = await _uow.MdmWebApiService.PerformWebApiCallOrLogout((repoWebApi, ct) => query(repoWebApi, ct), CancellationToken)
                        .ConfigureAwait(false);
                if (queryOutcome.IsSuccess)
                {
                    await save(queryOutcome.Outcome.Data).ConfigureAwait(false);
                    taskOutcome = new TrnTaskOutcome<bool>(true);
                }
                else
                {
                    if (queryOutcome.HasResponse)
                    {
                        switch (queryOutcome.Response.StatusCode)
                        {
                            case System.Net.HttpStatusCode.NotFound:
                                taskOutcome = new TrnTaskOutcome<bool>(new TrnHttpClientException("Resource was not found"));
                                break;
                            default:
                                taskOutcome = new TrnTaskOutcome<bool>(queryOutcome.ErrorOutcome.ToHttpClientException());
                                break;
                        }
                    }
                    else
                        taskOutcome = new TrnTaskOutcome<bool>(queryOutcome.ErrorOutcome.ToHttpClientException());
                }

                activity.Trace(TMLogDetail.Step, taskOutcome, title);

                return taskOutcome;
            }
            catch (OperationCanceledException ex)
            {
                return new TrnTaskOutcome<bool>(ex);
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
            }
        }

        protected override async Task<TrnTaskOutcome<bool>> DoWorkAsync()
        {
            TrnTaskOutcome<bool> result;

            using var trace = _uow.Logger.Tracing(TMLogTag.SynchronizationDataArchiveWithServer);

            try
            {
                using (_uow.HoldConnection())
                {
                    var operatorId = _uow.Context.User.OperatorId;
                    var dbService = _uow.DbService;

                    string processingSessionId = Guid.NewGuid().ToString("N");

                    using var traceQuarterHour = _uow.Logger.Tracing(TMLogTag.SynchronizationDataArchiveWithServer);

                    var outcome = await SynchronizeQuarterHourlyTracesAsync(CancellationToken).ConfigureAwait(false);

                    if (!outcome.IsSuccess && outcome.Exception != null)
                        throw outcome.Exception;

                    outcome = await SynchronizeHourlyTracesAsync(CancellationToken).ConfigureAwait(false);

                    if (!outcome.IsSuccess && outcome.Exception != null)
                        throw outcome.Exception;

                    outcome = await SynchronizeEventsAsync(CancellationToken).ConfigureAwait(false);

                    if (!outcome.IsSuccess && outcome.Exception != null)
                        throw outcome.Exception;

                    outcome = await SynchronizeReadingsAsync(CancellationToken).ConfigureAwait(false);

                    if (!outcome.IsSuccess && outcome.Exception != null)
                        throw outcome.Exception;
                }

                result = new TrnTaskOutcome<bool>(true);
            }
            catch (Exception ex)
            {
                _uow.Logger.WriteError(ex);
                result = new TrnTaskOutcome<bool>(ex);
            }

            return result;
        }

        private async Task<TrnTaskOutcome<bool>> SynchronizeQuarterHourlyTracesAsync(CancellationToken cancellationToken)
        {
            var operatorId = _uow.Context.User.OperatorId;
            var dbService = _uow.DbService;

            string processingSessionId = Guid.NewGuid().ToString("N");

            using var activityQuarterHourly = _uow.Logger.Tracing("Synchronizing Quarter Hourly Traces");

            var maxItemsPerRequest = 50;
            TrnDateTimeFilter filterByNullSentDate = new TrnDateTimeFilter(null) { Mode = TrnFilterMode.Null };

            while (true)
            {
                var processingDate = DateTime.Now;

                try
                {
                    var quarterHourlyTraces = await dbService.MarkDeviceTracesRawDataToSendAsync
                    (
                        DeviceMeasureSamplingKind.QuarterHourly, operatorId, processingSessionId, processingDate, maxItemsPerRequest, cancellationToken
                    )
                    .ConfigureAwait(false);

                    _uow.Logger.WriteInfo($"Marked {quarterHourlyTraces.Count()} Quarter Hourly Traces with Processing date {processingDate.PackDateTimeyyyyMMddHHmmssfff()} and Session id {processingSessionId}");

                    if (quarterHourlyTraces.Count() > 0)
                    {
                        List<QuarterHourLoadProfileRawDataV1> itemsToSend = quarterHourlyTraces.Select
                        (
                            x => MdmWebApiMappingHelper.MapToQuarterHour(x)
                        )
                        .ToList();

                        try
                        {
                            var result = await PerformOperation("DataArchiveSynchronizingDeviceTracesOnTheServerInProgress", 30,
                                                            (repowebApi, ct) => repowebApi.SendDeviceQuarterHourTracesAsync(itemsToSend, ct),
                                                            async outcomeData =>
                                                            {
                                                                var acceptedSentItems = new List<DbDeviceTraceRawData>();

                                                                foreach (var item in outcomeData)
                                                                {
                                                                    if (item.Status == TrnDataOutcomeStatus.Success)
                                                                    {
                                                                        var acceptedItem = quarterHourlyTraces.FirstOrDefault(x => $"{x.Id}" == item.DataItem.ExternalId);
                                                                        if (acceptedItem != null)
                                                                            acceptedSentItems.Add(acceptedItem);
                                                                    }
                                                                }

                                                                _uow.Logger.WriteInfo($"Accepted {acceptedSentItems.Count()} Quarter Hourly Traces from MDM");

                                                                int updatedItems = await dbService.UpdateSentDeviceTracesAsync(acceptedSentItems, DateTime.Now, cancellationToken).ConfigureAwait(false);

                                                                _uow.Logger.WriteInfo($"Updated {updatedItems} sent Quarter Hourly Traces in Database");
                                                            },
                                                            activityQuarterHourly
                                                            )
                                                            .ConfigureAwait(false);
                            return result;
                        }
                        catch (Exception ex)
                        {
                            _uow.Logger.WriteError(ex);
                            return new TrnTaskOutcome<bool>(ex);
                        }
                    }
                    else
                        return new TrnTaskOutcome<bool>();
                }
                catch (Exception ex)
                {
                    _uow.Logger.WriteError(ex);
                    return new TrnTaskOutcome<bool>(ex);
                }
            }
        }

        private async Task<TrnTaskOutcome<bool>> SynchronizeHourlyTracesAsync(CancellationToken cancellationToken)
        {
            var companyId = _uow.Context.User.CompanyId;
            var operatorId = _uow.Context.User.OperatorId;
            var dbService = _uow.DbService;

            string processingSessionId = Guid.NewGuid().ToString("N");

            using var activityHourlyTraces = _uow.Logger.Tracing("Synchronizing Hourly Traces");

            var maxItemsPerRequest = 100;
            TrnDateTimeFilter filterByNullSentDate = new TrnDateTimeFilter(null) { Mode = TrnFilterMode.Null };

            while (true)
            {
                var processingDate = DateTime.Now;

                try
                {
                    var hourlyTraces = await dbService.MarkDeviceTracesRawDataToSendAsync
                    (
                        DeviceMeasureSamplingKind.Hourly, operatorId, processingSessionId, processingDate, maxItemsPerRequest, cancellationToken
                    )
                    .ConfigureAwait(false);

                    _uow.Logger.WriteInfo($"Marked {hourlyTraces.Count()} Hourly Traces with Processing date {processingDate.PackDateTimeyyyyMMddHHmmssfff()} and Session id {processingSessionId}");

                    if (hourlyTraces.Count() > 0)
                    {
                        List<TammMobileHourlyLoadProfileRawDataV1> itemsToSend = hourlyTraces.Select
                        (
                            x => MdmWebApiMappingHelper.MapToTammMobileHourly(x, companyId)
                        )
                        .ToList();

                        try
                        {
                            var result = await PerformOperation("DataArchiveSynchronizingDeviceTracesOnTheServerInProgress", 30,
                                                            (repowebApi, ct) => repowebApi.SendDeviceHourlyTracesAsync(itemsToSend, ct),
                                                            async outcomeData =>
                                                            {
                                                                var acceptedSentItems = new List<DbDeviceTraceRawData>();

                                                                foreach (var item in outcomeData)
                                                                {
                                                                    if (item.Status == TrnDataOutcomeStatus.Success)
                                                                    {
                                                                        var acceptedItem = hourlyTraces.FirstOrDefault(x => $"{x.Id}" == item.DataItem.ExternalId);
                                                                        if (acceptedItem != null)
                                                                            acceptedSentItems.Add(acceptedItem);
                                                                    }
                                                                }

                                                                _uow.Logger.WriteInfo($"Accepted {acceptedSentItems.Count()} Hourly Traces from MDM");

                                                                int updatedItems = await dbService.UpdateSentDeviceTracesAsync(acceptedSentItems, DateTime.Now, cancellationToken).ConfigureAwait(false);

                                                                _uow.Logger.WriteInfo($"Updated {updatedItems} sent Hourly Traces in Database");
                                                            },
                                                            activityHourlyTraces
                                                            )
                                                            .ConfigureAwait(false);
                            return result;
                        }
                        catch (Exception ex)
                        {
                            _uow.Logger.WriteError(ex);
                            return new TrnTaskOutcome<bool>(ex);
                        }
                    }
                    else
                        return new TrnTaskOutcome<bool>();
                }
                catch (Exception ex)
                {
                    _uow.Logger.WriteError(ex);
                    return new TrnTaskOutcome<bool>(ex);
                }
            }
        }

        private async Task<TrnTaskOutcome<bool>> SynchronizeEventsAsync(CancellationToken cancellationToken)
        {
            var companyId = _uow.Context.User.CompanyId;
            var operatorId = _uow.Context.User.OperatorId;
            var dbService = _uow.DbService;

            string processingSessionId = Guid.NewGuid().ToString("N");

            using var activityEvents = _uow.Logger.Tracing("Synchronizing Events");

            var maxItemsPerRequest = 1000;
            TrnDateTimeFilter filterByNullSentDate = new TrnDateTimeFilter(null) { Mode = TrnFilterMode.Null };

            while (true)
            {
                var processingDate = DateTime.Now;

                try
                {
                    var events = await dbService.MarkDeviceEventsRawDataToSendAsync
                    (
                        operatorId, processingSessionId, processingDate, maxItemsPerRequest, cancellationToken
                    )
                    .ConfigureAwait(false);

                    _uow.Logger.WriteInfo($"Marked {events.Count()} Events with Processing date {processingDate.PackDateTimeyyyyMMddHHmmssfff()} and Session id {processingSessionId}");

                    if (events.Count() > 0)
                    {
                        List<TammMobileDeviceEventRawDataV1> itemsToSend = events.Select
                        (
                           x => MdmWebApiMappingHelper.MapToTammMobileDeviceEvent(x, companyId)
                        )
                        .ToList();

                        try
                        {
                            var result = await PerformOperation("DataArchiveSynchronizingDeviceEventsOnTheServerInProgress", 30,
                                                            (repowebApi, ct) => repowebApi.SendDeviceEventsAsync(itemsToSend, ct),
                                                            async outcomeData =>
                                                            {
                                                                var acceptedSentItems = new List<DbDeviceEventRawData>();

                                                                foreach (var item in outcomeData)
                                                                {
                                                                    if (item.Status == TrnDataOutcomeStatus.Success)
                                                                    {
                                                                        var acceptedItem = events.FirstOrDefault(x => $"{x.Id}" == item.DataItem.Id);
                                                                        if (acceptedItem != null)
                                                                            acceptedSentItems.Add(acceptedItem);
                                                                    }
                                                                }

                                                                _uow.Logger.WriteInfo($"Accepted {acceptedSentItems.Count()} Events from MDM");

                                                                int updatedItems = await dbService.UpdateSentDeviceEventsAsync(acceptedSentItems, DateTime.Now, cancellationToken).ConfigureAwait(false);

                                                                _uow.Logger.WriteInfo($"Updated {updatedItems} sent Events in Database");
                                                            },
                                                            activityEvents
                                                            )
                                                            .ConfigureAwait(false);
                            return result;
                        }
                        catch (Exception ex)
                        {
                            _uow.Logger.WriteError(ex);
                            return new TrnTaskOutcome<bool>(ex);
                        }
                    }
                    else
                        return new TrnTaskOutcome<bool>();
                }
                catch (Exception ex)
                {
                    _uow.Logger.WriteError(ex);
                    return new TrnTaskOutcome<bool>(ex);
                }
            }
        }

        private async Task<TrnTaskOutcome<bool>> SynchronizeReadingsAsync(CancellationToken cancellationToken)
        {
            var companyId = _uow.Context.User.CompanyId;
            var operatorId = _uow.Context.User.OperatorId;
            var dbService = _uow.DbService;

            string processingSessionId = Guid.NewGuid().ToString("N");

            using var activityReadings = _uow.Logger.Tracing("Synchronizing Readings");

            var maxItemsPerRequest = 1000;
            TrnDateTimeFilter filterByNullSentDate = new TrnDateTimeFilter(null) { Mode = TrnFilterMode.Null };

            while (true)
            {
                var processingDate = DateTime.Now;

                try
                {
                    var readings = await dbService.MarkDeviceReadingsRawDataToSendAsync
                    (
                        operatorId, processingSessionId, processingDate, maxItemsPerRequest, cancellationToken
                    )
                    .ConfigureAwait(false);

                    _uow.Logger.WriteInfo($"Marked {readings.Count()} Readings with Processing date {processingDate.PackDateTimeyyyyMMddHHmmssfff()} and Session id {processingSessionId}");

                    if (readings.Count() > 0)
                    {
                        List<TammMobileReadingRawDataV1> itemsToSend = readings.Select
                        (
                           x => MdmWebApiMappingHelper.MapToTammMobileReading(x, companyId)
                        )
                        .ToList();

                        try
                        {
                            var result = await PerformOperation("DataArchiveSynchronizingDeviceReadingsOnTheServerInProgress", 30,
                                                            (repowebApi, ct) => repowebApi.SendDeviceReadingsAsync(itemsToSend, ct),
                                                            async outcomeData =>
                                                            {
                                                                var acceptedSentItems = new List<DbDeviceReadingRawData>();

                                                                foreach (var item in outcomeData)
                                                                {
                                                                    if (item.Status == TrnDataOutcomeStatus.Success)
                                                                    {
                                                                        var acceptedItem = readings.FirstOrDefault(x => $"{x.Id}" == item.DataItem.Id);
                                                                        if (acceptedItem != null)
                                                                            acceptedSentItems.Add(acceptedItem);
                                                                    }
                                                                }

                                                                _uow.Logger.WriteInfo($"Accepted {acceptedSentItems.Count()} Readings from MDM");

                                                                int updatedItems = await dbService.UpdateSentDeviceReadingsAsync(acceptedSentItems, DateTime.Now, cancellationToken).ConfigureAwait(false);

                                                                _uow.Logger.WriteInfo($"Updated {updatedItems} sent Readings in Database");
                                                            },
                                                            activityReadings
                                                            )
                                                            .ConfigureAwait(false);
                            return result;
                        }
                        catch (Exception ex)
                        {
                            _uow.Logger.WriteError(ex);
                            return new TrnTaskOutcome<bool>(ex);
                        }
                    }
                    else
                        return new TrnTaskOutcome<bool>();
                }
                catch (Exception ex)
                {
                    _uow.Logger.WriteError(ex);
                    return new TrnTaskOutcome<bool>(ex);
                }
            }
        }
    }
}