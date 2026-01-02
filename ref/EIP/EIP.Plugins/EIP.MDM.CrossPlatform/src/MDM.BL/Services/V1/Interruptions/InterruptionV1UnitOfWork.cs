using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Interruptions;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Interruptions;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Interruptions
{
    public class InterruptionV1UnitOfWork : ReportV1UnitOfWork<InterruptionV1Constraints, ElectricInterruptionV1Filters>, IInterruptionV1UnitOfWork
    {
        private readonly Lazy<IInterruptionV1Service> _svc;

        public InterruptionV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svc = new Lazy<IInterruptionV1Service>(() =>
            {
                var repository = new InterruptionV1DbRepository() { UnitOfWork = this };
                var service = new InterruptionV1Service(repository) { UnitOfWork = this };
                return service;
            });
        }

        public IInterruptionV1Service InterruptionV1Service => _svc.Value;

        protected override void ValidateSearchConstraints(InterruptionV1Constraints constraints)
        {
            //nothing to do here
        }

        protected override void ValidateSearchFilters(ElectricInterruptionV1Filters filters)
        {
            InterruptionV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(InterruptionV1Constraints constraints, ElectricInterruptionV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new InterruptionV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                InterruptionV1Service = InterruptionV1Service
            };

            return contentInfo;
        }
    }
}