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

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Erp.WorkOrders.Massive
{
    [SwaggerTag("ErpMassiveWorkOrderV1", AddToDocument = true,
        Description = @"Erp: Massive Work Orders (WO).")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "erp/massiveworkorders", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class ErpMassiveWorkOrderV1Controller : MdmAuthorizedController<IWorkOrderV1UnitOfWork>
    {
        public ErpMassiveWorkOrderV1Controller()
            : this(null)
        {
        }

        public ErpMassiveWorkOrderV1Controller(IWorkOrderV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IWorkOrderV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetWorkOrdersV1UnitOfWork(context);
        }

        /// <summary>
        /// Massively enqueues WO items. For each Supply Point / Device, creates separate WO with same Code, Start Date, Due Date, etc. 
        /// Return value represents just a \"take in charge\" of each request.
        /// WO outcomes will be returned separately by a scheduler method.
        /// An Erp - MDM integration is needed, because MDM needs to know the return API to invoke.
        /// </summary>
        /// <version>1</version>
        /// <param name="request">WO items to enqueue</param>
        /// <returns>The list of WO items enqueued, see <see cref="WorkOrderReducedV1"/></returns>
        [Route()]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<List<TrnDataItemOutcome<WorkOrderReducedV1>>>))]
        public TrnWebApiResult Enqueue(MassiveWorkOrderRequestV1 request)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var outcome = UnitOfWork.WorkOrderV1Service.EnqueueForMassiveExternalApi(request);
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