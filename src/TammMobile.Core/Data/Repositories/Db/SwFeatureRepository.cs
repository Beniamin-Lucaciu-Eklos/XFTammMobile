using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwFeatures;

namespace TammMobile.Core.Data
{
    public interface ISwFeatureRepository : ITMRepository<ITMUnitOfWork>
    {
        Task<IEnumerable<string>> GetCodesForAsync(string id, CancellationToken cancellationToken);
        Task SynchronizeAsync(string id, IEnumerable<SwFeatureBaseInfoV1> profileFeatureItems, CancellationToken cancellationToken);
        Task TruncateSwFeatureAsync(string id, CancellationToken cancellationToken);
    }

    [TrnDIRegisterService(typeof(ISwFeatureRepository), Lifetime = ServiceLifetime.Transient)]
    public class SwFeatureRepository : TMRepository<ITMUnitOfWork>, ISwFeatureRepository
    {
        public virtual async Task<IEnumerable<string>> GetCodesForAsync(string id, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"select code from ProfileFeatures where Id=@Id");
                qb.AddParam("Id", id);

                var codes = await qb.QueryAsync<string>(cancellationToken).ConfigureAwait(false);
                return codes;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbProfileFeature>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        protected virtual async Task<DbProfileFeature> CreateAsync(DbProfileFeature dbProfileFeature, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"insert into ProfileFeatures (Id, Code) values (@Id, @Code)");

                qb.AddParams(dbProfileFeature);

                await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                return dbProfileFeature;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbProfileFeature>(ex, TrnDataOperation.Insert, qb);
                throw;
            }
        }

        public virtual async Task SynchronizeAsync(string id, IEnumerable<SwFeatureBaseInfoV1> profileFeatureItems, CancellationToken cancellationToken)
        {
            try
            {
                await UnitOfWork.TransactionalAsync(async inTransaction =>
                {
                    await TruncateSwFeatureAsync(id, cancellationToken).ConfigureAwait(false);

                    profileFeatureItems?.Each(async profileFeatureItem =>
                    {
                        var dbProfileFeature = DbMappingHelper.MapDbProfileFeature(id, profileFeatureItem);
                        await CreateAsync(dbProfileFeature, cancellationToken).ConfigureAwait(false);
                    });

                }).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public virtual Task TruncateSwFeatureAsync(string id, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"delete from ProfileFeatures where Id=@Id");
                qb.AddParam("Id", id);

                return qb.ExecuteAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<SwFeatureBaseInfoV1>(ex, TrnDataOperation.Delete, qb);
                throw;
            }
        }
    }
}