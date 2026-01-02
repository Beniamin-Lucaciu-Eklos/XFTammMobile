using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.Data.Model;
using TammMobile.Core.Devices.Models;
using TammMobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using TUFramework.TerranovaORM;

namespace TammMobile.Core.Data
{
    public interface IDeviceEventsRawDataRepository : ITMRepository<ITMUnitOfWork>
    {
        Task<IEnumerable<DbDeviceEventRawData>> SearchAsync
        (
            TrnLongFilter id,
            TrnStringFilter operatorId,
            TrnStringFilter serialNumber,
            TrnEnumFilter<DeviceModelKind> modelKind,
            TrnEnumFilter<MdmDeviceEventQueue> eventQueue,
            TrnDateTimeFilter searchTimestamp,
            TrnDateTimeFilter timestamp,
            TrnStringFilter processingSessionId,
            TrnDateTimeFilter processingDate,
            TrnDateTimeFilter sentDate,
            int? maxItems,
            CancellationToken cancellationToken
        );

        Task<IEnumerable<DbDataArchiveGroupedByModelAndSerialNumberItem>> SearchForDataArchiveGroupedByModelAndSerialNumberAsync(string operatorId, CancellationToken cancellationToken);

        Task<IEnumerable<DbDataArchiveGroupedByModelAndSerialNumberAndKindItem>> SearchForDataArchiveGroupedByModelAndSerialNumberAndKindAsync(string operatorId, DeviceModelKind modelKind, string serialNumber, CancellationToken cancellationToken);

        Task<int> GetCountAsync(TrnStringFilter operatorId, bool? toSend, CancellationToken cancellationToken);

        Task<IEnumerable<DbDeviceEventRawData>> MarkToSendAsync
        (
            string operatorId,
            string processingSessionId,
            DateTime markTimestamp,
            int? maxItems,
            CancellationToken cancellationToken
        );

        Task<int> CreateAsync(List<DbDeviceEventRawData> items, CancellationToken cancellationToken);

        Task DeleteAsync(string operatorId, DeviceModelKind deviceModelKind, string serialNumber, MdmDeviceEventQueue? eventQueue, CancellationToken cancellationToken);

        Task<int> UpdateSentItemsAsync(List<DbDeviceEventRawData> items, DateTime sentDate, CancellationToken cancellationToken);
    }

    [TrnDIRegisterService(typeof(IDeviceEventsRawDataRepository), Lifetime = ServiceLifetime.Transient)]
    public class DeviceEventsRawDataRepository : TMRepository<ITMUnitOfWork>, IDeviceEventsRawDataRepository
    {
        public async Task<IEnumerable<DbDeviceEventRawData>> SearchAsync
        (
            TrnLongFilter id,
            TrnStringFilter operatorId,
            TrnStringFilter serialNumber,
            TrnEnumFilter<DeviceModelKind> modelKind,
            TrnEnumFilter<MdmDeviceEventQueue> eventQueue,
            TrnDateTimeFilter searchTimestamp,
            TrnDateTimeFilter timestamp,
            TrnStringFilter processingSessionId,
            TrnDateTimeFilter processingDate,
            TrnDateTimeFilter sentDate,
            int? maxItems,
            CancellationToken cancellationToken
        )
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"select * from DeviceEventsRawData where 1=1");

                qb.AddFilterClause(id, "Id");
                qb.AddFilterClause(operatorId, "OperatorId");
                qb.AddFilterClause(serialNumber, "SerialNumber");
                qb.AddFilterClause(modelKind, "ModelKind");
                qb.AddFilterClause(eventQueue, "EventQueue");
                qb.AddFilterClause(searchTimestamp, StringDateMode.yyyyMMddHHmmss, "SearchTimestamp");
                qb.AddFilterClause(timestamp, StringDateMode.yyyyMMddHHmmss, "Timestamp");
                qb.AddFilterClause(processingSessionId, "ProcessingSessionId");
                qb.AddFilterClause(processingDate, StringDateMode.yyyyMMddHHmmssfff, "ProcessingDate");
                qb.AddFilterClause(sentDate, StringDateMode.yyyyMMddHHmmss, "SentDate");

