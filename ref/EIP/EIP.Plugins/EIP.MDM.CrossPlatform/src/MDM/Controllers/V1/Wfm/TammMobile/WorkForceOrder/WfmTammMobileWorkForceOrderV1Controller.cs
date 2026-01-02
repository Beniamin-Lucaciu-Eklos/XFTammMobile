using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using System.Web.Http.Description;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Wfm.TammMobile.SwProfiles
{
    /// <summary>
    /// Wfm TammMobile: workforce order
    /// </summary>
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "wfm/tammmobile/workforceorders", ApiVersions.ApiVersion1)]
    [ApiExplorerSettings(IgnoreApi = true)]
    [ExcludeFromCodeCoverage]
    public class WfmTammMobileWorkForceOrderV1Controller : MdmAuthorizedController<IWorkOrderV1UnitOfWork>
    {
        public WfmTammMobileWorkForceOrderV1Controller()
            : this(null)
        {
        }

        public WfmTammMobileWorkForceOrderV1Controller(IWorkOrderV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IWorkOrderV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetWorkOrdersV1UnitOfWork(context);
        }

        /// <summary>
        /// Search work force orders
        /// </summary>
        /// <version>1</version>
        /// <param name="operatorId">WorkForce operator id (logged operator)</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="WorkForceOrderV1"/> that matched the search criteria</returns>
        [Route("{operatorId}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<WorkForceOrderV1>>))]
        public TrnWebApiResult Search(string operatorId, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();
                    var outcome = UnitOfWork.WorkOrderV1Service.SearchForWorkForceOrderWfmApi(operatorId, settings);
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
        /// Enqueue a list of workforce order
        /// </summary>
        /// <version>1</version>
        /// <param name="requests">WO to enqueue</param>
        /// <param name="settings">Outcome settings, see <see cref="TrnDataItemOutcomeSettings"/></param>
        /// <returns>The list of WO items enqueued, see <see cref="WfmWorkForceOrderRequestV1"/></returns>
        [Route("dataset")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<List<TrnDataItemOutcome<WorkOrderMainInfoV1>>>))]
        public TrnWebApiResult Enqueue(List<WfmWorkForceOrderRequestV1> requests, [FromUri] TrnDataItemOutcomeSettings settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnDataItemOutcomeSettings();

                    var outcome = UnitOfWork.WorkOrderV1Service.EnqueueForDataSetWorkForceOrderWfmApi(requests, settings);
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
        /// Updates a Work Order dataset
        /// </summary>
        /// <version>1</version>
        /// <param name="operatorId">WorkForce operator id (logged operator)</param>
        /// <param name="actionRequest">Action request to process</param>
        /// <param name="settings">See <see cref="TrnDataItemOutcomeSettings"/></param>
        /// <returns>The updated <see cref="WorkOrderMainInfoV1"/></returns>
        [Route("{operatorId}/dataset/")]
        [HttpPatch]
        [SwaggerResponse(typeof(TrnDataOutcome<List<TrnDataItemOutcome<WorkOrderMainInfoV1>>>))]
        public TrnWebApiResult Update(string operatorId, List<WorkForceOrderActionRequestV1> actionRequest, [FromUri] TrnDataItemOutcomeSettings settings)
        {
            try
            {
                return UpdateResultOrFail(() =>
                {
                    settings = settings ?? new TrnDataItemOutcomeSettings();

                    var outcome = UnitOfWork.WorkOrderV1Service.UpdateForWorkForceOrderDatasetWfmApi(operatorId, actionRequest, settings);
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