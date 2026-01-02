using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Triggers;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Tamm.Triggers
{
    [SwaggerTag("WebTammTriggerV1", AddToDocument = true,
        Description = @"Web Tamm: Triggers.")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/tamm/triggers", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebTammTriggerV1Controller : MdmAuthorizedController<IEventTriggerV1UnitOfWork>
    {
        public WebTammTriggerV1Controller()
            : this(null)
        {
        }

        public WebTammTriggerV1Controller(IEventTriggerV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IEventTriggerV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetEventTriggerV1UnitOfWork(context);
        }

        /// <summary>
        /// Search for triggers
        /// </summary>
        /// <param name="filters">See <see cref="TriggerV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="WebTriggerV1"/> that matched the search criteria</returns>
        [Route("list")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<WebTriggerV1>>))]
        public TrnWebApiResult Search([FromUri] TriggerV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    filters = filters ?? new TriggerV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.EventTriggerV1Service.SearchForApi(filters, settings);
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