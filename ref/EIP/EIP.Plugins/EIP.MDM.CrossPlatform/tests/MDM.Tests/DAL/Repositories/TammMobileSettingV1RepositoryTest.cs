using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.DAL.ORM.CFGNEG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_SCFG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.WFM;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammMobile.Settings;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.Repositories
{
    [Collection(NonParallelCollection)]
    public class TammMobileSettingV1RepositoryTest : MdmNonParallelTester
    {
        [Fact]
        public void SwSettingV1Repository_SearchForWfmV()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var paramList = new List<string> { "C10", "C40", MdmSwSettingConstants.TammMobileModuleCodeForFiorentiniSsmIcon250LteDevice };

                    foreach (string param in paramList)
                    {
                        CFGNEG cfgneg = new CFGNEG(SampleORM.SampleIDN, param, "X");
                        M_SCFGKEY cfgnegKey = new M_SCFGKEY() { IDN = cfgneg.IDN, PARAM = cfgneg.PARAM };
                        CFGNEGDB.Create(cfgneg, uow);
                    }

                    var sinfo = SampleORM.BuildSampleSINFO();
                    if (SINFODB.Create(sinfo, uow) != sinfo)
                        throw new InvalidOperationException("Dummy SINFO Create failed");

                    var sinfoH = SampleORM.BuildSampleSINFOH();
                    if (SINFOHDB.Create(sinfoH, uow) != sinfoH)
                        throw new InvalidOperationException("Dummy SINFOH Create failed");

                    WFMKEY keyWfm = new WFMKEY() { IDN = SampleORM.SampleIDN, IDH = SampleORM.SampleIDH };
                    string id = keyWfm.GetId();

                    string[] generalPurposeParams = { "OFG", "AET", "TNV" };
                    string[] softwareModulesParams = { "C10", "C40", "D10", "D40", "DGC", "DGM", "DGT", "DGW", "DIM", "DIP", "DIS", "EBM", "EBT", "EED", "EEI", "F10",
                                                   "F40", "FDK", "FDL", "FI2", "FIB", "FIM", "FIP", "HPP", "HPM", "LEN", "MS1", "MB1", "MB2", "RMB", "TPT", "WFM",
                                                    MdmSwSettingConstants.TammMobileModuleCodeForFiorentiniSsmIcon250LteDevice };

                    string[] settingsParameters = generalPurposeParams.Union(softwareModulesParams).ToArray();

                    var repoTammMobileSetting = new TammMobileSettingV1DbRepository() { UnitOfWork = uow };
                    List<SwSettingV1> items = repoTammMobileSetting.Search(id, settingsParameters);

                    if (!items.Any(x => x.Key == paramList.First()) || !items.Any(x => x.Key == paramList.Last()))
                        throw new InvalidOperationException("SwSettingV1 Search failed in TammMobileSettingV1DbRepository");

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}
