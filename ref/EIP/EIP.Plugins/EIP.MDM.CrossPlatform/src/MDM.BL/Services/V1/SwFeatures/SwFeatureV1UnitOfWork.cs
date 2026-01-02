using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwFeatures;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwFeatures;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwProfiles;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SwFeatures
{
    public class SwFeatureV1UnitOfWork : ReportV1UnitOfWork<ITrnConstraints, SwFeatureV1Filters>, ISwFeatureV1UnitOfWork
    {
        private readonly Lazy<ISwFeatureV1Service> _svcSwFeatureV1;

        public SwFeatureV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcSwFeatureV1 = new Lazy<ISwFeatureV1Service>(() =>
             {
                 var repoSwFeature = new SwFeatureV1DbRepository();
                 var repoSwProfiles = new SwProfileV1DbRepository();
                 var service = new SwFeatureV1Service(repoSwFeature, repoSwProfiles) { UnitOfWork = this };
                 return service;
             });
        }

        public ISwFeatureV1Service SwFeatureV1Service => _svcSwFeatureV1.Value;

        protected override void ValidateSearchConstraints(ITrnConstraints constraints)
        {
            //nothing to do here
        }

        protected override void ValidateSearchFilters(SwFeatureV1Filters filters)
        {
            SwFeatureV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(ITrnConstraints constraints, SwFeatureV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new SwFeatureV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                SwFeatureItemService = SwFeatureV1Service
            };

            return contentInfo;
        }
    }
}