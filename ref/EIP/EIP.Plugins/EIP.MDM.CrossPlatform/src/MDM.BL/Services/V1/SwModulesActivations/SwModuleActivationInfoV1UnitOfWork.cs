using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwModulesActivations;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SwModulesActivations
{
    public class SwModuleActivationInfoV1UnitOfWork : ReportV1UnitOfWork<ITrnConstraints, SwModuleActivationInfoV1Filters>, ISwModuleActivationInfoV1UnitOfWork
    {
        private readonly Lazy<ISwModuleActivationInfoV1Service> _svcSwModuleActivationInfoV1;

        public SwModuleActivationInfoV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcSwModuleActivationInfoV1 = new Lazy<ISwModuleActivationInfoV1Service>(() =>
             {
                 var repository = new SwModuleActivationInfoV1DbRepository() { UnitOfWork = this };
                 var service = new SwModuleActivationInfoV1Service(repository) { UnitOfWork = this };
                 return service;
             });
        }

        public ISwModuleActivationInfoV1Service SwModuleActivationInfoV1Service => _svcSwModuleActivationInfoV1.Value;

        protected override void ValidateSearchConstraints(ITrnConstraints constraints)
        {
            //nothing to do here
        }

        protected override void ValidateSearchFilters(SwModuleActivationInfoV1Filters filters)
        {
            SwModuleActivationInfoV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(ITrnConstraints constraints, SwModuleActivationInfoV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new SwModuleActivationInfoV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                SwModuleActivationInfoService = SwModuleActivationInfoV1Service
            };

            return contentInfo;
        }
    }
}