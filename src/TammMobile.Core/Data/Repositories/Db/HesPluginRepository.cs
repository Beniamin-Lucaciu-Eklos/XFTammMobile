using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;

namespace TammMobile.Core.Data
{
    public interface IHesPluginRepository : ITMRepository<ITMUnitOfWork>
    {
        Task<IEnumerable<DbHesPlugin>> SearchAsync(string companyId, CancellationToken cancellationToken);
        Task<List<DbHesPlugin>> SaveAsync(List<HesPluginMainInfoV1> hesPluginV1s, string companyId, CancellationToken cancellationToken);
        Task<DbHesPlugin> SaveAsync(DbHesPlugin item, CancellationToken cancellationToken);
    }

    [TrnDIRegisterService(typeof(IHesPluginRepository), Lifetime = ServiceLifetime.Transient)]
    public class HesPluginRepository : TMRepository<ITMUnitOfWork>, IHesPluginRepository
    {
        public Task<IEnumerable<DbHesPlugin>> SearchAsync(string companyId, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"select * from tblHesPlugins where 1=1");

                qb.AddFilterClause(new TrnStringFilter(companyId), "CompanyId");

                return qb.QueryAsync<DbHesPlugin>(cancellationToken);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbHesPlugin>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public async Task<DbHesPlugin> SaveAsync(DbHesPlugin item, CancellationToken cancellationToken)
        {
            try
            {
                TrnValidation.Against.MissingParameter(item, () => UnitOfWork.Resources, p => p.Add(nameof(DbHesPlugin)));

                var savedItem = await UpdateHesPluginAsync(item, cancellationToken).ConfigureAwait(false);

                if (savedItem is null)
                    savedItem = await CreateHesPluginAsync(item, cancellationToken).ConfigureAwait(false);

                return savedItem;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public async Task<List<DbHesPlugin>> SaveAsync(List<HesPluginMainInfoV1> hesPluginV1s, string companyId, CancellationToken cancellationToken)
        {
            try
            {
                TrnValidation.Against.MissingParameter(hesPluginV1s, () => UnitOfWork.Resources, p => p.Add(nameof(hesPluginV1s)));
                TrnValidation.Against.MissingParameter(companyId, () => UnitOfWork.Resources, p => p.Add(nameof(companyId)));

                var dbHesPlugins = HesPluginRepositoryMappingHelper.MapDbHesPlugins(hesPluginV1s, companyId);

                await UnitOfWork.TransactionalAsync(async inTransaction =>
                {
                    foreach (var item in dbHesPlugins)
                        await SaveAsync(item, cancellationToken).ConfigureAwait(false);
                })
                .ConfigureAwait(false);

                return dbHesPlugins;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private async Task<DbHesPlugin> CreateHesPluginAsync(DbHesPlugin hesPlugin, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"insert into tblHesPlugins (Id, CompanyId, Value) values (@Id, @CompanyId, @Value)");

                qb.AddParams(hesPlugin);

                var affectedRowsCount = await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);
                if (affectedRowsCount != 1)
                    throw new TrnDataOperationException("Unable to create a hesPlugin", null, TrnDataOperation.Insert, null, null, null);

                return hesPlugin;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb, hesPlugin);
                throw;
            }
        }

        private async Task<DbHesPlugin> UpdateHesPluginAsync(DbHesPlugin hesPlugin, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"update tblHesPlugins set Value = @Value where Id = @Id");

                qb.AddParams(hesPlugin);

                var affectedRowsCount = await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                return affectedRowsCount == 1 ? hesPlugin : null;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbHesPlugin>(ex, TrnDataOperation.Update, qb);
                return null;
            }
        }
    }
}
