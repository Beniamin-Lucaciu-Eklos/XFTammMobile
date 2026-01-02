using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Customers.Attachments;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Attachments;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Customers;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwMassiveOperation;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwNotifications;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Customers.Attachments
{
    public class CustomerAttachmentV1UnitOfWork : ReportV1UnitOfWork<ITrnConstraints, CustomerAttachmentInfoV1Filters>, ICustomerAttachmentV1UnitOfWork
    {
        private readonly Lazy<ICustomerAttachmentV1Service> _svcCustomerAttachmentV1;
        private readonly Lazy<IReportV1Service<ICustomerAttachmentV1UnitOfWork>> _svcReportV1;

        public CustomerAttachmentV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcCustomerAttachmentV1 = new Lazy<ICustomerAttachmentV1Service>(() =>
             {
                 var repoCustomer = new CustomerV1DbRepository() { UnitOfWork = this };
                 var repoAttachment = new AttachmentV1DbRepository() { UnitOfWork = this };
                 var service = new CustomerAttachmentV1Service(repoCustomer, repoAttachment) { UnitOfWork = this };
                 return service;
             });

            _svcReportV1 = new Lazy<IReportV1Service<ICustomerAttachmentV1UnitOfWork>>(() =>
             {
                 var repoOperations = new SwMassiveOperationV1DbRepository() { UnitOfWork = this };
                 var repoFileStorage = new FileStorageV1FileSystemRepository() { UnitOfWork = this };
                 var repoNotifications = new SwNotificationV1DbRepository() { UnitOfWork = this };
                 var service = new ReportV1Service<ICustomerAttachmentV1UnitOfWork>(repoOperations, repoFileStorage, repoNotifications)
                 { UnitOfWork = this };
                 return service;
             });
        }

        public ICustomerAttachmentV1Service CustomerAttachmentV1Service => _svcCustomerAttachmentV1.Value;

        public IReportV1Service ReportV1Service => _svcReportV1.Value;

        protected override void ValidateSearchConstraints(ITrnConstraints constraints)
        {
            //nothing to do here
        }

        protected override void ValidateSearchFilters(CustomerAttachmentInfoV1Filters filters)
        {
            CustomerAttachmentV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(ITrnConstraints constraints, CustomerAttachmentInfoV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new CustomerAttachmentV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                CustomerAttachmentService = CustomerAttachmentV1Service
            };

            return contentInfo;
        }
    }
}