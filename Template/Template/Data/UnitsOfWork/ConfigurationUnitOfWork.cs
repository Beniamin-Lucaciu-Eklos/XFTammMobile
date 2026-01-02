using System;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Template.Data;

namespace Terranova.CrossPlatform.Mobile.Template.UnitsOfWork
{
    public interface IConfigurationUnitOfWork : ITemplateUnitOfWork
    {

        Task LoadAndConsolidateConfigurationAsync();

        Task SaveConfigurationAsync(ITemplateAppConfiguration configurationData);

    }

    public class ConfigurationUnitOfWork : TemplateUnitOfWork, IConfigurationUnitOfWork
    {
        public ConfigurationUnitOfWork(ITemplateContext context,
                                        ITrnDIFactory<IDbService, ITemplateUnitOfWork> svcDb,
                                        ITrnDIFactory<ISecureStorageRepository, ITemplateUnitOfWork> repoSecureStorage)
            : base(context, svcDb, repoSecureStorage)
        {

        }

        public async Task LoadAndConsolidateConfigurationAsync()
        {
            try
            {
                using (HoldConnection())
                {
                     await DbService.LoadAndConsolidateConfigurationAsync().ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
                throw;
            }
        }

        public async Task SaveConfigurationAsync(ITemplateAppConfiguration configurationData)
        {
            try
            {
                using (HoldConnection())
                {
                    await DbService.SaveConfigurationAsync(configurationData).ConfigureAwait(false);
                    await AcquireAndNormalizeUserAsync(Context.User).ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
                throw;
            }
        }


    }
}