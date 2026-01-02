using NSwag.Annotations;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.Massive;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.AutomaticMassiveWorkOrderSettings
{
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/automaticmassiveworkorder", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebAutomaticMassiveWorkOrderV1Controller : MdmAuthorizedController<IMassiveWorkOrderV1UnitOfWork>
    {
        public WebAutomaticMassiveWorkOrderV1Controller()
    : this(null)
        {
        }

        public WebAutomaticMassiveWorkOrderV1Controller(IMassiveWorkOrderV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IMassiveWorkOrderV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetMassiveWorkOrdersV1UnitOfWork(context);
        }

        /// <summary>
        /// Search Automatic Massive WorkOrder Electric Settings Statistics
        /// </summary>
        /// <version>1</version>
        /// <param name="companyId">Company Id</param>
        /// <param name="searchDate">Company Id</param>
        /// <param name="settings">Search settings: see <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="AutomaticMassiveWorkOrderStatisticsV1"/></returns>
        [Route("electric/{companyId}/statistics")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<AutomaticMassiveWorkOrderStatisticsV1>))]
        public TrnWebApiResult SearchForAutomaticMassiveWorkOrderStatistics(string companyId, [FromUri] DateTime searchDate, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.WorkOrderV1Service.SearchForAutomaticMassiveWorkOrderStatisticsForApi(companyId, searchDate, settings);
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