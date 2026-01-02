using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseConnectedEquipments;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Attachments;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseConnectedEquipments;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WarehouseConnectedEquipments
{
    public class WarehouseConnectedEquipmentV1UnitOfWork : ReportV1UnitOfWork<WarehouseConnectedEquipmentV1Constraints, WarehouseConnectedEquipmentV1Filters>, IWarehouseConnectedEquipmentV1UnitOfWork
    {
        private readonly Lazy<IWarehouseConnectedEquipmentV1Service> _svcWarehouseConnectedEquipmentV1;

        public WarehouseConnectedEquipmentV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcWarehouseConnectedEquipmentV1 = new Lazy<IWarehouseConnectedEquipmentV1Service>(() =>
             {
                 var repoWarehouseConnectedEquipment = new WarehouseConnectedEquipmentV1DbRepository() { UnitOfWork = this };
                 var repoAttachment = new AttachmentV1DbRepository() { UnitOfWork = this };
                 var repoFileStorage = new FileStorageV1FileSystemRepository() { UnitOfWork = this };
                 var service = new WarehouseConnectedEquipmentV1Service(repoWarehouseConnectedEquipment, repoAttachment, repoFileStorage)
                 { UnitOfWork = this };
                 return service;
             });
        }

        public IWarehouseConnectedEquipmentV1Service WarehouseConnectedEquipmentV1Service => _svcWarehouseConnectedEquipmentV1.Value;

        protected override void ValidateSearchConstraints(WarehouseConnectedEquipmentV1Constraints constraints)
        {
            WarehouseConnectedEquipmentV1Service.ValidateSearchConstraints(constraints);
        }

        protected override void ValidateSearchFilters(WarehouseConnectedEquipmentV1Filters filters)
        {
            WarehouseConnectedEquipmentV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(WarehouseConnectedEquipmentV1Constraints constraints, WarehouseConnectedEquipmentV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new WarehouseConnectedEquipmentV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                WarehouseConnectedEquipmentService = WarehouseConnectedEquipmentV1Service
            };

            return contentInfo;
        }
    }
}
