using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xDEDx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TerranovaReadings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TerranovaWorkForce;
using Terranova.EIP.Plugin.MDM.DAL.WebApiClients.TerranovaReadings;
using Terranova.EIP.Plugin.MDM.DAL.WebApiClients.TerranovaWorkForce;
using Terranova.EIP.Plugin.MDM.Tests.BL.Services.Mocks;
using Terranova.Tamm.Abstractions.Devices;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.BL.Services.ErpNotificationServiceTest;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class DeviceDataServiceTest : MdmNonParallelTester
    {
        private static readonly string DataCodeAutoconn = "AUTOCONN";
        private static readonly string DataCodePdm = "PDM";

        [Theory(Skip = "It's ignored because, only test performance"), MemberData(nameof(GetCancellationTokenNone))]
        public void DeviceDataService_TestMultiCore(CancellationToken cancellationToken)
        {
            Stopwatch performance = new Stopwatch();
            performance.Start();

            List<Task> tasks = new List<Task>();

            for (int i = 0; i < 10; i++)
            {
                int ord = i;
                Task t = Task.Run(async () =>
                {
                    await Task.Delay(1000, cancellationToken)
                        .ConfigureAwait(false);
                    if (ord % 2 > 0)
                    {
                        await StartAsyncProcessAsync(cancellationToken)
                            .ConfigureAwait(false);
                    }
                    else
                    {
                        await StartAsyncProcessAsync(cancellationToken)
                            .ConfigureAwait(false);
                    }

                });
                tasks.Add(t);
            }

            Task.WaitAll(tasks.ToArray(), cancellationToken);

            performance.Stop();

            var timeImport = string.Format("{0}:{1}:{2} ", performance.Elapsed.Hours, performance.Elapsed.Minutes, performance.Elapsed.Seconds);
        }

        [Theory(Skip = "It's ignored because, only test performance"), MemberData(nameof(GetCancellationTokenNone))]
        public void DeviceDataService_SingleTest(CancellationToken cancellationToken)
        {
            StartAsyncProcessAsync(cancellationToken).Wait();

            StartAsyncProcessAsync(cancellationToken).Wait();
        }

        private async Task StartAsyncProcessAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                try
                {
                    var repoBuff = new DeviceRawDataV1DbRepository() { UnitOfWork = uow };
                    var repo = new DeviceDataV1DbRepository() { UnitOfWork = uow };
                    var wacTerranovaReadings = new TerranovaReadingsV1WebApiClient();
                    var repoTerranovaReadings = new TerranovaReadingsV1Repository(wacTerranovaReadings);
                    var wacTerranovaWorkForce = new TerranovaWorkForceV1WebApiClient();
                    var repoTerranovaWorkForce = new TerranovaWorkForceV1Repository(wacTerranovaWorkForce);

                    var service = new DeviceDataV1Service(repo, repoBuff, repoTerranovaReadings, repoTerranovaWorkForce) { UnitOfWork = uow };

                    await service.ImportNewItemsAsync(1000, 100, cancellationToken)
                        .ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    Assert.True(false, ex.Message);
                }
            }
        }

        [Theory(Skip = "It's ignored because, only test performance"), MemberData(nameof(GetCancellationTokenNone))]
        public void DeviceDataService_PopolateDBHistorical(CancellationToken cancellationToken)
        {
            try
            {
                List<MSEEx> mseItems;
                using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
                {
                    SINFOKEY keySinfo = new SINFOKEY() { IDN = SampleORM.SampleIDN };

                    mseItems = MSEDB.SearchforWarehouseDevice(MdmServiceKind.Electric, null, new TrnModelKeyArrayFilter<SINFOKEY>(keySinfo, uow.Encryptor), null, null, null, null, null, null, 20, uow);
                }

                List<Task> tasks = new List<Task>();

                List<List<MSEEx>> split = new List<List<MSEEx>>();

                int maxitem = mseItems.Count / 10;

                while (mseItems.Count > 0)
                {
                    var toAdd = new List<MSEEx>(mseItems.Take(maxitem));
                    split.Add(toAdd);
                    mseItems.RemoveRange(0, toAdd.Count);
                }

                for (int e = 0; e < split.Count; e++)
                {
                    var value = split[e];
                    Task t = Task.Run(() =>
                    {
                        using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
                        {
                            var repoBuff = new DeviceRawDataV1DbRepository() { UnitOfWork = uow };
                            var repo = new DeviceDataV1DbRepository() { UnitOfWork = uow };
                            var wacTerranovaReadings = new TerranovaReadingsV1WebApiClient();
                            var repoTerranovaReadings = new TerranovaReadingsV1Repository(wacTerranovaReadings);
                            var wacTerranovaWorkForce = new TerranovaWorkForceV1WebApiClient();
                            var repoTerranovaWorkForce = new TerranovaWorkForceV1Repository(wacTerranovaWorkForce);

                            var service = new DeviceDataV1Service(repo, repoBuff, repoTerranovaReadings, repoTerranovaWorkForce) { UnitOfWork = uow };

                            foreach (var item in value)
                            {
                                for (int i = 0; i < 10; i++)
                                {
                                    var device = new DeviceRawDataV1();
                                    device.DeviceSerialNumber = item.CODMSE ?? "#";
                                    device.RemoteReadingId = item.IDTLT == null || item.IDTLT == "" ? "#" : item.IDTLT;
                                    device.Kind = MdmDeviceRawDataKind.RadioSignalStrength;

                                    device.AcquisitionDate = DateTime.Now.AddHours((-1 * i));
                                    device.RawValue = "3";

                                    var dataSet = new List<DeviceRawDataV1>();
                                    dataSet.Add(device);

                                    service.CreateForDataSetApi(dataSet, MdmExternalSoftware.TerranovaHes, new TrnDataItemOutcomeSettings() { });
                                }
                            }
                        }
                    });
                    tasks.Add(t);
                }

                Task.WaitAll(tasks.ToArray(), cancellationToken);
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }

        }

        [Theory(Skip = "It's ignored because, only test performance"), MemberData(nameof(GetCancellationTokenNone))]
        public void DeviceDataService_PopolateDBDataChanges(CancellationToken cancellationToken)
        {
            try
            {
                List<MSEEx> mseItems;
                using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
                {
                    SINFOKEY keySinfo = new SINFOKEY() { IDN = SampleORM.SampleIDN };

                    mseItems = MSEDB.SearchforWarehouseDevice(MdmServiceKind.Electric, null, new TrnModelKeyArrayFilter<SINFOKEY>(keySinfo, uow.Encryptor), null, null, null, null, null, null, 20, uow);
                }

                Random rnd = new Random();

                List<MdmDeviceRawDataKind> keyMap = new List<MdmDeviceRawDataKind>() {
                    MdmDeviceRawDataKind.SupplyPointCode,
                    MdmDeviceRawDataKind.PrimayHesReference,
                    MdmDeviceRawDataKind.ValveConfiguration,
                    MdmDeviceRawDataKind.SupplyPointCode,
                    MdmDeviceRawDataKind.PrimayHesReference,
                    MdmDeviceRawDataKind.ValveConfiguration
                        };

                List<string> val = new List<string>() {
                            "1","2","3","1","2","3"
                        };

                List<Task> tasks = new List<Task>();

                List<List<MSEEx>> split = new List<List<MSEEx>>();

                int maxitem = mseItems.Count / 1;

                while (mseItems.Count > 0)
                {
                    var toAdd = new List<MSEEx>(mseItems.Take(maxitem));
                    split.Add(toAdd);
                    mseItems.RemoveRange(0, toAdd.Count);
                }

                for (int e = 0; e < split.Count; e++)
                {
                    var value = split[e];
                    Task t = Task.Run(() =>
                    {
                        using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
                        {
                            var stepDate = DateTime.Now;
                            var repoBuff = new DeviceRawDataV1DbRepository() { UnitOfWork = uow };
                            var repo = new DeviceDataV1DbRepository() { UnitOfWork = uow };
                            var wacTerranovaReadings = new TerranovaReadingsV1WebApiClient();
                            var repoTerranovaReadings = new TerranovaReadingsV1Repository(wacTerranovaReadings);
                            var wacTerranovaWorkForce = new TerranovaWorkForceV1WebApiClient();
                            var repoTerranovaWorkForce = new TerranovaWorkForceV1Repository(wacTerranovaWorkForce);

                            var service = new DeviceDataV1Service(repo, repoBuff, repoTerranovaReadings, repoTerranovaWorkForce) { UnitOfWork = uow };

                            foreach (var item in value)
                            {
                                stepDate = stepDate.AddSeconds(-1);
                                int r = rnd.Next(keyMap.Count);
                                for (int i = 0; i < 4; i++)
                                {
                                    var device = new DeviceRawDataV1();
                                    device.DeviceSerialNumber = item.CODMSE ?? "#";
                                    device.RemoteReadingId = item.IDTLT == null || item.IDTLT == "" ? "#" : item.IDTLT;
                                    device.Kind = keyMap[r];
                                    device.AcquisitionDate = stepDate.AddHours((-1 * i));
                                    device.RawValue = val[rnd.Next(val.Count)];
                                    var dataSet = new List<DeviceRawDataV1>();
                                    dataSet.Add(device);

                                    service.CreateForDataSetApi(dataSet, MdmExternalSoftware.TerranovaHes, new TrnDataItemOutcomeSettings() { });
                                }
                            }
                        }
                    });
                    tasks.Add(t);
                }

                Task.WaitAll(tasks.ToArray(), cancellationToken);
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }
        }

        /// <summary>
        /// Import step from external to internal processing table, focusing on accepted entries.
        /// </summary>
        /// <param name="cancellationToken"></param>
        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async void WFImportForProcessingAsync(CancellationToken cancellationToken)
        {
            Func<DateTime, DateTime, bool> sameToMinute = (d1, d2) => d1.Hour == d2.Hour && d1.Minute == d2.Minute && d1.Year == d2.Year && d1.Month == d2.Month && d1.Day == d2.Day;
            Func<DateTime, DateTime, bool> sameToSecond = (d1, d2) => sameToMinute(d1, d2) && d1.Second == d2.Second;

            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uow, "M_EDED", "M_IDEDP", "M_EDEDR");

                        var repoBuff = new DeviceRawDataV1DbRepository() { UnitOfWork = uow };
                        var repo = new DeviceDataV1DbRepository() { UnitOfWork = uow };
                        var wacTerranovaReadings = new TerranovaReadingsV1WebApiClient();
                        var repoTerranovaReadings = new TerranovaReadingsV1Repository(wacTerranovaReadings);
                        var wacTerranovaWorkForce = new TerranovaWorkForceV1WebApiClient();
                        var repoTerranovaWorkForce = new TerranovaWorkForceV1Repository(wacTerranovaWorkForce);

                        var service = new DeviceDataV1Service(repo, repoBuff, repoTerranovaReadings, repoTerranovaWorkForce) { UnitOfWork = uow };

                        var sinfo = SampleORM.BuildSampleSINFO();
                        SINFODB.Create(sinfo, uow);
                        uow.Context.User.CompanyIdItems.Add(new SINFOKEY() { IDN = sinfo.IDN }.GetId(uow.Encryptor));

                        var serviceEE = MdmServiceKind.Electric;
                        string sampleCODUTE1 = "0123456789101111";
                        string sampleCODMSE1 = "59030001";
                        Tuple<MMU, UTE, MSE> sampleData1 = SampleORM.CreateSampleUTEMMUMSE(serviceEE, uow, codmse: sampleCODMSE1, codute: sampleCODUTE1);
                        string sampleCODUTE2 = "0123456789101112";
                        string sampleCODMSE2 = "59030002";
                        Tuple<MMU, UTE, MSE> sampleData2 = SampleORM.CreateSampleUTEMMUMSE(serviceEE, uow, codmse: sampleCODMSE2, codute: sampleCODUTE2);

                        var mmuList = new List<MMU>();
                        mmuList.Add(sampleData1.Item1);
                        mmuList.Add(sampleData2.Item1);
                        var nDataRecordsPerMMU = 80;
                        var nDataKindsPerMMU = 4;
                        var receivingDate = DateTime.Now.AddMinutes(-1);

                        List<List<DeviceRawDataV1>> deviceRawDataSets = new List<List<DeviceRawDataV1>>();
                        var nDevice = 0;
                        foreach (var mmu in mmuList)
                        {
                            var deviceDataList = SampleStorage.SampleDto.BuildSampleDeviceRawDataList(mmu, nDataRecordsPerMMU, nDataKindsPerMMU, DateTime.Now);
                            deviceRawDataSets.Add(deviceDataList);

                            int nDataRecord = 0;
                            foreach (var rawData in deviceDataList)
                            {
                                if (nDataRecord % 21 == 0)
                                {
                                    rawData.Kind = MdmDeviceRawDataKind.Custom;
                                    rawData.CustomInfo = new CustomDeviceRawDataInfoV1()
                                    {
                                        Category = MdmDeviceDataCategory.DeviceInfo,
                                        Code = "C_TEST",
                                        StorageKind = MdmDeviceDataStorageKind.Changes,
                                        UnitOfMeasurement = "mha"
                                    };
                                }
                                service.Create(
                                    rawData,
                                    nDevice % 2 == 0 ? MdmExternalSoftware.TerranovaHes : MdmExternalSoftware.EnelTwoBeatHes,
                                    receivingDate.AddSeconds(-nDataRecord * 45), MdmDataSourceKind.Read);
                                nDataRecord++;
                            }
                            nDevice++;
                        }

                        await service.ImportNewItemsAsync(2 * nDataRecordsPerMMU, 3, cancellationToken).ConfigureAwait(false);

                        for (int deviceDataSetIdx = 0; deviceDataSetIdx < deviceRawDataSets.Count; deviceDataSetIdx++)
                        {
                            var deviceRawDataSet = deviceRawDataSets[deviceDataSetIdx];
                            for (int rawDataIdx = 0; rawDataIdx < deviceRawDataSet.Count; rawDataIdx++)
                            {
                                var inputRawData = deviceRawDataSet[rawDataIdx];
                                var deviceDataDefaults = DeviceRawDataV1MappingHelper.MapDeviceRawDataKindToDeviceDataDefaults(inputRawData.Kind.Value);
                                var inputCode = inputRawData?.CustomInfo?.Code ?? deviceDataDefaults.Code;
                                var inputCategory = inputRawData?.CustomInfo?.Category ?? deviceDataDefaults.Category;
                                var inputStorageKind = inputRawData?.CustomInfo?.StorageKind ?? deviceDataDefaults.StorageKind;
                                var importedItems = M_IDEDPDB.Search(mmuList[deviceDataSetIdx].IDN, mmuList[deviceDataSetIdx].KSE, inputCode, uow);

                                var matchingImportedItems = importedItems.Where(
                                    item => mmuList[deviceDataSetIdx].IDN == item.IDN
                                    && mmuList[deviceDataSetIdx].KSE == item.KSE
                                    && inputCode == item.CODE
                                    && sameToSecond(inputRawData.AcquisitionDate.Value, item.DTA));
                                Assert.True(1 == matchingImportedItems.Count(), $"Wrong match for device {deviceDataSetIdx}, data {rawDataIdx}");
                                var importedItem = matchingImportedItems.ElementAt(0);
                                Assert.Equal(inputCategory, importedItem.CAT);
                                Assert.True(sameToSecond(inputRawData.DeviceCommunicationDate.Value, importedItem.DTC.Value));
                                Assert.True(receivingDate.CompareTo(importedItem.DTE) > 0);
                                Assert.Equal(MdmInternalDeviceDataStatus.New, importedItem.FST);
                                Assert.Null(importedItem.PTAG);
                                Assert.Equal(MdmExternalDataSource.Hes, importedItem.RSRC);
                                Assert.Equal(MdmDataSourceKind.Read, importedItem.TSRC);
                                Assert.Equal(inputStorageKind, importedItem.TSTORE);
                                Assert.NotEqual(DateTime.MinValue, importedItem.UCD);
                                if (deviceDataDefaults?.UnitOfMeasurement != null)
                                {
                                    Assert.Equal(deviceDataDefaults.UnitOfMeasurement, importedItem.UOM);
                                }
                                else Assert.Equal(inputRawData.CustomInfo?.UnitOfMeasurement ?? string.Empty, importedItem.UOM);
                                Assert.Equal(inputRawData.RawValue, importedItem.VAL);
                            }
                        }

                        List<M_EDEDR> rejectedItems = M_EDEDRDB.Search(100, uow);
                        Assert.Empty(rejectedItems);

                    }
                    catch (Exception ex)
                    {
                        Assert.True(false, ex.Message);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                })
                .ConfigureAwait(false);
            }
        }

        /// <summary>
        /// Import step from external to internal processing table, focusing on rejected entries.
        /// </summary>
        /// <param name="cancellationToken"></param>
        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async void WFImportForProcessingRejectAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uow, "M_EDED", "M_IDEDP", "M_EDEDR");

                        var repoBuff = new DeviceRawDataV1DbRepository() { UnitOfWork = uow };
                        var repo = new DeviceDataV1DbRepository() { UnitOfWork = uow };
                        var wacTerranovaReadings = new TerranovaReadingsV1WebApiClient();
                        var repoTerranovaReadings = new TerranovaReadingsV1Repository(wacTerranovaReadings);
                        var wacTerranovaWorkForce = new TerranovaWorkForceV1WebApiClient();
                        var repoTerranovaWorkForce = new TerranovaWorkForceV1Repository(wacTerranovaWorkForce);

                        var service = new DeviceDataV1Service(repo, repoBuff, repoTerranovaReadings, repoTerranovaWorkForce) { UnitOfWork = uow };

                        var sinfo = SampleORM.BuildSampleSINFO();
                        SINFODB.Create(sinfo, uow);
                        uow.Context.User.CompanyIdItems.Add(new SINFOKEY() { IDN = sinfo.IDN }.GetId(uow.Encryptor));

                        var serviceEE = MdmServiceKind.Electric;
                        string sampleCODUTE = "0123456789101111";
                        string sampleCODMSE = "59030001";
                        Tuple<MMU, UTE, MSE> sampleData1 = SampleORM.CreateSampleUTEMMUMSE(serviceEE, uow, codmse: sampleCODMSE, codute: sampleCODUTE);

                        string notExistingSampleCODUTE = "0123456789109999";
                        string notExistingSampleCODMSE = "59039999";
                        UTE notExistingUte = SampleORM.BuildSampleUTE(serviceEE, uow.Context, SampleORM.SampleIDN, notExistingSampleCODUTE);
                        MSE notExistingMse = SampleORM.BuildSampleMSE(serviceEE, uow.Context, SampleORM.SampleIDN, notExistingSampleCODMSE);
                        MMU notExistingMmu = SampleORM.BuildSampleMMU(notExistingUte, notExistingMse, uow.Context);

                        string notExistingSampleCODUTE2 = "0123456789109998";
                        string notExistingIDTLT = "IDTLT999999";
                        UTE notExistingUte2 = SampleORM.BuildSampleUTE(serviceEE, uow.Context, SampleORM.SampleIDN, notExistingSampleCODUTE2);
                        MSE notExistingMse2 = SampleORM.BuildSampleMSE(serviceEE, uow.Context, SampleORM.SampleIDN, sampleCODMSE, notExistingIDTLT);
                        MMU notExistingMmu2 = SampleORM.BuildSampleMMU(notExistingUte2, notExistingMse2, uow.Context);
                        notExistingMmu2.IDTLT = notExistingIDTLT;

                        var mmuList = new List<MMU>();
                        mmuList.Add(sampleData1.Item1);
                        mmuList.Add(notExistingMmu);
                        mmuList.Add(notExistingMmu2);
                        var nDataRecordsPerMMU = 5;
                        var nDataKindsPerMMU = 1;
                        var receivingDate = DateTime.Now.AddMinutes(-1);

                        List<List<DeviceRawDataV1>> deviceRawDataSets = new List<List<DeviceRawDataV1>>();
                        var nDevice = 0;
                        foreach (var mmu in mmuList)
                        {
                            var deviceDataList = SampleStorage.SampleDto.BuildSampleDeviceRawDataList(mmu, nDataRecordsPerMMU, nDataKindsPerMMU, DateTime.Now.AddMinutes(-(nDevice + 1)));
                            deviceRawDataSets.Add(deviceDataList);

                            int nDataRecord = 0;
                            foreach (var rawData in deviceDataList)
                            {
                                if (nDataRecord == 0)
                                {
                                    rawData.DeviceSerialNumber = notExistingSampleCODMSE;
                                    rawData.RemoteReadingId = notExistingIDTLT;
                                }
                                else if (nDataRecord == 1)
                                {
                                    rawData.DeviceSerialNumber = notExistingSampleCODMSE;
                                    rawData.RemoteReadingId = sampleData1.Item3.IDTLT;
                                }
                                service.Create(rawData, MdmExternalSoftware.TerranovaHes, receivingDate, MdmDataSourceKind.Read);
                                nDataRecord++;
                            }
                            nDevice++;
                        }

                        await service.ImportNewItemsAsync(3 * nDataRecordsPerMMU, 1, cancellationToken).ConfigureAwait(false);

                        List<M_EDEDR> rejectedItems = M_EDEDRDB.Search(100, uow);
                        Assert.Equal(6, rejectedItems.Count);
                    }
                    catch (Exception ex)
                    {
                        Assert.True(false, ex.Message);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                })
                .ConfigureAwait(false);
            }
        }

        /// <summary>
        /// Perform an import step focusing on the History strategy case.
        /// </summary>
        /// <param name="cancellationToken"></param>
        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async void WFImportForReportingHistoryAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uow, "M_EDED", "M_IDEDP", "M_EDEDR", "M_IDEDPH", "M_IDEDC", "M_IDED", "M_IDEDR");

                        var repoBuff = new DeviceRawDataV1DbRepository() { UnitOfWork = uow };
                        var repo = new DeviceDataV1DbRepository() { UnitOfWork = uow };
                        var wacTerranovaReadings = new TerranovaReadingsV1WebApiClient();
                        var repoTerranovaReadings = new TerranovaReadingsV1Repository(wacTerranovaReadings);
                        var wacTerranovaWorkForce = new TerranovaWorkForceV1WebApiClient();
                        var repoTerranovaWorkForce = new TerranovaWorkForceV1Repository(wacTerranovaWorkForce);

                        var service = new DeviceDataV1Service(repo, repoBuff, repoTerranovaReadings, repoTerranovaWorkForce) { UnitOfWork = uow };

                        var sinfo = SampleORM.BuildSampleSINFO();
                        SINFODB.Create(sinfo, uow);
                        uow.Context.User.CompanyIdItems.Add(new SINFOKEY() { IDN = sinfo.IDN }.GetId(uow.Encryptor));

                        var serviceEE = MdmServiceKind.Electric;
                        string sampleCODUTE = "0123456789101111";
                        string sampleCODMSE = "59030001";
                        Tuple<MMU, UTE, MSE> sampleDataSet = SampleORM.CreateSampleUTEMMUMSE(serviceEE, uow, codmse: sampleCODMSE, codute: sampleCODUTE);
                        var mse = sampleDataSet.Item3;

                        var wfDataset = CreateWFImportDataset1(DateTime.Now, sinfo.IDN, mse.KSE, MdmDeviceDataStorageKind.History, uow);

                        ////////// RUN THE WORKFLOW STEP
                        await service.ImportForReportingAsync(2, 3, cancellationToken).ConfigureAwait(false);

                        // Check M_IDEDP
                        List<M_IDEDP> midedps = M_IDEDPDB.Search(sinfo.IDN, mse.KSE, DataCodeAutoconn, uow);
                        Assert.Equal(2, midedps.Count);

                        CheckProcItemStatus(midedps, "000", MdmInternalDeviceDataStatus.Imported);
                        CheckProcItemStatus(midedps, "001b", MdmInternalDeviceDataStatus.Imported);
                        midedps = M_IDEDPDB.Search(sinfo.IDN, mse.KSE, DataCodePdm, uow);
                        Assert.Equal(2, midedps.Count);

                        CheckProcItemStatus(midedps, "002", MdmInternalDeviceDataStatus.Imported);
                        CheckProcItemStatus(midedps, "003", MdmInternalDeviceDataStatus.Imported);

                        var nProcItemsFinal = M_IDEDPDB.Search(null, null, null, uow).Where(item => item.FST == MdmInternalDeviceDataStatus.FinalStatus).Count();
                        Assert.Equal(0, nProcItemsFinal);

                        // Check M_IDEDPH
                        List<M_IDEDPH> midedphs = SearchIDEDPH(sinfo.IDN, mse.KSE, DataCodeAutoconn, 100, uow);
                        Assert.Equal(2, midedphs.Count);

                        CheckProcHistoryItemStatus(midedphs, "001", MdmInternalDeviceDataStatus.New, MdmInternalDeviceDataStatus.FinalStatus);
                        CheckProcHistoryItemStatus(midedphs, "001b", MdmInternalDeviceDataStatus.New, MdmInternalDeviceDataStatus.Imported);

                        midedphs = SearchIDEDPH(sinfo.IDN, mse.KSE, DataCodePdm, 100, uow);
                        var filteredphs = midedphs.Where(item => item.VAL == "000");
                        Assert.Empty(filteredphs);

                        List<string> toCheckList = new List<string>() { "002", "003", "004b" };
                        foreach (var toCheck in toCheckList)
                        {
                            CheckProcHistoryItemStatus(midedphs, toCheck, MdmInternalDeviceDataStatus.New, MdmInternalDeviceDataStatus.Imported);
                        }

                        CheckProcHistoryItemStatus(midedphs, "004", MdmInternalDeviceDataStatus.New, MdmInternalDeviceDataStatus.FinalStatus);

                        // Check M_IDEDC
                        var midedcs = M_IDEDCDB.SearchforExtended(serviceEE, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 100, uow);
                        Assert.Equal(2, midedcs.Count);

                        var filteredMidedcs = midedcs.Where(item => item.VAL == "001b");
                        Assert.Single(filteredMidedcs);
                        var filteredMidedc = filteredMidedcs.FirstOrDefault();
                        Assert.Equal(sinfo.IDN, filteredMidedc.IDN);
                        Assert.Equal(mse.KSE, filteredMidedc.KSE);
                        Assert.Equal(DataCodeAutoconn, filteredMidedc.CODE);
                        AssertEqual(wfDataset["001b"], filteredMidedc);
                        Assert.True(filteredMidedc.UPD > filteredMidedc.DTA);

                        filteredMidedcs = midedcs.Where(item => item.VAL == "002");
                        Assert.Single(filteredMidedcs);
                        filteredMidedc = filteredMidedcs.FirstOrDefault();
                        Assert.Equal(sinfo.IDN, filteredMidedc.IDN);
                        Assert.Equal(mse.KSE, filteredMidedc.KSE);
                        Assert.Equal(DataCodePdm, filteredMidedc.CODE);
                        AssertEqual(wfDataset["002"], filteredMidedc);
                        Assert.True(filteredMidedc.UPD > filteredMidedc.DTA);

                        // Check M_IDED
                        var mideds = M_IDEDDB.SearchForExtended(serviceEE, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 100, uow);
                        Assert.Equal(3, mideds.Count);

                        CheckHistoryItemStatus(wfDataset, mideds, "001b", sinfo.IDN, mse.KSE);
                        CheckHistoryItemStatus(wfDataset, mideds, "002", sinfo.IDN, mse.KSE);
                        CheckHistoryItemStatus(wfDataset, mideds, "003", sinfo.IDN, mse.KSE);

                        // Check M_IDEDR
                        var qb = uow.CreateQueryBuilder();
                        qb.AppendSelectQuery<M_IDEDR>();
                        var idedrs = qb.Search<M_IDEDR>();
                        Assert.Equal(2, idedrs.Count);
                        AssertEqual(wfDataset["001"], idedrs.Find(x => x.VAL == "001"));
                        AssertEqual(wfDataset["004"], idedrs.Find(x => x.VAL == "004"));
                    }
                    catch (Exception ex)
                    {
                        Assert.True(false, ex.Message);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                })
                .ConfigureAwait(false);
            }
        }

        /// <summary>
        /// Perform an import step forcing an error on the bulk insert to test the "recovery" method.
        /// </summary>
        /// <param name="cancellationToken"></param>
        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async void WFImportForReportingBulkFailAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uow, "M_EDED", "M_IDEDP", "M_EDEDR", "M_IDEDPH", "M_IDEDC", "M_IDED", "M_IDEDR");

                        var repoBuff = new DeviceRawDataV1DbRepository() { UnitOfWork = uow };
                        var repo = new DeviceDataV1DbRepository() { UnitOfWork = uow };
                        var wacTerranovaReadings = new TerranovaReadingsV1WebApiClient();
                        var repoTerranovaReadings = new TerranovaReadingsV1Repository(wacTerranovaReadings);
                        var wacTerranovaWorkForce = new TerranovaWorkForceV1WebApiClient();
                        var repoTerranovaWorkForce = new TerranovaWorkForceV1Repository(wacTerranovaWorkForce);

                        var service = new DeviceDataV1Service(repo, repoBuff, repoTerranovaReadings, repoTerranovaWorkForce) { UnitOfWork = uow };

                        var sinfo = SampleORM.BuildSampleSINFO();
                        SINFODB.Create(sinfo, uow);
                        uow.Context.User.CompanyIdItems.Add(new SINFOKEY() { IDN = sinfo.IDN }.GetId(uow.Encryptor));

                        var serviceEE = MdmServiceKind.Electric;
                        string sampleCODUTE = "0123456789101111";
                        string sampleCODMSE = "59030001";
                        Tuple<MMU, UTE, MSE> sampleDataSet = SampleORM.CreateSampleUTEMMUMSE(serviceEE, uow, codmse: sampleCODMSE, codute: sampleCODUTE);
                        var mse = sampleDataSet.Item3;

                        var wfDataset = CreateWFImportDataset1(DateTime.Now, sinfo.IDN, mse.KSE, MdmDeviceDataStorageKind.History, uow);

                        // Import for reporting
                        await service.ImportForReportingAsync(2, 3, cancellationToken).ConfigureAwait(false);

                        // check created records
                        List<M_IDEDP> midedps = M_IDEDPDB.Search(sinfo.IDN, mse.KSE, null, uow);
                        Assert.Equal(4, midedps.Count);
                        List<M_IDEDPH> midedphs = SearchIDEDPH(sinfo.IDN, mse.KSE, null, 100, uow);
                        Assert.Equal(6, midedphs.Count);
                        var midedcs = M_IDEDCDB.SearchforExtended(serviceEE, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 100, uow);
                        Assert.Equal(2, midedcs.Count);
                        var mideds = M_IDEDDB.SearchForExtended(serviceEE, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 100, uow);
                        Assert.Equal(3, mideds.Count);

                        // Remove all history data
                        var qb = uow.CreateQueryBuilder();
                        qb.Append(@$"delete from M_IDEDPH");
                        var affectedItems = qb.Execute();
                        Assert.Equal(6, affectedItems);

                        // Change the status of processing data to New to force the import
                        // even if they are already imported in M_IDEDP, so that an error is raised
                        qb.Append(@"update M_IDEDP set FST=@FSTN");
                        qb.AddParam("FSTN", MdmInternalDeviceDataStatus.New);
                        affectedItems = qb.Execute();
                        Assert.Equal(4, affectedItems);

                        // remove 2 records from M_IDED to check that they are imported again even when the bulk error happens
                        string[] toReimport = { mideds.ElementAt(0).VAL, mideds.ElementAt(1).VAL };
                        qb.Append(@$"delete from M_IDED where VAL in ('{toReimport.SafeJoin("','")}')");
                        affectedItems = qb.Execute();
                        Assert.Equal(toReimport.Length, affectedItems);

                        // Import again for reporting
                        await service.ImportForReportingAsync(2, 3, cancellationToken).ConfigureAwait(false);

                        // check that previously removed report data have been re-imported
                        qb.Append(@"select * from M_IDED");
                        var mideds2 = qb.Search<M_IDED>();
                        Assert.Equal(3, mideds2.Count);

                        // check that duplicated data is rejected
                        qb.AppendSelectQuery<M_IDEDR>();
                        var idedrs = qb.Search<M_IDEDR>();
                        var duplicated = mideds.ElementAt(2).VAL;
                        Assert.NotNull(idedrs.Find(x => x.VAL == duplicated));
                        AssertEqual(wfDataset[duplicated], idedrs.Find(x => x.VAL == duplicated));

                        var nProcItemsFinal = M_IDEDPDB.Search(null, null, null, uow).Where(item => item.FST == MdmInternalDeviceDataStatus.FinalStatus).Count();
                        Assert.Equal(0, nProcItemsFinal);
                    }
                    catch (Exception ex)
                    {
                        Assert.True(false, ex.Message);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                })
                .ConfigureAwait(false);
            }
        }

        /// <summary>
        /// Repeat multiple import steps focusing on the History strategy case.
        /// </summary>
        /// <param name="cancellationToken"></param>
        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async void WFImportForReportingHistorySequenceAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uow, "M_EDED", "M_IDEDP", "M_EDEDR", "M_IDEDPH", "M_IDEDC", "M_IDED", "M_IDEDR");

                        var repoBuff = new DeviceRawDataV1DbRepository() { UnitOfWork = uow };
                        var repo = new DeviceDataV1DbRepository() { UnitOfWork = uow };
                        var wacTerranovaReadings = new TerranovaReadingsV1WebApiClient();
                        var repoTerranovaReadings = new TerranovaReadingsV1Repository(wacTerranovaReadings);
                        var wacTerranovaWorkForce = new TerranovaWorkForceV1WebApiClient();
                        var repoTerranovaWorkForce = new TerranovaWorkForceV1Repository(wacTerranovaWorkForce);

                        var service = new DeviceDataV1Service(repo, repoBuff, repoTerranovaReadings, repoTerranovaWorkForce) { UnitOfWork = uow };

                        var sinfo = SampleORM.BuildSampleSINFO();
                        SINFODB.Create(sinfo, uow);
                        uow.Context.User.CompanyIdItems.Add(new SINFOKEY() { IDN = sinfo.IDN }.GetId(uow.Encryptor));

                        var serviceEE = MdmServiceKind.Electric;
                        string sampleCODUTE = "0123456789101111";
                        string sampleCODMSE = "59030001";
                        Tuple<MMU, UTE, MSE> sampleDataSet = SampleORM.CreateSampleUTEMMUMSE(serviceEE, uow, codmse: sampleCODMSE, codute: sampleCODUTE);
                        var mse = sampleDataSet.Item3;
                        var now = DateTime.Now;

                        // Insert test data
                        M_IDEDP idedp1 = SampleORM.BuildSampleM_IDEDP(now.AddHours(-5),
                            sinfo.IDN, kse: mse.KSE, code: DataCodePdm,
                            value: "001",
                            status: MdmInternalDeviceDataStatus.New,
                            kind: MdmDeviceDataStorageKind.History);
                        M_IDEDP idedp1db = SampleORM.Create(idedp1, uow);

                        ////////// RUN THE WORKFLOW STEP
                        await service.ImportForReportingAsync(10, 1, cancellationToken).ConfigureAwait(false);

                        // Check M_IDEDP
                        List<M_IDEDP> midedps = M_IDEDPDB.Search(sinfo.IDN, mse.KSE, DataCodePdm, uow);
                        Assert.Single(midedps);
                        var midedp = midedps.First();
                        Assert.Equal(MdmInternalDeviceDataStatus.Imported, midedp.FST);
                        // Check M_IDEDPH
                        List<M_IDEDPH> midedphs = SearchIDEDPH(sinfo.IDN, mse.KSE, DataCodePdm, 100, uow);
                        Assert.Single(midedphs);
                        var midedph = midedphs.First();
                        Assert.Equal(MdmInternalDeviceDataStatus.New, midedph.FSTO);
                        Assert.Equal(MdmInternalDeviceDataStatus.Imported, midedph.FSTN);
                        // Check M_IDEDC
                        var midedcs = M_IDEDCDB.SearchforExtended(serviceEE, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 100, uow);
                        Assert.Single(midedcs);
                        // Check M_IDED
                        var mideds = M_IDEDDB.SearchForExtended(serviceEE, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 100, uow);
                        Assert.Single(mideds);
                        var filteredMideds = mideds.Where(item => item.VAL == "001");
                        Assert.Single(filteredMideds);

                        var insertList = new List<M_IDEDP>();
                        // Insert another record with same IDN/KSE/CODE/DTA
                        idedp1.VAL = "001b";
                        insertList.Add(idedp1);

                        // Insert further test data with older DTA
                        M_IDEDP idedp2 = SampleORM.BuildSampleM_IDEDP(now.AddHours(-10),
                            sinfo.IDN, kse: mse.KSE, code: DataCodePdm,
                            value: "002",
                            status: MdmInternalDeviceDataStatus.New,
                            kind: MdmDeviceDataStorageKind.History);
                        insertList.Add(idedp2);
                        // Insert further test data with newer DTA
                        M_IDEDP idedp3 = SampleORM.BuildSampleM_IDEDP(now.AddHours(-1),
                            sinfo.IDN, kse: mse.KSE, code: DataCodePdm,
                            value: "003",
                            status: MdmInternalDeviceDataStatus.New,
                            kind: MdmDeviceDataStorageKind.History);
                        insertList.Add(idedp3);

                        var wfDataset = InsertOrdered(insertList, uow);

                        ////////// RUN THE WORKFLOW STEP
                        await service.ImportForReportingAsync(10, 1, cancellationToken).ConfigureAwait(false);

                        // Check M_IDEDPn (older and newer data imported, duplicated not imported)
                        midedps = M_IDEDPDB.Search(sinfo.IDN, mse.KSE, DataCodePdm, uow);
                        Assert.Equal(3, midedps.Count);
                        var filteredMidedps = midedps.Where(item => item.VAL == "001");
                        Assert.Single(filteredMidedps);
                        filteredMidedps = midedps.Where(item => item.VAL == "002");
                        Assert.Single(filteredMidedps);
                        var filteredMidedp = filteredMidedps.First();
                        Assert.Equal(MdmInternalDeviceDataStatus.Imported, filteredMidedp.FST);
                        filteredMidedps = midedps.Where(item => item.VAL == "003");
                        Assert.Single(filteredMidedps);
                        filteredMidedp = filteredMidedps.First();
                        Assert.Equal(MdmInternalDeviceDataStatus.Imported, filteredMidedp.FST);
                        // Check M_IDEDPH
                        midedphs = SearchIDEDPH(sinfo.IDN, mse.KSE, DataCodePdm, 100, uow);
                        Assert.Equal(4, midedphs.Count);
                        midedph = CheckProcHistoryItemStatus(midedphs, "001", MdmInternalDeviceDataStatus.New, MdmInternalDeviceDataStatus.Imported);
                        Assert.Equal(idedp1db.DTA, midedph.DTA);
                        midedph = CheckProcHistoryItemStatus(midedphs, "001b", MdmInternalDeviceDataStatus.New, MdmInternalDeviceDataStatus.FinalStatus);
                        midedph = CheckProcHistoryItemStatus(midedphs, "002", MdmInternalDeviceDataStatus.New, MdmInternalDeviceDataStatus.Imported);
                        Assert.Equal(wfDataset["002"].DTA, midedph.DTA);
                        midedph = CheckProcHistoryItemStatus(midedphs, "003", MdmInternalDeviceDataStatus.New, MdmInternalDeviceDataStatus.Imported);
                        Assert.Equal(wfDataset["003"].DTA, midedph.DTA);

                        // Check M_IDEDC
                        midedcs = M_IDEDCDB.SearchforExtended(serviceEE, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 100, uow);
                        Assert.Single(midedcs);
                        var filteredMidedcs = midedcs.Where(item => item.VAL == "003");
                        Assert.Single(filteredMidedcs);
                        var filteredMidedc = filteredMidedcs.First();
                        Assert.Equal(wfDataset["003"].DTA, filteredMidedc.DTA);
                        // Check M_IDED
                        mideds = M_IDEDDB.SearchForExtended(serviceEE, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 100, uow);
                        Assert.Equal(3, mideds.Count);
                        CheckHistoryItem(mideds, "001", sinfo.IDN, mse.KSE, idedp1db.CODE, idedp1db.DTA);
                        CheckHistoryItem(mideds, "002", sinfo.IDN, mse.KSE, wfDataset["002"].CODE, wfDataset["002"].DTA);
                        CheckHistoryItem(mideds, "003", sinfo.IDN, mse.KSE, wfDataset["003"].CODE, wfDataset["003"].DTA);
                        // Check that M_IDEDR contains the duplicated item
                        var qb = uow.CreateQueryBuilder();
                        qb.AppendSelectQuery<M_IDEDR>();
                        var midedrs = qb.Search<M_IDEDR>();
                        Assert.Single(midedrs);
                        AssertEqual(wfDataset["001b"], midedrs.ElementAt(0));

                        var nProcItemsFinal = M_IDEDPDB.Search(null, null, null, uow).Where(item => item.FST == MdmInternalDeviceDataStatus.FinalStatus).Count();
                        Assert.Equal(0, nProcItemsFinal);
                    }
                    catch (Exception ex)
                    {
                        Assert.True(false, ex.Message);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                })
                .ConfigureAwait(false);
            }
        }

        /// <summary>
        /// Repeat multiple import steps focusing on the Changes strategy case.
        /// </summary>
        /// <param name="cancellationToken"></param>
        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async void WFImportForReportingChangesAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uow, "M_EDED", "M_IDEDP", "M_EDEDR", "M_IDEDPH", "M_IDEDC", "M_IDED", "M_IDEDR");

                        var repoBuff = new DeviceRawDataV1DbRepository() { UnitOfWork = uow };
                        var repo = new DeviceDataV1DbRepository() { UnitOfWork = uow };
                        var wacTerranovaReadings = new TerranovaReadingsV1WebApiClient();
                        var repoTerranovaReadings = new TerranovaReadingsV1Repository(wacTerranovaReadings);
                        var wacTerranovaWorkForce = new TerranovaWorkForceV1WebApiClient();
                        var repoTerranovaWorkForce = new TerranovaWorkForceV1Repository(wacTerranovaWorkForce);

                        var service = new DeviceDataV1Service(repo, repoBuff, repoTerranovaReadings, repoTerranovaWorkForce) { UnitOfWork = uow };

                        var sinfo = SampleORM.BuildSampleSINFO();
                        SINFODB.Create(sinfo, uow);
                        uow.Context.User.CompanyIdItems.Add(new SINFOKEY() { IDN = sinfo.IDN }.GetId(uow.Encryptor));

                        var serviceEE = MdmServiceKind.Electric;
                        string sampleCODUTE = "0123456789101111";
                        string sampleCODMSE = "59030001";
                        Tuple<MMU, UTE, MSE> sampleDataSet = SampleORM.CreateSampleUTEMMUMSE(serviceEE, uow, codmse: sampleCODMSE, codute: sampleCODUTE);
                        var mse = sampleDataSet.Item3;
                        var now = DateTime.Now;

                        var wfDataset2 = CreateWFImportDataset2(now, sinfo.IDN, mse.KSE, MdmDeviceDataStorageKind.Changes, uow);

                        ////////// RUN THE WORKFLOW STEP
                        await service.ImportForReportingAsync(10, 1, cancellationToken).ConfigureAwait(false);

                        // Check M_IDEDP
                        List<M_IDEDP> midedps = M_IDEDPDB.Search(sinfo.IDN, mse.KSE, DataCodeAutoconn, uow);
                        Assert.Equal(2, midedps.Count);
                        var midedp = midedps.Where(item => item.VAL == "000").FirstOrDefault();
                        Assert.Equal(MdmInternalDeviceDataStatus.Imported, midedp?.FST);
                        midedp = midedps.Where(item => item.VAL == "001c").FirstOrDefault();
                        Assert.Equal(MdmInternalDeviceDataStatus.Imported, midedp?.FST);

                        midedps = M_IDEDPDB.Search(sinfo.IDN, mse.KSE, DataCodePdm, uow);
                        Assert.Single(midedps);
                        midedp = midedps.Where(item => item.VAL == "002").FirstOrDefault();
                        Assert.Equal(MdmInternalDeviceDataStatus.Imported, midedp?.FST);

                        // Check M_IDEDPH
                        List<M_IDEDPH> midedphs = SearchIDEDPH(sinfo.IDN, mse.KSE, null, 100, uow);
                        Assert.Equal(8, midedphs.Count);
                        var expected = new List<(string, string, MdmInternalDeviceDataStatus, MdmInternalDeviceDataStatus)>()
                        {
                            ("001", DataCodeAutoconn, MdmInternalDeviceDataStatus.New, MdmInternalDeviceDataStatus.FinalStatus),
                            ("001b", DataCodeAutoconn, MdmInternalDeviceDataStatus.New, MdmInternalDeviceDataStatus.FinalStatus),
                            ("001c", DataCodeAutoconn, MdmInternalDeviceDataStatus.New, MdmInternalDeviceDataStatus.Imported),
                            ("001d", DataCodeAutoconn, MdmInternalDeviceDataStatus.New, MdmInternalDeviceDataStatus.FinalStatus),
                            ("002", DataCodePdm, MdmInternalDeviceDataStatus.New, MdmInternalDeviceDataStatus.Imported),
                            ("003", DataCodePdm, MdmInternalDeviceDataStatus.New, MdmInternalDeviceDataStatus.FinalStatus),
                            ("004", DataCodePdm, MdmInternalDeviceDataStatus.New, MdmInternalDeviceDataStatus.FinalStatus),
                            ("004b", DataCodePdm, MdmInternalDeviceDataStatus.New, MdmInternalDeviceDataStatus.Imported),
                        };
                        foreach (var exp in expected)
                        {
                            var filteredDb = midedphs.Where(
                                dbItem => exp.Item1 == dbItem.VAL && exp.Item2 == dbItem.CODE && exp.Item3 == dbItem.FSTO && exp.Item4 == dbItem.FSTN);
                            Assert.Single(filteredDb);
                        }

                        // Check M_IDEDR
                        var qb = uow.CreateQueryBuilder();
                        qb.AppendSelectQuery<M_IDEDR>();
                        var midedrs = qb.Search<M_IDEDR>();
                        foreach (var exp in expected)
                        {
                            if (exp.Item3 == MdmInternalDeviceDataStatus.New && exp.Item4 == MdmInternalDeviceDataStatus.FinalStatus)
                            {
                                AssertEqual(wfDataset2[exp.Item1], midedrs.Find(x => x.VAL == exp.Item1));
                            }
                        }

                        // Check M_IDEDC
                        var midedcs = M_IDEDCDB.SearchforExtended(serviceEE, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 100, uow);
                        Assert.Equal(2, midedcs.Count);

                        CheckCurrentItem(midedcs, sinfo.IDN, mse.KSE, "001c", DataCodeAutoconn, wfDataset2["001c"]);
                        CheckCurrentItem(midedcs, sinfo.IDN, mse.KSE, "002", DataCodePdm, wfDataset2["002"]);

                        // Check M_IDED
                        var mideds = M_IDEDDB.SearchForExtended(serviceEE, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 100, uow);
                        Assert.Equal(2, mideds.Count);
                        CheckProcItem(mideds, sinfo.IDN, mse.KSE, "001c", wfDataset2["001c"]);
                        CheckProcItem(mideds, sinfo.IDN, mse.KSE, "002", wfDataset2["002"]);

                        // insert data for existing IDN/KSE/CODE with same VAL and DTA less than existing imported data
                        var olderData = wfDataset2["002"];
                        var origDate = olderData.DTA;
                        var oldDate = origDate.AddMinutes(-30);
                        olderData.DTA = oldDate;
                        var olderDataDb = SampleORM.Create(olderData, uow);
                        // restore the original value
                        wfDataset2["002"].DTA = origDate;

                        ////////// RUN THE WORKFLOW STEP
                        await service.ImportForReportingAsync(10, 1, cancellationToken).ConfigureAwait(false);

                        // Check M_IDEDP
                        midedps = M_IDEDPDB.Search(sinfo.IDN, mse.KSE, null, uow);
                        var midedpdbs = midedps.Where(item => item.VAL == "002");
                        Assert.Single(midedpdbs);

                        // Check M_IDEDPH
                        var midedpdbhs = SearchIDEDPH(sinfo.IDN, mse.KSE, null, 100, uow);
                        var midedph = midedpdbhs.Where(item => item.VAL == "002" && item.DTA == oldDate).FirstOrDefault();
                        Assert.Equal(MdmInternalDeviceDataStatus.New, midedph?.FSTO);
                        Assert.Equal(MdmInternalDeviceDataStatus.FinalStatus, midedph?.FSTN);

                        // Check M_IDEDR
                        qb.AppendSelectQuery<M_IDEDR>();
                        midedrs = qb.Search<M_IDEDR>();
                        AssertEqual(wfDataset2["002"], midedrs.Find(x => x.VAL == "002"), true);

                        // Check M_IDEDC (not changed)
                        midedcs = M_IDEDCDB.SearchforExtended(serviceEE, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 100, uow);
                        Assert.Equal(2, midedcs.Count);

                        var filteredMidedc = midedcs.Where(item => item.VAL == "002").FirstOrDefault();
                        Assert.Equal(sinfo.IDN, filteredMidedc?.IDN);
                        Assert.Equal(mse.KSE, filteredMidedc?.KSE);
                        Assert.Equal(DataCodePdm, filteredMidedc?.CODE);
                        AssertEqual(wfDataset2["002"], filteredMidedc);
                        Assert.Equal(origDate, filteredMidedc.DTA);

                        // Check M_IDED (not changed)
                        mideds = M_IDEDDB.SearchForExtended(serviceEE, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 100, uow);
                        Assert.Equal(2, mideds.Count);
                        var filteredMided = mideds.Where(item => item.VAL == "002").FirstOrDefault();
                        Assert.Equal(sinfo.IDN, filteredMided.IDN);
                        Assert.Equal(mse.KSE, filteredMided.KSE);
                        AssertEqual(wfDataset2["002"], filteredMided);

                        // insert data for existing IDN/KSE/CODE with same VAL and DTA greater than existing imported data
                        var newData = wfDataset2["002"];
                        origDate = newData.DTA;
                        var newDate = origDate.AddMinutes(30);
                        newData.DTA = newDate;
                        var newDataDb = SampleORM.Create(newData, uow);
                        // restore the original value
                        wfDataset2["002"].DTA = origDate;

                        ////////// RUN THE WORKFLOW STEP
                        await service.ImportForReportingAsync(10, 1, cancellationToken).ConfigureAwait(false);

                        // Check M_IDEDP
                        midedps = M_IDEDPDB.Search(sinfo.IDN, mse.KSE, null, uow);
                        midedpdbs = midedps.Where(item => item.VAL == "002");
                        Assert.Equal(2, midedpdbs.Count());

                        // Check M_IDEDPH
                        midedpdbhs = SearchIDEDPH(sinfo.IDN, mse.KSE, null, 100, uow);
                        midedph = midedpdbhs.Where(item => item.VAL == "002" && item.DTA == newDate).FirstOrDefault();
                        Assert.Equal(MdmInternalDeviceDataStatus.New, midedph?.FSTO);
                        Assert.Equal(MdmInternalDeviceDataStatus.Imported, midedph?.FSTN);

                        // Check M_IDEDC (changed)
                        midedcs = M_IDEDCDB.SearchforExtended(serviceEE, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 100, uow);
                        Assert.Equal(2, midedcs.Count);

                        filteredMidedc = midedcs.Where(item => item.VAL == "002").FirstOrDefault();
                        Assert.Equal(sinfo.IDN, filteredMidedc?.IDN);
                        Assert.Equal(mse.KSE, filteredMidedc?.KSE);
                        Assert.Equal(DataCodePdm, filteredMidedc?.CODE);
                        Assert.Equal(newDate, filteredMidedc.DTA);

                        // Check M_IDED (changed)
                        mideds = M_IDEDDB.SearchForExtended(serviceEE, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 100, uow);
                        Assert.Equal(2, mideds.Count);
                        filteredMided = mideds.Where(item => item.VAL == "002").FirstOrDefault();
                        Assert.Equal(sinfo.IDN, filteredMided.IDN);
                        Assert.Equal(mse.KSE, filteredMided.KSE);
                        Assert.Equal(origDate, filteredMided.DTA);
                        Assert.Equal(newDate, filteredMided.DTU);

                        // insert data for existing IDN/KSE/CODE with different VAL and DTA greater than existing imported data
                        newData = wfDataset2["002"];
                        origDate = newData.DTA;
                        var origVal = newData.VAL;
                        newDate = origDate.AddMinutes(45);
                        newData.DTA = newDate;
                        var newVal = "002b";
                        newData.VAL = newVal;
                        newDataDb = SampleORM.Create(newData, uow);
                        // restore the original value
                        wfDataset2["002"].DTA = origDate;
                        wfDataset2["002"].VAL = origVal;

                        ////////// RUN THE WORKFLOW STEP
                        await service.ImportForReportingAsync(10, 1, cancellationToken).ConfigureAwait(false);

                        // Check M_IDEDP
                        midedps = M_IDEDPDB.Search(sinfo.IDN, mse.KSE, null, uow);
                        var midedpdb = midedps.Where(item => item.VAL == "002b").FirstOrDefault();
                        Assert.Equal(MdmInternalDeviceDataStatus.Imported, midedpdb?.FST);

                        // Check M_IDEDPH
                        midedpdbhs = SearchIDEDPH(sinfo.IDN, mse.KSE, null, 100, uow);
                        midedph = midedpdbhs.Where(item => item.VAL == "002b" && item.DTA == newDate).FirstOrDefault();
                        Assert.Equal(MdmInternalDeviceDataStatus.New, midedph?.FSTO);
                        Assert.Equal(MdmInternalDeviceDataStatus.Imported, midedph?.FSTN);

                        // Check M_IDEDC (changed)
                        midedcs = M_IDEDCDB.SearchforExtended(serviceEE, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 100, uow);
                        Assert.Equal(2, midedcs.Count);

                        filteredMidedc = midedcs.Where(item => item.CODE == DataCodePdm).FirstOrDefault();
                        Assert.Equal(sinfo.IDN, filteredMidedc?.IDN);
                        Assert.Equal(mse.KSE, filteredMidedc?.KSE);
                        Assert.Equal(newDate, filteredMidedc.DTA);
                        Assert.Equal(newVal, filteredMidedc.VAL);

                        // Check M_IDED (new record added)
                        mideds = M_IDEDDB.SearchForExtended(serviceEE, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 100, uow);
                        Assert.Equal(3, mideds.Count);
                        filteredMided = mideds.Where(item => item.VAL == "002b").FirstOrDefault();
                        Assert.Equal(sinfo.IDN, filteredMided.IDN);
                        Assert.Equal(mse.KSE, filteredMided.KSE);
                        Assert.Equal(newDate, filteredMided.DTA);
                        Assert.Equal(newDate, filteredMided.DTU);

                        var nProcItemsFinal = M_IDEDPDB.Search(null, null, null, uow).Where(item => item.FST == MdmInternalDeviceDataStatus.FinalStatus).Count();
                        Assert.Equal(0, nProcItemsFinal);
                    }
                    catch (Exception ex)
                    {
                        Assert.True(false, ex.Message);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                })
                .ConfigureAwait(false);
            }
        }

        /// <summary>
        /// Import data with both Changes and History strategy, the second time using older date (DTA).
        /// </summary>
        /// <param name="cancellationToken"></param>
        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async void WFImportOlderDataAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uow, "M_EDED", "M_IDEDP", "M_EDEDR", "M_IDEDPH", "M_IDEDC", "M_IDED", "M_IDEDR");

                        var repoBuff = new DeviceRawDataV1DbRepository() { UnitOfWork = uow };
                        var repo = new DeviceDataV1DbRepository() { UnitOfWork = uow };
                        var wacTerranovaReadings = new TerranovaReadingsV1WebApiClient();
                        var repoTerranovaReadings = new TerranovaReadingsV1Repository(wacTerranovaReadings);
                        var wacTerranovaWorkForce = new TerranovaWorkForceV1WebApiClient();
                        var repoTerranovaWorkForce = new TerranovaWorkForceV1Repository(wacTerranovaWorkForce);

                        var service = new DeviceDataV1Service(repo, repoBuff, repoTerranovaReadings, repoTerranovaWorkForce) { UnitOfWork = uow };

                        var sinfo = SampleORM.BuildSampleSINFO();
                        SINFODB.Create(sinfo, uow);
                        uow.Context.User.CompanyIdItems.Add(new SINFOKEY() { IDN = sinfo.IDN }.GetId(uow.Encryptor));

                        var nMeters = 4;
                        var nSamples = 3;

                        var baseDate = DateTime.Now.AddMinutes(-30);
                        var dataSet1h = CreateWFImportDataset(baseDate, sinfo.IDN, nMeters, nSamples, new TimeSpan(0, 1, 0), MdmDeviceDataStorageKind.History, uow);
                        var dataSet1c = CreateWFImportDataset(baseDate, sinfo.IDN, nMeters, nSamples, new TimeSpan(0, 1, 0), MdmDeviceDataStorageKind.Changes, uow);

                        ////// Import for Reporting
                        await service.ImportForReportingAsync(2 * nMeters * nSamples, 1, cancellationToken).ConfigureAwait(false);

                        // Check M_IDEDP
                        var midedps = M_IDEDPDB.Search(null, null, null, uow);
                        var nMidedpFirstImport = midedps.Count;
                        Assert.Equal(nMeters * nSamples + nMeters, nMidedpFirstImport);
                        var midedpdbs = midedps.Where(item => item.FST == MdmInternalDeviceDataStatus.Imported && item.TSTORE == MdmDeviceDataStorageKind.History).ToList();
                        Assert.Equal(nMeters * nSamples, midedpdbs.Count);
                        midedpdbs = midedps.Where(item => item.FST == MdmInternalDeviceDataStatus.Imported && item.TSTORE == MdmDeviceDataStorageKind.Changes).ToList();
                        Assert.Equal(nMeters, midedpdbs.Count);

                        // Check M_IDEDPH
                        var midedpdbhs = SearchIDEDPH(null, null, null, 100, uow);
                        var nMidedphFirstImport = midedpdbhs.Count;
                        Assert.Equal(2 * nMeters * nSamples, nMidedphFirstImport);
                        var midedpdbhsFiltered = midedpdbhs.Where(item => item.TSTORE == MdmDeviceDataStorageKind.History && item.FSTN == MdmInternalDeviceDataStatus.Imported).ToList();
                        Assert.Equal(nMeters * nSamples, midedpdbhsFiltered.Count);
                        midedpdbhsFiltered = midedpdbhs.Where(item => item.TSTORE == MdmDeviceDataStorageKind.Changes && item.FSTN == MdmInternalDeviceDataStatus.Imported).ToList();
                        Assert.Equal(nMeters, midedpdbhsFiltered.Count);
                        midedpdbhsFiltered = midedpdbhs.Where(item => item.TSTORE == MdmDeviceDataStorageKind.Changes && item.FSTN == MdmInternalDeviceDataStatus.FinalStatus).ToList();
                        var nChangesFinalFirstImport = midedpdbhsFiltered.Count;
                        Assert.Equal((nSamples - 1) * nMeters, nChangesFinalFirstImport);

                        // Check M_IDEDC
                        var midedcs = M_IDEDCDB.SearchforExtended(MdmServiceKind.Electric, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 100, uow);
                        var nMidedcFirstImport = midedcs.Count;
                        Assert.Equal(2 * nMeters, nMidedcFirstImport);
                        var midedcsLastValue = midedcs.Where(item => item.VAL.Substring(item.VAL.Length - 4) == "0000").ToList();
                        Assert.Equal(2 * nMeters, midedcsLastValue.Count);

                        // Check M_IDED
                        var mideds = M_IDEDDB.SearchForExtended(MdmServiceKind.Electric, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 100, uow);
                        var nMidedFirstImport = mideds.Count;
                        Assert.Equal(nMeters * nSamples + nMeters, nMidedFirstImport);

                        // Insert data with older DTA
                        baseDate = baseDate.AddMinutes(-10);
                        var nOlder = 2;
                        var dataSet2h = CreateWFImportDataset(baseDate, dataSet1h, nOlder, new TimeSpan(0, 1, 0), MdmDeviceDataStorageKind.History, uow);
                        var dataSet2c = CreateWFImportDataset(baseDate, dataSet1c, nOlder, new TimeSpan(0, 1, 0), MdmDeviceDataStorageKind.Changes, uow);

                        ////// Import for Reporting
                        await service.ImportForReportingAsync(2 * nMeters * nOlder, 1, cancellationToken).ConfigureAwait(false);

                        midedps = M_IDEDPDB.Search(null, null, null, uow);
                        // only history strategy data is added, changes data rejected and moved to final status
                        Assert.Equal(nMidedpFirstImport + nMeters * nOlder, midedps.Count);

                        midedpdbhs = SearchIDEDPH(null, null, null, 100, uow);
                        Assert.Equal(nMidedphFirstImport + 2 * nMeters * nOlder, midedpdbhs.Count);
                        var filteredMidedpdbhs = midedpdbhs.Where(item => item.TSTORE == MdmDeviceDataStorageKind.Changes && item.FSTN == MdmInternalDeviceDataStatus.FinalStatus);
                        Assert.Equal(nChangesFinalFirstImport + nMeters * nOlder, filteredMidedpdbhs.Count());

                        // check that all "Changes" data with older DTA is rejected
                        var qb = uow.CreateQueryBuilder();
                        qb.AppendSelectQuery<M_IDEDR>();
                        var midedrs = qb.Search<M_IDEDR>();
                        foreach (var oldChangingValue in dataSet2c.Keys)
                        {
                            var oldChanging = dataSet2c[oldChangingValue];
                            AssertEqual(oldChanging, midedrs.Find(x => x.IDN == oldChanging.IDN && x.KSE == oldChanging.KSE && x.CODE == oldChanging.CODE && x.DTA == oldChanging.DTA));
                        }

                        midedcs = M_IDEDCDB.SearchforExtended(MdmServiceKind.Electric, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 100, uow);
                        Assert.Equal(nMidedcFirstImport, midedcs.Count);

                        mideds = M_IDEDDB.SearchForExtended(MdmServiceKind.Electric, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 100, uow);
                        Assert.Equal(nMidedFirstImport + nMeters * nOlder, mideds.Count);

                        var nProcItemsFinal = M_IDEDPDB.Search(null, null, null, uow).Where(item => item.FST == MdmInternalDeviceDataStatus.FinalStatus).Count();
                        Assert.Equal(0, nProcItemsFinal);
                    }
                    catch (Exception ex)
                    {
                        Assert.True(false, ex.Message);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                })
                .ConfigureAwait(false);
            }
        }

        /// <summary>
        /// Import data with both Changes and History strategy, the second time using newer data (DTA) and same values.
        /// </summary>
        /// <param name="cancellationToken"></param>
        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async void WFImportNewerDataSameValueAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uow, "M_EDED", "M_IDEDP", "M_EDEDR", "M_IDEDPH", "M_IDEDC", "M_IDED");

                        var repoBuff = new DeviceRawDataV1DbRepository() { UnitOfWork = uow };
                        var repo = new DeviceDataV1DbRepository() { UnitOfWork = uow };
                        var wacTerranovaReadings = new TerranovaReadingsV1WebApiClient();
                        var repoTerranovaReadings = new TerranovaReadingsV1Repository(wacTerranovaReadings);
                        var wacTerranovaWorkForce = new TerranovaWorkForceV1WebApiClient();
                        var repoTerranovaWorkForce = new TerranovaWorkForceV1Repository(wacTerranovaWorkForce);

                        var service = new DeviceDataV1Service(repo, repoBuff, repoTerranovaReadings, repoTerranovaWorkForce) { UnitOfWork = uow };

                        var sinfo = SampleORM.BuildSampleSINFO();
                        SINFODB.Create(sinfo, uow);
                        uow.Context.User.CompanyIdItems.Add(new SINFOKEY() { IDN = sinfo.IDN }.GetId(uow.Encryptor));

                        var nMeters = 4;
                        var nSamples = 3;

                        var baseDate = DateTime.Now.AddMinutes(-30);
                        var dataSet1h = CreateWFImportDataset(baseDate, sinfo.IDN, nMeters, nSamples, new TimeSpan(0, 1, 0), MdmDeviceDataStorageKind.History, uow);
                        var dataSet1c = CreateWFImportDataset(baseDate, sinfo.IDN, nMeters, nSamples, new TimeSpan(0, 1, 0), MdmDeviceDataStorageKind.Changes, uow);

                        ////// Import for Reporting
                        await service.ImportForReportingAsync(2 * nMeters * nSamples, 1, cancellationToken).ConfigureAwait(false);

                        var midedps = M_IDEDPDB.Search(null, null, null, uow);
                        var nMidedpFirstImport = midedps.Count;

                        var midedpdbhs = SearchIDEDPH(null, null, null, 100, uow);
                        var nMidedphFirstImport = midedpdbhs.Count;
                        var midedpdbhsFiltered = midedpdbhs.Where(item => item.TSTORE == MdmDeviceDataStorageKind.Changes && item.FSTN == MdmInternalDeviceDataStatus.FinalStatus).ToList();
                        var nChangesFinalFirstImport = midedpdbhsFiltered.Count;
                        Assert.Equal(nMeters * (nSamples - 1), nChangesFinalFirstImport);

                        var midedcs = M_IDEDCDB.SearchforExtended(MdmServiceKind.Electric, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 100, uow);
                        var nMidedcFirstImport = midedcs.Count;

                        var mideds = M_IDEDDB.SearchForExtended(MdmServiceKind.Electric, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 100, uow);
                        var nMidedFirstImport = mideds.Count;

                        // Insert data with newer DTA and same value
                        baseDate = baseDate.AddMinutes(10);
                        var nNewer = 2;
                        var dataSet2h = CreateWFImportDataset(baseDate, dataSet1h, nNewer, new TimeSpan(0, 1, 0), MdmDeviceDataStorageKind.History, uow);
                        var dataSet2c = CreateWFImportDataset(baseDate, dataSet1c, nNewer, new TimeSpan(0, 1, 0), MdmDeviceDataStorageKind.Changes, uow);

                        ////// Import for Reporting
                        await service.ImportForReportingAsync(2 * nMeters * nNewer, 1, cancellationToken).ConfigureAwait(false);

                        midedps = M_IDEDPDB.Search(null, null, null, uow);
                        // history and last changes data is added
                        Assert.Equal(nMidedpFirstImport + nMeters * nNewer + nMeters, midedps.Count);

                        midedpdbhs = SearchIDEDPH(null, null, null, 100, uow);
                        Assert.Equal(nMidedphFirstImport + 2 * nMeters * nNewer, midedpdbhs.Count);
                        var filteredMidedpdbhs = midedpdbhs.Where(item => item.TSTORE == MdmDeviceDataStorageKind.Changes && item.FSTN == MdmInternalDeviceDataStatus.FinalStatus);
                        // only last changes are imported, the other are moved to the final status
                        Assert.Equal(nChangesFinalFirstImport + nMeters * (nNewer - 1), filteredMidedpdbhs.Count());

                        midedcs = M_IDEDCDB.SearchforExtended(MdmServiceKind.Electric, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 100, uow);
                        Assert.Equal(nMidedcFirstImport, midedcs.Count);

                        mideds = M_IDEDDB.SearchForExtended(MdmServiceKind.Electric, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 100, uow);
                        // all history data is added, changes data is not added as they have the same value (DTU is updated)
                        Assert.Equal(nMidedFirstImport + nMeters * nNewer, mideds.Count);

                        var nProcItemsFinal = M_IDEDPDB.Search(null, null, null, uow).Where(item => item.FST == MdmInternalDeviceDataStatus.FinalStatus).Count();
                        Assert.Equal(0, nProcItemsFinal);
                    }
                    catch (Exception ex)
                    {
                        Assert.True(false, ex.Message);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                })
                .ConfigureAwait(false);
            }
        }

        /// <summary>
        /// Import data with both Changes and History strategy, the second time using newer data (DTA) and different values.
        /// </summary>
        /// <param name="cancellationToken"></param>
        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async void WFImportNewerDataNewValueAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uow, "M_EDED", "M_IDEDP", "M_EDEDR", "M_IDEDPH", "M_IDEDC", "M_IDED");

                        var repoBuff = new DeviceRawDataV1DbRepository() { UnitOfWork = uow };
                        var repo = new DeviceDataV1DbRepository() { UnitOfWork = uow };
                        var wacTerranovaReadings = new TerranovaReadingsV1WebApiClient();
                        var repoTerranovaReadings = new TerranovaReadingsV1Repository(wacTerranovaReadings);
                        var wacTerranovaWorkForce = new TerranovaWorkForceV1WebApiClient();
                        var repoTerranovaWorkForce = new TerranovaWorkForceV1Repository(wacTerranovaWorkForce);

                        var service = new DeviceDataV1Service(repo, repoBuff, repoTerranovaReadings, repoTerranovaWorkForce) { UnitOfWork = uow };

                        var sinfo = SampleORM.BuildSampleSINFO();
                        SINFODB.Create(sinfo, uow);
                        uow.Context.User.CompanyIdItems.Add(new SINFOKEY() { IDN = sinfo.IDN }.GetId(uow.Encryptor));

                        var nMeters = 4;
                        var nSamples = 3;

                        var baseDate = DateTime.Now.AddMinutes(-30);
                        var dataSet1h = CreateWFImportDataset(baseDate, sinfo.IDN, nMeters, nSamples, new TimeSpan(0, 1, 0), MdmDeviceDataStorageKind.History, uow);
                        var dataSet1c = CreateWFImportDataset(baseDate, sinfo.IDN, nMeters, nSamples, new TimeSpan(0, 1, 0), MdmDeviceDataStorageKind.Changes, uow);

                        ////// Import for Reporting
                        await service.ImportForReportingAsync(2 * nMeters * nSamples, 1, cancellationToken).ConfigureAwait(false);

                        var midedps = M_IDEDPDB.Search(null, null, null, uow);
                        var nMidedpFirstImport = midedps.Count;

                        var midedpdbhs = SearchIDEDPH(null, null, null, 100, uow);
                        var nMidedphFirstImport = midedpdbhs.Count;
                        var midedpdbhsFiltered = midedpdbhs.Where(item => item.TSTORE == MdmDeviceDataStorageKind.Changes && item.FSTN == MdmInternalDeviceDataStatus.FinalStatus).ToList();
                        var nChangesFinalFirstImport = midedpdbhsFiltered.Count;
                        Assert.Equal(nMeters * (nSamples - 1), nChangesFinalFirstImport);

                        var midedcs = M_IDEDCDB.SearchforExtended(MdmServiceKind.Electric, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 100, uow);
                        var nMidedcFirstImport = midedcs.Count;

                        var mideds = M_IDEDDB.SearchForExtended(MdmServiceKind.Electric, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 100, uow);
                        var nMidedFirstImport = mideds.Count;

                        // Insert data with newer DTA and new value
                        baseDate = baseDate.AddMinutes(10);
                        var nNewer = 2;
                        var dataSet2h = CreateWFImportDataset(baseDate, dataSet1h, nNewer, new TimeSpan(0, 1, 0), MdmDeviceDataStorageKind.History, uow, true);
                        var dataSet2c = CreateWFImportDataset(baseDate, dataSet1c, nNewer, new TimeSpan(0, 1, 0), MdmDeviceDataStorageKind.Changes, uow, true);

                        ////// Import for Reporting
                        await service.ImportForReportingAsync(2 * nMeters * nNewer, 1, cancellationToken).ConfigureAwait(false);

                        midedps = M_IDEDPDB.Search(null, null, null, uow);
                        // history and last changes data is added
                        Assert.Equal(nMidedpFirstImport + nMeters * nNewer + nMeters, midedps.Count);

                        midedpdbhs = SearchIDEDPH(null, null, null, 100, uow);
                        Assert.Equal(nMidedphFirstImport + 2 * nMeters * nNewer, midedpdbhs.Count);
                        var filteredMidedpdbhs = midedpdbhs.Where(item => item.TSTORE == MdmDeviceDataStorageKind.Changes && item.FSTN == MdmInternalDeviceDataStatus.FinalStatus);
                        // only last changes are imported, the other are moved to the final status
                        Assert.Equal(nChangesFinalFirstImport + nMeters * (nNewer - 1), filteredMidedpdbhs.Count());

                        midedcs = M_IDEDCDB.SearchforExtended(MdmServiceKind.Electric, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 100, uow);
                        Assert.Equal(nMidedcFirstImport, midedcs.Count);
                        foreach (var dbData in midedcs)
                        {
                            var datasetItem = dataSet2c.Where(item => item.Value.IDN == dbData.IDN && item.Value.KSE == dbData.KSE && item.Value.CODE == dbData.CODE).OrderBy(item => item.Value.DTA).LastOrDefault();
                            if (datasetItem.Value == null)
                            {
                                datasetItem = dataSet2h.Where(item => item.Value.IDN == dbData.IDN && item.Value.KSE == dbData.KSE && item.Value.CODE == dbData.CODE).OrderBy(item => item.Value.DTA).LastOrDefault();
                            }
                            Assert.Equal(datasetItem.Value?.VAL, dbData.VAL);
                        }

                        mideds = M_IDEDDB.SearchForExtended(MdmServiceKind.Electric, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 100, uow);
                        // all history data is added, last changes data is also added as they have a new value
                        Assert.Equal(nMidedFirstImport + nMeters * nNewer + nMeters, mideds.Count);

                        var nProcItemsFinal = M_IDEDPDB.Search(null, null, null, uow).Where(item => item.FST == MdmInternalDeviceDataStatus.FinalStatus).Count();
                        Assert.Equal(0, nProcItemsFinal);
                    }
                    catch (Exception ex)
                    {
                        Assert.True(false, ex.Message);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                })
                .ConfigureAwait(false);
            }
        }

        /// <summary>
        /// Repeat the import step with data referring to the same device, alternating History and Changes strategy,
        /// </summary>
        /// <param name="cancellationToken"></param>
        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async void WFImportHistoryChangeSameDeviceAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uow, "M_EDED", "M_IDEDP", "M_EDEDR", "M_IDEDPH", "M_IDEDC", "M_IDED");

                        var repoBuff = new DeviceRawDataV1DbRepository() { UnitOfWork = uow };
                        var repo = new DeviceDataV1DbRepository() { UnitOfWork = uow };
                        var wacTerranovaReadings = new TerranovaReadingsV1WebApiClient();
                        var repoTerranovaReadings = new TerranovaReadingsV1Repository(wacTerranovaReadings);
                        var wacTerranovaWorkForce = new TerranovaWorkForceV1WebApiClient();
                        var repoTerranovaWorkForce = new TerranovaWorkForceV1Repository(wacTerranovaWorkForce);

                        var service = new DeviceDataV1Service(repo, repoBuff, repoTerranovaReadings, repoTerranovaWorkForce) { UnitOfWork = uow };

                        var sinfo = SampleORM.BuildSampleSINFO();
                        SINFODB.Create(sinfo, uow);
                        uow.Context.User.CompanyIdItems.Add(new SINFOKEY() { IDN = sinfo.IDN }.GetId(uow.Encryptor));

                        var nMeters = 2;
                        var nSamples = 5;

                        var baseDate = DateTime.Now.AddMinutes(-30);
                        var dataSet1h = CreateWFImportDataset(baseDate, sinfo.IDN, nMeters, nSamples, new TimeSpan(0, 1, 0), MdmDeviceDataStorageKind.History, uow);

                        ////// Import for Reporting
                        await service.ImportForReportingAsync(100 * nMeters * nSamples, 1, cancellationToken).ConfigureAwait(false);

                        var midedps = M_IDEDPDB.Search(null, null, null, uow);
                        var nMidedpFirstImport = midedps.Count;

                        var midedpdbhs = SearchIDEDPH(null, null, null, 100, uow);
                        var nMidedphFirstImport = midedpdbhs.Count;
                        var midedpdbhsFiltered = midedpdbhs.Where(item => item.TSTORE == MdmDeviceDataStorageKind.History && item.FSTN == MdmInternalDeviceDataStatus.FinalStatus).ToList();
                        Assert.Empty(midedpdbhsFiltered);

                        // Insert data for the same devices with newer DTA, new value and Changing strategy
                        baseDate = baseDate.AddMinutes(5);
                        var nNewer = 1;
                        var dataSet2c = CreateWFImportDataset(baseDate, dataSet1h, nNewer, new TimeSpan(0, 1, 0), MdmDeviceDataStorageKind.Changes, uow, true);

                        ////// Import for Reporting
                        await service.ImportForReportingAsync(nMeters * nNewer, 1, cancellationToken).ConfigureAwait(false);

                        midedps = M_IDEDPDB.Search(null, null, null, uow);
                        // Changes data is added
                        var nMidedpSecondImport = midedps.Count;
                        Assert.Equal(nMidedpFirstImport + nMeters * nNewer, nMidedpSecondImport);

                        midedpdbhs = SearchIDEDPH(null, null, null, 100, uow);
                        var nMidedphSecondImport = midedpdbhs.Count;
                        Assert.Equal(nMidedphFirstImport + nMeters * nNewer, nMidedphSecondImport);
                        var filteredMidedpdbhs = midedpdbhs.Where(item => item.TSTORE == MdmDeviceDataStorageKind.Changes && item.FSTN == MdmInternalDeviceDataStatus.Imported);
                        Assert.Equal(nMeters, filteredMidedpdbhs.Count());

                        var midedcs = M_IDEDCDB.SearchforExtended(MdmServiceKind.Electric, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 100, uow);
                        Assert.Equal(nMeters, midedcs.Count);
                        foreach (var dbData in midedcs)
                        {
                            var datasetItem = dataSet2c.Where(item => item.Value.IDN == dbData.IDN && item.Value.KSE == dbData.KSE && item.Value.CODE == dbData.CODE).OrderBy(item => item.Value.DTA).LastOrDefault();
                            Assert.Equal(datasetItem.Value?.VAL, dbData.VAL);
                        }

                        var mideds = M_IDEDDB.SearchForExtended(MdmServiceKind.Electric, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 100, uow);
                        // changes data is added to already inserted history data
                        Assert.Equal(nMeters + nMeters * nSamples, mideds.Count);

                        // Insert data for the same devices with newer DTA, History strategy and a new value
                        baseDate = baseDate.AddMinutes(5);
                        var nNewerDifferentValue = 1;
                        var dataSet3h = CreateWFImportDataset(baseDate, dataSet2c, nNewerDifferentValue, new TimeSpan(0, 1, 0), MdmDeviceDataStorageKind.History, uow);

                        ////// Import for Reporting
                        await service.ImportForReportingAsync(nMeters * nNewerDifferentValue, 1, cancellationToken).ConfigureAwait(false);

                        midedps = M_IDEDPDB.Search(null, null, null, uow);
                        var nMidedpThirdImport = midedps.Count;
                        Assert.Equal(nMidedpSecondImport + nMeters * nNewerDifferentValue, nMidedpThirdImport);

                        midedpdbhs = SearchIDEDPH(null, null, null, 100, uow);
                        var nMidedphThirdImport = midedpdbhs.Count;
                        Assert.Equal(nMidedphSecondImport + nMeters * nNewerDifferentValue, nMidedphThirdImport);
                        filteredMidedpdbhs = midedpdbhs.Where(item => item.TSTORE == MdmDeviceDataStorageKind.History && item.FSTN == MdmInternalDeviceDataStatus.Imported);
                        Assert.Equal(nMeters * nSamples + nMeters * nNewerDifferentValue, filteredMidedpdbhs.Count());

                        midedcs = M_IDEDCDB.SearchforExtended(MdmServiceKind.Electric, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 100, uow);
                        Assert.Equal(nMeters, midedcs.Count);
                        foreach (var dbData in midedcs)
                        {
                            var datasetItem = dataSet3h.Where(item => item.Value.IDN == dbData.IDN && item.Value.KSE == dbData.KSE && item.Value.CODE == dbData.CODE).OrderBy(item => item.Value.DTA).LastOrDefault();
                            Assert.Equal(datasetItem.Value?.VAL, dbData.VAL);
                        }

                        mideds = M_IDEDDB.SearchForExtended(MdmServiceKind.Electric, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 100, uow);
                        // now there are original records, plus changes, plus new history
                        Assert.Equal(nMeters * (nNewerDifferentValue + nNewer + nSamples), mideds.Count);

                        // Insert data for the same devices with newer DTA, Changes strategy and the same last value
                        baseDate = baseDate.AddMinutes(5);
                        var nNewerSameValue = 1;
                        var dataSet4c = CreateWFImportDataset(baseDate, dataSet3h, nNewerSameValue, new TimeSpan(0, 1, 0), MdmDeviceDataStorageKind.Changes, uow);

                        ////// Import for Reporting
                        await service.ImportForReportingAsync(nMeters * nNewerSameValue, 1, cancellationToken).ConfigureAwait(false);

                        midedps = M_IDEDPDB.Search(null, null, null, uow);
                        Assert.Equal(nMidedpThirdImport + nMeters * nNewerSameValue, midedps.Count);

                        midedpdbhs = SearchIDEDPH(null, null, null, 100, uow);
                        Assert.Equal(nMidedphThirdImport + nMeters * nNewerSameValue, midedpdbhs.Count);
                        filteredMidedpdbhs = midedpdbhs.Where(item => item.TSTORE == MdmDeviceDataStorageKind.Changes && item.FSTN == MdmInternalDeviceDataStatus.Imported);
                        Assert.Equal(nMeters + nMeters * nNewerSameValue, filteredMidedpdbhs.Count());

                        midedcs = M_IDEDCDB.SearchforExtended(MdmServiceKind.Electric, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 100, uow);
                        Assert.Equal(nMeters, midedcs.Count);
                        foreach (var dbData in midedcs)
                        {
                            var datasetItem = dataSet4c.Where(item => item.Value.IDN == dbData.IDN && item.Value.KSE == dbData.KSE && item.Value.CODE == dbData.CODE).OrderBy(item => item.Value.DTA).LastOrDefault();
                            Assert.Equal(datasetItem.Value?.VAL, dbData.VAL);
                        }

                        mideds = M_IDEDDB.SearchForExtended(MdmServiceKind.Electric, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 100, uow);
                        // now there are original records, plus changes, plus new history, while last changes data
                        // only update the DTU column
                        Assert.Equal(nMeters * (nNewerDifferentValue + nNewer + nSamples), mideds.Count);

                        // check the DTU update
                        foreach (var item4c in dataSet4c)
                        {
                            M_IDEDEx storedItem = mideds.Where(dbItem => dbItem.IDN == item4c.Value.IDN && dbItem.KSE == item4c.Value.KSE && dbItem.CODE == item4c.Value.CODE && dbItem.DTU == item4c.Value.DTA).SingleOrDefault();
                            Assert.NotNull(storedItem);
                            Assert.True(storedItem.DTA < storedItem.DTU);
                        }

                        var nProcItemsFinal = M_IDEDPDB.Search(null, null, null, uow).Where(item => item.FST == MdmInternalDeviceDataStatus.FinalStatus).Count();
                        Assert.Equal(0, nProcItemsFinal);
                    }
                    catch (Exception ex)
                    {
                        Assert.True(false, ex.Message);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                })
                .ConfigureAwait(false);
            }
        }

        /// <summary>
        /// Prepare the data to be exported in the M_IDEDT table.
        /// </summary>
        /// <param name="cancellationToken"></param>
        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async void WFImportPrepareExportAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uow, "M_EDED", "M_IDEDP", "M_EDEDR", "M_IDEDPH", "M_IDEDC", "M_IDED", "M_IDEDT", "M_IDEDTH");

                        var repoBuff = new DeviceRawDataV1DbRepository() { UnitOfWork = uow };
                        var repo = new DeviceDataV1DbRepository() { UnitOfWork = uow };
                        var wacTerranovaReadings = new TerranovaReadingsV1WebApiClientMock();
                        wacTerranovaReadings.ExecutionResult = TerranovaReadingsV1WebApiClientMockExecutionResult.PluginReturnOk;
                        var repoTerranovaReadings = new TerranovaReadingsV1Repository(wacTerranovaReadings);
                        var wacTerranovaWorkForce = new TerranovaWorkForceV1WebApiClient();
                        var repoTerranovaWorkForce = new TerranovaWorkForceV1Repository(wacTerranovaWorkForce);
                        var qb = uow.CreateQueryBuilder();

                        var service = new DeviceDataV1Service(repo, repoBuff, repoTerranovaReadings, repoTerranovaWorkForce) { UnitOfWork = uow };

                        // Create a company with commercial module enabled
                        var sinfoEnabled = SampleORM.BuildSampleSINFO();
                        sinfoEnabled.IDN = "ZZZ0";
                        SINFODB.Create(sinfoEnabled, uow);
                        uow.Context.User.CompanyIdItems.Add(new SINFOKEY() { IDN = sinfoEnabled.IDN }.GetId(uow.Encryptor));
                        qb.Append($@"insert into CFGNEG (IDN, PARAM, VALPARAM) 
                                     values ('{sinfoEnabled.IDN}', '{MdmSwSettingConstants.ModuleCodeForRetiEnergiaCommandsAndOtherDataInterface}', 'X')");
                        var nAffectedItems = qb.Execute();
                        Assert.Equal(1, nAffectedItems);

                        // Create a company without the commercial module enabled
                        var sinfoDisabled = SampleORM.BuildSampleSINFO();
                        sinfoDisabled.IDN = "AAA0";
                        SINFODB.Create(sinfoDisabled, uow);
                        uow.Context.User.CompanyIdItems.Add(new SINFOKEY() { IDN = sinfoDisabled.IDN }.GetId(uow.Encryptor));
                        qb.Append($@"insert into CFGNEG (IDN, PARAM, VALPARAM) 
                                     values ('{sinfoDisabled.IDN}', '{MdmSwSettingConstants.ModuleCodeForRetiEnergiaCommandsAndOtherDataInterface}', '')");
                        nAffectedItems = qb.Execute();
                        Assert.Equal(1, nAffectedItems);

                        var usedDataCodes = new List<string>() {
                            MdmDeviceDataCode.ValveState,
                            MdmDeviceDataCode.InstallationStatus,
                            MdmDeviceDataCode.ReachabilityStatus,
                        };
                        var nMeters = 2;
                        var nSamples = usedDataCodes.Count;

                        // Create some data for both the enabled and the disabled company
                        var baseDate = DateTime.Now.AddMinutes(-30);
                        var dataSetEnabledCompany = CreateWFImportDataset(baseDate, sinfoEnabled.IDN, nMeters, nSamples, new TimeSpan(0, 1, 0), MdmDeviceDataStorageKind.History, uow);
                        var dataSetDisabledCompany = CreateWFImportDataset(baseDate, sinfoDisabled.IDN, nMeters, nSamples, new TimeSpan(0, 1, 0), MdmDeviceDataStorageKind.History, uow);

                        // Set the status of data to Imported and the code to different data codes
                        var midedps = M_IDEDPDB.Search(null, null, null, uow);
                        int nData = 0;
                        foreach (var midedp in midedps)
                        {
                            var code = usedDataCodes.ElementAt(nData % usedDataCodes.Count);

                            qb.Append("update M_IDEDP set FST = @FST, CODE = @CODE, UOM = @UOM where ID = @ID");
                            qb.AddParam("FST", MdmInternalDeviceDataStatus.Imported);
                            qb.AddParam("CODE", code);
                            qb.AddParam("UOM", nData % 2 == 0 ? "m" : null);
                            qb.AddParam("ID", midedp.ID);
                            nAffectedItems = qb.Execute();
                            Assert.Equal(1, nAffectedItems);

                            nData++;
                        }
                        var dataset = M_IDEDPDB.Search(null, null, null, uow);

                        ////// Prepare for Export
                        await service.PrepareExportAsync(2 * nMeters * nSamples, 1, cancellationToken).ConfigureAwait(false);

                        // Check the status of items in M_IDEDP
                        midedps = M_IDEDPDB.Search(null, null, null, uow);
                        var nExportStatus = midedps.Where(x => x.FST == MdmInternalDeviceDataStatus.Exported).Count();
                        Assert.Equal(2 * nMeters * nSamples, nExportStatus);
                        var nOtherStatus = midedps.Where(x => x.FST != MdmInternalDeviceDataStatus.Exported).Count();
                        Assert.Equal(0, nOtherStatus);

                        // Check the items in M_IDEDT
                        var nToExport = dataset.Where(
                            x => x.IDN == sinfoEnabled.IDN && (x.CODE == MdmDeviceDataCode.InstallationStatus || x.CODE == MdmDeviceDataCode.ReachabilityStatus)).Count();

                        var now = DateTime.Now;
                        var dests = new List<MdmDeviceDataDestinationType>() {
                            MdmDeviceDataDestinationType.MDMM,
                            MdmDeviceDataDestinationType.MDMW
                        };
                        foreach (var dest in dests)
                        {
                            qb.Append($"select * from M_IDEDT where 1=1");
                            qb.AddFilterContainsClause(new TrnStringArrayFilter(dest.GetDbValue()), "TDEST");
                            var midedts = qb.Search<M_IDEDT>();
                            Assert.Equal(nToExport, midedts.Count);

                            foreach (var midedt in midedts)
                            {
                                var testData = dataset.Where(x => x.IDN == midedt.IDN && x.KSE == midedt.KSE && x.VAL == midedt.VAL).FirstOrDefault();
                                Assert.NotNull(testData);

                                Assert.Equal(dest, midedt.TDEST);
                                Assert.True(midedt.DTS >= now.AddMinutes(-1));
                                Assert.True(midedt.UCD >= now.AddMinutes(-1));
                                Assert.Null(midedt.PTAG);
                                CheckEqual(testData, midedt);
                            }
                        }

                        // Check the content of M_IDEDPH
                        qb.Append($"select * from M_IDEDPH");
                        var midedphs = qb.Search<M_IDEDPH>();
                        Assert.Equal(2 * nMeters * nSamples, midedphs.Count);

                        foreach (var midedp in dataset)
                        {
                            var midedph = midedphs.Where(x => x.ID == midedp.ID).FirstOrDefault();
                            Assert.NotNull(midedph);
                            Assert.Equal(MdmInternalDeviceDataStatus.Imported, midedph.FSTO);
                            Assert.Equal(MdmInternalDeviceDataStatus.Exported, midedph.FSTN);
                            Assert.True(midedph.DTP >= now.AddMinutes(-1));
                            CheckEqual(midedp, midedph);
                        }
                    }
                    catch (Exception ex)
                    {
                        Assert.True(false, ex.Message);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                })
                .ConfigureAwait(false);
            }
        }

        [Theory]
        [InlineData("AlarmNotConfigured")]
        [InlineData("AlarmConfiguredNotEnabled")]
        [InlineData("AlarmConfiguredEnabled")]
        public async void WFProcessForAlarmGenerationAsync(string testCase)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uow, "M_EDED", "M_IDEDP", "M_EDEDR", "M_IDEDPH", "M_IDEDC", "M_IDED", "M_IDEDA");

                        var alarmSettingsService = new AlarmSettingsV1Service() { UnitOfWork = uow };
                        var qb = uow.CreateQueryBuilder();

                        var repoBuff = new DeviceRawDataV1DbRepository() { UnitOfWork = uow };
                        var repo = new DeviceDataV1DbRepository() { UnitOfWork = uow };
                        var wacTerranovaReadings = new TerranovaReadingsV1WebApiClient();
                        var repoTerranovaReadings = new TerranovaReadingsV1Repository(wacTerranovaReadings);
                        var wacTerranovaWorkForce = new TerranovaWorkForceV1WebApiClient();
                        var repoTerranovaWorkForce = new TerranovaWorkForceV1Repository(wacTerranovaWorkForce);

                        var service = new DeviceDataV1Service(repo, repoBuff, repoTerranovaReadings, repoTerranovaWorkForce) { UnitOfWork = uow };

                        var sinfo = SampleORM.BuildSampleSINFO();
                        SINFODB.Create(sinfo, uow);
                        uow.Context.User.CompanyIdItems.Add(new SINFOKEY() { IDN = sinfo.IDN }.GetId(uow.Encryptor));

                        var serviceEE = MdmServiceKind.Electric;
                        string sampleCODUTE = "0123456789101111";
                        string sampleCODMSE = "59030001";
                        Tuple<MMU, UTE, MSE> sampleDataSet = SampleORM.CreateSampleUTEMMUMSE(serviceEE, uow, codmse: sampleCODMSE, codute: sampleCODUTE);
                        var mse = sampleDataSet.Item3;
                        var now = DateTime.Now;

                        _ = CreateWFImportDataset6(now, sinfo.IDN, mse.KSE, MdmDeviceDataStorageKind.History, uow);

                        DeviceAlarmSettingsHelperV1 companiesDeviceAlarmSettingsV1 = GetCompaniesDeviceAlarmSettings(uow, uow.Context.Encryptor);

                        if (testCase == "AlarmNotConfigured")
                        {
                            // do not configure
                        }
                        else if (testCase == "AlarmConfiguredNotEnabled")
                        {
                            var settingsDto = new DeviceAlarmElectricSettingsV1()
                            {
                                Clock = new ClockAlarmElectricSettingsV1()
                                {
                                    Misalignment = new ClockMisalignmentAlarmSettingsV1()
                                    {
                                        IsEnabled = false,
                                        SecThreshold = 100,
                                        Severity = MdmAlarmSeverity.Low
                                    }
                                }
                            };
                            alarmSettingsService.UpdateDeviceAlarmElectricSettings(sinfo.GetId(uow.Encryptor), settingsDto);
                        }
                        else if (testCase == "AlarmConfiguredEnabled")
                        {
                            var settingsDto = new DeviceAlarmElectricSettingsV1()
                            {
                                Clock = new ClockAlarmElectricSettingsV1()
                                {
                                    Misalignment = new ClockMisalignmentAlarmSettingsV1()
                                    {
                                        IsEnabled = true,
                                        SecThreshold = 100,
                                        Severity = MdmAlarmSeverity.High
                                    }
                                }
                            };
                            alarmSettingsService.UpdateDeviceAlarmElectricSettings(sinfo.GetId(uow.Encryptor), settingsDto);
                        }
                        else Assert.True(false, "Unexpected Test Case name");

                        companiesDeviceAlarmSettingsV1.LoadIfNecessary(alarmSettingsService);

                        await service.ProcessForAlarmGenerationAsync(10, 1, companiesDeviceAlarmSettingsV1, CancellationToken.None).ConfigureAwait(false);

                        if (testCase == "AlarmNotConfigured" || testCase == "AlarmConfiguredNotEnabled")
                        {
                            qb.AppendSelectQuery<M_IDEDP>();
                            var idedps = qb.Search<M_IDEDP>();
                            Assert.Single(idedps);
                            Assert.Equal(MdmInternalDeviceDataStatus.Imported, idedps.First().FST);

                            qb.AppendSelectQuery<M_IDEDPH>();
                            var idedphs = qb.Search<M_IDEDPH>();
                            Assert.Equal(2, idedphs.Count);
                            Assert.Equal(2, idedphs.Where(item => item.FSTO == MdmInternalDeviceDataStatus.Exported && item.FSTN == MdmInternalDeviceDataStatus.FinalStatus).Count());

                            qb.AppendSelectQuery<M_IDEDA>();
                            var idedas = qb.Search<M_IDEDA>();
                            Assert.Empty(idedas);
                        }
                        else if (testCase == "AlarmConfiguredEnabled")
                        {
                            qb.AppendSelectQuery<M_IDEDP>();
                            var idedps = qb.Search<M_IDEDP>();
                            Assert.Single(idedps);
                            Assert.Equal(MdmInternalDeviceDataStatus.Imported, idedps.First().FST);

                            qb.AppendSelectQuery<M_IDEDPH>();
                            var idedphs = qb.Search<M_IDEDPH>();
                            Assert.Equal(2, idedphs.Count);
                            Assert.Equal(2, idedphs.Where(item => item.FSTO == MdmInternalDeviceDataStatus.Exported && item.FSTN == MdmInternalDeviceDataStatus.ProcessedForAlarmsGeneration).Count());

                            qb.AppendSelectQuery<M_IDEDA>();
                            var idedas = qb.Search<M_IDEDA>();
                            Assert.Equal(2, idedas.Count);
                        }
                        else Assert.True(false, "Unexpected Test Case name");

                    }
                    catch (Exception ex)
                    {
                        Assert.True(false, ex.Message);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                })
                .ConfigureAwait(false);
            }
        }

        /// <summary>
        /// Cleanup the processing history data based on the strategy (History/Changes)
        /// </summary>
        /// <param name="cancellationToken"></param>
        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async void WFCleanupDataAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uow, "M_EDED", "M_IDEDP", "M_EDEDR", "M_IDEDPH", "M_IDEDC", "M_IDED");

                        var repoBuff = new DeviceRawDataV1DbRepository() { UnitOfWork = uow };
                        var repo = new DeviceDataV1DbRepository() { UnitOfWork = uow };
                        var wacTerranovaReadings = new TerranovaReadingsV1WebApiClient();
                        var repoTerranovaReadings = new TerranovaReadingsV1Repository(wacTerranovaReadings);
                        var wacTerranovaWorkForce = new TerranovaWorkForceV1WebApiClient();
                        var repoTerranovaWorkForce = new TerranovaWorkForceV1Repository(wacTerranovaWorkForce);

                        var service = new DeviceDataV1Service(repo, repoBuff, repoTerranovaReadings, repoTerranovaWorkForce) { UnitOfWork = uow };

                        var sinfo = SampleORM.BuildSampleSINFO();
                        SINFODB.Create(sinfo, uow);
                        uow.Context.User.CompanyIdItems.Add(new SINFOKEY() { IDN = sinfo.IDN }.GetId(uow.Encryptor));

                        var serviceEE = MdmServiceKind.Electric;
                        string sampleCODUTE = "0123456789101111";
                        string sampleCODMSE = "59030001";
                        Tuple<MMU, UTE, MSE> sampleDataSet = SampleORM.CreateSampleUTEMMUMSE(serviceEE, uow, codmse: sampleCODMSE, codute: sampleCODUTE);
                        var mse = sampleDataSet.Item3;
                        var now = DateTime.Now;

                        _ = CreateWFImportDataset3(now, sinfo.IDN, mse.KSE, MdmDeviceDataStorageKind.History, uow);
                        _ = CreateWFImportDataset3(now, sinfo.IDN, mse.KSE, MdmDeviceDataStorageKind.Changes, uow);

                        ////////// RUN THE WORKFLOW REPORTING STEP
                        await service.ImportForReportingAsync(10, 1, cancellationToken).ConfigureAwait(false);

                        _ = CreateWFImportDataset4(now.AddDays(-12), sinfo.IDN, mse.KSE, MdmDeviceDataStorageKind.History, uow);
                        _ = CreateWFImportDataset4(now.AddDays(-12), sinfo.IDN, mse.KSE, MdmDeviceDataStorageKind.Changes, uow);

                        ////////// RUN THE WORKFLOW REPORTING STEP
                        await service.ImportForReportingAsync(10, 1, cancellationToken).ConfigureAwait(false);

                        // Check M_IDEDPH
                        List<M_IDEDPH> midedphs = SearchIDEDPH(sinfo.IDN, mse.KSE, null, 100, uow);
                        Assert.Equal(12, midedphs.Count);

                        ////////// RUN THE WORKFLOW CLEANUP STEP
                        await service.CleanProcessedDataAsync(100, 1, 10, 10, cancellationToken);

                        // Check M_IDEDPH
                        midedphs = SearchIDEDPH(sinfo.IDN, mse.KSE, null, 100, uow);
                        Assert.Equal(4, midedphs.Count);
                        Assert.Single(midedphs.Where(item => item.VAL == "001" && item.TSTORE == MdmDeviceDataStorageKind.History));
                        Assert.Single(midedphs.Where(item => item.VAL == "001b" && item.TSTORE == MdmDeviceDataStorageKind.History));
                        Assert.Single(midedphs.Where(item => item.VAL == "002" && item.TSTORE == MdmDeviceDataStorageKind.History));
                        Assert.Single(midedphs.Where(item => item.VAL == "003b" && item.TSTORE == MdmDeviceDataStorageKind.History));
                        Assert.Empty(midedphs.Where(item => item.TSTORE == MdmDeviceDataStorageKind.Changes));

                        var nProcItemsFinal = M_IDEDPDB.Search(null, null, null, uow).Where(item => item.FST == MdmInternalDeviceDataStatus.FinalStatus).Count();
                        Assert.Equal(0, nProcItemsFinal);
                    }
                    catch (Exception ex)
                    {
                        Assert.True(false, ex.Message);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                })
                .ConfigureAwait(false);
            }
        }

        /// <summary>
        /// Cleanup the processing history data of the History strategy with all data older than threshold
        /// </summary>
        /// <param name="cancellationToken"></param>
        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async void WFCleanupOldHistoryDataAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uow, "M_EDED", "M_IDEDP", "M_EDEDR", "M_IDEDPH", "M_IDEDC", "M_IDED");

                        var repoBuff = new DeviceRawDataV1DbRepository() { UnitOfWork = uow };
                        var repo = new DeviceDataV1DbRepository() { UnitOfWork = uow };
                        var wacTerranovaReadings = new TerranovaReadingsV1WebApiClient();
                        var repoTerranovaReadings = new TerranovaReadingsV1Repository(wacTerranovaReadings);
                        var wacTerranovaWorkForce = new TerranovaWorkForceV1WebApiClient();
                        var repoTerranovaWorkForce = new TerranovaWorkForceV1Repository(wacTerranovaWorkForce);

                        var service = new DeviceDataV1Service(repo, repoBuff, repoTerranovaReadings, repoTerranovaWorkForce) { UnitOfWork = uow };

                        var sinfo = SampleORM.BuildSampleSINFO();
                        SINFODB.Create(sinfo, uow);
                        uow.Context.User.CompanyIdItems.Add(new SINFOKEY() { IDN = sinfo.IDN }.GetId(uow.Encryptor));

                        var serviceEE = MdmServiceKind.Electric;
                        string sampleCODUTE = "0123456789101111";
                        string sampleCODMSE = "59030001";
                        Tuple<MMU, UTE, MSE> sampleDataSet = SampleORM.CreateSampleUTEMMUMSE(serviceEE, uow, codmse: sampleCODMSE, codute: sampleCODUTE);
                        var mse = sampleDataSet.Item3;
                        var now = DateTime.Now;

                        _ = CreateWFImportDataset5(now, sinfo.IDN, mse.KSE, MdmDeviceDataStorageKind.History, uow);
                        await service.ImportForReportingAsync(10, 1, cancellationToken).ConfigureAwait(false);

                        List<M_IDEDPH> midedphs = SearchIDEDPH(sinfo.IDN, mse.KSE, null, 100, uow);
                        Assert.Equal(2, midedphs.Count);

                        await service.CleanProcessedDataAsync(100, 1, 10, 10, cancellationToken);

                        midedphs = SearchIDEDPH(sinfo.IDN, mse.KSE, null, 100, uow);
                        Assert.Single(midedphs);
                        Assert.Single(midedphs.Where(item => item.VAL == "001" && item.TSTORE == MdmDeviceDataStorageKind.History));
                    }
                    catch (Exception ex)
                    {
                        Assert.True(false, ex.Message);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                })
                .ConfigureAwait(false);
            }
        }

        /// <summary>
        /// Cleanup the processing history data of the Changes strategy with all data older than threshold
        /// </summary>
        /// <param name="cancellationToken"></param>
        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async void WFCleanupOldChangesDataAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uow, "M_EDED", "M_IDEDP", "M_EDEDR", "M_IDEDPH", "M_IDEDC", "M_IDED");

                        var repoBuff = new DeviceRawDataV1DbRepository() { UnitOfWork = uow };
                        var repo = new DeviceDataV1DbRepository() { UnitOfWork = uow };
                        var wacTerranovaReadings = new TerranovaReadingsV1WebApiClient();
                        var repoTerranovaReadings = new TerranovaReadingsV1Repository(wacTerranovaReadings);
                        var wacTerranovaWorkForce = new TerranovaWorkForceV1WebApiClient();
                        var repoTerranovaWorkForce = new TerranovaWorkForceV1Repository(wacTerranovaWorkForce);

                        var service = new DeviceDataV1Service(repo, repoBuff, repoTerranovaReadings, repoTerranovaWorkForce) { UnitOfWork = uow };

                        var sinfo = SampleORM.BuildSampleSINFO();
                        SINFODB.Create(sinfo, uow);
                        uow.Context.User.CompanyIdItems.Add(new SINFOKEY() { IDN = sinfo.IDN }.GetId(uow.Encryptor));

                        var serviceEE = MdmServiceKind.Electric;
                        string sampleCODUTE = "0123456789101111";
                        string sampleCODMSE = "59030001";
                        Tuple<MMU, UTE, MSE> sampleDataSet = SampleORM.CreateSampleUTEMMUMSE(serviceEE, uow, codmse: sampleCODMSE, codute: sampleCODUTE);
                        var mse = sampleDataSet.Item3;
                        var now = DateTime.Now;

                        _ = CreateWFImportDataset5(now, sinfo.IDN, mse.KSE, MdmDeviceDataStorageKind.Changes, uow);
                        await service.ImportForReportingAsync(10, 1, cancellationToken).ConfigureAwait(false);

                        List<M_IDEDPH> midedphs = SearchIDEDPH(sinfo.IDN, mse.KSE, null, 100, uow);
                        Assert.Equal(2, midedphs.Count);

                        await service.CleanProcessedDataAsync(100, 1, 10, 10, cancellationToken);

                        midedphs = SearchIDEDPH(sinfo.IDN, mse.KSE, null, 100, uow);
                        Assert.Single(midedphs);
                        Assert.Single(midedphs.Where(item => item.VAL == "001" && item.TSTORE == MdmDeviceDataStorageKind.Changes));
                    }
                    catch (Exception ex)
                    {
                        Assert.True(false, ex.Message);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                })
                .ConfigureAwait(false);
            }
        }

        /// <summary>
        /// All workflow steps.
        /// </summary>
        /// <param name="cancellationToken"></param>
        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async void WFDeviceDataAsync(CancellationToken cancellationToken)
        {
            Func<DateTime, DateTime, bool> sameToMinute = (d1, d2) => d1.Hour == d2.Hour && d1.Minute == d2.Minute && d1.Year == d2.Year && d1.Month == d2.Month && d1.Day == d2.Day;
            Func<DateTime, DateTime, bool> sameToSecond = (d1, d2) => sameToMinute(d1, d2) && d1.Second == d2.Second;

            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uow, "M_EDED", "M_IDEDP", "M_EDEDR", "M_IDEDPH", "M_IDEDC", "M_IDED", "M_IDEDT", "M_IDEDTH");

                        var repoBuff = new DeviceRawDataV1DbRepository() { UnitOfWork = uow };
                        var repo = new DeviceDataV1DbRepository() { UnitOfWork = uow };
                        var wacTerranovaReadings = new TerranovaReadingsV1WebApiClient();
                        var repoTerranovaReadings = new TerranovaReadingsV1Repository(wacTerranovaReadings);
                        var wacTerranovaWorkForce = new TerranovaWorkForceV1WebApiClient();
                        var repoTerranovaWorkForce = new TerranovaWorkForceV1Repository(wacTerranovaWorkForce);

                        var service = new DeviceDataV1Service(repo, repoBuff, repoTerranovaReadings, repoTerranovaWorkForce) { UnitOfWork = uow };

                        var sinfo = SampleORM.BuildSampleSINFO();
                        SINFODB.Create(sinfo, uow);
                        uow.Context.User.CompanyIdItems.Add(new SINFOKEY() { IDN = sinfo.IDN }.GetId(uow.Encryptor));

                        var nDevices = 100;
                        var nDataRecordsPerMMU = 3;
                        var nDataKindsPerMMU = 1;
                        var receivingDate = DateTime.Now.AddMinutes(-1);
                        var baseAcquisitionDate = receivingDate.AddMinutes(-10);
                        var mmuList = new List<MMU>();
                        // create devices
                        for (int deviceIdx = 0; deviceIdx < nDevices; deviceIdx++)
                        {
                            var serviceEE = MdmServiceKind.Electric;
                            string sampleCODUTE1 = $"012345678940{deviceIdx.ToString().PadLeft(4, '0')}";
                            string sampleCODMSE1 = $"5904{deviceIdx.ToString().PadLeft(4, '0')}";
                            Tuple<MMU, UTE, MSE> sampleData = SampleORM.CreateSampleUTEMMUMSE(serviceEE, uow, codmse: sampleCODMSE1, codute: sampleCODUTE1);
                            mmuList.Add(sampleData.Item1);
                        }

                        // execute the workflow n times
                        var nImports = 5;
                        var lastAcquisitionDate = DateTime.Now;
                        var dataTimeGapMinutes = 1;
                        for (int currImport = nImports; currImport > 0; currImport--)
                        {
                            lastAcquisitionDate = baseAcquisitionDate.AddDays(-currImport);
                            // create data for each device
                            foreach (var mmu in mmuList)
                            {
                                List<List<DeviceRawDataV1>> deviceRawDataSets = new List<List<DeviceRawDataV1>>();
                                var deviceDataList = SampleStorage.SampleDto.BuildSampleDeviceRawDataList(mmu, nDataRecordsPerMMU, nDataKindsPerMMU, lastAcquisitionDate, dataTimeGapMinutes);
                                deviceRawDataSets.Add(deviceDataList);

                                int nDataRecord = 0;
                                foreach (var rawData in deviceDataList)
                                {
                                    service.Create(rawData, MdmExternalSoftware.TerranovaHes, receivingDate, MdmDataSourceKind.Read);
                                    nDataRecord++;
                                }
                            }

                            // execute the WF steps
                            DeviceAlarmSettingsHelperV1 companiesDeviceAlarmSettingsV1 = GetCompaniesDeviceAlarmSettings(uow, uow.Context.Encryptor);
                            var alarmSettingsService = new AlarmSettingsV1Service() { UnitOfWork = uow };
                            companiesDeviceAlarmSettingsV1.LoadIfNecessary(alarmSettingsService);

                            await service.ImportNewItemsAsync(nDataRecordsPerMMU * nDevices, 1, cancellationToken).ConfigureAwait(false);
                            await service.ImportForReportingAsync(nDataRecordsPerMMU * nDevices, 1, cancellationToken).ConfigureAwait(false);
                            await service.PrepareExportAsync(nDataRecordsPerMMU * nDevices, 1, cancellationToken).ConfigureAwait(false);
                            await service.ProcessForAlarmGenerationAsync(nDataRecordsPerMMU * nDevices, 1, companiesDeviceAlarmSettingsV1, cancellationToken).ConfigureAwait(false);

                            // check that no record is PTAGGED in M_EDED and M_IDEDP
                            List<M_IDEDP> midedps = M_IDEDPDB.Search(null, null, null, uow);
                            Assert.Empty(midedps.Where(item => item.PTAG != null));
                            List<M_EDED> mededs = SearchEDED(uow);
                            Assert.Empty(mededs.Where(item => item.PTAG != null));
                        }

                        var nTransitions = 3;
                        var deviceDataRecords = nDevices * nDataRecordsPerMMU;
                        var midedphs = SearchIDEDPH(sinfo.IDN, null, null, 10 * deviceDataRecords * nImports, uow);
                        var nHistoryRecords = deviceDataRecords * nImports * nTransitions;
                        Assert.Equal(nHistoryRecords, midedphs.Count);

                        await service.CleanProcessedDataAsync(10 * nHistoryRecords, 1, 1, 10, cancellationToken).ConfigureAwait(false);

                        midedphs = SearchIDEDPH(sinfo.IDN, null, null, 10 * nHistoryRecords, uow);
                        Assert.Equal(deviceDataRecords, midedphs.Count);

                        var midedcs = M_IDEDCDB.SearchforExtended(MdmServiceKind.Electric, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, deviceDataRecords, uow);
                        Assert.Equal(deviceDataRecords, midedcs.Count);
                        var minExpectedDate = lastAcquisitionDate.AddMinutes(-dataTimeGapMinutes * nDataRecordsPerMMU);
                        minExpectedDate = new DateTime(minExpectedDate.Year, minExpectedDate.Month, minExpectedDate.Day, minExpectedDate.Hour, minExpectedDate.Minute, minExpectedDate.Second);
                        foreach (var dbData in midedcs)
                        {
                            Assert.True(minExpectedDate <= dbData.DTA);
                        }

                        var mideds = M_IDEDDB.SearchForExtended(MdmServiceKind.Electric, null, null, null, null, null, null, null, null, null, null, null, null, null, null, deviceDataRecords, uow);
                        Assert.Equal(deviceDataRecords, mideds.Count);

                        var nProcItemsFinal = M_IDEDPDB.Search(null, null, null, uow).Where(item => item.FST == MdmInternalDeviceDataStatus.FinalStatus).Count();
                        Assert.Equal(0, nProcItemsFinal);
                    }
                    catch (Exception ex)
                    {
                        Assert.True(false, ex.Message);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                })
                .ConfigureAwait(false);
            }
        }

        private void CheckEqual(M_IDEDP testData, M_IDEDT midedt)
        {
            Assert.Equal(testData.IDN, midedt.IDN);
            Assert.Equal(testData.KSE, midedt.KSE);
            Assert.Equal(testData.CODE, midedt.CODE);
            Assert.Equal(testData.DTA, midedt.DTA);
            Assert.Equal(testData.DTE, midedt.DTE);
            Assert.Equal(testData.DTC, midedt.DTC);
            Assert.Equal(testData.RSRC, midedt.RSRC);
            Assert.Equal(testData.TSRC, midedt.TSRC);
            Assert.Equal(testData.CAT, midedt.CAT);
            Assert.Equal(testData.VAL, midedt.VAL);
            Assert.Equal(testData.UOM, midedt.UOM);
        }

        private void CheckEqual(M_IDEDP midedp, M_IDEDPH midedph)
        {
            Assert.Equal(midedp.ID, midedph.ID);
            Assert.Equal(midedp.IDN, midedph.IDN);
            Assert.Equal(midedp.KSE, midedph.KSE);
            Assert.Equal(midedp.CODE, midedph.CODE);
            Assert.Equal(midedp.DTA, midedph.DTA);
            Assert.Equal(midedp.DTE, midedph.DTE);
            Assert.Equal(midedp.TSTORE, midedph.TSTORE);
            Assert.Equal(midedp.DTC, midedph.DTC);
            Assert.Equal(midedp.RSRC, midedph.RSRC);
            Assert.Equal(midedp.TSRC, midedph.TSRC);
            Assert.Equal(midedp.CAT, midedph.CAT);
            Assert.Equal(midedp.VAL, midedph.VAL);
            Assert.Equal(midedp.UOM, midedph.UOM);
        }

        private Dictionary<string, M_IDEDP> CreateWFImportDataset(DateTime inBaseDate, string idn, int nMeters, int nSamples, TimeSpan timeGap, MdmDeviceDataStorageKind storageKind, MDM.BL.UnitsOfWork.V1.MdmV1UnitOfWork uow)
        {
            var res = new Dictionary<string, M_IDEDP>();
            var serviceEE = MdmServiceKind.Electric;

            for (int meterIdx = 0; meterIdx < nMeters; meterIdx++)
            {
                var meterIdxPadded = meterIdx.ToString().PadLeft(4, '0');
                string codUte = $"000000000000{meterIdxPadded}";
                string codMse = $"0000{meterIdxPadded}";
                Tuple<MMU, UTE, MSE> testData = SampleORM.CreateSampleUTEMMUMSE(serviceEE, uow, codmse: codMse, codute: codUte);
                var mse = testData.Item3;

                var deviceData = CreateWFImportData(idn, mse.KSE, inBaseDate, nSamples, meterIdxPadded, storageKind, timeGap, uow);

                deviceData.ToList().ForEach(item => res.Add(item.Key, item.Value));
            }

            return res;
        }

        private Dictionary<string, M_IDEDP> CreateWFImportDataset(DateTime inBaseDate, Dictionary<string, M_IDEDP> referenceData, int nSamples, TimeSpan timeGap, MdmDeviceDataStorageKind storageKind, MDM.BL.UnitsOfWork.V1.MdmV1UnitOfWork uow, bool setNewValue = false)
        {
            var res = new Dictionary<string, M_IDEDP>();

            string lastIdn = null;
            string lastKse = null;
            string lastCode = null;
            string value;
            foreach (var data in referenceData)
            {
                if ((lastIdn == null && lastKse == null && lastCode == null) ||
                    (lastIdn != data.Value.IDN || lastKse != data.Value.KSE || lastCode != data.Value.CODE))
                {
                    if (setNewValue) value = $"{data.Value.VAL.Substring(0, 4)}-NEW";
                    else value = data.Value.VAL.Substring(0, 4);

                    var deviceData = CreateWFImportData(data.Value.IDN, data.Value.KSE, inBaseDate, nSamples, value, storageKind, timeGap, uow);

                    deviceData.ToList().ForEach(item => res.Add(item.Key, item.Value));

                    lastIdn = data.Value.IDN;
                    lastKse = data.Value.KSE;
                    lastCode = data.Value.CODE;
                }
            }

            return res;
        }

        private Dictionary<string, M_IDEDP> CreateWFImportData(string idn, string kse, DateTime inBaseDate, int nSamples, string meterIdxPadded, MdmDeviceDataStorageKind storageKind, TimeSpan timeGap, MDM.BL.UnitsOfWork.V1.MdmV1UnitOfWork uow)
        {
            DateTime sampleDate = inBaseDate;
            var insertList = new List<M_IDEDP>();
            for (int sampleIdx = 0; sampleIdx < nSamples; sampleIdx++)
            {
                M_IDEDP idedp = SampleORM.BuildSampleM_IDEDP(sampleDate,
                    idn, kse: kse, code: DataCodePdm,
                    value: $"{meterIdxPadded}{sampleIdx.ToString().PadLeft(4, '0')}",
                    status: MdmInternalDeviceDataStatus.New,
                    kind: storageKind);
                insertList.Add(idedp);

                sampleDate = sampleDate.Add(-timeGap);
            }
            var deviceData = InsertOrdered(insertList, uow);

            return deviceData;
        }

        private Dictionary<string, M_IDEDP> CreateWFImportDataset1(DateTime inBaseDate, string idn, string kse, MdmDeviceDataStorageKind storageKind, MDM.BL.UnitsOfWork.V1.MdmV1UnitOfWork uow)
        {
            var baseDate = inBaseDate.AddMinutes(-5);
            var insertList = new List<M_IDEDP>();

            //////// Records with Same IDN/KSE/CODE/DTA and already imported
            M_IDEDP idedp0 = SampleORM.BuildSampleM_IDEDP(baseDate,
                idn, kse: kse, code: DataCodeAutoconn,
                value: "000",
                status: MdmInternalDeviceDataStatus.Imported,
                kind: storageKind);
            insertList.Add(idedp0);

            M_IDEDP idedp1 = SampleORM.BuildSampleM_IDEDP(baseDate,
                idn, kse: kse, code: DataCodeAutoconn,
                value: "001",
                status: MdmInternalDeviceDataStatus.New,
                kind: storageKind);
            insertList.Add(idedp1);

            M_IDEDP idedp1b = SampleORM.BuildSampleM_IDEDP(baseDate,
                idn, kse: kse, code: DataCodeAutoconn,
                value: "001b",
                status: MdmInternalDeviceDataStatus.New,
                kind: storageKind);
            insertList.Add(idedp1b);

            //////// Records with Different DTA
            M_IDEDP idedp2 = SampleORM.BuildSampleM_IDEDP(baseDate,
                idn, kse: kse, code: DataCodePdm,
                value: "002",
                status: MdmInternalDeviceDataStatus.New,
                kind: storageKind);
            insertList.Add(idedp2);

            M_IDEDP idedp3 = SampleORM.BuildSampleM_IDEDP(baseDate.AddMinutes(-5),
                idn, kse: kse, code: DataCodePdm,
                value: "003",
                status: MdmInternalDeviceDataStatus.New,
                kind: storageKind);
            insertList.Add(idedp3);

            //////// Records Existing in history
            var dta = baseDate.AddMinutes(-1);
            M_IDEDP idedp4 = SampleORM.BuildSampleM_IDEDP(dta,
                idn, kse: kse, code: DataCodePdm,
                value: "004",
                status: MdmInternalDeviceDataStatus.New,
                kind: storageKind);
            insertList.Add(idedp4);

            var res = InsertOrdered(insertList, uow);

            M_IDEDPH idedph4 = SampleORM.BuildSampleM_IDEDPH(res["004"].ID, dta,
                idn, kse: kse, code: DataCodePdm,
                value: "004b",
                kind: storageKind);
            idedph4.FSTN = MdmInternalDeviceDataStatus.Imported;
            idedph4.DTP = baseDate.AddMinutes(-1);
            _ = SampleORM.Create(idedph4, uow);

            return res;
        }

        private Dictionary<string, M_IDEDP> CreateWFImportDataset2(DateTime inBaseDate, string idn, string kse, MdmDeviceDataStorageKind storageKind, MDM.BL.UnitsOfWork.V1.MdmV1UnitOfWork uow)
        {
            var baseDate = inBaseDate.AddMinutes(-5);
            var insertList = new List<M_IDEDP>();

            //////// Record already imported
            M_IDEDP idedp0 = SampleORM.BuildSampleM_IDEDP(baseDate.AddMinutes(-10),
                idn, kse: kse, code: DataCodeAutoconn,
                value: "000",
                status: MdmInternalDeviceDataStatus.Imported,
                kind: storageKind);
            insertList.Add(idedp0);

            // Records with Same IDN/KSE/CODE/DTA
            M_IDEDP idedp1 = SampleORM.BuildSampleM_IDEDP(baseDate,
                idn, kse: kse, code: DataCodeAutoconn,
                value: "001",
                status: MdmInternalDeviceDataStatus.New,
                kind: storageKind);
            insertList.Add(idedp1);

            M_IDEDP idedp1b = SampleORM.BuildSampleM_IDEDP(baseDate,
                idn, kse: kse, code: DataCodeAutoconn,
                value: "001b",
                status: MdmInternalDeviceDataStatus.New,
                kind: storageKind);
            insertList.Add(idedp1b);

            // Records with Same IDN/KSE/CODE, different DTA
            M_IDEDP idedp1c = SampleORM.BuildSampleM_IDEDP(baseDate.AddMinutes(1),
                idn, kse: kse, code: DataCodeAutoconn,
                value: "001c",
                status: MdmInternalDeviceDataStatus.New,
                kind: storageKind);
            insertList.Add(idedp1c);

            // Records with Same IDN/KSE/CODE, different DTA
            M_IDEDP idedp1d = SampleORM.BuildSampleM_IDEDP(baseDate.AddMinutes(-1),
                idn, kse: kse, code: DataCodeAutoconn,
                value: "001d",
                status: MdmInternalDeviceDataStatus.New,
                kind: storageKind);
            insertList.Add(idedp1d);

            // Records with unique IDN/KSE/CODE/DTA
            M_IDEDP idedp2 = SampleORM.BuildSampleM_IDEDP(baseDate,
                idn, kse: kse, code: DataCodePdm,
                value: "002",
                status: MdmInternalDeviceDataStatus.New,
                kind: storageKind);
            insertList.Add(idedp2);

            // Records with Same IDN/KSE/CODE, different DTA
            M_IDEDP idedp3 = SampleORM.BuildSampleM_IDEDP(baseDate.AddMinutes(-5),
                idn, kse: kse, code: DataCodePdm,
                value: "003",
                status: MdmInternalDeviceDataStatus.New,
                kind: storageKind);
            insertList.Add(idedp3);

            //////// Records Existing in history
            var dta = baseDate.AddMinutes(-1);
            M_IDEDP idedp4 = SampleORM.BuildSampleM_IDEDP(dta,
                idn, kse: kse, code: DataCodePdm,
                value: "004",
                status: MdmInternalDeviceDataStatus.New,
                kind: storageKind);
            insertList.Add(idedp4);

            var res = InsertOrdered(insertList, uow);

            M_IDEDPH idedph4 = SampleORM.BuildSampleM_IDEDPH(res["004"].ID, dta,
                idn, kse: kse, code: DataCodePdm,
                value: "004b",
                kind: storageKind);
            idedph4.FSTN = MdmInternalDeviceDataStatus.Imported;
            idedph4.DTP = baseDate.AddMinutes(-1);
            _ = SampleORM.Create(idedph4, uow);

            return res;
        }

        private Dictionary<string, M_IDEDP> CreateWFImportDataset3(DateTime inBaseDate, string idn, string kse, MdmDeviceDataStorageKind storageKind, MDM.BL.UnitsOfWork.V1.MdmV1UnitOfWork uow)
        {
            var baseDate = inBaseDate.AddMinutes(-5);
            var insertList = new List<M_IDEDP>();

            M_IDEDP idedp1 = SampleORM.BuildSampleM_IDEDP(baseDate.AddDays(-61),
                idn, kse: kse, code: DataCodeAutoconn,
                value: "001b",
                status: MdmInternalDeviceDataStatus.New,
                kind: storageKind);
            insertList.Add(idedp1);

            M_IDEDP idedp2 = SampleORM.BuildSampleM_IDEDP(baseDate.AddDays(-30),
                idn, kse: kse, code: DataCodePdm,
                value: "002",
                status: MdmInternalDeviceDataStatus.New,
                kind: storageKind);
            insertList.Add(idedp2);

            var res = InsertOrdered(insertList, uow);

            return res;
        }

        private Dictionary<string, M_IDEDP> CreateWFImportDataset4(DateTime inBaseDate, string idn, string kse, MdmDeviceDataStorageKind storageKind, MDM.BL.UnitsOfWork.V1.MdmV1UnitOfWork uow)
        {
            var baseDate = inBaseDate.AddMinutes(-5);
            var insertList = new List<M_IDEDP>();

            M_IDEDP idedp1 = SampleORM.BuildSampleM_IDEDP(baseDate,
                idn, kse: kse, code: DataCodeAutoconn,
                value: "001",
                status: MdmInternalDeviceDataStatus.New,
                kind: storageKind);
            insertList.Add(idedp1);

            M_IDEDP idedp1b = SampleORM.BuildSampleM_IDEDP(baseDate,
                idn, kse: kse, code: DataCodeAutoconn,
                value: "001b",
                status: MdmInternalDeviceDataStatus.New,
                kind: storageKind);
            insertList.Add(idedp1b);

            M_IDEDP idedp2b = SampleORM.BuildSampleM_IDEDP(baseDate.AddDays(-65),
                idn, kse: kse, code: DataCodePdm,
                value: "002b",
                status: MdmInternalDeviceDataStatus.New,
                kind: storageKind);
            insertList.Add(idedp2b);

            M_IDEDP idedp3b = SampleORM.BuildSampleM_IDEDP(baseDate.AddDays(-10),
                idn, kse: kse, code: DataCodePdm,
                value: "003b",
                status: MdmInternalDeviceDataStatus.New,
                kind: storageKind);
            insertList.Add(idedp3b);

            var res = InsertOrdered(insertList, uow);

            return res;
        }

        private Dictionary<string, M_IDEDP> CreateWFImportDataset5(DateTime inBaseDate, string idn, string kse, MdmDeviceDataStorageKind storageKind, MDM.BL.UnitsOfWork.V1.MdmV1UnitOfWork uow)
        {
            var baseDate = inBaseDate.AddMinutes(-5);
            var insertList = new List<M_IDEDP>();

            M_IDEDP idedp1 = SampleORM.BuildSampleM_IDEDP(baseDate.AddDays(-90),
                idn, kse: kse, code: DataCodeAutoconn,
                value: "001",
                status: MdmInternalDeviceDataStatus.New,
                kind: storageKind);
            insertList.Add(idedp1);

            M_IDEDP idedp2 = SampleORM.BuildSampleM_IDEDP(baseDate.AddDays(-100),
                idn, kse: kse, code: DataCodeAutoconn,
                value: "002",
                status: MdmInternalDeviceDataStatus.New,
                kind: storageKind);
            insertList.Add(idedp2);

            var res = InsertOrdered(insertList, uow);

            return res;
        }

        private Dictionary<string, M_IDEDP> CreateWFImportDataset6(DateTime inBaseDate, string idn, string kse, MdmDeviceDataStorageKind storageKind, MDM.BL.UnitsOfWork.V1.MdmV1UnitOfWork uow)
        {
            var baseDate = inBaseDate.AddMinutes(-5);
            var insertList = new List<M_IDEDP>();

            M_IDEDP idedp1 = SampleORM.BuildSampleM_IDEDP(baseDate.AddDays(-90),
                idn, kse: kse, code: MdmDeviceDataCode.ClockMisalignment,
                value: "001",
                status: MdmInternalDeviceDataStatus.Exported,
                kind: storageKind);
            insertList.Add(idedp1);

            M_IDEDP idedp2 = SampleORM.BuildSampleM_IDEDP(baseDate.AddDays(-100),
                idn, kse: kse, code: MdmDeviceDataCode.ClockMisalignment,
                value: "002",
                status: MdmInternalDeviceDataStatus.Exported,
                kind: storageKind);
            insertList.Add(idedp2);

            M_IDEDP idedp3 = SampleORM.BuildSampleM_IDEDP(baseDate.AddDays(-110),
                idn, kse: kse, code: MdmDeviceDataCode.ClockMisalignment,
                value: "003",
                status: MdmInternalDeviceDataStatus.Imported,
                kind: storageKind);
            insertList.Add(idedp3);

            var res = InsertOrdered(insertList, uow);

            return res;
        }

        private Dictionary<string, M_IDEDP> InsertOrdered(List<M_IDEDP> insertList, MDM.BL.UnitsOfWork.V1.MdmV1UnitOfWork uow)
        {
            var res = new Dictionary<string, M_IDEDP>();

            // Insert in M_IDEDP ordered by DTA in the same way M_EDED data is imported
            insertList.Sort(delegate (M_IDEDP item1, M_IDEDP item2)
            {
                return item1.DTA.CompareTo(item2.DTA);
            });
            foreach (M_IDEDP item in insertList)
            {
                M_IDEDP idedpdb = SampleORM.Create(item, uow);
                res.Add(item.VAL, idedpdb);
            }

            return res;
        }

        private void AssertEqual(M_IDEDP idedp, M_IDEDCEx midedc)
        {
            Assert.Equal(idedp.IDN, midedc.IDN);
            Assert.Equal(idedp.KSE, midedc.KSE);
            Assert.Equal(idedp.DTA, midedc.DTA);
            Assert.Equal(idedp.DTE, midedc.DTE);
            Assert.Equal(idedp.DTC, midedc.DTC);
            Assert.Equal(idedp.RSRC, midedc.RSRC);
            Assert.Equal(idedp.TSRC, midedc.TSRC);
            Assert.Equal(idedp.CAT, midedc.CAT);
            Assert.Equal(idedp.VAL, midedc.VAL);
            Assert.Equal(idedp.UOM, midedc.UOM);
        }

        private void AssertEqual(M_IDEDP midedp, M_IDEDEx mided)
        {
            Assert.Equal(midedp.IDN, mided.IDN);
            Assert.Equal(midedp.KSE, mided.KSE);
            Assert.Equal(midedp.CODE, mided.CODE);
            Assert.Equal(midedp.DTA, mided.DTA);
            Assert.Equal(midedp.DTA, mided.DTU);
            Assert.Equal(midedp.DTE, mided.DTE);
            Assert.Equal(midedp.DTC, mided.DTC);
            Assert.Equal(midedp.RSRC, mided.RSRC);
            Assert.Equal(midedp.TSRC, mided.TSRC);
            Assert.Equal(midedp.CAT, mided.CAT);
            Assert.Equal(midedp.VAL, mided.VAL);
            Assert.Equal(midedp.UOM, mided.UOM);
        }

        private void AssertEqual(M_IDEDP midedp, M_IDEDR midedr, bool skipDTACheck = false)
        {
            Assert.Equal(midedp.IDN, midedr.IDN);
            Assert.Equal(midedp.KSE, midedr.KSE);
            Assert.Equal(midedp.CODE, midedr.CODE);
            if (!skipDTACheck) Assert.Equal(midedp.DTA, midedr.DTA);
            Assert.Equal(midedp.DTE, midedr.DTE);
            Assert.Equal(midedp.DTC, midedr.DTC);
            Assert.Equal(midedp.RSRC, midedr.RSRC);
            Assert.Equal(midedp.TSRC, midedr.TSRC);
            Assert.Equal(midedp.CAT, midedr.CAT);
            Assert.Equal(midedp.VAL, midedr.VAL);
            Assert.Equal(midedp.UOM, midedr.UOM);
            Assert.True(DateTime.MinValue < midedr.DTIM);
        }

        private List<M_IDEDPH> SearchIDEDPH(string idn, string kse, string code, int maxItems, MdmV1UnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_IDEDPH>();
                qb.AddFilterClause(new TrnStringFilter(idn), "M_IDEDPH.IDN");
                qb.AddFilterClause(new TrnStringFilter(kse), "M_IDEDPH.KSE");
                qb.AddFilterClause(new TrnStringFilter(code), "M_IDEDPH.CODE");
                qb.ApplyTopClause(maxItems);

                List<M_IDEDPH> items = qb.Search<M_IDEDPH>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        private static List<M_EDED> SearchEDED(MdmV1UnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();
                qb.AppendSelectQuery<M_EDED>();

                List<M_EDED> items = qb.Search<M_EDED>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        private void CheckProcItemStatus(List<M_IDEDP> midedps, string value, MdmInternalDeviceDataStatus status)
        {
            var filtered = midedps.Where(item => item.VAL == value);
            Assert.Single(filtered);
            M_IDEDP midedp = filtered.FirstOrDefault();
            Assert.Equal(status, midedp.FST);
        }

        private M_IDEDPH CheckProcHistoryItemStatus(List<M_IDEDPH> midedphs, string value, MdmInternalDeviceDataStatus origStatus, MdmInternalDeviceDataStatus newStatus)
        {

            var filteredphs = midedphs.Where(item => item.VAL == value);
            Assert.Single(filteredphs);
            M_IDEDPH filteredh = filteredphs.FirstOrDefault();
            Assert.Equal(origStatus, filteredh.FSTO);
            Assert.Equal(newStatus, filteredh.FSTN);

            return filteredh;
        }

        private void CheckHistoryItemStatus(Dictionary<string, M_IDEDP> wfDataset, List<M_IDEDEx> mideds, string value, string idn, string kse)
        {
            var filteredMideds = mideds.Where(item => item.VAL == value);
            Assert.Single(filteredMideds);
            var filteredMided = filteredMideds.First();
            Assert.Equal(idn, filteredMided.IDN);
            Assert.Equal(kse, filteredMided.KSE);
            AssertEqual(wfDataset[value], filteredMided);
            Assert.True(filteredMided.UPD > filteredMided.DTE);
        }

        private M_IDEDEx CheckHistoryItem(List<M_IDEDEx> mideds, string value, string idn, string kse, string code, DateTime dta)
        {
            var filteredMideds = mideds.Where(item => item.VAL == value);
            Assert.Single(filteredMideds);
            var filteredMided = filteredMideds.First();
            Assert.Equal(idn, filteredMided.IDN);
            Assert.Equal(kse, filteredMided.KSE);
            Assert.Equal(code, filteredMided.CODE);
            Assert.Equal(dta, filteredMided.DTA);
            Assert.Equal(dta, filteredMided.DTU);

            return filteredMided;
        }

        private void CheckProcItem(List<M_IDEDEx> mideds, string idn, string kse, string value, M_IDEDP midedp)
        {
            var filteredMided = mideds.Where(item => item.VAL == value).FirstOrDefault();
            Assert.Equal(idn, filteredMided.IDN);
            Assert.Equal(kse, filteredMided.KSE);
            AssertEqual(midedp, filteredMided);
            Assert.True(filteredMided.UPD > filteredMided.DTE);
        }

        private void CheckCurrentItem(List<M_IDEDCEx> midedcs, string idn, string kse, string value, string code, M_IDEDP midedp)
        {
            var filteredMidedc = midedcs.Where(item => item.VAL == value).FirstOrDefault();
            Assert.Equal(idn, filteredMidedc?.IDN);
            Assert.Equal(kse, filteredMidedc?.KSE);
            Assert.Equal(code, filteredMidedc?.CODE);
            AssertEqual(midedp, filteredMidedc);
            Assert.True(filteredMidedc.UPD > filteredMidedc.DTA);
        }

        private DeviceAlarmSettingsHelperV1 GetCompaniesDeviceAlarmSettings(IMdmUnitOfWork uow, ITrnTextEncryptor encryptor)
        {
            var result = new DeviceAlarmSettingsHelperV1(
                            () => uow.Framework.SearchCompanies(false, new CompanyV1Filters(), new TrnSearchSettingsV1()),
                            (companyId, settingService) => settingService.LoadDeviceAlarmElectricSettings(companyId),
                            (companyId) => TrnModelKey.FromId<SINFOKEY>(companyId, encryptor).IDN);
            return result;
        }
    }
}
