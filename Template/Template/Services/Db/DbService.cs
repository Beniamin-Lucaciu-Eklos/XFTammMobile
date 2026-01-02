using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Template.Data;
using Terranova.CrossPlatform.Mobile.Template.Model;
using Terranova.CrossPlatform.Mobile.Template.Services.Db;
using Terranova.CrossPlatform.Mobile.Template.UnitsOfWork;

namespace Terranova.CrossPlatform.Mobile.Template
{
    public interface IDbService : ITemplateService
    {
        Task LoadAndConsolidateConfigurationAsync();

        Task<IEnumerable<DbAppSetting>> SearchAppSettingsAsync(params string[] parameters);
        Task<DbAppSetting> SaveAppSettingAsync(string id, string value);
        Task FillConfigurationAsync(ITemplateAppConfiguration configuration);
        Task<ITemplateAppConfiguration> SaveConfigurationAsync(ITemplateAppConfiguration configurationData);
    }

    public class DbService : TemplateService, IDbService
    {
        private readonly Lazy<IAppSettingsRepository> _repoAppSettings;
        private readonly Lazy<IDbSchemaRepository> _repoDbSchema;
        public DbService(ITrnDIFactory<IAppSettingsRepository, ITemplateUnitOfWork> repoAppSettings, ITrnDIFactory<IDbSchemaRepository, ITemplateUnitOfWork> repoDbSchema)
        {
            _repoAppSettings = repoAppSettings.CreateLazy(() => UnitOfWork);
            _repoDbSchema = repoDbSchema.CreateLazy(() => UnitOfWork);
        }


        public async Task FillConfigurationAsync(ITemplateAppConfiguration configuration)
        {
            throw new NotImplementedException();
        }

        public async Task LoadAndConsolidateConfigurationAsync()
        {
            try
            {
                try
                {
                    await FillConfigurationAsync(UnitOfWork.Context.Configuration).ConfigureAwait(false);

                 
                    await UnitOfWork.AcquireAndNormalizeUserAsync(UnitOfWork.Context.User).ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    var sqliteException = ex as Microsoft.Data.Sqlite.SqliteException;
                    if (sqliteException?.ErrorCode != -2147467259)
                        throw;
                    //nothing to do here
                }

                UnitOfWork.Context.Configuration.DatabaseVersion = await _repoDbSchema.Value.UpgradeDatabaseAsync().ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public async Task<DbAppSetting> SaveAppSettingAsync(string id, string value)
        {
            throw new NotImplementedException();
        }

        public async Task<ITemplateAppConfiguration> SaveConfigurationAsync(ITemplateAppConfiguration configurationData)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<DbAppSetting>> SearchAppSettingsAsync(params string[] parameters)
        {
            throw new NotImplementedException();
        }
    }
}