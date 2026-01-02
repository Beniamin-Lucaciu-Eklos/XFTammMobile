using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.CAL;
using Terranova.EIP.Plugin.MDM.DAL.ORM.CFGNEG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.DOC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGCTLP;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGMOH;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGNNT;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGNOPE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGNPREF;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGXMNUP;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LNG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_CAM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_CMD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_FRMW;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_IUTD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MOBACT;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MOBLOG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLGFRMW;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLGMSE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROCD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROCDADD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_SCMD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_WFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xDEDx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx.M_UEVET;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx.M_UEVETH;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPOx.M_ULPOT;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPOx.M_ULPOTH;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPQx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx.M_UREAT;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx.M_UREATH;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MELEX;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMS;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MTM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.OCF;
using Terranova.EIP.Plugin.MDM.DAL.ORM.OPC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.OPE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.PIM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTPAR;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTSTA;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTV;
using Terranova.EIP.Plugin.MDM.DAL.ORM.XMAINPROP;
using Terranova.EIP.Plugin.MDM.DAL.ORM.XMDL;
using Terranova.EIP.Plugin.MDM.DAL.ORM.XMNU;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.QuarterHourLoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointData;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.Devices;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;
using Terranova.WebApi;
using Terranova.WebApi.IO;

namespace Terranova.EIP.Plugin.MDM.Tests
{
    public static partial class SampleStorage
    {
        public static class SampleORM
        {
            public const string SampleIDN = "ZZZZ";
            public const string TestIDN = "0010";

            public const string SampleIDNForFunctionalTests = "1990";

            public const string SampleIDH = "YY";
            public const string SampleKLGN = "999";
            public const string SampleKOP = "999";
            public const string SampleKOC = "99";
            public const string SampleKAUTH = "XXXXXXXXXXXXXXXXXXXX";
            public const string SampleDNE1 = "Company ZZZZ";
            public const string SampleDOP = "Operator XXX";

            public const string SampleKSE = "000123";
            public const string SampleKUT = "000123";
            public const string SampleKCLIE = "0001";
            public const string SampleKUF = "000123";
            public const string SampleKMU = "000123";
            public const string SampleKMS = "000123";
            public const string SampleKDO = "000123";
            public const string SampleKMN = "001";
            public const string SampleKUU = "04263D";
            public const string SampleKMC = "000468";
            public const string SampleKIA = "0001";
            public const string SampleKPP = "001";
            public const string SampleKUC = "000001";
            public const string SampleKUV = "000001";
            public const string SampleUPS = "TAMM 3.0";
            public const string SampleKey3Digit = "KEY";
            public const string SampleKey2Digit = "KY";
            public const string Sample2Key2Digit = "KZ";
            public const string SampleValue3Digit = "VAL";
            public const string SampleValue5Digit = "VALUE";
            public const string SampleKey6Numbers = "000001";
            public const string SampleCTLPTYP = "W";
            public const string SampleCODUTE = "0123456789101112";
            public const string SampleCODMSE = "59030479";
            public const string SampleMAM = "PIETRO FIORENTINI";
            public const string SampleMOM = "RSE 169 Multi-Punto";
            public const string SampleIDTLT = "IDTLT000001";
            public const string SampleKCOM = "006160";
            public const string SampleKST = "001648";
            public const string SampleKCAM = "001648";
            public const string SampleKWFO = "001648";
            public const string SampleMOBDEVICEID = "335c2008deacfb441fb3d3920d62a2a81563132c2c28dbd27177bbf3a3b7289c";
            public const string SampleMOBACTID = "a5b66cce5d9897ce1d363dd608304ed6";
            public const string SampleMOBDES = "{\"brand\":\"samsung\",\"model\":\"SM - N960F\",\"osVersion\":\"9\",\"serialNumber\":\"4a78ab56c920f494\",\"imei\":\"356630094362708\",\"description\":\"SM - N960F\"}";
            public const string SampleMOBAPPV = "1.1.1.1";
            public const string SampleTID = "59030479";
            public const string SampleMarker = "210912095950000";
            public const string SampleUrlWsSecurityKeysInternalFake = "http://172.31.60.54/QueryMeterKeyService/QueryMeterKeyPortTypeService.svc";

            public const string SampleNTA = "Never Sample Entities";

            public static OPC CreateSampleOPC(IMdmUnitOfWork uow)
            {
                var opc = BuildSampleOPCEx();
                opc = CreateOPC(opc, uow);
                return opc;
            }

            public static OPCEx CreateOPC(OPCEx opc, IMdmUnitOfWork uow)
            {
                opc = OPCDB.Create(opc, uow);
                return opc;
            }

            public static LGNKEY GetContextUserLGNKEY(IMdmContext context)
            {
                LGNKEY keyLgn = TrnModelKey.FromId<LGNKEY>(context.User.Id, context.Encryptor);
                return keyLgn;
            }

            public static LGN BuildSampleLGN(IMdmContext context)
            {
                return new LGN()
                {
                    IDH = SampleIDH,
                    KAUTH = SampleKAUTH,
                    KLGN = SampleKLGN,
                    NOM = "XXXX",
                    COG = "XXXX",
                    EML = SampleDto.SampleUserEmail,
                    USN = SampleDto.SampleUserName,
                    FST = TrnUserStatus.Enabled,
                    LNG = SampleDto.SampleUserLanguage,
                    DTLA = DateTime.Now,
                };
            }

            public static LGN CreateSampleLGN(IMdmUnitOfWork uow)
            {
                LGN sampleLGN = LGNDB.Create(BuildSampleLGN(uow.Context), uow);
                return sampleLGN;
            }

            public static LGNNT CreateSampleLGNNT(IMdmUnitOfWork uow)
            {
                LGNNT sampleLGNNT = LGNNTDB.Create(BuildSampleLGNNT(uow.Context), uow);
                return sampleLGNNT;
            }

            public static XMDL BuildSampleModule(string idn, string param, IMdmUnitOfWork uow)
            {
                return new XMDL()
                {
                    APPN = TrnApplicationKind.Web,
                    CMDL = param,
                    NMDL = param,
                    DMDL = param,
                    LNG = uow.Context.User.LanguageTag.ToTrnLanguageOrDefault()
                };
            }

            public static XMDL CreateSampleModule(XMDL xmdl, IMdmUnitOfWork uow)
            {
                XMDL sampleXMDL = XMDLDB.Create(xmdl, uow);
                return sampleXMDL;
            }

            public static CFGNEG CreateSampleCFGNEG(string idn, string param, string valparam, IMdmUnitOfWork uow)
            {
                CFGNEG sampleCFGNEG = CFGNEGDB.Create(BuildSampleCFGNEG(idn, param, valparam), uow);
                return sampleCFGNEG;
            }

            public static CFGNEG BuildSampleCFGNEG(string idn, string param, string valparam)
            {
                return new CFGNEG()
                {
                    IDN = idn.IfNullOrWhiteSpace(() => SampleIDN),
                    PARAM = param,
                    VALPARAM = valparam
                };
            }

            public static Tuple<MMU, UTE, MSE> CreateSampleUTEMMUMSE(MdmServiceKind serviceKind, IMdmUnitOfWork uow, string codmse = SampleORM.SampleCODMSE, string codute = SampleORM.SampleCODUTE)
            {
                UTE sampleUTE = CreateSampleUTE(serviceKind, codute, uow);
                MSE sampleMSE = CreateSampleMSE(serviceKind, codmse, uow);

                MMU sampleMMU = CreateSampleMMU(sampleUTE, sampleMSE, uow);
                return new Tuple<MMU, UTE, MSE>(sampleMMU, sampleUTE, sampleMSE);
            }

            public static MMU CreateSampleMMU(UTE ute, MSE mse, IMdmUnitOfWork uow)
            {
                MMU sampleMMU = BuildSampleMMU(ute, mse, uow.Context);
                return CreateSampleMMU(uow, sampleMMU);
            }

            public static MMU CreateSampleMMU(IMdmUnitOfWork uow, MMU mmu)
            {
                MMU createdMmu = MMUDB.Create(mmu, uow);
                return createdMmu;
            }

            public static UTE CreateSampleUTE(MdmServiceKind serviceKind, string codute, IMdmUnitOfWork uow)
            {
                UTE sampleUTE = UTEDB.Create(BuildSampleUTE(serviceKind, uow.Context, SampleORM.SampleIDN, codute), uow);
                return sampleUTE;
            }

            public static UTE CreateSampleUTE(IMdmUnitOfWork uow, UTE ute)
            {
                UTE createdUte = UTEDB.Create(ute, uow);
                return createdUte;
            }

            public static MSE CreateSampleMSE(MdmServiceKind serviceKind, string codmse, IMdmUnitOfWork uow)
            {
                MSE sampleMSE = MSEDB.Create(BuildSampleMSE(serviceKind, uow.Context, SampleORM.SampleIDN, codmse), uow);
                return sampleMSE;
            }

            public static LGCTLP BuildSampleLGCTLP(IMdmContext context)
            {
                return new LGCTLP()
                {
                    IDH = SampleIDH,
                    KLGN = SampleKLGN,
                    IDCTL = "GridCompanies",
                    IDEL = "DummyElement",
                    TYPP = "L",
                    VALP = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(),
                };
            }

            public static OPE BuildSampleOPE()
            {
                return new OPE()
                {
                    IDN = SampleIDN,
                    DOP = "Sample OPE",
                    FST = TrnUserStatus.FirstAccess.GetDbValue(),
                    KOCW = "P1",
                    LKS = "G$H"
                };
            }

            public static OPE BuildSampleOPE(string idn = SampleIDN, string dop = SampleDOP, string kocw = "P1", string lks = "G$H$E")
            {
                return new OPE()
                {
                    IDN = idn,
                    DOP = dop,
                    FST = TrnUserStatus.Enabled.GetDbValue(),
                    KOCW = kocw,
                    LKS = lks
                };
            }

            public static OPE CreateSampleOperator(OPE ope, ITrnUnitOfWork uow)
            {
                OPE createdItem = OPEDB.Create(ope, uow);
                return createdItem;
            }

            public static OPE CreateSampleOperator(string idn, ITrnUnitOfWork uow)
            {
                OPE ope = new OPE()
                {
                    IDN = idn,
                    KOP = "XXX",
                    DOP = uow.Context.User.Name ?? uow.Context.User.OperatorCode,
                    USN = uow.Context.User.OperatorCode,
                    FST = TrnUserStatus.Enabled.GetDbValue(),
                    LKS = "G$H",
                    KOC = "##",
                    KOCW = "##",
                };

                OPE createdItem = CreateSampleOperator(ope, uow);
                return createdItem;
            }

