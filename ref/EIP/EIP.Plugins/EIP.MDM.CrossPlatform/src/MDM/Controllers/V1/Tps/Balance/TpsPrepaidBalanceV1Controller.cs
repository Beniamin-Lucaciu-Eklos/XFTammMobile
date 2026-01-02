using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.PrepaidBalance;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.PrepaidBalance;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Tps.Balance
{
    /// <summary>
    /// Tps: prepaid supply point
    /// </summary>
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "tps/balance", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class TpsPrepaidBalanceV1Controller : MdmAuthorizedController<IPrepaidBalanceV1UnitOfWork>
    {
        public TpsPrepaidBalanceV1Controller()
            : this(null)
        {
        }

        public TpsPrepaidBalanceV1Controller(IPrepaidBalanceV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IPrepaidBalanceV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetPrepaidBalanceV1UnitOfWork(context);
        }

        /// <summary>
        /// Search prepaid balance
        /// </summary>
        /// <version>1</version>
        /// <param name="filters">See <see cref="PrepaidBalanceV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="PrepaidBalanceV1"/> that matched the search criteria</returns>
        [Route()]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<PrepaidBalanceV1>>))]
        public TrnWebApiResult Search([FromUri] PrepaidBalanceV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    filters = filters ?? new PrepaidBalanceV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.PrepaidBalanceV1Service.SearchForApi(filters, settings);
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