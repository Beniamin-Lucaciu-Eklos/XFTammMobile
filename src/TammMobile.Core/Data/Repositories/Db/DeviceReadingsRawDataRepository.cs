using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.Data.Model;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Models;
using TammMobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using TUFramework.TerranovaORM;

namespace TammMobile.Core.Data
{
    public interface IDeviceReadingsRawDataRepository : ITMRepository<ITMUnitOfWork>
    {
        Task<IEnumerable<DbDeviceReadingRawData>> SearchAsync
        (
            TrnLongFilter id,
            TrnStringFilter operatorId,
            TrnStringFilter serialNumber,
            TrnEnumFilter<DeviceModelKind> modelKind,
            TrnEnumFilter<DeviceMeasureKind> measureKind,
            TrnEnumFilter<DeviceMeasureRepresentation> measureRepresentation,
            TrnEnumFilter<DeviceMeasureSamplingKind> measureSamplingKind,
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

        Task<IEnumerable<DbDeviceReadingRawData>> MarkToSendAsync
        (
            string operatorId,
            string processingSessionId,
            DateTime markTimestamp,
            int? maxItems,
            CancellationToken cancellationToken
        );

        Task<int> CreateAsync(List<DbDeviceReadingRawData> items, CancellationToken cancellationToken);

        Task DeleteAsync(string operatorId, DeviceModelKind deviceModelKind, string serialNumber, DeviceMeasureKind? measureKind, CancellationToken cancellationToken);

        Task<int> UpdateSentItemsAsync(List<DbDeviceReadingRawData> items, DateTime sentDate, CancellationToken cancellationToken);
    }

    [TrnDIRegisterService(typeof(IDeviceReadingsRawDataRepository), Lifetime = ServiceLifetime.Transient)]
    public class DeviceReadingsRawDataRepository : TMRepository<ITMUnitOfWork>, IDeviceReadingsRawDataRepository
    {
        public async Task<IEnumerable<DbDeviceReadingRawData>> SearchAsync
        (
            TrnLongFilter id,
            TrnStringFilter operatorId,
            TrnStringFilter serialNumber,
            TrnEnumFilter<DeviceModelKind> modelKind,
            TrnEnumFilter<DeviceMeasureKind> measureKind,
            TrnEnumFilter<DeviceMeasureRepresentation> measureRepresentation,
            TrnEnumFilter<DeviceMeasureSamplingKind> measureSamplingKind,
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

                qb.Append(@"select * from DeviceReadingsRawData where 1=1");

                qb.AddFilterClause(id, "Id");
                qb.AddFilterClause(operatorId, "OperatorId");
                qb.AddFilterClause(serialNumber, "SerialNumber");
                qb.AddFilterClause(modelKind, "ModelKind");
                qb.AddFilterClause(measureKind, "MeasureKind");
                qb.AddFilterClause(measureRepresentation, "Representation");
                qb.AddFilterClause(measureSamplingKind, "SamplingKind");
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

                var items = await qb.QueryAsync<DbDeviceReadingRawData>(cancellationToken).ConfigureAwait(false);
                DeviceReadingsRawDataRepositoryMappingHelper.FillMeasureSamples(items);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbDeviceReadingRawData>(ex, TrnDataOperation.Select, qb);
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
                            (SUM(CASE WHEN SentDate IS NULL THEN 0 ELSE 1 END)) as SentItemsCount from DeviceReadingsRawData where 1=1");

                qb.AddFilterClause(new TrnStringFilter(operatorId), "OperatorId");

                qb.Append(@" group by ModelKind, SerialNumber");

                var items = await qb.QueryAsync<DbDataArchiveGroupedByModelAndSerialNumberItem>(cancellationToken).ConfigureAwait(false);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbDataArchiveGroupedByModelAndSerialNumberItem>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public async Task<IEnumerable<DbDataArchiveGroupedByModelAndSerialNumberAndKindItem>> SearchForDataArchiveGroupedByModelAndSerialNumberAndKindAsync(string operatorId, DeviceModelKind modelKind, string serialNumber, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"select ModelKind, SerialNumber, MeasureKind, Representation as MeasureRepresentation, Count(*) as Count,
                            (SUM(CASE WHEN SentDate IS NULL THEN 0 ELSE 1 END)) as SentItemsCount,
                            MAX(SearchTimestamp) as LastSearchTimestamp 
                            from DeviceReadingsRawData where 1=1");

                qb.AddFilterClause(new TrnStringFilter(operatorId), "OperatorId");
                qb.AddFilterClause(new TrnEnumFilter<DeviceModelKind>(modelKind), "ModelKind");
                qb.AddFilterClause(new TrnStringFilter(serialNumber), "SerialNumber");

                qb.Append(@" group by ModelKind, SerialNumber, MeasureKind, Representation");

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

                qb.Append(@"select Count(*) from DeviceReadingsRawData where 1=1");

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
                UnitOfWork.Logger.WriteDbError<DbDeviceReadingRawData>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public async Task<IEnumerable<DbDeviceReadingRawData>> MarkToSendAsync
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

                qb.Append($@"update DeviceReadingsRawData 
                        set ProcessingSessionId=@pset1, ProcessingDate=@pset2
                        where Id in (select Id from DeviceReadingsRawData where SentDate is null");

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
                        null, operatorIdFilter, null, null, null, null, null, null, null, processingSessionIdFilter, processingDateFilter, null, null, cancellationToken
                    ).ConfigureAwait(false);

                    DeviceReadingsRawDataRepositoryMappingHelper.FillMeasureSamples(items);

                    return items;
                }

                return new List<DbDeviceReadingRawData>();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbDeviceReadingRawData>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public async Task<int> CreateAsync(List<DbDeviceReadingRawData> items, CancellationToken cancellationToken)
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

        private async Task<DbDeviceReadingRawData> CreateAsync(DbDeviceReadingRawData item, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"insert into DeviceReadingsRawData (OperatorId, SerialNumber, SupplyPointCode, ModelKind, MeasureKind, SamplingKind, Representation, UnitOfMeasure, SearchTimestamp,
                                                               Timestamp, Content) ");
                qb.Append("values");
                qb.Append("(@OperatorId,@SerialNumber,@SupplyPointCode, @ModelKind,@MeasureKind,@SamplingKind,@Representation,@UnitOfMeasure,@SearchTimestamp,@Timestamp,@Content) ");

                qb.AddParam("OperatorId", item.OperatorId);
                qb.AddParam("SerialNumber", item.SerialNumber);
                qb.AddParam("SupplyPointCode", item.SupplyPointCode);
                qb.AddParam("ModelKind", item.ModelKind.GetDbValue());
                qb.AddParam("MeasureKind", item.MeasureKind.GetDbValue());
                qb.AddParam("SamplingKind", item.SamplingKind.GetDbValue());
                qb.AddParam("Representation", item.Representation.GetDbValue());
                qb.AddParam("UnitOfMeasure", item.UnitOfMeasure.GetDbValue());
                qb.AddParam("SearchTimestamp", item.SearchTimestamp.PackDateTimeyyyyMMddHHmmss());
                qb.AddParam("Timestamp", item.Timestamp.PackDateTimeyyyyMMddHHmmss());

                string content = DbMappingHelper.TryGetDeviceMeasureSamplesAsJson(item.MeasureSamples);
                qb.AddParam("Content", content);

                var affectedRowsCount = await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);
                if (affectedRowsCount != 1)
                    throw new TrnDataOperationException("Unable to create a DbDeviceReadingsRawData", null, TrnDataOperation.Insert, null, null, null);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb, item);
                throw;
            }
        }

