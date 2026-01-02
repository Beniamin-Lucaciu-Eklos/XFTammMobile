using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointStatus;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Attachments;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointStatus;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointStatus
{
    public class SupplyPointStatusV1UnitOfWork : ReportV1UnitOfWork<SupplyPointStatusV1Constraints, SupplyPointStatusV1Filters>, ISupplyPointStatusV1UnitOfWork
    {
        private readonly Lazy<ISupplyPointStatusV1Service> _svcSupplyPointStatusV1;

        public SupplyPointStatusV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcSupplyPointStatusV1 = new Lazy<ISupplyPointStatusV1Service>(() =>
             {
                 var repoSupplyPointStatus = new SupplyPointStatusV1DbRepository() { UnitOfWork = this };
                 var repoAttachment = new AttachmentV1DbRepository() { UnitOfWork = this };
                 var repoFileStorage = new FileStorageV1FileSystemRepository() { UnitOfWork = this };
                 var service = new SupplyPointStatusV1Service(repoSupplyPointStatus, repoAttachment, repoFileStorage)
                 { UnitOfWork = this };
                 return service;
             });
        }

        public ISupplyPointStatusV1Service SupplyPointStatusV1Service => _svcSupplyPointStatusV1.Value;

        protected override void ValidateSearchConstraints(SupplyPointStatusV1Constraints constraints)
        {
            SupplyPointStatusV1Service.ValidateSearchConstraints(constraints);
        }

        protected override void ValidateSearchFilters(SupplyPointStatusV1Filters filters)
        {
            SupplyPointStatusV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(SupplyPointStatusV1Constraints constraints, SupplyPointStatusV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new SupplyPointStatusV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                SupplyPointStatusService = SupplyPointStatusV1Service
            };

            return contentInfo;
        }
    }
}
