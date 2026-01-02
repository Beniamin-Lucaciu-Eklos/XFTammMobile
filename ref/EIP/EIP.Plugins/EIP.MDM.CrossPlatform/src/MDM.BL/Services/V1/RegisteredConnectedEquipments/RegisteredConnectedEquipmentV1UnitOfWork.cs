using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RegisteredConnectedEquipments;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Attachments;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.RegisteredConnectedEquipments;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.RegisteredConnectedEquipments
{
    public class RegisteredConnectedEquipmentV1UnitOfWork : ReportV1UnitOfWork<RegisteredConnectedEquipmentV1Constraints, RegisteredConnectedEquipmentV1Filters>, IRegisteredConnectedEquipmentV1UnitOfWork
    {
        private readonly Lazy<IRegisteredConnectedEquipmentV1Service> _svcRegisteredConnectedEquipmentV1;

        public RegisteredConnectedEquipmentV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcRegisteredConnectedEquipmentV1 = new Lazy<IRegisteredConnectedEquipmentV1Service>(() =>
             {
                 var repoRegisteredConnectedEquipment = new RegisteredConnectedEquipmentV1DbRepository() { UnitOfWork = this };
                 var repoAttachment = new AttachmentV1DbRepository() { UnitOfWork = this };
                 var repoFileStorage = new FileStorageV1FileSystemRepository() { UnitOfWork = this };
                 var service = new RegisteredConnectedEquipmentV1Service(repoRegisteredConnectedEquipment, repoAttachment, repoFileStorage)
                 { UnitOfWork = this };
                 return service;
             });
        }

        public IRegisteredConnectedEquipmentV1Service RegisteredConnectedEquipmentV1Service => _svcRegisteredConnectedEquipmentV1.Value;

        protected override void ValidateSearchConstraints(RegisteredConnectedEquipmentV1Constraints constraints)
        {
            RegisteredConnectedEquipmentV1Service.ValidateSearchConstraints(constraints);
        }

        protected override void ValidateSearchFilters(RegisteredConnectedEquipmentV1Filters filters)
        {
            RegisteredConnectedEquipmentV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(RegisteredConnectedEquipmentV1Constraints constraints, RegisteredConnectedEquipmentV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new RegisteredConnectedEquipmentV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                RegisteredConnectedEquipmentService = RegisteredConnectedEquipmentV1Service
            };

            return contentInfo;
        }
    }
}
