using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwProfiles;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwProfiles;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SwProfiles
{
    public class SwProfileV1UnitOfWork : ReportV1UnitOfWork<ITrnConstraints, SwProfileV1Filters>, ISwProfileV1UnitOfWork
    {
        private readonly Lazy<ISwProfileV1Service> _svcSwProfileV1;

        public SwProfileV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcSwProfileV1 = new Lazy<ISwProfileV1Service>(() =>
             {
                 var repository = new SwProfileV1DbRepository() { UnitOfWork = this };
                 var service = new SwProfileV1Service(repository) { UnitOfWork = this };
                 return service;
             });
        }

        public ISwProfileV1Service SwProfileV1Service => _svcSwProfileV1.Value;

        protected override void ValidateSearchConstraints(ITrnConstraints constraints)
        {
            //nothing to do here
        }

        protected override void ValidateSearchFilters(SwProfileV1Filters filters)
        {
            SwProfileV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(ITrnConstraints constraints, SwProfileV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new SwProfileV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                SwProfileService = SwProfileV1Service
            };

            return contentInfo;
        }
    }
}