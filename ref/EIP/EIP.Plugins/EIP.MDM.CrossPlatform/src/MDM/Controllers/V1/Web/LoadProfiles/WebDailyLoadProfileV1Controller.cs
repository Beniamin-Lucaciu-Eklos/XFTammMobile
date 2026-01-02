using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.Daily;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.RealTime.SwMassiveOperations;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.LoadProfiles
{
    //[SwaggerTag("WebLoadProfileV1", AddToDocument = true, Description = @"Web: Load Profiles")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/dailyloadprofiles", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebDailyLoadProfileV1Controller : MdmAuthorizedController<IDailyLoadProfileV1UnitOfWork>
    {
        public WebDailyLoadProfileV1Controller()
            : this(null)
        {
        }

        public WebDailyLoadProfileV1Controller(IDailyLoadProfileV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IDailyLoadProfileV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetDailyLoadProfileV1UnitOfWork(context);
        }

        /// <summary>
        /// Get daily load profile aggregated
        /// </summary>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="version">Version of daily load profile aggregated</param>
        /// <param name="granularity">See <see cref="MdmLoadProfileGranularity"/></param>
        /// <param name="physicalQuantity">See <see cref="MdmQuarterHourLoadProfileMeasureType"/></param>
        /// <param name="year">Year from of search. Year be shoud in format YYYY</param>
        /// <param name="month">Month from of search. 1: January, 2: February ... 12: December</param>
        /// <param name="supplyPointCode">Supply Point Code</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="DailyLoadProfileAggregatedV1"/></returns>
        [Route("{service}/{version}/{granularity}/{physicalQuantity}/{year}/{month}/{supplyPointCode}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<DailyLoadProfileAggregatedV1>))]
        public TrnWebApiResult Load(MdmServiceKind service, uint version, MdmLoadProfileGranularity granularity, MdmQuarterHourLoadProfileMeasureType physicalQuantity, int year, int month, string supplyPointCode, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var constraints = new DailyLoadProfileV1Constraints()
                    {
                        Service = service,
                        Version = version,
                        Granularity = granularity,
                        PhysicalQuantity = physicalQuantity,
                        Year = year,
                        Month = month,
                    };
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.DailyLoadProfileV1Service.LoadForApi(constraints, supplyPointCode, settings);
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
        /// Search daily load profile aggregated
        /// </summary>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="version">Version of daily load profile aggregated</param>
        /// <param name="granularity">See <see cref="MdmLoadProfileGranularity"/></param>
        /// <param name="physicalQuantity">See <see cref="MdmQuarterHourLoadProfileMeasureType"/></param>
        /// <param name="year">Year from of search. Year be shoud in format YYYY</param>
        /// <param name="month">Month from of search. 1: January, 2: February ... 12: December</param>
        /// <param name="filters">See <see cref="DailyLoadProfileV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="DailyLoadProfileAggregatedV1"/> that matched the search criteria</returns>
        [Route("{service}/{version}/{granularity}/{physicalQuantity}/{year}/{month}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<DailyLoadProfileAggregatedV1>>))]
        public TrnWebApiResult Search(MdmServiceKind service, uint version, MdmLoadProfileGranularity granularity, MdmQuarterHourLoadProfileMeasureType physicalQuantity, int year, int month, [FromUri] DailyLoadProfileV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var constraints = new DailyLoadProfileV1Constraints()
                    {
                        Service = service,
                        Version = version,
                        Granularity = granularity,
                        PhysicalQuantity = physicalQuantity,
                        Year = year,
                        Month = month,
                    };
                    filters = filters ?? new DailyLoadProfileV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.DailyLoadProfileV1Service.SearchForApi(constraints, filters, settings);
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
        /// Enqueue a report on daily load profile aggregated
        /// </summary>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="version">Version of daily load profile aggregated</param>
        /// <param name="granularity">See <see cref="MdmLoadProfileGranularity"/></param>
        /// <param name="physicalQuantity">See <see cref="MdmQuarterHourLoadProfileMeasureType"/></param>
        /// <param name="year">Year from of search. Year be shoud in format YYYY</param>
        /// <param name="month">Month from of search. 1: January, 2: February ... 12: December</param>
        /// <param name="filters">See <see cref="DailyLoadProfileV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnReportSettingsV1"/></param>
        /// <returns>The enqueued Report info</returns>
        [Route("{service}/{version}/{granularity}/{physicalQuantity}/{year}/{month}/reports")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwMassiveOperationInfoV1>))]
        public TrnWebApiResult EnqueueReport(MdmServiceKind service, uint version, MdmLoadProfileGranularity granularity, MdmQuarterHourLoadProfileMeasureType physicalQuantity, int year, int month, [FromUri] DailyLoadProfileV1Filters filters, [FromBody] TrnReportSettingsV1 settings)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var constraints = new DailyLoadProfileV1Constraints()
                    {
                        Service = service,
                        Version = version,
                        Granularity = granularity,
                        PhysicalQuantity = physicalQuantity,
                        Year = year,
                        Month = month,
                    };
                    filters = filters ?? new DailyLoadProfileV1Filters();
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