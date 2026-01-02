using NSwag.Annotations;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.Auth;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Auth
{
    [SwaggerTag("AuthV1", AddToDocument = true, Description = "Authentication. Needed to interact with all Web Api inheriting from MdmAuthorizedController.")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "auth", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class AuthV1Controller : MdmUnauthorizedController<IAuthV1UnitOfWork>
    {
        public AuthV1Controller()
            : this(null)
        {
        }

        public AuthV1Controller(IAuthV1UnitOfWork uow)
            : base(uow)
        {
        }

        public override IAuthV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetAuthV1UnitOfWork(context);
        }

        /// <summary>
        /// Performs login to TAMM API via AUTH (Terranova EIP centralized authentication system plugin).
        /// Currently, Form Authentication mode only is supported (no Active Directory nor LDAP).
        /// Mainly used to get authentication token. 
        /// </summary>
        /// <param name="loginInfo">Login info</param>
        /// <returns>The logged user info</returns>
        [Route("login")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<LoggedUserV1>))]
        public TrnWebApiResult Login(LoginInfoV1 loginInfo)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var outcome = UnitOfWork.AuthV1Service.LoginForApi(loginInfo);
                    return outcome;
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return InternalErrorResult(ex);
            }
        }

        /// <summary>
        /// Performs login to AUTH (Terranova EIP centralized authentication system plugin).
        /// Used to get authentication token. 
        /// </summary>
        /// <param name="loginInfo">Login info</param>
        /// <returns>The logged user info</returns>
        [Route("applicationlogin")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<LoggedApplicationV1>))]
        public TrnWebApiResult ApplicationLogin(LoginInfoV1 loginInfo)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var outcome = UnitOfWork.AuthV1Service.ApplicationLoginForApi(loginInfo);
                    return outcome;
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return InternalErrorResult(ex);
            }
        }

        /// <summary>
        /// Performs logout by deleting the token on AUTH (Terranova EIP centralized authentication system plugin).
        /// Token won't be re-usable.
        /// </summary>
        /// <param name="token">The authentication token</param>
        /// <returns>Just the HTTP result code</returns>
        [Route("users/logout")]
        [HttpDelete]
        [SwaggerResponse(typeof(void))]
        public TrnWebApiResult Logout([FromUri] string token)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var outcome = UnitOfWork.AuthV1Service.LogoutForApi(token);
                    return outcome;
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return InternalErrorResult(ex);
            }
        }

        /// <summary>
        /// Load info for a logged user
        /// </summary>
        /// <param name="token">The authentication token</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>See <see cref="LoggedUserV1"/></returns>
        [Route("users")]
        [HttpGet]
        [SwaggerResponse(typeof(LoggedUserV1))]
        public TrnWebApiResult Load([FromUri] string token, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var outcome = UnitOfWork.AuthV1Service.LoadForApi(token, settings);
                    return outcome;
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return InternalErrorResult(ex);
            }
        }
    }
}