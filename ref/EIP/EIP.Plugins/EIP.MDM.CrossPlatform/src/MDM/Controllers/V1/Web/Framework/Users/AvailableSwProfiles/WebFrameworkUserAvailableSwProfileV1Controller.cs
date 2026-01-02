using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using System.Web.Http.Description;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwProfiles;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Framework.SwProfiles
{
    [SwaggerTag("WebFrameworkUserAvailableSwProfileV1Controller", AddToDocument = true, Description = "Web: Available sw profiles for logged user")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/framework/useravailableswprofiles", ApiVersions.ApiVersion1)]
    [ApiExplorerSettings(IgnoreApi = true)]
    [ExcludeFromCodeCoverage]
    public class WebFrameworkUserAvailableSwProfileV1Controller : MdmAuthorizedController<ISwProfileV1UnitOfWork>
    {
        public WebFrameworkUserAvailableSwProfileV1Controller()
            : this(null)
        {
        }

        public WebFrameworkUserAvailableSwProfileV1Controller(ISwProfileV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override ISwProfileV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetSwProfileV1UnitOfWork(context);
        }


        /// <summary>
        /// Search available sw profiles for logged user
        /// </summary>
        /// <version>1</version>
        /// <param name="filters">See <see cref="SwProfileV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="SwProfileReducedV1"/> that matched the search criteria</returns>
        [Route()]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<SwProfileReducedV1>>))]
        public TrnWebApiResult Search([FromUri] SwProfileV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    filters = filters ?? new SwProfileV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.SwProfileV1Service.SearchAvailableSwProfilesForLoggedUserApi(filters, settings);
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