            public static OPEEx BuildSampleOPEEx()
            {
                return new OPEEx()
                {
                    APPN = TrnApplicationKind.Web,
                    USN = SampleDto.SampleUserName,
                    KOP = SampleKOP,
                    IDN = SampleIDN
                };
            }

            public static LGNNT BuildSampleLGNNT(IMdmContext context)
            {
                var keyLgn = GetContextUserLGNKEY(context);

                return new LGNNT()
                {
                    IDH = keyLgn.IDH,
                    KLGN = keyLgn.KLGN,
                    DTNT = SampleDateTime,
                    PLG = PluginSettings.TAMMPluginCode,
                    FRDNT = false,
                    TYPNT = TrnNotificationArea.Credentials,
                    DETNT = TrnNotificationDetail.OperationCompletedWithSuccess,
                    MSGNT = $"My Dummy Global Message KLGN={SampleKLGN}",
                    DTC = null
                };
            }

            public static OPCEx BuildSampleOPCEx()
            {
                return new OPCEx()
                {
                    IDN = SampleIDN,
                    KOC = SampleKOC,
                    APPN = TrnApplicationKind.Web,
                    DOC = new Guid().ToString().Substring(1, 15),
                    DOCEX = new Guid().ToString().Substring(1, 15),
                    TYPP = MdmSwProfileKind.Administrator,
                    DNE1 = "Company ZZZZ"
                };
            }

            public static UTE BuildSampleUTE(MdmServiceKind serviceKind, ITrnContext context, string idn = SampleORM.SampleIDN, string codute = SampleORM.SampleCODUTE, string kpp = SampleKey3Digit)
            {
                DateTime dNow = DateTime.Now;
                return new UTE()
                {
                    IDN = idn,
                    KUT = SampleKUT,
                    KS = serviceKind,
                    CODUTE = codute,
                    KPP = kpp,
                    DTON = DateTime.MinValue,
                    UPS = SampleUPS,
                    UPD = new DateTime(dNow.Year, dNow.Month, dNow.Day, dNow.Hour, dNow.Minute, 0),
                };
            }

            public static UTSTA BuildSampleUTSTA(IMdmContext context)
            {
                DateTime dNow = DateTime.Now;
                return new UTSTA()
                {
                    IDN = SampleIDN,
                    KUT = SampleKUT,
                    FSO = SampleDto.SampleUserPointStatus,
                    DTIN = DateTime.MinValue,
                    DTEN = DateTime.MaxValue,
                    TYP = "M",
                    UPS = SampleUPS,
                    UPD = new DateTime(dNow.Year, dNow.Month, dNow.Day, dNow.Hour, dNow.Minute, 0),
                };
            }

            public static UTPAR BuildSampleUTPAR(IMdmContext context)
            {
                DateTime dNow = DateTime.Now;
                return new UTPAR()
                {
                    IDN = SampleIDN,
                    KUT = SampleKUT,
                    DTIN = DateTime.MinValue,
                    DTEN = DateTime.MaxValue,
                    UPS = SampleUPS,
                    UPD = new DateTime(dNow.Year, dNow.Month, dNow.Day, dNow.Hour, dNow.Minute, 0),
                    PAR = "XXX",
                    VAS = "X",
                };
            }

            public static UFI BuildSampleUFI(IMdmContext context)
            {
                return new UFI()
                {
                    IDN = SampleIDN,
                    KUF = SampleKUF,
                    CODUFI = SampleValue5Digit,
                    FTU = MdmCustomerKind.PrivateCitizen,
                    NOM = SampleDto.SampleFirstName,
                    COG = SampleDto.SampleLastName,
                    CF = SampleCODUTE,
                    RAG = SampleDto.SampleBusinessName,
                    EML = SampleDto.SampleUserEmail,
                    FST = MdmCustomerStatus.Active
                };
            }

            public static UTU BuildSampleUTU(IMdmContext context)
            {
                DateTime dNow = DateTime.Now;
                return new UTU()
                {
                    IDN = SampleIDN,
                    KUU = SampleKUU,
                    DTIN = DateTime.MinValue,
                    DTEN = DateTime.MaxValue,
                    UPS = SampleUPS,
                    UPD = new DateTime(dNow.Year, dNow.Month, dNow.Day, dNow.Hour, dNow.Minute, 0),
                };
            }

            public static UTC BuildSampleUTC(IMdmContext context)
            {
                DateTime dNow = DateTime.Now;

                return new UTC()
                {
                    IDN = SampleIDN,
                    KUC = SampleKUC,
                    KUT = SampleKUT,
                    KCLIE = SampleKCLIE,
                    AMIN = new DateTime(dNow.Year, dNow.Month, 1).AddYears(-1),
                    AMEN = DateTime.MaxValue,
                    DCON = new DateTime(dNow.Year, dNow.Month, dNow.Day).AddYears(-1),
                    DCOF = DateTime.MaxValue,
                    CIN = "A",
                    UPC = SampleUPS,
                    DTC = new DateTime(dNow.Year, dNow.Month, dNow.Day, dNow.Hour, dNow.Minute, 0),
                };
            }

            public static UTV BuildSampleUTV(IMdmContext context)
            {
                DateTime dNow = DateTime.Now;

                return new UTV()
                {
                    IDN = SampleIDN,
                    KUV = SampleKUV,
                    KUT = SampleKUT,
                    KUC = SampleKUC,
                    AMIN = new DateTime(dNow.Year, dNow.Month, 1).AddYears(-1),
                    AMEN = DateTime.MaxValue,
                    DVON = new DateTime(dNow.Year, dNow.Month, dNow.Day).AddYears(-1),
                    DVOF = DateTime.MaxValue,
                    UPV = SampleUPS,
                    DTV = new DateTime(dNow.Year, dNow.Month, dNow.Day, dNow.Hour, dNow.Minute, 0),
                };
            }

            public static MSE CreateSampleMSE(IMdmUnitOfWork uow, MdmServiceKind service = MdmServiceKind.Gas, string idn = SampleIDN)
            {
                MSE sampleMSE = MSEDB.Create(BuildSampleMSE(service, uow.Context, idn: idn), uow);
                return sampleMSE;
            }

            public static MSE CreateSampleMSE(IMdmUnitOfWork uow, MSE sampleMSE)
            {
                MSE createdSampleMSE = MSEDB.Create(sampleMSE, uow);
                return createdSampleMSE;
            }

            public static MSE BuildSampleMSE(MdmServiceKind serviceKind, IMdmContext context, string idn = SampleIDN, string codmse = SampleCODMSE, string idtlt = SampleCODMSE, string kse = SampleKSE)
            {
                DateTime dNow = DateTime.Now;

                return new MSE()
                {
                    IDN = idn,
                    KSE = kse,
                    KS = serviceKind,
                    CODMSE = codmse,
                    IDTLT = idtlt,
                    FMS = MdmDeviceStatusKind.Installed,
                    UPS = SampleUPS,
                    UPD = new DateTime(dNow.Year, dNow.Month, dNow.Day, dNow.Hour, dNow.Minute, 0),
                };
            }

            public static MMU BuildSampleMMU(IMdmContext context, string idn = SampleIDN, string kmu = SampleKMU, string kse = SampleKSE, string kut = SampleKUT, string codmse = SampleCODMSE, string ups = SampleUPS)
            {
                DateTime dNow = DateTime.Now;
                return new MMU()
                {
                    IDN = idn,
                    KMU = kmu,
                    KSE = kse,
                    KUT = kut,
                    CODMSE = codmse,
                    DMON = new DateTime(dNow.Year, dNow.Month, dNow.Day).AddDays(-10),
                    DMOF = new DateTime(dNow.Year, dNow.Month, dNow.Day).AddDays(10),
                    UPS = ups,
                    UPD = new DateTime(dNow.Year, dNow.Month, dNow.Day, dNow.Hour, dNow.Minute, 0),
                };
            }

            public static MMU BuildSampleMMU(UTE ute, MSE mse, IMdmContext context)
            {
                DateTime dNow = DateTime.Now;
                return new MMU()
                {
                    IDN = ute.IDN,
                    KSE = mse.KSE,
                    KUT = ute.KUT,
                    CODMSE = mse.CODMSE,
                    DMON = DateTime.Now,
                    DMOF = DateTime.MaxValue,
                    UPS = SampleUPS,
                    UPD = DateTime.Now,
                    KTM = "01",
                    DTL = DateTime.Now
                };
            }

            public static MMS BuildSampleMMS(UTE ute, MSE mse, MMU mmu, IMdmContext context)
            {
                DateTime dNow = DateTime.Now;
                return new MMS()
                {
                    IDN = ute.IDN,
                    KMS = SampleKMS,
                    KUT = ute.KUT,
                    CODMM = "test001",
                    FSL = "A",
                    KMU = mmu.KMU,
                    DTIN = DateTime.Now,
                    DTEN = DateTime.MaxValue,
                    DMON = DateTime.Now,
                    DMOF = DateTime.MaxValue,
                    UPS = SampleUPS,
                    UPD = DateTime.Now,
                };
            }

            public static MTM BuildSampleMTM(UTE ute, IMdmContext context)
            {
                DateTime dNow = DateTime.Now;
                return new MTM()
                {
                    IDN = ute.IDN,
                    KTM = "01",
                    CODMTM = "Test01",
                    KS = ute.KS,
                    DTM = "XXXXXXXXXX",
                    TTM = "X",
                    KTE = "01"
                };
            }

            public static SINFO CreateSampleSINFO(IMdmUnitOfWork uow, SINFO sampleSINFO)
            {
                SINFO createdSinfo = SINFODB.Create(sampleSINFO, uow);
                return createdSinfo;
            }

            public static MMC BuildSampleMMC(IMdmContext context)
            {
                DateTime dNow = DateTime.Now;
                return new MMC()
                {
                    IDN = SampleIDN,
                    KMC = SampleKMC,
                    KSE = SampleKSE,
                    KUT = SampleKUT,
                    KMU = SampleKMU,
                    CODMMC = "Sim",
                    TYC = MdmConnectedEquipmentKind.Sim,
                    DCON = new DateTime(dNow.Year, dNow.Month, dNow.Day, dNow.Hour, dNow.Minute, 0),
                    DCOF = DateTime.MaxValue,
                    UPS = SampleUPS,
                    UPD = new DateTime(dNow.Year, dNow.Month, dNow.Day, dNow.Hour, dNow.Minute, 0),
                };
            }

