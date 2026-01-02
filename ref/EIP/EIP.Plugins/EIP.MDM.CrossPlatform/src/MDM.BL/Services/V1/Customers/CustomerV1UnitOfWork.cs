using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Customers;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Attachments;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Customers;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.FileStorage;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Customers
{
    public class CustomerV1UnitOfWork : ReportV1UnitOfWork<ITrnConstraints, CustomerV1Filters>, ICustomerV1UnitOfWork
    {
        private readonly Lazy<ICustomerV1Service> _svcCustomerV1;

        public CustomerV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcCustomerV1 = new Lazy<ICustomerV1Service>(() =>
             {
                 var repoCustomer = new CustomerV1DbRepository() { UnitOfWork = this };
                 var repoAttachment = new AttachmentV1DbRepository() { UnitOfWork = this };
                 var repoFileStorage = new FileStorageV1FileSystemRepository() { UnitOfWork = this };
                 var service = new CustomerV1Service(repoCustomer, repoAttachment, repoFileStorage) { UnitOfWork = this };
                 return service;
             });
        }

        public ICustomerV1Service CustomerV1Service => _svcCustomerV1.Value;

        protected override void ValidateSearchConstraints(ITrnConstraints constraints)
        {
            //nothing to do here
        }

        protected override void ValidateSearchFilters(CustomerV1Filters filters)
        {
            CustomerV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(ITrnConstraints constraints, CustomerV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new CustomerV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                CustomerService = CustomerV1Service
            };

            return contentInfo;
        }
    }
}
