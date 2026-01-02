using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceCommunication;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceCommunication
{
    public class DeviceCommunicationSessionStatisticsRejectedV1UnitOfWork : ReportV1UnitOfWork<DeviceCommunicationSessionStatisticsRejectedV1Constraints, DeviceCommunicationSessionStatisticsRejectedExtendedV1Filters>, IDeviceCommunicationSessionStatisticsRejectedV1UnitOfWork
    {
        private Lazy<IDeviceCommunicationSessionStatisticsRejectedV1Service> _svc;

        public DeviceCommunicationSessionStatisticsRejectedV1UnitOfWork(IMdmUnitOfWork parent)
            : base(parent)
        {
            InitializeService();
        }

        public DeviceCommunicationSessionStatisticsRejectedV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            InitializeService();
        }

        protected void InitializeService()
        {
            _svc = new Lazy<IDeviceCommunicationSessionStatisticsRejectedV1Service>(() =>
            {
                var repository = new DeviceCommunicationSessionStatisticsRejectedV1DbRepository() { UnitOfWork = this };
                var service = new DeviceCommunicationSessionStatisticsRejectedV1Service(repository) { UnitOfWork = this };
                return service;
            });
        }

        public IDeviceCommunicationSessionStatisticsRejectedV1Service DeviceCommunicationSessionStatisticsRejectedV1Service => _svc.Value;

        protected override void ValidateSearchConstraints(DeviceCommunicationSessionStatisticsRejectedV1Constraints constraints)
        {
            DeviceCommunicationSessionStatisticsRejectedV1Service.ValidateSearchConstraints(constraints);
        }

        protected override void ValidateSearchFilters(DeviceCommunicationSessionStatisticsRejectedExtendedV1Filters filters)
        {
            DeviceCommunicationSessionStatisticsRejectedV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(DeviceCommunicationSessionStatisticsRejectedV1Constraints constraints, DeviceCommunicationSessionStatisticsRejectedExtendedV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new DeviceCommunicationSessionStatisticsRejectedV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                Service = DeviceCommunicationSessionStatisticsRejectedV1Service
            };
            return contentInfo;
        }
    }
}