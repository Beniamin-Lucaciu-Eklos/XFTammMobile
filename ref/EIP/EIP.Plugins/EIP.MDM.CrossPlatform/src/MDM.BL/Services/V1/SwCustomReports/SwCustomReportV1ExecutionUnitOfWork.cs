using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwCustomReports;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwCustomReports;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SwCustomReports
{
    public class SwCustomReportV1ExecutionUnitOfWork : ReportV1UnitOfWork<ITrnConstraints, SwCustomReportV1ExecutionFilters>, ISwCustomReportV1ExecutionUnitOfWork
    {
        private readonly Lazy<ISwCustomReportV1Service> _svcSwCustomReportV1;

        public SwCustomReportV1ExecutionUnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcSwCustomReportV1 = new Lazy<ISwCustomReportV1Service>(() =>
             {
                 var repository = new SwCustomReportV1DbRepository() { UnitOfWork = this };
                 var service = new SwCustomReportV1Service(repository) { UnitOfWork = this };
                 return service;
             });
        }

        public ISwCustomReportV1Service SwCustomReportV1Service => _svcSwCustomReportV1.Value;

        protected override void ValidateSearchConstraints(ITrnConstraints constraints)
        {
            //nothing to do here
        }

        protected override void ValidateSearchFilters(SwCustomReportV1ExecutionFilters filters)
        {
            SwCustomReportV1Service.ValidateSearchFiltersForExecution(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(ITrnConstraints constraints, SwCustomReportV1ExecutionFilters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new SwCustomReportV1ExecutionReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                SwCustomReportService = SwCustomReportV1Service
            };

            return contentInfo;
        }
    }
}