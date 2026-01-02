using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwChangeLogs;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwChangeLogs;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SwChangeLogs
{
    public class SwChangeLogV1UnitOfWork : ReportV1UnitOfWork<ITrnConstraints, SwChangeLogV1Filters>, ISwChangeLogV1UnitOfWork
    {
        private readonly Lazy<ISwChangeLogV1Service> _svcSwChangeLogV1;

        public SwChangeLogV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcSwChangeLogV1 = new Lazy<ISwChangeLogV1Service>(() =>
             {
                 var repository = new SwChangeLogV1DbRepository() { UnitOfWork = this };
                 var service = new SwChangeLogV1Service(repository) { UnitOfWork = this };
                 return service;
             });
        }

        public ISwChangeLogV1Service SwChangeLogV1Service => _svcSwChangeLogV1.Value;

        protected override void ValidateSearchConstraints(ITrnConstraints constraints)
        {
            //nothing to do here
        }

        protected override void ValidateSearchFilters(SwChangeLogV1Filters filters)
        {
            SwChangeLogV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(ITrnConstraints constraints, SwChangeLogV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new SwChangeLogV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                SwChangeLogService = SwChangeLogV1Service
            };

            return contentInfo;
        }
    }
}