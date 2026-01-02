using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.Helpers;
using TammMobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders;
using TUFramework.TerranovaORM;

namespace TammMobile.Core.Data
{
    public interface IWorkForceActivitiesRepository : ITMRepository<ITMUnitOfWork>
    {
        Task<IEnumerable<DbWorkForceActivity>> SearchAsync(string operatorId, bool notSynchronizedOnly, CancellationToken cancellationToken);
        Task<IEnumerable<DbWorkForceActivity>> SearchAsync(string operatorId, string externalId, CancellationToken cancellationToken);
        Task<DbWorkForceActivity> CreateDbWorkForceActivityAsync(DbWorkForceActivity dbWorkForceActivity, CancellationToken cancellationToken);
        Task<IEnumerable<DbWorkForceActivity>> CreateWorkForceOrdersIfNeededAsync(IEnumerable<WorkForceOrderV1> workForceOrderItems, WorkForceActivityOrigin origin, CancellationToken cancellationToken);
        Task<DbWorkForceActivity> UpdateWorkForceActivityAsync(DbWorkForceActivity dbWorkForceActivity, CancellationToken cancellationToken);
    }

    [TrnDIRegisterService(typeof(IWorkForceActivitiesRepository), Lifetime = ServiceLifetime.Transient)]
    public class WorkForceActivitiesRepository : TMRepository<ITMUnitOfWork>, IWorkForceActivitiesRepository
    {
        public Task<IEnumerable<DbWorkForceActivity>> SearchAsync(string operatorId, bool notSynchronizedOnly, CancellationToken cancellationToken)
        {
            return SearchCoreAsync(operatorId, null, notSynchronizedOnly, cancellationToken);
        }

        public Task<IEnumerable<DbWorkForceActivity>> SearchAsync(string operatorId, string externalId, CancellationToken cancellationToken)
        {
            return SearchCoreAsync(operatorId, externalId, false, cancellationToken);
        }

        private async Task<IEnumerable<DbWorkForceActivity>> SearchCoreAsync(string operatorId, string externalId, bool notSynchronizedOnly, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"select * from WorkForceActivities where OperatorId=@OperatorId");
                qb.AddFilterClause(new TrnStringFilter(externalId), "ExternalId");
                qb.AddParam("OperatorId", operatorId);

                if (notSynchronizedOnly)
                    qb.AddLine("AND SentDate IS NULL");

                var dbItems = await qb.QueryAsync<DbWorkForceActivity>(cancellationToken).ConfigureAwait(false);
                dbItems.Each(a =>
                {
                    a.WorkOrderDescription = WorkOrderHelper.GetWorkOrderDescription(a.WorkOrder, a.WorkOrder.ActivityCodes?.FirstOrDefault());
                });

                return dbItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbWorkForceActivity>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        private async Task<DbWorkForceActivity> CreateDbWorkForceActivityIfNotExistsAsync(DbWorkForceActivity dbWorkForceActivity, CancellationToken cancellationToken)
        {
            try
            {
                var savedActivity = await CreateDbWorkForceActivityAsync(dbWorkForceActivity, cancellationToken).ConfigureAwait(false);
                return savedActivity;
            }
            catch (Exception ex)
            {
                if (!UnitOfWork.Context.Data.IsUniqueConstraintViolatedException(ex))
                    throw;

                return dbWorkForceActivity;
            }
        }

        public async Task<DbWorkForceActivity> CreateDbWorkForceActivityAsync(DbWorkForceActivity dbWorkForceActivity, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"insert into WorkForceActivities (Id, ExternalId, Code, Origin, SupplyPointCode, DeviceSerialNumber, OperatorId, CreationDate, WorkOrderData, OutcomeData, Status, SentDate, LinkedExternalId, DueDate, NotesForOperator, OperatorNotes) 
                                                values (@Id, @ExternalId, @Code, @Origin, @SupplyPointCode, @DeviceSerialNumber, @OperatorId, @CreationDate, @WorkOrderData, @OutcomeData, @Status, @SentDate, @LinkedExternalId, @DueDate, @NotesForOperator, @OperatorNotes)");

                //qb.AddParams(dbWorkForceActivity);
                qb.AddParam("Id", dbWorkForceActivity.Id);
                qb.AddParam("ExternalId", dbWorkForceActivity.ExternalId);
                qb.AddParam("Code", dbWorkForceActivity.Code);
                qb.AddParam("Origin", dbWorkForceActivity.Origin);
                qb.AddParam("SupplyPointCode", dbWorkForceActivity.SupplyPointCode);
                qb.AddParam("DeviceSerialNumber", dbWorkForceActivity.DeviceSerialNumber);
                qb.AddParam("OperatorId", dbWorkForceActivity.OperatorId);
                qb.AddParam("CreationDate", dbWorkForceActivity.CreationDate, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam("WorkOrderData", dbWorkForceActivity.WorkOrderData);
                qb.AddParam("OutcomeData", dbWorkForceActivity.OutcomeData);
                qb.AddParam("Status", dbWorkForceActivity.Status);

                if (dbWorkForceActivity.SentDate is not null)
                    qb.AddParam("SentDate", dbWorkForceActivity.SentDate.Value, StringDateMode.yyyyMMddHHmmss);
                else
                    qb.AddParam("SentDate", (string)null);

                qb.AddParam("LinkedExternalId", dbWorkForceActivity.LinkedExternalId);

                if (dbWorkForceActivity.DueDate is not null)
                    qb.AddParam("DueDate", dbWorkForceActivity.DueDate.Value, StringDateMode.yyyyMMddHHmmss);
                else
                    qb.AddParam("DueDate", (string)null);

                qb.AddParam("NotesForOperator", dbWorkForceActivity.NotesForOperator);
                qb.AddParam("OperatorNotes", dbWorkForceActivity.OperatorNotes);

                await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbWorkForceActivity>(ex, TrnDataOperation.Insert, qb);
                throw;
            }

            return dbWorkForceActivity;
        }

