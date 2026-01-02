using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwFeatures;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMenuItems;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwProfiles;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwProfiles;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.CFGNEG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LNG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.OPC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.XMNU;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwProfiles;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class SwProfileServiceTest : MdmNonParallelTester
    {
        private static ISwProfileV1Service BuildSwProfileService(IMdmUnitOfWork uow)
        {
            SwProfileV1DbRepository repoSwProfiles = new SwProfileV1DbRepository() { UnitOfWork = uow };
            SwProfileV1Service svcSwProfiles = new SwProfileV1Service(repoSwProfiles) { UnitOfWork = uow };

            return svcSwProfiles;
        }

        [Fact]
        public void SwProfileServiceV1_CreateLoad()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "CFGNEG");

                    string idn = SampleORM.SampleIDN;
                    SampleDto.CreateSampleCompany(idn, uow);

                    var svcSwProfiles = BuildSwProfileService(uow);

                    SwProfileV1 sampleItem = SampleDto.BuildSampleSwProfileV1(uow.Context);

                    SwProfileV1 savedItem = svcSwProfiles.Create(sampleItem).Data;

                    var settings = new TrnSearchSettingsV1();

                    var resultLoad = svcSwProfiles.LoadForApi(savedItem.Id, settings) as TrnDataOutcome<TrnDto>;

                    SwProfileV1 loadedITem = resultLoad.Data.ConvertTo<SwProfileV1>();

                    Assert.Equal(loadedITem.Id, savedItem.Id);
                    AssertTrue(loadedITem.SwModules.IsNullOrEmpty());

                    string moduleCode = MdmSwSettingConstants.ModuleCodeForCommandCommunicationMonitor;
                    ActivateModule(uow, idn, moduleCode);

                    resultLoad = svcSwProfiles.LoadForApi(savedItem.Id, settings) as TrnDataOutcome<TrnDto>;

                    loadedITem = resultLoad.Data.ConvertTo<SwProfileV1>();

                    AssertTrue(loadedITem.SwModules.Count == 1 && loadedITem.SwModules.First().InternalCode == moduleCode);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void SwProfileServiceV1_AuthProfile()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var svcSwProfiles = BuildSwProfileService(uow);

                    string idn = "%%%%";
                    string idh = "%%";
                    string koc = "%%";

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                    qb.Append($"insert into sinfoc (idh, dhie, tyco) values ('{idh}', 'Terranova Holding', 'O'); " +
                        $"insert into sinfo(IDN, DNE1, IDNEX) select '{idn}', 'Terranova Company', '{idn}';" +
                        $"insert into sinfoh(idh, idn) select '{idh}', IDN from SINFO; " +
                        $"insert into opc (idn, koc, appn, typp, doc) select '{idn}', '{koc}', 'W', 'A', 'Owner';" +
                        $"insert into ocf(idn, koc, ffu, fab) values('{idn}', '{koc}', 'HADM', 'A');" +
                        $"truncate table xmnu;" +
                        $"truncate table xpermissions;");
                    qb.Execute();

                    var opcKey = new OPCKEY { IDN = idn, KOC = koc };
                    var swProfileId = opcKey.GetId(uow.Encryptor);

                    var loadedItem = svcSwProfiles.Load(swProfileId, false);

                    AssertTrue(loadedItem.Id == swProfileId);
                    AssertTrue((loadedItem.SwMenuItems?.Count ?? 0) == 0);

                    loadedItem = svcSwProfiles.Load(swProfileId, true);

                    AssertTrue(loadedItem.Id == swProfileId);
                    AssertTrue((loadedItem.SwMenuItems?.Count ?? 0) == 0);

                    qb = uow.CreateQueryBuilder();
                    qb.Append($"insert into xmnu (appn, kmn, kmnp, des, ord, gen, lkssm, lkssg, lksst, lkssl, lkssn, url, lmo) values ('W', '00', null, 'P1', 1, NULL, 'G$E$H', NULL, NULL, NULL, NULL,'url', null);");
                    qb.Execute();

                    loadedItem = svcSwProfiles.Load(swProfileId, false);

                    AssertTrue((loadedItem.SwMenuItems?.Count ?? 0) == 0);

                    loadedItem = svcSwProfiles.Load(swProfileId, true);

                    AssertTrue(loadedItem.SwMenuItems.Count == 1);

                    var cfgnegM1 = new CFGNEG { IDN = idn, PARAM = "M1", VALPARAM = "X" };

                    qb = uow.CreateQueryBuilder();
                    qb.Append($"insert into xmnu (appn, kmn, kmnp, des, ord, gen, lkssm, lkssg, lksst, lkssl, lkssn, url, lmo) values ('W', '01', null, 'P2', 1, NULL, 'G$E$H', NULL, NULL, NULL, NULL,'url', '{cfgnegM1.PARAM}|ALTRO');");
                    qb.Execute();

                    loadedItem = svcSwProfiles.Load(swProfileId, true);

                    AssertTrue(loadedItem.SwMenuItems.Count == 1);

                    CFGNEGDB.Delete(cfgnegM1, uow);
                    CFGNEGDB.Create(cfgnegM1, uow);

                    loadedItem = svcSwProfiles.Load(swProfileId, true);

                    AssertTrue(loadedItem.SwMenuItems.Count == 2);

                    AssertTrue(loadedItem.SwFeatures.Where(x => x.Code == MdmConstants.TrnPermissionExtendedCode).Count() == 1);

                    qb = uow.CreateQueryBuilder();
                    qb.Append($"insert into XPERMISSIONS (APPN, TYP,IDPER,DAC,DES,LKS,LMO,ORD) values ('W', 'S', 'PR1', 'DAC', 'Permesso 1', NULL, NULL, 0);");
                    qb.Execute();

                    loadedItem = svcSwProfiles.Load(swProfileId, false);

                    AssertTrue(loadedItem.SwFeatures.Where(x => x.Code == MdmConstants.TrnPermissionExtendedCode).Count() == 1);
                    AssertTrue(loadedItem.SwFeatures.Where(x => x.Code == "SPR1").Count() == 1);

                    var cfgnegM2 = new CFGNEG { IDN = idn, PARAM = "M2", VALPARAM = "X" };

                    qb = uow.CreateQueryBuilder();
                    qb.Append($"insert into XPERMISSIONS (APPN, TYP,IDPER,DAC,DES,LKS,LMO,ORD) values ('W', 'S', 'PR2', 'DAC', 'Permesso 1', NULL, '{cfgnegM2.PARAM}|ALTRO', 0);");
                    qb.Execute();

                    loadedItem = svcSwProfiles.Load(swProfileId, false);

                    AssertTrue(loadedItem.SwFeatures.Where(x => x.Code == MdmConstants.TrnPermissionExtendedCode).Count() == 1);
                    AssertTrue(loadedItem.SwFeatures.Where(x => x.Code == "SPR1").Count() == 1);

                    CFGNEGDB.Delete(cfgnegM2, uow);
                    CFGNEGDB.Create(cfgnegM2, uow);

                    loadedItem = svcSwProfiles.Load(swProfileId, false);

                    AssertTrue(loadedItem.SwFeatures.Where(x => x.Code == MdmConstants.TrnPermissionExtendedCode).Count() == 1);
                    AssertTrue(loadedItem.SwFeatures.Where(x => x.Code == "SPR1").Count() == 1);
                    AssertTrue(loadedItem.SwFeatures.Where(x => x.Code == "SPR2").Count() == 1);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void SwProfileServiceV1_MenuItems()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var svcSwProfiles = BuildSwProfileService(uow);

                    string idn1 = "AAAA";
                    string idn2 = "BBBB";
                    string idh1 = "AA";
                    string idh2 = "BB";
                    string idh = SampleORM.SampleIDH;
                    string koc = SampleORM.SampleKOC;
                    string klgn = SampleORM.SampleKLGN;
                    string kop = SampleORM.SampleKOP;
                    string kauth = SampleORM.SampleKAUTH;

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                    qb.Append($"insert into sinfoc (idh, dhie, tyco) values ('{idh}', 'Holding', 'H');" +
                        $"insert into sinfo(IDN, DNE1, IDNEX) select '{idn1}', 'AZ1', '{idn1}' where not exists(select IDN from SINFO where IDN = '{idn1}');" +
                        $"insert into sinfo(IDN, DNE1, IDNEX) select '{idn2}', 'AZ2', '{idn2}' where not exists(select IDN from SINFO where IDN = '{idn2}');" +
                        $"insert into sinfoc (idh, dhie, tyco) values ('{idh1}', 'AZ1', 'C');" +
                        $"insert into sinfoc (idh, dhie, tyco) values ('{idh2}', 'AZ2', 'C');" +
                        $"insert into sinfoh(idh, idn) select '{idh}', IDN from SINFO;" +
                        $"insert into sinfoh(idh, idn) select '{idh1}', '{idn1}';" +
                        $"insert into sinfoh(idh, idn) select '{idh2}', '{idn2}';" +
                        $"insert into opc (idn, koc, appn, typp, doc) select '{idn1}', '{koc}', 'W', 'A', 'PA';" +
                        $"insert into opc (idn, koc, appn, typp, doc) select '{idn2}', '{koc}', 'W', 'A', 'PB';" +
                        $"insert into lgn (idh, klgn, nom, cog, eml, usn, psw, dtexp, fst, lng, dtla, pswcnt, kauth, lcper) values ('{idh}', '{klgn}', 'MasterUser', 'Terranova', 'auth@terranovasoftware.eu', 'sistemi', 'JUSTASAMPLEVALUE________________', '20991231','Y','EN','20010101000101',0, '{kauth}', null);" +
                        $"insert into ope(idn, kop, dop, usn, eml, fst, lks, koc, kocw) select '{idn1}', '{kop}', 'OPEA', 'sistemi', 'auth@terranovasoftware.eu', 'Y', 'G$E', '#0', '{koc}';" +
                        $"insert into ope(idn, kop, dop, usn, eml, fst, lks, koc, kocw) select '{idn2}', '{kop}', 'OPEB', 'sistemi', 'auth@terranovasoftware.eu', 'Y', 'G$E', '#0', '{koc}';" +
                        $"insert into lgnope(idn, kop, idh, klgn) select '{idn1}', '{kop}', '{idh}', '{klgn}';" +
                        $"insert into lgnope(idn, kop, idh, klgn) select '{idn2}', '{kop}', '{idh}', '{klgn}'; ");

                    qb.Execute();

                    string userId = new LGNKEY { IDH = idh, KLGN = klgn, KAUTH = kauth }.GetId(uow.Encryptor);

                    uow.Context.User.Id = userId;

                    XMNU xmnuWeb1 = new XMNU
                    {
                        APPN = TrnApplicationKind.Web,
                        DES = "PW1",
                        KMN = "000",
                    };
                    XMNU xmnuWeb2 = new XMNU
                    {
                        APPN = TrnApplicationKind.Web,
                        DES = "PW2",
                        KMN = "001",
                    };
                    XMNU xmnuMobile1WithLmo = new XMNU
                    {
                        APPN = TrnApplicationKind.Mobile,
                        DES = "PM1",
                        KMN = "002",
                        LMO = "M1"
                    };
                    XMNU xmnuMobile2 = new XMNU
                    {
                        APPN = TrnApplicationKind.Mobile,
                        DES = "PM2",
                        KMN = "003",
                    };
                    XMNU xmnuDesktop = new XMNU
                    {
                        APPN = TrnApplicationKind.Desktop,
                        DES = "PD1",
                        KMN = "004",
                    };

                    qb.Append($"truncate table xmnu;");
                    qb.Execute();

                    qb.Append($"insert into xmnu(appn, kmn, kmnp, des, ord, gen, lkssm, lkssg, lksst, lkssl, lkssn, url, lmo) values('{xmnuWeb1.APPN.GetDbValue()}', '{xmnuWeb1.KMN}', NULL, '{xmnuWeb1.DES}', 8, null, 'G$E$H', NULL, NULL, NULL, NULL, NULL, NULL); " +
                        $"insert into xmnu(appn, kmn, kmnp, des, ord, gen, lkssm, lkssg, lksst, lkssl, lkssn, url, lmo) values('{xmnuWeb2.APPN.GetDbValue()}', '{xmnuWeb2.KMN}', NULL, '{xmnuWeb2.DES}', 8, null, 'G$E$H', NULL, NULL, NULL, NULL, NULL, NULL); " +
                        $"insert into xmnu(appn, kmn, kmnp, des, ord, gen, lkssm, lkssg, lksst, lkssl, lkssn, url, lmo) values('{xmnuMobile1WithLmo.APPN.GetDbValue()}', '{xmnuMobile1WithLmo.KMN}', NULL, '{xmnuMobile1WithLmo.DES}', 8, null, 'G$E$H', NULL, NULL, NULL, NULL, NULL, '{xmnuMobile1WithLmo.LMO}'); " +
                        $"insert into xmnu(appn, kmn, kmnp, des, ord, gen, lkssm, lkssg, lksst, lkssl, lkssn, url, lmo) values('{xmnuMobile2.APPN.GetDbValue()}', '{xmnuMobile2.KMN}', NULL, '{xmnuMobile2.DES}', 8, null, 'G$E$H', NULL, NULL, NULL, NULL, NULL, NULL); " +
                        $"insert into xmnu(appn, kmn, kmnp, des, ord, gen, lkssm, lkssg, lksst, lkssl, lkssn, url, lmo) values('{xmnuDesktop.APPN.GetDbValue()}', '{xmnuDesktop.KMN}', NULL, '{xmnuDesktop.DES}', 8, null, 'G$E$H', NULL, NULL, NULL, NULL, NULL, NULL); ");

                    qb.Execute();

                    var menus = svcSwProfiles.SearchForLoggedUserEnabledSwMenus(new SwMenuItemV1Filters(), new TrnSearchSettingsV1());
                    AssertTrue(menus.Count() == 0);

                    qb.Append($"update lgn set lcper='HADM' where idh='{idh}' and klgn='{klgn}';");
                    qb.Execute();

                    menus = svcSwProfiles.SearchForLoggedUserEnabledSwMenus(new SwMenuItemV1Filters(), new TrnSearchSettingsV1());
                    AssertTrue(menus.Count() == 3);
                    AssertTrue(menus.Where(x => x.Description == xmnuMobile1WithLmo.DES).Count() == 0);

                    CFGNEG cfgnegXmnuMobile1 = new CFGNEG
                    {
                        IDN = idn2,
                        PARAM = xmnuMobile1WithLmo.LMO,
                        VALPARAM = "X"
                    };
                    CFGNEGDB.Delete(cfgnegXmnuMobile1, uow);
                    CFGNEGDB.Create(cfgnegXmnuMobile1, uow);

                    menus = svcSwProfiles.SearchForLoggedUserEnabledSwMenus(new SwMenuItemV1Filters(), new TrnSearchSettingsV1());
                    AssertTrue(menus.Count() == 4);
                    AssertTrue(menus.Where(x => x.Description == xmnuMobile1WithLmo.DES).Count() == 1);

                    qb.Append($"update lgn set lcper=null where idh='{idh}' and klgn='{klgn}';");
                    qb.Execute();

                    CFGNEGDB.Delete(cfgnegXmnuMobile1, uow);

                    menus = svcSwProfiles.SearchForCompanyAllowedMenus(new SwMenuItemV1Filters(), new TrnSearchSettingsV1());
                    AssertTrue(menus.Count() == 3);
                    AssertTrue(menus.Where(x => x.Description == xmnuWeb1.DES).Count() == 1);
                    AssertTrue(menus.Where(x => x.Description == xmnuWeb2.DES).Count() == 1);
                    AssertTrue(menus.Where(x => x.Description == xmnuMobile2.DES).Count() == 1);


                    qb.Append($"insert into ocf(idn, koc, ffu, fab) values('{idn1}', '{koc}', 'HADM', 'A');");
                    qb.Execute();

                    menus = svcSwProfiles.SearchForLoggedUserEnabledSwMenus(new SwMenuItemV1Filters(), new TrnSearchSettingsV1());

                    AssertTrue(menus.Count() == 3);
                    AssertTrue(menus.Where(x => x.Description == xmnuMobile1WithLmo.DES).Count() == 0);

                    CFGNEGDB.Create(cfgnegXmnuMobile1, uow);

                    menus = svcSwProfiles.SearchForLoggedUserEnabledSwMenus(new SwMenuItemV1Filters(), new TrnSearchSettingsV1());
                    AssertTrue(menus.Count() == 4);
                    AssertTrue(menus.Where(x => x.Description == xmnuMobile1WithLmo.DES).Count() == 1);

                    var companyIdFilter = new TrnStringFilter(new SINFOKEY { IDN = cfgnegXmnuMobile1.IDN }.GetId(uow.Encryptor));

                    menus = svcSwProfiles.SearchForCompanyAllowedMenus(new SwMenuItemV1Filters() { CompanyId = companyIdFilter }, new TrnSearchSettingsV1());
                    AssertTrue(menus.Count() == 4);
                    AssertTrue(menus.Where(x => x.Description == xmnuWeb1.DES).Count() == 1);
                    AssertTrue(menus.Where(x => x.Description == xmnuWeb2.DES).Count() == 1);
                    AssertTrue(menus.Where(x => x.Description == xmnuMobile1WithLmo.DES).Count() == 1);
                    AssertTrue(menus.Where(x => x.Description == xmnuMobile2.DES).Count() == 1);

                    qb.Append($"delete from ocf where idn = '{idn1}' and koc = '{koc}';");
                    qb.Execute();

                    var opcIdn1 = new OPCKEY { IDN = idn1, KOC = koc };
                    var opcIdn2 = new OPCKEY { IDN = idn2, KOC = koc };

                    qb.Append($"insert into ocf(idn, koc, ffu, fab) values('{opcIdn1.IDN}', '{opcIdn1.KOC}', 'T{xmnuWeb1.KMN}', 'A');");
                    qb.Append($"insert into ocf(idn, koc, ffu, fab) values('{opcIdn1.IDN}', '{opcIdn1.KOC}', 'T{xmnuWeb2.KMN}', 'N');");
                    qb.Append($"insert into ocf(idn, koc, ffu, fab) values('{opcIdn2.IDN}', '{opcIdn2.KOC}', 'T{xmnuMobile1WithLmo.KMN}', 'A');");
                    qb.Append($"insert into ocf(idn, koc, ffu, fab) values('{opcIdn2.IDN}', '{opcIdn2.KOC}', 'T{xmnuMobile2.KMN}', 'N');");
                    qb.Append($"insert into ocf(idn, koc, ffu, fab) values('{opcIdn2.IDN}', '{opcIdn2.KOC}', 'T{xmnuDesktop.KMN}', 'N');");
                    qb.Execute();

                    menus = svcSwProfiles.SearchForLoggedUserEnabledSwMenus(new SwMenuItemV1Filters(), new TrnSearchSettingsV1());
                    AssertTrue(menus.Count() == 2);
                    AssertTrue(menus.Where(x => x.Description == xmnuWeb1.DES).Count() == 1);
                    AssertTrue(menus.Where(x => x.Description == xmnuMobile1WithLmo.DES).Count() == 1);


                    menus = svcSwProfiles.SearchForLoggedUserEnabledSwMenus(new SwMenuItemV1Filters() { SmartMeteringApplicableServices = new TrnEnumArrayFilter<MdmServiceKind>(MdmServiceKind.Electric, MdmServiceKind.Gas) }, new TrnSearchSettingsV1());
                    AssertTrue(menus.Count() == 2);

                    menus = svcSwProfiles.SearchForLoggedUserEnabledSwMenus(new SwMenuItemV1Filters() { SmartMeteringApplicableServices = new TrnEnumArrayFilter<MdmServiceKind>(MdmServiceKind.Water) }, new TrnSearchSettingsV1());
                    AssertTrue(menus.Count() == 0);


                    menus = svcSwProfiles.SearchForCompanyAllowedMenus(new SwMenuItemV1Filters() { CompanyId = companyIdFilter }, new TrnSearchSettingsV1());
                    AssertTrue(menus.Count() == 4);
                    AssertTrue(menus.Where(x => x.Description == xmnuWeb1.DES).Count() == 1);
                    AssertTrue(menus.Where(x => x.Description == xmnuWeb2.DES).Count() == 1);
                    AssertTrue(menus.Where(x => x.Description == xmnuMobile1WithLmo.DES).Count() == 1);
                    AssertTrue(menus.Where(x => x.Description == xmnuMobile2.DES).Count() == 1);

                    menus = svcSwProfiles.SearchForCompanyAllowedMenus(new SwMenuItemV1Filters() { }, new TrnSearchSettingsV1());
                    AssertTrue(menus.Count() == 3);
                    AssertTrue(menus.Where(x => x.Description == xmnuWeb1.DES).Count() == 1);
                    AssertTrue(menus.Where(x => x.Description == xmnuWeb2.DES).Count() == 1);
                    AssertTrue(menus.Where(x => x.Description == xmnuMobile2.DES).Count() == 1);

                    menus = svcSwProfiles.SearchForCompanyAllowedMenus(new SwMenuItemV1Filters() { CompanyId = companyIdFilter, Application = new TrnEnumArrayFilter<TrnApplicationKind>(TrnApplicationKind.Mobile) }, new TrnSearchSettingsV1());
                    AssertTrue(menus.Count() == 2);
                    AssertTrue(menus.Where(x => x.Description == xmnuMobile1WithLmo.DES).Count() == 1);
                    AssertTrue(menus.Where(x => x.Description == xmnuMobile2.DES).Count() == 1);

                    menus = svcSwProfiles.SearchForCompanyAllowedMenus(new SwMenuItemV1Filters() { CompanyId = companyIdFilter, Application = new TrnEnumArrayFilter<TrnApplicationKind>(TrnApplicationKind.Mobile), Description = new TrnStringFilter("PM") { Mode = TrnFilterMode.Like } }, new TrnSearchSettingsV1());
                    AssertTrue(menus.Count() == 2);
                    AssertTrue(menus.Where(x => x.Description == xmnuMobile1WithLmo.DES).Count() == 1);
                    AssertTrue(menus.Where(x => x.Description == xmnuMobile2.DES).Count() == 1);

                    menus = svcSwProfiles.SearchForCompanyAllowedMenus(new SwMenuItemV1Filters() { CompanyId = companyIdFilter, Application = new TrnEnumArrayFilter<TrnApplicationKind>(TrnApplicationKind.Mobile), Description = new TrnStringFilter(xmnuMobile2.DES) { Mode = TrnFilterMode.Like } }, new TrnSearchSettingsV1());
                    AssertTrue(menus.Count() == 1);
                    AssertTrue(menus.Where(x => x.Description == xmnuMobile2.DES).Count() == 1);

                    menus = svcSwProfiles.Load(opcIdn1.GetId(uow.Encryptor), true).SwMenuItems;
                    AssertTrue(menus.Count() == 1);
                    AssertTrue(menus.Where(x => x.Description == xmnuWeb1.DES).Count() == 1);

                    menus = svcSwProfiles.Load(opcIdn2.GetId(uow.Encryptor), true).SwMenuItems;
                    AssertTrue(menus.Count() == 1);
                    AssertTrue(menus.Where(x => x.Description == xmnuMobile1WithLmo.DES).Count() == 1);


                    qb.Append($"update ocf set fab='A' where idn='{opcIdn1.IDN}' and koc ='{opcIdn1.KOC}' and ffu ='T{xmnuWeb2.KMN}';");
                    qb.Append($"update ocf set fab='A' where idn='{opcIdn2.IDN}' and koc ='{opcIdn2.KOC}' and ffu ='T{xmnuMobile2.KMN}';");
                    qb.Append($"update ocf set fab='A' where idn='{opcIdn2.IDN}' and koc ='{opcIdn2.KOC}' and ffu ='T{xmnuDesktop.KMN}';");
                    qb.Execute();

                    menus = svcSwProfiles.SearchForLoggedUserEnabledSwMenus(new SwMenuItemV1Filters(), new TrnSearchSettingsV1());
                    AssertTrue(menus.Count() == 4);
                    AssertTrue(menus.Where(x => x.Description == xmnuWeb1.DES).Count() == 1);
                    AssertTrue(menus.Where(x => x.Description == xmnuWeb2.DES).Count() == 1);
                    AssertTrue(menus.Where(x => x.Description == xmnuMobile1WithLmo.DES).Count() == 1);
                    AssertTrue(menus.Where(x => x.Description == xmnuMobile2.DES).Count() == 1);

                    menus = svcSwProfiles.Load(opcIdn1.GetId(uow.Encryptor), true).SwMenuItems;
                    AssertTrue(menus.Count() == 2);
                    AssertTrue(menus.Where(x => x.Description == xmnuWeb1.DES).Count() == 1);
                    AssertTrue(menus.Where(x => x.Description == xmnuWeb2.DES).Count() == 1);

                    menus = svcSwProfiles.Load(opcIdn2.GetId(uow.Encryptor), true).SwMenuItems;
                    AssertTrue(menus.Count() == 2);
                    AssertTrue(menus.Where(x => x.Description == xmnuMobile1WithLmo.DES).Count() == 1);
                    AssertTrue(menus.Where(x => x.Description == xmnuMobile2.DES).Count() == 1);

                    menus = svcSwProfiles.SearchForLoggedUserEnabledSwMenus(new SwMenuItemV1Filters { Application = new TrnEnumArrayFilter<TrnApplicationKind>(TrnApplicationKind.Web) }, new TrnSearchSettingsV1());
                    AssertTrue(menus.Count() == 2);
                    AssertTrue(menus.Where(x => x.Description == xmnuWeb1.DES).Count() == 1);
                    AssertTrue(menus.Where(x => x.Description == xmnuWeb2.DES).Count() == 1);

                    menus = svcSwProfiles.SearchForLoggedUserEnabledSwMenus(new SwMenuItemV1Filters { Application = new TrnEnumArrayFilter<TrnApplicationKind>(TrnApplicationKind.Mobile) }, new TrnSearchSettingsV1());
                    AssertTrue(menus.Count() == 2);
                    AssertTrue(menus.Where(x => x.Description == xmnuMobile1WithLmo.DES).Count() == 1);
                    AssertTrue(menus.Where(x => x.Description == xmnuMobile2.DES).Count() == 1);

                    menus = svcSwProfiles.SearchForLoggedUserEnabledSwMenus(new SwMenuItemV1Filters { Application = new TrnEnumArrayFilter<TrnApplicationKind>(TrnApplicationKind.Web), Description = new TrnStringFilter(xmnuWeb1.DES) { Mode = TrnFilterMode.Like } }, new TrnSearchSettingsV1());
                    AssertTrue(menus.Count() == 1);
                    AssertTrue(menus.Where(x => x.Description == xmnuWeb1.DES).Count() == 1);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void SwProfileServiceV1_Features()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var svcSwProfiles = BuildSwProfileService(uow);

                    string idn = SampleORM.SampleIDN;
                    string idh = SampleORM.SampleIDH;
                    string koc = SampleORM.SampleKOC;
                    string klgn = SampleORM.SampleKLGN;
                    string kop = SampleORM.SampleKOP;
                    string kauth = SampleORM.SampleKAUTH;

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                    qb.Append($"insert into sinfo(IDN, DNE1, IDNEX) select '{idn}', 'AZ1', '{idn}' where not exists(select IDN from SINFO where IDN = '{idn}');" +
                        $"insert into sinfoc (idh, dhie, tyco) values ('{idh}', 'AZ1', 'C');" +
                        $"insert into sinfoh(idh, idn) select '{idh}', '{idn}';" +
                        $"insert into opc (idn, koc, appn, typp, doc) select '{idn}', '{koc}', 'W', 'A', 'PA';" +
                        $"insert into lgn (idh, klgn, nom, cog, eml, usn, psw, dtexp, fst, lng, dtla, pswcnt, kauth, lcper) values ('{idh}', '{klgn}', 'MasterUser', 'Terranova', 'auth@terranovasoftware.eu', 'sistemi', 'JUSTASAMPLEVALUE________________', '20991231','Y','EN','20010101000101',0, '{kauth}', null);" +
                        $"insert into ope(idn, kop, dop, usn, eml, fst, lks, koc, kocw) select '{idn}', '{kop}', 'OPEA', 'sistemi', 'auth@terranovasoftware.eu', 'Y', 'G$E', '#0', '{koc}';" +
                        $"insert into lgnope(idn, kop, idh, klgn) select '{idn}', '{kop}', '{idh}', '{klgn}';");
                    qb.Execute();

                    qb.Append($"truncate table xpermissions;");
                    qb.Execute();

                    string typ = TrnSwFeatureKind.Editing.GetDbValue();
                    string per1Web = "PR1";
                    string per2Mob = "PR2";
                    string per3WebWithLmo = "PR3";
                    string per3Lmo = "M3";

                    string swProfileId = new OPCKEY { IDN = idn, KOC = koc }.GetId(uow.Encryptor);

                    qb.Append($"insert into XPERMISSIONS (APPN, TYP,IDPER,DAC,DES,LKS,LMO,ORD) values ('W', '{typ}', '{per1Web}', 'PER1', 'DES1', NULL, NULL, 0);" +
                        $"insert into XPERMISSIONS (APPN, TYP,IDPER,DAC,DES,LKS,LMO,ORD) values ('M', '{typ}', '{per2Mob}', 'PER2', 'DES2', NULL, NULL, 0);" +
                        $"insert into XPERMISSIONS (APPN, TYP,IDPER,DAC,DES,LKS,LMO,ORD) values ('W', '{typ}', '{per3WebWithLmo}', 'PER3', 'DES3', NULL, '{per3Lmo}', 0);");
                    qb.Execute();

                    var companyIdFilter = new TrnStringFilter(new SINFOKEY { IDN = idn }.GetId(uow.Encryptor));
                    var features = svcSwProfiles.SearchForCompanyAllowedFeatures(new SwFeatureV1Filters() { CompanyId = companyIdFilter }, new TrnSearchSettingsV1());
                    AssertTrue(features.Count() == 2);
                    AssertTrue(features.Where(x => x.Code == $"{typ}{per1Web}").Count() == 1);
                    AssertTrue(features.Where(x => x.Code == $"{typ}{per2Mob}").Count() == 1);

                    qb.Append($"insert into ocf(idn, koc, ffu, fab) values('{idn}', '{koc}', 'HADM', 'A');");
                    qb.Execute();

                    features = svcSwProfiles.SearchForCompanyAllowedFeatures(new SwFeatureV1Filters() { CompanyId = companyIdFilter }, new TrnSearchSettingsV1());
                    AssertTrue(features.Count() == 2);
                    AssertTrue(features.Where(x => x.Code == $"{typ}{per1Web}").Count() == 1);
                    AssertTrue(features.Where(x => x.Code == $"{typ}{per2Mob}").Count() == 1);

                    features = svcSwProfiles.Load(swProfileId, false).SwFeatures;
                    AssertTrue(features.Count() == 3);
                    AssertTrue(features.Where(x => x.Code == MdmConstants.TrnPermissionExtendedCode).Count() == 1);
                    AssertTrue(features.Where(x => x.Code == $"{typ}{per1Web}").Count() == 1);
                    AssertTrue(features.Where(x => x.Code == $"{typ}{per2Mob}").Count() == 1);

                    CFGNEG cfgPer3Lmo = new CFGNEG
                    {
                        IDN = idn,
                        PARAM = per3Lmo,
                        VALPARAM = "X"
                    };
                    CFGNEGDB.Delete(cfgPer3Lmo, uow);
                    CFGNEGDB.Create(cfgPer3Lmo, uow);

                    features = svcSwProfiles.SearchForCompanyAllowedFeatures(new SwFeatureV1Filters() { CompanyId = companyIdFilter }, new TrnSearchSettingsV1());
                    AssertTrue(features.Count() == 3);
                    AssertTrue(features.Where(x => x.Code == $"{typ}{per1Web}").Count() == 1);
                    AssertTrue(features.Where(x => x.Code == $"{typ}{per2Mob}").Count() == 1);
                    AssertTrue(features.Where(x => x.Code == $"{typ}{per3WebWithLmo}").Count() == 1);

                    features = svcSwProfiles.Load(swProfileId, false).SwFeatures;
                    AssertTrue(features.Count() == 4);
                    AssertTrue(features.Where(x => x.Code == MdmConstants.TrnPermissionExtendedCode).Count() == 1);
                    AssertTrue(features.Where(x => x.Code == $"{typ}{per1Web}").Count() == 1);
                    AssertTrue(features.Where(x => x.Code == $"{typ}{per2Mob}").Count() == 1);
                    AssertTrue(features.Where(x => x.Code == $"{typ}{per3WebWithLmo}").Count() == 1);

                    qb.Append($"delete from ocf where idn = '{idn}' and koc = '{koc}';");
                    qb.Execute();

                    qb.Append($"insert into ocf(idn, koc, ffu, fab) values('{idn}', '{koc}', '{typ}{per1Web}', 'A');");
                    qb.Append($"insert into ocf(idn, koc, ffu, fab) values('{idn}', '{koc}', '{typ}{per2Mob}', 'N');");
                    qb.Append($"insert into ocf(idn, koc, ffu, fab) values('{idn}', '{koc}', '{typ}{per3WebWithLmo}', 'A');");
                    qb.Execute();

                    features = svcSwProfiles.SearchForCompanyAllowedFeatures(new SwFeatureV1Filters() { CompanyId = companyIdFilter }, new TrnSearchSettingsV1());
                    AssertTrue(features.Count() == 3);
                    AssertTrue(features.Where(x => x.Code == $"{typ}{per1Web}").Count() == 1);
                    AssertTrue(features.Where(x => x.Code == $"{typ}{per2Mob}").Count() == 1);
                    AssertTrue(features.Where(x => x.Code == $"{typ}{per3WebWithLmo}").Count() == 1);

                    CFGNEGDB.Delete(cfgPer3Lmo, uow);
                    features = svcSwProfiles.SearchForCompanyAllowedFeatures(new SwFeatureV1Filters() { CompanyId = companyIdFilter }, new TrnSearchSettingsV1());
                    AssertTrue(features.Count() == 2);
                    AssertTrue(features.Where(x => x.Code == $"{typ}{per1Web}").Count() == 1);
                    AssertTrue(features.Where(x => x.Code == $"{typ}{per2Mob}").Count() == 1);


                    features = svcSwProfiles.Load(swProfileId, false).SwFeatures;
                    AssertTrue(features.Count() == 1);
                    AssertTrue(features.Where(x => x.Code == $"{typ}{per1Web}").Count() == 1);

                    qb.Append($"update ocf set fab='A' where idn = '{idn}' and koc = '{koc}' and ffu = '{typ}{per2Mob}';");
                    qb.Execute();

                    features = svcSwProfiles.Load(swProfileId, false).SwFeatures;
                    AssertTrue(features.Count() == 2);
                    AssertTrue(features.Where(x => x.Code == $"{typ}{per1Web}").Count() == 1);
                    AssertTrue(features.Where(x => x.Code == $"{typ}{per2Mob}").Count() == 1);

                    CFGNEGDB.Create(cfgPer3Lmo, uow);

                    features = svcSwProfiles.Load(swProfileId, false).SwFeatures;
                    AssertTrue(features.Count() == 3);
                    AssertTrue(features.Where(x => x.Code == $"{typ}{per1Web}").Count() == 1);
                    AssertTrue(features.Where(x => x.Code == $"{typ}{per2Mob}").Count() == 1);
                    AssertTrue(features.Where(x => x.Code == $"{typ}{per3WebWithLmo}").Count() == 1);

                    features = svcSwProfiles.SearchForCompanyAllowedFeatures(new SwFeatureV1Filters() { CompanyId = companyIdFilter, Application = new TrnEnumArrayFilter<TrnApplicationKind>(TrnApplicationKind.Mobile) }, new TrnSearchSettingsV1());
                    AssertTrue(features.Count() == 1);
                    AssertTrue(features.Where(x => x.Code == $"{typ}{per2Mob}").Count() == 1);

                    features = svcSwProfiles.SearchForCompanyAllowedFeatures(new SwFeatureV1Filters() { CompanyId = companyIdFilter, Description = new TrnStringFilter("DES") { Mode = TrnFilterMode.Like } }, new TrnSearchSettingsV1());
                    AssertTrue(features.Count() == 3);

                    features = svcSwProfiles.SearchForCompanyAllowedFeatures(new SwFeatureV1Filters() { CompanyId = companyIdFilter, Application = new TrnEnumArrayFilter<TrnApplicationKind>(TrnApplicationKind.Web), Description = new TrnStringFilter("DES1") { Mode = TrnFilterMode.Like }, Kind = new TrnEnumArrayFilter<TrnSwFeatureKind>(TrnSwFeatureKind.Editing) }, new TrnSearchSettingsV1());
                    AssertTrue(features.Count() == 1);
                    AssertTrue(features.Where(x => x.Code == $"{typ}{per1Web}").Count() == 1);

                    features = svcSwProfiles.SearchForCompanyAllowedFeatures(new SwFeatureV1Filters() { }, new TrnSearchSettingsV1());
                    AssertTrue(features.Count() == 2);
                    AssertTrue(features.Where(x => x.Code == $"{typ}{per1Web}").Count() == 1);
                    AssertTrue(features.Where(x => x.Code == $"{typ}{per2Mob}").Count() == 1);

                    inTransaction.Cancel = true;
                });
            }
        }

    }
}