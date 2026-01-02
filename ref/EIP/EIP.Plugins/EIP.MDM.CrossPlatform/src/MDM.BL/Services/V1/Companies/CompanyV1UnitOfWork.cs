using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Companies
{
    public class CompanyV1UnitOfWork : ReportV1UnitOfWork<ITrnConstraints, CompanyV1Filters>, ICompanyV1UnitOfWork
    {
        private readonly Lazy<ICompanyV1Service> _svcCompanyV1;

        public CompanyV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcCompanyV1 = BuildService();
        }

        public CompanyV1UnitOfWork(IMdmUnitOfWork parent)
            : base(parent)
        {
            _svcCompanyV1 = BuildService();
        }

        public ICompanyV1Service CompanyV1Service => _svcCompanyV1.Value;

        protected override void ValidateSearchConstraints(ITrnConstraints constraints)
        {
            //nothing to do here
        }

        protected override void ValidateSearchFilters(CompanyV1Filters filters)
        {
            CompanyV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(ITrnConstraints constraints, CompanyV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new CompanyV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                CompanyService = CompanyV1Service
            };

            return contentInfo;
        }

        private Lazy<ICompanyV1Service> BuildService()
        {
            return new Lazy<ICompanyV1Service>(() =>
            {
                var repoCompany = new CompanyV1DbRepository() { UnitOfWork = this };

                var service = new CompanyV1Service(repoCompany) { UnitOfWork = this };
                return service;
            });
        }
    }
}