using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.Diagnostics;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Web;
using Terranova.CrossPlatform.Mobile.Core.Users;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.Auth;

namespace TammMobile.Core.Security
{
    public class LoginTask : TrnTask<ITrnMobileUser>
    {
        private readonly string _userName;
        private readonly string _password;
        private readonly string _companyId;
        private readonly TrnAuthenticationKind _authenticationKind;
        private readonly ILoginUnitOfWork _uow;

        public LoginTask(string userName, string password, string companyId, TrnAuthenticationKind authenticationKind, ILoginUnitOfWork uow)
            : base("General_Synchronization".GetClientResource(), uow.Logger)
        {
            _userName = userName;
            _password = password;
            _companyId = companyId;
            _authenticationKind = authenticationKind;
            _uow = uow;
            CanCancel = false;
        }

        protected override async Task<TrnTaskOutcome<ITrnMobileUser>> DoWorkAsync()
        {
            TrnTaskOutcome<ITrnMobileUser> outcome;
            try
            {
                outcome = await LoginAsync(CancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                outcome = new TrnTaskOutcome<ITrnMobileUser>(ex);
            }

            return outcome;
        }

        //TMBL App Login Task
        private async Task<TrnTaskOutcome<ITrnMobileUser>> LoginAsync(CancellationToken cancellationToken)
        {
            ThrowIfCanceled();

            bool loginOnlineSucceeded = false;
            TrnHttpClientOutcome<LoggedUserV1> outcome;

            outcome = await _uow.MdmWebApiService.PerformWebApiCall((repowebApi, ct) =>
                        repowebApi.LoginAsync(_userName, _password, _authenticationKind, ct), cancellationToken).ConfigureAwait(false);

            ThrowIfCanceled();

            if (outcome.HasResponse)
            {
                if (outcome.IsSuccess)
                {
                    var mdmOpe = outcome.Outcome.Data.Operators?.FirstOrDefault(x => x.Company.Id == _companyId);

                    if (mdmOpe is null)
                        return new TrnTaskOutcome<ITrnMobileUser>(new CompanyNotAllowedToUserException("General_MessageCompanyNotAllowedToUser".GetClientResource()));
                    else
                    {
                        try
                        {
                            _uow.Context.User.Clear();
                            _uow.Context.User.Name = _userName;
                            _uow.Context.User.Password = _password;
                            _uow.Context.User.LanguageTag = outcome.Outcome.Data.Language?.Value?.ToLanguageTag() ?? TMContext.DefaultUserLanguage.ToLanguageTag();
                            _uow.Context.User.Token = outcome.Outcome.Data.Token;

                            TrnHttpClientOutcome<TammMobileProfileV1> mdmOutcomeProfile = null;
                            TrnHttpClientOutcome<List<SwSettingV1>> mdmOutcomeSwSettings = null;
                            TrnHttpClientOutcome<List<HesPluginMainInfoV1>> mdmOutcomeHesPlugins = null;

                            bool isSuccess = false;

                            await this.InvokeSafeAsync(async () =>
                            {
                                mdmOutcomeProfile = await _uow.MdmWebApiService.PerformWebApiCallOrLogout((repowebApi, ct) =>
                                                    repowebApi.LoadMdmProfileAsync(mdmOpe.SwProfile.Id, ct), cancellationToken);
                                isSuccess = mdmOutcomeProfile.IsSuccess;
                            },
                                ex => isSuccess = false)
                            .ConfigureAwait(false);

                            if (isSuccess)
                            {
                                await this.InvokeSafeAsync(async () =>
                                {
                                    mdmOutcomeSwSettings = await _uow.MdmWebApiService.PerformWebApiCallOrLogout((repowebApi, ct) =>
                                                            repowebApi.SearchMdmSwSettingsAsync(_uow.Context.Application.Options.WfmId, ct),cancellationToken);
                                    isSuccess = mdmOutcomeSwSettings.IsSuccess;
                                },
                                ex => isSuccess = false)
                            .ConfigureAwait(false);
                            }

                            if (isSuccess)
                            {
                                await this.InvokeSafeAsync(async () =>
                                {
                                    mdmOutcomeHesPlugins = await _uow.MdmWebApiService.PerformWebApiCallOrLogout((repowebApi, ct) =>
                                                            repowebApi.SearchHesPlugins(_companyId, ct), cancellationToken).ConfigureAwait(false);
                                    isSuccess = mdmOutcomeHesPlugins.IsSuccess;
                                },
                                    ex => isSuccess = false)
                                .ConfigureAwait(false);
                            }

                            if (isSuccess)
                            {
                                using (_uow.HoldConnection())
                                {
                                    await _uow.TransactionalAsync(async inTransaction =>
                                    {
                                        await _uow.DbService.InsertOrUpdateLoggedUserAsync(_userName, _password, _companyId, _authenticationKind, outcome.Outcome.Data, cancellationToken)
                                                .ConfigureAwait(false);

                                        await _uow.DbService.SyncProfileFeaturesAsync(mdmOutcomeProfile.Outcome.Data.Id, mdmOutcomeProfile.Outcome.Data.SwFeatures, cancellationToken)
                                        .ConfigureAwait(false);

                                        await _uow.DbService.SyncMdmSwSettingsV1ItemsAsync(mdmOutcomeSwSettings.Outcome.Data, cancellationToken)
                                        .ConfigureAwait(false);

                                        var hesPluginV1s = mdmOutcomeHesPlugins.Outcome.Data;
                                        await _uow.DbService.SaveHesPluginV1sAsync(hesPluginV1s, _companyId, cancellationToken);
                                    });

                                    await _uow.LoadAndConsolidateAppSettingsAsync(cancellationToken);
                                }
                                loginOnlineSucceeded = true;
                            }
                        }
                        catch (Exception ex)
                        {
                            _ = ex;
                            throw;
                        }
                        finally
                        {
                            _uow.Context.User.Clear();
                        }
                    }
                }
                else
                {
                    return new TrnTaskOutcome<ITrnMobileUser>(outcome.ErrorOutcome.ToHttpClientException());
                }

                var loginOnlineResult = loginOnlineSucceeded ? TrnLogEntryResult.Success : TrnLogEntryResult.Fail;
                _uow.Logger.WriteEntry(TMLogTag.Login, null, loginOnlineResult, "Online login");
            }

            using (_uow.HoldConnection())
            {
                var loginOutcome = await TryOfflineLoginAsync(outcome.Outcome?.Data?.Token, cancellationToken).ConfigureAwait(false);

                if (loginOutcome.IsSuccess)
                {
                    loginOutcome.Outcome.IsLoggedOffline = !loginOnlineSucceeded;

                    await AcquireAndNormalizeUserAsync(loginOutcome.Outcome, cancellationToken).ConfigureAwait(false);
                }

                return loginOutcome;
            }
        }

        private async Task<TrnTaskOutcome<ITrnMobileUser>> TryOfflineLoginAsync(string token, CancellationToken cancellationToken)
        {
            ThrowIfCanceled();

            var dbUser = await _uow.DbService.LoadUserAsync(_userName, _companyId, cancellationToken).ConfigureAwait(false);

            if (dbUser is null || dbUser.Password != _password.EncryptPasswordForDatabase())
            {
                return new TrnTaskOutcome<ITrnMobileUser>(new UnauthorizedAccessException("General_IncorrectCredentials".GetClientResource()));
            }
            else
            {
                ThrowIfCanceled();

                var userOperators = await _uow.DbService.SearchUserOperatorsAsync(dbUser.Id, cancellationToken).ConfigureAwait(false);
                if (userOperators is null)
                    return new TrnTaskOutcome<ITrnMobileUser>(new UnauthorizedAccessException());

                List<string> operatorIdItems = new List<string>();
                foreach (var item in userOperators)
                    operatorIdItems.Add(item.OperatorId);

                ThrowIfCanceled();

                var dbOperator = await _uow.DbService.LoadOperatorByCompanyAsync(_companyId, operatorIdItems, cancellationToken).ConfigureAwait(false);
                if (dbOperator is null)
                    return new TrnTaskOutcome<ITrnMobileUser>(new CompanyNotAllowedToUserException("General_MessageCompanyNotAllowedToUser".GetClientResource()));

                var swFeatureCodes = await _uow.DbService.GetSwFeatureCodesAsync(dbOperator.ProfileId, cancellationToken).ConfigureAwait(false);

                var user = new TrnMobileUser()
                {
                    OperatorId = dbOperator.Id,
                    CompanyId = dbOperator.CompanyId,
                    Name = _userName,
                    Password = _password,
                    Description = dbOperator.Description,
                    Email = dbOperator.EMail,
                    LanguageTag = dbOperator.Language,
                    Company = dbOperator.CompanyName,
                    AuthenticationKind = _authenticationKind,
                    Token = token,
                    ProfileId = dbOperator.ProfileId
                };

                user.SwFeatureCodes.ClearAndAdd(swFeatureCodes.ToArray());

                user.IsLoggedIn = true;

                return new TrnTaskOutcome<ITrnMobileUser>(user);
            }
        }

        public async Task AcquireAndNormalizeUserAsync(ITrnMobileUser user, CancellationToken cancellationToken)
        {
            var context = _uow.Context;

            context.User.Acquire(user);
            context.User.EipMode = context.Application.Options.EipMode;

            TrnLanguage defaultLanguage = TMContext.DefaultUserLanguage;

            string currentUserLanguageTag = context.User.LanguageTag;

            TrnLanguage userLanguage = context.User.LanguageTag.ToTrnLanguageOrDefault() ?? defaultLanguage;

            var softwareOptions = context.Application.SoftwareOptions;

            string userLanguageTag;

            switch (userLanguage)
            {
                case TrnLanguage.EN:
                    {
                        userLanguageTag = softwareOptions.IsEnabled(user.CompanyId, MdmSwSettingConstants.TammMobileModuleCodeForEnglishLanguage)
                                            ? TrnLanguage.EN.ToLanguageTag()
                                            : defaultLanguage.ToLanguageTag();
                    }
                    break;

                default:
                    userLanguageTag = defaultLanguage.ToLanguageTag();
                    break;
            }

            context.User.LanguageTag = userLanguageTag;

            userLanguageTag.SetAsAppDomainCultures();

            await _uow.DbService.SaveLastUserLoginAsync(user, cancellationToken).ConfigureAwait(false);
        }
    }
}