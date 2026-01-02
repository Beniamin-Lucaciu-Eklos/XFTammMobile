using NPOI.POIFS.Properties;
using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseMeters;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Attachments;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseMeters;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WarehouseMeters
{
    public class WarehouseMeterV1UnitOfWork : ReportV1UnitOfWork<WarehouseMeterV1Constraints, WarehouseMeterV1Filters>, IWarehouseMeterV1UnitOfWork
    {
        private Lazy<IWarehouseMeterV1Service> _svcWarehouseMeterV1;


        public WarehouseMeterV1UnitOfWork(IMdmUnitOfWork parent)
                    : base(parent)
        {
        }

        public WarehouseMeterV1UnitOfWork(IMdmContext context)
            : base(context)
        {
         
        }
        protected override void Initialize()
        {
            base.Initialize();
            _svcWarehouseMeterV1 = new Lazy<IWarehouseMeterV1Service>(() =>
            {
                var repoWarehouseMeter = new WarehouseMeterV1DbRepository() { UnitOfWork = this };
                var repoAttachment = new AttachmentV1DbRepository() { UnitOfWork = this };
                var repoFileStorage = new FileStorageV1FileSystemRepository() { UnitOfWork = this };
                var service = new WarehouseMeterV1Service(repoWarehouseMeter, repoAttachment, repoFileStorage)
                { UnitOfWork = this };
                return service;
            });
        }

        public IWarehouseMeterV1Service WarehouseMeterV1Service => _svcWarehouseMeterV1.Value;

        protected override void ValidateSearchConstraints(WarehouseMeterV1Constraints constraints)
        {
            WarehouseMeterV1Service.ValidateSearchConstraints(constraints);
        }

        protected override void ValidateSearchFilters(WarehouseMeterV1Filters filters)
        {
            WarehouseMeterV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(WarehouseMeterV1Constraints constraints, WarehouseMeterV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new WarehouseMeterV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                WarehouseMeterService = WarehouseMeterV1Service
            };

            return contentInfo;
        }
    }
}
