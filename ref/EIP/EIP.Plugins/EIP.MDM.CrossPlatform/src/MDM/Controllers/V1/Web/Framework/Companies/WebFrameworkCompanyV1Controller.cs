using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.RealTime.SwMassiveOperations;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Framework.Companies
{
    [SwaggerTag("WebFrameworkCompanyV1", AddToDocument = true, Description = "Web: Companies")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/framework/companies", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebFrameworkCompanyV1Controller : MdmAuthorizedController<ICompanyV1UnitOfWork>
    {
        public WebFrameworkCompanyV1Controller()
            : this(null)
        {
        }

        public WebFrameworkCompanyV1Controller(ICompanyV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override ICompanyV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetCompanyV1UnitOfWork(context);
        }

        /// <summary>
        /// Gets a company
        /// </summary>
        /// <version>1</version>
        /// <param name="id">Company Id</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="CompanyV1"/></returns>
        [Route("{id}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<CompanyV1>))]
        public TrnWebApiResult Load(string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.CompanyV1Service.LoadForApi(id, settings);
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
        /// Search among companies
        /// </summary>
        /// <version>1</version>
        /// <param name="filters">Search criteria: see <see cref="CompanyV1Filters"/></param>
        /// <param name="settings">Search settings: see <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="CompanyV1"/> that matched the search criteria</returns>
        [Route()]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<CompanyV1>>))]
        public TrnWebApiResult Search([FromUri] CompanyV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    filters = filters ?? new CompanyV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.CompanyV1Service.SearchForApi(filters, settings);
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
        /// Enqueue a report.
        /// Result is returned asynchronously via a SignalR broadcaster.
        /// </summary>
        /// <version>1</version>
        /// <param name="filters">Search criteria: see <see cref="CompanyV1Filters"/></param>
        /// <param name="settings">Report settings: see <see cref="TrnReportSettingsV1"/></param>
        /// <returns>The enqueued Report info</returns>
        [Route("reports")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwMassiveOperationInfoV1>))]
        public TrnWebApiResult EnqueueReport([FromUri] CompanyV1Filters filters, [FromBody] TrnReportSettingsV1 settings)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    filters = filters ?? new CompanyV1Filters();
                    settings = settings ?? new TrnReportSettingsV1();

                    var outcome = UnitOfWork.CreateReport(PluginSettings.TAMMPluginCode, TrnConstraints.Empty, filters, settings,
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

        /// <summary>
        /// Creates a company
        /// </summary>
        /// <version>1</version>
        /// <param name="company">Company to create</param>
        /// <returns>The created <see cref="CompanyV1"/></returns>
        [Route()]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<CompanyV1>))]
        public TrnWebApiResult Create(CompanyV1 company)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var outcome = UnitOfWork.CompanyV1Service.Create(company);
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
        /// Updates a company
        /// </summary>
        /// <version>1</version>
        /// <param name="company">Company to update</param>
        /// <returns>The updated <see cref="CompanyV1"/></returns>
        [Route()]
        [HttpPut]
        [SwaggerResponse(typeof(TrnDataOutcome<CompanyV1>))]
        public TrnWebApiResult Update(CompanyV1 company)
        {
            try
            {
                return UpdateResultOrFail(() =>
                {
                    var outcome = UnitOfWork.CompanyV1Service.Update(company);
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