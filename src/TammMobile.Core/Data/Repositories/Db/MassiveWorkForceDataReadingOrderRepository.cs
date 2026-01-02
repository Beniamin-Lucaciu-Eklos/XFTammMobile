using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders;
using TUFramework.TerranovaORM;

namespace TammMobile.Core.Data
{
    public interface IMassiveWorkForceDataReadingOrderRepository : ITMRepository<ITMUnitOfWork>
    {
        Task<IEnumerable<DbMassiveWorkForceDataReadingOrder>> SearchAsync(string operatorId, bool notSynchronizedOnly, CancellationToken cancellationToken);

        Task<IEnumerable<DbMassiveWorkForceDataReadingOrder>> SearchAsync(string operatorId, string externalId, CancellationToken cancellationToken);

        Task<DbMassiveWorkForceDataReadingOrder> UpdateAsync(DbMassiveWorkForceDataReadingOrder dbMassiveWorkForceDataReadingOrder, CancellationToken cancellationToken);

        Task<IEnumerable<DbMassiveWorkForceDataReadingOrder>> CreateMassiveWorkForceDataReadingOrdersIfNeededAsync(IEnumerable<WfmMassiveWorkForceDataReadingOrderV1> massiveWorkForceDataReadingOrders, CancellationToken cancellationToken);

    }

    [TrnDIRegisterService(typeof(IMassiveWorkForceDataReadingOrderRepository), Lifetime = ServiceLifetime.Transient)]
    public class MassiveWorkForceDataReadingOrderRepository : TMRepository<ITMUnitOfWork>, IMassiveWorkForceDataReadingOrderRepository
    {
        public Task<IEnumerable<DbMassiveWorkForceDataReadingOrder>> SearchAsync(string operatorId, bool notSynchronizedOnly, CancellationToken cancellationToken)
        {
            return SearchCoreAsync(operatorId, null, notSynchronizedOnly, cancellationToken);
        }

        public Task<IEnumerable<DbMassiveWorkForceDataReadingOrder>> SearchAsync(string operatorId, string externalId, CancellationToken cancellationToken)
        {
            return SearchCoreAsync(operatorId, externalId, false, cancellationToken);
        }

        private async Task<IEnumerable<DbMassiveWorkForceDataReadingOrder>> SearchCoreAsync(string operatorId, string externalId, bool notSynchronizedOnly, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"select * from MassiveWorkForceDataReadingOrders where 1=1");
                qb.AddFilterClause(new TrnStringFilter(operatorId), "OperatorId");
                qb.AddFilterClause(new TrnStringFilter(externalId), "ExternalId");

                if (notSynchronizedOnly)
                    qb.AddLine("AND SentDate IS NULL");

                var dbItems = await qb.QueryAsync<DbMassiveWorkForceDataReadingOrder>(cancellationToken).ConfigureAwait(false);
                return dbItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbMassiveWorkForceDataReadingOrder>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public async Task<DbMassiveWorkForceDataReadingOrder> CreateDbMassiveWorkForceDataReadingOrderAsync(DbMassiveWorkForceDataReadingOrder dbMassiveWorkForceDataReadingOrder, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"insert into MassiveWorkForceDataReadingOrders ( ExternalId,Service,ExecutionMode,OperatorId,WorkOrderData,Status,SentDate,DueDate,NotesForOperator,OperatorNotes,CreationDate,PercentageCompletionThreshold) 
                                                values ( @ExternalId,@Service,@ExecutionMode,@OperatorId,@WorkOrderData,@Status,@SentDate,@DueDate,@NotesForOperator,@OperatorNotes,@CreationDate,@PercentageCompletionThreshold)");

                //qb.AddParams(dbWorkForceActivity);
                //qb.AddParam("Id", dbMassiveWorkForceDataReadingOrder.Id);
                qb.AddParam("ExternalId", dbMassiveWorkForceDataReadingOrder.ExternalId);
                qb.AddParam("Service", dbMassiveWorkForceDataReadingOrder.Service);
                qb.AddParam("ExecutionMode", dbMassiveWorkForceDataReadingOrder.ExecutionMode);
                qb.AddParam("OperatorId", dbMassiveWorkForceDataReadingOrder.OperatorId);
                qb.AddParam("WorkOrderData", dbMassiveWorkForceDataReadingOrder.WorkOrderData);
                qb.AddParam("Status", dbMassiveWorkForceDataReadingOrder.Status);

                if (dbMassiveWorkForceDataReadingOrder.SentDate is not null)
                    qb.AddParam("SentDate", dbMassiveWorkForceDataReadingOrder.SentDate.Value, StringDateMode.yyyyMMddHHmmss);
                else
                    qb.AddParam("SentDate", (string)null);

                if (dbMassiveWorkForceDataReadingOrder.DueDate is not null)
                    qb.AddParam("DueDate", dbMassiveWorkForceDataReadingOrder.DueDate.Value, StringDateMode.yyyyMMddHHmmss);
                else
                    qb.AddParam("DueDate", (string)null);

                qb.AddParam("NotesForOperator", dbMassiveWorkForceDataReadingOrder.NotesForOperator);
                qb.AddParam("OperatorNotes", dbMassiveWorkForceDataReadingOrder.OperatorNotes);

                if (dbMassiveWorkForceDataReadingOrder.CreationDate.IsValid())
                    qb.AddParam("CreationDate", dbMassiveWorkForceDataReadingOrder.CreationDate, StringDateMode.yyyyMMddHHmmss);
                else
                    qb.AddParam("CreationDate", (string)null);

                qb.AddParam("PercentageCompletionThreshold", dbMassiveWorkForceDataReadingOrder.PercentageCompletionThreshold);


                await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbWorkForceActivity>(ex, TrnDataOperation.Insert, qb);
                throw;
            }

