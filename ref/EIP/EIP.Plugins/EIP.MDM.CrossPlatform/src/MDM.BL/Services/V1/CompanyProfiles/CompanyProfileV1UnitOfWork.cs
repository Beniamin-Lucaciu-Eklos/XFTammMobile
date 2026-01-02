using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanyProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Operators;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CompanyProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Operators;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwProfiles;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.CompanyProfiles
{
    public class CompanyProfileV1UnitOfWork : ReportV1UnitOfWork<ITrnConstraints, CompanyProfileV1Filters>, ICompanyProfileV1UnitOfWork
    {
        private Lazy<ICompanyProfileV1Service> _svcCompanyProfileV1;

        private Lazy<IOperatorV1Service> _svcOperatorV1;

        public CompanyProfileV1UnitOfWork(IMdmUnitOfWork parent)
            : base(parent)
        {
        }

        public CompanyProfileV1UnitOfWork(IMdmContext context)
            : base(context)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            _svcCompanyProfileV1 = new Lazy<ICompanyProfileV1Service>(() =>
            {
                var repoCompanyProfiles = new CompanyProfileV1DbRepository() { UnitOfWork = this };
                var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = this };
                var service = new CompanyProfileV1Service(repoCompanyProfiles, repoCompanies) { UnitOfWork = this };
                return service;
            });

            _svcOperatorV1 = new Lazy<IOperatorV1Service>(() =>
            {
                var repository = new OperatorV1DbRepository() { UnitOfWork = this };
                var repoSwProfiles = new SwProfileV1DbRepository() { UnitOfWork = this };
                var service = new OperatorV1Service(repository, repoSwProfiles) { UnitOfWork = this };
                return service;
            });
        }


        public ICompanyProfileV1Service CompanyProfileV1Service => _svcCompanyProfileV1.Value;

        public IOperatorV1Service OperatorV1Service => _svcOperatorV1.Value;

        protected override void ValidateSearchConstraints(ITrnConstraints constraints)
        {
            //nothing to do here
        }

        protected override void ValidateSearchFilters(CompanyProfileV1Filters filters)
        {
            CompanyProfileV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(ITrnConstraints constraints, CompanyProfileV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new CompanyProfileV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                CompanyProfileService = CompanyProfileV1Service
            };

            return contentInfo;
        }
    }
}