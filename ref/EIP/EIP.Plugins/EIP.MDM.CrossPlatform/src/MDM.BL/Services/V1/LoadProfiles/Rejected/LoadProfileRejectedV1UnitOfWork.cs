using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.Rejected;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.LoadProfiles.Rejected;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.LoadProfiles.Rejected
{
    public class LoadProfileRejectedV1UnitOfWork : ReportV1UnitOfWork<LoadProfileRejectedV1Constraints, LoadProfileRejectedV1Filters>, ILoadProfileRejectedV1UnitOfWork
    {
        private readonly Lazy<ILoadProfileRejectedV1Service> _svcLoadProfile;

        public LoadProfileRejectedV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcLoadProfile = new Lazy<ILoadProfileRejectedV1Service>(() =>
             {
                 var repository = new LoadProfileRejectedV1DbRepository() { UnitOfWork = this };
                 var service = new LoadProfileRejectedV1Service(repository) { UnitOfWork = this };
                 return service;
             });
        }

        public ILoadProfileRejectedV1Service LoadProfileRejectedService => _svcLoadProfile.Value;

        protected override void ValidateSearchConstraints(LoadProfileRejectedV1Constraints constraints)
        {
            LoadProfileRejectedService.ValidateSearchConstraints(constraints);
        }

        protected override void ValidateSearchFilters(LoadProfileRejectedV1Filters filters)
        {
            LoadProfileRejectedService.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(LoadProfileRejectedV1Constraints constraints, LoadProfileRejectedV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new LoadProfileRejectedV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                LoadProfileRejectedService = LoadProfileRejectedService
            };

            return contentInfo;
        }
    }
}