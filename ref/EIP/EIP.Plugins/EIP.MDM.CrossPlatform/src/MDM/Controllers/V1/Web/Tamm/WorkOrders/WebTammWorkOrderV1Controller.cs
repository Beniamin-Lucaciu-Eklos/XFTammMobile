using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Tamm.WorkOrders
{
    [SwaggerTag("WebTammWorkOrderV1", AddToDocument = true,
        Description = @"Web Tamm: Work Orders (WO).")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/tamm/workorders", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebTammWorkOrderV1Controller : MdmAuthorizedController<IWorkOrderV1UnitOfWork>
    {
        public WebTammWorkOrderV1Controller()
            : this(null)
        {
        }

        public WebTammWorkOrderV1Controller(IWorkOrderV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IWorkOrderV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetWorkOrdersV1UnitOfWork(context);
        }

        /// <summary>
        /// Search for work order command contents
        /// </summary>
        /// <param name="id">Work order Id</param>
        /// <param name="filters">See <see cref="CommandV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="CommandContentV1"/> that matched the search criteria</returns>
        [Route("{id}/commands/contents")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<CommandContentV1>>))]
        public TrnWebApiResult Search(string id, [FromUri] CommandV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    filters = filters ?? new CommandV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.WorkOrderV1Service.SearchCommandContensForWebApi(id, filters, settings);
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