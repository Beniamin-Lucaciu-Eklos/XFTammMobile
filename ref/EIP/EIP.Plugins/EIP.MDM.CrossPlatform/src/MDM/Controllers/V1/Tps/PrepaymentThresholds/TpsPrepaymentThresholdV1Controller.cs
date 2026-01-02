using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.PrepaymentThresholds;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.PrepaymentThresholds;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Tps.PrepaymentThresholds
{
    /// <summary>
    /// Tps: thresholds (TODO ADD DESCRIPTION)
    /// </summary>
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "tps/prepaymentthresholds", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class TpsPrepaymentThresholdV1Controller : MdmAuthorizedController<IPrepaymentThresholdV1UnitOfWork>
    {
        public TpsPrepaymentThresholdV1Controller()
            : this(null)
        {
        }

        public TpsPrepaymentThresholdV1Controller(IPrepaymentThresholdV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IPrepaymentThresholdV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetPrepaymentThresholdV1UnitOfWork(context);
        }

        /// <summary>
        /// Gets a prepayment threshold
        /// </summary>
        /// <version>1</version>
        /// <param name="id">Threshold Id</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="PrepaymentThresholdV1"/></returns>
        [Route("{id}")]
        [HttpGet]
        public TrnWebApiResult Load(string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.PrepaymentThresholdV1Service.LoadForApi(id, settings);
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
        /// Search prepaid thresholds
        /// </summary>
        /// <version>1</version>
        /// <param name="filters">See <see cref="PrepaymentThresholdV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="PrepaymentThresholdV1"/> that matched the search criteria</returns>
        [Route()]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<PrepaymentThresholdV1>>))]
        public TrnWebApiResult Search([FromUri] PrepaymentThresholdV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    filters = filters ?? new PrepaymentThresholdV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.PrepaymentThresholdV1Service.SearchForApi(filters, settings);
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
        /// Creates a prepayment threshold
        /// </summary>
        /// <version>1</version>
        /// <param name="prepaymentThreshold">Prepayment threshold to create</param>
        /// <returns>The created <see cref="PrepaymentThresholdV1"/></returns>
        [Route()]
        [HttpPost]
        public TrnWebApiResult Create(PrepaymentThresholdV1 prepaymentThreshold)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var outcome = UnitOfWork.PrepaymentThresholdV1Service.Create(prepaymentThreshold);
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
        /// Updates a prepayment threshold
        /// </summary>
        /// <version>1</version>
        /// <param name="prepaymentThreshold">Prepayment threshold to update</param>
        /// <returns>The updated <see cref="PrepaymentThresholdV1"/></returns>
        [Route()]
        [HttpPut]
        public TrnWebApiResult Update(PrepaymentThresholdV1 prepaymentThreshold)
        {
            try
            {
                return UpdateResultOrFail(() =>
                {
                    var outcome = UnitOfWork.PrepaymentThresholdV1Service.Update(prepaymentThreshold);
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