using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.App;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Resources;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.App;
using Terranova.EIP.Plugin.MDM.Abstractions.ClientApplications;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions.Users;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users;
using Terranova.EIP.Plugin.MDM.App;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Users;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Operators;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Users;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Users.Auth;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Tests
{
    public class MdmContextFactoryStub : MdmContextFactory
    {
        private static readonly Lazy<IMdmUser> _authenticatedUser = new Lazy<IMdmUser>(() => CreateAuthenticatedUserCore());

        public MdmContextFactoryStub(IMdmApplication application,
                                        Lazy<ITrnResourcesService> resources,
                                        Lazy<ITrnTextEncryptor> encryptor,
                                        Lazy<TrnLoggerStub> logger,
                                        IMdmDataSupportFactory dataSupportFactory,
                                        IMdmTracesFactory tracesFactory,
                                        IMdmMetricsFactory metricsFactory,
                                        IMdmMetaMetricsFactory metaMetricsFactory,
                                        IMdmHealthFactory healthFactory,
                                        Lazy<IMdmUser> user)
            : base(application,
                    resources,
                    encryptor,
                    new Lazy<ITrnLogger>(() => logger.Value),
                    dataSupportFactory,
                    metricsFactory,
                    metaMetricsFactory,
                    tracesFactory,
                    healthFactory,
                    user)
        {
        }

        public IMdmContext CreateNonDbContext(ITrnLogger logger)
        {
            var context = CreateNonDbContext(_encryptor.Value, logger);
            return context;
        }

        public IMdmContext CreateNonDbContext(ITrnTextEncryptor encryptor, ITrnLogger logger)
        {
            var context = CreateCore
            (
                new TrnUndefinedDataSettings(),
                new Lazy<ITrnTextEncryptor>(() => encryptor),
                new Lazy<ITrnLogger>(() => logger),
                new Lazy<IMdmUser>(() => new MdmUser())
            );

            return context;
        }

        public IMdmContext Create(ITrnLogger logger, IMdmUser user)
        {
            var context = CreateCore
            (
                new MdmDataSupportFactoryStub().Create(),
                _encryptor,
                new Lazy<ITrnLogger>(() => logger),
                new Lazy<IMdmUser>(() => user)
            );

            return context;
        }

        public IMdmContext Create(ITrnLogger logger)
        {
            var context = CreateCore
            (
                new MdmDataSupportFactoryStub().Create(),
                _encryptor,
                new Lazy<ITrnLogger>(() => logger),
                _user
            );

            return context;
        }

        public static void EnsureAuthenticatedUser()
        {
            _ = _authenticatedUser.Value;
        }

        public static IMdmUser GetAuthenticatedUser()
        {
            return _authenticatedUser.Value;
        }

        private static IMdmUser CreateAuthenticatedUserCore()
        {
            const string EndLessToken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzeXMiOiJycDI4Sm9JM0piMDR4bWhFS1V3enpGbnZXdS1NeHBQc0hTX3MyVTJJWHZrIiwic3lzbSI6IlRXUyIsInN5c3UiOiIxMTUwIiwic3lzbCI6Iml0LUlUIiwiX3N5c24iOiJEMElRVHBQNXBLNTdIYlhzWnp1Y0Z6MFlpOUczZEE0RjRjRzdMWmZEM1RzIiwic3lzdCI6IkZvcm0iLCJpc3MiOiJAQU1NIn0.0b947KzdsQvr__RWoZtwKHLv0So1LHSf7O0z_573j0s";

            var client = new TrnClientAppInfo()
            {
                EipApplication = ClientApplicationsConstants.EipApplicationTamm,
                Application = ClientApplicationsConstants.MmdClientApplicationTamm,
                Kind = ClientApplicationsConstants.MmdClientKindWeb
            };

            const string UserMailAddress = "auth@terranovasoftware.eu";

            var context = MdmApplicationStub.Current.ContextFactory.Create(new TrnLoggerStub(), new MdmUser());

            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(context))
            {
                var repository = new UserV1DbRepository() { UnitOfWork = uow };
                var repositoryEIP = new AuthV1EIPRepository() { UnitOfWork = uow };
                var repositoryOperator = new OperatorV1DbRepository() { UnitOfWork = uow };
                var repositoryCompanies = new CompanyV1DbRepository() { UnitOfWork = uow };
                var service = new UserV1Service(repository, repositoryEIP, repositoryCompanies, repositoryOperator) { UnitOfWork = uow };

                var userFilters = new UserV1Filters()
                {
                    Email = new TrnStringFilter(UserMailAddress)
                };

                UserV1 userV1 = service.Search(false, userFilters, new TrnSearchSettingsV1()).FirstOrDefault();
                if (userV1 == null || userV1.Id.IsNullOrWhiteSpace())
                    throw new TrnUnauthorizeException(uow.Resources, $"Invalid user with mail address: {UserMailAddress}");

                IMdmUser user = repository.MapMdmUser(userV1, EndLessToken);
                user.CompanyIdItems.AddRange(userV1.Operators?.Select(x => x.Company.Id) ?? new string[] { });
                MdmV1UnitOfWork.CheckCurrentUserAndAcquireItV1(uow, user.OperatorCode, EndLessToken, null);

                return uow.Context.User;
            }
        }
    }
}