using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.Data;
using TammMobile.Core.Data.Repositories.MdmWebApi;
using TammMobile.Core.Services.Configuration;
using TammMobile.Core.Services.Db;
using TammMobile.Core.Services.Tsm;
using TammMobile.Core.Services.Web;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.Users;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace TammMobile.Core.Security
{
    public interface ILoginUnitOfWork : IConfigurationUnitOfWork
    {
        Task<TrnTaskOutcome<ITrnMobileUser>> LoginAsync(string userName, string password, string companyId, TrnAuthenticationKind authenticationKind, CancellationToken cancellationToken);

        Task<TrnTaskOutcome<ITrnMobileUser>> LoginAsync(string userName, string password, string companyId, TrnAuthenticationKind authenticationKind,
                                                        ITrnNavigationService navigationService, CancellationToken cancellationToken);
        void Logout();

        Task<IEnumerable<DbCompany>> SearchCompaniesAsync(CancellationToken cancellationToken);
    }

    [TrnDIRegisterService(typeof(ILoginUnitOfWork), Lifetime = ServiceLifetime.Transient)]
    public class LoginUnitOfWork : ConfigurationUnitOfWork, ILoginUnitOfWork
    {
        public LoginUnitOfWork(ITMDI<IDbService> svcDb,
                                ITMDI<ITsmService> svcTsm,
                                ITMDI<IMdmWebApiService> svcMdmWebApi,
                                ITMDI<ISecureStorageRepository> repoSecureStorage)
            : base(svcDb, svcTsm, svcMdmWebApi, repoSecureStorage)
        {
        }

        public Task<TrnTaskOutcome<ITrnMobileUser>> LoginAsync(string userName, string password, string companyId, TrnAuthenticationKind authenticationKind, CancellationToken cancellationToken)
        {
            return LoginAsync(userName, password, companyId, authenticationKind, null, cancellationToken);
        }

        public async Task<TrnTaskOutcome<ITrnMobileUser>> LoginAsync(string userName, string password, string companyId, TrnAuthenticationKind authenticationKind,
                                                                        ITrnNavigationService navigationService, CancellationToken cancellationToken)
        {
            Logout();

            TrnTaskOutcome<ITrnMobileUser> outcome;

            using (var taskLogin = new LoginTask(userName, password, companyId, authenticationKind, this))
            {
                if (navigationService is not null)
                {
                    outcome = await navigationService.ShowProgressAsync(taskLogin, this).ConfigureAwait(false);
                }
                else
                {
                    outcome = await taskLogin.RunOnThreadPoolAsync().ConfigureAwait(false);
                }
            }

            if (outcome.IsSuccess)
            {
                CleanupLogFilesIfNeeded();
            }
            else
            {
                Logout();
            }

            return outcome;
        }

        private void CleanupLogFilesIfNeeded()
        {
            var svcAppOptions = Context.Application.Options;
            var svcFileStorageOptions = Context.Application.FileStorageOptions;
            var rolloverDaysOption = Context.Application.SoftwareOptions.Find(Context.User.CompanyId, MdmSwSettingConstants.TammMobileParamCodeForLogRollover);

            var rolloverDays = rolloverDaysOption?.Value.TryParseAsUInt();
            if (rolloverDays > 0)
            {
                var lastDateToKeep = DateTime.Today.AddDays(-(rolloverDays.Value - 1));
                Context.Application.PlatformService.DeleteLogFilesOlderThan(svcAppOptions.GetOptions(), svcFileStorageOptions.GetOptions(), lastDateToKeep, Context.Logger);
            }
        }

        public void Logout()
        {
            try
            {
                Context.User.Clear();
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
                throw;
            }
        }

        public async Task<IEnumerable<DbCompany>> SearchCompaniesAsync(CancellationToken cancellationToken)
        {
            using (HoldConnection())
            {
                var outcome = await DbService.SearchCompaniesAsync(cancellationToken).ConfigureAwait(false);
                return outcome;
            }
        }
    }
}