            public static LGNOPE BuildSampleLGNOPE()
            {
                return new LGNOPE()
                {
                    IDH = SampleIDH,
                    KLGN = SampleKLGN,
                    IDN = SampleIDN,
                    KOP = SampleKOP
                };
            }

            public static LGNPREF BuildSampleLGNPREF(IMdmContext context)
            {
                var keyLgn = GetContextUserLGNKEY(context);

                return new LGNPREF()
                {
                    IDH = keyLgn.IDH,
                    KLGN = keyLgn.KLGN,
                    TPREF = "Sample_DEFAULT",
                    VPREF = "VALUE_FOR_Sample_DEFAULT"
                };
            }

            public static LGXMNUP BuildSampleLGXMNUP()
            {
                return new LGXMNUP()
                {
                    IDH = SampleIDH,
                    KLGN = SampleKLGN,
                    KMN = SampleKMN,
                    APPN = TrnApplicationKind.Web
                };
            }

            public static SINFO BuildSampleSINFO(string idn = SampleIDN, string dne1 = SampleDNE1, string idnex = SampleIDN)
            {
                return new SINFO()
                {
                    IDN = idn,
                    DNE1 = dne1,
                    IDNEX = idnex,
                    TMZ = TrnTimeZone.CentralEuropeStandardTime,
                    DISCO = "0025"
                };
            }

            public static SINFOH BuildSampleSINFOH()
            {
                return new SINFOH()
                {
                    IDN = SampleIDN,
                    IDH = SampleIDH
                };
            }

            public static PIM BuildSamplePIM()
            {
                return new PIM()
                {
                    IDN = SampleIDN,
                    KIA = SampleKIA,
                    KPP = SampleKPP,
                    AMIN = SampleDateTime,
                };
            }

            public static List<OCF> BuildSampleOCF()
            {
                List<OCF> sampleItems = new List<OCF>();

                sampleItems.Add(new OCF()
                {
                    IDN = SampleIDN,
                    KOC = SampleKOC,
                    FAB = MdmSwFeatureActivationStatus.NotActivated,
                    FFU = "DES1"
                });

                return sampleItems;
            }

            public static M_ICOMD BuildSampleM_ICOMD()
            {
                var now = DateTime.Now;

                return new M_ICOMD()
                {
                    IDN = SampleIDN,
                    KSE = SampleKSE,
                    SRC = SampleIDTLT,
                    DTC = now,
                    DTE = now,
                    FST = MdmDeviceCommunicationResult.Failed,
                    GRA = MdmDeviceCommunicationFailReason.HostDisconnected,
                    MOD = MdmDeviceCommunicationMode.Async,
                    BMK = HesStrategyStepKind.Clock,
                    PRX = 1,
                    PTX = 3,
                    BRX = 4,
                    BTX = 7,
                    DUR = 20,
                    DTIM = now
                };
            }

            public static M_IREA BuildSampleM_IREA(string kse)
            {
                DateTime dNow = DateTime.Now;
                MdmReadingValidity fval = MdmReadingValidity.Ok;
                MdmExternalDataSource src = MdmExternalDataSource.Hes;
                MdmReadingType tle = MdmReadingType.Daily;
                MdmReadingMeasureType typl = MdmReadingMeasureType.Tot_Volume_Corrected;
                MdmReadingOrigin tsrc = MdmReadingOrigin.Spontaneous;

                return new M_IREA()
                {
                    IDN = SampleIDN,
                    KSE = kse,
                    FVAL = fval,
                    FVALD = string.Empty,
                    RSRC = src,
                    TLE = tle,
                    TYPL = typl,
                    TSRC = tsrc,
                    VR1 = 100.1,
                    VR2 = 100.2,
                    VR3 = 100.3,
                    VR4 = 100.4,
                    VR5 = 100.5,
                    VR6 = 100.6
                };
            }
            public static M_IDED BuildSampleM_IDED()
            {
                return new M_IDED()
                {
                    IDN = SampleIDN,
                    KSE = SampleKSE,
                    CODE = "TEST",
                    DTA = DateTime.Now,
                    DTU = DateTime.Now,
                    DTE = DateTime.Now,
                    DTC = DateTime.Now,
                    RSRC = MdmExternalDataSource.Hes,
                    TSRC = MdmDataSourceKind.Read,
                    CAT = MdmDeviceDataCategory.DeviceInfo,
                    VAL = "TEST",
                };
            }

            public static M_IDEDP BuildSampleM_IDEDP(DateTime baseDate, string idn = SampleIDN, string value = "TEST DATA", string kse = SampleKSE, MdmInternalDeviceDataStatus status = MdmInternalDeviceDataStatus.New, MdmDeviceDataStorageKind kind = MdmDeviceDataStorageKind.History, string code = "AUTOCONN")
            {
                return new M_IDEDP()
                {
                    FST = status,
                    IDN = idn,
                    KSE = kse,
                    CODE = code,
                    DTA = baseDate.AddMinutes(-20),
                    DTE = baseDate.AddMinutes(-5),
                    TSTORE = kind,
                    DTC = baseDate.AddMinutes(-10),
                    RSRC = MdmExternalDataSource.Hes,
                    TSRC = MdmDataSourceKind.Read,
                    CAT = MdmDeviceDataCategory.DeviceInfo,
                    VAL = value,
                    UOM = "",
                    PTAG = null,
                    UCD = baseDate.AddMinutes(-4)
                };
            }

            public static M_IDEDPH BuildSampleM_IDEDPH(long idIDEDP, DateTime baseDate, string idn = SampleIDN, string value = "TEST DATA", string kse = SampleKSE, MdmDeviceDataStorageKind kind = MdmDeviceDataStorageKind.History, string code = "AUTOCONN")
            {
                return new M_IDEDPH()
                {
                    ID = idIDEDP,
                    DTP = DateTime.Now,
                    FSTO = MdmInternalDeviceDataStatus.New,
                    FSTN = MdmInternalDeviceDataStatus.FinalStatus,
                    IDN = idn,
                    KSE = kse,
                    CODE = code,
                    DTA = baseDate.AddMinutes(-20),
                    DTE = baseDate.AddMinutes(-5),
                    TSTORE = kind,
                    DTC = baseDate.AddMinutes(-10),
                    RSRC = MdmExternalDataSource.Hes,
                    TSRC = MdmDataSourceKind.Read,
                    CAT = MdmDeviceDataCategory.DeviceInfo,
                    VAL = value,
                    UOM = "",
                };
            }

            public static M_IDEDP Create(M_IDEDP item, ITrnUnitOfWork uow)
            {
                ITrnQueryBuilder qb = null;
                try
                {
                    qb = uow.CreateQueryBuilder();

                    qb.Append("insert into M_IDEDP (FST, IDN, KSE, CODE, DTA, DTE, TSTORE, DTC, RSRC, TSRC, CAT, VAL, UOM, PTAG, UCD) values (@FST, @IDN, @KSE, @CODE, @DTA, @DTE, @TSTORE, @DTC, @RSRC, @TSRC, @CAT, @VAL, @UOM, @PTAG, @UCD);");
                    qb.AddParams(item);
                    qb.Execute();

                    qb.Append("select top(1) * from M_IDEDP order by ID desc;");
                    var items = qb.Search<M_IDEDP>();

                    return items.ElementAtOrDefault(0, () => null);
                }
                catch (Exception ex)
                {
                    uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb, item);
                    throw;
                }
            }

            public static M_IDEDPH Create(M_IDEDPH item, ITrnUnitOfWork uow)
            {
                ITrnQueryBuilder qb = null;
                try
                {
                    qb = uow.CreateQueryBuilder();

                    qb.Append("insert into M_IDEDPH (ID, DTP, FSTO, FSTN, IDN, KSE, CODE, DTA, DTE, TSTORE, DTC, RSRC, TSRC, CAT, VAL, UOM) values (@ID, @DTP, @FSTO, @FSTN, @IDN, @KSE, @CODE, @DTA, @DTE, @TSTORE, @DTC, @RSRC, @TSRC, @CAT, @VAL, @UOM)");
                    qb.AddParams(item);
                    qb.Execute();

                    return item;
                }
                catch (Exception ex)
                {
                    uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb, item);
                    throw;
                }
            }

            public static M_IDEDC BuildSampleM_IDEDC()
            {
                return new M_IDEDC()
                {
                    IDN = SampleIDN,
                    KSE = SampleKSE,
                    CODE = "TEST",
                    DTA = DateTime.Now,
                    DTE = DateTime.Now,
                    DTC = DateTime.Now,
                    RSRC = MdmExternalDataSource.Hes,
                    TSRC = MdmDataSourceKind.Read,
                    CAT = MdmDeviceDataCategory.DeviceInfo,
                    VAL = "TEST",
                };
            }

            public static M_EDED_SearchForChanges BuildSampleM_EDED_SearchForChanges()
            {
                return new M_EDED_SearchForChanges()
                {
                    CODE = "TEST",
                    DTA = DateTime.Now,
                    DTE = DateTime.Now,
                    DTC = DateTime.Now,
                    RSRC = MdmExternalDataSource.Hes,
                    TSRC = MdmDataSourceKind.Read,
                    CAT = MdmDeviceDataCategory.DeviceInfo,
                    VAL = "TEST",
                };
            }

            public static M_IDED_ForChangesUpdate BuildSampleM_IDED_ForChangesUpdate()
            {
                return new M_IDED_ForChangesUpdate()
                {
                    IDN = SampleIDN,
                    KSE = SampleKSE,
                    CODE = "TEST",
                    DTA = DateTime.Now,
                    DTE = DateTime.Now,
                    DTU = DateTime.Now,
                    VAL = "TEST",
                };
            }

            public static MELEX BuildSampleMELEX()
            {
                DateTime dNow = DateTime.Now;
                return new MELEX()
                {
                    IDN = SampleIDN,
                    KS = MdmServiceKind.Gas,
                    CODUTE = "05250000078879",
                    CODMIS = "",
                    DLE = dNow,
                    HLE = "0600",
                    FTY = "E",
                    FSP = "X",
                    FVA = "X",
                    FSE = "X",
                    FLE = "E",
                    L33 = 10,
                    UPS = SampleUPS,
                    UPD = dNow,
                    UID = dNow,
                    TOL = MdmConstants.Tol,
                };
            }

