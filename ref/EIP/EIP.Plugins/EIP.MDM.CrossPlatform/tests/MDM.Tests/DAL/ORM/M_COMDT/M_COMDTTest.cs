using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM.M_COMDT
{
    [Collection(NonParallelCollection)]
    public class M_COMDTTest : MdmNonParallelTester
    {
        [Fact]
        public void M_COMDTCreateUpdateLoadSearch()
        {
            using (var uow = DependencyResolverV1.GetDeviceCommunicationSessionStatisticsV1UnitOfWork(TestContext))
            {

                CleanUpDbTables(uow, "M_COMDT");

                uow.Transactional(inTransaction =>
                {
                    SINFO sinfo = new SINFO()
                    {
                        IDN = "ZZZZ",
                        DNE1 = "CompanyZZZZ",
                        IDNEX = "ZZZZ1206",
                        DISCO = "ZZZZ1206",
                        LNG = CrossPlatform.Core.Abstractions.TrnLanguage.IT,
                        TMZ = CrossPlatform.Core.Abstractions.TrnTimeZone.UTC,
                        LHC = CrossPlatform.Core.Abstractions.TrnDaylightSavingTime.Europe,
                        OFG = 23,
                        OFE = 3,
                        OFH = 4,
                    };
                    sinfo = SINFODB.Create(sinfo, uow);

                    M_PLG m_plg1 = SampleORM.BuildSampleM_PLG(MdmHesPluginKind.Terranova, "url", "noUrl", uow.Context, sinfo.IDN, true);
                    M_PLG m_plg1Created = M_PLGDB.Create(m_plg1, uow);
                    m_plg1.KPL = m_plg1Created.KPL;

                    Guid hesTkt = Guid.NewGuid();
                    string oper = "MDM";
                    string sampleDat = "{}";
                    MDM.DAL.ORM.M_xCOMDx.M_COMDT item1 = SampleORM.BuildSampleM_COMDT(m_plg1.KPL, hesTkt.ToString(), oper);
                    item1.DAT = sampleDat;
                    MDM.DAL.ORM.M_xCOMDx.M_COMDT createdComdt1 = M_COMDTDB.Create(item1, uow);

                    Guid hesTkt2 = Guid.NewGuid();
                    string oper2 = "MDM";
                    string sampleDat2 = "{}";
                    MDM.DAL.ORM.M_xCOMDx.M_COMDT item2 = SampleORM.BuildSampleM_COMDT(m_plg1.KPL, hesTkt2.ToString(), oper2);
                    item2.DAT = sampleDat2;
                    item2.IDTLT = "IDTLT000002";
                    MDM.DAL.ORM.M_xCOMDx.M_COMDT createdComdt2 = M_COMDTDB.Create(item2, uow);

                    Assert.NotNull(createdComdt1?.KCOMDT);
                    Assert.Equal(m_plg1.KPL, createdComdt1.KPL);
                    Assert.Equal(hesTkt.ToString(), createdComdt1.HESTKT);
                    Assert.Equal(oper, createdComdt1.UCS);

                    string commSource = "192.168.0.1:2029";
                    M_COMDT_UPDATE comdtUpdate = new M_COMDT_UPDATE()
                    {
                        FST = MdmDeviceCommunicationTestStatus.Completed,
                        DTC = new DateTime(2022, 6, 9),
                        CSRC = commSource,
                        DTE = new DateTime(2022, 6, 10),
                        FSTC = MdmDeviceCommunicationResult.PartialSuccess,
                        GRA = MdmDeviceCommunicationFailReason.WarningUserCode,
                        MOD = MdmDeviceCommunicationMode.Primary,
                        PRX = 123,
                        PTX = 124,
                        BRX = 125,
                        BTX = 126,
                        DUR = 100,
                        BMK = HesStrategyStepKind.Commands
                    };
                    int affectedCount = M_COMDTDB.UpdateByCommunicationInfo(hesTkt.ToString(), comdtUpdate, uow);
                    Assert.Equal(1, affectedCount);

                    M_COMDTEx loadedComdt = M_COMDTDB.LoadForExtended(new M_COMDTKEY() { IDN = item1.IDN, KCOMDT = item1.KCOMDT }, uow);
                    Assert.Equal(item1.IDN, loadedComdt.IDN);
                    Assert.Equal(item1.KCOMDT, loadedComdt.KCOMDT);
                    Assert.Equal(item1.RSRC, loadedComdt.RSRC);
                    Assert.Equal(comdtUpdate.FST, loadedComdt.FST);
                    Assert.Equal(item1.KPL, loadedComdt.KPL);
                    Assert.Equal(item1.HESTKT, loadedComdt.HESTKT);
                    Assert.Equal(item1.IDTLT, loadedComdt.IDTLT);
                    Assert.Equal(item1.DAT, loadedComdt.DAT);
                    Assert.Equal(comdtUpdate.DTC, loadedComdt.DTC);
                    Assert.Equal(comdtUpdate.CSRC, loadedComdt.CSRC);
                    Assert.Equal(comdtUpdate.DTE, loadedComdt.DTE);
                    Assert.Equal(comdtUpdate.FSTC, loadedComdt.FSTC);
                    Assert.Equal(comdtUpdate.GRA, loadedComdt.GRA);
                    Assert.Equal(comdtUpdate.MOD, loadedComdt.MOD);
                    Assert.Equal(comdtUpdate.PRX, loadedComdt.PRX);
                    Assert.Equal(comdtUpdate.PTX, loadedComdt.PTX);
                    Assert.Equal(comdtUpdate.BRX, loadedComdt.BRX);
                    Assert.Equal(comdtUpdate.BTX, loadedComdt.BTX);
                    Assert.Equal(comdtUpdate.DUR, loadedComdt.DUR);
                    Assert.Equal(comdtUpdate.BMK, loadedComdt.BMK);
                    Assert.Equal(item1.UCD.Year, loadedComdt.UCD.Year);
                    Assert.Equal(item1.UCD.Month, loadedComdt.UCD.Month);
                    Assert.Equal(item1.UCD.Day, loadedComdt.UCD.Day);
                    Assert.Equal(item1.UCD.Hour, loadedComdt.UCD.Hour);
                    Assert.Equal(item1.UCD.Minute, loadedComdt.UCD.Minute);
                    Assert.Equal(item1.UCD.Second, loadedComdt.UCD.Second);
                    Assert.Equal(item1.UCS, loadedComdt.UCS);

                    // search item 1 with multiple filters
                    var key1 = new M_COMDTKEY() { IDN = item1.IDN, KCOMDT = item1.KCOMDT };
                    var filterKey = new TrnModelKeyArrayFilter<M_COMDTKEY>(key1, uow.Encryptor);
                    var filterSinfo = new TrnModelKeyArrayFilter<SINFOKEY>(new SINFOKEY() { IDN = item1.IDN }, uow.Encryptor);
                    var filterIdtlt = new TrnStringArrayFilter(item1.IDTLT);
                    var filterStatus = new TrnEnumArrayFilter<MdmDeviceCommunicationTestStatus>(comdtUpdate.FST);
                    var filterSource = new TrnEnumArrayFilter<MdmDeviceCommunicationTestSource>((MdmDeviceCommunicationTestSource)item1.RSRC);
                    var filterDate = new TrnDateTimeFilter(item1.UCD.Subtract(new TimeSpan(0, 0, 10))) { Mode = TrnFilterMode.GreaterOrEqual };

                    List<M_COMDTEx> search = M_COMDTDB.SearchForExtended(filterKey, filterSinfo, filterIdtlt, filterStatus, null, filterSource, filterDate, 10, uow);
                    Assert.Single(search);
                    M_COMDTEx found = search.ElementAt(0);
                    Assert.Equal(item1.IDN, found.IDN);
                    Assert.Equal(item1.KCOMDT, found.KCOMDT);
                    Assert.Equal(item1.RSRC, found.RSRC);
                    Assert.Equal(comdtUpdate.FST, found.FST);
                    Assert.Equal(item1.KPL, found.KPL);
                    Assert.Equal(item1.HESTKT, found.HESTKT);
                    Assert.Equal(item1.IDTLT, found.IDTLT);
                    Assert.Equal(item1.DAT, found.DAT);
                    Assert.Equal(item1.UCD.Year, found.UCD.Year);
                    Assert.Equal(item1.UCD.Month, found.UCD.Month);
                    Assert.Equal(item1.UCD.Day, found.UCD.Day);
                    Assert.Equal(item1.UCD.Hour, found.UCD.Hour);
                    Assert.Equal(item1.UCD.Minute, found.UCD.Minute);
                    Assert.Equal(item1.UCD.Second, found.UCD.Second);
                    Assert.Equal(item1.UCS, found.UCS);

                    search = M_COMDTDB.SearchForExtended(filterKey, null, null, null, null, null, null, 10, uow);
                    Assert.Single(search);
                    found = search.ElementAt(0);
                    Assert.Equal(item1.IDN, found.IDN);
                    Assert.Equal(item1.KCOMDT, found.KCOMDT);

                    TrnStringArrayFilter filterIdtlt2 = new TrnStringArrayFilter(item2.IDTLT);
                    search = M_COMDTDB.SearchForExtended(filterKey, null, filterIdtlt2, null, null, null, null, 10, uow);
                    Assert.Empty(search);

                    search = M_COMDTDB.SearchForExtended(null, filterSinfo, null, null, null, null, null, 10, uow);
                    Assert.Equal(2, search.Count);
                    found = search.ElementAt(0);
                    Assert.Equal(item1.IDN, found.IDN);
                    Assert.Equal(item1.KCOMDT, found.KCOMDT);
                    found = search.ElementAt(1);
                    Assert.Equal(item2.IDN, found.IDN);
                    Assert.Equal(item2.KCOMDT, found.KCOMDT);

                    search = M_COMDTDB.SearchForExtended(null, filterSinfo, null, null, null, null, null, 1, uow);
                    Assert.Single(search);

                    search = M_COMDTDB.SearchForExtended(null, null, filterIdtlt, null, null, null, null, 10, uow);
                    Assert.Single(search);
                    found = search.ElementAt(0);
                    Assert.Equal(item1.IDN, found.IDN);
                    Assert.Equal(item1.KCOMDT, found.KCOMDT);

                    search = M_COMDTDB.SearchForExtended(null, null, null, filterStatus, null, null, null, 10, uow);
                    Assert.Single(search);
                    found = search.ElementAt(0);
                    Assert.Equal(item1.IDN, found.IDN);
                    Assert.Equal(item1.KCOMDT, found.KCOMDT);

                    TrnEnumArrayFilter<MdmDeviceCommunicationFailReason> filterFail = new TrnEnumArrayFilter<MdmDeviceCommunicationFailReason>((MdmDeviceCommunicationFailReason)comdtUpdate.GRA);
                    search = M_COMDTDB.SearchForExtended(null, null, null, null, filterFail, null, null, 10, uow);
                    Assert.Single(search);
                    found = search.ElementAt(0);
                    Assert.Equal(item1.KCOMDT, found.KCOMDT);

                    search = M_COMDTDB.SearchForExtended(null, null, null, null, null, filterSource, null, 10, uow);
                    Assert.Equal(2, search.Count);

                    search = M_COMDTDB.SearchForExtended(null, null, null, null, null, null, filterDate, 10, uow);
                    Assert.Equal(2, search.Count);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}
