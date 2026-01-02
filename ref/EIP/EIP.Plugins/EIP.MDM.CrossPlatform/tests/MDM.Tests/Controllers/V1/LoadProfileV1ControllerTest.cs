using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operations;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.LoadProfiles.QuarterHour;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Erp.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.LoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.ORM.CFGNEG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPQx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CompanySetting;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.MdmMMeasures;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.QuarterHourLoadProfiles;
using Terranova.EIP.Plugin.MDM.Tests.BL.Services.Mocks;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class LoadProfileV1ControllerTest : MdmNonParallelTester
    {
        [Fact]
        public void LoadProfileV1Controller_SearchMonthlyLPV1()
        {
            using (var uow = DependencyResolverV1.GetMonthlyLoadProfileV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    MMU mmu = SampleORM.CreateSampleUTEMMUMSE(MdmServiceKind.Gas, uow).Item1;
                    //CreateSampleReading(mmu.KSE, uow);

                    WebMonthlyLoadProfileV1Controller controller = new WebMonthlyLoadProfileV1Controller(uow).SetupForTest();
                    var filters = new MonthlyLoadProfileV1Filters() { DeviceSerialNumber = new TrnStringArrayFilter("59030479") };

                    var settings = new TrnSearchSettingsV1().AddProperties(MdmProperty.Id);

                    var result = controller.Search(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, 2019, 1, 2019, 5, filters, settings) as TrnWebApiResult<TrnDtoCollection>;

                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void LoadProfileV1Controller_CreateSampleLoadProfilesExportV1()
        {
            using (var uow = DependencyResolverV1.GetLoadProfileV1UnitOfWork(TestContext))
            {
                LoadProfileV1Controller_TestMdmErpCode_TerranovaReadings(MdmErpCode.TerranovaReadings, uow);
                LoadProfileV1Controller_TestMdmErpCode_TerranovaReadings(MdmErpCode.TerranovaLoadProfile, uow);
            }
        }

        private void LoadProfileV1Controller_TestMdmErpCode_TerranovaReadings(string mdmErpCode, LoadProfileV1UnitOfWork uow)
        {
            uow.Transactional(inTransaction =>
            {
                var mmuutemse = SampleORM.CreateSampleUTEMMUMSE(MdmServiceKind.Electric, uow, "MISABCD", "CODABCD");
                List<MMU> mmuL = new List<MMU>() { mmuutemse.Item1 };

                var sinfo = new SINFO { IDN = mmuutemse.Item1.IDN };
                sinfo = SINFODB.Load(sinfo, uow) ?? SINFODB.Create(sinfo, uow);
                ConfigureDB(mmuutemse.Item1.IDN, uow);
                var qb = uow.CreateQueryBuilder();
                qb.Append($@" update MMU set DMON = '00000000' where IDN = '{mmuutemse.Item1.IDN}' and KMU = '{mmuutemse.Item1.KMU}';
                            insert into UTPAR (IDN, PAR,KUT, DTIN, DTEN, VAS) values ('{mmuutemse.Item1.IDN}', 'TRT', '{mmuutemse.Item1.KUT}', '00000000','99999999', 'ORARIO'); 
                         
                         IF NOT EXISTS (SELECT * FROM PPR WHERE KPP='{mmuutemse.Item2.KPP}' and IDN = '{mmuutemse.Item1.IDN}') BEGIN  insert into PPR (IDN, KPP, DPP, KCOM, FTYPR, FCAT, TTL_TCON) values ('{mmuutemse.Item1.IDN}', '{mmuutemse.Item2.KPP}', 'TEST', '000121','E', 'E', 'B') END
                        
                         IF NOT EXISTS (SELECT * FROM MTM WHERE KTM='{mmuutemse.Item1.KTM}' and IDN = '{mmuutemse.Item1.IDN}') BEGIN   insert into MTM (IDN, KTM, KS, DTM, CODMTM, TTM, XRD,KTE) values ('{mmuutemse.Item1.IDN}', '{mmuutemse.Item1.KTM}', 'E', 'test','GISM', 'E', 'X', '04') END                    
                    ");
                qb.Execute();


                double?[] values = new double?[100];
                for (int i = 0; i < values.Length; i++)
                {
                    values[i] = 3;
                }

                MdmLoadProfileValidityRawData?[] val = new MdmLoadProfileValidityRawData?[100];
                for (int i = 0; i < val.Length; i++)
                {
                    val[i] = MdmLoadProfileValidityRawData.OutageLongerThan1Minute;
                }

                foreach (var mmu in mmuL)
                {
                    M_ELPQ milpq = SampleORM.BuildSampleM_ELPQ("MISABCD", "MISABCD", DateTime.Now.Date.AddDays(-1), MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export,
                     values, val, MdmExternalDataSource.Import, DateTime.Now.Date.AddDays(1));
                    M_ELPQDB.Create(milpq, uow);
                }

                var repoQuarterHour = new QuarterHourLoadProfileV1DbRepository() { UnitOfWork = uow };
                var repoBufQuarterHour = new QuarterHourLoadProfileRawDataV1DbRepository() { UnitOfWork = uow };
                var repoCompanySettings = new CompanySettingV1DbRepository() { UnitOfWork = uow };
                var repoExportQuarterHour = new QuarterHourLoadProfileExportV1DbRepository() { UnitOfWork = uow };
                var wacTerranovaReadings = new TerranovaReadingsV1WebApiClientMock();
                var repoMdmM = new MdmMMeasuresV1Repository(wacTerranovaReadings) { UnitOfWork = uow };

                var svcQuarterHourLoadProfile = new QuarterHourLoadProfileV1Service(repoQuarterHour, repoBufQuarterHour, repoMdmM, repoExportQuarterHour, repoCompanySettings)
                { UnitOfWork = uow };

                svcQuarterHourLoadProfile.WorkFlowManager_PerformInsertIntoProcessingTableAsync(2, 100, CancellationToken.None).Wait();
                svcQuarterHourLoadProfile.WorkFlowManager_PerformPrevalidationBaseAsync(2, 100, CancellationToken.None).Wait();
                svcQuarterHourLoadProfile.WorkFlowManager_PerformImportQuarterHourLoadProfileElaboratedAsync(2, 100, CancellationToken.None).Wait();
                svcQuarterHourLoadProfile.WorkFlowManager_PerformExportQuarterHourLoadProfileElaboratedAsync(2, 100, MdmConstants.DefaultLoadProfileCutOffMinutesThresholdForExport,
                    MdmConstants.DefaultMonthsBackwardSearchForQuarterHourLoadProfileErpNotification, CancellationToken.None).Wait();
                svcQuarterHourLoadProfile.WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(2, 100, new MeasurementAlarmSettingsHelperV1(null, null, null), CancellationToken.None).Wait();
                svcQuarterHourLoadProfile.WorkFlowElaboratedManager_PerfomDeleteProcessedItemsAsync(2, 100, CancellationToken.None).Wait();

                svcQuarterHourLoadProfile.WorkFlowManager_SendQuarterHourLoadProfileToMCDMAsync(1000, 100, CancellationToken.None).Wait();

                svcQuarterHourLoadProfile.WorkFlowManager_SendQuarterHourLoadProfileToMDMMAsync(1000, 100, CancellationToken.None).Wait();

                ErpLoadProfileExportV1Controller controller = new ErpLoadProfileExportV1Controller(uow).SetupForTest();

                MdmServiceKind service = MdmServiceKind.Electric;
                MdmLoadProfileGranularity granularity = MdmLoadProfileGranularity.QuarterHourly;
                LoadProfileExportRequestV1 request = new LoadProfileExportRequestV1()
                {
                    DeviceSerialNumber = new TrnStringArrayFilter() { Value = mmuL.Select(tt => tt.CODMSE).ToList(), Mode = TrnFilterMode.Equal },
                    MeasureType = new TrnEnumFilter<MdmLoadProfileMeasureType>() { Value = MdmLoadProfileMeasureType.Active_Energy_Export, Mode = TrnFilterMode.Equal },
                    Period = new TrnDateTimeFilter() { FromValue = DateTime.Now.AddDays(-31), ToValue = DateTime.Now, Mode = TrnFilterMode.Between },
                    PrevalidationResult = new TrnEnumFilter<MdmLoadProfilePrevalidationResult>() { Value = MdmLoadProfilePrevalidationResult.Ok, Mode = TrnFilterMode.Equal }
                };

                qb = uow.CreateQueryBuilder();
                qb.Append($@"select * from M_ILPQTH");
                var lstM_ILPQTH = qb.Search<M_ILPQTH>();
                Assert.Equal(2, lstM_ILPQTH.Count);

                var result = controller.EnqueueExport(service, granularity, mdmErpCode, request, null) as TrnWebApiResult<OperationInfoV1>;
                HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                Assert.True(result.Content.Data.AffectedItems > 0);

                request.Period = null;
                result = controller.EnqueueExport(service, granularity, mdmErpCode, request, null) as TrnWebApiResult<OperationInfoV1>;
                response = result.ExecuteAsync(CancellationToken.None).Result;

                Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                request.Period = new TrnDateTimeFilter() { FromValue = DateTime.Now.AddDays(-32), ToValue = DateTime.Now, Mode = TrnFilterMode.Between };

                result = controller.EnqueueExport(service, granularity, mdmErpCode, request, null) as TrnWebApiResult<OperationInfoV1>;
                response = result.ExecuteAsync(CancellationToken.None).Result;

                Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

                List<string> wrongSerialNumberItems = new List<string>();
                for (int i = 1; i <= 101; i++)
                    wrongSerialNumberItems.Add($"Items{i}");

                request.Period = null;
                request.DeviceSerialNumber = new TrnStringArrayFilter(wrongSerialNumberItems.ToArray());

                result = controller.EnqueueExport(service, granularity, mdmErpCode, request, null) as TrnWebApiResult<OperationInfoV1>;
                response = result.ExecuteAsync(CancellationToken.None).Result;

                Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

                svcQuarterHourLoadProfile.WorkFlowManager_PerformExportQuarterHourLoadProfileElaboratedAsync(2, 100,
                    MdmConstants.DefaultLoadProfileCutOffMinutesThresholdForExport, MdmConstants.DefaultMonthsBackwardSearchForQuarterHourLoadProfileErpNotification, CancellationToken.None).Wait();

                qb = uow.CreateQueryBuilder();
                qb.Append($@"select * from M_ILPQP");
                var lstM_ILPQP = qb.Search<M_ILPQP>();
                Assert.Empty(lstM_ILPQP);

                qb = uow.CreateQueryBuilder();
                qb.Append($@"select * from M_ILPQT");
                var lstM_ILPQT = qb.Search<M_ILPQT>();
                Assert.Single(lstM_ILPQT);

                svcQuarterHourLoadProfile.WorkFlowManager_SendQuarterHourLoadProfileToMCDMAsync(1000, 100, CancellationToken.None).Wait();
                svcQuarterHourLoadProfile.WorkFlowManager_SendQuarterHourLoadProfileToMDMMAsync(1000, 100, CancellationToken.None).Wait();

                qb = uow.CreateQueryBuilder();
                qb.Append($@"select * from M_ILPQTH");
                lstM_ILPQTH = qb.Search<M_ILPQTH>();
                Assert.Equal(3, lstM_ILPQTH.Count);

                inTransaction.Cancel = true;
            });
        }

        private static void ConfigureDB(string IDN, IMdmUnitOfWork uow)
        {
            foreach (var conn in new string[] { "CON1", "MMAU", "MMMD" })
            {
                var conf = new CFGNEG();
                conf.IDN = IDN;
                conf.PARAM = conn;
                conf.VALPARAM = "X";
                var mod = CFGNEGDB.Load(conf, uow);
                if (mod is null)
                {
                    CFGNEGDB.Create(conf, uow);
                }
            }
        }
    }
}