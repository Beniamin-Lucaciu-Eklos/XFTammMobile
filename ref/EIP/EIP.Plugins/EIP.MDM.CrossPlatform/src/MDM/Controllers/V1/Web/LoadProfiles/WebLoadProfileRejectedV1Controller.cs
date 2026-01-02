using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.Rejected;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.RealTime.SwMassiveOperations;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.LoadProfiles
{
    //[SwaggerTag("WebLoadProfileV1", AddToDocument = true, Description = @"Web: Load Profiles")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/loadprofiles/rejected", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebLoadProfileRejectedV1Controller : MdmAuthorizedController<ILoadProfileRejectedV1UnitOfWork>
    {
        public WebLoadProfileRejectedV1Controller()
            : this(null)
        {
        }

        public WebLoadProfileRejectedV1Controller(ILoadProfileRejectedV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override ILoadProfileRejectedV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetLoadProfileRejectedV1UnitOfWork(context);
        }

        /// <summary>
        /// Search rejected load profile
        /// </summary>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="granularity">See <see cref="MdmLoadProfileGranularity"/></param>
        /// <param name="physicalQuantity">See <see cref="MdmQuarterHourLoadProfileMeasureType"/></param>
        /// <param name="year">Year from of search. Year be shoud in format YYYY</param>
        /// <param name="month">Month from of search. 1: January, 2: February ... 12: December</param>
        /// <param name="filters">See <see cref="LoadProfileRejectedV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="LoadProfileRejectedV1"/> that matched the search criteria</returns>
        [Route("{service}/{granularity}/{physicalQuantity}/{year}/{month}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<LoadProfileRejectedV1>>))]
        public TrnWebApiResult SearchForRejected(MdmServiceKind service, MdmLoadProfileGranularity granularity, MdmQuarterHourLoadProfileMeasureType physicalQuantity, int year, int month, [FromUri] LoadProfileRejectedV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var constraints = new LoadProfileRejectedV1Constraints()
                    {
                        Service = service,
                        Granularity = granularity,
                        PhysicalQuantity = physicalQuantity,
                        Year = year,
                        Month = month,
                    };
                    filters = filters ?? new LoadProfileRejectedV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.LoadProfileRejectedService.SearchForApi(constraints, filters, settings);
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
        /// Enqueue a report on Versioned Load Profile Info
        /// </summary>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="granularity">See <see cref="MdmLoadProfileGranularity"/></param>
        /// <param name="physicalQuantity">See <see cref="MdmQuarterHourLoadProfileMeasureType"/></param>
        /// <param name="year">Year from of search. Year be shoud in format YYYY</param>
        /// <param name="month">Month from of search. 1: January, 2: February ... 12: December</param>
        /// <param name="filters">See <see cref="LoadProfileRejectedV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnReportSettingsV1"/></param>
        /// <returns>The enqueued Report info</returns>
        [Route("{service}/{granularity}/{physicalQuantity}/{year}/{month}/reports")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwMassiveOperationInfoV1>))]
        public TrnWebApiResult EnqueueReport(MdmServiceKind service, MdmLoadProfileGranularity granularity, MdmQuarterHourLoadProfileMeasureType physicalQuantity, int year, int month, [FromUri] LoadProfileRejectedV1Filters filters, [FromUri] TrnReportSettingsV1 settings)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var constraints = new LoadProfileRejectedV1Constraints()
                    {
                        Service = service,
                        Granularity = granularity,
                        PhysicalQuantity = physicalQuantity,
                        Year = year,
                        Month = month,
                    };
                    filters = filters ?? new LoadProfileRejectedV1Filters();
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