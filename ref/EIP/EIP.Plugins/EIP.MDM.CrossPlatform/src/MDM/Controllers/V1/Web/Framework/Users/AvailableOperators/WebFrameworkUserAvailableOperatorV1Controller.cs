using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Framework.Users.AvailableOperators
{
    [SwaggerTag("WebFrameworkUserAvailableOperatorV1", AddToDocument = true, Description = "Web: Available operators for logged user")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/framework/useravailableoperators", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebFrameworkUserAvailableOperatorV1Controller : MdmAuthorizedController<IOperatorV1UnitOfWork>
    {
        public WebFrameworkUserAvailableOperatorV1Controller()
            : this(null)
        {
        }

        public WebFrameworkUserAvailableOperatorV1Controller(IOperatorV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IOperatorV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetOperatorV1UnitOfWork(context);
        }

        /// <summary>
        /// Search available operators for logged user
        /// </summary>
        /// <version>1</version>
        /// <param name="filters">See <see cref="OperatorV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="OperatorV1"/> that matched the search criteria</returns>
        [Route()]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<OperatorV1>>))]
        public TrnWebApiResult Search([FromUri] OperatorV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    filters = filters ?? new OperatorV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.OperatorV1Service.SearchAvailableOperatorsForLoggedUserApi(filters, settings);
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