using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Attachments;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseDevices;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointMeters
{
    public class SupplyPointMeterV1UnitOfWork : ReportV1UnitOfWork<SupplyPointMeterV1Constraints, SupplyPointMeterV1Filters>, ISupplyPointMeterV1UnitOfWork
    {
        private Lazy<ISupplyPointMeterV1Service> _svcSupplyPointMeterV1;

        public SupplyPointMeterV1UnitOfWork(IMdmUnitOfWork parent)
    : base(parent)
        {
        }

        public SupplyPointMeterV1UnitOfWork(IMdmContext context)
            : base(context)
        {

        }
        protected override void Initialize()
        {
            base.Initialize();

            _svcSupplyPointMeterV1 = new Lazy<ISupplyPointMeterV1Service>(() =>
            {
                var repoSupplyPointMeter = new SupplyPointMeterV1DbRepository() { UnitOfWork = this };
                var repoFileStorage = new FileStorageV1FileSystemRepository() { UnitOfWork = this };
                var repoEventTrigger = new EventTriggerV1DBRepository() { UnitOfWork = this };
                var service = new SupplyPointMeterV1Service(repoSupplyPointMeter, repoFileStorage, repoEventTrigger)
                { UnitOfWork = this };
                return service;
            });
        }
        public ISupplyPointMeterV1Service SupplyPointMeterV1Service => _svcSupplyPointMeterV1.Value;

        protected override void ValidateSearchConstraints(SupplyPointMeterV1Constraints constraints)
        {
            SupplyPointMeterV1Service.ValidateSearchConstraints(constraints);
        }

        protected override void ValidateSearchFilters(SupplyPointMeterV1Filters filters)
        {
            SupplyPointMeterV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(SupplyPointMeterV1Constraints constraints, SupplyPointMeterV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new SupplyPointMeterV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                SupplyPointMeterService = SupplyPointMeterV1Service
            };

            return contentInfo;
        }
    }
}