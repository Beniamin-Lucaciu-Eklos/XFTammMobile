using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ServedMunicipalities;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Attachments;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.ServedMunicipalities;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.ServedMunicipalities
{
    public class ServedMunicipalityV1UnitOfWork : ReportV1UnitOfWork<ServedMunicipalityV1Constraints, ServedMunicipalityV1Filters>, IServedMunicipalityV1UnitOfWork
    {
        private readonly Lazy<IServedMunicipalityV1Service> _svcServedMunicipalityV1;

        public ServedMunicipalityV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcServedMunicipalityV1 = new Lazy<IServedMunicipalityV1Service>(() =>
             {
                 var repoServedMunicipality = new ServedMunicipalityV1DbRepository() { UnitOfWork = this };
                 var repoAttachment = new AttachmentV1DbRepository() { UnitOfWork = this };
                 var repoFileStorage = new FileStorageV1FileSystemRepository() { UnitOfWork = this };
                 var service = new ServedMunicipalityV1Service(repoServedMunicipality, repoAttachment, repoFileStorage) { UnitOfWork = this };
                 return service;
             });
        }

        public IServedMunicipalityV1Service ServedMunicipalityV1Service => _svcServedMunicipalityV1.Value;

        protected override void ValidateSearchConstraints(ServedMunicipalityV1Constraints constraints)
        {
            ServedMunicipalityV1Service.ValidateSearchConstraints(constraints);
        }

        protected override void ValidateSearchFilters(ServedMunicipalityV1Filters filters)
        {
            ServedMunicipalityV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(ServedMunicipalityV1Constraints constraints, ServedMunicipalityV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new ServedMunicipalityV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                ServedMunicipalityService = ServedMunicipalityV1Service
            };

            return contentInfo;
        }
    }
}
