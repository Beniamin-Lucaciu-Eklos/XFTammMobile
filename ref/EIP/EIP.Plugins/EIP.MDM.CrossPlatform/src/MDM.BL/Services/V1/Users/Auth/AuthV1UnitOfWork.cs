using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.Auth;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Operators;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Users;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Users.Auth;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Users.Auth
{
    public class AuthV1UnitOfWork : MdmV1UnitOfWork, IAuthV1UnitOfWork
    {
        private readonly Lazy<IAuthV1Service> _svcAuthV1;
        private readonly Lazy<IUserV1Service> _svcUserV1;

        public AuthV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcAuthV1 = new Lazy<IAuthV1Service>(() =>
            {
                var repoUser = new UserV1DbRepository() { UnitOfWork = this };
                var repoAuth = new AuthV1EIPRepository() { UnitOfWork = this };
                var repoOperator = new OperatorV1DbRepository() { UnitOfWork = this };
                var service = new AuthV1Service(repoUser, repoAuth, repoOperator) { UnitOfWork = this };
                return service;
            });

            _svcUserV1 = new Lazy<IUserV1Service>(() =>
            {
                var repository = new UserV1DbRepository() { UnitOfWork = this };
                var repositoryEIP = new AuthV1EIPRepository() { UnitOfWork = this };
                var repositoryOperators = new OperatorV1DbRepository() { UnitOfWork = this };
                var repositoryCompanies = new CompanyV1DbRepository() { UnitOfWork = this };
                var service = new UserV1Service(repository, repositoryEIP, repositoryCompanies, repositoryOperators) { UnitOfWork = this };
                return service;
            });
        }

        public IAuthV1Service AuthV1Service => _svcAuthV1.Value;

        public IUserV1Service UserV1Service => _svcUserV1.Value;
    }
}