using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Companies;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceEvents;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.Tests.VirtualServices.Mocks;
using Terranova.EIP.Plugin.MDM.VirtualServices;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class FunctionalDeviceEventVirtualServiceTest : MdmNonParallelTester
    {
        [Fact(DisplayName = "0026 - #1: Non existing device => row in M_EEVER")]
        public void DeviceEvent1()
        {
            var cancellationToken = CancellationToken.None;
            try
            {
                var testContext = TestContext;
                using (var uow = DependencyResolverV1.GetDeviceEventV1UnitOfWork(testContext))
                using (var uowDeviceData = DependencyResolverV1.GetDeviceDataV1UnitOfWork(uow))
                using (var companiesUow = DependencyResolverV1.GetCompanyV1UnitOfWork(uow))
                using (var alarmSettingsUow = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uow))
                {
                    uow.Transactional(inTransaction =>
                    {
                        CleanUpDbTables(uow, "SINFO", "MSE", "M_EEVE", "M_EEVER", "M_IEVEP", "M_IEVEPH", "M_IEVER", "M_IEVE");

                        var dataSet = new List<DeviceEventRawDataV1>();

                        var deviceRawEvent = new DeviceEventRawDataV1();
                        deviceRawEvent.Timestamp = DateTime.Now;
                        deviceRawEvent.DeviceCommunicationDate = DateTime.Now;
                        deviceRawEvent.DeviceSerialNumber = "FAKE";
                        deviceRawEvent.RemoteReadingId = "FAKE";
                        deviceRawEvent.FurtherInfo = $"FurtherInfo_0";
                        deviceRawEvent.Id = $"ID_0";
                        deviceRawEvent.Info = new DeviceEventInfoV1()
                        {
                            Queue = MdmDeviceEventQueue.Metrological,
                            RawCode = $"RawCode_0",
                            RawDescription = $"RawDescription_0",
                            Timing = MdmDeviceEventTiming.SnapshotDate,
                            Value = MdmDeviceEvent.AuxiliaryNInputActive,
                            ProgressiveValue = 0
                        };
                        dataSet.Add(deviceRawEvent);
                        uow.DeviceEventV1Service.CreateForDataSet(dataSet, MdmExternalDataSource.Hes, new TrnDataItemOutcomeSettings());

                        var qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_EEVE");
                        Assert.True(qb.QuerySingle<int>() == 1, "Error on insert M_EEVE");

                        RunDeviceEventsVirtualServiceTasks(uow, uowDeviceData, companiesUow, alarmSettingsUow, cancellationToken);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_EEVE");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_EEVE (expected: 0)");

                        qb.Append($@"select count(*) from M_EEVER");
                        Assert.True(qb.QuerySingle<int>() == 1, $"Unexpected number of rows in M_EEVER (expected: 1)");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_IEVEP");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_IEVEP (expected: 0)");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_IEVEPH");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_IEVEPH (expected: 0)");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_IEVE");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_IEVE (expected: 0)");

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }
        }

        [Fact(DisplayName = "0026 - #2a: Event from existing device (only MSE) => row in M_IEVE, 3 rows M_IEVEPH")]
        public void DeviceEvent2a()
        {
            var cancellationToken = CancellationToken.None;

            try
            {
                var testContext = TestContext;
                using (var uow = DependencyResolverV1.GetDeviceEventV1UnitOfWork(testContext))
                using (var uowDeviceData = DependencyResolverV1.GetDeviceDataV1UnitOfWork(uow))
                using (var companiesUow = DependencyResolverV1.GetCompanyV1UnitOfWork(uow))
                using (var alarmSettingsUow = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uow))
                {
                    uow.Transactional(inTransaction =>
                    {
                        CleanUpDbTables(uow, "SINFO", "MSE", "M_EEVE", "M_EEVER", "M_IEVEP", "M_IEVEPH", "M_IEVER", "M_IEVE", "M_IEVEA");

                        SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);
                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = "56210532";
                        sampleMse.IDTLT = "56210532";
                        var mse = MSEDB.Create(sampleMse, uow);

                        var dataSet = new List<DeviceEventRawDataV1>();

                        var deviceRawEvent = new DeviceEventRawDataV1();
                        deviceRawEvent.Timestamp = DateTime.Now;
                        deviceRawEvent.DeviceCommunicationDate = DateTime.Now;
                        deviceRawEvent.DeviceSerialNumber = sampleMse.CODMSE;
                        deviceRawEvent.RemoteReadingId = sampleMse.IDTLT;
                        deviceRawEvent.FurtherInfo = $"FurtherInfo_0";
                        deviceRawEvent.Id = $"ID_0";
                        deviceRawEvent.Info = new DeviceEventInfoV1()
                        {
                            Queue = MdmDeviceEventQueue.Metrological,
                            RawCode = $"RawCode_0",
                            RawDescription = $"RawDescription_0",
                            Timing = MdmDeviceEventTiming.SnapshotDate,
                            Value = MdmDeviceEvent.AuxiliaryNInputActive,
                            ProgressiveValue = 0
                        };
                        dataSet.Add(deviceRawEvent);
                        uow.DeviceEventV1Service.CreateForDataSet(dataSet, MdmExternalDataSource.Hes, new TrnDataItemOutcomeSettings());

                        var qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_EEVE");
                        Assert.True(qb.QuerySingle<int>() == 1, "Error on insert M_EEVE");

                        RunDeviceEventsVirtualServiceTasks(uow, uowDeviceData, companiesUow, alarmSettingsUow, cancellationToken);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_EEVE");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_EEVE (expected: 0)");

                        qb.Append($@"select count(*) from M_EEVER");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_EEVER (expected: 0)");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_IEVEP");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_IEVEP (expected: 0)");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select * from M_IEVEPH");
                        var mIevephItems = qb.Search<M_IEVEPH>();
                        Assert.True(mIevephItems.Count == 2, $"Unexpected number of rows in M_IEVEPH (expected: 3)");
                        Assert.True(mIevephItems.Where(x => x.FSTO == MdmDeviceEventProcessingStatus.New && x.FSTN == MdmDeviceEventProcessingStatus.Imported).Count() == 1, "No row in M_IEVEPH with FSTO == New and FSTN == Imported");
                        Assert.True(mIevephItems.Where(x => x.FSTO == MdmDeviceEventProcessingStatus.Imported && x.FSTN == MdmDeviceEventProcessingStatus.Final).Count() == 1, "No row in M_IEVEPH with FSTO == Imported and FSTN == Final");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select * from M_IEVE");
                        var mieveItems = qb.Search<M_IEVE>();
                        Assert.True(mieveItems.Count == 1, $"Unexpected number of rows in M_IEVE (expected: 1)");
                        var mieve = mieveItems[0];
                        Assert.Equal(mieve.IDN, sampleMse.IDN);
                        Assert.Equal(mieve.KSE, sampleMse.KSE);
                        Assert.True((mieve.DTE - deviceRawEvent.Timestamp.Value) < TimeSpan.FromSeconds(1));
                        Assert.Equal(mieve.EGID, deviceRawEvent.Info.Value);
                        Assert.Equal(mieve.MCODE, deviceRawEvent.Info.RawCode);
                        Assert.Equal(mieve.MDES, deviceRawEvent.Info.RawDescription);
                        Assert.Equal(mieve.EQUE, deviceRawEvent.Info.Queue.Value);
                        Assert.Equal(mieve.TMG, deviceRawEvent.Info.Timing.Value);
                        Assert.Equal(mieve.PROG, (long)deviceRawEvent.Info.ProgressiveValue.Value);
                        Assert.True((mieve.DTC.Value - deviceRawEvent.DeviceCommunicationDate.Value) < TimeSpan.FromSeconds(1));
                        Assert.Equal(MdmExternalDataSource.Hes, mieve.RSRC);
                        Assert.Equal(mieve.FINFO, deviceRawEvent.FurtherInfo);
                        Assert.True(string.IsNullOrWhiteSpace(mieve.KUT));

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }
        }

        [Fact(DisplayName = "0026 - #2b: Event from existing device (MSE+MMU) => row in M_IEVE, 3 rows M_IEVEPH")]
        public void DeviceEvent2b()
        {
            var cancellationToken = CancellationToken.None;
            try
            {
                var testContext = TestContext;
                using (var uow = DependencyResolverV1.GetDeviceEventV1UnitOfWork(testContext))
                using (var uowDeviceData = DependencyResolverV1.GetDeviceDataV1UnitOfWork(uow))
                using (var companiesUow = DependencyResolverV1.GetCompanyV1UnitOfWork(uow))
                using (var alarmSettingsUow = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uow))
                {
                    uow.Transactional(inTransaction =>
                    {
                        CleanUpDbTables(uow, "SINFO", "MSE", "M_EEVE", "M_EEVER", "M_IEVEP", "M_IEVEPH", "M_IEVER", "M_IEVE", "M_IEVEA");

                        SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);
                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = "56210532";
                        sampleMse.IDTLT = "56210532";
                        var mse = MSEDB.Create(sampleMse, uow);

                        var kpp = CreateSamplePPR(mse.IDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);

                        var sampleUte = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sampleMse.IDN, SampleORM.SampleCODUTE, kpp), uow);

                        var sampleMmu = SampleORM.BuildSampleMMU(sampleUte, sampleMse, uow.Context);
                        sampleMmu.DMON = new DateTime(2022, 1, 25);
                        MMUDB.Create(sampleMmu, uow);

                        var dataSet = new List<DeviceEventRawDataV1>();

                        var deviceRawEvent = new DeviceEventRawDataV1();
                        deviceRawEvent.Timestamp = DateTime.Now;
                        deviceRawEvent.DeviceCommunicationDate = DateTime.Now;
                        deviceRawEvent.DeviceSerialNumber = sampleMse.CODMSE;
                        deviceRawEvent.RemoteReadingId = sampleMse.IDTLT;
                        deviceRawEvent.FurtherInfo = $"FurtherInfo_0";
                        deviceRawEvent.Id = $"ID_0";
                        deviceRawEvent.Info = new DeviceEventInfoV1()
                        {
                            Queue = MdmDeviceEventQueue.Metrological,
                            RawCode = $"RawCode_0",
                            RawDescription = $"RawDescription_0",
                            Timing = MdmDeviceEventTiming.SnapshotDate,
                            Value = MdmDeviceEvent.AuxiliaryNInputActive,
                            ProgressiveValue = 0
                        };
                        dataSet.Add(deviceRawEvent);
                        uow.DeviceEventV1Service.CreateForDataSet(dataSet, MdmExternalDataSource.Hes, new TrnDataItemOutcomeSettings());

                        var qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_EEVE");
                        Assert.True(qb.QuerySingle<int>() == 1, "Error on insert M_EEVE");

                        RunDeviceEventsVirtualServiceTasks(uow, uowDeviceData, companiesUow, alarmSettingsUow, cancellationToken);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_EEVE");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_EEVE (expected: 0)");

                        qb.Append($@"select count(*) from M_EEVER");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_EEVER (expected: 0)");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_IEVEP");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_IEVEP (expected: 0)");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select * from M_IEVEPH");
                        var mIevephItems = qb.Search<M_IEVEPH>();
                        Assert.True(mIevephItems.Count == 2, $"Unexpected number of rows in M_IEVEPH (expected: 3)");
                        Assert.True(mIevephItems.Where(x => x.FSTO == MdmDeviceEventProcessingStatus.New && x.FSTN == MdmDeviceEventProcessingStatus.Imported).Count() == 1, "No row in M_IEVEPH with FSTO == New and FSTN == Imported");
                        Assert.True(mIevephItems.Where(x => x.FSTO == MdmDeviceEventProcessingStatus.Imported && x.FSTN == MdmDeviceEventProcessingStatus.Final).Count() == 1, "No row in M_IEVEPH with FSTO == Imported and FSTN == Final");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select * from M_IEVE");
                        var mieveItems = qb.Search<M_IEVE>();
                        Assert.True(mieveItems.Count == 1, $"Unexpected number of rows in M_IEVE (expected: 1)");
                        var mieve = mieveItems[0];
                        Assert.Equal(mieve.IDN, sampleMse.IDN);
                        Assert.Equal(mieve.KSE, sampleMse.KSE);
                        Assert.True((mieve.DTE - deviceRawEvent.Timestamp.Value) < TimeSpan.FromSeconds(1));
                        Assert.Equal(mieve.EGID, deviceRawEvent.Info.Value);
                        Assert.Equal(mieve.MCODE, deviceRawEvent.Info.RawCode);
                        Assert.Equal(mieve.MDES, deviceRawEvent.Info.RawDescription);
                        Assert.Equal(mieve.EQUE, deviceRawEvent.Info.Queue.Value);
                        Assert.Equal(mieve.TMG, deviceRawEvent.Info.Timing.Value);
                        Assert.Equal(mieve.PROG, (long)deviceRawEvent.Info.ProgressiveValue.Value);
                        Assert.True((mieve.DTC.Value - deviceRawEvent.DeviceCommunicationDate.Value) < TimeSpan.FromSeconds(1));
                        Assert.Equal(MdmExternalDataSource.Hes, mieve.RSRC);
                        Assert.Equal(mieve.FINFO, deviceRawEvent.FurtherInfo);
                        Assert.Equal(mieve.KUT, sampleUte.KUT);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }
        }

        [Fact(DisplayName = "0026 - #3: Event from existing device, The event is already in M_IEVE => no new rows in M_IEVE, 2 rows M_IEVEPH")]
        public void DeviceEvent3()
        {
            var cancellationToken = CancellationToken.None;
            try
            {
                var testContext = TestContext;
                using (var uow = DependencyResolverV1.GetDeviceEventV1UnitOfWork(testContext))
                using (var uowDeviceData = DependencyResolverV1.GetDeviceDataV1UnitOfWork(uow))
                using (var companiesUow = DependencyResolverV1.GetCompanyV1UnitOfWork(uow))
                using (var alarmSettingsUow = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uow))
                {
                    uow.Transactional(inTransaction =>
                    {
                        CleanUpDbTables(uow, "SINFO", "MSE", "M_EEVE", "M_EEVER", "M_IEVEP", "M_IEVEPH", "M_IEVER", "M_IEVE", "M_IEVEA");

                        SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);
                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = "56210532";
                        sampleMse.IDTLT = "56210532";
                        var mse = MSEDB.Create(sampleMse, uow);

                        var dataSet = new List<DeviceEventRawDataV1>();

                        var deviceRawEvent = new DeviceEventRawDataV1();
                        deviceRawEvent.Timestamp = DateTime.Now;
                        deviceRawEvent.DeviceCommunicationDate = DateTime.Now;
                        deviceRawEvent.DeviceSerialNumber = sampleMse.CODMSE;
                        deviceRawEvent.RemoteReadingId = sampleMse.IDTLT;
                        deviceRawEvent.FurtherInfo = $"FurtherInfo_0";
                        deviceRawEvent.Id = $"ID_0";
                        deviceRawEvent.Info = new DeviceEventInfoV1()
                        {
                            Queue = MdmDeviceEventQueue.Metrological,
                            RawCode = $"RawCode_0",
                            RawDescription = $"RawDescription_0",
                            Timing = MdmDeviceEventTiming.SnapshotDate,
                            Value = MdmDeviceEvent.GenericError,
                            ProgressiveValue = 0
                        };
                        dataSet.Add(deviceRawEvent);
                        uow.DeviceEventV1Service.CreateForDataSet(dataSet, MdmExternalDataSource.Hes, new TrnDataItemOutcomeSettings());

                        var qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_EEVE");
                        Assert.True(qb.QuerySingle<int>() == 1, "Error on insert M_EEVE");

                        // add already existing event
                        var ieveItems = new List<M_IEVE>();
                        var importTimestamp = new DateTime(2022, 10, 1, 8, 0, 0);
                        var existing = new M_IEVE();
                        existing.IDN = sampleMse.IDN;
                        existing.KSE = sampleMse.KSE;
                        existing.DTE = deviceRawEvent.Timestamp.Value;
                        existing.DTR = DateTime.Now;
                        existing.FINFO = deviceRawEvent.FurtherInfo;
                        existing.EQUE = deviceRawEvent.Info.Queue.Value;
                        existing.EGID = MdmDeviceEvent.GenericError;
                        existing.DTIM = importTimestamp;
                        existing.RSRC = MdmExternalDataSource.Hes;
                        existing.MCODE = deviceRawEvent.Info.RawCode;
                        existing.MDES = deviceRawEvent.Info.RawDescription;
                        existing.TMG = deviceRawEvent.Info.Timing.Value;
                        ieveItems.Add(existing);
                        M_IEVEDB.BulkInsert(ieveItems, uow);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_IEVE");
                        Assert.True(qb.QuerySingle<int>() == 1, "Error on insert M_IEVE");

                        RunDeviceEventsVirtualServiceTasks(uow, uowDeviceData, companiesUow, alarmSettingsUow, cancellationToken);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_EEVE");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_EEVE (expected: 0)");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_EEVER");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_EEVER (expected: 0)");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_IEVEP");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_IEVEP (expected: 0)");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select * from M_IEVEPH");
                        var mIevephItems = qb.Search<M_IEVEPH>();
                        Assert.True(mIevephItems.Count == 1, $"Unexpected number of rows in M_IEVEPH (expected: 2)");
                        Assert.True(mIevephItems.Where(x => x.FSTO == MdmDeviceEventProcessingStatus.New && x.FSTN == MdmDeviceEventProcessingStatus.Final).Count() == 1, "No row in M_IEVEPH with FSTO == New and FSTN == Final");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select * from M_IEVE");
                        var ieve = qb.Search<M_IEVE>();
                        Assert.True(ieve.Count == 1, $"Unexpected number of rows in M_IEVE (expected: 1)");
                        Assert.True(ieve[0].DTIM == importTimestamp, $"M_IEVE.DTIM is wrong (expected: {importTimestamp})");

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }
        }

        [Fact(DisplayName = "0026 - #4: Duplicated events from existing devices (3 duplicated, 1 single) on M_EEVE => 2 row in M_IEVE, 2 rows M_IEVEPR, 10 rows M_IEVEPH")]
        public void DeviceEvent4()
        {
            var cancellationToken = CancellationToken.None;
            try
            {
                var testContext = TestContext;
                using (var uow = DependencyResolverV1.GetDeviceEventV1UnitOfWork(testContext))
                using (var uowDeviceData = DependencyResolverV1.GetDeviceDataV1UnitOfWork(uow))
                using (var companiesUow = DependencyResolverV1.GetCompanyV1UnitOfWork(uow))
                using (var alarmSettingsUow = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uow))
                {
                    uow.Transactional(inTransaction =>
                    {
                        CleanUpDbTables(uow, "SINFO", "MSE", "M_EEVE", "M_EEVER", "M_IEVEP", "M_IEVEPH", "M_IEVER", "M_IEVE", "M_IEVEA");

                        SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);
                        var sampleMse1 = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse1.CODMSE = "56210532";
                        sampleMse1.IDTLT = "56210532";
                        var mse = MSEDB.Create(sampleMse1, uow);

                        var sampleMse2 = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse2.CODMSE = "85214707";
                        sampleMse2.IDTLT = "85214707";
                        var mse2 = MSEDB.Create(sampleMse2, uow);

                        var dataSet = new List<DeviceEventRawDataV1>();

                        for (int i = 0; i < 3; i++)
                        {
                            var deviceRawEvent1 = new DeviceEventRawDataV1();
                            deviceRawEvent1.Timestamp = DateTime.Now;
                            deviceRawEvent1.DeviceCommunicationDate = DateTime.Now;
                            deviceRawEvent1.DeviceSerialNumber = sampleMse1.CODMSE;
                            deviceRawEvent1.RemoteReadingId = sampleMse1.IDTLT;
                            deviceRawEvent1.FurtherInfo = $"FurtherInfo_0";
                            deviceRawEvent1.Id = $"ID_0";
                            deviceRawEvent1.Info = new DeviceEventInfoV1()
                            {
                                Queue = MdmDeviceEventQueue.Metrological,
                                RawCode = $"RawCode_0",
                                RawDescription = $"RawDescription_0",
                                Timing = MdmDeviceEventTiming.SnapshotDate,
                                Value = MdmDeviceEvent.AuxiliaryNInputActive,
                                ProgressiveValue = 0
                            };
                            dataSet.Add(deviceRawEvent1);
                        }

                        var deviceRawEvent2 = new DeviceEventRawDataV1();
                        deviceRawEvent2.Timestamp = DateTime.Now;
                        deviceRawEvent2.DeviceCommunicationDate = DateTime.Now;
                        deviceRawEvent2.DeviceSerialNumber = sampleMse2.CODMSE;
                        deviceRawEvent2.RemoteReadingId = sampleMse2.IDTLT;
                        deviceRawEvent2.FurtherInfo = $"FurtherInfo_0";
                        deviceRawEvent2.Id = $"ID_1";
                        deviceRawEvent2.Info = new DeviceEventInfoV1()
                        {
                            Queue = MdmDeviceEventQueue.Metrological,
                            RawCode = $"RawCode_1",
                            RawDescription = $"RawDescription_1",
                            Timing = MdmDeviceEventTiming.SnapshotDate,
                            Value = MdmDeviceEvent.ElectronicComponentAccess,
                            ProgressiveValue = 1
                        };
                        dataSet.Add(deviceRawEvent2);

                        uow.DeviceEventV1Service.CreateForDataSet(dataSet, MdmExternalDataSource.Hes, new TrnDataItemOutcomeSettings());

                        var qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_EEVE");
                        Assert.True(qb.QuerySingle<int>() == 4, "Error on insert M_EEVE");

                        RunDeviceEventsVirtualServiceTasks(uow, uowDeviceData, companiesUow, alarmSettingsUow, cancellationToken);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_EEVE");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_EEVE (expected: 0)");

                        qb.Append($@"select count(*) from M_EEVER");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_EEVER (expected: 0)");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_IEVEP");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_IEVEP (expected: 0)");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_IEVER");
                        Assert.True(qb.QuerySingle<int>() == 2, $"Unexpected number of rows in M_IEVER (expected: 2)");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select * from M_IEVEPH");
                        var mIevephItems = qb.Search<M_IEVEPH>();
                        Assert.True(mIevephItems.Count == 6, $"Unexpected total number of rows in M_IEVEPH (expected: 10)");
                        Assert.True(mIevephItems.Where(x => x.FSTO == MdmDeviceEventProcessingStatus.New && x.FSTN == MdmDeviceEventProcessingStatus.Imported).Count() == 2, "Unexpected number of rows in M_IEVEPH with FSTO == New and FSTN == Imported (expected: 2)");
                        Assert.True(mIevephItems.Where(x => x.FSTO == MdmDeviceEventProcessingStatus.New && x.FSTN == MdmDeviceEventProcessingStatus.Final).Count() == 2, "Unexpected number of rows in M_IEVEPH with FSTO == New and FSTN == Final (expected: 2)");
                        Assert.True(mIevephItems.Where(x => x.FSTO == MdmDeviceEventProcessingStatus.Imported && x.FSTN == MdmDeviceEventProcessingStatus.Final).Count() == 2, "Unexpected number of rows in M_IEVEPH with FSTO == Imported and FSTN == Final (expected: 2)");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select * from M_IEVE");
                        var mieveItems = qb.Search<M_IEVE>();
                        Assert.True(mieveItems.Count == 2, $"Unexpected number of rows in M_IEVE (expected: 2)");

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }
        }

        [Theory(DisplayName = "0026 - #5: Verification of rejected event from mobile with existing warehouse device => event imported")]
        [InlineData(true, "1234", null, "MTSB0001234", null, true)]
        [InlineData(false, "1234", null, "MTSB0001234", null, true)]
        [InlineData(true, "MTSB0001234", null, "1234", null, true)]
        [InlineData(true, null, "1234", "aaaaaaa", "MTSB*0001234", true)]
        [InlineData(true, null, "1234XXXXXX", "bbbbbbbb", "1234", true)]
        [InlineData(true, "1111", null, "MTSB0001234", null, false)]
        [InlineData(true, null, "abcdef", "ccccccccc", "cdefghi", false)]
        public async Task DeviceEvent5Async(bool existingInstallation, string eventCodmse, string eventIdtlt, string warehouseCodmse, string warehouseIdtlt, bool importExpected)
        {
            CancellationToken cancellationToken = CancellationToken.None;
            try
            {
                var testContext = TestContext;
                using (var uow = DependencyResolverV1.GetDeviceEventV1UnitOfWork(testContext))
                using (var uowDeviceData = DependencyResolverV1.GetDeviceDataV1UnitOfWork(uow))
                using (var companiesUow = DependencyResolverV1.GetCompanyV1UnitOfWork(uow))
                using (var alarmSettingsUow = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "SINFO", "MSE", "MMU", "M_EEVE", "M_EEVER", "M_IEVEP", "M_IEVEPH", "M_IEVER", "M_IEVE");

                        SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);
                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = warehouseCodmse;
                        sampleMse.IDTLT = warehouseIdtlt;
                        var mse = MSEDB.Create(sampleMse, uow);

                        var kpp = CreateSamplePPR(mse.IDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);

                        var sampleUte = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sampleMse.IDN, SampleORM.SampleCODUTE, kpp), uow);

                        var sampleMmu = SampleORM.BuildSampleMMU(sampleUte, sampleMse, uow.Context);
                        sampleMmu.DMON = new DateTime(2022, 1, 25);
                        if (!existingInstallation)
                        {
                            sampleMmu.DMOF = new DateTime(2022, 6, 25);
                        }
                        MMUDB.Create(sampleMmu, uow);

                        int nMobileEvents = 5;
                        int nHesEvents = 3;

                        List<DeviceEventRawDataV1> dataSetMobile = CreateEventsDataset(eventCodmse, eventIdtlt, nMobileEvents, 1);
                        List<DeviceEventRawDataV1> dataSetHes = CreateEventsDataset(eventCodmse, eventIdtlt, nHesEvents, 2);

                        uow.DeviceEventV1Service.CreateForDataSet(dataSetMobile, MdmExternalDataSource.Mobile, new TrnDataItemOutcomeSettings());
                        uow.DeviceEventV1Service.CreateForDataSet(dataSetHes, MdmExternalDataSource.Hes, new TrnDataItemOutcomeSettings());

                        var qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_EEVE");
                        Assert.Equal(nMobileEvents + nHesEvents, qb.QuerySingle<int>());

                        await uow.DeviceEventV1Service.ImportItemsAsync(100, 10, cancellationToken);
                        await uow.DeviceEventV1Service.VerifyRejectedForImportAsync(100, 10, cancellationToken);
                        await uow.DeviceEventV1Service.ProcessNewItemsAsync(100, 10, cancellationToken);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_EEVE");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_EEVE (expected: 0)");

                        qb.Append($@"select count(*) from M_EEVER");
                        if (importExpected)
                            Assert.Equal(nHesEvents, qb.QuerySingle<int>());
                        else
                            Assert.Equal(nHesEvents + nMobileEvents, qb.QuerySingle<int>());

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_IEVEP");
                        if (importExpected)
                            Assert.Equal(nMobileEvents, qb.QuerySingle<int>());
                        else
                            Assert.Equal(0, qb.QuerySingle<int>());

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_IEVEPH");
                        if (importExpected)
                            Assert.Equal(nMobileEvents, qb.QuerySingle<int>());
                        else
                            Assert.Equal(0, qb.QuerySingle<int>());

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select * from M_IEVE");
                        var mieves = qb.Search<M_IEVE>();
                        if (importExpected)
                        {
                            Assert.Equal(nMobileEvents, mieves.Count);
                            if (existingInstallation)
                                Assert.Equal(sampleMmu.KUT, mieves.First().KUT);
                            else
                                Assert.Equal(ORMConstants.Key6DigitsForUnmappedItems, mieves.First().KUT);
                        }
                        else
                            Assert.Empty(mieves);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }
        }

        [Theory(DisplayName = "0026 - #6: Event from existing device (only MSE) => generation of alarm"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task DeviceEventAlarmAsync(CancellationToken cancellationToken)
        {
            try
            {
                var testContext = TestContext;
                using (var uow = DependencyResolverV1.GetDeviceEventV1UnitOfWork(testContext))
                using (var uowDeviceData = DependencyResolverV1.GetDeviceDataV1UnitOfWork(uow))
                using (var companiesUow = DependencyResolverV1.GetCompanyV1UnitOfWork(uow))
                using (var alarmSettingsUow = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uow))
                using (var alarmUow = DependencyResolverV1.GetAlarmV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "SINFO", "MSE", "M_EEVE", "M_EEVER", "M_IEVEP", "M_IEVEPH", "M_IEVER", "M_IEVE", "M_IEVEA", "M_IEVEAH", "M_ALM", "M_ALMP", "M_ALMS", "M_ALMO");

                        var sampleCompany = SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);
                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = "56210532";
                        sampleMse.IDTLT = "56210532";
                        var mse = MSEDB.Create(sampleMse, uow);

                        var kpp = CreateSamplePPR(mse.IDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);

                        var sampleUte = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sampleMse.IDN, SampleORM.SampleCODUTE, kpp), uow);

                        var sampleMmu = SampleORM.BuildSampleMMU(sampleUte, sampleMse, uow.Context);
                        sampleMmu.DMON = new DateTime(2022, 1, 25);
                        MMUDB.Create(sampleMmu, uow);

                        DeviceEventAlarmElectricSettingsV1 settingsToSave = new()
                        {
                            Settings = new List<DeviceEventAlarmSettingsV1>()
                            {
                                new DeviceEventAlarmSettingsV1() {
                                    Category = MdmAlarmCategory.Clock,
                                    IsEnabled = true,
                                    Severity= MdmAlarmSeverity.Low,
                                    Events = new List<MdmDeviceEvent>() { MdmDeviceEvent.AuxiliaryNInputActive }
                                }
                            }
                        };
                        alarmSettingsUow.AlarmSettingsV1Service.UpdateDeviceEventAlarmElectricSettingsForApi(sampleCompany.Id, settingsToSave);

                        var dataSet = new List<DeviceEventRawDataV1>();

                        var deviceRawEvent = new DeviceEventRawDataV1();
                        deviceRawEvent.Timestamp = DateTime.Now;
                        deviceRawEvent.DeviceCommunicationDate = DateTime.Now;
                        deviceRawEvent.DeviceSerialNumber = sampleMse.CODMSE;
                        deviceRawEvent.RemoteReadingId = sampleMse.IDTLT;
                        deviceRawEvent.FurtherInfo = $"FurtherInfo_0";
                        deviceRawEvent.Id = $"ID_0";
                        deviceRawEvent.Info = new DeviceEventInfoV1()
                        {
                            Queue = MdmDeviceEventQueue.Metrological,
                            RawCode = $"RawCode_0",
                            RawDescription = $"RawDescription_0",
                            Timing = MdmDeviceEventTiming.SnapshotDate,
                            Value = MdmDeviceEvent.AuxiliaryNInputActive,
                            ProgressiveValue = 0
                        };
                        dataSet.Add(deviceRawEvent);

                        deviceRawEvent = new DeviceEventRawDataV1();
                        deviceRawEvent.Timestamp = DateTime.Now.AddSeconds(-10);
                        deviceRawEvent.DeviceCommunicationDate = DateTime.Now.AddSeconds(-10);
                        deviceRawEvent.DeviceSerialNumber = sampleMse.CODMSE;
                        deviceRawEvent.RemoteReadingId = sampleMse.IDTLT;
                        deviceRawEvent.FurtherInfo = $"FurtherInfo_1";
                        deviceRawEvent.Id = $"ID_1";
                        deviceRawEvent.Info = new DeviceEventInfoV1()
                        {
                            Queue = MdmDeviceEventQueue.Metrological,
                            RawCode = $"RawCode_1",
                            RawDescription = $"RawDescription_1",
                            Timing = MdmDeviceEventTiming.SnapshotDate,
                            Value = MdmDeviceEvent.AuxiliaryNInputActive,
                            ProgressiveValue = 1
                        };
                        dataSet.Add(deviceRawEvent);

                        uow.DeviceEventV1Service.CreateForDataSet(dataSet, MdmExternalDataSource.Hes, new TrnDataItemOutcomeSettings());

                        var qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_EEVE");
                        Assert.True(qb.QuerySingle<int>() == 2, "Error on insert M_EEVE");

                        RunDeviceEventsVirtualServiceTasks(uow, uowDeviceData, companiesUow, alarmSettingsUow, cancellationToken);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_EEVE");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_EEVE (expected: 0)");

                        qb.Append($@"select count(*) from M_EEVER");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_EEVER (expected: 0)");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_IEVEP");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_IEVEP (expected: 0)");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select * from M_IEVEPH");
                        var mIevephItems = qb.Search<M_IEVEPH>();
                        Assert.True(mIevephItems.Count == 4, $"Unexpected number of rows in M_IEVEPH (expected: 4)");
                        Assert.True(mIevephItems.Where(x => x.FSTO == MdmDeviceEventProcessingStatus.New && x.FSTN == MdmDeviceEventProcessingStatus.Imported).Count() == 2, "Unexpected number of rows in M_IEVEPH with FSTO == New and FSTN == Imported");
                        Assert.True(mIevephItems.Where(x => x.FSTO == MdmDeviceEventProcessingStatus.Imported && x.FSTN == MdmDeviceEventProcessingStatus.Final).Count() == 2, "Unexpected number of rows in M_IEVEPH with FSTO == Imported and FSTN == Final");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_IEVEA");
                        Assert.True(qb.QuerySingle<int>() == 2, $"Unexpected number of rows in M_IEVEA (expected: 2)");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select * from M_IEVE");
                        var mieveItems = qb.Search<M_IEVE>();
                        Assert.True(mieveItems.Count == 2, $"Unexpected number of rows in M_IEVE (expected: 2)");

                        await alarmUow.DeviceEventAlarmsProcessAsync(100, 10, cancellationToken);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_IEVEA");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_IEVEA (expected: 0)");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_IEVEAH");
                        Assert.True(qb.QuerySingle<int>() == 2, $"Unexpected number of rows in M_IEVEAH (expected: 1)");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_ALM");
                        Assert.True(qb.QuerySingle<int>() == 1, $"Unexpected number of rows in M_ALM (expected: 1)");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_ALMP");
                        Assert.True(qb.QuerySingle<int>() == 1, $"Unexpected number of rows in M_ALMP (expected: 1)");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_ALMS");
                        Assert.True(qb.QuerySingle<int>() == 1, $"Unexpected number of rows in M_ALMS (expected: 1)");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_ALMO");
                        Assert.True(qb.QuerySingle<int>() == 2, $"Unexpected number of rows in M_ALMO (expected: 2)");

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }
        }

        private static List<DeviceEventRawDataV1> CreateEventsDataset(string eventCodmse, string eventIdtlt, int nEvents, int offsetDays)
        {
            var dataSet = new List<DeviceEventRawDataV1>();

            for (var currEvent = 0; currEvent < nEvents; currEvent++)
            {
                var now = DateTime.Now;
                var deviceRawEvent = new DeviceEventRawDataV1();
                deviceRawEvent.Timestamp = now.AddMinutes(currEvent).AddDays(-offsetDays);
                deviceRawEvent.DeviceCommunicationDate = now.AddMinutes(currEvent).AddDays(-offsetDays);
                deviceRawEvent.DeviceSerialNumber = eventCodmse;
                deviceRawEvent.RemoteReadingId = eventIdtlt;
                deviceRawEvent.FurtherInfo = $"FurtherInfo_{offsetDays}-{currEvent}";
                deviceRawEvent.Id = $"ID_{offsetDays}-{currEvent}";
                deviceRawEvent.Info = new DeviceEventInfoV1()
                {
                    Queue = MdmDeviceEventQueue.Metrological,
                    RawCode = $"RawCode_{offsetDays}-{currEvent}",
                    RawDescription = $"RawDescription_{offsetDays}-{currEvent}",
                    Timing = MdmDeviceEventTiming.SnapshotDate,
                    Value = MdmDeviceEvent.AuxiliaryNInputActive,
                    ProgressiveValue = 0
                };
                dataSet.Add(deviceRawEvent);
            }

            return dataSet;
        }

        private void RunDeviceEventsVirtualServiceTasks(IDeviceEventV1UnitOfWork uow, IDeviceDataV1UnitOfWork uowDeviceData, ICompanyV1UnitOfWork uowCompanies, IAlarmSettingsV1UnitOfWork uowAlarmSettings, CancellationToken cancellationToken)
        {
            var configuration = VirtualServiceConfigurationFactory.DefaultDeviceDiagnosticVirtualServiceConfiguration();
            var mock = MockUtils.CreateVirtualServiceMock<DeviceDiagnosticVirtualService, DeviceDiagnosticVirtualServiceConfiguration>(uow, configuration, cancellationToken);

            var deviceEventUnitOfWork = new DeviceEventV1UnitOfWork(uow);
            mock.Setup(x => x.BuildDeviceEventV1UnitOfWork()).Returns(deviceEventUnitOfWork);
            var deviceDataUnitOfWork = new DeviceDataV1UnitOfWork(uowDeviceData);
            mock.Setup(x => x.BuildDeviceDataV1UnitOfWork()).Returns(deviceDataUnitOfWork);
            var companyUnitOfWork = new CompanyV1UnitOfWork(uowCompanies);
            mock.Setup(x => x.GetCompanyV1UnitOfWork()).Returns(companyUnitOfWork);
            var settingsUnitOfWork = new AlarmSettingsV1UnitOfWork(uowAlarmSettings);
            mock.Setup(x => x.GetAlarmSettingsV1UnitOfWork()).Returns(settingsUnitOfWork);
            var virtualService = mock.Object;
            configuration.DeviceEventsImport.Enabled = true;
            virtualService.Start();
            Task.WaitAll(virtualService.ShowVirtualServices);

            configuration = VirtualServiceConfigurationFactory.DefaultDeviceDiagnosticVirtualServiceConfiguration();
            mock = MockUtils.CreateVirtualServiceMock<DeviceDiagnosticVirtualService, DeviceDiagnosticVirtualServiceConfiguration>(uow, configuration, cancellationToken);
            deviceEventUnitOfWork = new DeviceEventV1UnitOfWork(uow);
            mock.Setup(x => x.BuildDeviceEventV1UnitOfWork()).Returns(deviceEventUnitOfWork);
            deviceDataUnitOfWork = new DeviceDataV1UnitOfWork(uowDeviceData);
            mock.Setup(x => x.BuildDeviceDataV1UnitOfWork()).Returns(deviceDataUnitOfWork);
            companyUnitOfWork = new CompanyV1UnitOfWork(uowCompanies);
            mock.Setup(x => x.GetCompanyV1UnitOfWork()).Returns(companyUnitOfWork);
            settingsUnitOfWork = new AlarmSettingsV1UnitOfWork(uowAlarmSettings);
            mock.Setup(x => x.GetAlarmSettingsV1UnitOfWork()).Returns(settingsUnitOfWork);
            virtualService = mock.Object;
            configuration.DeviceEventsProcessing.Enabled = true;
            virtualService.Start();
            Task.WaitAll(virtualService.ShowVirtualServices);
        }
    }
}