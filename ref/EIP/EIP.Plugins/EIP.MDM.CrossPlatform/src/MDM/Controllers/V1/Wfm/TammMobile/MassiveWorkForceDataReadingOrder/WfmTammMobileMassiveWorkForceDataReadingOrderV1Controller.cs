using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using System.Web.Http.Description;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Wfm.TammMobile.MassiveWorkForceDataReadingOrder
{
    /// <summary>
    /// Work force data reading orders
    /// </summary>
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "wfm/tammmobile/massiveworkforcedatareadingorders", ApiVersions.ApiVersion1)]
    [ApiExplorerSettings(IgnoreApi = true)]
    [ExcludeFromCodeCoverage]
    public class WfmTammMobileMassiveWorkForceDataReadingOrderV1Controller : MdmAuthorizedController<IMassiveWorkForceDataReadingOrderV1UnitOfWork>
    {
        public WfmTammMobileMassiveWorkForceDataReadingOrderV1Controller()
            : this(null)
        {
        }

        public WfmTammMobileMassiveWorkForceDataReadingOrderV1Controller(IMassiveWorkForceDataReadingOrderV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IMassiveWorkForceDataReadingOrderV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetMassiveWorkForceDataReadingOrderV1UnitOfWork(context);
        }

        /// <summary>
        /// Search work force data reading orders
        /// </summary>
        /// <version>1</version>
        /// <param name="operatorId">WorkForce operator id (logged operator)</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="WfmMassiveWorkForceDataReadingOrderV1"/> that matched the search criteria</returns>
        [Route("{operatorId}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<WfmMassiveWorkForceDataReadingOrderV1>>))]
        public TrnWebApiResult Search(string operatorId, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();
                    var outcome = UnitOfWork.WorkForceDataReadingOrderV1Service.SearchMassiveWorkForceDataReadingOrderAssignedForApi(operatorId, settings);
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
        /// Search downloaded work force data reading orders
        /// </summary>
        /// <version>1</version>
        /// /// <param name="id">Work force data reading id</param>
        /// <param name="operatorId">WorkForce operator id (logged operator)</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="WfmWorkForceDataReadingOrderV1"/> that matched the search criteria</returns>
        [Route("{operatorId}/{id}/availableorders")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<WfmWorkForceDataReadingOrderV1>>))]
        public TrnWebApiResult Download(string operatorId, string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();
                    var outcome = UnitOfWork.WorkForceDataReadingOrderV1Service.DownloadWorkForceDataReadingOrderForApi(operatorId, id, settings);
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
        /// Updates a work force data reading dataset
        /// </summary>
        /// <version>1</version>
        /// <param name="request">See <see cref="MassiveWorkForceDataReadingOrderActionRequestV1"/></param>
        /// <returns>The updated <see cref="WfmMassiveWorkForceDataReadingOrderV1"/></returns>
        [Route("{operatorId}")]
        [HttpPatch]
        [SwaggerResponse(typeof(TrnDataOutcome<TrnDataItemOutcome<WfmMassiveWorkForceDataReadingOrderV1>>))]
        public TrnWebApiResult Update(WfmMassiveWorkForceDataReadingOrderActionRequestV1 request)
        {
            try
            {
                return UpdateResultOrFail(() =>
                {
                    var outcome = UnitOfWork.WorkForceDataReadingOrderV1Service.UpdateWorkForceDataReadingOrderForApi(request);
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