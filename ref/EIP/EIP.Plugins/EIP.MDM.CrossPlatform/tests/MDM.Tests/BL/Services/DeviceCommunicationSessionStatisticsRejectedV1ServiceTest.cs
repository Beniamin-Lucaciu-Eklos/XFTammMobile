using System;
using System.Globalization;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceCommunication;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class DeviceCommunicationSessionStatisticsRejectedV1ServiceTest : MdmNonParallelTester
    {
        private IDeviceCommunicationSessionStatisticsRejectedV1Service BuildDeviceCommunicationSessionStatisticsRejectedV1Service(IMdmUnitOfWork uow)
        {
            var repo = new DeviceCommunicationSessionStatisticsRejectedV1DbRepository() { UnitOfWork = uow };
            var service = new DeviceCommunicationSessionStatisticsRejectedV1Service(repo) { UnitOfWork = uow };
            return service;
        }
        
        private static void ParseDate(ref DateTime? from, ref DateTime? to, string dateFromStr, string dateToStr)
        {
            DateTime ret;

            if (DateTime.TryParseExact(dateFromStr, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out ret))
                from = ret;

            if (DateTime.TryParseExact(dateToStr, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out ret))
                to = ret;

            if (!(from.HasValue && to.HasValue && from.Value <= to.Value))
                throw new OperationCanceledException($"Invalid range calculated with {dateFromStr} and {dateToStr}");
        }

        private const string filterDeviceSerialNumberOk = "{\"deviceSerialNumber\":{\"value\":[\"" + SampleORM.SampleCODMSE + "\"],\"mode\":\"Equal\"}}";
        private const string filterDeviceSerialNumberNo = "{\"deviceSerialNumber\":{\"value\":[\"X" + SampleORM.SampleCODMSE + "\"],\"mode\":\"Equal\"}}";
        private const string filterSourceOk = "{\"source\":{\"value\":[\"" + SampleORM.SampleIDTLT + "\"],\"mode\":\"Equal\"}}";
        private const string filterSourceNo = "{\"source\":{\"value\":[\"X" + SampleORM.SampleIDTLT + "\"],\"mode\":\"Equal\"}}";
        private const string filterResultOk = "{\"Result\":{\"value\":[\"Failed\"],\"mode\":\"Equal\"}}";
        private const string filterResultNo = "{\"Result\":{\"value\":[\"Success\"],\"mode\":\"Equal\"}}";
        private const string filterModeOk = "{\"Mode\":{\"value\":[\"Primary\"],\"mode\":\"Equal\"}}";
        private const string filterModeNo = "{\"Mode\":{\"value\":[\"Async\"],\"mode\":\"Equal\"}}";
        private const string filterDateOk = "{\"Date\":{\"value\":\"2023-01-01T00:00:00+01:00\",\"mode\":\"GreaterOrEqual\"}}";
        private const string filterDateNo = "{\"Date\":{\"value\":\"2023-12-01T00:00:00+01:00\",\"mode\":\"GreaterOrEqual\"}}";

        [Theory()]
        [InlineData(MdmServiceKind.Electric, "20230101", "20231231", "20230530143125", "202305301431", null, true, 1)]
        [InlineData(MdmServiceKind.Electric, "20230101", "20231231", "20230530143125", "202305301431", filterDeviceSerialNumberOk, true, 1)]
        [InlineData(MdmServiceKind.Electric, "20230101", "20231231", "20230530143125", "202305301431", filterDeviceSerialNumberNo, false, null)]
        [InlineData(MdmServiceKind.Electric, "20230101", "20231231", "20230530143125", "202305301431", filterSourceOk, true, 1)]
        [InlineData(MdmServiceKind.Electric, "20230101", "20231231", "20230530143125", "202305301431", filterSourceNo, false, null)]
        [InlineData(MdmServiceKind.Electric, "20230101", "20231231", "20230530143125", "202305301431", filterResultOk, true, 1)]
        [InlineData(MdmServiceKind.Electric, "20230101", "20231231", "20230530143125", "202305301431", filterResultNo, false, null)]
        [InlineData(MdmServiceKind.Electric, "20230101", "20231231", "20230530143125", "202305301431", filterModeOk, true, 1)]
        [InlineData(MdmServiceKind.Electric, "20230101", "20231231", "20230530143125", "202305301431", filterModeNo, false, null)]
        [InlineData(MdmServiceKind.Electric, "20230101", "20231231", "20230530143125", "202305301431", filterDateOk, true, 1)]
        [InlineData(MdmServiceKind.Electric, "20230101", "20231231", "20230530143125", "202305301431", filterDateNo, false, null)]

        public void LoadProfileServiceLoadVersionedTest_SearchForApi(MdmServiceKind serviceKind, string calDtgFrom, string calDtgTo, string micomdrDtq, string micomdrDte, string jsonfilter, bool foundItem, int? nFoundItem)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                try
                {
                    uow.Transactional(inTransaction =>
                    {
                        string idn = SampleORM.SampleIDN;

                        DateTime? dateFrom = null;
                        DateTime? dateTo = null;
                        ParseDate(ref dateFrom, ref dateTo, calDtgFrom, calDtgTo);

                        CreateDataForTestIntoDB(uow, idn, serviceKind, micomdrDtq, micomdrDte, dateFrom.Value, dateTo.Value);

                        var service = BuildDeviceCommunicationSessionStatisticsRejectedV1Service(uow);

                        var companyId = new SINFO { IDN = idn }.GetId(uow.Context.Encryptor);

                        uow.Context.User.CompanyIdItems.Add(companyId);

                        var constraints = new DeviceCommunicationSessionStatisticsRejectedV1Constraints() { Service = serviceKind };

                        DeviceCommunicationSessionStatisticsRejectedExtendedV1Filters filters = null;
                        if (jsonfilter.IsNullOrEmpty())
                            filters = new DeviceCommunicationSessionStatisticsRejectedExtendedV1Filters();
                        else
                            filters = jsonfilter.DeserializeJson<DeviceCommunicationSessionStatisticsRejectedExtendedV1Filters>(uow.Context);

                        filters.CompanyId = new TrnStringArrayFilter(companyId);

                        var settings = new TrnSearchSettingsV1();

                        var outcome = service.SearchExtendedForApi(constraints, filters, settings);

                        Assert.True(outcome.Info.Status == TrnDataOutcomeStatus.Success);

                        if (!foundItem)
                            Assert.True(outcome.Data.Count == 0);

                        if (foundItem && !nFoundItem.HasValue)
                            Assert.True(outcome.Data.Count >= 1);

                        if (foundItem && nFoundItem.HasValue)
                            Assert.True(outcome.Data.Count == nFoundItem.Value);

                        inTransaction.Cancel = true;
                    });
                }
                catch (Exception ex)
                {
                    Assert.True(false, ex.Message);
                }
            }
        }

        private static Tuple<string, string, string, string, string> CreateDataForTestIntoDB(IMdmUnitOfWork uow, string idn, MdmServiceKind serviceKind, string micomdrDtq, string micomdrDte, DateTime dateFrom, DateTime dateTo, bool createM_ICOMDR = true)
        {
            string codute = SampleORM.SampleCODUTE;
            string codmse = SampleORM.SampleCODMSE;
            string src = SampleORM.SampleIDTLT;
            string key3 = "001";
            string key4 = "0001";
            string key6 = "000001";

            string mseDmon = $"{dateFrom.Year}0101";
            string mseDmof = "99999999";
            string uteDtpms = $"{dateFrom.Year}0101";
            string mmuDtpl2g = $"{dateFrom.Year}0101";

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            qb.Append($@"
                            insert into SINFO (IDN) values ('{idn}');
                            insert into UTE (IDN, KUT, KS, CODUTE, KPP, DTPMS, XMB) values ('{idn}', '{key6}', '{serviceKind.GetDbValue()}', '{codute}', '{key3}', '{uteDtpms}', '{MdmPhysicalQuantityRangeKind.Low.GetDbValue()}');
                            insert into CAL (IDN, DTG, DG, FTG, WKD, WKN, NHH, XPF) 
                            select '{idn}' as IDN, DTG, DG, FTG, WKD, WKN, NHH, XPF from CAL where IDN = '0010' and substring(DTG, 1 ,4) in ('{dateFrom.Year}', '{dateTo.Year}')
                            insert into MMU (IDN, KMU, KUT, KSE, DMON, DMOF, CODMSE, DTPL2G, MAM, MOM) values ('{idn}', '{key6}', '{key6}', '{key6}', '{mseDmon}', '{mseDmof}', '{codmse}', '{mmuDtpl2g}', '{SampleORM.SampleMAM}', '{SampleORM.SampleMOM}');
                            insert into MSE (IDN, KSE, KS, CODMSE, FMS, PRT, MAM, MOM) values ('{idn}', '{key6}', '{serviceKind.GetDbValue()}', '{codmse}', 'A', '02', '{SampleORM.SampleMAM}', '{SampleORM.SampleMOM}');
                        ");

            qb.Execute();

            if (createM_ICOMDR)
            {
                CreateM_ILPQRDataForTestIntoDB(uow, idn, key6, src, micomdrDtq, micomdrDte);
            }

            return new Tuple<string, string, string, string, string>(codute, codmse, key3, key4, key6);
        }

        private static void CreateM_ILPQRDataForTestIntoDB(IMdmUnitOfWork uow, string idn, string kse, string src, string micomdrDtq, string micomdrDte)
        {
            CreateM_ICOMDRTableDataForTestIntoDB(uow, "M_ICOMDR", idn, kse, src, micomdrDtq, micomdrDte);
        }

        private static void CreateM_ICOMDRTableDataForTestIntoDB(IMdmUnitOfWork uow, string tableName, string idn, string kse, string src, string micomdrDtq, string micomdrDte)
        {
            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            qb.Append($@"                
                insert into M_ICOMDR(DTC, SRC, IDN, KSE, DTE, FST, GRA, MOD, PRX, PTX, BRX, BTX, DUR, BMK, HESTKT, DTIM)
                values ('{micomdrDtq}', '{src}', '{idn}', '{kse}', '{micomdrDte}'
                , 'K', 'F', 'P', 1, 2, 3, 4, 5, 'V', null, '{micomdrDtq}'); ");

            qb.Execute();
        }
    }
}
