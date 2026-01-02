using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Plants;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Attachments;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Plants;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Plants
{
    public class PlantV1UnitOfWork : ReportV1UnitOfWork<PlantV1Constraints, PlantV1Filters>, IPlantV1UnitOfWork
    {
        private readonly Lazy<IPlantV1Service> _svcPlantV1;

        public PlantV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcPlantV1 = new Lazy<IPlantV1Service>(() =>
             {
                 var repoPlant = new PlantV1DbRepository() { UnitOfWork = this };
                 var repoAttachment = new AttachmentV1DbRepository() { UnitOfWork = this };
                 var repoFileStorage = new FileStorageV1FileSystemRepository() { UnitOfWork = this };
                 var service = new PlantV1Service(repoPlant, repoAttachment, repoFileStorage) { UnitOfWork = this };
                 return service;
             });
        }

        public IPlantV1Service PlantV1Service => _svcPlantV1.Value;

        protected override void ValidateSearchConstraints(PlantV1Constraints constraints)
        {
            PlantV1Service.ValidateSearchConstraints(constraints);
        }

        protected override void ValidateSearchFilters(PlantV1Filters filters)
        {
            PlantV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(PlantV1Constraints constraints, PlantV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new PlantV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                PlantService = PlantV1Service
            };

            return contentInfo;
        }
    }
}
