using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.Hourly;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HourlyLoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.QuarterHourLoadProfiles;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.LoadProfiles
{
    public class HourlyLoadProfileV1UnitOfWork : ReportV1UnitOfWork<HourlyLoadProfileV1Constraints, HourlyLoadProfileV1Filters>, IHourlyLoadProfileV1UnitOfWork
    {
        private readonly Lazy<IHourlyLoadProfileV1Service> _svcReadingV1;

        public HourlyLoadProfileV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcReadingV1 = new Lazy<IHourlyLoadProfileV1Service>(() =>
             {
                 var repository = new QuarterHourLoadProfileV1DbRepository() { UnitOfWork = this };
                 var hourlyLoadProfileRawDataRepository = new HourlyLoadProfileRawDataV1DbRepository() { UnitOfWork = this };
                 var unknownHourlyLoadProfileExportRepository = new UnknownHourlyLoadProfileExportV1DbRepository { UnitOfWork = this };

                 var service = new HourlyLoadProfileV1Service(repository, hourlyLoadProfileRawDataRepository, unknownHourlyLoadProfileExportRepository) { UnitOfWork = this };
                 return service;
             });
        }

        public IHourlyLoadProfileV1Service HourlyLoadProfileV1Service => _svcReadingV1.Value;

        protected override void ValidateSearchConstraints(HourlyLoadProfileV1Constraints constraints)
        {
            HourlyLoadProfileV1Service.ValidateSearchConstraints(constraints);
        }

        protected override void ValidateSearchFilters(HourlyLoadProfileV1Filters filters)
        {
            HourlyLoadProfileV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(HourlyLoadProfileV1Constraints constraints, HourlyLoadProfileV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new HourlyLoadProfileV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                HourlyLoadProfileService = HourlyLoadProfileV1Service
            };

            return contentInfo;
        }
    }
}