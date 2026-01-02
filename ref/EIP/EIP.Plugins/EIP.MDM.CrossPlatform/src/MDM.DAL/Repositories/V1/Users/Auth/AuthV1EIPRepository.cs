using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Invoke.WSAUTHFrontend;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.Auth;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Users.Auth
{
    public class AuthV1EIPRepository : MdmV1DbRepository<IMdmUnitOfWork>, IAuthV1Repository
    {
        public TokenInfoResultV1 LoadTokenInfo(string token)
        {
            try
            {
                Invoke.WSAUTHFrontend.OutcomeToken tokenInfoResult = Model.Auth.AuthLogic.AuthInvoke(o => o.TokenInfo(token));

                return new TokenInfoResultV1()
                {
                    IsValid = tokenInfoResult.IsValid,
                    Code = tokenInfoResult.Code,
                    Description = tokenInfoResult.Description,
                    OperatorCode = tokenInfoResult.Info?.UserCode,
                    Email = tokenInfoResult.Info?.UserMail,
                    UserName = tokenInfoResult.Info?.AuthenticateUsername,
                };
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public LoginResultV1 Login(LoginInfoV1 loginInfo)
        {
            try
            {
                Invoke.WSAUTHFrontend.AuthenticationType authType = AuthV1EIPMappingHelper.MapAuthenticationType(loginInfo.AuthenticationKind.Value);

                Invoke.WSAUTHFrontend.OutcomeLogin loginResult = Model.Auth.AuthLogic.AuthInvoke(
                    o => o.Login(Model.Common.EIPEnvironment.Environment.CentralizedAuthentication.Mode, loginInfo.Application, null, authType, loginInfo.UserName, loginInfo.Password, null)
                );

                return new LoginResultV1()
                {
                    IsValid = loginResult.IsValid,
                    Code = loginResult.Code,
                    Description = loginResult.Description,
                    Token = loginResult.Token
                };
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, EipLogTags.AuthModule);
                throw;
            }
        }

        public string GetTokenFromApplicationLogin(EipAuthenticationConfigurationV1 eipAuthParameters)
        {
            try
            {
                //DISPOSING Hardcoded?
                LoginInfoV1 loginInfo = new LoginInfoV1()
                {
                    Application = "@AMM",
                    UserName = eipAuthParameters.Username,
                    Password = eipAuthParameters.Password,
                    AuthenticationKind = eipAuthParameters.AuthenticationKind
                };

                var loginResult = Login(loginInfo);

                if (loginResult == null || !loginResult.IsValid)
                {
                    UnitOfWork.Logger.WriteError($"GetTokenFromApplicationLogin: failed to Login! Code:{loginResult?.Code}, Description:{loginResult?.Description}");
                    return null;
                }

                return loginResult.Token;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public LogoutResultV1 Logout(string token)
        {
            try
            {
                Invoke.WSAUTHFrontend.OutcomeLogout eipLogoutResult = Model.Auth.AuthLogic.AuthInvoke(
                    o => o.Logout(token)
                );

                return new LogoutResultV1()
                {
                    IsValid = eipLogoutResult.IsValid,
                    Code = eipLogoutResult.Code,
                    Description = eipLogoutResult.Description
                };
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<TrnAuthenticationKind> GetAllowedAuthentications(string token)
        {
            try
            {
                OutcomeActive outcomeActive = Model.Auth.AuthLogic.AuthInvoke(o => o.AuthenticationActive(token));

                var allowedAuthentications = outcomeActive.AuthenticationTypes.Where(x => AuthV1EIPMappingHelper.KnownEipAuthAuthentications.Contains(x)).Select(y => AuthV1EIPMappingHelper.MapAuthenticationType(y)).ToList();
                return allowedAuthentications;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private OutcomeInfo GetUserInfo(string token, string usercode)
        {
            try
            {
                OutcomeInfo outcomeInfo = Model.Auth.AuthLogic.AuthInvoke(o => o.UserInfo(token, usercode));

                return outcomeInfo;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private AuthInfoOutcomeV1 GetAuthInfo(string token, string usercode)
        {
            try
            {
                var outcomeInfo = GetUserInfo(token, usercode);

                return AuthV1EIPMappingHelper.MapAuthInfoV1(outcomeInfo, UnitOfWork.Context);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public AuthInfoV1 LoadAuthInfoByEmail(string token, string email)
        {
            try
            {
                string userCode = FindUserCode(token, email);
                var authInfo = LoadAuthInfo(token, userCode);
                return authInfo;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public AuthInfoV1 LoadAuthInfo(string token, string userCode)
        {
            try
            {
                TrnEnumCollection<TrnAuthenticationKind> allowedAuthentications = null;
                TrnEnumCollection<TrnAuthenticationKind> authentications = null;
                string username = null;
                string email = null;

                if (!userCode.IsNullOrWhiteSpace())
                {
                    var authInfoOutcome = GetAuthInfo(token, userCode);
                    if (authInfoOutcome.IsValid)
                    {
                        authentications = authInfoOutcome.AuthInfo.AuthenticationKinds;
                        username = authInfoOutcome.AuthInfo.UserName;
                        email = authInfoOutcome.AuthInfo.Email;
                    }
                    else
                    {
                        UnitOfWork.Logger.WriteError($"Invalid auth info for user code: {userCode} . EIP.AUTH details: {authInfoOutcome.Code}-{authInfoOutcome.Description}-{authInfoOutcome.Detail}", EipLogTags.AuthModule);
                    }
                }

                var allowedAuthenticationItems = GetAllowedAuthentications(token);
                allowedAuthentications = new TrnEnumCollection<TrnAuthenticationKind>(UnitOfWork.Context, allowedAuthenticationItems?.ToArray());

                return new AuthInfoV1
                {
                    Email = email,
                    InternalId = userCode,
                    AllowedAuthenticationKinds = allowedAuthentications,
                    AuthenticationKinds = authentications,
                    UserName = username,
                };
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public bool IsFormAuthenticationActive(string token)
        {
            try
            {
                return GetAllowedAuthentications(token).Contains(TrnAuthenticationKind.Form);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public bool IsFormAuthenticationActiveForUser(string token, string usercode, ref string username)
        {
            try
            {
                OutcomeInfo outcomeInfo = GetUserInfo(token, usercode);

                Dictionary<AuthenticationType, string> validAUTH = outcomeInfo.User.Locations.Where(x => x.IsActive).ToDictionary(x => x.Authentication, x => x.Username);

                username = validAUTH.Keys.Contains(AuthenticationType.Form) ? validAUTH[AuthenticationType.Form] : string.Empty;

                return validAUTH.Keys.Contains(AuthenticationType.Form);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public UserChangeUserNameOutcomeV1 ChangeUserName(string token, string usercode, string username)
        {
            try
            {
                OutcomeUsername outcomeUsername = Model.Auth.AuthLogic.AuthInvoke(o => o.UserChangeUsername(token, usercode, username));

                var outcome = new UserChangeUserNameOutcomeV1()
                {
                    Code = outcomeUsername.Code,
                    Description = outcomeUsername.Description,
                    Detail = outcomeUsername.Detail,
                    IsValid = outcomeUsername.IsValid,
                    NewUserName = username
                };
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public UserChangePasswordOutcomeV1 ChangePassword(string token, string usercode, string currentPassword, string newPassword)
        {
            try
            {
                OutcomePassword outcomePassword = Model.Auth.AuthLogic.AuthInvoke(o => o.UserChangePassword(token, usercode, currentPassword, newPassword));

                var outcome = new UserChangePasswordOutcomeV1()
                {
                    Code = outcomePassword.Code,
                    Description = outcomePassword.Description,
                    Detail = outcomePassword.Detail,
                    IsValid = outcomePassword.IsValid,
                    NewPassword = outcomePassword.IsValid ? newPassword : currentPassword
                };
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public string FindUserCode(string token, string email)
        {
            try
            {
                OutcomeFind outcomeFind = Model.Auth.AuthLogic.AuthInvoke(o => o.UserFind(token, email));

                return outcomeFind.UserCode;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public RegisterUserOutcomeV1 RegisterUser(string token, string email, string username, string urlReturn)
        {
            try
            {
                OutcomeRegister outcomeRegister = Model.Auth.AuthLogic.AuthInvoke(o => o.UserRegister(token, email, username, urlReturn));

                var outcome = new RegisterUserOutcomeV1()
                {
                    InternalId = outcomeRegister.UserCode,
                    Code = outcomeRegister.Code,
                    Description = outcomeRegister.Description,
                    Detail = outcomeRegister.Detail,
                    IsValid = outcomeRegister.IsValid
                };
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public RestoreUserPasswordOutcomeV1 RestoreUserPassword(string token, string userCode, string urlReturn)
        {
            try
            {
                OutcomeRestore eipOutcome = Model.Auth.AuthLogic.AuthInvoke(o => o.UserRestorePassword(token, userCode, urlReturn));

                var outcome = new RestoreUserPasswordOutcomeV1()
                {
                    Code = eipOutcome.Code,
                    Description = eipOutcome.Description,
                    Detail = eipOutcome.Detail,
                    IsValid = eipOutcome.IsValid
                };
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Unable to restore password (Token = {token} , UserCode = {userCode}) on EIP Auth", EipLogTags.AuthModule);
                throw;
            }
        }
    }
}