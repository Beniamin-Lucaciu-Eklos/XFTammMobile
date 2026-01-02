using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Tamm.Dashboard
{
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/tamm/dashboard/alarms", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebTammDashboardAlarmsV1Controller : MdmAuthorizedController<IAlarmV1UnitOfWork>
    {
        public WebTammDashboardAlarmsV1Controller()
            : this(null)
        {
        }

        public WebTammDashboardAlarmsV1Controller(IAlarmV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IAlarmV1UnitOfWork BuildUnitOfWork()
        {
            return DependencyResolverV1.GetAlarmV1UnitOfWork(BuildContext());
        }

        /// <summary>
        /// Search Alarm Dashboard
        /// </summary>
        /// <param name="service">Service See <see cref="MdmServiceKind"/></param>
        /// <param name="companyId"> Company Id </param>
        /// <param name="filters">See <see cref="TammAlarmDashboardV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="List{AlarmDashboardV1}"/> that matched the search criteria</returns>
        [Route("{service}/{companyId}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<List<TammAlarmDashboardV1>>))]
        public TrnWebApiResult Search(MdmServiceKind service, string companyId, [FromUri] TammAlarmDashboardV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    filters = filters ?? new TammAlarmDashboardV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.AlarmV1Service.SearchForDashboard(service, companyId, filters, settings).AsCompleted();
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