            public static LGMOH BuildSampleLGMOH(IMdmContext context, string idh = null, string klgn = null, string idn = null, DateTime? dtc = null)
            {
                return new LGMOH()
                {
                    IDH = idh.IfNullOrEmpty(() => SampleIDH),
                    KLGN = klgn.IfNullOrEmpty(() => SampleKLGN),
                    IDN = idn.IfNullOrEmpty(() => SampleIDN),
                    DTC = dtc.HasValue ? dtc.Value : new DateTime(2099, 12, 31, 23, 59, 55),
                    PLG = PluginSettings.TAMMPluginCode,
                    MODT = MdmOperationDataType.CompanyProfiles,
                    LNG = TrnLanguage.EN,
                    ENV = MdmEnvironmentKind.SmartThings,
                    FMT = TrnWebApiFileKind.Pdf,
                    TRGT = TrnOperationTarget.ReportForDownload,
                    FSL = TrnOperationStatus.Waiting,
                    SETTINGS = "{ Name,CompanyProfileId,HoldingType,NCompanies }",
                    UPS = new Guid().ToString().Substring(1, 12),
                };
            }

            public static MSE BuildSampleMSE(string kse)
            {
                DateTime dNow = DateTime.Now;
                return new MSE()
                {
                    IDN = SampleIDN,
                    KSE = kse,
                    KS = MdmServiceKind.Gas,
                    CODMSE = "CODMSE",
                    IDTLT = SampleIDTLT,
                    FMS = MdmDeviceStatusKind.Available,
                    UPD = DateTime.Now
                };
            }

            public static XMAINPROP BuildSampleXMAINPROP()
            {
                return new XMAINPROP()
                {
                    PARAM = "VMDM",
                };
            }

            public static XMDL BuildSampleXMDL()
            {
                return new XMDL()
                {
                    APPN = TrnApplicationKind.Web,
                    CMDL = "RT1",
                    NMDL = "R-TEST1",
                    DMDL = "TAMM 3.0 - Test Module",
                };
            }

            public static XMDLEX BuildSampleXMDLEX()
            {
                return new XMDLEX()
                {
                    IDN = SampleIDN,
                    NMDL = "R-TEST1",
                    DMDL = "TAMM 3.0 - Test Module",
                    APPN = TrnApplicationKind.Desktop,
                    VALPARAM = true,
                    DNE1 = "IRETI Emilia"
                };
            }

            public static XMNUEx BuildSampleXMNUExt()
            {
                return new XMNUEx()
                {
                    APPN = TrnApplicationKind.Web,
                    KMN = "001",
                    DES = "Home",
                    URL = "/welcome",
                    LKSSM = "G$E$H",
                    FAB = MdmSwFeatureActivationStatus.Activated
                };
            }

            public static DOC BuildSampleDOC(IMdmContext context)
            {
                return new DOC()
                {
                    IDN = SampleIDN,
                    KDO = SampleKDO,
                    REF = DocReferenceKind.Customer,
                    KRE = SampleKUF,
                    FIL = SampleDto.SampleFileName,
                    TIT = SampleDto.SampleFileDescription,
                    TYP = TrnWebApiFileKind.Jpg,
                    FST = DocStatusKind.Active,
                    PUB = SampleDateTime,
                    DAT = SampleDto.BuildSampleImage().ToArray(),
                };
            }

            public static M_PROC BuildSampleM_PROC(M_PROC m_proc = null)
            {
                if (m_proc == null)
                    m_proc = new M_PROC();

                return new M_PROC()
                {
                    IDN = m_proc.IDN.IfNullOrWhiteSpace(() => SampleIDN),
                    KPROC = m_proc.KPROC,
                    KCAM = m_proc.KCAM,
                    REQID = m_proc.REQID ?? SampleGuid1.ToString(),
                    EXTREF = m_proc.EXTREF ?? "ARE027990-19",
                    EXTCODE = m_proc.EXTCODE ?? "PPP - Riprogrammazione",
                    EXMD = !m_proc.IDN.IsNullOrWhiteSpace() ? m_proc.EXMD : MdmWorkOrderExecutionMode.Remote,
                    SRC = m_proc.SRC ?? MdmErpCode.Tamm,
                    ACTC = !m_proc.IDN.IsNullOrWhiteSpace() ? m_proc.ACTC : MdmInternalWorkOrderCode.DeviceReprogramming,
                    CODUTE = m_proc.CODUTE ?? SampleCODUTE,
                    KUT = !m_proc.CODUTE.IsNullOrWhiteSpace() ? m_proc.KUT : SampleKUT,
                    CODMSE = m_proc.CODMSE ?? SampleCODMSE,
                    KSE = !m_proc.CODMSE.IsNullOrWhiteSpace() ? m_proc.KSE : SampleKSE,
                    KS = m_proc.KS == MdmServiceKind.Undefined ? MdmServiceKind.Electric : m_proc.KS,
                    DTS = m_proc.DTS ?? SampleDateTime,
                    DTE = !m_proc.IDN.IsNullOrWhiteSpace() ? m_proc.DTE : DateTime.Now.AddDays(3),
                    PRTY = !m_proc.IDN.IsNullOrWhiteSpace() ? m_proc.PRTY : 2,
                    FST = !m_proc.IDN.IsNullOrWhiteSpace() ? m_proc.FST : MdmWorkOrderStatus.New,
                    FSTP1 = !m_proc.IDN.IsNullOrWhiteSpace() ? m_proc.FSTP1 : MdmWorkOrderMacroPhaseStatus.New,
                    FSTP2 = !m_proc.IDN.IsNullOrWhiteSpace() ? m_proc.FSTP2 : MdmWorkOrderMacroPhaseStatus.Disabled,
                    FSTP3 = !m_proc.IDN.IsNullOrWhiteSpace() ? m_proc.FSTP3 : MdmWorkOrderMacroPhaseStatus.Disabled,
                    UCD = !m_proc.IDN.IsNullOrWhiteSpace() ? m_proc.UCD : SampleDateTime.AddMinutes(-30),
                    UPS = m_proc.UPS ?? SampleDto.SampleFirstName,
                    DAT = m_proc.DAT ?? "{ \"Id\": \"JustADummyContent\" }"
                };
            }

            public static M_PROC CreateSampleM_PROC(M_PROC m_proc, IMdmUnitOfWork uow)
            {
                M_PROC sampleMPROC = M_PROCDB.Create(BuildSampleM_PROC(m_proc), uow);
                return sampleMPROC;
            }

            public static M_WFO BuildSampleM_WFO(M_WFO m_wfo = null)
            {
                if (m_wfo == null)
                    m_wfo = new M_WFO();

                return new M_WFO()
                {
                    IDN = m_wfo.IDN.IfNullOrWhiteSpace(() => SampleIDN),
                    KWFO = m_wfo.KWFO.IfNullOrWhiteSpace(() => SampleKWFO),
                    EXTID = m_wfo.EXTID ?? "ARE027990-19",
                    EXTIDL = m_wfo.EXTIDL,
                    ACTC = !m_wfo.IDN.IsNullOrWhiteSpace() ? m_wfo.ACTC : MdmInternalWorkOrderCode.DeviceReprogramming,
                    CODUTE = m_wfo.CODUTE ?? SampleCODUTE,
                    CODMSE = m_wfo.CODMSE ?? SampleCODMSE,
                    KS = m_wfo.KS == MdmServiceKind.Undefined ? MdmServiceKind.Electric : m_wfo.KS,
                    KOPR = m_wfo.KOPR.IfNullOrWhiteSpace(() => SampleKOP),
                    KOPW = m_wfo.KOPW,
                    FST = !m_wfo.IDN.IsNullOrWhiteSpace() ? m_wfo.FST : MdmWorkForceOrderStatus.Draft,
                    FSTWD = m_wfo.FSTWD,
                    FSTW = m_wfo.FSTW,
                    FSTD = m_wfo.FSTWD,
                    FSTH = m_wfo.FSTH,
                    DTC = m_wfo.DTC,
                    DTA = m_wfo.DTA,
                    DTD = m_wfo.DTD,
                    DTEXW = m_wfo.DTEXW,
                    DTORW = m_wfo.DTORW,
                    DTRSH = m_wfo.DTRSH,
                    DTORH = m_wfo.DTORH,
                    DTF = m_wfo.DTF,
                    DAT = m_wfo.DAT ?? "{ \"Id\": \"JustADummyContent\" }",
                    UPD = !m_wfo.IDN.IsNullOrWhiteSpace() ? m_wfo.UPD : SampleDateTime.AddMinutes(-30),
                    UPS = m_wfo.UPS ?? SampleDto.SampleFirstName,
                };
            }

            public static M_WFO CreateSampleM_WFO(M_WFO m_wfo, IMdmUnitOfWork uow)
            {
                M_WFO sampleMWFO = M_WFODB.Create(BuildSampleM_WFO(m_wfo), uow);
                return sampleMWFO;
            }



            public static M_CMD CreateSampleM_CMD(M_CMD m_cmd, IMdmUnitOfWork uow)
            {
                M_CMD sampleMCMD = M_CMDDB.Create(BuildSampleM_CMD(m_cmd), uow);
                return sampleMCMD;
            }

            public static M_CMD BuildSampleM_CMD(M_CMD sampleM_Cmd = null)
            {
                if (sampleM_Cmd == null)
                    sampleM_Cmd = new M_CMD();

                if (sampleM_Cmd.IDN.IsNullOrWhiteSpace())
                    sampleM_Cmd.IDN = SampleIDN;

                if (sampleM_Cmd.KCMD.IsNullOrWhiteSpace())
                    sampleM_Cmd.KCMD = SampleKey6Numbers;

                if (sampleM_Cmd.DKEY.IsNullOrWhiteSpace())
                    sampleM_Cmd.DKEY = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.DeviceReprogramming);

