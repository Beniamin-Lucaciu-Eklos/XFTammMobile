using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointConnectedEquipments;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Attachments;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointConnectedEquipments;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointConnectedEquipments
{
    public class SupplyPointConnectedEquipmentV1UnitOfWork : ReportV1UnitOfWork<SupplyPointConnectedEquipmentV1Constraints, SupplyPointConnectedEquipmentV1Filters>, ISupplyPointConnectedEquipmentV1UnitOfWork
    {
        private readonly Lazy<ISupplyPointConnectedEquipmentV1Service> _svcSupplyPointConnectedEquipmentV1;

        public SupplyPointConnectedEquipmentV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcSupplyPointConnectedEquipmentV1 = new Lazy<ISupplyPointConnectedEquipmentV1Service>(() =>
             {
                 var repoSupplyPointConnectedEquipment = new SupplyPointConnectedEquipmentV1DbRepository() { UnitOfWork = this };
                 var repoAttachment = new AttachmentV1DbRepository() { UnitOfWork = this };
                 var repoFileStorage = new FileStorageV1FileSystemRepository() { UnitOfWork = this };
                 var service = new SupplyPointConnectedEquipmentV1Service(repoSupplyPointConnectedEquipment, repoAttachment, repoFileStorage)
                 { UnitOfWork = this };
                 return service;
             });
        }

        public ISupplyPointConnectedEquipmentV1Service SupplyPointConnectedEquipmentV1Service => _svcSupplyPointConnectedEquipmentV1.Value;

        protected override void ValidateSearchConstraints(SupplyPointConnectedEquipmentV1Constraints constraints)
        {
            if (!constraints.Service.HasDefinedValue())
                throw new TrnWrongParameterException(Resources, MdmProperty.Service.ToKvp(constraints.Service));
        }

        protected override void ValidateSearchFilters(SupplyPointConnectedEquipmentV1Filters filters)
        {
            SupplyPointConnectedEquipmentV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(SupplyPointConnectedEquipmentV1Constraints constraints, SupplyPointConnectedEquipmentV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new SupplyPointConnectedEquipmentV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                SupplyPointConnectedEquipmentService = SupplyPointConnectedEquipmentV1Service
            };

            return contentInfo;
        }
    }
}