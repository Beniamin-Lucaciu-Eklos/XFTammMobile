using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.Daily;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.QuarterHourLoadProfiles;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.LoadProfiles
{
    public class DailyLoadProfileV1UnitOfWork : ReportV1UnitOfWork<DailyLoadProfileV1Constraints, DailyLoadProfileV1Filters>, IDailyLoadProfileV1UnitOfWork
    {
        private readonly Lazy<IDailyLoadProfileV1Service> _svcReadingV1;

        public DailyLoadProfileV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcReadingV1 = new Lazy<IDailyLoadProfileV1Service>(() =>
             {
                 var repository = new QuarterHourLoadProfileV1DbRepository() { UnitOfWork = this };
                 var service = new DailyLoadProfileV1Service(repository) { UnitOfWork = this };
                 return service;
             });
        }

        public IDailyLoadProfileV1Service DailyLoadProfileV1Service => _svcReadingV1.Value;

        protected override void ValidateSearchConstraints(DailyLoadProfileV1Constraints constraints)
        {
            DailyLoadProfileV1Service.ValidateSearchConstraints(constraints);
        }

        protected override void ValidateSearchFilters(DailyLoadProfileV1Filters filters)
        {
            DailyLoadProfileV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(DailyLoadProfileV1Constraints constraints, DailyLoadProfileV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new DailyLoadProfileV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                DailyLoadProfileService = DailyLoadProfileV1Service
            };

            return contentInfo;
        }
    }
}