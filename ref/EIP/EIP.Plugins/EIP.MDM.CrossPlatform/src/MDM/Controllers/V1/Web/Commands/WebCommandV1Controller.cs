using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Commands
{
    [SwaggerTag("WebCommandInfoV1", AddToDocument = true, Description = "Commands")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/commands", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebCommandInfoV1Controller : MdmAuthorizedController<ICommandV1UnitOfWork>
    {
        public WebCommandInfoV1Controller()
            : this(null)
        {
        }

        public WebCommandInfoV1Controller(ICommandV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override ICommandV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetCommandV1UnitOfWork(context);
        }

        /// <summary>
        /// Get command info 
        /// </summary>
        /// <version>1</version>
        /// <param name="workOrderId">Work order Id</param>
        /// <param name="id">Command Id</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="CommandInfoV1"/></returns>
        [Route("{workOrderId}/{id}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<CommandInfoV1>))]
        public TrnWebApiResult Load(string workOrderId, string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.CommandV1Service.LoadForApi(id, MdmCommandSource.WorkOrder, settings);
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
        /// Search commands info 
        /// </summary>
        /// <version>1</version>
        /// <param name="workOrderId">Work order Id</param>
        /// <param name="filters">See <see cref="CommandV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="CommandInfoV1"/> that matched the search criteria</returns>
        [Route("{workOrderId}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<CommandInfoV1>>))]
        public TrnWebApiResult Search(string workOrderId, [FromUri] CommandV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var constraints = new CommandV1Constraints() { WorkOrderId = workOrderId };
                    filters = filters ?? new CommandV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.CommandV1Service.SearchForApi(constraints, filters, settings);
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