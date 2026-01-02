using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Operators;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Users;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Users.Auth;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Users
{
    public class UserV1UnitOfWork : ReportV1UnitOfWork<ITrnConstraints, UserV1Filters>, IUserV1UnitOfWork
    {
        private readonly Lazy<IUserV1Service> _svcUserV1;

        public UserV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcUserV1 = new Lazy<IUserV1Service>(() =>
             {
                 var repository = new UserV1DbRepository() { UnitOfWork = this };
                 var repositoryEIP = new AuthV1EIPRepository() { UnitOfWork = this };
                 var repositoryOperator = new OperatorV1DbRepository() { UnitOfWork = this };
                 var repositoryCompanies = new CompanyV1DbRepository() { UnitOfWork = this };
                 var service = new UserV1Service(repository, repositoryEIP, repositoryCompanies, repositoryOperator) { UnitOfWork = this };
                 return service;
             });
        }

        public IUserV1Service UserV1Service => _svcUserV1.Value;

        protected override void ValidateSearchConstraints(ITrnConstraints constraints)
        {
            //nothing to do here
        }

        protected override void ValidateSearchFilters(UserV1Filters filters)
        {
            UserV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(ITrnConstraints constraints, UserV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new UserV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                UserService = UserV1Service
            };

            return contentInfo;
        }
    }
}
