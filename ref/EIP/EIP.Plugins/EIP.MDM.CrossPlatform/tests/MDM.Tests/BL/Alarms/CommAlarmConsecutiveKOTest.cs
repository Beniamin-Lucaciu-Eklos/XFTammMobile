using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Alarms;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xALMx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Alarm;
using Terranova.EIP.Plugin.MDM.Tests.Performances;
using Terranova.WebApi.Data;
using TUFramework.TerranovaORM;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Alarms
{
    [Collection(NonParallelCollection)]
    public class CommAlarmConsecutiveKOTest : MdmNonParallelTester
    {
        [Theory]
        [InlineData(true, true)]
        [InlineData(false, true)]
        [InlineData(true, false)]
        [InlineData(false, false)]
        public async Task OnlyOK_Test(bool isAlarmActive, bool isAlarmEnabled)
        {
            CancellationToken cancellationToken = CancellationToken.None;
            using (var uow = DependencyResolverV1.GetAlarmV1UnitOfWork(TestContext))
            using (var uowAlarmSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uow))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uow, "MSE", "M_ICOMDA", "M_SCFG", "M_ALM", "M_ALMO", "M_ALMS", "M_ALMP");

                        ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                        var repoAlarm = new AlarmV1DbRepository() { UnitOfWork = uow };
                        var settingService = new AlarmSettingsV1Service() { UnitOfWork = uow };

                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);
                        var companyId = sinfo.GetId(uow.Encryptor);

                        var now = DateTime.Now;
                        var nComms = 3;
                        var severity = MdmAlarmSeverity.Medium;
                        uint threshold = 5;
                        StressTestsHelper.FillDbWithMeterData(MdmServiceKind.Electric, 2, uow);

                        var settingsDto = new DeviceAlarmElectricSettingsV1()
                        {
                            Communications = new CommunicationsAlarmElectricSettingsV1()
                            {
                                DaysOfToleranceAfterInstallation = 10,
                                FailedDeviceCommunications = new FailedDeviceCommunicationsAlarmSettingsV1()
                                {
                                    IsEnabled = isAlarmEnabled,
                                    Severity = severity,
                                    CounterThreshold = threshold
                                }
                            }
                        };
                        settingService.UpdateDeviceAlarmElectricSettings(companyId, settingsDto);

                        var mseItems = MSEDB.Search(null, null, null, 0, uow);

                        if (isAlarmActive)
                        {
                            // old alarm on device 0
                            var commAlarm = new InternalDataForAlarmProcessingBaseInfoV1()
                            {
                                Timestamp = now.AddDays(-100),
                                CompanyId = sinfo.GetId(uow.Encryptor),
                                WarehouseDeviceId = (new MSEKEY() { IDN = mseItems[0].IDN, KSE = mseItems[0].KSE }).GetId(uow.Encryptor),
                                AlarmValue = MdmAlarmValue.FailedDeviceCommunications,
                            };
                            var furtherInfo = new InternalConsecutiveKOAlarmFurtherInfoV1() { ConsecutiveKOs = 100 };
                            var alarmBaseInfo = new InternalDataForAlarmBaseInfoV1()
                            {
                                Category = MdmAlarmCategory.Communications,
                                AlarmSource = MdmAlarmSource.Device,
                                AlarmType = MdmAlarmType.NotDefined,
                                Severity = MdmAlarmSeverity.Medium,
                                CurrentConfig = "testConfig"
                            };
                            repoAlarm.CreateAlarm(commAlarm, furtherInfo, alarmBaseInfo);

                            // new alarm on device 1
                            commAlarm = new InternalDataForAlarmProcessingBaseInfoV1()
                            {
                                Timestamp = now.AddDays(-1),
                                CompanyId = sinfo.GetId(uow.Encryptor),
                                WarehouseDeviceId = (new MSEKEY() { IDN = mseItems[1].IDN, KSE = mseItems[1].KSE }).GetId(uow.Encryptor),
                                AlarmValue = MdmAlarmValue.FailedDeviceCommunications,
                            };
                            furtherInfo = new InternalConsecutiveKOAlarmFurtherInfoV1() { ConsecutiveKOs = 3 };
                            repoAlarm.CreateAlarm(commAlarm, furtherInfo, alarmBaseInfo);
                        }

                        var icomdaItems = new List<M_ICOMDA>();
                        for (var nComm = 0; nComm < nComms; nComm++)
                        {
                            // communication after the alarm of device 0
                            var icomda = new M_ICOMDA();
                            icomda.DTS = now.AddDays(-nComm - 10);
                            icomda.DC = icomda.DTS.ToString("yyyyMMdd");
                            icomda.TC = icomda.DTS.ToString("HHmmss");
                            icomda.SRC = mseItems[0].CODMSE;
                            icomda.IDN = mseItems[0].IDN;
                            icomda.DTE = icomda.DTS;
                            icomda.KSE = mseItems[0].KSE;
                            icomda.FSTC = MdmDeviceCommunicationResult.Success;
                            icomda.MOD = MdmDeviceCommunicationMode.Primary;
                            icomda.UCD = now.AddDays(-1);
                            icomdaItems.Add(icomda);

                            // communication before the alarm of device 1
                            icomda = new M_ICOMDA();
                            icomda.DTS = now.AddDays(-nComm - 10);
                            icomda.DC = icomda.DTS.ToString("yyyyMMdd");
                            icomda.TC = icomda.DTS.ToString("HHmmss");
                            icomda.SRC = mseItems[1].CODMSE;
                            icomda.IDN = mseItems[1].IDN;
                            icomda.DTE = icomda.DTS;
                            icomda.KSE = mseItems[1].KSE;
                            icomda.FSTC = MdmDeviceCommunicationResult.Success;
                            icomda.MOD = MdmDeviceCommunicationMode.Primary;
                            icomda.UCD = now.AddDays(-1);
                            icomdaItems.Add(icomda);
                        }
                        qb.BulkInsert(icomdaItems, b => b.TargetTable("M_ICOMDA"));

                        await uow.CommunicationAlarmsProcessAsync(40, 1, cancellationToken);

                        if (isAlarmActive)
                        {
                            // the old alarm is not active anymore but the new one is still active
                            var almps = qb.AppendSelectQuery<M_ALMP>().Search<M_ALMP>();
                            Assert.Single(almps);
                            Assert.True(almps[0].KSE == mseItems[1].KSE && almps[0].IDN == mseItems[1].IDN);

                            var almsList = qb.AppendSelectQuery<M_ALM>().Search<M_ALM>();
                            Assert.Equal(2, almsList.Count);
                            Assert.Single(almsList.Where(x => x.KSE == mseItems[0].KSE && x.IDN == mseItems[0].IDN && x.FST == MdmAlarmStatus.Solved && !x.DTE.IsNullOrWhiteSpace() && x.SEV == MdmAlarmSeverity.Medium));
                            Assert.Single(almsList.Where(x => x.KSE == mseItems[1].KSE && x.IDN == mseItems[1].IDN && x.FST == MdmAlarmStatus.ToBeSolved && x.DTE.IsNullOrWhiteSpace() && x.SEV == MdmAlarmSeverity.Medium));
                        }
                        else
                        {
                            var almps = qb.AppendSelectQuery<M_ALMP>().Search<M_ALMP>();
                            Assert.Empty(almps);

                            var almsList = qb.AppendSelectQuery<M_ALM>().Search<M_ALM>();
                            Assert.Empty(almsList);
                        }
                    }
                    catch (Exception ex)
                    {
                        var msg = ex.Message;
                        throw;
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }

        [Theory]
        [InlineData(true, 10, 20)]
        [InlineData(false, 10, 20)]
        [InlineData(true, 20, 20)]
        [InlineData(false, 20, 20)]
        [InlineData(true, 10, 2)]
        [InlineData(false, 10, 0)]
        [InlineData(true, 20, 2)]
        [InlineData(false, 20, 0)]
        public async Task OnlyFailedWithManuallySolved_Test(bool isAlarmEnabled, int nFailedComms, int nFailedHistory)
        {
            CancellationToken cancellationToken = CancellationToken.None;
            using (var uow = DependencyResolverV1.GetAlarmV1UnitOfWork(TestContext))
            using (var uowAlarmSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uow))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uow, "MSE", "M_ICOMDA", "M_SCFG", "M_ALM", "M_ALMO", "M_ALMS", "M_ALMP");

                        ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                        var repoAlarm = new AlarmV1DbRepository() { UnitOfWork = uow };
                        var settingService = new AlarmSettingsV1Service() { UnitOfWork = uow };

                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);
                        var companyId = sinfo.GetId(uow.Encryptor);

                        var now = DateTime.Now;
                        var severity = MdmAlarmSeverity.High;
                        uint threshold = 15;
                        StressTestsHelper.FillDbWithMeterData(MdmServiceKind.Electric, 1, uow);

                        var settingsDto = new DeviceAlarmElectricSettingsV1()
                        {
                            Communications = new CommunicationsAlarmElectricSettingsV1()
                            {
                                DaysOfToleranceAfterInstallation = 10,
                                FailedDeviceCommunications = new FailedDeviceCommunicationsAlarmSettingsV1()
                                {
                                    IsEnabled = isAlarmEnabled,
                                    Severity = severity,
                                    CounterThreshold = threshold
                                }
                            }
                        };
                        settingService.UpdateDeviceAlarmElectricSettings(companyId, settingsDto);

                        var mseItem = MSEDB.Search(null, null, null, 0, uow).First();

                        var commAlarm = new InternalDataForAlarmProcessingBaseInfoV1()
                        {
                            Timestamp = now.AddDays(-100),
                            CompanyId = sinfo.GetId(uow.Encryptor),
                            WarehouseDeviceId = (new MSEKEY() { IDN = mseItem.IDN, KSE = mseItem.KSE }).GetId(uow.Encryptor),
                            AlarmValue = MdmAlarmValue.FailedDeviceCommunications,
                        };
                        var furtherInfo = new InternalConsecutiveKOAlarmFurtherInfoV1() { ConsecutiveKOs = 100 };
                        var alarmBaseInfo = new InternalDataForAlarmBaseInfoV1()
                        {
                            Category = MdmAlarmCategory.Communications,
                            AlarmSource = MdmAlarmSource.Device,
                            AlarmType = MdmAlarmType.NotDefined,
                            Severity = MdmAlarmSeverity.Medium,
                            CurrentConfig = "testConfig"
                        };
                        repoAlarm.CreateAlarm(commAlarm, furtherInfo, alarmBaseInfo, alarmCounter: nFailedHistory, counterTimestamp: now.AddDays(-nFailedComms - nFailedHistory));

                        // mark it as manually solved
                        qb.Append($"update m_alms set FST = @FST");
                        qb.AddParam("FST", MdmAlarmStatus.Solved);
                        Assert.Equal(1, qb.Execute());

                        qb.Append($"update m_alm set FST = @FST, DTE = @DTE");
                        qb.AddParam("FST", MdmAlarmStatus.Solved);
                        qb.AddParam("DTE", now.AddDays(-25).ToString("yyyyMMddHHmmss"));
                        Assert.Equal(1, qb.Execute());

                        qb.Append($"update m_almp set DTM = @DTM");
                        qb.AddParam("DTM", now.AddDays(-25).ToString("yyyyMMddHHmmss"));
                        Assert.Equal(1, qb.Execute());

                        var icomdaItems = new List<M_ICOMDA>();
                        for (var nComm = 0; nComm < nFailedComms; nComm++)
                        {
                            var icomda = new M_ICOMDA();
                            icomda.DTS = now.AddDays(-nComm);
                            icomda.DC = icomda.DTS.ToString("yyyyMMdd");
                            icomda.TC = icomda.DTS.ToString("HHmmss");
                            icomda.SRC = mseItem.CODMSE;
                            icomda.IDN = mseItem.IDN;
                            icomda.DTE = icomda.DTS;
                            icomda.KSE = mseItem.KSE;
                            icomda.FSTC = MdmDeviceCommunicationResult.PartialSuccess;
                            icomda.MOD = MdmDeviceCommunicationMode.Primary;
                            icomda.UCD = now.AddDays(-1);
                            icomdaItems.Add(icomda);
                        }
                        qb.BulkInsert(icomdaItems, b => b.TargetTable("M_ICOMDA"));

                        await uow.CommunicationAlarmsProcessAsync(40, 1, cancellationToken);

                        var almps = qb.AppendSelectQuery<M_ALMP>().Search<M_ALMP>();
                        if (isAlarmEnabled && nFailedComms + nFailedHistory >= threshold)
                        {
                            Assert.Single(almps);
                            Assert.True(almps[0].KSE == mseItem.KSE && almps[0].IDN == mseItem.IDN);

                            var almsList = qb.AppendSelectQuery<M_ALM>().Search<M_ALM>();
                            Assert.Equal(2, almsList.Count);
                            Assert.Single(almsList.Where(x => x.KSE == mseItem.KSE && x.IDN == mseItem.IDN && x.FST == MdmAlarmStatus.Solved && !x.DTE.IsNullOrWhiteSpace()));
                            Assert.Single(almsList.Where(x => x.KSE == mseItem.KSE && x.IDN == mseItem.IDN && x.FST == MdmAlarmStatus.ToBeSolved && x.DTE.IsNullOrWhiteSpace()));
                        }
                        else
                        {
                            Assert.Single(almps.Where(x => !x.DTM.IsNullOrWhiteSpace()));

                            var almsList = qb.AppendSelectQuery<M_ALM>().Search<M_ALM>();
                            Assert.Single(almsList.Where(x => x.FST == MdmAlarmStatus.Solved));
                            Assert.Empty(almsList.Where(x => x.FST != MdmAlarmStatus.Solved));
                        }
                    }
                    catch (Exception ex)
                    {
                        var msg = ex.Message;
                        throw;
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }

        [Theory]
        [InlineData(10)]
        [InlineData(20)]
        public async Task OnlyFailed_Test(int nFailedComms)
        {
            CancellationToken cancellationToken = CancellationToken.None;
            using (var uow = DependencyResolverV1.GetAlarmV1UnitOfWork(TestContext))
            using (var uowAlarmSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uow))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uow, "MSE", "M_ICOMDA", "M_SCFG", "M_ALM", "M_ALMO", "M_ALMS", "M_ALMP");

                        ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                        var repoAlarm = new AlarmV1DbRepository() { UnitOfWork = uow };
                        var settingService = new AlarmSettingsV1Service() { UnitOfWork = uow };

                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);
                        var companyId = sinfo.GetId(uow.Encryptor);

                        var now = DateTime.Now;
                        var severity = MdmAlarmSeverity.High;
                        uint threshold = 15;
                        StressTestsHelper.FillDbWithMeterData(MdmServiceKind.Electric, 1, uow);

                        var settingsDto = new DeviceAlarmElectricSettingsV1()
                        {
                            Communications = new CommunicationsAlarmElectricSettingsV1()
                            {
                                DaysOfToleranceAfterInstallation = 10,
                                FailedDeviceCommunications = new FailedDeviceCommunicationsAlarmSettingsV1()
                                {
                                    IsEnabled = true,
                                    Severity = severity,
                                    CounterThreshold = threshold
                                }
                            }
                        };
                        settingService.UpdateDeviceAlarmElectricSettings(companyId, settingsDto);

                        var mseItem = MSEDB.Search(null, null, null, 0, uow).First();

                        var icomdaItems = new List<M_ICOMDA>();
                        for (var nComm = 0; nComm < nFailedComms; nComm++)
                        {
                            var icomda = new M_ICOMDA();
                            icomda.DTS = now.AddDays(-nComm);
                            icomda.DC = icomda.DTS.ToString("yyyyMMdd");
                            icomda.TC = icomda.DTS.ToString("HHmmss");
                            icomda.SRC = mseItem.CODMSE;
                            icomda.IDN = mseItem.IDN;
                            icomda.DTE = icomda.DTS;
                            icomda.KSE = mseItem.KSE;
                            icomda.FSTC = MdmDeviceCommunicationResult.PartialSuccess;
                            icomda.MOD = MdmDeviceCommunicationMode.Primary;
                            icomda.UCD = now.AddDays(-1);
                            icomdaItems.Add(icomda);
                        }
                        qb.BulkInsert(icomdaItems, b => b.TargetTable("M_ICOMDA"));

                        await uow.CommunicationAlarmsProcessAsync(40, 1, cancellationToken);

                        var almps = qb.AppendSelectQuery<M_ALMP>().Search<M_ALMP>();
                        Assert.Single(almps.Where(x => x.IDN == mseItem.IDN && x.KSE == mseItem.KSE && (nFailedComms >= threshold ? x.KALM != null : x.KALM == null) && x.ALMN == nFailedComms && x.DTN.HasValue && x.DTN.Value.ToString("yyyyMMdd") == now.ToString("yyyyMMdd")));
                        
                        var almsList = qb.AppendSelectQuery<M_ALM>().Search<M_ALM>();
                        if (nFailedComms >= threshold)
                        {
                            Assert.Single(almsList.Where(x => x.IDN == mseItem.IDN && x.KSE == mseItem.KSE && x.VAL == MdmAlarmValue.FailedDeviceCommunications));

                            uow.Context.User.CompanyIdItems.Clear();
                            uow.Context.User.CompanyIdItems.Add(companyId);

                            WebAlarmV1Controller controller = new WebAlarmV1Controller(uow).SetupForTest();
                            var result = controller.Search(MdmServiceKind.Electric, new WebAlarmV1Filters() { CompanyId = new TrnStringArrayFilter(companyId) }, new WebApi.Query.V1.TrnSearchSettingsV1()) as TrnWebApiResult<TrnDtoCollection>;
                            HttpResponseMessage responseSearch = result.ExecuteAsync(CancellationToken.None).Result;
                            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
                            var alarm = result.Content.Data.ConvertTo<List<WebAlarmV1>>().Single();
                            Assert.EndsWith($" {nFailedComms}", alarm.FurtherInfo.Details);
                        }
                        else
                            Assert.Empty(almsList);
                    }
                    catch (Exception ex)
                    {
                        var msg = ex.Message;
                        throw;
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task AlternateSuccessAndOK_Test(bool lastCommSuccess)
        {
            CancellationToken cancellationToken = CancellationToken.None;
            using (var uow = DependencyResolverV1.GetAlarmV1UnitOfWork(TestContext))
            using (var uowAlarmSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uow))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uow, "MSE", "M_ICOMDA", "M_SCFG", "M_ALM", "M_ALMO", "M_ALMS", "M_ALMP");

                        ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                        var repoAlarm = new AlarmV1DbRepository() { UnitOfWork = uow };
                        var settingService = new AlarmSettingsV1Service() { UnitOfWork = uow };

                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);
                        var companyId = sinfo.GetId(uow.Encryptor);

                        var now = DateTime.Now;
                        var severity = MdmAlarmSeverity.High;
                        uint threshold = 15;
                        var nComms = 4;
                        StressTestsHelper.FillDbWithMeterData(MdmServiceKind.Electric, 1, uow);

                        var settingsDto = new DeviceAlarmElectricSettingsV1()
                        {
                            Communications = new CommunicationsAlarmElectricSettingsV1()
                            {
                                DaysOfToleranceAfterInstallation = 10,
                                FailedDeviceCommunications = new FailedDeviceCommunicationsAlarmSettingsV1()
                                {
                                    IsEnabled = true,
                                    Severity = severity,
                                    CounterThreshold = threshold
                                }
                            }
                        };
                        settingService.UpdateDeviceAlarmElectricSettings(companyId, settingsDto);

                        var mseItem = MSEDB.Search(null, null, null, 0, uow).First();

                        var alarmCounter = 20;
                        var commAlarm = new InternalDataForAlarmProcessingBaseInfoV1()
                        {
                            Timestamp = now.AddDays(-100),
                            CompanyId = sinfo.GetId(uow.Encryptor),
                            WarehouseDeviceId = (new MSEKEY() { IDN = mseItem.IDN, KSE = mseItem.KSE }).GetId(uow.Encryptor),
                            AlarmValue = MdmAlarmValue.FailedDeviceCommunications,
                        };
                        var furtherInfo = new InternalConsecutiveKOAlarmFurtherInfoV1() { ConsecutiveKOs = (uint)alarmCounter };
                        var alarmBaseInfo = new InternalDataForAlarmBaseInfoV1()
                        {
                            Category = MdmAlarmCategory.Communications,
                            AlarmSource = MdmAlarmSource.Device,
                            AlarmType = MdmAlarmType.NotDefined,
                            Severity = MdmAlarmSeverity.Medium,
                            CurrentConfig = "testConfig"
                        };
                        repoAlarm.CreateAlarm(commAlarm, furtherInfo, alarmBaseInfo, alarmCounter: alarmCounter, counterTimestamp: now.AddDays(-10));

                        var icomdaItems = new List<M_ICOMDA>();
                        for (var nComm = 0; nComm < nComms; nComm++)
                        {
                            var icomda = new M_ICOMDA();
                            icomda.DTS = now.AddDays(-nComm);
                            icomda.DC = icomda.DTS.ToString("yyyyMMdd");
                            icomda.TC = icomda.DTS.ToString("HHmmss");
                            icomda.SRC = mseItem.CODMSE;
                            icomda.IDN = mseItem.IDN;
                            icomda.DTE = icomda.DTS;
                            icomda.KSE = mseItem.KSE;
                            if (lastCommSuccess)
                                icomda.FSTC = nComm % 2 == 0 ? MdmDeviceCommunicationResult.Success : MdmDeviceCommunicationResult.PartialSuccess;
                            else
                                icomda.FSTC = nComm % 2 != 0 ? MdmDeviceCommunicationResult.Success : MdmDeviceCommunicationResult.PartialSuccess;
                            icomda.MOD = MdmDeviceCommunicationMode.Primary;
                            icomda.UCD = now.AddDays(-1);
                            icomdaItems.Add(icomda);
                        }
                        qb.BulkInsert(icomdaItems, b => b.TargetTable("M_ICOMDA"));

                        await uow.CommunicationAlarmsProcessAsync(100, 1, cancellationToken);

                        var almps = qb.AppendSelectQuery<M_ALMP>().Search<M_ALMP>();
                        if (lastCommSuccess)
                            Assert.Empty(almps);
                        else
                        {
                            Assert.Single(almps);
                            Assert.Single(almps.Where(x => x.KALM == null));
                        }

                        var almsList = qb.AppendSelectQuery<M_ALM>().Search<M_ALM>();
                        Assert.Single(almsList);
                    }
                    catch (Exception ex)
                    {
                        var msg = ex.Message;
                        throw;
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }

        [Fact]
        public async Task SingleSequenceCreateAndResolveAlarm_Test()
        {
            CancellationToken cancellationToken = CancellationToken.None;
            using (var uow = DependencyResolverV1.GetAlarmV1UnitOfWork(TestContext))
            using (var uowAlarmSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uow))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uow, "MSE", "M_ICOMDA", "M_SCFG", "M_ALM", "M_ALMO", "M_ALMS", "M_ALMP");

                        ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                        var repoAlarm = new AlarmV1DbRepository() { UnitOfWork = uow };
                        var settingService = new AlarmSettingsV1Service() { UnitOfWork = uow };

                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);
                        var companyId = sinfo.GetId(uow.Encryptor);

                        var now = DateTime.Now;
                        var severity = MdmAlarmSeverity.High;
                        uint threshold = 3;
                        StressTestsHelper.FillDbWithMeterData(MdmServiceKind.Electric, 1, uow);

                        var settingsDto = new DeviceAlarmElectricSettingsV1()
                        {
                            Communications = new CommunicationsAlarmElectricSettingsV1()
                            {
                                DaysOfToleranceAfterInstallation = 10,
                                FailedDeviceCommunications = new FailedDeviceCommunicationsAlarmSettingsV1()
                                {
                                    IsEnabled = true,
                                    Severity = severity,
                                    CounterThreshold = threshold
                                }
                            }
                        };
                        settingService.UpdateDeviceAlarmElectricSettings(companyId, settingsDto);

                        var mseItem = MSEDB.Search(null, null, null, 0, uow).First();

                        var commAlarm = new InternalDataForAlarmProcessingBaseInfoV1()
                        {
                            Timestamp = now.AddDays(-100),
                            CompanyId = sinfo.GetId(uow.Encryptor),
                            WarehouseDeviceId = (new MSEKEY() { IDN = mseItem.IDN, KSE = mseItem.KSE }).GetId(uow.Encryptor),
                            AlarmValue = MdmAlarmValue.FailedDeviceCommunications,
                        };
                        var furtherInfo = new InternalConsecutiveKOAlarmFurtherInfoV1() { ConsecutiveKOs = 100 };
                        var alarmBaseInfo = new InternalDataForAlarmBaseInfoV1()
                        {
                            Category = MdmAlarmCategory.Communications,
                            AlarmSource = MdmAlarmSource.Device,
                            AlarmType = MdmAlarmType.NotDefined,
                            Severity = MdmAlarmSeverity.Medium,
                            CurrentConfig = "testConfig"
                        };
                        repoAlarm.CreateAlarm(commAlarm, furtherInfo, alarmBaseInfo);

                        var icomdaItems = new List<M_ICOMDA>();
                        for (var nComm = 0; nComm < threshold + 5; nComm++)
                        {
                            var icomda = new M_ICOMDA();
                            icomda.DTS = now.AddDays(-nComm);
                            icomda.DC = icomda.DTS.ToString("yyyyMMdd");
                            icomda.TC = icomda.DTS.ToString("HHmmss");
                            icomda.SRC = mseItem.CODMSE;
                            icomda.IDN = mseItem.IDN;
                            icomda.DTE = icomda.DTS;
                            icomda.KSE = mseItem.KSE;
                            if (nComm < 2 || nComm >= threshold + 3)
                                icomda.FSTC = MdmDeviceCommunicationResult.Success;
                            else
                                icomda.FSTC = MdmDeviceCommunicationResult.PartialSuccess;
                            icomda.MOD = MdmDeviceCommunicationMode.Primary;
                            icomda.UCD = now.AddDays(-1);
                            icomdaItems.Add(icomda);
                        }
                        qb.BulkInsert(icomdaItems, b => b.TargetTable("M_ICOMDA"));

                        // max item = 1 but all the comms of every device must be taken at once
                        await uow.CommunicationAlarmsProcessAsync(1, 1, cancellationToken);

                        var almps = qb.AppendSelectQuery<M_ALMP>().Search<M_ALMP>();
                        Assert.Empty(almps);

                        var almsList = qb.AppendSelectQuery<M_ALM>().Search<M_ALM>();
                        Assert.Equal(2, almsList.Count);
                        Assert.Single(almsList.Where(x => x.FST == MdmAlarmStatus.Solved && x.SEV == MdmAlarmSeverity.Medium));
                        Assert.Single(almsList.Where(x => x.FST == MdmAlarmStatus.Solved && x.SEV == MdmAlarmSeverity.High));
                    }
                    catch (Exception ex)
                    {
                        var msg = ex.Message;
                        throw;
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task MultipleSequencesCreateAndResolveAlarm_Test(bool firstSequenceFailed)
        {
            CancellationToken cancellationToken = CancellationToken.None;
            using (var uow = DependencyResolverV1.GetAlarmV1UnitOfWork(TestContext))
            using (var uowAlarmSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uow))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uow, "MSE", "M_ICOMDA", "M_SCFG", "M_ALM", "M_ALMO", "M_ALMS", "M_ALMP");

                        ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                        var repoAlarm = new AlarmV1DbRepository() { UnitOfWork = uow };
                        var settingService = new AlarmSettingsV1Service() { UnitOfWork = uow };

                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);
                        var companyId = sinfo.GetId(uow.Encryptor);

                        var now = DateTime.Now;
                        var severity = MdmAlarmSeverity.High;
                        uint threshold = 3;
                        StressTestsHelper.FillDbWithMeterData(MdmServiceKind.Electric, 1, uow);

                        var settingsDto = new DeviceAlarmElectricSettingsV1()
                        {
                            Communications = new CommunicationsAlarmElectricSettingsV1()
                            {
                                DaysOfToleranceAfterInstallation = 10,
                                FailedDeviceCommunications = new FailedDeviceCommunicationsAlarmSettingsV1()
                                {
                                    IsEnabled = true,
                                    Severity = severity,
                                    CounterThreshold = threshold
                                }
                            }
                        };
                        settingService.UpdateDeviceAlarmElectricSettings(companyId, settingsDto);

                        var mseItem = MSEDB.Search(null, null, null, 0, uow).First();

                        var alarmAgeDays = 10;
                        var commAlarm = new InternalDataForAlarmProcessingBaseInfoV1()
                        {
                            Timestamp = now.AddDays(-alarmAgeDays),
                            CompanyId = sinfo.GetId(uow.Encryptor),
                            WarehouseDeviceId = (new MSEKEY() { IDN = mseItem.IDN, KSE = mseItem.KSE }).GetId(uow.Encryptor),
                            AlarmValue = MdmAlarmValue.FailedDeviceCommunications,
                        };
                        var furtherInfo = new InternalConsecutiveKOAlarmFurtherInfoV1() { ConsecutiveKOs = 5 };
                        var alarmBaseInfo = new InternalDataForAlarmBaseInfoV1()
                        {
                            Category = MdmAlarmCategory.Communications,
                            AlarmSource = MdmAlarmSource.Device,
                            AlarmType = MdmAlarmType.NotDefined,
                            Severity = MdmAlarmSeverity.Medium,
                            CurrentConfig = "testConfig"
                        };
                        repoAlarm.CreateAlarm(commAlarm, furtherInfo, alarmBaseInfo);

                        qb.Append($"update M_ALMP set ALMN = @ALMN, DTN = @DTN where KSE = @KSE");
                        qb.AddParam("ALMN", (int)furtherInfo.ConsecutiveKOs);
                        qb.AddParam("DTN", now.AddDays(-alarmAgeDays).ToString("yyyyMMddHHmmss"));
                        qb.AddParam("KSE", mseItem.KSE);
                        Assert.Equal(1, qb.Execute());

                        var nNewComms = 0;
                        var icomdaItems = new List<M_ICOMDA>();
                        List<M_ALMP> almps;
                        List<M_ALM> almsList;
                        M_ALMO currentAlmo;
                        List<M_ALMO> almos;
                        DateTime updatedDTO;
                        if (firstSequenceFailed)
                        {
                            // Failed comms to update the existing alarm
                            nNewComms = 2;
                            for (var nComm = 0; nComm < nNewComms; nComm++)
                            {
                                var icomda = new M_ICOMDA();
                                icomda.DTS = now.AddDays(-alarmAgeDays + 1 + nComm);
                                icomda.DC = icomda.DTS.ToString("yyyyMMdd");
                                icomda.TC = icomda.DTS.ToString("HHmmss");
                                icomda.SRC = mseItem.CODMSE;
                                icomda.IDN = mseItem.IDN;
                                icomda.DTE = icomda.DTS;
                                icomda.KSE = mseItem.KSE;
                                icomda.FSTC = MdmDeviceCommunicationResult.PartialSuccess;
                                icomda.MOD = MdmDeviceCommunicationMode.Primary;
                                icomda.UCD = now.AddDays(-1);
                                icomdaItems.Add(icomda);
                            }
                            qb.BulkInsert(icomdaItems, b => b.TargetTable("M_ICOMDA"));

                            await uow.CommunicationAlarmsProcessAsync(100, 1, cancellationToken);

                            almps = qb.AppendSelectQuery<M_ALMP>().Search<M_ALMP>();
                            Assert.Single(almps);
                            almsList = qb.AppendSelectQuery<M_ALM>().Search<M_ALM>();
                            Assert.Single(almsList);
                            almos = qb.AppendSelectQuery<M_ALMO>().Search<M_ALMO>();
                            currentAlmo = almos.Single();
                            updatedDTO = currentAlmo.DTO;
                            Assert.True(updatedDTO > commAlarm.Timestamp);
                        }
                        else
                        {
                            almos = qb.AppendSelectQuery<M_ALMO>().Search<M_ALMO>();
                            currentAlmo = almos.Single();
                            updatedDTO = commAlarm.Timestamp.ToString("yyyyMMddHHmmss").UnpackDateTimeSec().Value;
                        }

                        // Success comms to autosolve the existing alarm
                        icomdaItems = new List<M_ICOMDA>();
                        for (var nComm = 0; nComm < 2; nComm++)
                        {
                            var icomda = new M_ICOMDA();
                            icomda.DTS = now.AddDays(-alarmAgeDays + 1 + nNewComms + nComm);
                            icomda.DC = icomda.DTS.ToString("yyyyMMdd");
                            icomda.TC = icomda.DTS.ToString("HHmmss");
                            icomda.SRC = mseItem.CODMSE;
                            icomda.IDN = mseItem.IDN;
                            icomda.DTE = icomda.DTS;
                            icomda.KSE = mseItem.KSE;
                            icomda.FSTC = MdmDeviceCommunicationResult.Success;
                            icomda.MOD = MdmDeviceCommunicationMode.Primary;
                            icomda.UCD = now.AddDays(-1);
                            icomdaItems.Add(icomda);
                        }
                        qb.BulkInsert(icomdaItems, b => b.TargetTable("M_ICOMDA"));
                        nNewComms += 2;

                        await uow.CommunicationAlarmsProcessAsync(100, 1, cancellationToken);

                        almps = qb.AppendSelectQuery<M_ALMP>().Search<M_ALMP>();
                        Assert.Empty(almps);
                        almsList = qb.AppendSelectQuery<M_ALM>().Search<M_ALM>();
                        Assert.Single(almsList);
                        Assert.Single(almsList.Where(x => x.FST == MdmAlarmStatus.Solved));

                        // Further success comm
                        icomdaItems = new List<M_ICOMDA>();
                        for (var nComm = 0; nComm < 1; nComm++)
                        {
                            var icomda = new M_ICOMDA();
                            icomda.DTS = now.AddDays(-alarmAgeDays + 1 + nNewComms + nComm);
                            icomda.DC = icomda.DTS.ToString("yyyyMMdd");
                            icomda.TC = icomda.DTS.ToString("HHmmss");
                            icomda.SRC = mseItem.CODMSE;
                            icomda.IDN = mseItem.IDN;
                            icomda.DTE = icomda.DTS;
                            icomda.KSE = mseItem.KSE;
                            icomda.FSTC = MdmDeviceCommunicationResult.Success;
                            icomda.MOD = MdmDeviceCommunicationMode.Primary;
                            icomda.UCD = now.AddDays(-1);
                            icomdaItems.Add(icomda);
                        }
                        qb.BulkInsert(icomdaItems, b => b.TargetTable("M_ICOMDA"));
                        nNewComms += 1;

                        await uow.CommunicationAlarmsProcessAsync(100, 1, cancellationToken);

                        almps = qb.AppendSelectQuery<M_ALMP>().Search<M_ALMP>();
                        Assert.Empty(almps);
                        almsList = qb.AppendSelectQuery<M_ALM>().Search<M_ALM>();
                        Assert.Single(almsList);
                        Assert.Single(almsList.Where(x => x.FST == MdmAlarmStatus.Solved));
                        almos = qb.AppendSelectQuery<M_ALMO>().Search<M_ALMO>();
                        currentAlmo = almos.Single();
                        Assert.True(updatedDTO == currentAlmo.DTO);
                    }
                    catch (Exception ex)
                    {
                        var msg = ex.Message;
                        throw;
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }

        [Fact]
        public async Task MultipleDevicesGenerateAlarm_Test()
        {
            CancellationToken cancellationToken = CancellationToken.None;
            using (var uow = DependencyResolverV1.GetAlarmV1UnitOfWork(TestContext))
            using (var uowAlarmSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uow))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uow, "MSE", "M_ICOMDA", "M_SCFG", "M_ALM", "M_ALMO", "M_ALMS", "M_ALMP");

                        ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                        var repoAlarm = new AlarmV1DbRepository() { UnitOfWork = uow };
                        var settingService = new AlarmSettingsV1Service() { UnitOfWork = uow };

                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);
                        var companyId = sinfo.GetId(uow.Encryptor);

                        var now = DateTime.Now;
                        var severity = MdmAlarmSeverity.Medium;
                        uint threshold = 5;
                        StressTestsHelper.FillDbWithMeterData(MdmServiceKind.Electric, 3, uow);

                        var settingsDto = new DeviceAlarmElectricSettingsV1()
                        {
                            Communications = new CommunicationsAlarmElectricSettingsV1()
                            {
                                DaysOfToleranceAfterInstallation = 10,
                                FailedDeviceCommunications = new FailedDeviceCommunicationsAlarmSettingsV1()
                                {
                                    IsEnabled = true,
                                    Severity = severity,
                                    CounterThreshold = threshold
                                }
                            }
                        };
                        settingService.UpdateDeviceAlarmElectricSettings(companyId, settingsDto);

                        var mseItems = MSEDB.Search(null, null, null, 0, uow);

                        var deviceAlarmInfo = new DeviceAlarmBaseInfoV1()
                        {
                            AlarmCategory = MdmAlarmCategory.Communications,
                            AlarmType = MdmAlarmType.NotDefined,
                            AlarmSource = MdmAlarmSource.Device,
                            AlarmSeverity = MdmAlarmSeverity.Low,
                            AlarmValue = MdmAlarmValue.FailedDeviceCommunications,
                            CurrentConfig = "tmpcfg",
                            StartDate = now.AddDays(-11),
                            AlarmCounter = 2,
                            CounterDate = now.AddDays(-10)
                        };
                        deviceAlarmInfo.DeviceId = (new MSEKEY() { IDN = mseItems[0].IDN, KSE = mseItems[0].KSE }).GetId(uow.Encryptor);
                        var createdItem = repoAlarm.CreateProcessingAlarm(deviceAlarmInfo);

                        deviceAlarmInfo.DeviceId = (new MSEKEY() { IDN = mseItems[1].IDN, KSE = mseItems[1].KSE }).GetId(uow.Encryptor);
                        createdItem = repoAlarm.CreateProcessingAlarm(deviceAlarmInfo);

                        deviceAlarmInfo.DeviceId = (new MSEKEY() { IDN = mseItems[2].IDN, KSE = mseItems[2].KSE }).GetId(uow.Encryptor);
                        createdItem = repoAlarm.CreateProcessingAlarm(deviceAlarmInfo);

                        var icomdaItems = new List<M_ICOMDA>();
                        for (var nComm = 0; nComm < 4; nComm++)
                        {
                            // communication of device 0
                            var icomda = new M_ICOMDA();
                            icomda.DTS = now.AddDays(-nComm - 1);
                            icomda.DC = icomda.DTS.ToString("yyyyMMdd");
                            icomda.TC = icomda.DTS.ToString("HHmmss");
                            icomda.SRC = mseItems[0].CODMSE;
                            icomda.IDN = mseItems[0].IDN;
                            icomda.DTE = icomda.DTS;
                            icomda.KSE = mseItems[0].KSE;
                            icomda.FSTC = MdmDeviceCommunicationResult.PartialSuccess;
                            icomda.MOD = MdmDeviceCommunicationMode.Primary;
                            icomda.UCD = now.AddDays(-1);
                            icomdaItems.Add(icomda);

                            // alarm should not be created for device 1
                            if (nComm < 2)
                            {
                                // communication of device 1
                                icomda = new M_ICOMDA();
                                icomda.DTS = now.AddDays(-nComm - 1);
                                icomda.DC = icomda.DTS.ToString("yyyyMMdd");
                                icomda.TC = icomda.DTS.ToString("HHmmss");
                                icomda.SRC = mseItems[1].CODMSE;
                                icomda.IDN = mseItems[1].IDN;
                                icomda.DTE = icomda.DTS;
                                icomda.KSE = mseItems[1].KSE;
                                icomda.FSTC = MdmDeviceCommunicationResult.PartialSuccess;
                                icomda.MOD = MdmDeviceCommunicationMode.Primary;
                                icomda.UCD = now.AddDays(-1);
                                icomdaItems.Add(icomda);
                            }

                            // alarm should be created for device 2
                            if (nComm < 3)
                            {
                                // communication of device 2
                                icomda = new M_ICOMDA();
                                icomda.DTS = now.AddDays(-nComm - 1);
                                icomda.DC = icomda.DTS.ToString("yyyyMMdd");
                                icomda.TC = icomda.DTS.ToString("HHmmss");
                                icomda.SRC = mseItems[2].CODMSE;
                                icomda.IDN = mseItems[2].IDN;
                                icomda.DTE = icomda.DTS;
                                icomda.KSE = mseItems[2].KSE;
                                icomda.FSTC = MdmDeviceCommunicationResult.PartialSuccess;
                                icomda.MOD = MdmDeviceCommunicationMode.Primary;
                                icomda.UCD = now.AddDays(-1);
                                icomdaItems.Add(icomda);
                            }
                        }
                        qb.BulkInsert(icomdaItems, b => b.TargetTable("M_ICOMDA"));

                        await uow.CommunicationAlarmsProcessAsync(40, 1, cancellationToken);

                        var almps = qb.AppendSelectQuery<M_ALMP>().Search<M_ALMP>();
                        Assert.Equal(3, almps.Count);
                        Assert.Single(almps.Where(x => x.KSE == mseItems[0].KSE && x.KALM != null));
                        Assert.Single(almps.Where(x => x.KSE == mseItems[1].KSE && x.KALM == null));
                        Assert.Single(almps.Where(x => x.KSE == mseItems[2].KSE && x.KALM != null));

                        var almsList = qb.AppendSelectQuery<M_ALM>().Search<M_ALM>();
                        Assert.Equal(2, almsList.Count);
                        Assert.Single(almsList.Where(x => x.KSE == mseItems[0].KSE));
                        Assert.Single(almsList.Where(x => x.KSE == mseItems[2].KSE));
                    }
                    catch (Exception ex)
                    {
                        var msg = ex.Message;
                        throw;
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }
    }
}
