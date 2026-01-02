using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunicationPeriod;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceCommunicationPeriod;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseDevices;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceCommunicationPeriod
{
    public class DeviceCommunicationPeriodInfoV1UnitOfWork : ReportV1UnitOfWork<DeviceCommunicationPeriodInfoV1Constraints, WebDeviceCommunicationPeriodInfoV1Filters>, IDeviceCommunicationPeriodInfoV1UnitOfWork
    {
        private Lazy<IDeviceCommunicationPeriodInfoV1Service> _svc;


        public DeviceCommunicationPeriodInfoV1UnitOfWork(IMdmUnitOfWork parent)
           : base(parent)
        {
        }

        public DeviceCommunicationPeriodInfoV1UnitOfWork(IMdmContext context)
            : base(context)
        {
        }


        protected override void Initialize()
        {
            base.Initialize();
            _svc = new Lazy<IDeviceCommunicationPeriodInfoV1Service>(() =>
            {
                var repository = new DeviceCommunicationPeriodInfoV1DBRepository() { UnitOfWork = this };
                var repoTrigger = new EventTriggerV1DBRepository() { UnitOfWork = this };
                var repoWarehouse = new WarehouseDeviceV1DbRepository() { UnitOfWork = this };
                var repoCommunicationStatistic = new DeviceCommunicationSessionStatisticsRawDataV1DbRepository() { UnitOfWork = this };
                var service = new DeviceCommunicationPeriodV1Service(repository, repoTrigger, repoWarehouse, repoCommunicationStatistic) { UnitOfWork = this };
                return service;
            });
        }

        public IDeviceCommunicationPeriodInfoV1Service DeviceCommunicationPeriodInfoV1Service => _svc.Value;

        protected override void ValidateSearchConstraints(DeviceCommunicationPeriodInfoV1Constraints constraints)
        {
            //nothing to do here
        }

        protected override void ValidateSearchFilters(WebDeviceCommunicationPeriodInfoV1Filters filters)
        {
            DeviceCommunicationPeriodInfoV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(DeviceCommunicationPeriodInfoV1Constraints constraints, WebDeviceCommunicationPeriodInfoV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new DeviceCommunicationPeriodV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                DeviceCommunicationPeriodInfoV1Service = DeviceCommunicationPeriodInfoV1Service
            };

            return contentInfo;
        }
    }
}