using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.PrepaidSupplyPoints;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.PrepaidSupplyPoints;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Tps.PrepaidSupplyPoints
{
    /// <summary>
    /// Tps: prepaid supply point
    /// </summary>
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "tps/prepaidmeters", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class TpsPrepaidSupplyPointV1Controller : MdmAuthorizedController<IPrepaidSupplyPointV1UnitOfWork>
    {
        public TpsPrepaidSupplyPointV1Controller()
            : this(null)
        {
        }

        public TpsPrepaidSupplyPointV1Controller(IPrepaidSupplyPointV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IPrepaidSupplyPointV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetPrepaidSupplyPointV1UnitOfWork(context);
        }

        /// <summary>
        /// </summary>
        /// <version>1</version>
        /// <param name="id">Prepaid supply point Id</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="PrepaidSupplyPointV1"/></returns>
        [Route("{id}")]
        [HttpGet]
        public TrnWebApiResult Load(string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.PrepaidSupplyPointV1Service.LoadForApi(id, settings);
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
        /// Search prepaid supply points
        /// </summary>
        /// <version>1</version>
        /// <param name="filters">See <see cref="PrepaidSupplyPointV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="PrepaidSupplyPointV1"/> that matched the search criteria</returns>
        [Route()]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<PrepaidSupplyPointV1>>))]
        public TrnWebApiResult Search([FromUri] PrepaidSupplyPointV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    filters = filters ?? new PrepaidSupplyPointV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.PrepaidSupplyPointV1Service.SearchForApi(filters, settings);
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
        /// Updates a prepaid supply point
        /// </summary>
        /// <version>1</version>
        /// <param name="prepaidSupplyPoint">Prepaid supply point to update</param>
        /// <returns>The updated <see cref="PrepaidSupplyPointV1"/></returns>
        [Route()]
        [HttpPut]
        public TrnWebApiResult Update(PrepaidSupplyPointV1 prepaidSupplyPoint)
        {
            try
            {
                return UpdateResultOrFail(() =>
                {
                    var outcome = UnitOfWork.PrepaidSupplyPointV1Service.Update(prepaidSupplyPoint);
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