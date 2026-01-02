using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.Monthly;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.QuarterHourLoadProfiles;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.LoadProfiles
{
    public class MonthlyLoadProfileV1UnitOfWork : ReportV1UnitOfWork<MonthlyLoadProfileV1Constraints, MonthlyLoadProfileV1Filters>, IMonthlyLoadProfileV1UnitOfWork
    {
        private readonly Lazy<IMonthlyLoadProfileV1Service> _svcReadingV1;

        public MonthlyLoadProfileV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcReadingV1 = new Lazy<IMonthlyLoadProfileV1Service>(() =>
             {
                 var repository = new QuarterHourLoadProfileV1DbRepository() { UnitOfWork = this };
                 var service = new MonthlyLoadProfileV1Service(repository) { UnitOfWork = this };
                 return service;
             });
        }

        public IMonthlyLoadProfileV1Service MonthlyLoadProfileV1Service => _svcReadingV1.Value;

        protected override void ValidateSearchConstraints(MonthlyLoadProfileV1Constraints constraints)
        {
            MonthlyLoadProfileV1Service.ValidateSearchConstraints(constraints);
        }

        protected override void ValidateSearchFilters(MonthlyLoadProfileV1Filters filters)
        {
            MonthlyLoadProfileV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(MonthlyLoadProfileV1Constraints constraints, MonthlyLoadProfileV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new MonthlyLoadProfileV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                MontlyLoadProfileService = MonthlyLoadProfileV1Service
            };

            return contentInfo;
        }
    }
}