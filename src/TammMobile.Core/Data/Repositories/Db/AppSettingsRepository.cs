using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.App;
using TammMobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Licenses;

namespace TammMobile.Core.Data
{
    public interface IAppSettingsRepository : ITMRepository<ITMUnitOfWork>
    {
        Task FillAsync(TMAppOptions currentSettings, CancellationToken cancellationToken);
        Task<IEnumerable<DbAppSetting>> SearchAsync(TrnStringArrayFilter kindItems, CancellationToken cancellationToken);
        Task<DbAppSetting> SaveAsync(DbAppSetting item, CancellationToken cancellationToken);
        Task<TMAppOptions> SaveAsync(TMAppOptions settings, CancellationToken cancellationToken);
        Task<TammMobileLicenseV1> SaveAsync(TammMobileLicenseV1 license, CancellationToken cancellationToken);
    }

    [TrnDIRegisterService(typeof(IAppSettingsRepository), Lifetime = ServiceLifetime.Transient)]
    public class AppSettingsRepository : TMRepository<ITMUnitOfWork>, IAppSettingsRepository
    {
        public Task<IEnumerable<DbAppSetting>> SearchAsync(TrnStringArrayFilter kindItems, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"select * from AppSettings where 1=1");

                qb.AddFilterClause(kindItems, "Id");

                return qb.QueryAsync<DbAppSetting>(cancellationToken);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbAppSetting>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public async Task FillAsync(TMAppOptions settings, CancellationToken cancellationToken)
        {
            try
            {
                var items = await SearchAsync(null, cancellationToken).ConfigureAwait(false);

                AppSettingsMappingHelper.FillSettingsData(settings, items.ToArray());
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<TMAppOptions>(ex, TrnDataOperation.Select);
                throw;
            }
        }

        public async Task<DbAppSetting> SaveAsync(DbAppSetting item, CancellationToken cancellationToken)
        {
            try
            {
                TrnValidation.Against.MissingParameter(item, () => UnitOfWork.Resources, p => p.Add(nameof(DbAppSetting)));

                var savedItem = await UpdateAppSettingAsync(item, cancellationToken).ConfigureAwait(false);

                if (savedItem is null)
                    savedItem = await CreateAppSettingAsync(item, cancellationToken).ConfigureAwait(false);

                return savedItem;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public async Task<TMAppOptions> SaveAsync(TMAppOptions settings, CancellationToken cancellationToken)
        {
            try
            {
                TrnValidation.Against.MissingParameter(settings, () => UnitOfWork.Resources, p => p.Add(nameof(TMAppOptions)));

                var dbSettings = AppSettingsMappingHelper.MapSettingsData(settings);

                await UnitOfWork.TransactionalAsync(async inTransaction =>
                {
                    foreach (var item in dbSettings)
                        await SaveAsync(item, cancellationToken).ConfigureAwait(false);
                })
                .ConfigureAwait(false);

                return settings;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public async Task<TammMobileLicenseV1> SaveAsync(TammMobileLicenseV1 license, CancellationToken cancellationToken)
        {
            try
            {
                TrnValidation.Against.MissingParameter(license, () => UnitOfWork.Resources, p => p.Add(nameof(TammMobileLicenseV1)));

                var appSettings = AppSettingsMappingHelper.MapLicenseAppSettings(license);

                await UnitOfWork.TransactionalAsync(async inTransaction =>
                {
                    foreach (var item in appSettings)
                    {
                        await SaveAsync(item, cancellationToken).ConfigureAwait(false);
                    }
                }).ConfigureAwait(false);

                return license;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError(ex, TrnDataOperation.Select, license);
                throw;
            }
        }

        private async Task<DbAppSetting> LoadAppSettingAsync(string id, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"select * from AppSettings where Id=@SettingId");
                qb.AddParam("SettingId", id);

                var item = await qb.QuerySingleOrDefaultAsync<DbAppSetting>(cancellationToken).ConfigureAwait(false);
                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbAppSetting>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        private async Task<DbAppSetting> CreateAppSettingAsync(DbAppSetting setting, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"insert into AppSettings (Id, Value) values (@Id, @Value)");

                qb.AddParams(setting);

                var affectedRowsCount = await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);
                if (affectedRowsCount != 1)
                    throw new TrnDataOperationException("Unable to create a setting", null, TrnDataOperation.Insert, null, null, null);

                return setting;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb, setting);
                throw;
            }
        }

        private async Task<DbAppSetting> UpdateAppSettingAsync(DbAppSetting setting, CancellationToken cancellationToken)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"update AppSettings set Value = @Value where Id = @Id");

                qb.AddParams(setting);

                var affectedRowsCount = await qb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                return affectedRowsCount == 1 ? setting : null;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbAppSetting>(ex, TrnDataOperation.Update, qb);
                return null;
            }
        }
    }
}