using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.DAL.ORM.XMDL;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwModulesActivations;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.Repositories
{
    [Collection(NonParallelCollection)]
    public class SwModuleActivationInfoV1DbRepositoryTest : MdmNonParallelTester
    {
        [Fact]
        public void SwModuleActivationInfoV1DbRepository_Search()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {

                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "SINFO", "XMDL");

                    var sampleCompany = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO("0010", "DEMO RETI S.r.l.", "0010"));

                    string companyId = sampleCompany.GetId(uow.Encryptor);

                    var itemXMDL = new XMDL
                    {
                        APPN = TrnApplicationKind.Web,
                        CMDL = "CON1",
                        LNG = TrnLanguage.IT,
                        NMDL = "T-ECON001",
                        DMDL = "TAMM - CONN - Interfaccia vs RETIENERGIA (anagrafiche, misure)"
                    };
                    XMDLDB.Create(itemXMDL, uow);

                    var repo = new SwModuleActivationInfoV1DbRepository() { UnitOfWork = uow };

                    var filterByCompanyId = new SwModuleActivationInfoV1Filters()
                    {
                        CompanyId = new TrnStringArrayFilter() { Value = new List<string>() { companyId } },
                        SwModuleCode = new TrnStringArrayFilter() { Value = new List<string>() { MdmSwSettingConstants.ModuleCodeForRetiEnergiaMasterfilesAndMeasurementInterface } }
                    };

                    var filterWithoutCompanyId = new SwModuleActivationInfoV1Filters()
                    {
                        SwModuleCode = new TrnStringArrayFilter() { Value = new List<string>() { MdmSwSettingConstants.ModuleCodeForRetiEnergiaMasterfilesAndMeasurementInterface } }
                    };

                    var languageFilter = new TrnEnumArrayFilter<TrnLanguage>() { Value = new List<TrnLanguage>() { TrnLanguage.IT } };

                    var items = repo.Search(filterByCompanyId, languageFilter, new TrnSearchSettingsV1());

                    Assert.True(items.Count == 1);

                    items = repo.Search(filterWithoutCompanyId, languageFilter, new TrnSearchSettingsV1());

                    Assert.True(items.Count == 1);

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
