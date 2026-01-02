using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.Auth;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Users.Auth
{
    public class AuthV1Service : MdmV1Service<IMdmUnitOfWork>, IAuthV1Service
    {
        private readonly IUserV1Repository _repoUsers;
        private readonly IAuthV1Repository _repoAuth;
        private readonly IOperatorV1Repository _repoOperators;

        public AuthV1Service(IUserV1Repository repoUsers, IAuthV1Repository repoAuth, IOperatorV1Repository repoOperators)
        {
            _repoUsers = repoUsers;
            _repoAuth = repoAuth;
            _repoOperators = repoOperators;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoUsers.UnitOfWork = UnitOfWork;
            _repoAuth.UnitOfWork = UnitOfWork;
            _repoOperators.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDto> LoadForApi(string token, TrnSearchSettingsV1 settings)
        {
            try
            {
                LoggedUserV1 item = Load(token);

                switch (item.Status.Value)
                {
                    case TrnUserStatus.Disabled:
                        {
                            var errorMessage = UnitOfWork.Resources.GetResource("AccountDisabledForApplication", UnitOfWork.Context.User.GetCultureInfo());
                            throw new TrnUnauthorizedResourceException(UnitOfWork.Resources, errorMessage, errorMessage);
                        }

                    default:
                        {
                            item.LastAccessDate = DateTime.Now;
                            _repoUsers.UpdateLastAccessInfo(item.Id, DateTime.Now);
                        }
                        break;
                }

                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private LoggedUserV1 Load(string token)
        {
            try
            {
                if (token.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Token);

                TokenInfoResultV1 tokenInfoResult = _repoAuth.LoadTokenInfo(token);

                if (tokenInfoResult == null || !tokenInfoResult.IsValid)
                {
                    throw new TrnUnauthorizeException(UnitOfWork.Resources, $"Code:{tokenInfoResult?.Code}, Description:{tokenInfoResult?.Description}");
                }

                string operatorCode = tokenInfoResult.OperatorCode;

                if (operatorCode.IsNullOrWhiteSpace())
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.OperatorId.ToKvp(operatorCode));

                LoggedUserV1 user = _repoUsers.LoadLoggedUser(operatorCode);

                if (user == null)
                    throw new TrnUnauthorizeException(UnitOfWork.Resources, $"Invalid operator with code:{operatorCode}");

                user.Token = token;
                user.UserName = tokenInfoResult.UserName;
                user.Email = tokenInfoResult.Email;

                user.Operators = _repoOperators.SearchByUser(user.Id);

                return user;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDto> LoginForApi(LoginInfoV1 loginInfo)
        {
            try
            {
                LoggedUserV1 item = Login(loginInfo);
                TrnDto dto = item.FilterProperties(UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void ValidateRequest(LoginInfoV1 loginInfo)
        {
            if (loginInfo == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.LoginInfo);

            if (loginInfo.UserName.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.UserName);

            if (loginInfo.Password.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Password);

            if (loginInfo.Application.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Application);

            if (!loginInfo.AuthenticationKind.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AuthenticationKind);
        }

        private LoggedUserV1 Login(LoginInfoV1 loginInfo)
        {
            try
            {
                ValidateRequest(loginInfo);

                LoginResultV1 loginResult = _repoAuth.Login(loginInfo);

                if (loginResult == null || !loginResult.IsValid)
                {
                    throw new TrnUnauthorizeException(UnitOfWork.Resources, $"Code:{loginResult?.Code}, Description:{loginResult?.Description}");
                }

                LoggedUserV1 loggedUser = Load(loginResult.Token);
                return loggedUser;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, EipLogTags.AuthModule);
                throw;
            }
        }

        public TrnDataOutcome<TrnDto> ApplicationLoginForApi(LoginInfoV1 loginInfo)
        {
            try
            {
                LoggedApplicationV1 item = ApplicationLogin(loginInfo);
                TrnDto dto = item.FilterProperties(UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private LoggedApplicationV1 ApplicationLogin(LoginInfoV1 loginInfo)
        {
            try
            {
                ValidateRequest(loginInfo);

                LoginResultV1 loginResult = _repoAuth.Login(loginInfo);

                if (loginResult == null || !loginResult.IsValid)
                {
                    string message = $"{loginResult?.Description}";
                    throw new TrnUnauthorizeException(UnitOfWork.Resources, $"Code:{loginResult?.Code}, Description:{loginResult?.Description}", message);
                }

                var loggedApplication = new LoggedApplicationV1
                {
                    Token = loginResult.Token
                };

                return loggedApplication;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, EipLogTags.AuthModule);
                throw;
            }
        }

        public TrnDataOutcome<TrnDto> LogoutForApi(string token)
        {
            try
            {
                Logout(token);
                TrnDto dto = new TrnDto();
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void Logout(string token)
        {
            try
            {
                if (token.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Token);

                LogoutResultV1 logoutResult = _repoAuth.Logout(token);

                if (logoutResult == null || !logoutResult.IsValid)
                {
                    throw new TrnUnauthorizeException(UnitOfWork.Resources, $"Code:{logoutResult?.Code}, Description:{logoutResult?.Description}");
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public string GetEipAuthToken(EipAuthenticationConfigurationV1 eipAuthParameters)
        {
            try
            {
                string token = _repoAuth.GetTokenFromApplicationLogin(eipAuthParameters);

                if (token.IsNullOrWhiteSpace())
                    throw new TrnUnauthorizeException(UnitOfWork.Resources, "Unable to retrieve EIP.AUTH Token for application login");

                return token;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}