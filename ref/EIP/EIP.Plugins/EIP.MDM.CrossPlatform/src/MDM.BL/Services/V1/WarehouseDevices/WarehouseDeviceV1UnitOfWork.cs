using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Attachments;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseDevices;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WarehouseDevices
{
    public class WarehouseDeviceV1UnitOfWork : ReportV1UnitOfWork<WarehouseDeviceV1Constraints, WarehouseDeviceV1Filters>, IWarehouseDeviceV1UnitOfWork
    {
        private Lazy<IWarehouseDeviceV1Service> _svcWarehouseDeviceV1;

        public WarehouseDeviceV1UnitOfWork(IMdmUnitOfWork parent)
            : base(parent)
        {
        }

        public WarehouseDeviceV1UnitOfWork(IMdmContext context)
            : base(context)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            _svcWarehouseDeviceV1 = new Lazy<IWarehouseDeviceV1Service>(() =>
            {
                var repoWarehouseDevice = new WarehouseDeviceV1DbRepository() { UnitOfWork = this };
                var repoFileStorage = new FileStorageV1FileSystemRepository() { UnitOfWork = this };
                var repoTrigger = new EventTriggerV1DBRepository() { UnitOfWork = this };
                var repoHesPlugin = new HesPluginV1DbRepository() { UnitOfWork = this };

                var service = new WarehouseDeviceV1Service(repoWarehouseDevice, repoFileStorage, repoTrigger, repoHesPlugin)
                { UnitOfWork = this };
                return service;
            });
        }

        public IWarehouseDeviceV1Service WarehouseDeviceV1Service => _svcWarehouseDeviceV1.Value;

        protected override void ValidateSearchConstraints(WarehouseDeviceV1Constraints constraints)
        {
            WarehouseDeviceV1Service.ValidateSearchConstraints(constraints);
        }

        protected override void ValidateSearchFilters(WarehouseDeviceV1Filters filters)
        {
            WarehouseDeviceV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(WarehouseDeviceV1Constraints constraints, WarehouseDeviceV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new WarehouseDeviceV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                WarehouseDeviceService = WarehouseDeviceV1Service
            };

            return contentInfo;
        }
    }
}
