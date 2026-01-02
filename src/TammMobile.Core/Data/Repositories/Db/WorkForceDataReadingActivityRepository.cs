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
    public interface IWorkForceDataReadingActivityRepository : ITMRepository<ITMUnitOfWork>
    {
        Task<IEnumerable<DbWorkForceDataReadingActivity>> LoadAsync(string massiveId, bool notSynchronizedOnly, CancellationToken cancellationToken);

        Task<IEnumerable<DbWorkForceDataReadingActivity>> SearchAsync(string activitiesId, bool notSynchronizedOnly, CancellationToken cancellationToken);

        Task<IEnumerable<DbWorkForceDataReadingActivity>> SearchAsync(string activitiesId, string massiveId, CancellationToken cancellationToken);

        Task<DbWorkForceDataReadingActivity> UpdateAsync(DbWorkForceDataReadingActivity dbWorkForceDataReadingActivity, CancellationToken cancellationToken);

        Task<IEnumerable<DbWorkForceDataReadingActivity>> CreateWorkForceDataReadingActivitiesIfNeededAsync(IEnumerable<WfmWorkForceDataReadingOrderV1> dataReadingActivities, CancellationToken cancellationToken);
    }

    [TrnDIRegisterService(typeof(IWorkForceDataReadingActivityRepository), Lifetime = ServiceLifetime.Transient)]
    public class WorkForceDataReadingActivityRepository : TMRepository<ITMUnitOfWork>, IWorkForceDataReadingActivityRepository
    {
        public Task<IEnumerable<DbWorkForceDataReadingActivity>> SearchAsync(string activitiesId, bool notSynchronizedOnly, CancellationToken cancellationToken)
        {
            return SearchCoreAsync(activitiesId, null, notSynchronizedOnly, cancellationToken);
        }

        public Task<IEnumerable<DbWorkForceDataReadingActivity>> SearchAsync(string activitiesId, string massiveId, CancellationToken cancellationToken)
        {
            return SearchCoreAsync(activitiesId, massiveId, false, cancellationToken);
        }

        public async Task<DbWorkForceDataReadingActivity> CreateDbWorkForceDataReadingActivityAsync(DbWorkForceDataReadingActivity workForceDataReadingActivity, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"insert into WorkForceDataReadingActivities ( ActivitiesId,MassiveId,DeviceSerialNumber,SupplyPointCode,DeviceSecurityKey,PositionAddress,PositionMunicipality,ActivityData,OutcomeData,Status,SentDate,CreationDate) 
                                                values ( @ActivitiesId,@MassiveId,@DeviceSerialNumber,@SupplyPointCode,@DeviceSecurityKey,@PositionAddress,@PositionMunicipality,@ActivityData,@OutcomeData,@Status,@SentDate,@CreationDate)");

                qb.AddParam("ActivitiesId", workForceDataReadingActivity.ActivitiesId);
                qb.AddParam("MassiveId", workForceDataReadingActivity.MassiveId);
                qb.AddParam("DeviceSerialNumber", workForceDataReadingActivity.DeviceSerialNumber);
                qb.AddParam("SupplyPointCode", workForceDataReadingActivity.SupplyPointCode);
                qb.AddParam("DeviceSecurityKey", workForceDataReadingActivity.DeviceSecurityKey);
                qb.AddParam("PositionAddress", workForceDataReadingActivity.PositionAddress);
                qb.AddParam("PositionMunicipality", workForceDataReadingActivity.PositionMunicipality);
                qb.AddParam("ActivityData", workForceDataReadingActivity.ActivityData);
                qb.AddParam("OutcomeData", workForceDataReadingActivity.OutcomeData);
                qb.AddParam("Status", workForceDataReadingActivity.Status);


                if (workForceDataReadingActivity.SentDate is not null)
                    qb.AddParam("SentDate", workForceDataReadingActivity.SentDate.Value, StringDateMode.yyyyMMddHHmmss);
                else
                    qb.AddParam("SentDate", (string)null);

                qb.AddParam("CreationDate", workForceDataReadingActivity.CreationDate, StringDateMode.yyyyMMddHHmmss);

                await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbWorkForceActivity>(ex, TrnDataOperation.Insert, qb);
                throw;
            }

            return workForceDataReadingActivity;
        }

        public async Task<IEnumerable<DbWorkForceDataReadingActivity>> LoadAsync(string massiveId, bool notSynchronizedOnly, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"select * from WorkForceDataReadingActivities where 1=1");
                qb.AddFilterClause(new TrnStringFilter(massiveId), "MassiveId");

                if (notSynchronizedOnly)
                    qb.AddLine("AND SentDate IS NULL");

                var dbItems = await qb.QueryAsync<DbWorkForceDataReadingActivity>(cancellationToken).ConfigureAwait(false);
                return dbItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbWorkForceDataReadingActivity>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }
        private async Task<IEnumerable<DbWorkForceDataReadingActivity>> SearchCoreAsync(string activitiesId, string massiveId, bool notSynchronizedOnly, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"select * from WorkForceDataReadingActivities where 1=1");
                qb.AddFilterClause(new TrnStringFilter(activitiesId), "ActivitiesId");
                qb.AddFilterClause(new TrnStringFilter(massiveId), "MassiveId");

                if (notSynchronizedOnly)
                    qb.AddLine("AND SentDate IS NULL");

                var dbItems = await qb.QueryAsync<DbWorkForceDataReadingActivity>(cancellationToken).ConfigureAwait(false);
                return dbItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbWorkForceDataReadingActivity>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public async Task<DbWorkForceDataReadingActivity> UpdateAsync(DbWorkForceDataReadingActivity dbWorkForceDataReadingActivity, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"update WorkForceDataReadingActivities set
                            ActivitiesId = @ActivitiesId,
                            MassiveId = @MassiveId, 
                            DeviceSerialNumber = @DeviceSerialNumber,
                            SupplyPointCode = @SupplyPointCode, 
                            DeviceSecurityKey = @DeviceSecurityKey, 
                            PositionAddress = @PositionAddress,
                            PositionMunicipality = @PositionMunicipality,
                            ActivityData = @ActivityData,
                            OutcomeData = @OutcomeData,
                            Status = @Status, 
                            SentDate = @SentDate,
                            CreationDate = @CreationDate 
                            where Id = @Id");

                qb.AddParam("Id", dbWorkForceDataReadingActivity.Id);
                qb.AddParam("ActivitiesId", dbWorkForceDataReadingActivity.ActivitiesId);
                qb.AddParam("MassiveId", dbWorkForceDataReadingActivity.MassiveId);
                qb.AddParam("DeviceSerialNumber", dbWorkForceDataReadingActivity.DeviceSerialNumber);
                qb.AddParam("SupplyPointCode", dbWorkForceDataReadingActivity.SupplyPointCode);
                qb.AddParam("DeviceSecurityKey", dbWorkForceDataReadingActivity.DeviceSecurityKey);
                qb.AddParam("PositionAddress", dbWorkForceDataReadingActivity.PositionAddress);
                qb.AddParam("PositionMunicipality", dbWorkForceDataReadingActivity.PositionMunicipality);
                qb.AddParam("ActivityData", dbWorkForceDataReadingActivity.ActivityData);
                qb.AddParam("OutcomeData", dbWorkForceDataReadingActivity.OutcomeData);
                qb.AddParam("Status", dbWorkForceDataReadingActivity.Status);

                if (dbWorkForceDataReadingActivity.SentDate is not null)
                    qb.AddParam("SentDate", dbWorkForceDataReadingActivity.SentDate.Value, StringDateMode.yyyyMMddHHmmss);
                else
                    qb.AddParam("SentDate", (string)null);

                qb.AddParam("CreationDate", dbWorkForceDataReadingActivity.CreationDate, StringDateMode.yyyyMMddHHmmss);

                var affectedRowsCount = await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                return affectedRowsCount == 1 ? dbWorkForceDataReadingActivity : null;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbWorkForceDataReadingActivity>(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public async Task<IEnumerable<DbWorkForceDataReadingActivity>> CreateWorkForceDataReadingActivitiesIfNeededAsync(IEnumerable<WfmWorkForceDataReadingOrderV1> dataReadingActivities, CancellationToken cancellationToken)
        {
            try
            {
                var activities = new List<DbWorkForceDataReadingActivity>();

                await UnitOfWork.TransactionalAsync(async inTransaction =>
                {

                    foreach (var dataReadingActivity in dataReadingActivities)
                    {
                        var dbWorkForceDataReadingActivity = DbMappingHelper.MapDbWorkForceDataReadingActivity(dataReadingActivity, UnitOfWork.Context);
                        var exists = await SearchAsync(dbWorkForceDataReadingActivity.ActivitiesId, dbWorkForceDataReadingActivity.MassiveId, cancellationToken).ConfigureAwait(false);
                        if (exists is null || exists.Count() == 0)
                            activities.Add(await CreateDbWorkForceDataReadingActivityAsync(dbWorkForceDataReadingActivity, cancellationToken).ConfigureAwait(false));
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
