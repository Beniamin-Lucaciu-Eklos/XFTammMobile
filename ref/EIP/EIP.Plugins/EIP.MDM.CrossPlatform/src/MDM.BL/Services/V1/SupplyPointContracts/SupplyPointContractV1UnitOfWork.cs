using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointContracts;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Attachments;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointContracts;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointContracts
{
    public class SupplyPointContractV1UnitOfWork : ReportV1UnitOfWork<SupplyPointContractV1Constraints, SupplyPointContractV1Filters>, ISupplyPointContractV1UnitOfWork
    {
        private readonly Lazy<ISupplyPointContractV1Service> _svcSupplyPointContractV1;

        public SupplyPointContractV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcSupplyPointContractV1 = new Lazy<ISupplyPointContractV1Service>(() =>
             {
                 var repoSupplyPointContract = new SupplyPointContractV1DbRepository() { UnitOfWork = this };
                 var repoAttachment = new AttachmentV1DbRepository() { UnitOfWork = this };
                 var repoFileStorage = new FileStorageV1FileSystemRepository() { UnitOfWork = this };
                 var service = new SupplyPointContractV1Service(repoSupplyPointContract, repoAttachment, repoFileStorage)
                 { UnitOfWork = this };
                 return service;
             });
        }

        public ISupplyPointContractV1Service SupplyPointContractV1Service => _svcSupplyPointContractV1.Value;

        protected override void ValidateSearchConstraints(SupplyPointContractV1Constraints constraints)
        {
            SupplyPointContractV1Service.ValidateSearchConstraints(constraints);
        }

        protected override void ValidateSearchFilters(SupplyPointContractV1Filters filters)
        {
            SupplyPointContractV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(SupplyPointContractV1Constraints constraints, SupplyPointContractV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new SupplyPointContractV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                SupplyPointContractService = SupplyPointContractV1Service
            };

            return contentInfo;
        }
    }
}