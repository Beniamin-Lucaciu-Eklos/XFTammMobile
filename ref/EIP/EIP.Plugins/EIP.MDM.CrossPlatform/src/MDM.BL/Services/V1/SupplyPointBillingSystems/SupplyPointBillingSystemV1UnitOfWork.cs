using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointBillingSystems;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Attachments;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointBillingSystems;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointBillingSystems
{
    public class SupplyPointBillingSystemV1UnitOfWork : ReportV1UnitOfWork<SupplyPointBillingSystemV1Constraints, SupplyPointBillingSystemV1Filters>, ISupplyPointBillingSystemV1UnitOfWork
    {
        private readonly Lazy<ISupplyPointBillingSystemV1Service> _svcSupplyPointBillingSystemV1;

        public SupplyPointBillingSystemV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcSupplyPointBillingSystemV1 = new Lazy<ISupplyPointBillingSystemV1Service>(() =>
             {
                 var repoSupplyPointBillingSystem = new SupplyPointBillingSystemV1DbRepository() { UnitOfWork = this };
                 var repoAttachment = new AttachmentV1DbRepository() { UnitOfWork = this };
                 var repoFileStorage = new FileStorageV1FileSystemRepository() { UnitOfWork = this };
                 var service = new SupplyPointBillingSystemV1Service(repoSupplyPointBillingSystem, repoAttachment, repoFileStorage)
                 { UnitOfWork = this };
                 return service;
             });
        }

        public ISupplyPointBillingSystemV1Service SupplyPointBillingSystemV1Service => _svcSupplyPointBillingSystemV1.Value;

        protected override void ValidateSearchConstraints(SupplyPointBillingSystemV1Constraints constraints)
        {
            SupplyPointBillingSystemV1Service.ValidateSearchConstraints(constraints);
        }

        protected override void ValidateSearchFilters(SupplyPointBillingSystemV1Filters filters)
        {
            SupplyPointBillingSystemV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(SupplyPointBillingSystemV1Constraints constraints, SupplyPointBillingSystemV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new SupplyPointBillingSystemV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                SupplyPointBillingSystemService = SupplyPointBillingSystemV1Service
            };

            return contentInfo;
        }
    }
}
