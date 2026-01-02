using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Erp.SupplyPoints;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_IUTD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointData;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwSettings;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class ErpSupplyPointTariffConfigurationV1ControllerTest : MdmNonParallelTester
    {
        [Fact]
        public void ErpSupplyPointTariffConfigurationLoad()
        {
            using (var uow = DependencyResolverV1.GetSupplyPointDataV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_IUTD");
                    CleanUpDbTables(uow, "UTE");

                    var repoSwSetting = new SwSettingV1DbRepository() { UnitOfWork = uow };
                    ErpSupplyPointTariffConfigurationV1Controller controller = new ErpSupplyPointTariffConfigurationV1Controller(uow).SetupForTest();

                    Func<UTE, UTE> createUTE = (ute) =>
                    {
                        return UTEDB.Create(ute, uow);
                    };

                    Action<bool?, SupplyPointTariffConfigurationPeriod> validateWrongRequest = (bidirectionaly, period) =>
                    {
                        var resultLoad = controller.Load(MdmServiceKind.Electric, null, period, bidirectionaly, new TrnSearchSettingsV1()) as TrnWebApiResult<TrnDto>;
                        HttpResponseMessage response = resultLoad.ExecuteAsync(CancellationToken.None).Result;
                        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
                        Assert.True(resultLoad.Content == null);
                    };

                    Func<string, bool?, TrnSearchSettingsV1, SupplyPointTariffConfigurationPeriod, SupplyPointTariffConfigurationV1> loadTariffConfiguration = (supplyPointCode, bidirectionaly, searchSettings, period) =>
                    {
                        var loadSettings = searchSettings ?? new TrnSearchSettingsV1();
                        var resultLoad = controller.Load(MdmServiceKind.Electric, supplyPointCode, period, bidirectionaly, loadSettings) as TrnWebApiResult<TrnDto>;
                        HttpResponseMessage response = resultLoad.ExecuteAsync(CancellationToken.None).Result;
                        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                        SupplyPointTariffConfigurationV1 loadedItem = resultLoad.Content?.Data.ConvertTo<SupplyPointTariffConfigurationV1>();
                        return loadedItem;
                    };

                    Func<IWeekTariffConfigurationV1, DateTime, string, string, M_IUTD> createUteTariffConfiguration = (weekConf, acquisitionDate, idn, kut) =>
                    {
                        M_IUTD tariffConfiguration = SampleORM.BuildSampleTariffConfigurationsM_IUTD(acquisitionDate, uow.Context, idn, kut, SampleORM.SampleKSE, weekConf);
                        M_IUTD createdTariffConfiguration = M_IUTDDB.Create(tariffConfiguration, uow);
                        return createdTariffConfiguration;
                    };

                    Func<M_IUTD, string, SupplyPointTariffConfigurationV1> map = (m_iutd, codute) =>
                     {
                         var mappedTariffConfiguration = SupplyPointDataV1MappingHelper.MapSupplyPointTariffConfigurationV1(m_iutd, codute, uow.Context);
                         return mappedTariffConfiguration;
                     };

                    Action<SupplyPointTariffConfigurationV1, string, SupplyPointTariffConfigurationPeriod, bool?> loadAndValidate = (expected, supplyPointCode, period, bidirectionality) =>
                    {
                        var resultItem = loadTariffConfiguration(supplyPointCode, bidirectionality, null, period);
                        AssertObjectsEqual(resultItem, expected);
                    };

                    Action<string, string, string, List<DayTariffConfigurationV1>> setDefaultCompanySettings = (idn, bidirectionalTariffCode, unidirectionalTariffCode, tariffConfigurations) =>
                    {
                        var cmdSettings = new DefaultWorkOrderCommandSettingsV1()
                        {
                            TariffConfigurations = tariffConfigurations,
                            UnidirectionalSupplyTariffCode = unidirectionalTariffCode,
                            BidirectionalSupplyTariffCode = bidirectionalTariffCode,
                        };

                        repoSwSetting.Create(new SINFOKEY() { IDN = idn }.GetId(uow.Encryptor), cmdSettings);
                    };

                    DateTime acquisitionDate = DateTime.Now;
                    string idn = SampleORM.SampleIDN;
                    string coduteA = "0123456789111111";
                    string coduteB = "0123456789123456";

                    var weekTariffConfiguration_A_Old = new SupplyPointTariffConfigurationV1()
                    {
                        SupplyPointCode = coduteA,
                        TariffCode = "AOLD",
                        TariffConfigurations = new DayTariffConfigurationV1[] { new DayTariffConfigurationV1 { Day = MdmTariffDay.Monday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1 { Code = "AOLD1", EndTime = new TimeSpan(10, 0, 0) } }.ToList() } }.ToList(),
                    };
                    var weekTariffConfiguration_A_Previous = new SupplyPointTariffConfigurationV1()
                    {
                        SupplyPointCode = coduteA,
                        TariffCode = "APREV",
                        TariffConfigurations = new DayTariffConfigurationV1[] { new DayTariffConfigurationV1 { Day = MdmTariffDay.Tuesday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1 { Code = "APREV1", EndTime = new TimeSpan(11, 0, 0) } }.ToList() } }.ToList(),
                    };
                    var weekTariffConfiguration_A_Current = new SupplyPointTariffConfigurationV1()
                    {
                        SupplyPointCode = coduteA,
                        TariffCode = "ACURR",
                        TariffConfigurations = new DayTariffConfigurationV1[] { new DayTariffConfigurationV1 { Day = MdmTariffDay.Wednesday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1 { Code = "ACURR1", EndTime = new TimeSpan(12, 0, 0) } }.ToList() } }.ToList(),
                    };

                    var weekTariffConfiguration_B_Old = new SupplyPointTariffConfigurationV1()
                    {
                        SupplyPointCode = coduteB,
                        TariffCode = "BOLD",
                        TariffConfigurations = new DayTariffConfigurationV1[] { new DayTariffConfigurationV1 { Day = MdmTariffDay.Thursday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1 { Code = "BOLD1", EndTime = new TimeSpan(13, 0, 0) } }.ToList() } }.ToList(),
                    };
                    var weekTariffConfiguration_B_Previous = new SupplyPointTariffConfigurationV1()
                    {
                        SupplyPointCode = coduteB,
                        TariffCode = "BPREV",
                        TariffConfigurations = new DayTariffConfigurationV1[] { new DayTariffConfigurationV1 { Day = MdmTariffDay.Friday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1 { Code = "BPREV1", EndTime = new TimeSpan(14, 0, 0) } }.ToList() } }.ToList(),
                    };
                    var weekTariffConfiguration_B_Current = new SupplyPointTariffConfigurationV1()
                    {
                        SupplyPointCode = coduteB,
                        TariffCode = "BCURR",
                        TariffConfigurations = new DayTariffConfigurationV1[] { new DayTariffConfigurationV1 { Day = MdmTariffDay.Saturday, Configurations = new TariffConfigurationV1[] { new TariffConfigurationV1 { Code = "BCURR1", EndTime = new TimeSpan(15, 0, 0) } }.ToList() } }.ToList(),
                    };

                    UTE ute_A = createUTE(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, idn, coduteA));
                    M_IUTD createdMiutd_A_Old = createUteTariffConfiguration(weekTariffConfiguration_A_Old, acquisitionDate.AddDays(-2), ute_A.IDN, ute_A.KUT);
                    M_IUTD createdMiutd_A_Previous = createUteTariffConfiguration(weekTariffConfiguration_A_Previous, acquisitionDate.AddDays(-1), ute_A.IDN, ute_A.KUT);
                    M_IUTD createdMiutd_A_Current = createUteTariffConfiguration(weekTariffConfiguration_A_Current, acquisitionDate, ute_A.IDN, ute_A.KUT);

                    UTE ute_B = createUTE(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, idn, coduteB));
                    M_IUTD createdMiutd_B_Old = createUteTariffConfiguration(weekTariffConfiguration_B_Old, acquisitionDate.AddDays(-2), ute_B.IDN, ute_B.KUT);
                    M_IUTD createdMiutd_B_Previous = createUteTariffConfiguration(weekTariffConfiguration_B_Previous, acquisitionDate.AddDays(-1), ute_B.IDN, ute_B.KUT);
                    M_IUTD createdMiutd_B_Current = createUteTariffConfiguration(weekTariffConfiguration_B_Current, acquisitionDate, ute_B.IDN, ute_B.KUT);

                    var unidirectionalDefaultTariffConfiguration = new WeekTariffConfigurationV1()
                    {
                        TariffCode = "UNIDIR",
                    };

                    var bidirectionalDefaultTariffConfiguration = new WeekTariffConfigurationV1()
                    {
                        TariffCode = "BIDIR",
                    };

                    setDefaultCompanySettings(idn, bidirectionalDefaultTariffConfiguration.TariffCode, unidirectionalDefaultTariffConfiguration.TariffCode, BuildSampleDayTariffConfigurations(true));

                    loadAndValidate(weekTariffConfiguration_A_Previous, coduteA, SupplyPointTariffConfigurationPeriod.Previous, true);
                    loadAndValidate(weekTariffConfiguration_A_Current, coduteA, SupplyPointTariffConfigurationPeriod.Current, true);
                    loadAndValidate(weekTariffConfiguration_A_Previous, coduteA, SupplyPointTariffConfigurationPeriod.Previous, false);
                    loadAndValidate(weekTariffConfiguration_A_Current, coduteA, SupplyPointTariffConfigurationPeriod.Current, false);
                    loadAndValidate(weekTariffConfiguration_A_Previous, coduteA, SupplyPointTariffConfigurationPeriod.Previous, null);
                    loadAndValidate(weekTariffConfiguration_A_Current, coduteA, SupplyPointTariffConfigurationPeriod.Current, null);

                    loadAndValidate(weekTariffConfiguration_B_Previous, coduteB, SupplyPointTariffConfigurationPeriod.Previous, true);
                    loadAndValidate(weekTariffConfiguration_B_Current, coduteB, SupplyPointTariffConfigurationPeriod.Current, true);
                    loadAndValidate(weekTariffConfiguration_B_Previous, coduteB, SupplyPointTariffConfigurationPeriod.Previous, false);
                    loadAndValidate(weekTariffConfiguration_B_Current, coduteB, SupplyPointTariffConfigurationPeriod.Current, false);
                    loadAndValidate(weekTariffConfiguration_B_Previous, coduteB, SupplyPointTariffConfigurationPeriod.Previous, null);
                    loadAndValidate(weekTariffConfiguration_B_Current, coduteB, SupplyPointTariffConfigurationPeriod.Current, null);

                    CleanUpDbTables(uow, "M_IUTD");

                    loadAndValidate(new SupplyPointTariffConfigurationV1 { SupplyPointCode = coduteA, TariffCode = bidirectionalDefaultTariffConfiguration.TariffCode }, coduteA, SupplyPointTariffConfigurationPeriod.Previous, true);
                    loadAndValidate(new SupplyPointTariffConfigurationV1 { SupplyPointCode = coduteA, TariffCode = bidirectionalDefaultTariffConfiguration.TariffCode }, coduteA, SupplyPointTariffConfigurationPeriod.Current, true);

                    loadAndValidate(new SupplyPointTariffConfigurationV1 { SupplyPointCode = coduteA, TariffCode = unidirectionalDefaultTariffConfiguration.TariffCode }, coduteA, SupplyPointTariffConfigurationPeriod.Previous, false);
                    loadAndValidate(new SupplyPointTariffConfigurationV1 { SupplyPointCode = coduteA, TariffCode = unidirectionalDefaultTariffConfiguration.TariffCode }, coduteA, SupplyPointTariffConfigurationPeriod.Current, false);

                    loadAndValidate(new SupplyPointTariffConfigurationV1 { SupplyPointCode = coduteB, TariffCode = bidirectionalDefaultTariffConfiguration.TariffCode }, coduteB, SupplyPointTariffConfigurationPeriod.Previous, true);
                    loadAndValidate(new SupplyPointTariffConfigurationV1 { SupplyPointCode = coduteB, TariffCode = bidirectionalDefaultTariffConfiguration.TariffCode }, coduteB, SupplyPointTariffConfigurationPeriod.Current, true);

                    loadAndValidate(new SupplyPointTariffConfigurationV1 { SupplyPointCode = coduteB, TariffCode = unidirectionalDefaultTariffConfiguration.TariffCode }, coduteB, SupplyPointTariffConfigurationPeriod.Previous, false);
                    loadAndValidate(new SupplyPointTariffConfigurationV1 { SupplyPointCode = coduteB, TariffCode = unidirectionalDefaultTariffConfiguration.TariffCode }, coduteB, SupplyPointTariffConfigurationPeriod.Current, false);

                    loadAndValidate(new SupplyPointTariffConfigurationV1 { }, coduteA, SupplyPointTariffConfigurationPeriod.Previous, null);
                    loadAndValidate(new SupplyPointTariffConfigurationV1 { }, coduteA, SupplyPointTariffConfigurationPeriod.Current, null);
                    loadAndValidate(new SupplyPointTariffConfigurationV1 { }, coduteB, SupplyPointTariffConfigurationPeriod.Previous, null);
                    loadAndValidate(new SupplyPointTariffConfigurationV1 { }, coduteB, SupplyPointTariffConfigurationPeriod.Current, null);

                    validateWrongRequest(null, SupplyPointTariffConfigurationPeriod.Previous);
                    validateWrongRequest(null, SupplyPointTariffConfigurationPeriod.Current);
                    validateWrongRequest(true, SupplyPointTariffConfigurationPeriod.Previous);
                    validateWrongRequest(false, SupplyPointTariffConfigurationPeriod.Current);

                    CleanUpDbTables(uow, "CFGNEG");

                    loadAndValidate(new SupplyPointTariffConfigurationV1 { SupplyPointCode = coduteA }, coduteA, SupplyPointTariffConfigurationPeriod.Previous, true);
                    loadAndValidate(new SupplyPointTariffConfigurationV1 { SupplyPointCode = coduteA }, coduteA, SupplyPointTariffConfigurationPeriod.Previous, false);
                    loadAndValidate(new SupplyPointTariffConfigurationV1 { SupplyPointCode = coduteB }, coduteB, SupplyPointTariffConfigurationPeriod.Previous, true);
                    loadAndValidate(new SupplyPointTariffConfigurationV1 { SupplyPointCode = coduteB }, coduteB, SupplyPointTariffConfigurationPeriod.Previous, false);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}
