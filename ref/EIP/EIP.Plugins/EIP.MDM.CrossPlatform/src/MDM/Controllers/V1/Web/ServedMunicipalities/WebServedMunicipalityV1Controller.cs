using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ServedMunicipalities;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.RealTime.SwMassiveOperations;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.ServedMunicipalities
{
    [SwaggerTag("WebServedMunicipalityV1", AddToDocument = true, Description = "Served municipalities")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/servedmunicipalities", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebServedMunicipalityV1Controller : MdmAuthorizedController<IServedMunicipalityV1UnitOfWork>
    {
        public WebServedMunicipalityV1Controller()
            : this(null)
        {
        }

        public WebServedMunicipalityV1Controller(IServedMunicipalityV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IServedMunicipalityV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetServedMunicipalityV1UnitOfWork(context);
        }

        /// <summary>
        /// Get served municipality
        /// </summary>
        /// <version>1</version>
        /// <param name="companyId">Company Id</param>
        /// <param name="id">Served municipality Id</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="ServedMunicipalityV1"/></returns>
        [Route("{companyId}/{id}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<ServedMunicipalityV1>))]
        public TrnWebApiResult Load(string companyId, string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.ServedMunicipalityV1Service.LoadForApi(companyId, id, settings);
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
        /// Search served municipality
        /// </summary>
        /// <version>1</version>
        /// <param name="companyId">Company Id</param>
        /// <param name="filters">See <see cref="ServedMunicipalityV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="ServedMunicipalityV1"/> that matched the search criteria</returns>
        [Route("{companyId}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<ServedMunicipalityV1>>))]
        public TrnWebApiResult Search(string companyId, [FromUri] ServedMunicipalityV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var constraints = new ServedMunicipalityV1Constraints() { CompanyId = companyId };
                    filters = filters ?? new ServedMunicipalityV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.ServedMunicipalityV1Service.SearchForApi(constraints, filters, settings);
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
        /// Enqueue a report on served municipalities
        /// </summary>
        /// <version>1</version>
        /// <param name="companyId">Company Id</param>
        /// <param name="filters">See <see cref="ServedMunicipalityV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnReportSettingsV1"/></param>
        /// <returns>The enqueued Report info</returns>
        [Route("{companyId}/reports")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwMassiveOperationInfoV1>))]
        public TrnWebApiResult EnqueueReport(string companyId, [FromUri] ServedMunicipalityV1Filters filters, [FromBody] TrnReportSettingsV1 settings)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var constraints = new ServedMunicipalityV1Constraints() { CompanyId = companyId };
                    filters = filters ?? new ServedMunicipalityV1Filters();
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