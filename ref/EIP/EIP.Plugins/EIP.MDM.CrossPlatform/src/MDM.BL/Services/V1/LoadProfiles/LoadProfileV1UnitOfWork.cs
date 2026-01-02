using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.LoadProfiles;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.LoadProfiles
{
    public class LoadProfileV1UnitOfWork : ReportV1UnitOfWork<VersionedLoadProfileInfoV1Constraints, VersionedLoadProfileInfoV1Filters>, ILoadProfileV1UnitOfWork
    {
        private readonly Lazy<ILoadProfileV1Service> _svcReadingV1;

        public LoadProfileV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcReadingV1 = new Lazy<ILoadProfileV1Service>(() =>
             {
                 var repository = new LoadProfileV1DbRepository() { UnitOfWork = this };
                 var service = new LoadProfileV1Service(repository) { UnitOfWork = this };
                 return service;
             });
        }

        public ILoadProfileV1Service LoadProfileService => _svcReadingV1.Value;


        protected override void ValidateSearchConstraints(VersionedLoadProfileInfoV1Constraints constraints)
        {
            LoadProfileService.ValidateSearchConstraints(constraints);
        }

        protected override void ValidateSearchFilters(VersionedLoadProfileInfoV1Filters filters)
        {
            LoadProfileService.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(VersionedLoadProfileInfoV1Constraints constraints, VersionedLoadProfileInfoV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new AnalysisLoadProfileV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                LoadProfileInfoService = LoadProfileService
            };

            return contentInfo;
        }
    }
}