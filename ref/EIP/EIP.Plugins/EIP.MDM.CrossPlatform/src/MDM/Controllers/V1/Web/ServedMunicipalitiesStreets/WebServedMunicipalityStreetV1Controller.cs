using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ServedMunicipalitiesStreets;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.RealTime.SwMassiveOperations;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.ServedMunicipalitiesStreets
{
    [SwaggerTag("WebServedMunicipalityStreetV1", AddToDocument = true, Description = "Streets of served municipalities")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/servedmunicipalitiesstreets", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebServedMunicipalityStreetV1Controller : MdmAuthorizedController<IServedMunicipalityStreetV1UnitOfWork>
    {
        public WebServedMunicipalityStreetV1Controller()
            : this(null)
        {
        }

        public WebServedMunicipalityStreetV1Controller(IServedMunicipalityStreetV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IServedMunicipalityStreetV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetServedMunicipalityStreetV1UnitOfWork(context);
        }

        /// <summary>
        /// Get streets of served municipality
        /// </summary>
        /// <version>1</version>
        /// <param name="companyId">Company Id</param>
        /// <param name="id">Streets of municipality Id</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="ServedMunicipalityStreetV1"/></returns>
        [Route("{companyId}/{id}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<ServedMunicipalityStreetV1>))]
        public TrnWebApiResult Load(string companyId, string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.ServedMunicipalityStreetV1Service.LoadForApi(companyId, id, settings);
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
        /// Search streets of served municipality
        /// </summary>
        /// <version>1</version>
        /// <param name="companyId">Company Id</param>
        /// <param name="filters">See <see cref="ServedMunicipalityStreetV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="ServedMunicipalityStreetV1"/> that matched the search criteria</returns>
        [Route("{companyId}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<ServedMunicipalityStreetV1>>))]
        public TrnWebApiResult Search(string companyId, [FromUri] ServedMunicipalityStreetV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var constraints = new ServedMunicipalityStreetV1Constraints() { CompanyId = companyId };
                    filters = filters ?? new ServedMunicipalityStreetV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.ServedMunicipalityStreetV1Service.SearchForApi(constraints, filters, settings);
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
        /// Enqueue a report on streets of served municipality
        /// </summary>
        /// <version>1</version>
        /// <param name="companyId">Company Id</param>
        /// <param name="filters">See <see cref="ServedMunicipalityStreetV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnReportSettingsV1"/></param>
        /// <returns>The enqueued Report info</returns>
        [Route("{companyId}/reports")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwMassiveOperationInfoV1>))]
        public TrnWebApiResult EnqueueReport(string companyId, [FromUri] ServedMunicipalityStreetV1Filters filters, [FromBody] TrnReportSettingsV1 settings)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var constraints = new ServedMunicipalityStreetV1Constraints() { CompanyId = companyId };
                    filters = filters ?? new ServedMunicipalityStreetV1Filters();
                    settings = settings ?? new TrnReportSettingsV1();

                    var outcome = UnitOfWork.CreateReport(PluginSettings.TAMMPluginCode, constraints, filters, settings,
                                                            new SwMassiveOperationBroadcaster(), new NotificationBroadcaster(),
                                                            isAsync: AsyncAllowed);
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