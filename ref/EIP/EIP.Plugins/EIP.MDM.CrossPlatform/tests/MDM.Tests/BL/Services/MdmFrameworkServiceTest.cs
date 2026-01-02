using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.MasterfilesManagementSettings;
using Terranova.EIP.Plugin.MDM.DAL.ORM.CSE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_SCFG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class MdmFrameworkServiceTest : MdmNonParallelTester
    {
        [Fact]
        public void SearchAppDictionariesForSuggestionEngine_Test()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                ITrnQueryBuilder qb = null;

                List<string> DCOMS = new();

                qb = uow.CreateQueryBuilder();
                qb.Append(@"select IDN,	KCOM, DCOM,	KPRO, DPRO,	SPRO, KREG,	DREG, ZIP from CSE where 1=1");              
                qb.AddFilterClause(new TrnStringArrayFilter() { Value = new List<string>() { SampleORM.TestIDN } }, "CSE.IDN");

                var items = qb.Search<CSE>();

                foreach (var item in items)
                    DCOMS.Add(item.DCOM);

                var appDictionaries = uow.Framework.SearchAppDictionariesForSuggestionEngine(TrnLanguage.IT, MdmConstants.AppDictionaryMunicipalities);

                var appDictionariesValues = appDictionaries.Select(el => el.Values).ToList();

                foreach (var values in appDictionariesValues)
                {
                    foreach (var value in values)
                     Assert.Contains(value, DCOMS);
                }
            }
        }

        [Fact]
        public void IsMCDMEnabled_Test()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCFG");

                    string companyId = new SINFOKEY { IDN = SampleORM.TestIDN }.GetId(uow.Context.Encryptor);

                    bool moduleEnabled;

                    var conf = new M_SCFG() { IDN = SampleORM.TestIDN, PARAM = MdmSwSettingConstants.ParamCodeForMCDM, VALPARAM = "X" };

                    //Module is enabled VALPARAM = X
                    var createdConf = M_SCFGDB.Create(conf, uow);
                    Assert.True(createdConf.IsValid());

                    moduleEnabled = uow.Framework.IsMCDMEnabled(companyId);
                    Assert.True(moduleEnabled);

                    //Module is not enabled, VALPARAM is Null
                    conf.VALPARAM = null;
                    var updatedConf = M_SCFGDB.Update(conf, uow);
                    Assert.True(updatedConf.IsValid());

                    moduleEnabled = uow.Framework.IsMCDMEnabled(companyId);
                    Assert.True(!moduleEnabled);

                    //Module is enabled, row desn't exist
                    var deletedConf = M_SCFGDB.Delete(conf, uow);
                    Assert.True(deletedConf == 1);

                    moduleEnabled = uow.Framework.IsMCDMEnabled(companyId);
                    Assert.True(moduleEnabled);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}