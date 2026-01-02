using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using System.Web.Http.Description;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanyProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.RealTime.SwMassiveOperations;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Framework.CompanyProfiles
{
    /// <summary>
    /// Web: company profile (TODO ADD DESCRIPTION)
    /// </summary>
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/framework/companyprofiles", ApiVersions.ApiVersion1)]
    [ApiExplorerSettings(IgnoreApi = true)]
    [ExcludeFromCodeCoverage]
    public class WebFrameworkCompanyProfileV1Controller : MdmAuthorizedController<ICompanyProfileV1UnitOfWork>
    {
        public WebFrameworkCompanyProfileV1Controller()
            : this(null)
        {
        }

        public WebFrameworkCompanyProfileV1Controller(ICompanyProfileV1UnitOfWork uow)
            : base(uow)
        {
        }

        public override ICompanyProfileV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetCompanyProfileV1UnitOfWork(context);
        }

        /// <summary>
        /// Get a company profile
        /// </summary>
        /// <version>1</version>
        /// <param name="id">Company profile Id</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="CompanyProfileV1"/></returns>
        [Route("{id}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<CompanyProfileV1>))]
        public TrnWebApiResult Load(string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.CompanyProfileV1Service.LoadForApi(id, settings);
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
        /// Search company profile
        /// </summary>
        /// <version>1</version>
        /// <param name="filters">See <see cref="CompanyProfileV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="CompanyProfileV1"/> that matched the search criteria</returns>
        [Route()]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<CompanyProfileV1>>))]
        public TrnWebApiResult Search([FromUri] CompanyProfileV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    filters = filters ?? new CompanyProfileV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.CompanyProfileV1Service.SearchForApi(filters, settings);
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
        /// Enqueue a report on companies
        /// </summary>
        /// <version>1</version>
        /// <param name="filters">See <see cref="CompanyProfileV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnReportSettingsV1"/></param>
        /// <returns>The enqueued Report info</returns>
        [Route("reports")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwMassiveOperationInfoV1>))]
        public TrnWebApiResult EnqueueReport([FromUri] CompanyProfileV1Filters filters, [FromBody] TrnReportSettingsV1 settings)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    filters = filters ?? new CompanyProfileV1Filters();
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
        /// Creates a company profile
        /// </summary>
        /// <version>1</version>
        /// <param name="companyProfile">Company profile to create</param>
        /// <returns>The created company profile<see cref="CompanyProfileV1"/></returns>
        [Route()]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<CompanyProfileV1>))]
        public TrnWebApiResult Create(CompanyProfileV1 companyProfile)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var outcome = UnitOfWork.CompanyProfileV1Service.Create(companyProfile);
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
        /// Updates a company profile
        /// </summary>
        /// <version>1</version>
        /// <param name="companyProfile">Company profile to update</param>
        /// <returns>The updated company profile <see cref="CompanyProfileV1"/></returns>
        [Route()]
        [HttpPut]
        [SwaggerResponse(typeof(TrnDataOutcome<CompanyProfileV1>))]
        public TrnWebApiResult Update(CompanyProfileV1 companyProfile)
        {
            try
            {
                return UpdateResultOrFail(() =>
                {
                    var outcome = UnitOfWork.CompanyProfileV1Service.Update(companyProfile);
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