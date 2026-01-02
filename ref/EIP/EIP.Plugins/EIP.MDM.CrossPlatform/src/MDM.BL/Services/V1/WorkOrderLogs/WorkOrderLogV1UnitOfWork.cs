using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrderLogs;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders
{
    public class WorkOrderLogV1UnitOfWork : ReportV1UnitOfWork<WorkOrderLogV1Constraints, WorkOrderLogV1Filters>, IWorkOrderLogV1UnitOfWork
    {
        private readonly Lazy<IWorkOrderLogV1Service> _svcWorkOrderLogV1;

        public WorkOrderLogV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcWorkOrderLogV1 = new Lazy<IWorkOrderLogV1Service>(() =>
            {
                var repository = new WorkOrderLogV1DbRepository() { UnitOfWork = this };
                var service = new WorkOrderLogV1Service(repository) { UnitOfWork = this };
                return service;
            });
        }

        public IWorkOrderLogV1Service WorkOrderLogV1Service => _svcWorkOrderLogV1.Value;

        protected override void ValidateSearchConstraints(WorkOrderLogV1Constraints constraints)
        {
            WorkOrderLogV1Service.ValidateSearchConstraints(constraints);
        }

        protected override void ValidateSearchFilters(WorkOrderLogV1Filters filters)
        {
            WorkOrderLogV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(WorkOrderLogV1Constraints constraints, WorkOrderLogV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new WorkOrderLogV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                WorkOrderLogService = WorkOrderLogV1Service
            };

            return contentInfo;
        }
    }
}