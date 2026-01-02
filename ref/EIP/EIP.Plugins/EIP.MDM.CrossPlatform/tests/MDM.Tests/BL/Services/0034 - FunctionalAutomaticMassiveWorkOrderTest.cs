using Moq;
using Moq.Protected;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.Massive;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.ORM.CFGNEG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_CAM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_SCFG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CompanySetting;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.MdmMMeasures;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Readings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseMeters;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders.Massive;
using Terranova.EIP.Plugin.MDM.DAL.WebApiClients.TerranovaReadings;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class FunctionalAutomaticMassiveWorkOrderTest : MdmNonParallelTester
    {
        public enum SupplyPointMeterGroupings
        {
            Input,
            Output_Production,
            Output_Exchange,
            All
        }

        [Theory(DisplayName = "0034 - #1: Creation Automatic Work Order")]
        [InlineData(SupplyPointMeterGroupings.Output_Production)]
        [InlineData(SupplyPointMeterGroupings.Output_Exchange)]
        [InlineData(SupplyPointMeterGroupings.Input)]
        [InlineData(SupplyPointMeterGroupings.All)]
        public async Task MassiveWorkForceDataReadingOrderDataSet_ImportAndUpdateAsync(SupplyPointMeterGroupings sign)
        {
            CancellationToken cancellationToken = CancellationToken.None;
            using (var uow = new MdmV1UnitOfWork(TestContext))
                await uow.TransactionalAsync(async inTransaction =>
                 {
                     try
                     {
                         DateTime dateTest = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 26, DateTime.Now.Hour, DateTime.Now.Minute, 0).AddMonths(1);

                         Func<DateTime> getDateTime = () =>
                         {
                             return dateTest;
                         };

                         var service = CreateMockWorkOrderService(uow, getDateTime);
                         var mockWorkOrder = new Mock<T>(new Model.Common.ECDataProvider(), new TUFramework.Logging.LoggerManager()) { CallBase = true };
                         MdmElectricReadingSign? signConfig = null; // used to enable task output or input
                         MdmElectricReadingSign? signReading = null; // used to check massive work force order

                         switch (sign)
                         {
                             case SupplyPointMeterGroupings.Input:
                                 signConfig = signReading = MdmElectricReadingSign.Input;
                                 break;

                             case SupplyPointMeterGroupings.Output_Production:
                                 signConfig = signReading = MdmElectricReadingSign.Output;
                                 break;

                             case SupplyPointMeterGroupings.Output_Exchange:
                                 signConfig = MdmElectricReadingSign.Output;
                                 break;
                         }

                         AutomaticMassiveWorkOrderElectricSettingsV1 configuration = new AutomaticMassiveWorkOrderElectricSettingsV1()
                         {
                             CreationStartDayFromTheEndOfTheMonth = 7,
                             CreationEndDayFromTheEndOfTheMonth = 0,
                             CreationEndTime = new TimeSpan(23, 59, 59),
                             CreationStartTime = new TimeSpan(0, 0, 0),
                             CreationStrategy = Abstractions.V1.Readings.MdmAutomaticMassiveWorkOrderCreationStrategy.CreateUntilExpiration,
                             ExecutionStartDay = 1,
                             ExecutionStartTime = new TimeSpan(0, 0, 0),
                             ExecutionEndDay = 5,
                             ExecutionEndTime = new TimeSpan(23, 59, 59),
                             ExecutionSign = signConfig, 
                             IsEnabled = true,
                         };

                         CleanUpDbTables(uow, "SINFO", "MSE", "MMU", "UTE", "M_CAM", "M_PROC", "M_PROCD", "M_SCFG", "CFGNEG", "PPR", "MTM", "UTZP");
                         CFGNEGDB.Create(new CFGNEG() { IDN = SampleORM.TestIDN, PARAM = MdmSwSettingConstants.ModuleCodeForEnhancedManagementOfMeasurementDataExport, VALPARAM = "X" }, uow);
                         CFGNEGDB.Create(new CFGNEG() { IDN = SampleORM.TestIDN, PARAM = MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem, VALPARAM = "X" }, uow);
                         M_SCFGDB.Create(new M_SCFG()
                         {
                             IDN = SampleORM.TestIDN,
                             PARAM = MdmSwSettingConstants.ParamCodeForAutomaticMassiveWorkOrderConfiguration,
                             VALPARAM = configuration.SerializeAsJson(uow.Context)
                         }, uow);

                         var sinfo = SampleORM.BuildSampleSINFO();
                         sinfo.IDN = SampleORM.TestIDN;
                         sinfo = SINFODB.Create(sinfo, uow);
                         ConfigureTablesBase(sinfo, uow);

                         switch (sign)
                         {
                             case SupplyPointMeterGroupings.Input:
                                 CreatePod_Input(sinfo, "000003", "000003", uow);
                                 break;

                             case SupplyPointMeterGroupings.Output_Production:
                                 CreatePod_Output_Production(sinfo, "000001", "000001", uow);
                                 break;

                             case SupplyPointMeterGroupings.Output_Exchange:
                                 CreatePod_Output_Exchange(sinfo, "000002", "00002", "P00002", "P00002", uow);
                                 break;

                             default:
                                 CreatePod_Input(sinfo, "000003", "000003", uow);
                                 CreatePod_Input(sinfo, "000004", "000004", uow);
                                 CreatePod_Output_Production(sinfo, "000001", "000001", uow);
                                 CreatePod_Output_Production(sinfo, "000005", "000005", uow);
                                 CreatePod_Output_Exchange(sinfo, "000002", "00002", "P00002", "P00002", uow);
                                 CreatePod_Output_Exchange(sinfo, "000006", "00006", "P00006", "P00006", uow);
                                 break;
                         }

                         await service.GenerateAutomaticMassiveWorkOrderAsync(1, cancellationToken);

                         var cams = GetAutomaticMassiveWorkOrder(uow);
                         var totaMassiveWorkOrder = sign == SupplyPointMeterGroupings.All ? 3 : 1;
                         Assert.True(cams.Count == totaMassiveWorkOrder, $"Massive work order should be {totaMassiveWorkOrder}");

                         for (int i = 0; i < cams.Count; i++)
                         {
                             Assert.True(cams[i].FAU == true & !string.IsNullOrEmpty(cams[i].CCFG), "Error on create massive work order");
                             var startExecution = new DateTime(dateTest.Year, dateTest.Month, configuration.ExecutionStartDay.Value,
                                configuration.ExecutionStartTime.Value.Hours, configuration.ExecutionStartTime.Value.Minutes,
                                configuration.ExecutionStartTime.Value.Seconds).AddMonths(1);

                             var endExecution = new DateTime(dateTest.Year, dateTest.Month, configuration.ExecutionEndDay.Value,
                                 configuration.ExecutionEndTime.Value.Hours, configuration.ExecutionEndTime.Value.Minutes,
                                 configuration.ExecutionEndTime.Value.Seconds).AddMonths(1);

                             var dat = cams[i].DAT.TryDeserializeJson<MassiveWorkOrderExternalContentV1>(uow.Context);
                             var content = dat.RequestBaseInfo.Content.Raw.TryDeserializeJson<WorkOrderDataReadingElectricContentV1>(uow.Context);

                             Assert.True(sign == SupplyPointMeterGroupings.All || signReading == content.Sign);

                             if (cams[i].CAMID.EndsWith("P"))
                             {
                                 Assert.True(content.Sign == MdmElectricReadingSign.Input);
                             }
                             else if (cams[i].CAMID.EndsWith("N"))
                             {
                                 Assert.True(content.Sign == MdmElectricReadingSign.Output);
                             }
                             else if (cams[i].CAMID.EndsWith("B"))
                             {
                                 Assert.Null(content.Sign);
                             }

                             Assert.Equal(startExecution, cams[i].DTS);
                             Assert.Equal(endExecution, cams[i].DTE);
                             Assert.True(cams[i].FAU ?? false == true && !string.IsNullOrEmpty(cams[i].CCFG), "Error on create massive work order");
                         }

                         var workOrders = GetWorkOrders(uow);

                         if (sign == SupplyPointMeterGroupings.All)
                         {
                             foreach (var cam in cams)
                             {
                                 Assert.Equal(2, workOrders.Where(t => t.EXTREF == cam.CAMID).Count());
                             }
                         }
                         else
                         {
                             Assert.Single(workOrders);
                             string signValue = "";
                             switch (sign)
                             {
                                 case SupplyPointMeterGroupings.Input:
                                     signValue = "P";
                                     break;

                                 case SupplyPointMeterGroupings.Output_Production:
                                     signValue = "N";
                                     break;

                                 case SupplyPointMeterGroupings.Output_Exchange:
                                     signValue = "B";
                                     break;
                             }

                             Assert.Equal($"CAM_{dateTest.Year}_{dateTest.Month}_{signValue}", workOrders[0].EXTREF);
                         }

                         if (sign != SupplyPointMeterGroupings.All)
                         {
                             // Test First Secondary Massive WorkOrder
                             dateTest = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 27, DateTime.Now.Hour, DateTime.Now.Minute, 0).AddMonths(1);
                             switch (sign)
                             {
                                 case SupplyPointMeterGroupings.Input:
                                     CreatePod_Input(sinfo, "0000U5", "0000M5", uow);
                                     break;

                                 case SupplyPointMeterGroupings.Output_Production:
                                     CreatePod_Output_Production(sinfo, "0000U5", "0000M5", uow);
                                     break;

                                 case SupplyPointMeterGroupings.Output_Exchange:
                                     CreatePod_Output_Exchange(sinfo, "X000U5", "X000M5", "0000U5", "0000M5", uow);
                                     break;

                                 default:

                                     break;
                             }

                             await service.GenerateAutomaticMassiveWorkOrderAsync(1, cancellationToken);

                             dateTest = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 28, DateTime.Now.Hour, DateTime.Now.Minute, 0).AddMonths(1);

                             //Create Second Secondary Massive WorkOrder
                             switch (sign)
                             {
                                 case SupplyPointMeterGroupings.Input:
                                     CreatePod_Input(sinfo, "0000U6", "0000M6", uow);
                                     break;

                                 case SupplyPointMeterGroupings.Output_Production:
                                     CreatePod_Output_Production(sinfo, "0000U6", "0000M6", uow);
                                     break;

                                 case SupplyPointMeterGroupings.Output_Exchange:
                                     CreatePod_Output_Exchange(sinfo, "X000U6", "X000M6", "0000U6", "0000M6", uow);
                                     break;

                                 default:
                                     break;
                             }

                             await service.GenerateAutomaticMassiveWorkOrderAsync(1, cancellationToken);

                             cams = GetAutomaticMassiveWorkOrder(uow);
                             workOrders = GetWorkOrders(uow);
                             string signValue = "";

                             switch (sign)
                             {
                                 case SupplyPointMeterGroupings.Input:
                                     signValue = "P";
                                     break;

                                 case SupplyPointMeterGroupings.Output_Production:
                                     signValue = "N";
                                     break;

                                 case SupplyPointMeterGroupings.Output_Exchange:
                                     signValue = "B";
                                     break;
                             }

                             string camIDMarkerBase = $"CAM_{dateTest.Year}_{dateTest.Month}_{signValue}";
                             var wos = workOrders.Where(t => t.EXTREF == camIDMarkerBase + "_N1").ToList();
                             Assert.Single(wos);
                             Assert.True(wos[0].CODUTE == "0000U5cod");
                             Assert.True(wos[0].CODMSE == "0000M5cod");

                             wos = workOrders.Where(t => t.EXTREF == camIDMarkerBase + "_N2").ToList();
                             Assert.Single(wos);
                             Assert.True(wos[0].CODUTE == "0000U6cod");
                             Assert.True(wos[0].CODMSE == "0000M6cod");

                             Assert.Equal(3, cams.Count);

                             for (int i = 0; i < cams.Count; i++)
                             {
                                 Assert.True(cams[i].FAU == true & !string.IsNullOrEmpty(cams[i].CCFG), "Error on create massive work order");
                                 var startExecution = new DateTime(dateTest.Year, dateTest.Month, configuration.ExecutionStartDay.Value,
                                    configuration.ExecutionStartTime.Value.Hours, configuration.ExecutionStartTime.Value.Minutes,
                                    configuration.ExecutionStartTime.Value.Seconds).AddMonths(1);

                                 var endExecution = new DateTime(dateTest.Year, dateTest.Month, configuration.ExecutionEndDay.Value,
                                     configuration.ExecutionEndTime.Value.Hours, configuration.ExecutionEndTime.Value.Minutes,
                                     configuration.ExecutionEndTime.Value.Seconds).AddMonths(1);

                                 Assert.Equal(startExecution, cams[i].DTS);
                                 Assert.Equal(endExecution, cams[i].DTE);
                                 Assert.True(cams[i].FAU ?? false == true && !string.IsNullOrEmpty(cams[i].CCFG), "Error on create massive work order");
                             }
                         }
                     }
                     catch (Exception ex)
                     {
                         Assert.Fail(ex.Message);
                     }
                     finally
                     {
                         inTransaction.Cancel = true;
                     }
                 });
        }

        [Theory(DisplayName = "0034 - #2: Reiteration Automatic Work Order")]
        [InlineData(SupplyPointMeterGroupings.Output_Production, true)]
        [InlineData(SupplyPointMeterGroupings.Output_Exchange, true)]
        [InlineData(SupplyPointMeterGroupings.Input, true)]
        [InlineData(SupplyPointMeterGroupings.Output_Production, false)]
        [InlineData(SupplyPointMeterGroupings.Output_Exchange, false)]
        [InlineData(SupplyPointMeterGroupings.Input, false)]
        public async Task MassiveWorkForceDataReadingOrderDataSet_ReiterationAsync(SupplyPointMeterGroupings sign, bool enableReiteration)
        {
            CancellationToken cancellationToken = CancellationToken.None;
            using (var uow = new MdmV1UnitOfWork(TestContext))
            using (var swSetting = new SwSettingV1UnitOfWork(uow))
                await uow.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uow, "SINFO", "MSE", "MMU", "UTE", "M_CAM", "M_PROC", "M_PROCD", "M_SCFG", "CFGNEG", "PPR", "MTM", "UTZP");

                        DateTime dateTest = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 26, DateTime.Now.Hour, DateTime.Now.Minute, 0).AddMonths(1);

                        Func<DateTime> getDateTime = () =>
                        {
                            return dateTest;
                        };
                        var service = CreateMockWorkOrderService(uow, getDateTime);

                        var sinfo = SampleORM.BuildSampleSINFO();
                        sinfo.IDN = SampleORM.TestIDN;
                        sinfo = SINFODB.Create(sinfo, uow);
                        ConfigureTablesBase(sinfo, uow);

                        AutomaticMassiveWorkOrderElectricSettingsV1 configuration = new AutomaticMassiveWorkOrderElectricSettingsV1()
                        {
                            CreationStartDayFromTheEndOfTheMonth = 7,
                            CreationEndDayFromTheEndOfTheMonth = 0,
                            CreationEndTime = new TimeSpan(23, 59, 59),
                            CreationStartTime = new TimeSpan(0, 0, 0),
                            CreationStrategy = enableReiteration ? Abstractions.V1.Readings.MdmAutomaticMassiveWorkOrderCreationStrategy.CreateUntilExpiration : null,
                            ExecutionStartDay = 1,
                            ExecutionStartTime = new TimeSpan(0, 0, 0),
                            ExecutionEndDay = 5,
                            ExecutionEndTime = new TimeSpan(23, 59, 59),
                            ExecutionSign = null,
                            IsEnabled = true,
                        };

                        CFGNEGDB.Create(new CFGNEG() { IDN = SampleORM.TestIDN, PARAM = "CON3", VALPARAM = "X" }, uow);
                        CFGNEGDB.Create(new CFGNEG() { IDN = SampleORM.TestIDN, PARAM = "CN60", VALPARAM = "X" }, uow);

                        var outcome = swSetting.SwSettingV1Service.CreateAutomaticMassiveWorkOrderElectricSettingsForApi(sinfo.GetId(uow.Encryptor), configuration, false);

                        switch (sign)
                        {
                            case SupplyPointMeterGroupings.Input:
                                CreatePod_Input(sinfo, "000001", "000001", uow);
                                CreatePod_Input(sinfo, "000002", "000002", uow);
                                CreatePod_Input(sinfo, "000003", "000003", uow);
                                CreatePod_Input(sinfo, "000004", "000004", uow);
                                break;

                            case SupplyPointMeterGroupings.Output_Production:
                                CreatePod_Output_Production(sinfo, "000001", "000001", uow);
                                CreatePod_Output_Production(sinfo, "000002", "000002", uow);
                                CreatePod_Output_Production(sinfo, "000003", "000003", uow);
                                CreatePod_Output_Production(sinfo, "000004", "000004", uow);
                                break;

                            case SupplyPointMeterGroupings.Output_Exchange:
                                CreatePod_Output_Exchange(sinfo, "000001", "000001", "P00001", "P00001", uow);
                                CreatePod_Output_Exchange(sinfo, "000002", "000002", "P00002", "P00002", uow);
                                CreatePod_Output_Exchange(sinfo, "000003", "000003", "P00003", "P00003", uow);
                                CreatePod_Output_Exchange(sinfo, "000004", "000004", "P00004", "P00004", uow);
                                break;
                        }

                        await service.GenerateAutomaticMassiveWorkOrderAsync(1, cancellationToken);

                        switch (sign)
                        {
                            case SupplyPointMeterGroupings.Input:
                                CreatePod_Input(sinfo, "000005", "000005", uow);
                                CreatePod_Input(sinfo, "000006", "000006", uow);
                                break;

                            case SupplyPointMeterGroupings.Output_Production:
                                CreatePod_Output_Production(sinfo, "000005", "000005", uow);
                                CreatePod_Output_Production(sinfo, "000006", "000006", uow);
                                break;

                            case SupplyPointMeterGroupings.Output_Exchange:
                                CreatePod_Output_Exchange(sinfo, "000005", "000005", "P00005", "P00005", uow);
                                CreatePod_Output_Exchange(sinfo, "000006", "000006", "P00006", "P00006", uow);
                                break;
                        }

                        await service.GenerateAutomaticMassiveWorkOrderAsync(1, cancellationToken);
                        await service.ReiterationAutomaticMassiveWorkOrderAsync(1, cancellationToken);

                        //Test new supplypoint meter but i don't create new massive workorder
                        var cams = GetAutomaticMassiveWorkOrder(uow);
                        var workOrders = GetWorkOrders(uow);
                        Assert.Single(cams);
                        Assert.Equal(4, workOrders.Count);

                        //Change day and now i create 2 massive work order and 6 workorder
                        dateTest = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 27, DateTime.Now.Hour, DateTime.Now.Minute, 0).AddMonths(1);

                        await service.GenerateAutomaticMassiveWorkOrderAsync(1, cancellationToken);
                        await service.ReiterationAutomaticMassiveWorkOrderAsync(1, cancellationToken);
                        cams = GetAutomaticMassiveWorkOrder(uow);
                        workOrders = GetWorkOrders(uow);
                        Assert.Equal(2, cams.Count);
                        Assert.Equal(6, workOrders.Count);

                        //Move in execution Period, test Reiteration
                        dateTest = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1, 2, DateTime.Now.Minute, 0).AddMonths(2);

                        await service.GenerateAutomaticMassiveWorkOrderAsync(1, cancellationToken);
                        await service.ReiterationAutomaticMassiveWorkOrderAsync(1, cancellationToken);
                        //check: all processes are in FST = new , in this case the reiteration do not activated
                        cams = GetAutomaticMassiveWorkOrder(uow);
                        workOrders = GetWorkOrders(uow);
                        Assert.Equal(2, cams.Count);
                        Assert.Equal(6, workOrders.Count);

                        var qb = uow.CreateQueryBuilder();
                        qb.AddLine(@$"update top(3) M_PROC set FST = '{MdmWorkOrderStatus.Failed.GetDbValue()}' where FST = '{MdmWorkOrderStatus.New.GetDbValue()}' ");
                        qb.Execute();
                        qb.AddLine(@$"update top(3) M_PROC set FST = '{MdmWorkOrderStatus.Completed.GetDbValue()}' where FST = '{MdmWorkOrderStatus.New.GetDbValue()}' ");
                        qb.Execute();

                        //check: There are processes in FST = failed but the sceduler is already running
                        await service.GenerateAutomaticMassiveWorkOrderAsync(1, cancellationToken);
                        await service.ReiterationAutomaticMassiveWorkOrderAsync(1, cancellationToken);
                        cams = GetAutomaticMassiveWorkOrder(uow);
                        workOrders = GetWorkOrders(uow);
                        Assert.Equal(2, cams.Count);
                        Assert.Equal(6, workOrders.Count);

                        // the scheduler now runs and processes the rows
                        dateTest = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1, 14, DateTime.Now.Minute, 0).AddMonths(2);

                        await service.GenerateAutomaticMassiveWorkOrderAsync(1, cancellationToken);
                        await service.ReiterationAutomaticMassiveWorkOrderAsync(1, cancellationToken);
                        cams = GetAutomaticMassiveWorkOrder(uow);
                        workOrders = GetWorkOrders(uow);
                        Assert.Equal(enableReiteration ? 3 : 2, cams.Count);
                        Assert.Equal(enableReiteration ? 9 : 6, workOrders.Count);

                        var checkFailed = workOrders.Where(t => t.FST == MdmWorkOrderStatus.Failed).ToList();
                        Assert.Equal(3, checkFailed.Count);
                        for (int i = 0; i < checkFailed.Count; i++)
                        {
                            var check = workOrders.Where(tt => tt.CODUTE == checkFailed[i].CODUTE &&
                                                    tt.CODMSE == checkFailed[i].CODMSE &&
                                                    tt.FST == MdmWorkOrderStatus.New).ToList();
                            if (enableReiteration)
                            {
                                Assert.Single(check);
                            }
                            else
                            {
                                Assert.Empty(check);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Assert.Fail(ex.Message);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
        }

        [Theory(DisplayName = "0034 - #3: Test reti mode")]
        [InlineData(true)]
        [InlineData(false)]
        public void MassiveWorkForceDataReadingOrderDataSet_TestRetiMode(bool retiMode)
        {
            CancellationToken cancellationToken = CancellationToken.None;
            using (var swSetting = new SwSettingV1UnitOfWork(TestContext))
                swSetting.Transactional(inTransaction =>
                {
                    CleanUpDbTables(swSetting, "SINFO", "M_SCFG", "CFGNEG");
                    var sinfo = SampleORM.BuildSampleSINFO();
                    sinfo.IDN = SampleORM.TestIDN;
                    sinfo = SINFODB.Create(sinfo, swSetting);

                    CFGNEGDB.Create(new CFGNEG() { IDN = SampleORM.TestIDN, PARAM = "CON3", VALPARAM = "X" }, swSetting);

                    M_SCFGDB.Create(new M_SCFG() { IDN = SampleORM.TestIDN, PARAM = MdmSwSettingConstants.ParamCodeForErpMode, VALPARAM = retiMode ? MdmErpCode.ErpTerranovaReti : MdmErpCode.Tamm }, swSetting);

                    AutomaticMassiveWorkOrderElectricSettingsV1 configuration = new AutomaticMassiveWorkOrderElectricSettingsV1()
                    {
                        CreationStartDayFromTheEndOfTheMonth = 7,
                        CreationEndDayFromTheEndOfTheMonth = 0,
                        CreationEndTime = new TimeSpan(23, 59, 59),
                        CreationStartTime = new TimeSpan(0, 0, 0),
                        CreationStrategy = Abstractions.V1.Readings.MdmAutomaticMassiveWorkOrderCreationStrategy.CreateUntilExpiration,
                        ExecutionStartDay = 1,
                        ExecutionStartTime = new TimeSpan(0, 0, 0),
                        ExecutionEndDay = 5,
                        ExecutionEndTime = new TimeSpan(23, 59, 59),
                        ExecutionSign = null,
                    };
                    try
                    {
                        var outcome = swSetting.SwSettingV1Service.CreateAutomaticMassiveWorkOrderElectricSettingsForApi(sinfo.GetId(swSetting.Encryptor), configuration, true);
                        if (!retiMode)
                        {
                            Assert.Fail("Reti Mode enabled");
                        }
                    }
                    catch (Exception ex)
                    {
                        _ = ex;

                        if (retiMode)
                        {
                            Assert.Fail("Reti Mode enabled");
                        }
                    }

                    try
                    {
                        var outcome = swSetting.SwSettingV1Service.DeleteAutomaticMassiveWorkOrderElectricSettingsForApi(sinfo.GetId(swSetting.Encryptor), true);
                        if (!retiMode)
                        {
                            Assert.Fail("Reti Mode enabled");
                        }
                    }
                    catch (Exception)
                    {
                        if (retiMode)
                        {
                            Assert.Fail("Reti Mode enabled");
                        }
                    }
                    inTransaction.Cancel = true;
                });
        }

        [Theory(DisplayName = "0034 - #4: Get Automatic Work Order statistic")]
        [InlineData(SupplyPointMeterGroupings.Output_Production)]
        [InlineData(SupplyPointMeterGroupings.Output_Exchange)]
        [InlineData(SupplyPointMeterGroupings.Input)]
        [InlineData(SupplyPointMeterGroupings.All)]
        public async Task MassiveWorkForceDataReadingOrderDataSet_RetrieveStatistics(SupplyPointMeterGroupings sign)
        {
            CancellationToken cancellationToken = CancellationToken.None;

            using (var uow = new MdmV1UnitOfWork(TestContext))

                await uow.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        DateTime dateTest = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 26, DateTime.Now.Hour, DateTime.Now.Minute, 0).AddMonths(1);

                        Func<DateTime> getDateTime = () => dateTest;

                        var service = CreateMockWorkOrderService(uow, getDateTime);
                        var mockWorkOrder = new Mock<T>(new Model.Common.ECDataProvider(), new TUFramework.Logging.LoggerManager()) { CallBase = true };

                        MdmElectricReadingSign? signConfig = null;

                        switch (sign)
                        {
                            case SupplyPointMeterGroupings.Input:
                                signConfig = MdmElectricReadingSign.Input;
                                break;

                            case SupplyPointMeterGroupings.Output_Production:
                                signConfig = MdmElectricReadingSign.Output;
                                break;

                            case SupplyPointMeterGroupings.Output_Exchange:
                                signConfig = MdmElectricReadingSign.Output;
                                break;
                        }

                        var configuration = new AutomaticMassiveWorkOrderElectricSettingsV1()
                        {
                            CreationStartDayFromTheEndOfTheMonth = 7,
                            CreationEndDayFromTheEndOfTheMonth = 0,
                            CreationEndTime = new TimeSpan(23, 59, 59),
                            CreationStartTime = new TimeSpan(0, 0, 0),
                            CreationStrategy = MdmAutomaticMassiveWorkOrderCreationStrategy.CreateUntilExpiration,
                            ExecutionStartDay = 1,
                            ExecutionStartTime = new TimeSpan(0, 0, 0),
                            ExecutionEndDay = 5,
                            ExecutionEndTime = new TimeSpan(23, 59, 59),
                            ExecutionSign = signConfig,
                            IsEnabled = true,
                        };

                        CleanUpDbTables(uow, "SINFO", "MSE", "MMU", "UTE", "M_CAM", "M_PROC", "M_PROCD", "M_SCFG", "CFGNEG", "PPR", "MTM", "UTZP");

                        CFGNEGDB.Create(new CFGNEG() { IDN = SampleORM.TestIDN, PARAM = MdmSwSettingConstants.ModuleCodeForEnhancedManagementOfMeasurementDataExport, VALPARAM = "X" }, uow);
                        CFGNEGDB.Create(new CFGNEG() { IDN = SampleORM.TestIDN, PARAM = MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem, VALPARAM = "X" }, uow);
                        M_SCFGDB.Create(new M_SCFG()
                        {
                            IDN = SampleORM.TestIDN,
                            PARAM = MdmSwSettingConstants.ParamCodeForAutomaticMassiveWorkOrderConfiguration,
                            VALPARAM = configuration.SerializeAsJson(uow.Context)
                        }, uow);

                        var sinfo = SampleORM.BuildSampleSINFO();
                        sinfo.IDN = SampleORM.TestIDN;
                        sinfo = SINFODB.Create(sinfo, uow);

                        ConfigureTablesBase(sinfo, uow);

                        switch (sign)
                        {
                            case SupplyPointMeterGroupings.Input:
                                CreatePod_Input(sinfo, "000003", "000003", uow);
                                break;

                            case SupplyPointMeterGroupings.Output_Production:
                                CreatePod_Output_Production(sinfo, "000001", "000001", uow);
                                break;

                            case SupplyPointMeterGroupings.Output_Exchange:
                                CreatePod_Output_Exchange(sinfo, "000002", "00002", "P00002", "P00002", uow);
                                break;

                            default:
                                CreatePod_Input(sinfo, "000003", "000003", uow);
                                CreatePod_Input(sinfo, "000004", "000004", uow);
                                CreatePod_Output_Production(sinfo, "000001", "000001", uow);
                                CreatePod_Output_Production(sinfo, "000005", "000005", uow);
                                CreatePod_Output_Exchange(sinfo, "000002", "00002", "P00002", "P00002", uow);
                                CreatePod_Output_Exchange(sinfo, "000006", "00006", "P00006", "P00006", uow);
                                break;
                        }

                        string companyId = new SINFOKEY { IDN = SampleORM.TestIDN }.GetId(uow.Context.Encryptor);

                        await service.GenerateAutomaticMassiveWorkOrderAsync(1, cancellationToken);

                        List<M_CAM> cams = GetAutomaticMassiveWorkOrder(uow);

                        Assert.NotEmpty(cams);

                        List<M_PROC> procs = GetWorkOrders(uow);

                        Assert.NotEmpty(procs);

                        Func<InternalStatisticsMassiveWorkOrderV1, List<M_PROC>> getProcs = (stat) =>
                        {
                            var dbVal = stat.OperationSign.GetDbValue();
                            var releatedProcs = procs.Where(p => p.EXTREF.EndsWith(dbVal)).ToList();

                            return releatedProcs;
                        };

                        Func<InternalStatisticsMassiveWorkOrderV1, List<M_CAM>> getCam = (stat) =>
                        {
                            var dbVal = stat.OperationSign.GetDbValue();
                            var releatedCam = cams.Where(c => c.CAMID.EndsWith(dbVal)).ToList();

                            return releatedCam;
                        };

                        List<InternalStatisticsMassiveWorkOrderV1> statistics;

                        statistics = service.SearchForAutomaticMassiveWorkOrderStatistics(companyId, dateTest, 1000);

                        statistics.ForEach(statistic =>
                        {
                            Assert.True(statistic.Completed == 0);
                            Assert.True(statistic.Failed == 0);
                            Assert.True(statistic.Working == statistic.Processes);
                            Assert.True(statistic.Campaigns == getCam(statistic).Count());
                            Assert.True(statistic.Processes == getProcs(statistic).Count());
                        });

                        var qb = uow.CreateQueryBuilder();
                        qb.AddLine(@$"update top({procs.Count()}) M_PROC set FST = '{ MdmWorkOrderStatus.Failed.GetDbValue()}' 
                                      where FST = '{MdmWorkOrderStatus.New.GetDbValue()}' ");
                        qb.Execute();

                        statistics = service.SearchForAutomaticMassiveWorkOrderStatistics(companyId, dateTest, 1000);

                        statistics.ForEach(statistic => 
                        {
                            Assert.True(statistic.Completed == 0);
                            Assert.True(statistic.Failed == statistic.Processes);
                            Assert.True(statistic.Working == 0);
                            Assert.True(statistic.Campaigns == getCam(statistic).Count());
                            Assert.True(statistic.Processes == getProcs(statistic).Count());
                        });
                       
                        qb.AddLine(@$"update top({procs.Count()}) M_PROC set FST = '{ MdmWorkOrderStatus.Completed.GetDbValue() }' 
                                      where FST = '{ MdmWorkOrderStatus.Failed.GetDbValue() }' ");
                        qb.Execute();

                        statistics = service.SearchForAutomaticMassiveWorkOrderStatistics(companyId, dateTest, 1000);

                        statistics.ForEach(statistic =>
                        {
                            Assert.True(statistic.Completed == statistic.Processes);
                            Assert.True(statistic.Failed == 0);
                            Assert.True(statistic.Working == 0);
                            Assert.True(statistic.Campaigns == getCam(statistic).Count());
                            Assert.True(statistic.Processes == getProcs(statistic).Count());
                        });
                    }
                    catch (Exception ex)
                    {
                        Assert.Fail(ex.Message);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
        }


        [Theory(DisplayName = "0034 - #5: Reiteration Automatic Work Order with immediatly KO")]
        [InlineData(SupplyPointMeterGroupings.Output_Production)]
        [InlineData(SupplyPointMeterGroupings.Output_Exchange)]
        [InlineData(SupplyPointMeterGroupings.Input)]
        public async Task MassiveWorkForceDataReadingOrderDataSet_TestReiterationWithKOAsync(SupplyPointMeterGroupings sign)
        {
            CancellationToken cancellationToken = CancellationToken.None;
            using (var uow = new MdmV1UnitOfWork(TestContext))
            using (var swSetting = new SwSettingV1UnitOfWork(uow))
                await uow.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uow, "SINFO", "MSE", "MMU", "UTE", "M_CAM", "M_PROC", "M_PROCD", "M_SCFG", "CFGNEG", "PPR", "MTM", "UTZP");

                        DateTime dateTest = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 26, DateTime.Now.Hour, DateTime.Now.Minute, 0).AddMonths(1);

                        Func<DateTime> getDateTime = () =>
                        {
                            return dateTest;
                        };
                        var service = CreateMockWorkOrderService(uow, getDateTime);

                        var sinfo = SampleORM.BuildSampleSINFO();
                        sinfo.IDN = SampleORM.TestIDN;
                        sinfo = SINFODB.Create(sinfo, uow);
                        ConfigureTablesBase(sinfo, uow);

                        AutomaticMassiveWorkOrderElectricSettingsV1 configuration = new AutomaticMassiveWorkOrderElectricSettingsV1()
                        {
                            CreationStartDayFromTheEndOfTheMonth = 7,
                            CreationEndDayFromTheEndOfTheMonth = 0,
                            CreationEndTime = new TimeSpan(23, 59, 59),
                            CreationStartTime = new TimeSpan(0, 0, 0),
                            CreationStrategy = Abstractions.V1.Readings.MdmAutomaticMassiveWorkOrderCreationStrategy.CreateUntilExpiration,
                            ExecutionStartDay = 1,
                            ExecutionStartTime = new TimeSpan(0, 0, 0),
                            ExecutionEndDay = 5,
                            ExecutionEndTime = new TimeSpan(23, 59, 59),
                            ExecutionSign = null,
                            IsEnabled = true,
                        };

                        CFGNEGDB.Create(new CFGNEG() { IDN = SampleORM.TestIDN, PARAM = "CON3", VALPARAM = "X" }, uow);
                        CFGNEGDB.Create(new CFGNEG() { IDN = SampleORM.TestIDN, PARAM = "CN60", VALPARAM = "X" }, uow);

                        var outcome = swSetting.SwSettingV1Service.CreateAutomaticMassiveWorkOrderElectricSettingsForApi(sinfo.GetId(uow.Encryptor), configuration, false);

                        switch (sign)
                        {
                            case SupplyPointMeterGroupings.Input:
                                CreatePod_Input(sinfo, "000001", "000001", uow);
                                CreatePod_Input(sinfo, "000002", "000002", uow);
                                CreatePod_Input(sinfo, "000003", "000003", uow);
                                CreatePod_Input(sinfo, "000004", "000004", uow);
                                CreatePod_Input(sinfo, "000005", "000005", uow);
                                CreatePod_Input(sinfo, "000006", "000006", uow);
                                break;

                            case SupplyPointMeterGroupings.Output_Production:
                                CreatePod_Output_Production(sinfo, "000001", "000001", uow);
                                CreatePod_Output_Production(sinfo, "000002", "000002", uow);
                                CreatePod_Output_Production(sinfo, "000003", "000003", uow);
                                CreatePod_Output_Production(sinfo, "000004", "000004", uow);
                                CreatePod_Output_Production(sinfo, "000005", "000005", uow);
                                CreatePod_Output_Production(sinfo, "000006", "000006", uow);
                                break;

                            case SupplyPointMeterGroupings.Output_Exchange:
                                CreatePod_Output_Exchange(sinfo, "000001", "000001", "P00001", "P00001", uow);
                                CreatePod_Output_Exchange(sinfo, "000002", "000002", "P00002", "P00002", uow);
                                CreatePod_Output_Exchange(sinfo, "000003", "000003", "P00003", "P00003", uow);
                                CreatePod_Output_Exchange(sinfo, "000004", "000004", "P00004", "P00004", uow);
                                CreatePod_Output_Exchange(sinfo, "000005", "000005", "P00005", "P00005", uow);
                                CreatePod_Output_Exchange(sinfo, "000006", "000006", "P00006", "P00006", uow);
                                break;
                        }

                        await service.GenerateAutomaticMassiveWorkOrderAsync(1, cancellationToken);


                        //Move in execution Period, test Reiteration
                        dateTest = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1, 2, DateTime.Now.Minute, 0).AddMonths(2);

                      
                        //check: all processes are in FST = new , in this case the reiteration do not activated
                        var cams = GetAutomaticMassiveWorkOrder(uow);
                        var workOrders = GetWorkOrders(uow);
                        Assert.Single(cams);
                        Assert.Equal(6, workOrders.Count);

                        var qb = uow.CreateQueryBuilder();
                        qb.AddLine(@$"update top(3) M_PROC set FST = '{MdmWorkOrderStatus.Failed.GetDbValue()}' where FST = '{MdmWorkOrderStatus.New.GetDbValue()}' ");
                        qb.Execute();
                        qb.AddLine(@$"update top(1) M_PROC set FST = '{MdmWorkOrderStatus.Failed.GetDbValue()}', UCD='99991001000000' where FST = '{MdmWorkOrderStatus.New.GetDbValue()}' ");
                        qb.Execute();
                        qb.AddLine(@$"update M_PROC set FST = '{MdmWorkOrderStatus.Completed.GetDbValue()}' where FST = '{MdmWorkOrderStatus.New.GetDbValue()}' ");
                        qb.Execute();
                      

             
                        // the scheduler now runs and processes the rows
                        dateTest = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1, 8, DateTime.Now.Minute, 0).AddMonths(2);

                        await service.GenerateAutomaticMassiveWorkOrderAsync(1, cancellationToken);
                        await service.ReiterationAutomaticMassiveWorkOrderAsync(1, cancellationToken);
                        cams = GetAutomaticMassiveWorkOrder(uow);
                        workOrders = GetWorkOrders(uow);
                        Assert.Equal(2, cams.Count);
                        Assert.Equal(9, workOrders.Count);

                        
                        var checkFailed = workOrders.Where(t => t.FST == MdmWorkOrderStatus.Failed).ToList();
                        Assert.Equal(4, checkFailed.Count);
                        for (int i = 0; i < checkFailed.Count; i++)
                        {
                            var check = workOrders.Where(tt => tt.CODUTE == checkFailed[i].CODUTE &&
                                                    tt.CODMSE == checkFailed[i].CODMSE &&
                                                    ((tt.FST == MdmWorkOrderStatus.New & tt.UCD.Year != 9999) | (tt.FST == MdmWorkOrderStatus.Failed & tt.UCD.Year == 9999))).ToList();
                                Assert.Single(check);
                        }
                    }
                    catch (Exception ex)
                    {
                        Assert.Fail(ex.Message);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
        }




        //    public bool IsRetiErpMode(string companyId)
        //{
        //    var erpCode = LoadCompanySwSetting(companyId, MdmSwSettingConstants.ParamCodeForErpMode);

        //    bool isReti = erpCode.IsNullOrEmpty() || erpCode == MdmErpCode.ErpTerranovaReti;
        //    return isReti;
        //}
        private WorkOrderV1Service CreateMockWorkOrderService(IMdmUnitOfWork uow, Func<DateTime> testDate)
        {
            var repoWorkOrder = new WorkOrderV1DbRepository() { UnitOfWork = uow };
            var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
            var repoMassiveWorkOrder = new MassiveWorkOrderV1DbRepository() { UnitOfWork = uow };
            var repoReadingRawData = new ReadingRawDataV1DBRepository() { UnitOfWork = uow };
            var repoReading = new ReadingV1DbRepository() { UnitOfWork = uow };
            var repoLoadProfiles = new LoadProfileV1DbRepository() { UnitOfWork = uow };
            var repoTammMobileWorkOrders = new TammMobileWorkOrderV1Repository() { UnitOfWork = uow };
            var wacTerranovaReadings = new TerranovaReadingsV1WebApiClient();
            var repoMdmM = new MdmMMeasuresV1Repository(wacTerranovaReadings) { UnitOfWork = uow };
            var repoWorkOrderLog = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
            var repoCompanySettings = new CompanySettingV1DbRepository() { UnitOfWork = uow };
            var repoWarehouseMeters = new WarehouseMeterV1DbRepository() { UnitOfWork = uow };
            var repoSupplyPointMeters = new SupplyPointMeterV1DbRepository() { UnitOfWork = uow };
            var repoSupplyPoints = new SupplyPointV1DbRepository() { UnitOfWork = uow };
            var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = uow };
            var repoEnelTwoBeatXml = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };
            var repoPlugins = new HesPluginV1DbRepository() { UnitOfWork = uow };
            var repoBufferedCommands = new CommandRawDataV1DbRepository() { UnitOfWork = uow };
            var repoDeviceFirmware = new DeviceFirmwareV1DbRepository() { UnitOfWork = uow };
            var repoSwModuleActivationInfo = new SwModuleActivationInfoV1DbRepository() { UnitOfWork = uow };
            var repoWorkForceOrders = new WorkForceOrdersV1DbRepository() { UnitOfWork = uow };
            var repoSwSettings = new SwSettingV1DbRepository() { UnitOfWork = uow };
            var repoEnelTwoBeatSecurity = new EnelTwoBeatV1SecurityMaterialRepository() { UnitOfWork = uow };
            var repoStandardHesIntegrationXml = new StandardHesIntegrationV1XmlRepository() { UnitOfWork = uow };

            var mock = new Mock<WorkOrderV1Service>(repoWorkOrder, repoWorkOrderLog, repoCommands, repoMassiveWorkOrder, repoReadingRawData, repoReading, repoLoadProfiles, repoTammMobileWorkOrders, repoMdmM, repoCompanySettings, repoWarehouseMeters, repoSupplyPointMeters, repoSupplyPoints, repoCompanies, repoEnelTwoBeatXml, repoPlugins, repoBufferedCommands, repoDeviceFirmware, repoSwModuleActivationInfo, repoWorkForceOrders, repoSwSettings, repoEnelTwoBeatSecurity, repoStandardHesIntegrationXml) { CallBase = true };

            mock.Protected().Setup<DateTime>("GetDatetimeNow").Returns(() => testDate());
            var service = mock.Object;

            service.UnitOfWork = uow;
            return service;
        }

        private void ConfigureTablesBase(SINFO sinfo, MdmV1UnitOfWork uow)
        {
            var qb = uow.CreateQueryBuilder();
            qb.AddLine(@$"insert into PPR(IDN, KPP, DPP, KCOM, FTYPR, FCAT, TTL_TCON) values('{sinfo.IDN}', '012', 'TEST', '000121', 'E', 'P', 'B');");
            qb.AddLine(@$"insert into PPR(IDN, KPP, DPP, KCOM, FTYPR, FCAT, TTL_TCON) values('{sinfo.IDN}', '014', 'TEST', '000121', 'E', 'C', 'B');");
            qb.AddLine(@$"insert into PPR(IDN, KPP, DPP, KCOM, FTYPR, FCAT, TTL_TCON) values('{sinfo.IDN}', '016', 'TEST', '000121', 'E', 'E', 'B');");
            qb.AddLine(@$"insert into MTM(IDN, KTM, KS, DTM, CODMTM, TTM, XRD, KTE) values('{sinfo.IDN}', '01', 'E', 'test', null, 'E', 'X', '01');");

            qb.Execute();
        }

        private void CreatePod_Input(SINFO sinfo, string kut, string kse, MdmV1UnitOfWork uow)
        {
            var uteSample = SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN);
            uteSample.KUT = kut;
            uteSample.CODUTE = kut + "cod";
            uteSample.KST = "000121";
            uteSample.KCOM = "000121";
            uteSample.KPP = "016";
            var ute = Create(uteSample, uow);

            var mseSample = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
            mseSample.KSE = kse;
            mseSample.CODMSE = kse + "cod";
            var mse = Create(mseSample, uow);
            MMU sampleMMU = SampleORM.CreateSampleMMU(ute, mse, uow);
            var qb = uow.CreateQueryBuilder();
            qb.Append($@"insert into UTPAR (IDN, PAR,KUT, DTIN, DTEN, VAS) values ('{sinfo.IDN}', 'GRP', '{kut}', '00000000','99999999', 'ORARIO');");
            qb.Execute();
        }

        private void CreatePod_Output_Production(SINFO sinfo, string kut, string kse, MdmV1UnitOfWork uow)
        {
            var uteSample = SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN);
            uteSample.KUT = kut;
            uteSample.CODUTE = kut + "cod";
            uteSample.KST = "000121";
            uteSample.KCOM = "000121";
            uteSample.KPP = "012";
            var ute = Create(uteSample, uow);

            var mseSample = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
            mseSample.KSE = kse;
            mseSample.CODMSE = kse + "cod";
            var mse = Create(mseSample, uow);
            MMU sampleMMU = SampleORM.CreateSampleMMU(ute, mse, uow);

            var qb = uow.CreateQueryBuilder();
            qb.AddLine(@$"insert into UTZP (IDN,KZP,KUZ,KUT,DZPI,DZPE,PWN,PWI) values ('{sinfo.IDN}', '{ute.KUT}', '{ute.KUT}', '{ute.KUT}', '00000000', '99999999', 0, 0)");
            qb.AddLine($@"insert into UTPAR (IDN, PAR,KUT, DTIN, DTEN, VAS) values ('{sinfo.IDN}', 'GRP', '{kut}', '00000000','99999999', 'ORARIO');");
            qb.Execute();
        }

        private void CreatePod_Output_Exchange(SINFO sinfo, string kut, string kse, string kutp, string ksep, MdmV1UnitOfWork uow)
        {
            var uteSample = SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN);
            uteSample.KUT = kut;
            uteSample.CODUTE = kut + "cod";
            uteSample.KUTP = kutp;
            uteSample.KST = "000121";
            uteSample.KCOM = "000121";
            uteSample.KPP = "014";
            var ute1 = Create(uteSample, uow);

            var uteSample2 = SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN);
            uteSample2.KUT = kutp;
            uteSample2.CODUTE = kutp + "cod";
            uteSample2.KST = "000121";
            uteSample2.KCOM = "000121";
            uteSample2.KPP = "016";
            var ute2 = Create(uteSample2, uow);

            var mseSample = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
            mseSample.KSE = kse;
            mseSample.CODMSE = kse + "cod";
            var mse1 = Create(mseSample, uow);
            var mseSample2 = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
            mseSample2.KSE = ksep;
            mseSample2.CODMSE = ksep + "cod";
            var mse2 = Create(mseSample2, uow);
            MMU sampleMMU1 = SampleORM.CreateSampleMMU(ute1, mse1, uow);
            MMU sampleMMU2 = SampleORM.CreateSampleMMU(ute2, mse2, uow);

            var qb = uow.CreateQueryBuilder();
            qb.AddLine(@$"insert into UTZ (IDN, KUZ, KUT, DZON, DZOF, RPF) values ('{sinfo.IDN}', '{ute1.KUT}', '{ute1.KUT}', '00000000', '99999999', 'P')");
            qb.AddLine(@$"insert into UTZ (IDN, KUZ, KUT, DZON, DZOF, RPF) values ('{sinfo.IDN}', '{ute2.KUT}', '{ute2.KUT}', '00000000', '99999999', 'P')");
            qb.AddLine($@"insert into UTPAR (IDN, PAR,KUT, DTIN, DTEN, VAS) values ('{sinfo.IDN}', 'GRP', '{ute1.KUT}', '00000000','99999999', 'ORARIO'); ");
            qb.AddLine($@"insert into UTPAR (IDN, PAR,KUT, DTIN, DTEN, VAS) values ('{sinfo.IDN}', 'GRP', '{ute2.KUT}', '00000000','99999999', 'ORARIO'); ");
            qb.Execute();
        }

        private List<M_CAM> GetAutomaticMassiveWorkOrder(MdmV1UnitOfWork uow)
        {
            var qb = uow.CreateQueryBuilder();
            qb.AddLine(@$"select * from M_CAM;");
            return qb.Search<M_CAM>();
        }

        private List<M_PROC> GetWorkOrders(MdmV1UnitOfWork uow)
        {
            var qb = uow.CreateQueryBuilder();
            qb.AddLine(@$"select * from M_PROC;");
            return qb.Search<M_PROC>();
        }
    }
}