        public async Task<IEnumerable<DbWorkForceActivity>> CreateWorkForceOrdersIfNeededAsync(IEnumerable<WorkForceOrderV1> workForceOrderItems, WorkForceActivityOrigin origin, CancellationToken cancellationToken)
        {
            try
            {
                var activities = new List<DbWorkForceActivity>();

                await UnitOfWork.TransactionalAsync(async inTransaction =>
                {

                    foreach (var workForceOrder in workForceOrderItems)
                    {
                        var dbWorkForceActivity = DbMappingHelper.MapDbWorkForceActivity(workForceOrder, origin, UnitOfWork.Context);
                        activities.Add(await CreateDbWorkForceActivityIfNotExistsAsync(dbWorkForceActivity, cancellationToken).ConfigureAwait(false));
                    }

                }).ConfigureAwait(false);

                return activities;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public async Task<DbWorkForceActivity> UpdateWorkForceActivityAsync(DbWorkForceActivity dbWorkForceActivity, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"update WorkForceActivities set
                            ExternalId = @ExternalId,
                            Code = @Code, 
                            Origin = @Origin,
                            SupplyPointCode= @SupplyPointCode, 
                            DeviceSerialNumber = @DeviceSerialNumber, 
                            OperatorId = @OperatorId,
                            CreationDate = @CreationDate,
                            WorkOrderData = @WorkOrderData,
                            OutcomeData = @OutcomeData,
                            Status = @Status, 
                            SentDate = @SentDate,
                            LinkedExternalId = @LinkedExternalId,
                            DueDate = @DueDate,
                            NotesForOperator = @NotesForOperator,
                            OperatorNotes = @OperatorNotes
                            where Id = @Id");

                qb.AddParam("Id", dbWorkForceActivity.Id);
                qb.AddParam("ExternalId", dbWorkForceActivity.ExternalId);
                qb.AddParam("Code", dbWorkForceActivity.Code);
                qb.AddParam("Origin", dbWorkForceActivity.Origin);
                qb.AddParam("SupplyPointCode", dbWorkForceActivity.SupplyPointCode);
                qb.AddParam("DeviceSerialNumber", dbWorkForceActivity.DeviceSerialNumber);
                qb.AddParam("OperatorId", dbWorkForceActivity.OperatorId);
                qb.AddParam("CreationDate", dbWorkForceActivity.CreationDate, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam("WorkOrderData", dbWorkForceActivity.WorkOrderData);
                qb.AddParam("OutcomeData", dbWorkForceActivity.OutcomeData);
                qb.AddParam("Status", dbWorkForceActivity.Status);

                if (dbWorkForceActivity.SentDate is not null)
                    qb.AddParam("SentDate", dbWorkForceActivity.SentDate.Value, StringDateMode.yyyyMMddHHmmss);
                else
                    qb.AddParam("SentDate", (string)null);

                qb.AddParam("LinkedExternalId", dbWorkForceActivity.LinkedExternalId);

                if (dbWorkForceActivity.DueDate is not null)
                    qb.AddParam("DueDate", dbWorkForceActivity.DueDate.Value, StringDateMode.yyyyMMddHHmmss);
                else
                    qb.AddParam("DueDate", (string)null);

                qb.AddParam("NotesForOperator", dbWorkForceActivity.NotesForOperator);
                qb.AddParam("OperatorNotes", dbWorkForceActivity.OperatorNotes);

                var affectedRowsCount = await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                return affectedRowsCount == 1 ? dbWorkForceActivity : null;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbWorkForceActivity>(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }
    }
}
