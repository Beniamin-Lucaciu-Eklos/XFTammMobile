using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.RealTime.SwMassiveOperations;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.LoadProfiles
{
    //[SwaggerTag("WebLoadProfileV1", AddToDocument = true, Description = @"Web: Load Profiles")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/quarterhourloadprofiles", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebQuarterHourLoadProfileV1Controller : MdmAuthorizedController<IQuarterHourLoadProfileV1UnitOfWork>
    {
        public WebQuarterHourLoadProfileV1Controller()
            : this(null)
        {
        }

        public WebQuarterHourLoadProfileV1Controller(IQuarterHourLoadProfileV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IQuarterHourLoadProfileV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetQuarterHourLoadProfileV1UnitOfWork(context);
        }

        /// <summary>
        /// Get quarter hourly load profile
        /// </summary>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="version">Version of quarter hourly load profile aggregated</param>
        /// <param name="granularity">See <see cref="MdmLoadProfileGranularity"/></param>
        /// <param name="physicalQuantity">See <see cref="MdmQuarterHourLoadProfileMeasureType"/></param> 
        /// <param name="year">Year from of search. Year be shoud in format YYYY</param>
        /// <param name="month">Month from of search. 1: January, 2: February ... 12: December</param>
        /// <param name="day">Day from of search. 1 to 31</param>
        /// <param name="supplyPointCode">Supply Point Code</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="QuarterHourlyLoadProfileAggregatedV1"/></returns>
        [Route("{service}/{version}/{granularity}/{physicalQuantity}/{year}/{month}/{day}/{supplyPointCode}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<QuarterHourlyLoadProfileAggregatedV1>))]
        public TrnWebApiResult Load(MdmServiceKind service, uint version, MdmLoadProfileGranularity granularity, MdmQuarterHourLoadProfileMeasureType physicalQuantity, int year, int month, int day, string supplyPointCode, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var constraints = new QuarterHourlyLoadProfileV1Constraints()
                    {
                        Service = service,
                        Version = version,
                        Granularity = granularity,
                        PhysicalQuantity = physicalQuantity,
                        YearFrom = year,
                        MonthFrom = month,
                        DayFrom = day,
                        YearTo = year,
                        MonthTo = month,
                        DayTo = day,
                    };
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.QuarterHourLoadProfileV1Service.LoadForApi(constraints, supplyPointCode, settings);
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
        /// Get Aggregate rates quarter hourly load profile
        /// </summary>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="version">Version of quarter hourly load profile aggregated</param>
        /// <param name="granularity">See <see cref="MdmLoadProfileGranularity"/></param>
        /// <param name="physicalQuantity">See <see cref="MdmQuarterHourLoadProfileMeasureType"/></param> 
        /// <param name="year">Year from of search. Year be shoud in format YYYY</param>
        /// <param name="month">Month from of search. 1: January, 2: February ... 12: December</param>        
        /// <param name="supplyPointCode">Supply Point Code</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="QuarterHourlyLoadProfileAggregatedV1"/></returns>
        [Route("rates/{service}/{version}/{granularity}/{physicalQuantity}/{year}/{month}/{supplyPointCode}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<RateStatistics>))]
        public TrnWebApiResult LoadRatesStatistics(MdmServiceKind service, uint version, MdmLoadProfileGranularity granularity, MdmQuarterHourLoadProfileMeasureType physicalQuantity, int year, int month, string supplyPointCode, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var constraints = new QuarterHourlyLoadProfileV1Constraints()
                    {
                        Service = service,
                        Version = version,
                        Granularity = granularity,
                        PhysicalQuantity = physicalQuantity,
                        YearFrom = year,
                        MonthFrom = month,
                        YearTo = year,
                        MonthTo = month
                    };
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.QuarterHourLoadProfileV1Service.LoadRateStatistics(constraints, supplyPointCode, settings);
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
        /// Search quarter hourly load profiles
        /// </summary>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="version">Version of quarter hourly load profile aggregated</param>
        /// <param name="granularity">See <see cref="MdmLoadProfileGranularity"/></param>
        /// <param name="physicalQuantity">See <see cref="MdmQuarterHourLoadProfileMeasureType"/></param>
        /// <param name="yearFrom">Year from of search. Year be shoud in format YYYY</param>
        /// <param name="monthFrom">Month from of search. 1: January, 2: February ... 12: December</param>
        /// <param name="dayFrom">Day from of search. 1 to 31</param>
        /// <param name="yearTo">Year to of search. Year be shoud in format YYYY</param>
        /// <param name="monthTo">Month to of search. 1: January, 2: February ... 12: December</param>
        /// <param name="dayTo">Day to of search. 1 to 31</param>
        /// <param name="filters">See <see cref="QuarterHourlyLoadProfileV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="QuarterHourlyLoadProfileAggregatedV1"/> that matched the search criteria</returns>
        [Route("{service}/{version}/{granularity}/{physicalQuantity}/{yearFrom}/{monthFrom}/{dayFrom}/{yearTo}/{monthTo}/{dayTo}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<QuarterHourlyLoadProfileAggregatedV1>>))]
        public TrnWebApiResult Search(MdmServiceKind service, uint version, MdmLoadProfileGranularity granularity, MdmQuarterHourLoadProfileMeasureType physicalQuantity, int yearFrom, int monthFrom, int dayFrom, int yearTo, int monthTo, int dayTo, [FromUri] QuarterHourlyLoadProfileV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var constraints = new QuarterHourlyLoadProfileV1Constraints()
                    {
                        Service = service,
                        Version = version,
                        Granularity = granularity,
                        PhysicalQuantity = physicalQuantity,
                        YearFrom = yearFrom,
                        MonthFrom = monthFrom,
                        DayFrom = dayFrom,
                        YearTo = yearTo,
                        MonthTo = monthTo,
                        DayTo = dayTo,
                    };
                    filters = filters ?? new QuarterHourlyLoadProfileV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.QuarterHourLoadProfileV1Service.SearchForApi(constraints, filters, settings);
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
        /// Enqueue a report on quarter hourly load profiles
        /// </summary>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="version">Version of quarter hourly load profile aggregated</param>
        /// <param name="granularity">See <see cref="MdmLoadProfileGranularity"/></param>
        /// <param name="physicalQuantity">See <see cref="MdmQuarterHourLoadProfileMeasureType"/></param>
        /// <param name="yearFrom">Year from of search. Year be shoud in format YYYY</param>
        /// <param name="monthFrom">Month from of search. 1: January, 2: February ... 12: December</param>
        /// <param name="dayFrom">Day from of search. 1 to 31</param>
        /// <param name="yearTo">Year to of search. Year be shoud in format YYYY</param>
        /// <param name="monthTo">Month to of search. 1: January, 2: February ... 12: December</param>
        /// <param name="dayTo">Day to of search. 1 to 31</param>
        /// <param name="filters">See <see cref="QuarterHourlyLoadProfileV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnReportSettingsV1"/></param>
        /// <returns>The enqueued Report info</returns>
        [Route("{service}/{version}/{granularity}/{physicalQuantity}/{yearFrom}/{monthFrom}/{dayFrom}/{yearTo}/{monthTo}/{dayTo}/reports")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwMassiveOperationInfoV1>))]
        public TrnWebApiResult EnqueueReport(MdmServiceKind service, uint version, MdmLoadProfileGranularity granularity, MdmQuarterHourLoadProfileMeasureType physicalQuantity, int yearFrom, int monthFrom, int dayFrom, int yearTo, int monthTo, int dayTo, [FromUri] QuarterHourlyLoadProfileV1Filters filters, [FromBody] TrnReportSettingsV1 settings)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var constraints = new QuarterHourlyLoadProfileV1Constraints()
                    {
                        Service = service,
                        Version = version,
                        Granularity = granularity,
                        PhysicalQuantity = physicalQuantity,
                        YearFrom = yearFrom,
                        MonthFrom = monthFrom,
                        DayFrom = dayFrom,
                        YearTo = yearTo,
                        MonthTo = monthTo,
                        DayTo = dayTo,
                    };
                    filters = filters ?? new QuarterHourlyLoadProfileV1Filters();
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