                if (maxItems is not null)
                {
                    qb.AddLine(" LIMIT @maxItems");
                    qb.AddParam("maxItems", maxItems.Value);
                }

                var items = await qb.QueryAsync<DbDeviceEventRawData>(cancellationToken).ConfigureAwait(false);
                DeviceEventsRawDataRepositoryMappingHelper.FillDeviceEvents(items);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbDeviceEventRawData>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public async Task<IEnumerable<DbDataArchiveGroupedByModelAndSerialNumberItem>> SearchForDataArchiveGroupedByModelAndSerialNumberAsync(string operatorId, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"select ModelKind, SerialNumber, Count(*) as Count,
                            (SUM(CASE WHEN SentDate IS NULL THEN 0 ELSE 1 END)) as SentItemsCount from DeviceEventsRawData where 1=1");

                qb.AddFilterClause(new TrnStringFilter(operatorId), "OperatorId");

                qb.Append(@" group by ModelKind, SerialNumber");

                var items = await qb.QueryAsync<DbDataArchiveGroupedByModelAndSerialNumberItem>(cancellationToken).ConfigureAwait(false);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbDeviceEventRawData>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public async Task<IEnumerable<DbDataArchiveGroupedByModelAndSerialNumberAndKindItem>> SearchForDataArchiveGroupedByModelAndSerialNumberAndKindAsync(string operatorId, DeviceModelKind modelKind, string serialNumber, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"select ModelKind, SerialNumber, EventQueue, Count(*) as Count,
                    (SUM(CASE WHEN SentDate IS NULL THEN 0 ELSE 1 END)) as SentItemsCount,
                    MAX(SearchTimestamp) as LastSearchTimestamp 
                    from DeviceEventsRawData where 1=1");

                qb.AddFilterClause(new TrnStringFilter(operatorId), "OperatorId");
                qb.AddFilterClause(new TrnEnumFilter<DeviceModelKind>(modelKind), "ModelKind");
                qb.AddFilterClause(new TrnStringFilter(serialNumber), "SerialNumber");

                qb.Append(@" group by ModelKind, SerialNumber, EventQueue");

                var items = await qb.QueryAsync<DbDataArchiveGroupedByModelAndSerialNumberAndKindItem>(cancellationToken).ConfigureAwait(false);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbDataArchiveGroupedByModelAndSerialNumberAndKindItem>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public async Task<int> GetCountAsync(TrnStringFilter operatorId, bool? toSend, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"select Count(*) from DeviceEventsRawData where 1=1");

                qb.AddFilterClause(operatorId, "OperatorId");
                if (toSend.HasValue)
                {
                    string sqlOperator = toSend.Value ? "IS NULL" : "IS NOT NULL";
                    qb.Append($" and SentDate {sqlOperator}");
                }

                var count = await qb.QuerySingleAsync<int>(cancellationToken).ConfigureAwait(false);

                return count;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbDeviceEventRawData>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public async Task<IEnumerable<DbDeviceEventRawData>> MarkToSendAsync
        (
            string operatorId,
            string processingSessionId,
            DateTime markTimestamp,
            int? maxItems,
            CancellationToken cancellationToken
        )
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                var operatorIdFilter = new TrnStringFilter(operatorId);

                string markTimestampText = markTimestamp.PackDateTimeyyyyMMddHHmmssfff();

                var processingSessionIdFilter = new TrnStringFilter(processingSessionId) { Mode = TrnFilterMode.NotEqual };

                var processingDateFilter = new TrnDateTimeFilter(markTimestamp, StringDateMode.yyyyMMddHHmmssfff)
                {
                    Mode = TrnFilterMode.NotEqual
                };

                qb.Append($@"update DeviceEventsRawData 
                    set ProcessingSessionId=@pset1, ProcessingDate=@pset2
                    where Id in (select Id from DeviceEventsRawData where SentDate is null");

                qb.AddParam("pset1", processingSessionId);
                qb.AddParam("pset2", markTimestampText);

                qb.AddFilterClause(operatorIdFilter, "OperatorId");

                var sqlOperator = processingSessionIdFilter.Mode.ToSqlOperator();
                qb.Append($" and (ProcessingSessionId is null or ProcessingSessionId {sqlOperator} @psid)");
                qb.AddParam("psid", processingSessionIdFilter.Value);

                if (maxItems is not null)
                {
                    qb.Append(" LIMIT @maxItems");
                    qb.AddParam("maxItems", maxItems.Value);
                }

                qb.Append(")");

                var affectedRowsCount = await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);
                if (affectedRowsCount > 0)
                {
                    processingSessionIdFilter = new TrnStringFilter(processingSessionId) { Mode = TrnFilterMode.Equal };

                    processingDateFilter = new TrnDateTimeFilter(markTimestamp, StringDateMode.yyyyMMddHHmmssfff)
                    {
                        Mode = TrnFilterMode.Equal
                    };

                    var items = await SearchAsync
                    (
                        null, operatorIdFilter, null, null, null, null, null, processingSessionIdFilter, processingDateFilter, null, null, cancellationToken
                    ).ConfigureAwait(false);

                    DeviceEventsRawDataRepositoryMappingHelper.FillDeviceEvents(items);

                    return items;
                }

                return new List<DbDeviceEventRawData>();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbDeviceEventRawData>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public async Task<int> CreateAsync(List<DbDeviceEventRawData> items, CancellationToken cancellationToken)
        {
            await UnitOfWork.TransactionalAsync(async inTransaction =>
            {
                foreach (var item in items)
                {
                    await CreateAsync(item, cancellationToken).ConfigureAwait(false);
                }
            }).ConfigureAwait(false);

            return items.Count;
        }

        private async Task<DbDeviceEventRawData> CreateAsync(DbDeviceEventRawData item, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"insert into DeviceEventsRawData (OperatorId,SerialNumber,SupplyPointCode,ModelKind,EventQueue,SearchTimestamp,Timestamp,Content)");
                qb.Append("values");
                qb.Append("(@OperatorId,@SerialNumber,@SupplyPointCode,@ModelKind,@EventQueue,@SearchTimestamp,@Timestamp,@Content) ");

                qb.AddParam("OperatorId", item.OperatorId);
                qb.AddParam("SerialNumber", item.SerialNumber);
                qb.AddParam("SupplyPointCode", item.SupplyPointCode);
                qb.AddParam("ModelKind", item.ModelKind.GetDbValue());
                qb.AddParam("EventQueue", item.EventQueue.GetDbValue());
                qb.AddParam("SearchTimestamp", item.SearchTimestamp.PackDateTimeyyyyMMddHHmmss());
                qb.AddParam("Timestamp", item.Timestamp.PackDateTimeyyyyMMddHHmmss());

                string deviceEventAsJson = DeviceEventsRawDataRepositoryMappingHelper.TryGetDeviceEventAsJson(item.DeviceEvent);
                qb.AddParam("Content", deviceEventAsJson);

                var affectedRowsCount = await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);
                if (affectedRowsCount != 1)
                    throw new TrnDataOperationException("Unable to create a DbDeviceEventsRawData", null, TrnDataOperation.Insert, null, null, null);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb, item);
                throw;
            }
        }

        private async Task<DbDeviceEventRawData> UpdateAsync(DbDeviceEventRawData item, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"update DeviceEventsRawData set ");
                qb.Append(@"OperatorId = @OperatorId,
                           SerialNumber = @SerialNumber,
                           SupplyPointCode = @SupplyPointCode,
                           ModelKind = @ModelKind,
                           EventQueue = @EventQueue,
                           SearchTimestamp = @SearchTimestamp,
                           Timestamp = @Timestamp,
                           Content = @Content,
                           ProcessingSessionId = @ProcessingSessionId,
                           ProcessingDate = @ProcessingDate,
                           SentDate = @SentDate ");
                qb.Append("where Id = @Id");

                qb.AddParam("Id", item.Id);
                qb.AddParam("OperatorId", item.OperatorId);
                qb.AddParam("SerialNumber", item.SerialNumber);
                qb.AddParam("SupplyPointCode", item.SupplyPointCode);
                qb.AddParam("ModelKind", item.ModelKind.GetDbValue());
                qb.AddParam("EventQueue", item.EventQueue.GetDbValue());
                qb.AddParam("SearchTimestamp", item.SearchTimestamp.PackDateTimeyyyyMMddHHmmss());
                qb.AddParam("Timestamp", item.Timestamp.PackDateTimeyyyyMMddHHmmss());

                string deviceEventAsJson = DeviceEventsRawDataRepositoryMappingHelper.TryGetDeviceEventAsJson(item.DeviceEvent);
                qb.AddParam("Content", deviceEventAsJson);
                qb.AddParam("ProcessingSessionId", item.ProcessingSessionId);
                qb.AddParam("ProcessingDate", item.ProcessingDate.TryPackDateTimeyyyyMMddHHmmssfff());
                qb.AddParam("SentDate", item.SentDate.TryPackDateTimeyyyyMMddHHmmss());

                var affectedRowsCount = await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                return affectedRowsCount == 1 ? item : null;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbDeviceEventRawData>(ex, TrnDataOperation.Update, qb);
                return null;
            }
        }

        public Task DeleteAsync(string operatorId, DeviceModelKind deviceModelKind, string serialNumber, MdmDeviceEventQueue? eventQueue, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                TrnValidation.Against.InvalidKey(operatorId, () => UnitOfWork.Resources, p => p.Add(nameof(operatorId)));
                TrnValidation.Against.InvalidKey(deviceModelKind, () => UnitOfWork.Resources, p => p.Add(nameof(deviceModelKind)));
                TrnValidation.Against.InvalidKey(serialNumber, () => UnitOfWork.Resources, p => p.Add(nameof(serialNumber)));

                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append("delete from DeviceEventsRawData where OperatorId=@OperatorId and ModelKind = @ModelKind and SerialNumber = @SerialNumber");
                qb.AddParam("OperatorId", operatorId);
                qb.AddParam("ModelKind", deviceModelKind.GetDbValue());
                qb.AddParam("SerialNumber", serialNumber);

                if (eventQueue is not null)
                {
                    qb.Append(" and EventQueue=@EventQueue");
                    qb.AddParam("EventQueue", eventQueue.Value.GetDbValue());
                }

                return qb.ExecuteAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbDeviceEventRawData>(ex, TrnDataOperation.Delete, qb);
                throw;
            }
        }

        public async Task<int> UpdateSentItemsAsync(List<DbDeviceEventRawData> items, DateTime sentDate, CancellationToken cancellationToken)
        {
            try
            {
                int affectedRowsCount = 0;

                await UnitOfWork.TransactionalAsync(async inTransaction =>
                {
                    foreach (var item in items)
                    {
                        affectedRowsCount += await UpdateSentItemAsync(item.Id, sentDate, cancellationToken).ConfigureAwait(false);
                    }
                }).ConfigureAwait(false);

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private async Task<int> UpdateSentItemAsync(long id, DateTime sentDate, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"update DeviceEventsRawData set ");
                qb.Append(@"SentDate = @SentDate ");
                qb.Append("where Id = @Id");

                qb.AddParam("Id", id);
                qb.AddParam("SentDate", sentDate.PackDateTimeyyyyMMddHHmmss());

                var affectedRowsCount = await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbDeviceEventRawData>(ex, TrnDataOperation.Update, qb);
                return 0;
            }
        }
    }
}
