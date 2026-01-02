using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModules;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwModules;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SwModules
{
    public class SwModuleV1UnitOfWork : ReportV1UnitOfWork<ITrnConstraints, SwModuleV1Filters>, ISwModuleV1UnitOfWork
    {
        private readonly Lazy<ISwModuleV1Service> _svcSwModuleV1;

        public SwModuleV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcSwModuleV1 = new Lazy<ISwModuleV1Service>(() =>
             {
                 var repository = new SwModuleV1DbRepository() { UnitOfWork = this };
                 var service = new SwModuleV1Service(repository) { UnitOfWork = this };
                 return service;
             });
        }

        public ISwModuleV1Service SwModuleV1Service => _svcSwModuleV1.Value;

        protected override void ValidateSearchConstraints(ITrnConstraints constraints)
        {
            //nothing to do here
        }

        protected override void ValidateSearchFilters(SwModuleV1Filters filters)
        {
            SwModuleV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(ITrnConstraints constraints, SwModuleV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new SwModuleV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                SwModuleService = SwModuleV1Service
            };

            return contentInfo;
        }
    }
}
