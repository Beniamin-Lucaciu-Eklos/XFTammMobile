using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwModulesActivations;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class SwModuleServiceTest : MdmNonParallelTester
    {
        private ISwModuleActivationInfoV1Service BuildSwModuleActivationInfoV1Service(IMdmUnitOfWork uow)
        {
            var repository = new SwModuleActivationInfoV1DbRepository() { UnitOfWork = uow };

            var service = new SwModuleActivationInfoV1Service(repository)
            { UnitOfWork = uow };
            return service;
        }

        [Fact]
        public void TammMobileLicenseV1ServiceTest_CreateForWfm()
        {
            using (var uow = DependencyResolverV1.GetSwModuleActivationInfoV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var service = BuildSwModuleActivationInfoV1Service(uow);

                    string idn = SampleORM.SampleIDN;
                    string code = "TXP1";

                    string companyId = new SINFOKEY { IDN = idn }.GetId(uow.Context.Encryptor);

                    bool isEnabled = service.IsModuleCodeEnabled(companyId, code);

                    AssertTrue(!isEnabled);

                    ITrnQueryBuilder qb = null;
                    qb = uow.CreateQueryBuilder();

                    qb.Append($@"
                        insert into SINFO (IDN) values ('{idn}');
                        insert into CFGNEG (IDN, PARAM, VALPARAM) values ('{idn}', '{code}', 'X');
                    ");

                    qb.Execute();

                    isEnabled = service.IsModuleCodeEnabled(companyId, code);

                    AssertTrue(isEnabled);

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

    }
}