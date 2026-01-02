using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RegisteredMeters;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Attachments;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.RegisteredMeters;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.RegisteredMeters
{
    public class RegisteredMeterV1UnitOfWork : ReportV1UnitOfWork<RegisteredMeterV1Constraints, RegisteredMeterV1Filters>, IRegisteredMeterV1UnitOfWork
    {
        private readonly Lazy<IRegisteredMeterV1Service> _svcRegisteredMeterV1;

        public RegisteredMeterV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcRegisteredMeterV1 = new Lazy<IRegisteredMeterV1Service>(() =>
             {
                 var repoRegisteredMeter = new RegisteredMeterV1DbRepository() { UnitOfWork = this };
                 var repoAttachment = new AttachmentV1DbRepository() { UnitOfWork = this };
                 var repoFileStorage = new FileStorageV1FileSystemRepository() { UnitOfWork = this };
                 var service = new RegisteredMeterV1Service(repoRegisteredMeter, repoAttachment, repoFileStorage)
                 { UnitOfWork = this };
                 return service;
             });
        }

        public IRegisteredMeterV1Service RegisteredMeterV1Service => _svcRegisteredMeterV1.Value;

        protected override void ValidateSearchConstraints(RegisteredMeterV1Constraints constraints)
        {
            RegisteredMeterV1Service.ValidateSearchConstraints(constraints);
        }

        protected override void ValidateSearchFilters(RegisteredMeterV1Filters filters)
        {
            RegisteredMeterV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(RegisteredMeterV1Constraints constraints, RegisteredMeterV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new RegisteredMeterV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                RegisteredMeterService = RegisteredMeterV1Service
            };

            return contentInfo;
        }
    }
}
