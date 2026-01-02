using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointConditions;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Attachments;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointConditions;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointConditions
{
    public class SupplyPointConditionV1UnitOfWork : ReportV1UnitOfWork<SupplyPointConditionV1Constraints, SupplyPointConditionV1Filters>, ISupplyPointConditionV1UnitOfWork
    {
        private readonly Lazy<ISupplyPointConditionV1Service> _svcSupplyPointConditionV1;

        public SupplyPointConditionV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcSupplyPointConditionV1 = new Lazy<ISupplyPointConditionV1Service>(() =>
             {
                 var repoSupplyPointCondition = new SupplyPointConditionV1DbRepository() { UnitOfWork = this };
                 var repoAttachment = new AttachmentV1DbRepository() { UnitOfWork = this };
                 var repoFileStorage = new FileStorageV1FileSystemRepository() { UnitOfWork = this };
                 var service = new SupplyPointConditionV1Service(repoSupplyPointCondition, repoAttachment, repoFileStorage)
                 { UnitOfWork = this };
                 return service;
             });
        }

        public ISupplyPointConditionV1Service SupplyPointConditionV1Service => _svcSupplyPointConditionV1.Value;

        protected override void ValidateSearchConstraints(SupplyPointConditionV1Constraints constraints)
        {
            SupplyPointConditionV1Service.ValidateSearchConstraints(constraints);
        }

        protected override void ValidateSearchFilters(SupplyPointConditionV1Filters filters)
        {
            SupplyPointConditionV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(SupplyPointConditionV1Constraints constraints, SupplyPointConditionV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new SupplyPointConditionV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                SupplyPointConditionService = SupplyPointConditionV1Service
            };

            return contentInfo;
        }
    }
}
