using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using System.Web.Http.Description;
using System.Web.Services.Description;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.Auth;
using Terranova.EIP.Plugin.MDM.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.RealTime.SwMassiveOperations;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Framework.Users
{
    /// <summary>
    /// Web: users (TODO ADD DESCRIPTION)
    /// </summary>
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/framework/users", ApiVersions.ApiVersion1)]
    [ApiExplorerSettings(IgnoreApi = true)]
    [ExcludeFromCodeCoverage]
    public class WebFrameworkUserV1Controller : MdmAuthorizedController<IUserV1UnitOfWork>
    {
        public WebFrameworkUserV1Controller()
            : this(null)
        {
        }

        public WebFrameworkUserV1Controller(IUserV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IUserV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetUserV1UnitOfWork(context);
        }

        /// <summary>
        /// Get users
        /// </summary>
        /// <version>1</version>
        /// <param name="id">User Id</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="UserExtendedV1"/></returns>
        [Route("{id}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<UserExtendedV1>))]
        public TrnWebApiResult Load(string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.UserV1Service.LoadForApi(id, settings);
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
        /// Search users
        /// </summary>
        /// <version>1</version>
        /// <param name="filters">See <see cref="UserV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="UserV1"/> that matched the search criteria</returns>
        [Route()]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<UserV1>>))]
        public TrnWebApiResult Search([FromUri] UserV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    filters = filters ?? new UserV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.UserV1Service.SearchForApi(filters, settings);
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
        /// Enqueue a report on users
        /// </summary>
        /// <version>1</version>
        /// <param name="filters">See <see cref="UserV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnReportSettingsV1"/></param>
        /// <returns>The enqueued Report info</returns>
        [Route("reports")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwMassiveOperationInfoV1>))]
        public TrnWebApiResult EnqueueReport([FromUri] UserV1Filters filters, [FromBody] TrnReportSettingsV1 settings)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    filters = filters ?? new UserV1Filters();
                    settings = settings ?? new TrnReportSettingsV1();

                    var outcome = UnitOfWork.CreateReport(PluginSettings.TAMMPluginCode, TrnConstraints.Empty, filters, settings,
                                                            new SwMassiveOperationBroadcaster(), new NotificationBroadcaster(),
                                                            isAsync: AsyncAllowed);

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
        /// Creates an user
        /// </summary>
        /// <version>1</version>
        /// <param name="user">User to create</param>
        /// <returns>The created <see cref="UserExtendedV1"/></returns>
        [Route()]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<UserExtendedV1>))]
        public TrnWebApiResult Create(UserV1 user)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var outcome = UnitOfWork.UserV1Service.Create(user);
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
        /// Updates an user
        /// </summary>
        /// <version>1</version>
        /// <param name="user">User to update</param>
        /// <returns>The updated <see cref="UserV1"/></returns>
        [Route()]
        [HttpPut]
        [SwaggerResponse(typeof(TrnDataOutcome<UserV1>))]
        public TrnWebApiResult Update(UserV1 user)
        {
            try
            {
                return UpdateResultOrFail(() =>
                {
                    var outcome = UnitOfWork.UserV1Service.Update(user);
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
        /// Deletes an user
        /// </summary>
        /// <version>1</version>
        /// <param name="id">Id of the <see cref="UserV1"/> to delete</param>
        /// <returns></returns>
        [Route("{id}")]
        [HttpDelete]
        [SwaggerResponse(typeof(TrnDataOutcome<int>))]
        public TrnWebApiResult Delete(string id)
        {
            try
            {
                return DeleteResultOrFail(() =>
                {
                    var outcome = UnitOfWork.UserV1Service.Delete(id);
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
        /// Get auth info of user
        /// </summary>
        /// <version>1</version>
        /// <param name="email">User Email</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="UserAuthInfoV1"/></returns>
        [Route("authinfo/{email}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<UserV1>))]
        public TrnWebApiResult LoadForAuthInfo(string email, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.UserV1Service.LoadForAuthInfoApi(email, settings);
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
        /// Performs reset password request on AUTH (Terranova EIP centralized authentication system plugin).
        /// </summary>
        /// <param name="id">User id requesting password reset</param>
        /// <returns></returns>
        [Route("{id}/resetpassword")]
        [HttpPatch]
        [SwaggerResponse(typeof(TrnDataOutcome<int>))]
        public TrnWebApiResult ResetPassword(string id)
        {
            try
            {
                return UpdateResultOrFail(() =>
                {
                    var outcome = UnitOfWork.UserV1Service.ResetPassword(id);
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
        /// Performs change username request on AUTH (Terranova EIP centralized authentication system plugin).
        /// </summary>
        /// <param name="usernameInfo">Username info</param>
        /// <returns></returns>
        [Route("changeusername")]
        [HttpPatch]
        [SwaggerResponse(typeof(TrnDataOutcome<UserV1>))]
        public TrnWebApiResult ChangeUsername(UserUsernameEditV1 usernameInfo)
        {
            try
            {
                return UpdateResultOrFail(() =>
                {
                    var outcome = UnitOfWork.UserV1Service.ChangeUsername(usernameInfo);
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
        /// Performs change password request on AUTH (Terranova EIP centralized authentication system plugin).
        /// </summary>
        /// <param name="passwordInfo">Password info</param>
        /// <returns></returns>
        [Route("changepassword")]
        [HttpPatch]
        [SwaggerResponse(typeof(TrnDataOutcome<int>))]
        public TrnWebApiResult ChangePassword(UserPasswordEditV1 passwordInfo)
        {
            try
            {
                return UpdateResultOrFail(() =>
                {
                    var outcome = UnitOfWork.UserV1Service.ChangePassword(passwordInfo);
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