                return sampleM_Cmd;
            }

            public static M_SCMD CreateSampleM_SCMD(M_SCMD m_scmd, IMdmUnitOfWork uow)
            {
                M_SCMD sampleM_SCMD = M_SCMDDB.Create(BuildSampleM_SCMD(m_scmd), uow);
                return sampleM_SCMD;
            }

            public static M_SCMD BuildSampleM_SCMD(M_SCMD sampleM_SCMD = null)
            {
                if (sampleM_SCMD == null)
                    sampleM_SCMD = new M_SCMD()
                    {
                        FST = MdmStandAloneCommandStatus.Created
                    };

                if (sampleM_SCMD.IDN.IsNullOrWhiteSpace())
                    sampleM_SCMD.IDN = SampleIDN;

                if (sampleM_SCMD.KSCMD.IsNullOrWhiteSpace())
                    sampleM_SCMD.KSCMD = SampleKey6Numbers;

                if (sampleM_SCMD.TID.IsNullOrEmpty())
                    sampleM_SCMD.TID = SampleCODMSE;

                if (sampleM_SCMD.DKEY.IsNullOrWhiteSpace())
                    sampleM_SCMD.DKEY = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.DeviceReprogramming);

                if (sampleM_SCMD.SRC.IsNullOrEmpty())
                    sampleM_SCMD.SRC = MdmErpCode.Tamm;

                if (sampleM_SCMD.REQID.IsNullOrEmpty())
                    sampleM_SCMD.REQID = "REQID";

                if (sampleM_SCMD.DAT.IsNullOrEmpty())
                    sampleM_SCMD.DAT = "DAT";

                if (sampleM_SCMD.UCS.IsNullOrEmpty())
                    sampleM_SCMD.UCS = "UCS";

                return sampleM_SCMD;
            }

            public static M_PROCD BuildSampleM_PROCD(M_PROCD sampleM_Procd = null)
            {
                if (sampleM_Procd == null)
                    sampleM_Procd = new M_PROCD();

                if (sampleM_Procd.IDN.IsNullOrWhiteSpace())
                    sampleM_Procd.IDN = SampleIDN;

                if (sampleM_Procd.KPROC.IsNullOrWhiteSpace())
                    sampleM_Procd.KPROC = SampleKey6Numbers;

                if (sampleM_Procd.DKEY.IsNullOrWhiteSpace())
                    sampleM_Procd.DKEY = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.DeviceReprogramming);

                return sampleM_Procd;
            }

            public static M_PROCD CreateSampleM_PROCD(M_PROCD m_procd, IMdmUnitOfWork uow)
            {
                M_PROCD sampleMPROCD = M_PROCDDB.Create(BuildSampleM_PROCD(m_procd), uow);
                return sampleMPROCD;
            }

            public static M_PROCDADD BuildSampleM_PROCDADD(M_PROCDADD sampleM_ProcdAdd = null)
            {
                if (sampleM_ProcdAdd == null)
                    sampleM_ProcdAdd = new M_PROCDADD()
                    {
                        DTR = DateTime.Now
                    };

                if (sampleM_ProcdAdd.IDN.IsNullOrWhiteSpace())
                    sampleM_ProcdAdd.IDN = SampleIDN;

                if (sampleM_ProcdAdd.KPROC.IsNullOrWhiteSpace())
                    sampleM_ProcdAdd.KPROC = SampleKey6Numbers;

                if (sampleM_ProcdAdd.DKEY.IsNullOrWhiteSpace())
                    sampleM_ProcdAdd.DKEY = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.Cancellation);

                return sampleM_ProcdAdd;
            }

            public static M_PROCDADD CreateSampleM_PROCDADD(M_PROCDADD m_procdadd, IMdmUnitOfWork uow)
            {
                M_PROCDADD sampleMPROCDADD = M_PROCDADDDB.Create(BuildSampleM_PROCDADD(m_procdadd), uow);
                return sampleMPROCDADD;
            }

            public static M_PLG BuildSampleM_PLG(MdmHesPluginKind kind, string url, string urlkws, IMdmContext context, string idn = SampleIDN, bool isPrimary = false, string hesProtocolCodes = null, string connectionFactory = null, MdmHesMasterfilesTriggerAlignmentMode triggerAlignment = MdmHesMasterfilesTriggerAlignmentMode.Process, string clientCertificateDnsIdentity = null, string serviceCertificateDnsIdentity = null, string primaryAddressFeatures = null, string queueServiceUserName = null, string queueServiceEncryptedPassword = null, MdmHesMeterKeyClientSecurityImplementationKind securityImplementationKind = MdmHesMeterKeyClientSecurityImplementationKind.None, InternalHesPluginV1TokenServiceInfo tokenServiceInfo = null, string endUserDeviceConfigurationUrl = null)
            {
                var customParameters = new InternalHesPluginV1CustomParameters
                {
                    SecurityImplementationKind = securityImplementationKind,
                    ConnectionFactory = connectionFactory,
                    TokenServiceInfo = tokenServiceInfo,
                    MasterfilesTriggerAlignmentMode = triggerAlignment,
                    ClientCertificateDnsIdentity = clientCertificateDnsIdentity,
                    ServiceCertificateDnsIdentity = serviceCertificateDnsIdentity,
                    WSUrl = endUserDeviceConfigurationUrl,
                    QueueSystemUsername = queueServiceUserName,
                    QueueSystemPassword = queueServiceEncryptedPassword,
                };
                return new M_PLG()
                {
                    IDN = idn,
                    DPL = "Sample HES Description",
                    URL = url,
                    TYP = kind,
                    FPY = isPrimary,
                    URLKWS = urlkws,
                    EPRT = hesProtocolCodes,
                    EFEAT = primaryAddressFeatures,
                    CUSPARS = customParameters.TrySerializeAsJson(context)
                };
            }

            public static M_PLG CreateSampleM_PLG(MdmHesPluginKind kind, string url, string urlkws, IMdmUnitOfWork uow, string idn = SampleIDN, bool isPrimary = false, string hesProtocolCodes = null)
            {
                var sampleM_PLG = M_PLGDB.Create(BuildSampleM_PLG(kind, url, urlkws, uow.Context, idn, isPrimary, hesProtocolCodes), uow);
                return sampleM_PLG;
            }

            public static M_PLG CreateSampleM_PLG(IMdmUnitOfWork uow, M_PLG m_PLG)
            {
                M_PLG sampleM_PLG = M_PLGDB.Create(m_PLG, uow);
                return sampleM_PLG;
            }

            public static M_PLGMSE CreateSampleM_PLGMSE(M_PLG mplg, IMdmUnitOfWork uow, string idn = SampleIDN, string kse = SampleKSE)
            {
                M_PLGMSE sampleM_PLGMSE = BuildSampleM_PLGMSE(mplg, idn, kse);
                sampleM_PLGMSE = M_PLGMSEDB.Create(sampleM_PLGMSE, uow);
                return sampleM_PLGMSE;
            }

            public static M_PLGMSE BuildSampleM_PLGMSE(M_PLG mplg, string idn = SampleIDN, string kse = SampleKSE)
            {
                return new M_PLGMSE()
                {
                    IDN = idn,
                    KPL = mplg.KPL,
                    KSE = kse,
                };
            }

            public static M_FRMW BuildSampleM_FRMW(IMdmContext context)
            {
                string sampleFileName = "FRMW Name";

                return new M_FRMW()
                {
                    IDN = SampleIDN,
                    FLN = sampleFileName,
                    IDFW = $"{SampleIDN}_{sampleFileName}",
                    DES = "FRMW Name",
                    FST = MdmDeviceFirmwareStatus.Enabled,
                    PRT = "FIORENTINI_HM",
                    DAT = SampleDto.BuildSampleImage().ToArray(),
                    INFO = "{ \"Category\":null, \"Cia\":\"HM\", \"FileSize\":null, \"HashTag\":null, \"Id\":\"FID\", \"Kdl\":null, \"Version\":\"1.0.0.test\" }",
                    FHD = true,
                    UPS = "test method",
                    UCD = DateTime.Now,
                    UPD = DateTime.Now,
                };
            }

            public static M_PLGFRMW BuildSampleM_PLGFRMW(IMdmContext context, string idn = SampleIDN, string kpl = "099", string fln = "FRMW Name")
            {
                return new M_PLGFRMW()
                {
                    IDN = idn,
                    KPL = kpl,
                    FLN = fln,
                };
            }

            public static M_ILPQ BuildSampleM_ILPQ(string idn, string kse, DateTime? dtq, MdmQuarterHourLoadProfileMeasureType? type,
                                                    double?[] values, MdmLoadProfileValidityRawData?[] checks,
                                                    MdmExternalDataSource? rsrc = null, MdmLoadProfileStatus? profileStatus = null,
                                                    DateTime? dte = null)
            {
                return new M_ILPQ()
                {
                    IDN = idn ?? SampleIDN,
                    KSE = kse ?? SampleKSE,
                    DTQ = dtq ?? SampleDateTime,
                    TYPQ = type ?? MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import,
                    RSRC = rsrc ?? MdmExternalDataSource.Import,
                    DTE = dte ?? DateTime.Now,
                    DTIM = dte ?? DateTime.Now,
                    NCO = QuarterHourLoadProfileRawDataV1MappingHelper.GetNumberOfSamplesOk(checks),
                    NCK = QuarterHourLoadProfileRawDataV1MappingHelper.GetNumberOfSamplesKo(checks),
                    NCG = QuarterHourLoadProfileRawDataV1MappingHelper.GetNumberOfOutage(checks),
                    NCE = QuarterHourLoadProfileRawDataV1MappingHelper.GetNumberOfSamplesNullOrEmpty(SampleDateTime, checks, SampleTimeZoneInfo),
                    AVOL = QuarterHourLoadProfileRawDataV1MappingHelper.GetAggregatedVolume(SampleDateTime, SampleTimeZoneInfo, values, checks),
                    H0015 = values[0],
                    H0030 = values[1],
                    H0045 = values[2],
                    H0100 = values[3],
                    H0115 = values[4],
                    H0130 = values[5],
                    H0145 = values[6],
                    H0200 = values[7],
                    H0215 = values[8],
                    H0230 = values[9],
                    H0245 = values[10],
                    H0300 = values[11],
                    H0315 = values[12],
                    H0330 = values[13],
                    H0345 = values[14],
                    H0400 = values[15],
                    H0415 = values[16],
                    H0430 = values[17],
                    H0445 = values[18],
                    H0500 = values[19],
                    H0515 = values[20],
                    H0530 = values[21],
                    H0545 = values[22],
                    H0600 = values[23],
                    H0615 = values[24],
                    H0630 = values[25],
                    H0645 = values[26],
                    H0700 = values[27],
                    H0715 = values[28],
                    H0730 = values[29],
                    H0745 = values[30],
                    H0800 = values[31],
                    H0815 = values[32],
                    H0830 = values[33],
                    H0845 = values[34],
                    H0900 = values[35],
                    H0915 = values[36],
                    H0930 = values[37],
                    H0945 = values[38],
                    H1000 = values[39],
                    H1015 = values[40],
                    H1030 = values[41],
                    H1045 = values[42],
                    H1100 = values[43],
                    H1115 = values[44],
                    H1130 = values[45],
                    H1145 = values[46],
                    H1200 = values[47],
                    H1215 = values[48],
                    H1230 = values[49],
                    H1245 = values[50],
                    H1300 = values[51],
                    H1315 = values[52],
                    H1330 = values[53],
                    H1345 = values[54],
                    H1400 = values[55],
                    H1415 = values[56],
                    H1430 = values[57],
                    H1445 = values[58],
                    H1500 = values[59],
                    H1515 = values[60],
                    H1530 = values[61],
                    H1545 = values[62],
                    H1600 = values[63],
                    H1615 = values[64],
                    H1630 = values[65],
                    H1645 = values[66],
                    H1700 = values[67],
                    H1715 = values[68],
                    H1730 = values[69],
                    H1745 = values[70],
                    H1800 = values[71],
                    H1815 = values[72],
                    H1830 = values[73],
                    H1845 = values[74],
                    H1900 = values[75],
                    H1915 = values[76],
                    H1930 = values[77],
                    H1945 = values[78],
                    H2000 = values[79],
                    H2015 = values[80],
                    H2030 = values[81],
                    H2045 = values[82],
                    H2100 = values[83],
                    H2115 = values[84],
                    H2130 = values[85],
                    H2145 = values[86],
                    H2200 = values[87],
                    H2215 = values[88],
                    H2230 = values[89],
                    H2245 = values[90],
                    H2300 = values[91],
                    H2315 = values[92],
                    H2330 = values[93],
                    H2345 = values[94],
                    H2400 = values[95],
                    H2415 = values[96],
                    H2430 = values[97],
                    H2445 = values[98],
                    H2500 = values[99],
                    C0015 = checks[0],
                    C0030 = checks[1],
                    C0045 = checks[2],
                    C0100 = checks[3],
                    C0115 = checks[4],
                    C0130 = checks[5],
                    C0145 = checks[6],
                    C0200 = checks[7],
                    C0215 = checks[8],
                    C0230 = checks[9],
                    C0245 = checks[10],
                    C0300 = checks[11],
                    C0315 = checks[12],
                    C0330 = checks[13],
                    C0345 = checks[14],
                    C0400 = checks[15],
                    C0415 = checks[16],
                    C0430 = checks[17],
                    C0445 = checks[18],
                    C0500 = checks[19],
                    C0515 = checks[20],
                    C0530 = checks[21],
                    C0545 = checks[22],
                    C0600 = checks[23],
                    C0615 = checks[24],
                    C0630 = checks[25],
                    C0645 = checks[26],
                    C0700 = checks[27],
                    C0715 = checks[28],
                    C0730 = checks[29],
                    C0745 = checks[30],
                    C0800 = checks[31],
                    C0815 = checks[32],
                    C0830 = checks[33],
                    C0845 = checks[34],
                    C0900 = checks[35],
                    C0915 = checks[36],
                    C0930 = checks[37],
                    C0945 = checks[38],
                    C1000 = checks[39],
                    C1015 = checks[40],
                    C1030 = checks[41],
                    C1045 = checks[42],
                    C1100 = checks[43],
                    C1115 = checks[44],
                    C1130 = checks[45],
                    C1145 = checks[46],
                    C1200 = checks[47],
                    C1215 = checks[48],
                    C1230 = checks[49],
                    C1245 = checks[50],
                    C1300 = checks[51],
                    C1315 = checks[52],
                    C1330 = checks[53],
                    C1345 = checks[54],
                    C1400 = checks[55],
                    C1415 = checks[56],
                    C1430 = checks[57],
                    C1445 = checks[58],
                    C1500 = checks[59],
                    C1515 = checks[60],
                    C1530 = checks[61],
                    C1545 = checks[62],
                    C1600 = checks[63],
                    C1615 = checks[64],
                    C1630 = checks[65],
                    C1645 = checks[66],
                    C1700 = checks[67],
                    C1715 = checks[68],
                    C1730 = checks[69],
                    C1745 = checks[70],
                    C1800 = checks[71],
                    C1815 = checks[72],
                    C1830 = checks[73],
                    C1845 = checks[74],
                    C1900 = checks[75],
                    C1915 = checks[76],
                    C1930 = checks[77],
                    C1945 = checks[78],
                    C2000 = checks[79],
                    C2015 = checks[80],
                    C2030 = checks[81],
                    C2045 = checks[82],
                    C2100 = checks[83],
                    C2115 = checks[84],
                    C2130 = checks[85],
                    C2145 = checks[86],
                    C2200 = checks[87],
                    C2215 = checks[88],
                    C2230 = checks[89],
                    C2245 = checks[90],
                    C2300 = checks[91],
                    C2315 = checks[92],
                    C2330 = checks[93],
                    C2345 = checks[94],
                    C2400 = checks[95],
                    C2415 = checks[96],
                    C2430 = checks[97],
                    C2445 = checks[98],
                    C2500 = checks[99],
                };
            }
            public static M_ELPQ BuildSampleM_ELPQ(string codmse, string idtlt, DateTime? dtq, MdmQuarterHourLoadProfileMeasureType? type,
                                                  double?[] values, MdmLoadProfileValidityRawData?[] checks,
                                                  MdmExternalDataSource? rsrc = null,
                                                  DateTime? dte = null)
            {
                return new M_ELPQ()
                {
                    CODMSE = codmse ?? SampleCODMSE,
                    IDTLT = idtlt ?? SampleCODMSE,
                    DTQ = dtq ?? SampleDateTime,
                    TYPQ = type ?? MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import,
                    RSRC = rsrc ?? MdmExternalDataSource.Import,
                    DTE = dte ?? DateTime.Now,
                    H0015 = values[0],
                    H0030 = values[1],
                    H0045 = values[2],
                    H0100 = values[3],
                    H0115 = values[4],
                    H0130 = values[5],
                    H0145 = values[6],
                    H0200 = values[7],
                    H0215 = values[8],
                    H0230 = values[9],
                    H0245 = values[10],
                    H0300 = values[11],
                    H0315 = values[12],
                    H0330 = values[13],
                    H0345 = values[14],
                    H0400 = values[15],
                    H0415 = values[16],
                    H0430 = values[17],
                    H0445 = values[18],
                    H0500 = values[19],
                    H0515 = values[20],
                    H0530 = values[21],
                    H0545 = values[22],
                    H0600 = values[23],
                    H0615 = values[24],
                    H0630 = values[25],
                    H0645 = values[26],
                    H0700 = values[27],
                    H0715 = values[28],
                    H0730 = values[29],
                    H0745 = values[30],
                    H0800 = values[31],
                    H0815 = values[32],
                    H0830 = values[33],
                    H0845 = values[34],
                    H0900 = values[35],
                    H0915 = values[36],
                    H0930 = values[37],
                    H0945 = values[38],
                    H1000 = values[39],
                    H1015 = values[40],
                    H1030 = values[41],
                    H1045 = values[42],
                    H1100 = values[43],
                    H1115 = values[44],
                    H1130 = values[45],
                    H1145 = values[46],
                    H1200 = values[47],
                    H1215 = values[48],
                    H1230 = values[49],
                    H1245 = values[50],
                    H1300 = values[51],
                    H1315 = values[52],
                    H1330 = values[53],
                    H1345 = values[54],
                    H1400 = values[55],
                    H1415 = values[56],
                    H1430 = values[57],
                    H1445 = values[58],
                    H1500 = values[59],
                    H1515 = values[60],
                    H1530 = values[61],
                    H1545 = values[62],
                    H1600 = values[63],
                    H1615 = values[64],
                    H1630 = values[65],
                    H1645 = values[66],
                    H1700 = values[67],
                    H1715 = values[68],
                    H1730 = values[69],
                    H1745 = values[70],
                    H1800 = values[71],
                    H1815 = values[72],
                    H1830 = values[73],
                    H1845 = values[74],
                    H1900 = values[75],
                    H1915 = values[76],
                    H1930 = values[77],
                    H1945 = values[78],
                    H2000 = values[79],
                    H2015 = values[80],
                    H2030 = values[81],
                    H2045 = values[82],
                    H2100 = values[83],
                    H2115 = values[84],
                    H2130 = values[85],
                    H2145 = values[86],
                    H2200 = values[87],
                    H2215 = values[88],
                    H2230 = values[89],
                    H2245 = values[90],
                    H2300 = values[91],
                    H2315 = values[92],
                    H2330 = values[93],
                    H2345 = values[94],
                    H2400 = values[95],
                    H2415 = values[96],
                    H2430 = values[97],
                    H2445 = values[98],
                    H2500 = values[99],
                    C0015 = checks[0],
                    C0030 = checks[1],
                    C0045 = checks[2],
                    C0100 = checks[3],
                    C0115 = checks[4],
                    C0130 = checks[5],
                    C0145 = checks[6],
                    C0200 = checks[7],
                    C0215 = checks[8],
                    C0230 = checks[9],
                    C0245 = checks[10],
                    C0300 = checks[11],
                    C0315 = checks[12],
                    C0330 = checks[13],
                    C0345 = checks[14],
                    C0400 = checks[15],
                    C0415 = checks[16],
                    C0430 = checks[17],
                    C0445 = checks[18],
                    C0500 = checks[19],
                    C0515 = checks[20],
                    C0530 = checks[21],
                    C0545 = checks[22],
                    C0600 = checks[23],
                    C0615 = checks[24],
                    C0630 = checks[25],
                    C0645 = checks[26],
                    C0700 = checks[27],
                    C0715 = checks[28],
                    C0730 = checks[29],
                    C0745 = checks[30],
                    C0800 = checks[31],
                    C0815 = checks[32],
                    C0830 = checks[33],
                    C0845 = checks[34],
                    C0900 = checks[35],
                    C0915 = checks[36],
                    C0930 = checks[37],
                    C0945 = checks[38],
                    C1000 = checks[39],
                    C1015 = checks[40],
                    C1030 = checks[41],
                    C1045 = checks[42],
                    C1100 = checks[43],
                    C1115 = checks[44],
                    C1130 = checks[45],
                    C1145 = checks[46],
                    C1200 = checks[47],
                    C1215 = checks[48],
                    C1230 = checks[49],
                    C1245 = checks[50],
                    C1300 = checks[51],
                    C1315 = checks[52],
                    C1330 = checks[53],
                    C1345 = checks[54],
                    C1400 = checks[55],
                    C1415 = checks[56],
                    C1430 = checks[57],
                    C1445 = checks[58],
                    C1500 = checks[59],
                    C1515 = checks[60],
                    C1530 = checks[61],
                    C1545 = checks[62],
                    C1600 = checks[63],
                    C1615 = checks[64],
                    C1630 = checks[65],
                    C1645 = checks[66],
                    C1700 = checks[67],
                    C1715 = checks[68],
                    C1730 = checks[69],
                    C1745 = checks[70],
                    C1800 = checks[71],
                    C1815 = checks[72],
                    C1830 = checks[73],
                    C1845 = checks[74],
                    C1900 = checks[75],
                    C1915 = checks[76],
                    C1930 = checks[77],
                    C1945 = checks[78],
                    C2000 = checks[79],
                    C2015 = checks[80],
                    C2030 = checks[81],
                    C2045 = checks[82],
                    C2100 = checks[83],
                    C2115 = checks[84],
                    C2130 = checks[85],
                    C2145 = checks[86],
                    C2200 = checks[87],
                    C2215 = checks[88],
                    C2230 = checks[89],
                    C2245 = checks[90],
                    C2300 = checks[91],
                    C2315 = checks[92],
                    C2330 = checks[93],
                    C2345 = checks[94],
                    C2400 = checks[95],
                    C2415 = checks[96],
                    C2430 = checks[97],
                    C2445 = checks[98],
                    C2500 = checks[99],
                };
            }
            public static List<CAL> BuildSampleCalendar(string idn, DateTime from, DateTime to)
            {
                List<CAL> items = new List<CAL>();

                for (DateTime day = from; day <= to; day = day.AddDays(1))
                {
                    items.Add(new CAL()
                    {
                        IDN = idn,
                        DTG = day,
                        // add (if needed) other fields
                    });
                }

                return items;
            }

            public static void CreateSampleCalendar(DateTime from, DateTime to, IMdmUnitOfWork uow)
            {
                List<CAL> days = BuildSampleCalendar(SampleIDN, from, to);
                days.ForEach(d =>
                {
                    CALDB.Create(d, uow);
                });
            }

            public static void CreateSampleXSEQUENCES(string idn, string idseq, int valseq, ITrnUnitOfWork uow)
            {
                ITrnQueryBuilder qb = null;
                try
                {
                    qb = uow.CreateQueryBuilder();

                    qb.Append($@"insert into XSEQUENCES (IDN, IDSEQ, VALSEQ) values ('{idn}', '{idseq}', {valseq});");

                    qb.Execute();
                }
                catch (Exception ex)
                {
                    uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb);
                    throw;
                }
            }

            public static M_CAM BuildSampleM_CAM()
            {
                return new M_CAM()
                {
                    IDN = SampleIDN,
                    KCAM = SampleKCAM,
                    CAMID = "CA TEST",
                    EXMD = MdmWorkOrderExecutionMode.Remote,
                    SRC = MdmErpCode.Tamm,
                    ACTC = MdmInternalWorkOrderCode.DeviceReprogramming,
                    KS = MdmServiceKind.Electric,
                    DTS = SampleDateTime,
                    DTE = DateTime.Now.AddDays(3),
                    DTF = null,
                    FST = MdmMassiveWorkOrderStatus.InProgress,
                    DAT = "{ \"Id\": \"JustADummyContent\" }",
                    UCS = SampleDto.SampleFirstName,
                    UCD = SampleDateTime.AddMinutes(-30),
                    UPS = SampleDto.SampleFirstName,
                    UPD = SampleDateTime.AddMinutes(-30),
                };
            }

            public static M_MOBACT BuildSampleM_MOBACT()
            {
                return new M_MOBACT()
                {
                    IDN = SampleIDN,
                    DEVICEID = Guid.NewGuid().ToString(),
                    FST = TammMobileLicenseStatus.Active,
                    PLATFORM = TammMobilePlatform.Android,
                    DES = "mboact test",
                    ACTID = "actid test",
                    DTEX = null,
                    NTE = null,
                    URD = DateTime.Now,
                    UPS = SampleDto.SampleFirstName,
                    UPD = SampleDateTime.AddMinutes(-30),
                };
            }

            public static M_MOBLOG BuildSampleM_MOBLOG()
            {
                DateTime dNow = DateTime.Now;

                return new M_MOBLOG()
                {
                    IDN = SampleIDN,
                    DES = SampleMOBDES,
                    DEVICEID = SampleMOBDEVICEID,
                    DTIN = new DateTime(dNow.Year, dNow.Month, dNow.Day, dNow.Hour, dNow.Minute, 0).AddMinutes(-30),
                    APPV = SampleMOBAPPV,
                    PLATFORM = TammMobilePlatform.Android,
                    TLOG = TammMobileLogKind.License,
                    TDLOG = TammMobileActivityKind.LicenseEnabling,
                    UPS = SampleUPS,
                    KHHT = SampleKey3Digit,
                    FST = null,
                };
            }

            public static M_IUTD BuildSampleTariffConfigurationsM_IUTD(DateTime acquisitionDate, ITrnContext context, string sampleIdn = SampleIDN, string sampleKut = SampleKUT, string sampleKse = SampleKSE, IWeekTariffConfigurationV1 weekConf = null, MdmExternalDataSource eds = MdmExternalDataSource.Hes)
            {
                return new M_IUTD()
                {
                    IDN = sampleIdn,
                    KUT = sampleKut,
                    DTC = acquisitionDate.AddMinutes(15),
                    DTA = acquisitionDate,
                    DTU = acquisitionDate,
                    DTE = acquisitionDate.AddMinutes(25),
                    RSRC = eds,
                    CAT = MdmSupplyPointDataCategory.MeasureConfiguration,
                    VAL = SupplyPointRawDataV1MappingHelper.BuildRawTariffConfigurationInfoValue(weekConf == null ? BuildSampleWeekTariffConfigurationV1(true, true, true) : weekConf, context),
                    CODE = MdmSupplyPointDataCode.TariffConfiguration,
                    KSE = sampleKse,
                };
            }

            public static M_COMDT BuildSampleM_COMDT(string sampleKpl, string sampleHestkt, string sampleCreationOperator, string sampleIDTLT = SampleIDTLT)
            {
                return new M_COMDT()
                {
                    IDN = SampleIDN,
                    RSRC = MdmDeviceCommunicationTestSource.TammMDM,
                    FST = MdmDeviceCommunicationTestStatus.Pending,
                    KPL = sampleKpl,
                    HESTKT = sampleHestkt,
                    IDTLT = sampleIDTLT,
                    UCD = DateTime.Now,
                    UCS = sampleCreationOperator
                };
            }

            public static M_UREAT CreateSampleM_UREAT(DateTime referenceDate, IMdmUnitOfWork uow)
            {
                M_UREAT sampleM_UREAT = M_UREATDB.Create(BuildSampleM_UREAT(referenceDate), uow);
                return sampleM_UREAT;
            }

            public static M_UREAT BuildSampleM_UREAT(DateTime referenceDate)
            {
                return new M_UREAT()
                {
                    TDEST = MdmDeviceDataDestinationType.MDM2,
                    DTS = referenceDate,
                    KS = MdmServiceKind.Gas,
                    IDN = SampleIDN,
                    CODMSE = SampleCODMSE,
                    IDTLT = SampleIDTLT,
                    CODUTE = SampleCODUTE,
                    DTCL = referenceDate,
                    TYPL = MdmReadingMeasureType.Tot_Volume_Measured,
                    TLE = MdmReadingType.Daily,
                    FVAL = MdmReadingValidity.Ok,
                    FVALD = "details",
                    VTOT = 1000,
                    VR1 = 100,
                    VR2 = 200,
                    VR3 = 300,
                    VR4 = 400,
                    VR5 = 500,
                    VR6 = 600,
                    DTR = referenceDate,
                    RSRC = MdmExternalDataSource.Mobile,
                    UCD = referenceDate,
                };
            }

            public static M_UREATH CreateSampleM_UREATH(DateTime referenceDate, DateTime processingDate, IMdmUnitOfWork uow)
            {
                M_UREATH sampleM_UREATH = M_UREATHDB.Create(BuildSampleM_UREATH(referenceDate, processingDate), uow);
                return sampleM_UREATH;
            }

            public static M_UREATH BuildSampleM_UREATH(DateTime referenceDate, DateTime processingDate)
            {
                return new M_UREATH()
                {
                    DTP = processingDate,
                    TDEST = MdmDeviceDataDestinationType.MDM2,
                    DTS = referenceDate,
                    KS = MdmServiceKind.Gas,
                    IDN = SampleIDN,
                    CODMSE = SampleCODMSE,
                    IDTLT = SampleIDTLT,
                    CODUTE = SampleCODUTE,
                    DTCL = referenceDate,
                    TYPL = MdmReadingMeasureType.Tot_Volume_Measured,
                    TLE = MdmReadingType.Daily,
                    FVAL = MdmReadingValidity.Ok,
                    FVALD = "details",
                    VTOT = 1000,
                    VR1 = 100,
                    VR2 = 200,
                    VR3 = 300,
                    VR4 = 400,
                    VR5 = 500,
                    VR6 = 600,
                    DTR = referenceDate,
                    RSRC = MdmExternalDataSource.Mobile,
                };
            }

            public static M_UEVET CreateSampleM_UEVET(DateTime referenceDate, IMdmUnitOfWork uow)
            {
                M_UEVET sampleM_UEVET = M_UEVETDB.Create(BuildSampleM_UEVET(referenceDate), uow);
                return sampleM_UEVET;
            }

            public static M_UEVET BuildSampleM_UEVET(DateTime referenceDate)
            {
                return new M_UEVET()
                {
                    TDEST = MdmDeviceDataDestinationType.MDM2,
                    DTS = referenceDate,
                    KS = MdmServiceKind.Gas,
                    IDN = SampleIDN,
                    CODMSE = SampleCODMSE,
                    IDTLT = SampleIDTLT,
                    CODUTE = SampleCODUTE,
                    DTE = referenceDate,
                    EGID = MdmDeviceEvent.BatteryLevelBelow10,
                    MCODE = "01",
                    EQUE = MdmDeviceEventQueue.Metrological,
                    MDES = "description",
                    TMG = MdmDeviceEventTiming.Start,
                    FINFO = "info",
                    PROG = 1,
                    DTR = referenceDate,
                    RSRC = MdmExternalDataSource.Mobile,
                    UCD = referenceDate,
                };
            }

            public static M_UEVETH CreateSampleM_UEVETH(DateTime referenceDate, DateTime processingDate, IMdmUnitOfWork uow)
            {
                M_UEVETH sampleM_UEVETH = M_UEVETHDB.Create(BuildSampleM_UEVETH(referenceDate, processingDate), uow);
                return sampleM_UEVETH;
            }

            public static M_UEVETH BuildSampleM_UEVETH(DateTime referenceDate, DateTime processingDate)
            {
                return new M_UEVETH()
                {
                    DTP = processingDate,
                    TDEST = MdmDeviceDataDestinationType.MDM2,
                    DTS = referenceDate,
                    KS = MdmServiceKind.Gas,
                    IDN = SampleIDN,
                    CODMSE = SampleCODMSE,
                    IDTLT = SampleIDTLT,
                    CODUTE = SampleCODUTE,
                    DTE = referenceDate,
                    EGID = MdmDeviceEvent.BatteryLevelBelow10,
                    MCODE = "01",
                    EQUE = MdmDeviceEventQueue.Metrological,
                    MDES = "description",
                    TMG = MdmDeviceEventTiming.Start,
                    FINFO = "info",
                    PROG = 1,
                    DTR = referenceDate,
                    RSRC = MdmExternalDataSource.Mobile,
                };
            }

            public static M_ULPOT CreateSampleM_ULPOT(DateTime referenceDate, IMdmUnitOfWork uow)
            {
                M_ULPOT sampleM_ULPOT = M_ULPOTDB.Create(BuildSampleM_ULPOT(referenceDate), uow);
                return sampleM_ULPOT;
            }

            public static M_ULPOT BuildSampleM_ULPOT(DateTime referenceDate)
            {
                return new M_ULPOT()
                {
                    TDEST = MdmDeviceDataDestinationType.MDM2,
                    DTS = referenceDate,
                    KS = MdmServiceKind.Gas,
                    IDN = SampleIDN,
                    CODMSE = SampleCODMSE,
                    IDTLT = SampleIDTLT,
                    CODUTE = SampleCODUTE,
                    DTO = referenceDate,
                    TYPO = MdmHourlyLoadProfilePhysicalQuantity.MeasuredFlow,
                    H01 = 1,
                    H02 = 2,
                    H03 = 3,
                    H04 = 4,
                    H05 = 5,
                    H06 = 6,
                    H07 = 7,
                    H08 = 8,
                    H09 = 9,
                    H10 = 10,
                    H11 = 11,
                    H12 = 12,
                    H13 = 13,
                    H14 = 14,
                    H15 = 15,
                    H16 = 16,
                    H17 = 17,
                    H18 = 18,
                    H19 = 19,
                    H20 = 20,
                    H21 = 21,
                    H22 = 22,
                    H23 = 23,
                    H24 = 24,
                    H25 = null,
                    C01 = MdmLoadProfileValidityRawData.Ok,
                    C02 = MdmLoadProfileValidityRawData.Ok,
                    C03 = MdmLoadProfileValidityRawData.Ok,
                    C04 = MdmLoadProfileValidityRawData.Ok,
                    C05 = MdmLoadProfileValidityRawData.Ok,
                    C06 = MdmLoadProfileValidityRawData.Ok,
                    C07 = MdmLoadProfileValidityRawData.Ok,
                    C08 = MdmLoadProfileValidityRawData.Ok,
                    C09 = MdmLoadProfileValidityRawData.Ok,
                    C10 = MdmLoadProfileValidityRawData.Ok,
                    C11 = MdmLoadProfileValidityRawData.Ok,
                    C12 = MdmLoadProfileValidityRawData.Ok,
                    C13 = MdmLoadProfileValidityRawData.Ok,
                    C14 = MdmLoadProfileValidityRawData.Ok,
                    C15 = MdmLoadProfileValidityRawData.Ok,
                    C16 = MdmLoadProfileValidityRawData.Ok,
                    C17 = MdmLoadProfileValidityRawData.Ok,
                    C18 = MdmLoadProfileValidityRawData.Ok,
                    C19 = MdmLoadProfileValidityRawData.Ok,
                    C20 = MdmLoadProfileValidityRawData.Ok,
                    C21 = MdmLoadProfileValidityRawData.Ok,
                    C22 = MdmLoadProfileValidityRawData.Ok,
                    C23 = MdmLoadProfileValidityRawData.Ok,
                    C24 = MdmLoadProfileValidityRawData.Ok,
                    C25 = null,
                    DTR = referenceDate,
                    RSRC = MdmExternalDataSource.Mobile,
                    UCD = referenceDate,
                };
            }

            public static M_ULPOTH CreateSampleM_ULPOTH(DateTime referenceDate, DateTime processingDate, IMdmUnitOfWork uow)
            {
                M_ULPOTH sampleM_ULPOTH = M_ULPOTHDB.Create(BuildSampleM_ULPOTH(referenceDate, processingDate), uow);
                return sampleM_ULPOTH;
            }

            public static M_ULPOTH BuildSampleM_ULPOTH(DateTime referenceDate, DateTime processingDate)
            {
                return new M_ULPOTH()
                {
                    DTP = processingDate,
                    TDEST = MdmDeviceDataDestinationType.MDM2,
                    DTS = referenceDate,
                    KS = MdmServiceKind.Gas,
                    IDN = SampleIDN,
                    CODMSE = SampleCODMSE,
                    IDTLT = SampleIDTLT,
                    CODUTE = SampleCODUTE,
                    DTO = referenceDate,
                    TYPO = MdmHourlyLoadProfilePhysicalQuantity.MeasuredFlow,
                    H01 = 1,
                    H02 = 2,
                    H03 = 3,
                    H04 = 4,
                    H05 = 5,
                    H06 = 6,
                    H07 = 7,
                    H08 = 8,
                    H09 = 9,
                    H10 = 10,
                    H11 = 11,
                    H12 = 12,
                    H13 = 13,
                    H14 = 14,
                    H15 = 15,
                    H16 = 16,
                    H17 = 17,
                    H18 = 18,
                    H19 = 19,
                    H20 = 20,
                    H21 = 21,
                    H22 = 22,
                    H23 = 23,
                    H24 = 24,
                    H25 = null,
                    C01 = MdmLoadProfileValidityRawData.Ok,
                    C02 = MdmLoadProfileValidityRawData.Ok,
                    C03 = MdmLoadProfileValidityRawData.Ok,
                    C04 = MdmLoadProfileValidityRawData.Ok,
                    C05 = MdmLoadProfileValidityRawData.Ok,
                    C06 = MdmLoadProfileValidityRawData.Ok,
                    C07 = MdmLoadProfileValidityRawData.Ok,
                    C08 = MdmLoadProfileValidityRawData.Ok,
                    C09 = MdmLoadProfileValidityRawData.Ok,
                    C10 = MdmLoadProfileValidityRawData.Ok,
                    C11 = MdmLoadProfileValidityRawData.Ok,
                    C12 = MdmLoadProfileValidityRawData.Ok,
                    C13 = MdmLoadProfileValidityRawData.Ok,
                    C14 = MdmLoadProfileValidityRawData.Ok,
                    C15 = MdmLoadProfileValidityRawData.Ok,
                    C16 = MdmLoadProfileValidityRawData.Ok,
                    C17 = MdmLoadProfileValidityRawData.Ok,
                    C18 = MdmLoadProfileValidityRawData.Ok,
                    C19 = MdmLoadProfileValidityRawData.Ok,
                    C20 = MdmLoadProfileValidityRawData.Ok,
                    C21 = MdmLoadProfileValidityRawData.Ok,
                    C22 = MdmLoadProfileValidityRawData.Ok,
                    C23 = MdmLoadProfileValidityRawData.Ok,
                    C24 = MdmLoadProfileValidityRawData.Ok,
                    C25 = null,
                    DTR = referenceDate,
                    RSRC = MdmExternalDataSource.Mobile,
                };
            }
        }

        public static void ChangeMMUData(string idn, string kmu, string ipAddress, string ipPort, string communicationMode, string primaryPhoneNumber, string secondaryPhoneNumber, ITrnUnitOfWork uow)
        {
            var qb = uow.CreateQueryBuilder();
            qb.Append($" update MMU set IDN='{idn}' ");
            if (!ipAddress.IsNullOrWhiteSpace())
            {
                qb.Append($", IPA='{ipAddress}' ");
            }
            if (!ipPort.IsNullOrWhiteSpace())
            {
                qb.Append($", IPP='{ipPort}' ");
            }
            if (!communicationMode.IsNullOrWhiteSpace())
            {
                qb.Append($", FCM='{communicationMode}' ");
            }
            if (!primaryPhoneNumber.IsNullOrWhiteSpace())
            {
                qb.Append($", TEL='{primaryPhoneNumber}' ");
            }
            if (!secondaryPhoneNumber.IsNullOrWhiteSpace())
            {
                qb.Append($", TELD='{secondaryPhoneNumber}' ");
            }
            qb.Append($" where IDN='{idn}' and KMU='{kmu}' ");
            qb.Execute();
        }
        public static void ForceMSEEXLastUpdate(MSE mse, ITrnUnitOfWork uow)
        {
            var qb = uow.CreateQueryBuilder();
            qb.Append($" update M_MSEEX set UPD={long.Parse(DateTime.Now.AddHours(-48).ToString("yyyyMMddHHmmss"))} where IDN = '{mse.IDN}' and KSE = '{mse.KSE}' ");
            qb.Execute();
        }

        public static void ForceMMUEXLastUpdate(MMU mmu, ITrnUnitOfWork uow, int hours = -48)
        {
            var qb = uow.CreateQueryBuilder();
            qb.Append($" update M_MMUEX set UPD={long.Parse(DateTime.Now.AddHours(hours).ToString("yyyyMMddHHmmss"))} where IDN = '{mmu.IDN}' and KMU = '{mmu.KMU}' ");
            qb.Execute();
        }
        public static void ForceUTEEXLastUpdate(UTE item, ITrnUnitOfWork uow, int hours = -48)
        {
            var qb = uow.CreateQueryBuilder();
            var upd = long.Parse(DateTime.Now.AddHours(hours).ToString("yyyyMMddHHmmss"));
            qb.Append($" update M_UTEEX set UPD={upd}, MMUUPD={upd} where IDN = '{item.IDN}' and KUT = '{item.KUT}' ");
            qb.Execute();
        }
        public static string CreateSamplePPR(string idn, MdmServiceKind ks, string fcat, IMdmUnitOfWork uow)
        {
            var qb = uow.CreateQueryBuilder();
            var maxKpp = qb.NewId(x => x.Idn(idn).Sequence("PPR").Size(3));
            qb.Append($" insert into PPR (IDN, KPP, FCAT, DPP) values ('{idn}', '{maxKpp}', '{fcat}', 'Ruolo {fcat}') ");
            qb.Execute();
            return maxKpp;
        }

        public static void UpdateMSEEXClockSynchronization(MSE mse, bool disableClockSynchronization, ITrnUnitOfWork uow)
        {
            var qb = uow.CreateQueryBuilder();
            string nclkFlag = disableClockSynchronization ? "'X'" : "NULL";
            qb.Append($" update M_MSEEX set NCLK={nclkFlag} where IDN = '{mse.IDN}' and KSE = '{mse.KSE}' ");
            qb.Execute();
        }
    }
}