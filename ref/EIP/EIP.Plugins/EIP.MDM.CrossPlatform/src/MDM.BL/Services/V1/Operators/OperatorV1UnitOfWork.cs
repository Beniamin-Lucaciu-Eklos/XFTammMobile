using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Operators;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwProfiles;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Operators
{
    public class OperatorV1UnitOfWork : ReportV1UnitOfWork<ITrnConstraints, OperatorV1Filters>, IOperatorV1UnitOfWork
    {
        private readonly Lazy<IOperatorV1Service> _svcOperatorV1;

        public OperatorV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcOperatorV1 = new Lazy<IOperatorV1Service>(() =>
             {
                 var repoOperators = new OperatorV1DbRepository() { UnitOfWork = this };
                 var repoSwProfiles = new SwProfileV1DbRepository() { UnitOfWork = this };

                 var service = new OperatorV1Service(repoOperators, repoSwProfiles) { UnitOfWork = this };
                 return service;
             });
        }

        public IOperatorV1Service OperatorV1Service => _svcOperatorV1.Value;

        protected override void ValidateSearchConstraints(ITrnConstraints constraints)
        {
            //nothing to do here
        }

        protected override void ValidateSearchFilters(OperatorV1Filters filters)
        {
            OperatorV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(ITrnConstraints constraints, OperatorV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new OperatorV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                OperatorService = OperatorV1Service
            };

            return contentInfo;
        }
    }
}
