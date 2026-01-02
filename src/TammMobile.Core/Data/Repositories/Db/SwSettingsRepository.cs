using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;

namespace TammMobile.Core.Data
{
    public interface ISwSettingsRepository : ITMRepository<ITMUnitOfWork>
    {
        Task<List<DbSwSetting>> SearchAsync(CancellationToken cancellationToken);

        Task SynchronizeAsync(List<SwSettingV1> swSettingItems, CancellationToken cancellationToken);

        Task TruncateSwSettingsAsync(CancellationToken cancellationToken);
    }

    [TrnDIRegisterService(typeof(ISwSettingsRepository), Lifetime = ServiceLifetime.Transient)]
    public class SwSettingsRepository : TMRepository<ITMUnitOfWork>, ISwSettingsRepository
    {
        public async Task<List<DbSwSetting>> SearchAsync(CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"select * from SwSettings");

                var items = await qb.QueryAsync<DbSwSetting>(cancellationToken).ConfigureAwait(false);

                return items.ToList();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbSwSetting>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        private async Task<DbSwSetting> CreateSwSettingAsync(DbSwSetting dbSwSetting, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"insert into SwSettings (CompanyId, Key, Value) values (@CompanyId, @Key, @Value)");

                qb.AddParams(dbSwSetting);

                await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                return dbSwSetting;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbSwSetting>(ex, TrnDataOperation.Insert, qb);
                throw;
            }
        }

        public async Task SynchronizeAsync(List<SwSettingV1> swSettingItems, CancellationToken cancellationToken)
        {
            try
            {
                await UnitOfWork.TransactionalAsync(async inTransaction =>
                {
                    await TruncateSwSettingsAsync(cancellationToken).ConfigureAwait(false);

                    foreach (var swSetting in swSettingItems)
                    {
                        var dbSwSetting = DbMappingHelper.MapDbSwSetting(swSetting);
                        await CreateSwSettingAsync(dbSwSetting, cancellationToken).ConfigureAwait(false);
                    }

                }).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public Task TruncateSwSettingsAsync(CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"delete from SwSettings");

                return qb.ExecuteAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<SwSettingV1>(ex, TrnDataOperation.Delete, qb);
                throw;
            }
        }
    }
}