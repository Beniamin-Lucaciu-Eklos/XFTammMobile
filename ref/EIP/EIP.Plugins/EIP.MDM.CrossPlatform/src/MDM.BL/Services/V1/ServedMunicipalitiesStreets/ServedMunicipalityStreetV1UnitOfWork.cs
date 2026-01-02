using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ServedMunicipalitiesStreets;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Attachments;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.ServedMunicipalitiesStreets;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.ServedMunicipalitiesStreets
{
    public class ServedMunicipalityStreetV1UnitOfWork : ReportV1UnitOfWork<ServedMunicipalityStreetV1Constraints, ServedMunicipalityStreetV1Filters>, IServedMunicipalityStreetV1UnitOfWork
    {
        private readonly Lazy<IServedMunicipalityStreetV1Service> _svcServedMunicipalityStreetV1;

        public ServedMunicipalityStreetV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcServedMunicipalityStreetV1 = new Lazy<IServedMunicipalityStreetV1Service>(() =>
             {
                 var repoServedMunicipalityStreet = new ServedMunicipalityStreetV1DbRepository() { UnitOfWork = this };
                 var repoAttachment = new AttachmentV1DbRepository() { UnitOfWork = this };
                 var repoFileStorage = new FileStorageV1FileSystemRepository() { UnitOfWork = this };
                 var service = new ServedMunicipalityStreetV1Service(repoServedMunicipalityStreet, repoAttachment, repoFileStorage)
                 { UnitOfWork = this };
                 return service;
             });
        }

        public IServedMunicipalityStreetV1Service ServedMunicipalityStreetV1Service => _svcServedMunicipalityStreetV1.Value;

        protected override void ValidateSearchConstraints(ServedMunicipalityStreetV1Constraints constraints)
        {
            ServedMunicipalityStreetV1Service.ValidateSearchConstraints(constraints);
        }

        protected override void ValidateSearchFilters(ServedMunicipalityStreetV1Filters filters)
        {
            ServedMunicipalityStreetV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(ServedMunicipalityStreetV1Constraints constraints, ServedMunicipalityStreetV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new ServedMunicipalityStreetV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                ServedMunicipalityStreetService = ServedMunicipalityStreetV1Service
            };

            return contentInfo;
        }
    }
}
