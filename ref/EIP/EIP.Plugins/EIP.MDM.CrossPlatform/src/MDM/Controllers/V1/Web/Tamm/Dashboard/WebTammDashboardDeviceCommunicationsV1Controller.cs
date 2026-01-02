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
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunicationPeriod;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Tamm.Dashboard
{
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/tamm/dashboard/devicecommunication", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebTammDashboardDeviceCommunicationsV1Controller : MdmAuthorizedController<IDeviceCommunicationPeriodInfoV1UnitOfWork>
    {
        public WebTammDashboardDeviceCommunicationsV1Controller()
            : this(null)
        {
        }

        public WebTammDashboardDeviceCommunicationsV1Controller(IDeviceCommunicationPeriodInfoV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IDeviceCommunicationPeriodInfoV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetDeviceCommunicationPeriodInfoV1UnitOfWork(context);
        }

        /// <summary>
        /// Search device communication Dashboard
        /// </summary>
        /// <param name="service">Service See <see cref="MdmServiceKind"/></param>
        /// <param name="companyId"> Company Id </param>
        /// <param name="filters">See <see cref="TammDeviceCommunicationDashboardV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="TammDeviceCommunicationDashboardV1"/> that matched the search criteria</returns>     
        [Route("{service}/{companyId}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<List<TammDeviceCommunicationDashboardV1>>))]
        public TrnWebApiResult Search(MdmServiceKind service, string companyId, [FromUri] TammDeviceCommunicationDashboardV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {

                    filters = filters ?? new TammDeviceCommunicationDashboardV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.DeviceCommunicationPeriodInfoV1Service.SearchForDashboard(service, companyId, filters, settings).AsCompleted();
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