            return dbMassiveWorkForceDataReadingOrder;
        }

        public async Task<DbMassiveWorkForceDataReadingOrder> UpdateAsync(DbMassiveWorkForceDataReadingOrder dbMassiveWorkForceDataReadingOrder, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"update MassiveWorkForceDataReadingOrders set
                            ExternalId = @ExternalId,
                            ExternalCode = @ExternalCode, 
                            Service = @Service,
                            ExecutionMode = @ExecutionMode, 
                            OperatorId = @OperatorId, 
                            WorkOrderData = @WorkOrderData,
                            Status = @Status,
                            SentDate = @SentDate,
                            DueDate = @DueDate,
                            NotesForOperator = @NotesForOperator, 
                            OperatorNotes = @OperatorNotes,
                            CreationDate = @CreationDate,
                            PercentageCompletionThreshold = @PercentageCompletionThreshold 
                            where Id = @Id");

                qb.AddParam("Id", dbMassiveWorkForceDataReadingOrder.Id);
                qb.AddParam("ExternalId", dbMassiveWorkForceDataReadingOrder.ExternalId);
                qb.AddParam("ExternalCode", dbMassiveWorkForceDataReadingOrder.ExternalCode);
                qb.AddParam("Service", dbMassiveWorkForceDataReadingOrder.Service);
                qb.AddParam("ExecutionMode", dbMassiveWorkForceDataReadingOrder.ExecutionMode);
                qb.AddParam("OperatorId", dbMassiveWorkForceDataReadingOrder.OperatorId);
                qb.AddParam("WorkOrderData", dbMassiveWorkForceDataReadingOrder.WorkOrderData);
                qb.AddParam("Status", dbMassiveWorkForceDataReadingOrder.Status);

                if (dbMassiveWorkForceDataReadingOrder.SentDate is not null)
                    qb.AddParam("SentDate", dbMassiveWorkForceDataReadingOrder.SentDate.Value, StringDateMode.yyyyMMddHHmmss);
                else
                    qb.AddParam("SentDate", (string)null);

                if (dbMassiveWorkForceDataReadingOrder.DueDate is not null)
                    qb.AddParam("DueDate", dbMassiveWorkForceDataReadingOrder.DueDate.Value, StringDateMode.yyyyMMddHHmmss);
                else
                    qb.AddParam("DueDate", (string)null);

                qb.AddParam("NotesForOperator", dbMassiveWorkForceDataReadingOrder.NotesForOperator);
                qb.AddParam("OperatorNotes", dbMassiveWorkForceDataReadingOrder.OperatorNotes);

                qb.AddParam("CreationDate", dbMassiveWorkForceDataReadingOrder.CreationDate, StringDateMode.yyyyMMddHHmmss);

                qb.AddParam("PercentageCompletionThreshold", dbMassiveWorkForceDataReadingOrder.PercentageCompletionThreshold);

                var affectedRowsCount = await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                return affectedRowsCount == 1 ? dbMassiveWorkForceDataReadingOrder : null;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbMassiveWorkForceDataReadingOrder>(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public async Task<IEnumerable<DbMassiveWorkForceDataReadingOrder>> CreateMassiveWorkForceDataReadingOrdersIfNeededAsync(IEnumerable<WfmMassiveWorkForceDataReadingOrderV1> massiveWorkForceDataReadingOrders, CancellationToken cancellationToken)
        {
            try
            {
                var activities = new List<DbMassiveWorkForceDataReadingOrder>();

                await UnitOfWork.TransactionalAsync(async inTransaction =>
                {

                    foreach (var massiveWorkForceDataReadingOrder in massiveWorkForceDataReadingOrders)
                    {
                        var dbMassiveWorkForceDataReadingOrder = DbMappingHelper.MapDbMassiveWorkForceDataReadingOrder(massiveWorkForceDataReadingOrder, UnitOfWork.Context);
                        var exists = await SearchAsync(dbMassiveWorkForceDataReadingOrder.OperatorId, dbMassiveWorkForceDataReadingOrder.ExternalId, cancellationToken);
                        if (exists is null || exists.Count() == 0)
                            activities.Add(await CreateDbMassiveWorkForceDataReadingOrderAsync(dbMassiveWorkForceDataReadingOrder, cancellationToken).ConfigureAwait(false));
                        else
                            activities.AddRange(exists);
                    }

                }).ConfigureAwait(false);

                return activities;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            };
        }
    }
}
