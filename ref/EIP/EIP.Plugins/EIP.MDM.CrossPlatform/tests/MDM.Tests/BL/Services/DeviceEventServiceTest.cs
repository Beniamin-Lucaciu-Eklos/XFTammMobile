using Newtonsoft.Json;
using SimpleOrm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RetiAmmProxy;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Companies;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceEvents;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_SCFG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx.M_UEVET;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx.M_UEVETH;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceEvents;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TerranovaRetiAMM;
using Terranova.EIP.Plugin.MDM.Tests.Performances;
using Terranova.EIP.Plugin.MDM.Tests.VirtualServices.Mocks;
using Terranova.EIP.Plugin.MDM.VirtualServices;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using TUFramework.Logging;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class DeviceEventServiceTest : MdmNonParallelTester
    {
        [Fact]
        public void DeviceEventService_Popolate()
        {
            try
            {
                using (var uow = DependencyResolverV1.GetDeviceEventV1UnitOfWork(TestContext))
                {
                    uow.Transactional(inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_EEVE");

                        var settings = new TrnDataItemOutcomeSettings();

                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);
                        var ute = UTEDB.Load(new UTEKEY() { IDN = SampleORM.SampleIDN, KUT = SampleORM.SampleKUT }, uow) ?? UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN), uow);
                        var mse = MSEDB.Load(new MSEKEY() { IDN = ute.IDN, KSE = SampleORM.SampleKSE }, uow) ?? MSEDB.Create(SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context), uow);

                        var rawItems = new List<DeviceEventRawDataV1>();

                        int itemsCount = 3;
                        for (int i = 0; i < itemsCount; i++)
                        {
                            var raw = new DeviceEventRawDataV1();
                            raw.Timestamp = new DateTime(2022, 3, 15, 12, 10, 0);
                            raw.DeviceCommunicationDate = DateTime.Now;
                            raw.DeviceSerialNumber = raw.RemoteReadingId = mse.CODMSE;
                            raw.FurtherInfo = $"FurtherInfo_{i}";
                            raw.Id = $"ID_{i}";
                            raw.Info = new DeviceEventInfoV1()
                            {
                                Queue = Tamm.Abstractions.MdmDeviceEventQueue.Metrological,
                                RawCode = $"RawCode_{i}",
                                RawDescription = $"RawDescription_{i}",
                                Timing = Tamm.Abstractions.MdmDeviceEventTiming.SnapshotDate,
                                Value = Tamm.Abstractions.MdmDeviceEvent.AuxiliaryNInputActive
                            };

                            rawItems.Add(raw);
                        }

                        uow.DeviceEventV1Service.CreateForDataSet(rawItems, MdmExternalDataSource.Hes, settings);

                        var qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_EEVE");
                        int tot = qb.QuerySingle<int>();
                        Assert.True(tot == itemsCount, "Error on bulk insert");

                        CleanUpDbTables(uow, "M_EEVE");
                        rawItems = new List<DeviceEventRawDataV1>();
                        {
                            var raw = new DeviceEventRawDataV1();
                            raw.Timestamp = new DateTime(2022, 3, 20, 10, 0, 0);
                            raw.DeviceCommunicationDate = DateTime.Now;
                            raw.DeviceSerialNumber = null;
                            raw.FurtherInfo = $"FurtherInfo_new";
                            raw.Id = "newData";
                            raw.Info = new DeviceEventInfoV1()
                            {
                                Queue = Tamm.Abstractions.MdmDeviceEventQueue.Metrological,
                                RawCode = $"RawCode_new",
                                RawDescription = $"RawDescription_new",
                                Timing = Tamm.Abstractions.MdmDeviceEventTiming.SnapshotDate,
                                Value = Tamm.Abstractions.MdmDeviceEvent.AuxiliaryNInputActive,
                                ProgressiveValue = 10,
                            };
                            raw.RemoteReadingId = mse.CODMSE;
                            rawItems.Add(raw);
                        }

                            var rawWithWrongParameter = new DeviceEventRawDataV1();
                            rawWithWrongParameter.Timestamp = new DateTime(2022, 3, 21, 11, 50, 0);
                            rawWithWrongParameter.DeviceCommunicationDate = DateTime.Now;
                            rawWithWrongParameter.DeviceSerialNumber = mse.CODMSE;
                            rawWithWrongParameter.FurtherInfo = "further";
                            rawWithWrongParameter.Id = "witherror";
                            rawWithWrongParameter.Info = new DeviceEventInfoV1()
                            {
                                Queue = Tamm.Abstractions.MdmDeviceEventQueue.Metrological,
                                RawCode = string.Empty,
                                RawDescription = $"RawDescription_error",
                                Timing = Tamm.Abstractions.MdmDeviceEventTiming.SnapshotDate,
                                Value = Tamm.Abstractions.MdmDeviceEvent.AuxiliaryNInputActive
                            };
                            rawWithWrongParameter.RemoteReadingId = "";
                        rawItems.Add(rawWithWrongParameter);

                        var res = uow.DeviceEventV1Service.CreateForDataSet(rawItems, MdmExternalDataSource.Hes, settings);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_EEVE");
                        Assert.True(qb.QuerySingle<int>() == 1, "Error on bulk insert");

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }
        }

        [Fact]
        public void DeviceEventService_ValidateTest()
        {
            try
            {
                using (var uow = DependencyResolverV1.GetDeviceEventV1UnitOfWork(TestContext))
                {
                    uow.Transactional(inTransaction =>
                    {
                        MdmTester.CleanUpDbTables(uow, "M_EEVE");
                        var settings = new TrnDataItemOutcomeSettings();
                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);
                        var ute = UTEDB.Load(new UTEKEY() { IDN = SampleORM.SampleIDN, KUT = SampleORM.SampleKUT }, uow) ?? UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN), uow);
                        var mse = MSEDB.Load(new MSEKEY() { IDN = ute.IDN, KSE = SampleORM.SampleKSE }, uow) ?? MSEDB.Create(SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context), uow);

                        List<DeviceEventRawDataV1> lstRaws = new List<DeviceEventRawDataV1>();

                        //Deviceserialnumber and RemoteReadingID are null
                        {
                            var raw = new DeviceEventRawDataV1();
                            raw.Timestamp = DateTime.Now;
                            raw.DeviceCommunicationDate = DateTime.Now;
                            raw.DeviceSerialNumber = null;
                            raw.FurtherInfo = $"FurtherInfo_1";
                            raw.Id = $"ID_1";
                            raw.Info = new DeviceEventInfoV1()
                            {
                                Queue = Tamm.Abstractions.MdmDeviceEventQueue.Metrological,
                                RawCode = $"RawCode_2",
                                RawDescription = $"RawDescription_2"
                                            ,
                                Timing = Tamm.Abstractions.MdmDeviceEventTiming.SnapshotDate,
                                Value = Tamm.Abstractions.MdmDeviceEvent.AuxiliaryNInputActive
                            };
                            raw.RemoteReadingId = null;

                            lstRaws.Add(raw);
                        }

                        //timestamp null
                        {
                            var raw = new DeviceEventRawDataV1();
                            //raw.Timestamp = DateTime.Now;
                            raw.DeviceCommunicationDate = DateTime.Now;
                            raw.DeviceSerialNumber = mse.CODMSE;
                            raw.FurtherInfo = $"FurtherInfo_1";
                            raw.Id = $"ID_2";
                            raw.Info = new DeviceEventInfoV1()
                            {
                                Queue = Tamm.Abstractions.MdmDeviceEventQueue.Metrological,
                                RawCode = $"RawCode_2",
                                RawDescription = $"RawDescription_2",
                                Timing = Tamm.Abstractions.MdmDeviceEventTiming.SnapshotDate,
                                Value = Tamm.Abstractions.MdmDeviceEvent.AuxiliaryNInputActive
                            };
                            raw.RemoteReadingId = "";

                            lstRaws.Add(raw);
                        }

                        //Info null
                        {
                            var raw = new DeviceEventRawDataV1();
                            raw.Timestamp = DateTime.Now;
                            raw.DeviceCommunicationDate = DateTime.Now;
                            raw.DeviceSerialNumber = "";
                            raw.FurtherInfo = $"FurtherInfo_1";
                            raw.Id = $"ID_3";
                            raw.Info = null;
                            raw.RemoteReadingId = mse.CODMSE;

                            lstRaws.Add(raw);
                        }

                        //RawCode null
                        {
                            var raw = new DeviceEventRawDataV1();
                            raw.Timestamp = DateTime.Now;
                            raw.DeviceCommunicationDate = DateTime.Now;
                            raw.DeviceSerialNumber = mse.CODMSE;
                            raw.FurtherInfo = $"FurtherInfo_1";
                            raw.Id = $"ID_4";
                            raw.Info = new DeviceEventInfoV1()
                            {
                                Queue = Tamm.Abstractions.MdmDeviceEventQueue.Metrological,
                                RawCode = "",
                                RawDescription = $"RawDescription_2"
                                            ,
                                Timing = Tamm.Abstractions.MdmDeviceEventTiming.SnapshotDate,
                                Value = Tamm.Abstractions.MdmDeviceEvent.AuxiliaryNInputActive
                            };
                            raw.RemoteReadingId = "";

                            lstRaws.Add(raw);
                        }

                        //Queue null
                        {
                            var raw = new DeviceEventRawDataV1();
                            raw.Timestamp = DateTime.Now;
                            raw.DeviceCommunicationDate = DateTime.Now;
                            raw.DeviceSerialNumber = mse.CODMSE;
                            raw.FurtherInfo = $"FurtherInfo_1";
                            raw.Id = $"ID_5";
                            raw.Info = new DeviceEventInfoV1()
                            {
                                //Queue = Tamm.Abstractions.MdmDeviceEventQueue.Metrological,
                                RawCode = $"RawCode_2",
                                RawDescription = $"RawDescription_2"
                                            ,
                                Timing = Tamm.Abstractions.MdmDeviceEventTiming.SnapshotDate,
                                Value = Tamm.Abstractions.MdmDeviceEvent.AuxiliaryNInputActive
                            };
                            raw.RemoteReadingId = mse.IDTLT;

                            lstRaws.Add(raw);
                        }

                        //Timing null
                        {
                            var raw = new DeviceEventRawDataV1();
                            raw.Timestamp = DateTime.Now;
                            raw.DeviceCommunicationDate = DateTime.Now;
                            raw.DeviceSerialNumber = mse.CODMSE;
                            raw.FurtherInfo = $"FurtherInfo_1";
                            raw.Id = $"ID_6";
                            raw.Info = new DeviceEventInfoV1()
                            {
                                Queue = Tamm.Abstractions.MdmDeviceEventQueue.Metrological,
                                RawCode = $"RawCode_2",
                                RawDescription = $"RawDescription_2",
                                //Timing = Tamm.Abstractions.MdmDeviceEventTiming.SnapshotDate,
                                Value = Tamm.Abstractions.MdmDeviceEvent.AuxiliaryNInputActive
                            };
                            raw.RemoteReadingId = mse.IDTLT;

                            lstRaws.Add(raw);
                        }

                        //info.value null
                        {
                            var raw = new DeviceEventRawDataV1();
                            raw.Timestamp = DateTime.Now;
                            raw.DeviceCommunicationDate = DateTime.Now;
                            raw.DeviceSerialNumber = mse.CODMSE;
                            raw.FurtherInfo = $"FurtherInfo_1";
                            raw.Id = $"ID_7";
                            raw.Info = new DeviceEventInfoV1()
                            {
                                Queue = Tamm.Abstractions.MdmDeviceEventQueue.Metrological,
                                RawCode = $"RawCode_2",
                                RawDescription = $"RawDescription_2",
                                Timing = Tamm.Abstractions.MdmDeviceEventTiming.SnapshotDate,
                                //Value = Tamm.Abstractions.MdmDeviceEvent.AuxiliaryNInputActive
                            };
                            raw.RemoteReadingId = mse.IDTLT;

                            lstRaws.Add(raw);
                        }

                        //info.RawDescription null
                        {
                            var raw = new DeviceEventRawDataV1();
                            raw.Timestamp = DateTime.Now;
                            raw.DeviceCommunicationDate = DateTime.Now;
                            raw.DeviceSerialNumber = mse.CODMSE;
                            raw.FurtherInfo = $"FurtherInfo_1";
                            raw.Id = $"ID_8";
                            raw.Info = new DeviceEventInfoV1()
                            {
                                Queue = Tamm.Abstractions.MdmDeviceEventQueue.Metrological,
                                RawCode = $"RawCode_2",
                                //RawDescription = $"RawDescription_2",
                                Timing = Tamm.Abstractions.MdmDeviceEventTiming.SnapshotDate,
                                Value = Tamm.Abstractions.MdmDeviceEvent.AuxiliaryNInputActive
                            };
                            raw.RemoteReadingId = mse.IDTLT;

                            lstRaws.Add(raw);
                        }
                        var res = uow.DeviceEventV1Service.CreateForDataSet(lstRaws, MdmExternalDataSource.Hes, settings);

                        foreach (var item in res.Data)
                        {
                            Assert.True(item.Status == TrnDataOutcomeStatus.Error && (item.Error.ErrorCode.Contains("Missing") || item.Error.ErrorCode.Contains("Wrong")), $"Error on Validate data {item.Id}");
                        }

                        var qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_EEVE");
                        Assert.True(qb.QuerySingle<int>() == 0, "Error on Validate: there are events inserted");

                        //Test Inserted data
                        {
                            lstRaws.Clear();
                            var raw = new DeviceEventRawDataV1();
                            raw.Timestamp = DateTime.Now.AddSeconds(4);
                            raw.DeviceCommunicationDate = DateTime.Now.AddSeconds(11);
                            raw.DeviceSerialNumber = mse.CODMSE;
                            raw.FurtherInfo = $"FurtherInfo_1";
                            raw.Id = $"ID_2";
                            raw.Info = new DeviceEventInfoV1()
                            {
                                Queue = Tamm.Abstractions.MdmDeviceEventQueue.Metrological,
                                RawCode = $"RawCode_2",
                                RawDescription = $"RawDescription_2"
                                            ,
                                Timing = Tamm.Abstractions.MdmDeviceEventTiming.SnapshotDate,
                                Value = Tamm.Abstractions.MdmDeviceEvent.AuxiliaryNInputActive
                            };
                            raw.RemoteReadingId = mse.IDTLT;
                            lstRaws.Add(raw);
                            res = uow.DeviceEventV1Service.CreateForDataSet(lstRaws, MdmExternalDataSource.Hes, settings);

                            qb.Append(@$" 
                                select * 
                                from M_EEVE 
                                where CODMSE='{raw.DeviceSerialNumber}' and DTE = '{raw.Timestamp.Value.GetDbValue(TUFramework.TerranovaORM.StringDateMode.yyyyMMddHHmmss)}' and EGID = {(int)raw.Info.Value} and EQUE = '{raw.Info.Queue.Value.GetDbValue()}' and IDTLT = '{raw.RemoteReadingId}' and MCODE = '{raw.Info.RawCode}' ");
                            var testFromDal = qb.Search<M_EEVE>().FirstOrDefault();
                            Assert.True(testFromDal != null && !testFromDal.CODMSE.IsNullOrWhiteSpace());

                            Assert.True(testFromDal.DTC.PackDateTimeSec() == raw.DeviceCommunicationDate.PackDateTimeSec(), "DTC == raw.DeviceCommunicationDate not equal");
                            Assert.True(testFromDal.DTR != DateTime.MinValue, "Error on Validate: there are events inserted");
                            Assert.True(testFromDal.FINFO == raw.FurtherInfo);
                            Assert.True(testFromDal.MDES == raw.Info.RawDescription, "MDES == raw.Info.RawDescription not equal");
                            Assert.True(testFromDal.RSRC == MdmExternalDataSource.Hes, "RSRC == MdmExternalDataSource.Hes not equal");
                            Assert.True(testFromDal.TMG == raw.Info.Timing, "Raw not equal");
                        }

                        //Test not mandatory data data ID, FurtherInfo, DeviceCommunication date, 
                        {
                            lstRaws.Clear();
                            var raw = new DeviceEventRawDataV1();
                            raw.Timestamp = DateTime.Now.AddSeconds(10);
                            //raw.DeviceCommunicationDate = DateTime.Now.AddSeconds(11);
                            raw.DeviceSerialNumber = mse.CODMSE;
                            //raw.FurtherInfo = $"FurtherInfo_1";
                            raw.Id = $"ID_5";
                            raw.Info = new DeviceEventInfoV1()
                            {
                                Queue = Tamm.Abstractions.MdmDeviceEventQueue.Metrological,
                                RawCode = $"RawCode_2",
                                RawDescription = $"RawDescription_2",
                                Timing = Tamm.Abstractions.MdmDeviceEventTiming.SnapshotDate,
                                Value = Tamm.Abstractions.MdmDeviceEvent.AuxiliaryNInputActive
                            };
                            raw.RemoteReadingId = mse.IDTLT;
                            lstRaws.Add(raw);
                            res = uow.DeviceEventV1Service.CreateForDataSet(lstRaws, MdmExternalDataSource.Hes, settings);

                            qb.Append(@$" 
                                select * 
                                from M_EEVE 
                                where CODMSE='{raw.DeviceSerialNumber}' and DTE = '{raw.Timestamp.Value.GetDbValue(TUFramework.TerranovaORM.StringDateMode.yyyyMMddHHmmss)}' and EGID = {(int)raw.Info.Value} and EQUE = '{raw.Info.Queue.Value.GetDbValue()}' and IDTLT = '{raw.RemoteReadingId}' and MCODE = '{raw.Info.RawCode}' ");
                            var testFromDal = qb.Search<M_EEVE>().FirstOrDefault();
                            Assert.True(testFromDal != null && !testFromDal.CODMSE.IsNullOrWhiteSpace());

                            Assert.True(testFromDal.DTC.PackDateTimeSec() == raw.DeviceCommunicationDate.PackDateTimeSec(), "DTC.PackDateTimeSec() == raw.DeviceCommunicationDate not equal");
                            Assert.True(testFromDal.DTR != DateTime.MinValue, "DTR is null");
                            Assert.True(testFromDal.FINFO.IsNullOrWhiteSpace(), "Finfo not is empty");
                            Assert.True(testFromDal.MDES == raw.Info.RawDescription, "MDES == raw.Info.RawDescription not equal");
                            Assert.True(testFromDal.RSRC == MdmExternalDataSource.Hes, "RSRC == MdmExternalDataSource.Hes not equal");
                            Assert.True(testFromDal.TMG == raw.Info.Timing, "TMG == raw.Info.Timing not equal");
                        }

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }
        }

        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task DeviceEventService_TestImportAsync(CancellationToken cancellationToken)
        {
            try
            {
                using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                     {
                        CleanUpDbTables(uow, "MSE", "M_EEVE", "M_EEVER", "M_IEVEP", "M_IEVEPH", "M_IEVE");

                         var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);

                        StressTestsHelper.FillDbWithMeterData(MdmServiceKind.Electric, 3, uow);

                        var service = BuildDeviceEventService(uow);

                        var mseItems = MSEDB.Search(null, null, null, 0, uow);

                         var dataSet = new List<DeviceEventRawDataV1>();

                        var index = 1;
                        foreach (var mse in mseItems)
                         {
                             var raw = new DeviceEventRawDataV1();
                            raw.Timestamp = DateTime.Now.AddSeconds(-index);
                             raw.DeviceCommunicationDate = DateTime.Now;
                             raw.DeviceSerialNumber = mse.CODMSE;
                            raw.FurtherInfo = $"FurtherInfo_{index}";
                            raw.Id = $"ID_{index}";
                             raw.Info = new DeviceEventInfoV1()
                             {
                                 Queue = Tamm.Abstractions.MdmDeviceEventQueue.Metrological,
                                RawCode = $"RawCode_{index}",
                                RawDescription = $"RawDescription_{index}",
                                 Timing = Tamm.Abstractions.MdmDeviceEventTiming.SnapshotDate,
                                 Value = Tamm.Abstractions.MdmDeviceEvent.AuxiliaryNInputActive,
                                ProgressiveValue = (uint?)index
                             };
                             raw.RemoteReadingId = mse.IDTLT;

                             dataSet.Add(raw);
                            index++;
                        }

                        var nonExistingDevicesCount = 5;

                        for (int i = 0; i < nonExistingDevicesCount; i++)
                        {
                            var raw = new DeviceEventRawDataV1();
                            raw.Timestamp = DateTime.Now.AddSeconds(-index);
                            raw.DeviceCommunicationDate = DateTime.Now;
                            raw.DeviceSerialNumber = raw.DeviceSerialNumber = TrnRandom.Next().ToString("0000000000000000").Substring(0, 16);
                            raw.FurtherInfo = $"FurtherInfo_{index}";
                            raw.Id = $"ID_{index}";
                            raw.Info = new DeviceEventInfoV1()
                            {
                                Queue = Tamm.Abstractions.MdmDeviceEventQueue.Metrological,
                                RawCode = $"RawCode_{index}",
                                RawDescription = $"RawDescription_{index}",
                                Timing = Tamm.Abstractions.MdmDeviceEventTiming.SnapshotDate,
                                Value = Tamm.Abstractions.MdmDeviceEvent.AuxiliaryNInputActive,
                                ProgressiveValue = (uint?)index
                            };

                            dataSet.Add(raw);
                            index++;
                         }

                         service.CreateForDataSet(dataSet, MdmExternalDataSource.Hes, new TrnDataItemOutcomeSettings() { });

                         var qb = uow.CreateQueryBuilder();
                         qb.Append($@"select count(*) from M_EEVE");
                        Assert.True(qb.QuerySingle<int>() == dataSet.Count, "Error on insert M_EEVE");

                        await service.ImportItemsAsync(2, 5, cancellationToken).ConfigureAwait(false);

                        qb.Append($@"select count(*) from M_EEVER");
                        Assert.True(qb.QuerySingle<int>() == nonExistingDevicesCount, "Error on insert M_EEVER");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_IEVEP");
                        Assert.True(qb.QuerySingle<int>() == dataSet.Count - nonExistingDevicesCount, "Error on insert M_IEVEP");

                         qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_EEVE");
                        Assert.True(qb.QuerySingle<int>() == 0, "Error on delete M_EEVE");

                         inTransaction.Cancel = true;
                     });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }
        }

        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task DeviceEventService_TestProcessingAsync(CancellationToken cancellationToken)
        {
            try
            {
                using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "MSE", "M_EEVE", "M_EEVER", "M_IEVEP", "M_IEVEPH", "M_IEVE", "M_IEVEA");

                        var dtNow = DateTime.Now;

                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);

                        StressTestsHelper.FillDbWithMeterData(MdmServiceKind.Electric, 4, uow);

                        var service = BuildDeviceEventService(uow);

                        var mseItems = MSEDB.Search(null, null, null, 0, uow);

                        // add already existing event
                        var ieveItems = new List<M_IEVE>();

                        var index = 1;

                        var ieve = new M_IEVE();
                        ieve.IDN = mseItems[0].IDN;
                        ieve.KSE = mseItems[0].KSE;
                        ieve.DTE = dtNow.AddSeconds(-index);
                        ieve.DTR = dtNow;
                        ieve.FINFO = $"FurtherInfo_{index}";
                        ieve.EQUE = Tamm.Abstractions.MdmDeviceEventQueue.Metrological;
                        ieve.EGID = MdmDeviceEvent.GenericError;
                        ieve.DTIM = dtNow;
                        ieve.RSRC = MdmExternalDataSource.Hes;
                        ieve.MCODE = $"RawCode_{index}";
                        ieve.MDES = $"RawDescription_{index}";
                        ieve.TMG = Tamm.Abstractions.MdmDeviceEventTiming.SnapshotDate;
                        ieveItems.Add(ieve);

                        M_IEVEDB.BulkInsert(ieveItems, uow);

                        // add already existing processing history
                        var now = DateTime.Now;
                        var ieveph = new M_IEVEPH();
                        ieveph.ID = 999999;
                        ieveph.DTP = now;
                        ieveph.FSTO = MdmDeviceEventProcessingStatus.Imported;
                        ieveph.FSTN = MdmDeviceEventProcessingStatus.Final;
                        ieveph.DTE = now.AddDays(-(DeviceDiagnosticVirtualServiceConfiguration.DefaultDeviceEventsCleanupDays + 1));
                        ieveph.IDN = SampleORM.SampleIDN;
                        ieveph.KSE = SampleORM.SampleKSE;
                        ieveph.EGID = MdmDeviceEvent.AtmosphericPressureSensorError;
                        ieveph.MCODE = "abc";
                        ieveph.EQUE = MdmDeviceEventQueue.Metrological;

                        var qb = uow.CreateQueryBuilder();

                        qb.Append($@"select count(*) from M_IEVE ");
                        Assert.True(qb.QuerySingle<int>() == ieveItems.Count, "Error on insert M_IEVE");

                        //add new events
                        var ievePItems = new List<M_IEVEP>();

                        foreach (var mse in mseItems)
                        {
                            var ieveP = new M_IEVEP();
                            ieveP.IDN = mse.IDN;
                            ieveP.KSE = mse.KSE;
                            ieveP.FST = MdmDeviceEventProcessingStatus.New;
                            ieveP.DTE = dtNow.AddSeconds(-index);
                            ieveP.DTR = dtNow;
                            ieveP.FINFO = $"FurtherInfo_{index}";
                            ieveP.EQUE = Tamm.Abstractions.MdmDeviceEventQueue.Metrological;

                            switch (index)
                            {
                                case 1:
                                    ieveP.EGID = MdmDeviceEvent.GenericError;
                                    break;
                                case 2:
                                    ieveP.EGID = MdmDeviceEvent.InvalidClock;
                                    break;
                                case 3:
                                    ieveP.EGID = MdmDeviceEvent.ClockSynchroOK;
                                    break;
                                default:
                                    ieveP.EGID = MdmDeviceEvent.ChangedParameters;
                                    break;
                            }

                            ieveP.UCD = dtNow;
                            ieveP.RSRC = MdmExternalDataSource.Hes;
                            ieveP.MCODE = $"RawCode_{index}";
                            ieveP.MDES = $"RawDescription_{index}";
                            ieveP.TMG = Tamm.Abstractions.MdmDeviceEventTiming.SnapshotDate;

                            ievePItems.Add(ieveP);
                            index++;
                        }

                        // Directly add the settings in the dictionary without reading it from services
                        DeviceEventAlarmElectricSettingsV1 alarmSettings = new()
                        {
                            Settings = new List<DeviceEventAlarmSettingsV1>()
                        {
                                new DeviceEventAlarmSettingsV1() {
                                    Category = MdmAlarmCategory.Others,
                                    IsEnabled = true,
                                    Events = new List<MdmDeviceEvent>() { MdmDeviceEvent.InvalidClock, MdmDeviceEvent.DeviceReset }
                                },
                                new DeviceEventAlarmSettingsV1() {
                                    Category = MdmAlarmCategory.Others,
                                    IsEnabled = true,
                                    Events = new List<MdmDeviceEvent>() { MdmDeviceEvent.DBReset, MdmDeviceEvent.ClockSynchroOK }
                                },
                                new DeviceEventAlarmSettingsV1() {
                                    Category = MdmAlarmCategory.Others,
                                    IsEnabled = false,
                                    Events = new List<MdmDeviceEvent>() { MdmDeviceEvent.ChangedParameters, MdmDeviceEvent.ClosedValve }
                                }
                            }
                        };
                        var settingsForElectricity = new Dictionary<string, DeviceEventAlarmElectricSettingsV1>();
                        settingsForElectricity.Add(SampleORM.SampleIDN, alarmSettings);
                        var deviceEventAlarmSettings = new DeviceEventAlarmSettingsHelperV1(() => new List<CompanyV1>(), (companyId, settingService) => new DeviceEventAlarmElectricSettingsV1(), (companyId) => uow.Framework.GetCompanyInternalIdFromId(companyId), settingsForElectricity);

                        M_IEVEPDB.BulkInsert(ievePItems, uow);

                        qb.Append($@"select count(*) from M_IEVEP where FST = 'N' ");
                        Assert.True(qb.QuerySingle<int>() == ievePItems.Count, "Error on insert M_IEVEP");

                        await service.ProcessNewItemsAsync(2, 5, cancellationToken).ConfigureAwait(false);

                        qb.Append($@"select count(*) from M_IEVEP where FST = 'I' ");
                        Assert.True(qb.QuerySingle<int>() == ievePItems.Count - 1, "Error on processing M_IEVEP from 'N' to 'I' ");

                        qb.Append($@"select count(*) from M_IEVEPH where FSTO = 'N' and FSTN = 'I' ");
                        Assert.True(qb.QuerySingle<int>() == ievePItems.Count - 1, "Error on record on M_IEVEPH from 'N' to 'I' ");

                        qb.Append($@"select count(*) from M_IEVE where IDN = '{sinfo.IDN}' ");
                        Assert.True(qb.QuerySingle<int>() == ievePItems.Count, "Error on insert M_IEVE ");

                        await service.ProcessForAlarmGenerationAsync(2, 5, deviceEventAlarmSettings, cancellationToken).ConfigureAwait(false);

                        qb.Append($@"select count(*) from M_IEVEPH where FSTO = 'I' and FSTN = 'F' ");
                        Assert.True(qb.QuerySingle<int>() == ievePItems.Count - 1, "Error on record on M_IEVEPH from 'I' to 'F' ");

                        qb.Append($@"select count(*) from M_IEVEPH where FSTO = 'I' and FSTN = 'F' ");
                        Assert.True(qb.QuerySingle<int>() == ievePItems.Count - 1, "Error on record on M_IEVEPH from 'I' to 'F' ");

                        qb.Append($@"select * from M_IEVEPH");
                        var mievephs = qb.Search<M_IEVEPH>();
                        var historySize = mievephs.Count();

                        qb.Append("INSERT INTO M_IEVEPH (ID, DTP, FSTO, FSTN, DTE, IDN, KSE, EGID, MCODE, EQUE) values (@ID, @DTP, @FSTO, @FSTN, @DTE, @IDN, @KSE, @EGID, @MCODE, @EQUE)");
                        qb.AddParams(ieveph);
                        var rawsAffected = qb.Execute();
                        Assert.Equal(1, rawsAffected);

                        qb.Append($@"select * from M_IEVEPH");
                        mievephs = qb.Search<M_IEVEPH>();
                        Assert.Equal(historySize + 1, mievephs.Count);

                        await service.DeviceEventsCleanupAsync(2, 5, DeviceDiagnosticVirtualServiceConfiguration.DefaultDeviceEventsCleanupDays, cancellationToken).ConfigureAwait(false);

                        qb.Append($@"select * from M_IEVEPH");
                        mievephs = qb.Search<M_IEVEPH>();
                        Assert.Equal(historySize, mievephs.Count);

                        qb.Append($@"select count(*) from M_IEVEP ");
                        Assert.True(qb.QuerySingle<int>() == 0, "Error on removing processed M_IEVEP ");

                        qb.Append($@"select count(*) from M_IEVEA ");
                        Assert.True(qb.QuerySingle<int>() == 2, "Error on inserting in M_IEVEA ");

                        qb.Append($@"select * from M_IEVEA");
                        var mieveas = qb.Search<M_IEVEA>();

                        qb.Append($@"select * from M_IEVE");
                        var mieves = qb.Search<M_IEVE>();

                        Assert.Equal(2, mieveas.Count);

                        foreach (var mievea in mieveas) {
                            AssertEqual(mieves.First(item => item.KSE == mievea.KSE), mievea);
                        }

                        // with no data to process...
                        await service.ProcessNewItemsAsync(2, 5, cancellationToken).ConfigureAwait(false);
                        await service.ProcessForAlarmGenerationAsync(2, 5, deviceEventAlarmSettings, cancellationToken).ConfigureAwait(false);
                        
                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }
        }

        private void AssertEqual(M_IEVE mieve, M_IEVEA mievea)
        {
            Assert.Equal(mieve.DTE, mievea.DTE);
            Assert.Equal(mieve.IDN, mievea.IDN);
            Assert.Equal(mieve.KSE, mievea.KSE);
            Assert.Equal(mieve.EGID, mievea.EGID);
            Assert.Equal(mieve.MCODE, mievea.MCODE);
            Assert.Equal(mieve.EQUE, mievea.EQUE);
            Assert.Equal(mieve.MDES, mievea.MDES);
            Assert.Equal(mieve.TMG, mievea.TMG);
            Assert.Equal(mieve.PROG, mievea.PROG);
            Assert.Equal(mieve.KUT, mievea.KUT);
            Assert.Equal(mieve.DTR, mievea.DTR);
            Assert.Equal(mieve.RSRC, mievea.RSRC);
            Assert.Equal(mieve.DTC, mievea.DTC);
            Assert.Equal(mieve.FINFO, mievea.FINFO);
        }

        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task DeviceEventService_TestVirtualServiceAsync(CancellationToken cancellationToken)
        {
            try
            {
                var testContext = TestContext;
                using (var uow = DependencyResolverV1.GetDeviceEventV1UnitOfWork(testContext))
                using (var uowDeviceData = DependencyResolverV1.GetDeviceDataV1UnitOfWork(uow))
                using (var companiesUow = DependencyResolverV1.GetCompanyV1UnitOfWork(uow))
                using (var alarmSettingsUow = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_EEVE", "M_EEVER", "M_IEVEP", "M_IEVEPH", "M_IEVE");

                        var dtNow = DateTime.Now;

                        var settings = new TrnDataItemOutcomeSettings();

                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);
                        var ute = UTEDB.Load(new UTEKEY() { IDN = SampleORM.SampleIDN, KUT = SampleORM.SampleKUT }, uow) ?? UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN), uow);
                        var mse = MSEDB.Load(new MSEKEY() { IDN = ute.IDN, KSE = SampleORM.SampleKSE }, uow) ?? MSEDB.Create(SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, SampleORM.SampleIDN, "TESTDeviceEvent"), uow);
                        var mmu = MMUDB.Create(SampleORM.BuildSampleMMU(ute, mse, uow.Context), uow);

                        List<DeviceEventRawDataV1> lstRaws = new List<DeviceEventRawDataV1>();

                        var raw = new DeviceEventRawDataV1();
                        raw.Timestamp = dtNow.AddSeconds(1);
                        raw.DeviceCommunicationDate = DateTime.Now;
                        raw.DeviceSerialNumber = mse.CODMSE;
                        raw.FurtherInfo = $"FurtherInfo_1";
                        raw.Id = $"ID_1";
                        raw.Info = new DeviceEventInfoV1()
                        {
                            Queue = Tamm.Abstractions.MdmDeviceEventQueue.Metrological,
                            RawCode = $"RawCode_2",
                            RawDescription = $"RawDescription_2",
                            ProgressiveValue = 100,
                            Timing = Tamm.Abstractions.MdmDeviceEventTiming.SnapshotDate,
                            Value = Tamm.Abstractions.MdmDeviceEvent.AuxiliaryNInputActive
                        };
                        raw.RemoteReadingId = mse.IDTLT;

                        lstRaws.Add(raw);

                        var res = uow.DeviceEventV1Service.CreateForDataSet(lstRaws, MdmExternalDataSource.Hes, settings);

                        RunDeviceEventsVirtualServiceTasks(uow, uowDeviceData, companiesUow, alarmSettingsUow, cancellationToken);

                        var qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_EEVE");
                        Assert.True(qb.QuerySingle<int>() == 0, "Error on import Events, external events must be zero");

                        qb.Append($@"select * from M_IEVE");
                        var lst = qb.Search<M_IEVE>();
                        var inserted = lst[0];

                        Assert.True(inserted.DTC.PackDateTimeSec() == raw.DeviceCommunicationDate.PackDateTimeSec(), "DTC == DeviceCommunicationDate not equal");
                        Assert.True(inserted.DTR != DateTime.MinValue, "Receiving date must be valirized");
                        Assert.True(inserted.FINFO == raw.FurtherInfo);
                        Assert.True(inserted.KUT != "#####", "KUT must be valorized");
                        Assert.True(inserted.KSE != "#####", "KSE must be valorized");
                        Assert.True(inserted.IDN != "####", "IDN must be valorized");
                        Assert.True(inserted.MDES == raw.Info.RawDescription, "MDES == raw.Info.RawDescription not equal");
                        Assert.True(inserted.RSRC == MdmExternalDataSource.Hes, "RSRC == MdmExternalDataSource.Hes not equal");
                        Assert.True(inserted.TMG == raw.Info.Timing, "Raw not equal");
                        Assert.True(inserted.EGID == raw.Info.Value, "Egid = Info.Value not equal");
                        Assert.True(inserted.DTE.PackDateTimeSec() == raw.Timestamp.PackDateTimeSec(), "DTE == Timestamp not equal");
                        Assert.True(inserted.EQUE == raw.Info.Queue.Value, "EQUE == Info.Queue not equal");
                        Assert.True(inserted.MCODE == raw.Info.RawCode, "MCODE == Info.RawCode not equal");
                        Assert.True(inserted.PROG == (long)raw.Info.ProgressiveValue, "PROG == Info.ProgressiveValue not equal");

                        inTransaction.Cancel = true;
                        return Task.CompletedTask;
                    });
                }

                //TEST if IDN KSE not exit in MSE
                testContext = TestContext;
                using (var uow = DependencyResolverV1.GetDeviceEventV1UnitOfWork(testContext))
                using (var uowDeviceData = DependencyResolverV1.GetDeviceDataV1UnitOfWork(uow))
                using (var companiesUow = DependencyResolverV1.GetCompanyV1UnitOfWork(uow))
                using (var alarmSettingsUow = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_EEVE", "M_EEVER", "M_IEVEP", "M_IEVEPH", "M_IEVE");

                        var datetimeStart = DateTime.Now;

                        var settings = new TrnDataItemOutcomeSettings();

                        var deviceDataRawItems = new List<DeviceEventRawDataV1>();

                        var raw = new DeviceEventRawDataV1();
                        raw.Timestamp = datetimeStart.AddSeconds(1);
                        raw.DeviceCommunicationDate = DateTime.Now;
                        raw.DeviceSerialNumber = "FakeKSE";
                        raw.FurtherInfo = $"FurtherInfo_1";
                        raw.Id = $"ID_1";
                        raw.Info = new DeviceEventInfoV1()
                        {
                            Queue = Tamm.Abstractions.MdmDeviceEventQueue.Metrological,
                            RawCode = $"RawCode_2",
                            RawDescription = $"RawDescription_2"
                                        ,
                            Timing = Tamm.Abstractions.MdmDeviceEventTiming.SnapshotDate,
                            Value = Tamm.Abstractions.MdmDeviceEvent.AuxiliaryNInputActive
                        };
                        raw.RemoteReadingId = "FakeIDTLT";

                        deviceDataRawItems.Add(raw);

                        var res = uow.DeviceEventV1Service.CreateForDataSet(deviceDataRawItems, MdmExternalDataSource.Hes, settings);

                        RunDeviceEventsVirtualServiceTasks(uow, uowDeviceData, companiesUow, alarmSettingsUow, cancellationToken);

                        var qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_EEVE");
                        Assert.True(qb.QuerySingle<int>() == 0, "Error on import Events, external events must be zero");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_IEVE");
                        Assert.True(qb.QuerySingle<int>() == 0, "Error on import Events, external events must be zero");

                        inTransaction.Cancel = true;
                        return Task.CompletedTask;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message + "; " + ex.InnerException.Message);
            }
        }

        private void RunDeviceEventsVirtualServiceTasks(IDeviceEventV1UnitOfWork uow, IDeviceDataV1UnitOfWork uowDeviceData, ICompanyV1UnitOfWork uowCompanies, IAlarmSettingsV1UnitOfWork uowAlarmSettings, CancellationToken cancellationToken)
        {
            var configuration = VirtualServiceConfigurationFactory.DefaultDeviceDiagnosticVirtualServiceConfiguration();
            var mock = MockUtils.CreateVirtualServiceMock<DeviceDiagnosticVirtualService, DeviceDiagnosticVirtualServiceConfiguration>(uow, configuration, cancellationToken);
            var deviceEventV1UnitOfWork = new DeviceEventV1UnitOfWork(uow);
            mock.Setup(x => x.BuildDeviceEventV1UnitOfWork()).Returns(deviceEventV1UnitOfWork);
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
            deviceEventV1UnitOfWork = new DeviceEventV1UnitOfWork(uow);
            mock.Setup(x => x.BuildDeviceEventV1UnitOfWork()).Returns(deviceEventV1UnitOfWork);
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

        [Theory(Skip = "Only for massive operation "), MemberData(nameof(GetCancellationTokenNone))]
        public async Task DeviceEventService_MassiveTestAsync(CancellationToken cancellationToken)
        {
            try
            {
                using (var uow = DependencyResolverV1.GetDeviceEventV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        List<DeviceEventRawDataV1> lstRaws = new List<DeviceEventRawDataV1>();
                        var settings = new TrnDataItemOutcomeSettings();
                        for (int i = 0; i < 10; i++)
                        {
                            var datetimeStart = DateTime.Now;

                            var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);
                            var ute = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN, $"{i}UTEDeviceEvent"), uow);
                            var mse = MSEDB.Create(SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, SampleORM.SampleIDN, $"{i}MSEDeviceEvent"), uow);

                            var mmU = MMUDB.Create(SampleORM.BuildSampleMMU(ute, mse, uow.Context), uow);

                            for (int w = 0; w < 2; w++)
                            {
                                var raw = new DeviceEventRawDataV1();
                                raw.Timestamp = datetimeStart.AddSeconds(w);
                                raw.DeviceCommunicationDate = DateTime.Now;
                                raw.DeviceSerialNumber = mse.CODMSE;
                                raw.FurtherInfo = $"FurtherInfo_{i}_{w}";
                                raw.Id = $"ID_{i}_{w}";
                                raw.Info = new DeviceEventInfoV1()
                                {
                                    Queue = Tamm.Abstractions.MdmDeviceEventQueue.Metrological,
                                    RawCode = $"RawCode_{i}_{w}",
                                    RawDescription = $"RawDescription_{i}_{w}"
                                                ,
                                    Timing = Tamm.Abstractions.MdmDeviceEventTiming.SnapshotDate,
                                    Value = Tamm.Abstractions.MdmDeviceEvent.AuxiliaryNInputActive
                                };
                                raw.RemoteReadingId = mse.IDTLT;

                                lstRaws.Add(raw);
                            }
                        }
                        var res = uow.DeviceEventV1Service.CreateForDataSet(lstRaws, MdmExternalDataSource.Hes, settings);

                        var ecDataProvider = new Model.Common.ECDataProvider();
                        var logger = LoggerManager.GetInstance();


                        var configuration = VirtualServiceConfigurationFactory.DefaultDeviceDiagnosticVirtualServiceConfiguration();
                        configuration.DeviceEventsImport.Enabled = true;
                        configuration.DeviceEventsProcessing.Enabled = true;
                        var mock = MockUtils.CreateVirtualServiceMock<DeviceDiagnosticVirtualService, DeviceDiagnosticVirtualServiceConfiguration>(uow, configuration, cancellationToken);
                        mock.Setup(x => x.BuildDeviceEventV1UnitOfWork()).Returns(uow);
                        var virtualService = mock.Object;

                        virtualService.Start();
                        Task.WaitAll(virtualService.ShowVirtualServices);

                        inTransaction.Cancel = true;
                        return Task.CompletedTask;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        //[Theory(), MemberData(nameof(GetCancellationTokenNone))]
        [Theory(Skip = "Need real Terranova Tamm (MDMServiceEvents)"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task DeviceEventV1Service_WorkFlowManager_SendUnknownDeviceEventsExportedToTammTestWithRealTerranovaTamm(CancellationToken cancellationToken)
        {
            try
            {
                using (var uow = DependencyResolverV1.GetDeviceEventV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_UEVET", "M_UEVET");

                        var qb = uow.CreateQueryBuilder();
                        var service = uow.DeviceEventV1Service;

                        var dtNow = DateTime.Now;
                        var processingDate1 = dtNow.AddDays(-1);
                        SampleORM.CreateSampleM_UEVET(processingDate1, uow);

                        var uevetItems = M_UEVETDB.Search(uow);
                        Assert.True(uevetItems.Count == 1);

                        var uevethItems = M_UEVETHDB.Search(uow);
                        Assert.True(uevethItems.Count == 0);

                        var idnItems = uevetItems.Select(x => x.IDN).Distinct().ToList();

                        foreach (var idn in idnItems)
                        {
                            var proxySettings = new RetiAmmProxySettingsV1()
                            {
                                IsTammMobileGasKeyRequestProxyEnabled = true,
                                IsTammMobileWaterKeyRequestProxyEnabled = true,
                                IsTammMobileGasDataProxyEnabled = true,
                                IsTammMobileWaterDataProxyEnabled = true,
                                Url = "http://localhost:9949/MDMServiceEvents.svc"
                            };

                            var scfg = new M_SCFG(idn, MdmSwSettingConstants.ParamCodeFormTammProxySettings, JsonConvert.SerializeObject(proxySettings));
                            M_SCFGDB.Create(scfg, uow);
                        }

                        await service.WorkFlowManager_SendUnknownDeviceEventsExportedToTammAsync(1, 1, cancellationToken).ConfigureAwait(false);

                        uevetItems = M_UEVETDB.Search(uow);
                        Assert.True(uevetItems.Count == 0);

                        uevethItems = M_UEVETHDB.Search(uow);
                        Assert.True(uevethItems.Count == 1);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }
        }

        public static IEnumerable<object[]> SendUnknownDeviceEventsExportedToTammTestWithMockedTerranovaTammDataTest()
        {
            yield return new object[] { "1 | all sent successfully", true, true, CancellationToken.None };
            yield return new object[] { "2 | all sent unsuccessfully", false, true, CancellationToken.None };
            yield return new object[] { "3 | some sent successfully #1", true, false, CancellationToken.None };
            yield return new object[] { "4 | Asome sent successfully #2", false, false, CancellationToken.None };
        }

        [Theory(), MemberData(nameof(SendUnknownDeviceEventsExportedToTammTestWithMockedTerranovaTammDataTest))]
        public async Task DeviceEventV1Service_WorkFlowManager_SendUnknownDeviceEventsExportedToTammTestWithMockedTerranovaTamm(string userDescription, bool outcomeSending, bool outcomeForAllData, CancellationToken cancellationToken)
        {
            try
            {
                using (var uow = DependencyResolverV1.GetDeviceEventV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_UEVET", "M_UEVET");

                        var qb = uow.CreateQueryBuilder();
                        var service = uow.DeviceEventV1Service;

                        var dtNow = DateTime.Now;
                        var processingDate1 = dtNow.AddDays(-1);
                        var processingDate2 = dtNow.AddDays(-2);
                        var processingDate3 = dtNow.AddDays(-3);
                        SampleORM.CreateSampleM_UEVET(processingDate1, uow);
                        SampleORM.CreateSampleM_UEVET(processingDate2, uow);
                        SampleORM.CreateSampleM_UEVET(processingDate3, uow);

                        var uevetItems = M_UEVETDB.Search(uow);
                        Assert.True(uevetItems.Count == 3);

                        var uevethItems = M_UEVETHDB.Search(uow);
                        Assert.True(uevethItems.Count == 0);

                        var idnItems = uevetItems.Select(x => x.IDN).Distinct().ToList();

                        foreach (var idn in idnItems)
                        {
                            var proxySettings = new RetiAmmProxySettingsV1()
                            {
                                IsTammMobileGasKeyRequestProxyEnabled = true,
                                IsTammMobileWaterKeyRequestProxyEnabled = true,
                                IsTammMobileGasDataProxyEnabled = true,
                                IsTammMobileWaterDataProxyEnabled = true,
                                Url = "http://localhost:9949/MDMServiceEvents.svc"
                            };

                            var scfg = new M_SCFG(idn, MdmSwSettingConstants.ParamCodeFormTammProxySettings, JsonConvert.SerializeObject(proxySettings));
                            M_SCFGDB.Create(scfg, uow);
                        }

                        TerranovaRetiAMMV1HesResolver.SetRepository(MdmHesPluginKind.Terranova, (RetiAmmProxySettingsV1 proxySettings, ITrnUnitOfWork uow) =>
                        {
                            var channelIMDMServiceEvents = MockUtils.CreateChannelIMDMServiceEventsPushErpDeviceEventsMock(outcomeSending, outcomeForAllData);

                            var mockHesTerranovaRepo = MockUtils.CreateTerranovaTammIntegrationV1RepositoryMock(proxySettings, uow, channelIMDMServiceEvents);
                            return mockHesTerranovaRepo.Object;
                        });

                        await service.WorkFlowManager_SendUnknownDeviceEventsExportedToTammAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                        uevetItems = M_UEVETDB.Search(uow);
                        uevethItems = M_UEVETHDB.Search(uow);

                        if (outcomeSending && outcomeForAllData)
                        {
                            Assert.True(uevetItems.Count == 0);
                            Assert.True(uevethItems.Count == 3);
                        }

                        if (!outcomeSending && outcomeForAllData)
                        {
                            Assert.True(uevetItems.Count == 3);
                            Assert.True(uevethItems.Count == 0);
                        }

                        if (outcomeSending && !outcomeForAllData)
                        {
                            Assert.True(uevetItems.Count == 2);
                            Assert.True(uevethItems.Count == 1);
                        }

                        if (!outcomeSending && !outcomeForAllData)
                        {
                            Assert.True(uevetItems.Count == 1);
                            Assert.True(uevethItems.Count == 2);
                        }

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                var errorMsg = $"{userDescription} - {ex.Message}";
                Assert.True(false, errorMsg);
            }
        }

        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task DeviceEventV1Service_CleanupUnknownHistoricalDeviceEventsExportedTest(CancellationToken cancellationToken)
        {
            try
            {
                using (var uow = DependencyResolverV1.GetDeviceEventV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_UEVETH");

                        var qb = uow.CreateQueryBuilder();
                        var service = uow.DeviceEventV1Service;

                        var dtNow = DateTime.Now;
                        var processingDate1 = dtNow.AddDays(-TerranovaRetiAMMVirtualServiceConfiguration.DefaultHistoricalDataCleanUpDays);
                        var processingDate2 = dtNow.AddDays(-TerranovaRetiAMMVirtualServiceConfiguration.DefaultHistoricalDataCleanUpDays - 1);
                        var processingDate3 = dtNow.AddDays(-TerranovaRetiAMMVirtualServiceConfiguration.DefaultHistoricalDataCleanUpDays - 2);
                        SampleORM.CreateSampleM_UEVETH(processingDate1, processingDate1, uow);
                        SampleORM.CreateSampleM_UEVETH(processingDate2, processingDate2, uow);
                        SampleORM.CreateSampleM_UEVETH(processingDate3, processingDate3, uow);

                        var ureathItems = M_UEVETHDB.Search(uow);
                        Assert.True(ureathItems.Count == 3);

                        await service.WorkFlowElaboratedManager_PerfomCleanupUnknownHistoricalDeviceEventsExportedItemsAsync(1, TerranovaRetiAMMVirtualServiceConfiguration.DefaultHistoricalDataCleanUpDays, cancellationToken).ConfigureAwait(false);
                        ureathItems = M_UEVETHDB.Search(uow);
                        Assert.True(ureathItems.Count == 1);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }
        }

        private IDeviceEventV1Service BuildDeviceEventService(IMdmUnitOfWork uow)
        {
            var repositoryRawData = new DeviceEventRawDataV1DbRepository() { UnitOfWork = uow };
            var repositoryProcessingData = new DeviceEventProcessingDataV1DBRepository() { UnitOfWork = uow };
            var repo = new DeviceEventV1DbRepository() { UnitOfWork = uow };
            var repoUnknownDeviceExport = new UnknownDeviceEventExportV1DBRepository() { UnitOfWork = uow };
            var service = new DeviceEventV1Service(repo, repositoryRawData, repositoryProcessingData, repoUnknownDeviceExport) { UnitOfWork = uow };
            return service;
        }
    }
}