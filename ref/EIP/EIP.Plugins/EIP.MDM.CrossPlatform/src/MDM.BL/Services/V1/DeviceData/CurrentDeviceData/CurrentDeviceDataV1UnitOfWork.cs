using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceData;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceData
{
    public class CurrentDeviceDataV1UnitOfWork : ReportV1UnitOfWork<CurrentDeviceDataV1Constraints, CurrentDeviceDataV1Filters>, ICurrentDeviceDataV1UnitOfWork
    {
        private readonly Lazy<ICurrentDeviceDataV1Service> _svc;

        public CurrentDeviceDataV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svc = new Lazy<ICurrentDeviceDataV1Service>(() =>
            {
                var repository = new DeviceDataV1DbRepository() { UnitOfWork = this };

                var service = new CurrentDeviceDataV1Service(repository) { UnitOfWork = this };

                return service;
            });

        }

        public ICurrentDeviceDataV1Service CurrentDeviceDataV1Service => _svc.Value;

        protected override void ValidateSearchConstraints(CurrentDeviceDataV1Constraints constraints)
        {
            CurrentDeviceDataV1Service.ValidateSearchConstraints(constraints);
        }

        protected override void ValidateSearchFilters(CurrentDeviceDataV1Filters filters)
        {
            CurrentDeviceDataV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(CurrentDeviceDataV1Constraints constraints, CurrentDeviceDataV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new CurrentDeviceDataV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                Service = CurrentDeviceDataV1Service
            };
            return contentInfo;
        }
    }
}