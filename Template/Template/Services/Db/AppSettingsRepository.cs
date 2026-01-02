using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Mobile.Template.Data;
using Terranova.CrossPlatform.Mobile.Template.Model;
using Terranova.CrossPlatform.Mobile.Template.UnitsOfWork;

namespace Terranova.CrossPlatform.Mobile.Template.Services.Db
{
    public interface IAppSettingsRepository : ITemplateRepository<ITemplateUnitOfWork>
    {
        Task<IEnumerable<DbAppSetting>> SearchAsync(TrnStringArrayFilter kindItems = null);
        Task<DbAppSetting> SaveAsync(DbAppSetting item);
        Task FillAsync(ITemplateAppConfiguration configuration);
        Task<ITemplateAppConfiguration> SaveAsync(ITemplateAppConfiguration configurationData);

    }

    public class AppSettingsRepository : TemplateRepository<ITemplateUnitOfWork>, IAppSettingsRepository
    {
        public Task<IEnumerable<DbAppSetting>> SearchAsync(TrnStringArrayFilter kindItems = null)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"select * from AppSettings where 1=1");

                qb.AddFilterClause(kindItems, "Id");

                return qb.QueryAsync<DbAppSetting>();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbAppSetting>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public async Task FillAsync(ITemplateAppConfiguration configuration)
        {
            try
            {
                var items = await SearchAsync().ConfigureAwait(false);
                AppSettingsMappingHelper.FillConfigurationData(configuration, items);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<ITemplateAppConfiguration>(ex, TrnDataOperation.Select);
                throw;
            }
        }

        public async Task<DbAppSetting> SaveAsync(DbAppSetting item)
        {
            try
            {
                TrnValidation.Against.MissingParameter(item, () => UnitOfWork.Resources, p => p.Add(nameof(DbAppSetting)));

                var savedItem = await UpdateAppSettingAsync(item).ConfigureAwait(false);

                if (savedItem == null)
                    savedItem = await CreateAppSettingAsync(item).ConfigureAwait(false);

                return savedItem;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public async Task<ITemplateAppConfiguration> SaveAsync(ITemplateAppConfiguration configuration)
        {
            try
            {
                TrnValidation.Against.MissingParameter(configuration, () => UnitOfWork.Resources, p => p.Add(nameof(ITemplateAppConfiguration)));

                var appSettings = AppSettingsMappingHelper.MapConfigurationData(configuration);

                await UnitOfWork.TransactionalAsync(async inTransaction =>
                {
                    foreach (var item in appSettings)
                        await SaveAsync(item).ConfigureAwait(false);
                })
                .ConfigureAwait(false);

                return configuration;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private async Task<DbAppSetting> LoadAppSettingAsync(string id)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"select * from AppSettings where Id=@SettingId");
                qb.AddParam("SettingId", id);

                var item = await qb.QuerySingleOrDefaultAsync<DbAppSetting>().ConfigureAwait(false);
                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDbError<DbAppSetting>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        private async Task<DbAppSetting> CreateAppSettingAsync(DbAppSetting setting)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"insert into AppSettings (Id, Value) values (@Id, @Value)");

                qb.AddParams(setting);

                var affectedRowsCount = await qb.ExecuteAsync().ConfigureAwait(false);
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

        private async Task<DbAppSetting> UpdateAppSettingAsync(DbAppSetting setting)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = UnitOfWork.CreateQueryBuilder();

                qb.Append(@"update AppSettings set Value = @Value where Id = @Id");

                qb.AddParams(setting);

                var affectedRowsCount = await qb.ExecuteAsync().ConfigureAwait(false);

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
