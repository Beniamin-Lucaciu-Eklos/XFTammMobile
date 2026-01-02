using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.WebApi.Data;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Erp.WorkOrders
{
    [SwaggerTag("ErpWorkOrderV1", AddToDocument = true,
        Description =
        @"Erp: Work Orders (WO).
        Manages requests from an Erp to create/update a WO or a WO list (in case of 'dataset' route).")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "erp/workorders", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class ErpWorkOrderV1Controller : MdmAuthorizedController<IWorkOrderV1UnitOfWork>
    {
        public ErpWorkOrderV1Controller()
            : this(null)
        {
        }

        public ErpWorkOrderV1Controller(IWorkOrderV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IWorkOrderV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetWorkOrdersV1UnitOfWork(context);
        }

        /// <summary>
        /// Enqueues a WO request. Return value represents just a \"take in charge\" of the request.
        /// WO outcome will be returned by a scheduler method.
        /// An Erp - MDM integration is needed, because MDM needs to know the return API to invoke.
        /// </summary>
        /// <version>1</version>
        /// <param name="request">WO to enqueue</param>
        /// <returns>The enqueued <see cref="WorkOrderV1"/></returns>
        [Route()]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<WorkOrderV1>))]
        public TrnWebApiResult Enqueue(WorkOrderRequestV1 request)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var outcome = UnitOfWork.WorkOrderV1Service.EnqueueForExternalApi(request, false);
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
        /// Creates a Wfm WO.
        /// </summary>
        /// <version>1</version>
        /// <param name="request">Wfm WO to create</param>
        /// <returns>Serialized Wfm WO (data, token, keys)</returns>
        [Route("wfm")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<byte>>))]
        public TrnWebApiResult CreateForWfm(WfmWorkOrderRequestV1 request)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var wfmOutcome = UnitOfWork.WorkOrderV1Service.CreateForWfmForApi(request);
                    var outcome = wfmOutcome.Data.AsCompleted();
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
        /// Updates a Work Order
        /// </summary>
        /// <version>1</version>
        /// <param name="actionRequest">Work order info to update</param>
        /// <returns>The updated <see cref="WorkOrderV1"/></returns>
        [Route()]
        [HttpPatch]
        [SwaggerResponse(typeof(TrnDataOutcome<WorkOrderV1>))]
        public TrnWebApiResult Update(WorkOrderActionRequestV1 actionRequest)
        {
            try
            {
                return UpdateResultOrFail(() =>
                {
                    var outcome = UnitOfWork.WorkOrderV1Service.UpdateForExternalApi(actionRequest);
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