        private async Task<DbDeviceReadingRawData> UpdateAsync(DbDeviceReadingRawData item, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"update DeviceReadingsRawData set ");
                qb.Append(@"OperatorId = @OperatorId,
                           SerialNumber = @SerialNumber,
                           SupplyPointCode = @SupplyPointCode,
                           ModelKind = @ModelKind,
                           MeasureKind = @MeasureKind,
                           SamplingKind = @SamplingKind,
                           Representation = @Representation,
                           UnitOfMeasure = @UnitOfMeasure,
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
                qb.AddParam("MeasureKind", item.MeasureKind.GetDbValue());
                qb.AddParam("SamplingKind", item.SamplingKind.GetDbValue());
                qb.AddParam("Representation", item.Representation.GetDbValue());
                qb.AddParam("UnitOfMeasure", item.UnitOfMeasure.GetDbValue());
                qb.AddParam("SearchTimestamp", item.SearchTimestamp.PackDateTimeyyyyMMddHHmmss());
                qb.AddParam("Timestamp", item.Timestamp.PackDateTimeyyyyMMddHHmmss());

                string content = DbMappingHelper.TryGetDeviceMeasureSamplesAsJson(item.MeasureSamples);
                qb.AddParam("Content", content);
                qb.AddParam("ProcessingSessionId", item.ProcessingSessionId);
                qb.AddParam("ProcessingDate", item.ProcessingDate.TryPackDateTimeyyyyMMddHHmmssfff());
                qb.AddParam("SentDate", item.SentDate.TryPackDateTimeyyyyMMddHHmmss());

                var affectedRowsCount = await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                return affectedRowsCount == 1 ? item : null;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbDeviceReadingRawData>(ex, TrnDataOperation.Update, qb);
                return null;
            }
        }

        public Task DeleteAsync(string operatorId, DeviceModelKind deviceModelKind, string serialNumber, DeviceMeasureKind? measureKind, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                TrnValidation.Against.InvalidKey(operatorId, () => UnitOfWork.Resources, p => p.Add(nameof(operatorId)));
                TrnValidation.Against.InvalidKey(deviceModelKind, () => UnitOfWork.Resources, p => p.Add(nameof(deviceModelKind)));
                TrnValidation.Against.InvalidKey(serialNumber, () => UnitOfWork.Resources, p => p.Add(nameof(serialNumber)));

                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append("delete from DeviceReadingsRawData where OperatorId=@OperatorId and ModelKind = @ModelKind and SerialNumber = @SerialNumber");
                qb.AddParam("OperatorId", operatorId);
                qb.AddParam("ModelKind", deviceModelKind.GetDbValue());
                qb.AddParam("SerialNumber", serialNumber);

                if (measureKind is not null)
                {
                    qb.Append(" and MeasureKind=@MeasureKind");
                    qb.AddParam("MeasureKind", measureKind.Value.GetDbValue());
                }

                return qb.ExecuteAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbDeviceReadingRawData>(ex, TrnDataOperation.Delete, qb);
                throw;
            }
        }

        public async Task<int> UpdateSentItemsAsync(List<DbDeviceReadingRawData> items, DateTime sentDate, CancellationToken cancellationToken)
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

                qb.Append(@"update DeviceReadingsRawData set ");
                qb.Append(@"SentDate = @SentDate ");
                qb.Append("where Id = @Id");

                qb.AddParam("Id", id);
                qb.AddParam("SentDate", sentDate.PackDateTimeyyyyMMddHHmmss());

                var affectedRowsCount = await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbDeviceReadingRawData>(ex, TrnDataOperation.Update, qb);
                return 0;
            }
        }
    }
}
