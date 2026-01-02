using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.App;
using TammMobile.Core.Data;
using TammMobile.Core.Data.Repositories.MdmWebApi;
using TammMobile.Core.Services.Db;
using TammMobile.Core.Services.Tsm;
using TammMobile.Core.Services.Web;
using TammMobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Mobile.Core.Navigation;

namespace TammMobile.Core.Services.Configuration
{
    public partial interface IConfigurationUnitOfWork : ITMUnitOfWork
    {
        Task<DbAppSetting> SearchAppSettingAsync(string parameter, CancellationToken cancellationToken);

        Task<IEnumerable<DbAppSetting>> SearchAppSettingsAsync(List<string> parameters, CancellationToken cancellationToken);

        Task LoadAndConsolidateAppSettingsAsync(CancellationToken cancellationToken);

        Task SaveAppSettingsAsync(TMAppOptions settings, CancellationToken cancellationToken);

        Task<ConfigurationCheckResult> CheckConfigurationAsync(ConfigurationCheckModes mode, CancellationToken cancellationToken);

        Task<TrnTaskOutcome<bool>> SynchronizeWithMdmAsync(ITrnNavigationService navigationService);

        Task<DbCompany> LoadCompanyByExternalIdAsync(string externalId, CancellationToken cancellationToken);

        Task<DbUser> LoadUserAsync(string userName, string companyId, CancellationToken cancellationToken);
    }

    [TrnDIRegisterService(typeof(IConfigurationUnitOfWork), Lifetime = ServiceLifetime.Transient)]
    public partial class ConfigurationUnitOfWork : TMUnitOfWork, IConfigurationUnitOfWork
    {
        public ConfigurationUnitOfWork(ITMDI<IDbService> svcDb,
                                        ITMDI<ITsmService> svcTsm,
                                        ITMDI<IMdmWebApiService> svcMdmWebApi,
                                        ITMDI<ISecureStorageRepository> repoSecureStorage)
            : base(svcDb, svcTsm, svcMdmWebApi, repoSecureStorage)
        {
        }

        public async Task LoadAndConsolidateAppSettingsAsync(CancellationToken cancellationToken)
        {
            try
            {
                using (HoldConnection())
                {
                    await DbService.LoadAndConsolidateAppSettingsAsync(cancellationToken).ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
                throw;
            }
        }

        public async Task SaveAppSettingsAsync(TMAppOptions settings, CancellationToken cancellationToken)
        {
            try
            {
                using (HoldConnection())
                {
                    await DbService.SaveAppSettingsAsync(settings, cancellationToken).ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
                throw;
            }
        }

        public async Task<ConfigurationCheckResult> CheckConfigurationAsync(ConfigurationCheckModes mode, CancellationToken cancellationToken)
        {
            using (HoldConnection())
            {
                var checker = new ConfigurationChecker(Context.Application.Options, this);
                var result = await checker.DoItAsync(mode, cancellationToken).ConfigureAwait(false);
                return result;
            }
        }

        public async Task<DbCompany> LoadCompanyByExternalIdAsync(string externalId, CancellationToken cancellationToken)
        {
            try
            {
                using (HoldConnection())
                {
                    var outcome = await DbService.LoadCompanyByExternalIdAsync(externalId, cancellationToken).ConfigureAwait(false);
                    return outcome;
                }
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
                throw;
            }
        }

        public async Task<DbUser> LoadUserAsync(string userName, string companyId, CancellationToken cancellationToken)
        {
            try
            {
                using (HoldConnection())
                {
                    var outcome = await DbService.LoadUserAsync(userName, companyId, cancellationToken).ConfigureAwait(false);
                    return outcome;
                }
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
                throw;
            }
        }

        public async Task<DbAppSetting> SearchAppSettingAsync(string parameter, CancellationToken cancellationToken)
        {
            try
            {
                using (HoldConnection())
                {
                    var appSettings = await DbService.SearchAppSettingAsync(parameter, cancellationToken).ConfigureAwait(false);
                    return appSettings;
                }
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
                throw;
            }
        }

        public async Task<IEnumerable<DbAppSetting>> SearchAppSettingsAsync(List<string> parameters, CancellationToken cancellationToken)
        {
            try
            {
                using (HoldConnection())
                {
                    var appSettings = await DbService.SearchAppSettingsAsync(parameters, cancellationToken).ConfigureAwait(false);
                    return appSettings;
                }
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
                throw;
            }
        }

        public Task<TrnTaskOutcome<bool>> SynchronizeWithMdmAsync(ITrnNavigationService dialog)
        {
            return dialog.ShowProgressAsync(new SynchronizeWithMdmServiceTask(this), this);
        }
    }
}