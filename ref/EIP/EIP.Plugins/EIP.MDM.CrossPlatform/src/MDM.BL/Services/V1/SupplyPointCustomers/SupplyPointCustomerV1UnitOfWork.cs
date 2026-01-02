using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointCustomers;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Attachments;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointCustomers;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointCustomers
{
    public class SupplyPointCustomerV1UnitOfWork : ReportV1UnitOfWork<SupplyPointCustomerV1Constraints, SupplyPointCustomerV1Filters>, ISupplyPointCustomerV1UnitOfWork
    {
        private readonly Lazy<ISupplyPointCustomerV1Service> _svcSupplyPointCustomerV1;

        public SupplyPointCustomerV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcSupplyPointCustomerV1 = new Lazy<ISupplyPointCustomerV1Service>(() =>
             {
                 var repoSupplyPointCustomer = new SupplyPointCustomerV1DbRepository() { UnitOfWork = this };
                 var repoAttachment = new AttachmentV1DbRepository() { UnitOfWork = this };
                 var repoFileStorage = new FileStorageV1FileSystemRepository() { UnitOfWork = this };
                 var service = new SupplyPointCustomerV1Service(repoSupplyPointCustomer, repoAttachment, repoFileStorage)
                 { UnitOfWork = this };
                 return service;
             });
        }

        public ISupplyPointCustomerV1Service SupplyPointCustomerV1Service => _svcSupplyPointCustomerV1.Value;

        protected override void ValidateSearchConstraints(SupplyPointCustomerV1Constraints constraints)
        {
            if (!constraints.Service.HasDefinedValue())
                throw new TrnWrongParameterException(Resources, MdmProperty.Service.ToKvp(constraints.Service));
        }

        protected override void ValidateSearchFilters(SupplyPointCustomerV1Filters filters)
        {
            SupplyPointCustomerV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(SupplyPointCustomerV1Constraints constraints, SupplyPointCustomerV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new SupplyPointCustomerV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                SupplyPointCustomerService = SupplyPointCustomerV1Service
            };

            return contentInfo;
        }
    }
}
