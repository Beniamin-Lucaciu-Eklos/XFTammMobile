using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLGMSE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class M_PLGDBTest : MdmNonParallelTester
    {
        [Fact]
        public void TestM_PLGCreateLoadSearch()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "MSE", "M_PLG", "M_PLGMSE");

                    string idn = SampleORM.SampleIDN;
                    SampleDto.CreateSampleCompany(idn, uow);

                    var service = MdmServiceKind.Gas;

                    MSE mse = SampleORM.BuildSampleMSE(service, uow.Context);
                    mse.IDN = idn;
                    MSE mseCreated = MSEDB.Create(mse, uow);

                    UTE ute = SampleORM.BuildSampleUTE(service, uow.Context);
                    ute.IDN = idn;
                    ute = UTEDB.Create(ute, uow);

                    MMU mmu = SampleORM.BuildSampleMMU(uow.Context);
                    mmu.IDN = ute.IDN;
                    mmu.KUT = ute.KUT;
                    mmu.KSE = mse.KSE;
                    mmu.DMOF = DateTime.MaxValue;
                    mmu = MMUDB.Create(mmu, uow);

                    M_PLG m_plg1 = SampleORM.BuildSampleM_PLG(MdmHesPluginKind.Terranova, "url", "noUrl", uow.Context, idn, true);
                    m_plg1.CERCLI = new byte[] { 1, 2 };
                    m_plg1.CERSER = new byte[] { 3, 4 };
                    m_plg1.CUSPARS = (new InternalHesPluginV1CustomParameters
                    {
                        ConnectionFactory = "ConnectionFactory",
                        SecurityImplementationKind = MdmHesMeterKeyClientSecurityImplementationKind.EnelTwoBeatSecureWithToken,
                        TokenServiceInfo = new InternalHesPluginV1TokenServiceInfo()
                        {
                            UserId = "testPin",
                            Url = "testUrl"
                        },
                        MasterfilesTriggerAlignmentMode = MdmHesMasterfilesTriggerAlignmentMode.Delete,
                        ClientCertificateDnsIdentity = "testDnsCli",
                        ServiceCertificateDnsIdentity = "testDnsSer",
                        WSUrl = "testEndUserDeviceUrl",
                    }).TrySerializeAsJson(uow.Context);
                    m_plg1.EFEAT = "Feature 1";
                    m_plg1.EFEAT2 = "Feature 2";
                    m_plg1.PWDCLI = "PWDCLI";
                    m_plg1.PWDSER = "PWDSER";
                    m_plg1.URL = "URL";
                    m_plg1.URL2 = "URL2";
                    m_plg1.URLKWS = "URLKWS";
                    M_PLG m_plg2 = SampleORM.BuildSampleM_PLG(MdmHesPluginKind.Terranova, "url2", "urlws2", uow.Context, idn, false);

                    M_PLG m_plg1Created = M_PLGDB.Create(m_plg1, uow);
                    m_plg1.KPL = m_plg1Created.KPL;

                    M_PLG m_plg2Created = M_PLGDB.Create(m_plg2, uow);
                    m_plg2.KPL = m_plg2Created.KPL;

                    if (!NotNullAndEquals(m_plg1, m_plg1Created))
                        throw new InvalidOperationException("Create M_PLG failed!");

                    if (!NotNullAndEquals(m_plg1, M_PLGDB.Load(m_plg1, uow)))
                        throw new InvalidOperationException("Load M_PLG failed!");

                    var mplgLoaded = M_PLGDB.LoadPrimary(new SINFOKEY() { IDN = idn }, uow);

                    if (!NotNullAndEquals(m_plg1, mplgLoaded))
                        throw new InvalidOperationException("Load primary Company Plugin failed!");

                    mplgLoaded = M_PLGDB.Search(new TrnModelKeyArrayFilter<M_PLGKEY>(m_plg1, uow.Encryptor), null, null, null, null, 100, uow).FirstOrDefault();

                    if (!NotNullAndEquals(m_plg1, mplgLoaded))
                        throw new InvalidOperationException("Search with M_PLG key failed!");


                    var cuspars = m_plg1Created.CUSPARS.TryDeserializeJson<InternalHesPluginV1CustomParameters>(uow.Context);

                    AssertTrue(cuspars.MasterfilesTriggerAlignmentMode == MdmHesMasterfilesTriggerAlignmentMode.Delete, "MdmHesMasterfilesTriggerAlignmentMode must be Delete");

                    mplgLoaded = M_PLGDB.Search(new TrnModelKeyArrayFilter<M_PLGKEY>(m_plg2, uow.Encryptor), null, null, null, null, 100, uow).FirstOrDefault();

                    if (!NotNullAndEquals(m_plg2, mplgLoaded))
                        throw new InvalidOperationException("Search with M_PLG key failed!");

                    mplgLoaded = M_PLGDB.Search(null, null, new TrnModelKeyArrayFilter<SINFOKEY>(new SINFOKEY() { IDN = idn }, uow.Encryptor), null, new TrnBooleanFilter(true), 100, uow).FirstOrDefault();

                    if (!NotNullAndEquals(m_plg1, mplgLoaded))
                        throw new InvalidOperationException("Search primary Company Plugin failed!");

                    mplgLoaded = M_PLGDB.Search(null, null, new TrnModelKeyArrayFilter<SINFOKEY>(new SINFOKEY { IDN = idn }, uow.Encryptor), null, new TrnBooleanFilter(false), 100, uow).FirstOrDefault();

                    if (!NotNullAndEquals(m_plg2, mplgLoaded))
                        throw new InvalidOperationException("Search secondary plugin failed!");

                    M_PLGMSE m_plgmse = new M_PLGMSE() { IDN = idn, KPL = m_plg2.KPL, KSE = mse.KSE };
                    m_plgmse = M_PLGMSEDB.Create(m_plgmse, uow);

                    var devicePlugins = M_PLGDB.SearchForDevice(new TrnModelKeyArrayFilter<SINFOKEY>(new SINFOKEY { IDN = idn }, uow.Encryptor), null, new TrnStringArrayFilter(mse.CODMSE), null, null, null, 0, uow);
                    AssertTrue(devicePlugins.Count() == 1);

                    var devicePlugin = devicePlugins.First();

                    if (!NotNullAndEquals(m_plg2, devicePlugin))
                        throw new InvalidOperationException("Load device plugin by codmse failed!");

                    devicePlugins = M_PLGDB.SearchForDevice(new TrnModelKeyArrayFilter<SINFOKEY>(new SINFOKEY { IDN = idn }, uow.Encryptor), new TrnModelKeyArrayFilter<MSEKEY>(mse, uow.Encryptor), null, null, null, null, 0, uow);
                    AssertTrue(devicePlugins.Count() == 1);

                    devicePlugin = devicePlugins.First();

                    if (!NotNullAndEquals(m_plg2, devicePlugin))
                        throw new InvalidOperationException("Load device plugin by mse key failed!");

                    devicePlugin = M_PLGDB.SearchForDevice(new TrnModelKeyArrayFilter<SINFOKEY>(new SINFOKEY { IDN = idn }, uow.Encryptor), null, new TrnStringArrayFilter(mse.CODMSE), new TrnStringArrayFilter(ute.CODUTE), null, null, 100, uow).FirstOrDefault();

                    if (!NotNullAndEquals(m_plg2, devicePlugin))
                        throw new InvalidOperationException("Load device plugin by codmse and codute failed!");

                    devicePlugin = M_PLGDB.SearchForDevice(new TrnModelKeyArrayFilter<SINFOKEY>(new SINFOKEY { IDN = idn }, uow.Encryptor), null, null, new TrnStringArrayFilter(ute.CODUTE), null, null, 100, uow).FirstOrDefault();

                    if (!NotNullAndEquals(m_plg2, devicePlugin))
                        throw new InvalidOperationException("Load device plugin by codute failed!");


                    var plugins = M_PLGDB.Search(null, null, null, new TrnEnumArrayFilter<MdmHesPluginKind>(MdmHesPluginKind.EnelTwoBeat), null, 100, uow);
                    AssertTrue(plugins.Count() == 0);

                    plugins = M_PLGDB.Search(null, null, null, new TrnEnumArrayFilter<MdmHesPluginKind>(MdmHesPluginKind.Terranova), null, 100, uow);
                    AssertTrue(plugins.Count() == 2);

                    M_PLGDB.Delete(m_plg1, uow);
                    mplgLoaded = M_PLGDB.LoadPrimary(new SINFOKEY() { IDN = idn }, uow);
                    AssertTrue(mplgLoaded?.KPL.IsNullOrEmpty() ?? true);


                    M_PLG m_plg3 = SampleORM.BuildSampleM_PLG(MdmHesPluginKind.Terranova, "url", "noUrl", uow.Context, "ABCD", true);
                    M_PLG m_plg4 = SampleORM.BuildSampleM_PLG(MdmHesPluginKind.Terranova, "url", "noUrl", uow.Context, "EFGH", true);

                    M_PLGDB.Create(m_plg3, uow);
                    M_PLGDB.Create(m_plg4, uow);

                    SampleDto.CreateSampleCompany(m_plg3.IDN, uow);
                    SampleDto.CreateSampleCompany(m_plg4.IDN, uow);

                    plugins = M_PLGDB.Search(null, null, new TrnModelKeyArrayFilter<SINFOKEY>(new TrnStringArrayFilter(m_plg3.GetId(uow.Encryptor), m_plg4.GetId(uow.Encryptor)), uow.Encryptor), null, new TrnBooleanFilter(true), 0, uow);
                    AssertTrue(plugins.Count() == 2);

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        private bool Equals(string a, string b)
        {
            return a.IsNullOrEmpty() ? b.IsNullOrEmpty() : a == b;
        }

        private bool NotNullAndEquals(M_PLG a, M_PLG b)
        {
            return (a != null && b != null &&
               a.IDN == b.IDN &&
               a.KPL == b.KPL &&
               Equals(a.CUSPARS, b.CUSPARS) &&
               Equals(a.DPL, b.DPL) &&
               Equals(a.PWDCLI, b.PWDCLI) &&
               Equals(a.PWDSER, b.PWDSER) &&
               a.TYP == b.TYP &&
               a.FPY == b.FPY &&
               Equals(a.URL, b.URL) &&
               Equals(a.URL2, b.URL2) &&
               Equals(a.EFEAT, b.EFEAT) &&
               Equals(a.EFEAT2, b.EFEAT2) &&
               Equals(a.URLKWS, b.URLKWS));
        }

        [Fact(Skip = "Updating M_PLG manually only")]
        public void ImportCertificatesForEnelTwoBeatSecureEntries()
        {
            ImportCertificatesForEnelTwoBeatSecureEntriesCore();
        }

        [Theory(Skip = "Updating M_PLG manually only"), MemberData(nameof(GetOnConsoleLogMessage))]
        public void ImportCertificatesForEnelTwoBeatSecureEntriesCore(OnLogMessage logMessage = null)
        {
            var context = CreateDbContext(new TrnLoggerStub() { OnLogMessage = logMessage });

            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(context))
            {
                string CLIENT_CERTIFICATE_PATH = Path.Combine(uow.Context.Application.StorageInfo.PersistentPath.FullPath, "WSSecurity\\aaa.p12");
                const string CLIENT_CERT_PASSWORD = "Qu!551tati3s";

                string SERVICE_CERTIFICATE_PATH = Path.Combine(uow.Context.Application.StorageInfo.PersistentPath.FullPath, "WSSecurity\\TwoBeatWScert.p12");
                const string SERVER_CERT_PASSWORD = "r0b3rT0m1ch3L5";

                var clientCertificateFile = File.ReadAllBytes(CLIENT_CERTIFICATE_PATH);
                var serviceCertificateFile = File.ReadAllBytes(SERVICE_CERTIFICATE_PATH);

                uow.Transactional(inTransaction =>
                {
                    var kindFilter = new TrnEnumArrayFilter<MdmHesPluginKind>() { Value = new List<MdmHesPluginKind>() { MdmHesPluginKind.EnelTwoBeat } };

                    var mPLGItems = M_PLGDB.Search(null, null, null, kindFilter, null, 0, uow);

                    foreach (var mPLGItem in mPLGItems)
                    {
                        //Sicuro -> http://10.200.8.80:4201/AMMServicesWeb/services/SecureQueryMeterKeyService/
                        //Non sicuro -> http://atwplas01p.met.edyna.net:4201/AMMServicesWeb/services/QueryMeterKeyService

                        mPLGItem.CUSPARS = "{\"securityImplementationKind\": \"EnelTwoBeatSecure\"}";

                        mPLGItem.CERCLI = clientCertificateFile;
                        mPLGItem.PWDCLI = uow.Encryptor.Encrypt(mPLGItem.PWDCLI.IfNullOrWhiteSpace(() => CLIENT_CERT_PASSWORD));

                        mPLGItem.CERSER = serviceCertificateFile;
                        mPLGItem.PWDSER = uow.Encryptor.Encrypt(mPLGItem.PWDSER.IfNullOrWhiteSpace(() => SERVER_CERT_PASSWORD));

                        var updatedItem = M_PLGDB.UpdateCertificatesData(mPLGItem, uow);

                        Assert.True(updatedItem.CERCLI.SequenceEqual(mPLGItem.CERCLI), "Loaded Client Certificate does not match with M_PLG Client Certificate!");
                        Assert.True(updatedItem.CERSER.SequenceEqual(mPLGItem.CERSER), "Loaded Service Certificate does not match with M_PLG Service Certificate!");
                        Assert.True(updatedItem.CUSPARS == mPLGItem.CUSPARS, "Custom parameters do not match with M_PLG Client Certificate!");
                    }
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }



        [Fact]
        public void M_PLGDBTest_SearchForDefault()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    string idn1 = "AAAA";
                    string idn2 = "BBBB";
                    string idn3 = "CCCC";

                    CleanUpDbTables(uow, "M_PLG", "M_PLGMSE");

                    SampleDto.CreateSampleCompany(idn1, uow);
                    SampleDto.CreateSampleCompany(idn2, uow);
                    SampleDto.CreateSampleCompany(idn3, uow);

                    M_PLG m_plg1Idn1 = SampleORM.BuildSampleM_PLG(MdmHesPluginKind.Terranova, "url1idn1", "noUrl", uow.Context, idn1, true);
                    M_PLG m_plg2Idn1 = SampleORM.BuildSampleM_PLG(MdmHesPluginKind.Terranova, "url2idn1", "noUrl", uow.Context, idn1);
                    M_PLG m_plg3Idn1 = SampleORM.BuildSampleM_PLG(MdmHesPluginKind.EnelTwoBeat, "url3idn1", SampleORM.SampleUrlWsSecurityKeysInternalFake, uow.Context, idn1);

                    M_PLG m_plg1Idn2 = SampleORM.BuildSampleM_PLG(MdmHesPluginKind.EnelTwoBeat, "url1idn2", SampleORM.SampleUrlWsSecurityKeysInternalFake, uow.Context, idn2, true);

                    var m_plg1Idn1Created = M_PLGDB.Create(m_plg1Idn1, uow);
                    var m_plg2Idn1Created = M_PLGDB.Create(m_plg2Idn1, uow);
                    var m_plg3Idn1Created = M_PLGDB.Create(m_plg3Idn1, uow);

                    var m_plg1Idn2Created = M_PLGDB.Create(m_plg1Idn2, uow);

                    var plugins = M_PLGDB.Search(null, null, null, null, null, 0, uow);

                    AssertTrue(plugins.Count() == 4);

                    var defaultPlugins = M_PLGDB.Search(null, null, null, null, new TrnBooleanFilter(true), 0, uow);


                    AssertTrue(defaultPlugins.Where(x => x.IDN == idn1).Count() == 1);
                    AssertTrue(defaultPlugins.Where(x => x.IDN == idn2).Count() == 1);
                    AssertTrue(defaultPlugins.Where(x => x.IDN == idn3).Count() == 0);

                    var defaultPluginIdn1 = defaultPlugins.Where(x => x.IDN == idn1).First();
                    var defaultPluginIdn2 = defaultPlugins.Where(x => x.IDN == idn2).First();


                    AssertTrue(NotNullAndEquals(m_plg1Idn1Created, defaultPluginIdn1));
                    AssertTrue(NotNullAndEquals(m_plg1Idn2Created, defaultPluginIdn2));

                    M_PLG m_plg1Idn3 = SampleORM.BuildSampleM_PLG(MdmHesPluginKind.Terranova, "url1idn3", "url1idn3ws", uow.Context, idn3, true);

                    var m_plg1Idn3Created = M_PLGDB.Create(m_plg1Idn3, uow);

                    plugins = M_PLGDB.Search(null, null, null, null, null, 0, uow);

                    AssertTrue(plugins.Count() == 5);

                    defaultPlugins = M_PLGDB.Search(null, null, null, null, new TrnBooleanFilter(true), 0, uow);

                    AssertTrue(defaultPlugins.Where(x => x.IDN == idn1).Count() == 1);
                    AssertTrue(defaultPlugins.Where(x => x.IDN == idn2).Count() == 1);
                    AssertTrue(defaultPlugins.Where(x => x.IDN == idn3).Count() == 1);

                    defaultPluginIdn1 = defaultPlugins.Where(x => x.IDN == idn1).First();
                    defaultPluginIdn2 = defaultPlugins.Where(x => x.IDN == idn2).First();
                    var defaultPluginIdn3 = defaultPlugins.Where(x => x.IDN == idn3).First();

                    AssertTrue(NotNullAndEquals(m_plg1Idn1Created, defaultPluginIdn1));
                    AssertTrue(NotNullAndEquals(m_plg1Idn2Created, defaultPluginIdn2));
                    AssertTrue(NotNullAndEquals(m_plg1Idn3Created, defaultPluginIdn3));

                    defaultPlugins = M_PLGDB.Search(null, null, new TrnModelKeyArrayFilter<SINFOKEY>(new SINFOKEY { IDN = idn1 }, uow.Encryptor), null, new TrnBooleanFilter(true), 0, uow);

                    AssertTrue(defaultPlugins.Count() == 1);

                    defaultPluginIdn1 = defaultPlugins.First();

                    AssertTrue(NotNullAndEquals(m_plg1Idn1Created, defaultPluginIdn1));

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        [Fact(Skip = "Only to extract certificates from DB")]
        public void ExtractCertificatesFromDBAndDecryptPwd()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    try
                    {
                        var idn = "00D4";
                        var kpl = "001";
                        string filePathCercli = @"C:\temp\cercli.p12";
                        string filePathCerser = @"C:\temp\cerser.p12";

                        var mplg = SearchByPK(idn, kpl, uow).FirstOrDefault();
                        Assert.NotNull(mplg);

                        File.WriteAllBytes(filePathCercli, mplg.CERCLI);
                        File.WriteAllBytes(filePathCerser, mplg.CERSER);

                        var pwdcli = uow.Encryptor.Decrypt(mplg.PWDCLI);
                        var pwdser = uow.Encryptor.Decrypt(mplg.PWDSER);

                        Assert.True(true);

                    }
                    catch (Exception ex)
                    {
                        Assert.True(false, "Exception: " + ex.Message);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }

        private static List<M_PLG> SearchByPK(string idn, string kpl, MdmV1UnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@"select M_PLG.* from M_PLG
                    where idn=@IDN and KPL=@KPL ");
                qb.AddParam("IDN", idn);
                qb.AddParam("KPL", kpl);

                List<M_PLG> items = qb.Search<M_PLG>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_PLG>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }
    }
}
