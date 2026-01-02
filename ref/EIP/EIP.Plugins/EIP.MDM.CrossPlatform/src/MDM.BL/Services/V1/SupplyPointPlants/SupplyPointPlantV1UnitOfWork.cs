using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointPlants;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Attachments;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointPlants;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointPlants
{
    public class SupplyPointPlantV1UnitOfWork : ReportV1UnitOfWork<SupplyPointPlantV1Constraints, SupplyPointPlantV1Filters>, ISupplyPointPlantV1UnitOfWork
    {
        private readonly Lazy<ISupplyPointPlantV1Service> _svcSupplyPointPlantV1;

        public SupplyPointPlantV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcSupplyPointPlantV1 = new Lazy<ISupplyPointPlantV1Service>(() =>
             {
                 var repoSupplyPointPlant = new SupplyPointPlantV1DbRepository() { UnitOfWork = this };
                 var repoAttachment = new AttachmentV1DbRepository() { UnitOfWork = this };
                 var repoFileStorage = new FileStorageV1FileSystemRepository() { UnitOfWork = this };
                 var service = new SupplyPointPlantV1Service(repoSupplyPointPlant, repoAttachment, repoFileStorage)
                 { UnitOfWork = this };
                 return service;
             });
        }

        public ISupplyPointPlantV1Service SupplyPointPlantV1Service => _svcSupplyPointPlantV1.Value;

        protected override void ValidateSearchConstraints(SupplyPointPlantV1Constraints constraints)
        {
            SupplyPointPlantV1Service.ValidateSearchConstraints(constraints);
        }

        protected override void ValidateSearchFilters(SupplyPointPlantV1Filters filters)
        {
            SupplyPointPlantV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(SupplyPointPlantV1Constraints constraints, SupplyPointPlantV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new SupplyPointPlantV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                SupplyPointPlantService = SupplyPointPlantV1Service
            };

            return contentInfo;
        }
    }
}
