using NSwag.Annotations;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.AccessLogs;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Framework.Users.AccessLogs
{
    [SwaggerTag("UserAccessLogV1", AddToDocument = true, Description = "Web: User Access Logs")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/framework/usersaccesslogs", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebFrameworkUserAccessLogV1Controller : MdmAuthorizedController<IUserAccessLogV1UnitOfWork>
    {
        public WebFrameworkUserAccessLogV1Controller()
            : this(null)
        {
        }

        public WebFrameworkUserAccessLogV1Controller(IUserAccessLogV1UnitOfWork uow)
            : base(uow)
        {
        }

        public override IUserAccessLogV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetUserAccessLogV1UnitOfWork(context);
        }

        /// <summary>
        /// Search access logs
        /// </summary>
        /// <param name="filters">Search criteria: see <see cref="UserAccessLogV1Filters"/></param>
        /// <param name="settings">Search settings: see <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="UserAccessLogV1"/> that matched the search criteria</returns>
        [Route()]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<UserAccessLogV1>))]
        public TrnWebApiResult Search([FromUri] UserAccessLogV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    filters = filters ?? new UserAccessLogV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.UserAccessLogV1Service.SearchForApi(filters, settings);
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