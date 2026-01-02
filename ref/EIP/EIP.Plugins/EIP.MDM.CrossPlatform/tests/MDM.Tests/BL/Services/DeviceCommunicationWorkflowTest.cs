using DBEnum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseDevices;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class DeviceCommunicationWorkflowTest : MdmNonParallelTester
    {
        private readonly string NonRegisteredPrefix = "NONREG-";

        private static Func<DateTime, DateTime, bool> sameToMinute = 
            (d1, d2) => d1.Year == d2.Year && d1.Month == d2.Month && d1.Day == d2.Day && d1.Hour == d2.Hour && d1.Minute == d2.Minute;

        private static readonly Func<int, MdmDeviceCommunicationResult> buildCommResult = (idx) => (idx % 3) switch
        {
            0 => MdmDeviceCommunicationResult.Failed,
            1 => MdmDeviceCommunicationResult.PartialSuccess,
            2 => MdmDeviceCommunicationResult.Success,
            _ => MdmDeviceCommunicationResult.Failed
        };

        private static readonly Func<int, MdmDeviceCommunicationResult> buildCommResultNoFailed = (idx) => (idx % 2) switch
        {
            0 => MdmDeviceCommunicationResult.PartialSuccess,
            1 => MdmDeviceCommunicationResult.Success,
            _ => MdmDeviceCommunicationResult.Success
        };

        private static readonly Func<int, MdmDeviceCommunicationFailReason> buildFailReason = (idx) => (idx % 10) switch
        {
            0 => MdmDeviceCommunicationFailReason.HostDisconnected,
            1 => MdmDeviceCommunicationFailReason.HostNotResponding,
            2 => MdmDeviceCommunicationFailReason.InternalError,
            3 => MdmDeviceCommunicationFailReason.MalformedPacket,
            4 => MdmDeviceCommunicationFailReason.NoAnswer,
            5 => MdmDeviceCommunicationFailReason.RejectedRequest,
            6 => MdmDeviceCommunicationFailReason.SecurityError,
            7 => MdmDeviceCommunicationFailReason.SecurityMissing,
            8 => MdmDeviceCommunicationFailReason.UnknownDevice,
            9 => MdmDeviceCommunicationFailReason.WarningUserCode,
            _ => MdmDeviceCommunicationFailReason.WarningUserCode
        };

        private static readonly Func<int, MdmDeviceCommunicationMode> buildCommMode = (idx) => (idx % 3) switch
        {
            0 => MdmDeviceCommunicationMode.Primary,
            1 => MdmDeviceCommunicationMode.Backup,
            2 => MdmDeviceCommunicationMode.Async,
            _ => MdmDeviceCommunicationMode.Backup
        };

        private static readonly Func<int, HesStrategyStepKind> buildBookmark = (idx) => (idx % 14) switch
        {
            0 => HesStrategyStepKind.Login,
            1 => HesStrategyStepKind.Clock,
            2 => HesStrategyStepKind.Configuration,
            3 => HesStrategyStepKind.Periodics,
            4 => HesStrategyStepKind.Readings,
            5 => HesStrategyStepKind.Traces,
            6 => HesStrategyStepKind.Network_Read,
            7 => HesStrategyStepKind.Network_Write,
            8 => HesStrategyStepKind.NetDevices_Read,
            9 => HesStrategyStepKind.NetDevices_Write,
            10 => HesStrategyStepKind.NetDevices_Broad,
            11 => HesStrategyStepKind.Events,
            12 => HesStrategyStepKind.Commands,
            13 => HesStrategyStepKind.Logout,
            _ => HesStrategyStepKind.Logout
        };

        /// <summary>
        /// Import step from external to internal processing table.
        /// </summary>
        /// <param name="cancellationToken"></param>
        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async void WFImportForProcessingAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uow, "M_ECOMD", "M_ICOMDP", "M_ICOMDPH", "M_ICOMD", "M_LYCOMDSTAT");

                        var service = BuildService(uow);

                        var sinfo = SampleORM.BuildSampleSINFO();
                        SINFODB.Create(sinfo, uow);
                        uow.Context.User.CompanyIdItems.Add(new SINFOKEY() { IDN = sinfo.IDN }.GetId(uow.Encryptor));

                        var baseDate = DateTime.Now.AddMinutes(-1);
                        int nMeters = 10;
                        int nCommunications = 5;
                        var timeGap = new TimeSpan(0, -1, 0);
                        var dataset = CreateExternalDataset(baseDate, sinfo.IDN, nMeters, nCommunications, timeGap, uow);

                        // also consider non-registered devices data
                        await service.ImportNewItemsAsync(nMeters + 1, nCommunications, cancellationToken).ConfigureAwait(false);

                        var qb = uow.CreateQueryBuilder();
                        qb.Append(@"select * from M_ICOMDP");
                        List<M_ICOMDP> dbItems = qb.Search<M_ICOMDP>();

                        Assert.Equal(dataset.Count, dbItems.Count);
                        M_ECOMD testItem;
                        foreach (M_ICOMDP dbIcomd in dbItems)
                        {
                            if (dbIcomd.IDN != ORMConstants.IDNForUnmappedItems)
                            {
                                Assert.Equal(sinfo.IDN, dbIcomd.IDN);
                                // NOTE: sample data contains the KSE in the HESTKT to easily perform these checks
                                testItem = dataset.Find(
                                    item => dbIcomd.KSE == item.HESTKT && item.DTC.ToString("yyyyMMddHHmmss").Equals(dbIcomd.DC + dbIcomd.TC));
                            }
                            else
                            {
                                Assert.Equal(ORMConstants.IDNForUnmappedItems, dbIcomd.IDN);
                                Assert.Equal(ORMConstants.Key6DigitsForUnmappedItems, dbIcomd.KSE);
                                testItem = dataset.Find(
                                    item => item.SRC.StartsWith(NonRegisteredPrefix) && item.DTC.ToString("yyyyMMddHHmmss").Equals(dbIcomd.DC + dbIcomd.TC));
                            }
                            Assert.NotNull(testItem);
                            Assert.Equal(testItem.SRC, dbIcomd.SRC);
                            Assert.NotNull(testItem.DTE);
                            Assert.True(sameToMinute(testItem.DTE.Value, dbIcomd.DTE));
                            Assert.Equal(testItem.FST, dbIcomd.FSTC);
                            Assert.Equal(testItem.GRA, dbIcomd.GRA);
                            Assert.Equal(testItem.MOD, dbIcomd.MOD);
                            Assert.Equal(testItem.PRX, dbIcomd.PRX);
                            Assert.Equal(testItem.PTX, dbIcomd.PTX);
                            Assert.Equal(testItem.BRX, dbIcomd.BRX);
                            Assert.Equal(testItem.BTX, dbIcomd.BTX);
                            Assert.Equal(testItem.DUR, dbIcomd.DUR);
                            Assert.Equal(testItem.BMK, dbIcomd.BMK);
                        }

                        qb = uow.CreateQueryBuilder();
                        qb.Append(@"select * from M_ECOMD");
                        List<M_ECOMD> extItems = qb.Search<M_ECOMD>();
                        Assert.Empty(extItems);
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
        /// Import step from internal processing table to report table and processing history.
        /// </summary>
        /// <param name="cancellationToken"></param>
        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async void WFImportForReportingAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uow, "M_ECOMD", "M_ICOMDP", "M_ICOMDPH", "M_ICOMD", "M_ICOMDR", "M_LYCOMDSTAT");

                        var service = BuildService(uow);

                        var sinfo = SampleORM.BuildSampleSINFO();
                        SINFODB.Create(sinfo, uow);
                        uow.Context.User.CompanyIdItems.Add(new SINFOKEY() { IDN = sinfo.IDN }.GetId(uow.Encryptor));

                        var baseDate = DateTime.Now.AddMinutes(-1);
                        int nMeters = 10;
                        int nCommunications = 4;
                        int setNoAnswerEveryNRecords = 9999; // never set
                        int setImportedEveryNRecords = 4;
                        int setFailedEveryNRecords = 9999; // never set
                        var timeGap = new TimeSpan(0, -1, 0);
                        var dataset = CreateInternalDataset(baseDate, sinfo.IDN, nMeters, nCommunications, timeGap, setNoAnswerEveryNRecords, setImportedEveryNRecords, setFailedEveryNRecords, uow);

                        setImportedEveryNRecords = 11;
                        var history = CreateHistory(dataset, setImportedEveryNRecords, uow);

                        await service.ImportItemsForReportingAsync(nMeters * nCommunications, 1, cancellationToken).ConfigureAwait(false);

                        var qb = uow.CreateQueryBuilder();
                        qb.Append(@"select * from M_ICOMD");
                        List<M_ICOMD> impItems = qb.Search<M_ICOMD>();

                        qb.Append(@"select * from M_ICOMDR");
                        List<M_ICOMDR> rejItems = qb.Search<M_ICOMDR>();

                        // check imported items
                        var toBeImported = 0;
                        var toBeRejected = 0;
                        foreach (var sampleItem in dataset) {
                            // Process only NEW items
                            if (sampleItem.FST == MdmDeviceCommunicationStatus.New)
                            {
                                // already imported items should not be re-imported 
                                var alreadyImported = history.Find(
                                    hist => hist.FSTN == MdmDeviceCommunicationStatus.Imported && hist.SRC == sampleItem.SRC && hist.DC == sampleItem.DC && hist.TC == sampleItem.TC);
                                if (alreadyImported == null)
                                {
                                    var imported = impItems.Find(impItem => impItem.SRC == sampleItem.SRC && impItem.DTC.ToString("yyyyMMddHHmmss") == $"{sampleItem.DC}{sampleItem.TC}");
                                    Assert.NotNull(imported);

                                    CheckEqual(sampleItem, imported);

                                    toBeImported++;
                                }
                                else
                                {
                                    CheckEqual(sampleItem, rejItems.Find(rejItem => rejItem.SRC == sampleItem.SRC && rejItem.DTC.ToString("yyyyMMddHHmmss") == $"{sampleItem.DC}{sampleItem.TC}"));

                                    toBeRejected++;
                                }
                            }
                        }
                        Assert.Equal(toBeImported, impItems.Count);
                        Assert.Equal(toBeRejected, rejItems.Count);

                        CheckLoggedImport(uow, impItems);

                        // check PTAG cleanup
                        qb = uow.CreateQueryBuilder();
                        qb.Append(@"select * from M_ICOMDP where PTAG is not null");
                        var processedItems = qb.Search<M_ICOMDP>();

                        Assert.Empty(processedItems);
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
        /// Import step from internal processing table simulating duplicated data by clearing the history table.
        /// The "backup" insert method (one by one) is used and the duplicated item is rejected and logged in the history.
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
                        CleanUpDbTables(uow, "M_ECOMD", "M_ICOMDP", "M_ICOMDPH", "M_ICOMD", "M_ICOMDR", "M_LYCOMDSTAT");

                        var service = BuildService(uow);

                        var sinfo = SampleORM.BuildSampleSINFO();
                        SINFODB.Create(sinfo, uow);
                        uow.Context.User.CompanyIdItems.Add(new SINFOKEY() { IDN = sinfo.IDN }.GetId(uow.Encryptor));

                        var baseDate = DateTime.Now.AddMinutes(-1);
                        int nMeters = 10;
                        int nCommunications = 1;
                        int setNoAnswerEveryNRecords = 9999; // never set
                        int setImportedEveryNRecords = 9999; // never set
                        int setFailedEveryNRecords = 9999; // never set
                        var timeGap = new TimeSpan(0, -1, 0);
                        var dataset = CreateInternalDataset(baseDate, sinfo.IDN, nMeters, nCommunications, timeGap, setNoAnswerEveryNRecords, setImportedEveryNRecords, setFailedEveryNRecords, uow);

                        await service.ImportItemsForReportingAsync(nMeters * nCommunications, 1, cancellationToken).ConfigureAwait(false);

                        // clear the history table to make the next bulk import fail
                        var qb = uow.CreateQueryBuilder();
                        qb.Append(@"delete from M_ICOMDPH");
                        _ = qb.Execute();

                        // take an imported record from the processing table and set it to be imported to force an insert duplication to be detected on M_ICOMD
                        qb.Append(@"update top(1) m_icomdp set FST=@FSTN where FST=@FSTI");
                        qb.AddParam("FSTN", MdmDeviceCommunicationStatus.New.GetDBValue());
                        qb.AddParam("FSTI", MdmDeviceCommunicationStatus.Imported.GetDBValue());
                        var affectedRecords = qb.Execute();
                        Assert.Equal(1, affectedRecords);

                        qb.Append(@"select * from M_ICOMD");
                        var importedItems = qb.Search<M_ICOMD>();
                        Assert.Equal(nMeters * nCommunications, importedItems.Count);

                        // create another dataset to import
                        baseDate = DateTime.Now.Add(new TimeSpan(-8, 1, 30));
                        var nMeters2 = 5;
                        setNoAnswerEveryNRecords = 9999; // never set
                        setImportedEveryNRecords = 9999; // never set
                        setFailedEveryNRecords = 9999; // never set
                        timeGap = new TimeSpan(0, -1, 15);
                        var dataset2 = CreateInternalDataset(baseDate, sinfo.IDN, nMeters2, nCommunications, timeGap, setNoAnswerEveryNRecords, setImportedEveryNRecords, setFailedEveryNRecords, uow, baseCodMse: nMeters + 1);

                        // try to import dataset2 and the updated record in M_ICOMDP already imported
                        await service.ImportItemsForReportingAsync(100 * nMeters2 * nCommunications, 1, cancellationToken).ConfigureAwait(false);

                        qb.Append(@"select * from M_ICOMD");
                        importedItems = qb.Search<M_ICOMD>();
                        Assert.Equal((nMeters + nMeters2) * nCommunications, importedItems.Count);

                        // The history has been cleared after first import, then nMeters2 have been imported
                        // The rejected item (forced to be duplicated) is logged too in the history
                        qb.Append(@"select * from M_ICOMDPH");
                        var loggedItems = qb.Search<M_ICOMDPH>();
                        Assert.Equal(1 + nMeters2 * nCommunications, loggedItems.Count);

                        qb.Append(@"select * from M_ICOMDR");
                        var rejItems = qb.Search<M_ICOMDR>();
                        Assert.Single(rejItems);

                        qb.Append(@"select * from M_ICOMDP where FST = @FST");
                        qb.AddParam("FST", MdmDeviceCommunicationStatus.Final);
                        var processedItems = qb.Search<M_ICOMDP>();
                        Assert.Empty(processedItems);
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
        /// Import step from internal processing table to report table and processing history with some communication attempts not to be imported.
        /// </summary>
        /// <param name="cancellationToken"></param>
        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async void WFImportForReportingFailedCommAttemptsAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uow, "M_ECOMD", "M_ICOMDP", "M_ICOMDPH", "M_ICOMD", "M_ICOMDR", "M_LYCOMDSTAT");

                        var service = BuildService(uow);

                        var sinfo = SampleORM.BuildSampleSINFO();
                        SINFODB.Create(sinfo, uow);
                        uow.Context.User.CompanyIdItems.Add(new SINFOKEY() { IDN = sinfo.IDN }.GetId(uow.Encryptor));

                        var baseDate = DateTime.Now.AddMinutes(-1);
                        int nMeters = 10;
                        int nCommunications = 4;
                        int setImportedEveryNRecords = 9999; // never set
                        int setNoAnswerEveryNRecords = 2;
                        int setFailedEveryNRecords = 4;
                        // failed with no answer will not be imported
                        var timeGap = new TimeSpan(0, -1, 0);
                        var dataset = CreateInternalDataset(baseDate, sinfo.IDN, nMeters, nCommunications, timeGap, setNoAnswerEveryNRecords, setImportedEveryNRecords, setFailedEveryNRecords, uow);

                        setImportedEveryNRecords = 9999; // never set
                        var history = CreateHistory(dataset, setImportedEveryNRecords, uow);

                        await service.ImportItemsForReportingAsync(nMeters * nCommunications, 1, cancellationToken).ConfigureAwait(false);

                        var qb = uow.CreateQueryBuilder();
                        qb.Append(@"select * from M_ICOMD");
                        List<M_ICOMD> impItems = qb.Search<M_ICOMD>();

                        // check imported items
                        var toBeImported = 0;
                        var commFailedItems = new List<M_ICOMDP>();
                        foreach (var sampleItem in dataset)
                        {
                            // do not import failed communication attempts
                            if (sampleItem.FSTC != MdmDeviceCommunicationResult.Failed)
                            {
                                var imported = impItems.Find(impItem => impItem.SRC == sampleItem.SRC && impItem.DTC.ToString("yyyyMMddHHmmss") == $"{sampleItem.DC}{sampleItem.TC}");
                                Assert.NotNull(imported);

                                CheckEqual(sampleItem, imported);

                                toBeImported++;
                            }
                            else
                            {
                                commFailedItems.Add(sampleItem);
                            }
                        }
                        Assert.Equal(toBeImported, impItems.Count);

                        CheckLoggedImport(uow, impItems);

                        CheckLoggedCommFailed(uow, commFailedItems, impItems);

                        qb = uow.CreateQueryBuilder();
                        qb.Append(@"select * from M_ICOMDR");
                        List<M_ICOMDR> rejItems = qb.Search<M_ICOMDR>();
                        Assert.Equal(commFailedItems.Count(), rejItems.Count());
                        foreach (var commFailedItem in commFailedItems)
                        {
                            CheckEqual(commFailedItem, rejItems.Find(rejItem => rejItem.SRC == commFailedItem.SRC && rejItem.DTC.ToString("yyyyMMddHHmmss") == $"{commFailedItem.DC}{commFailedItem.TC}"));
                        }

                        // check PTAG cleanup
                        qb = uow.CreateQueryBuilder();
                        qb.Append(@"select * from M_ICOMDP where PTAG is not null");
                        var processedItems = qb.Search<M_ICOMDP>();

                        Assert.Empty(processedItems);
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
        /// Statistics computation step.
        /// </summary>
        /// <param name="cancellationToken"></param>
        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async void WFStatisticsProcessingAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uow, "M_ECOMD", "M_ICOMDP", "M_ICOMDPH", "M_ICOMD", "M_LYCOMDSTAT");

                        var service = BuildService(uow);

                        var sinfo = SampleORM.BuildSampleSINFO();
                        SINFODB.Create(sinfo, uow);
                        uow.Context.User.CompanyIdItems.Add(new SINFOKEY() { IDN = sinfo.IDN }.GetId(uow.Encryptor));

                        var baseDate = DateTime.Now.AddMinutes(-1);
                        int nMeters = 20;
                        int nCommunications = 80;
                        int setImportedEveryNRecords = 9999; // never set
                        int setNoAnswerEveryNRecords = 9999; // never set
                        int setFailedEveryNRecords = 4;
                        var timeGap = new TimeSpan(0, -6, 0, 0);
                        var linkToNonRegisteredDeviceEveryNRecords = 7;
                        var dataset = CreateInternalDataset(baseDate, sinfo.IDN, nMeters, nCommunications, timeGap, setNoAnswerEveryNRecords, setImportedEveryNRecords, setFailedEveryNRecords, uow, 1, 5, linkToNonRegisteredDeviceEveryNRecords);

                        // Import data
                        var qb = uow.CreateQueryBuilder();
                        await service.ImportItemsForReportingAsync(nMeters * nCommunications, 1, cancellationToken).ConfigureAwait(false);

                        // Directly Change the status without running the alarm processing task
                        qb.Append(@$"update M_ICOMDP set FST='A' where IDN <> '{ORMConstants.IDNForUnmappedItems}'");
                        var affectedItems = qb.Execute();
                        var registeredItems = dataset.Where(item => item.IDN != ORMConstants.IDNForUnmappedItems).ToList();
                        Assert.Equal(registeredItems.Where(item => item.FSTC != MdmDeviceCommunicationResult.Failed).ToList().Count, affectedItems);

                        qb.Append(@$"delete M_ICOMDP where IDN = '{ORMConstants.IDNForUnmappedItems}'");
                        affectedItems = qb.Execute();

                        var statisticsThresholdDays = 10u;
                        await service.ImportDailyDeviceCommunicationStatisticItemsAsync(nMeters, nCommunications, statisticsThresholdDays, cancellationToken).ConfigureAwait(false);

                        // count the distinct idn/kse/dc in the dataset
                        var nDeviceDays = dataset
                        .Where(item => 
                        item.FSTC != MdmDeviceCommunicationResult.Failed && 
                        int.Parse(item.DC) <= int.Parse(DateTime.Now.AddDays(-statisticsThresholdDays).ToString("yyyyMMdd")) &&
                        item.IDN != ORMConstants.IDNForUnmappedItems &&
                        item.KSE != ORMConstants.Key6DigitsForUnmappedItems)
                        .Select(item => $"{item.IDN}-{item.KSE}-{item.DC}").Distinct().Count();

                        qb.Append(@"select * from M_LYCOMDSTAT");
                        List<M_LYCOMDSTAT> statItems = qb.Search<M_LYCOMDSTAT>();
                        Assert.Equal(nDeviceDays, statItems.Count);

                        // check each device/day stats
                        foreach (var stat in statItems)
                        {
                            var successComms = dataset.Where(
                                item => item.FSTC == MdmDeviceCommunicationResult.Success && 
                                int.Parse(item.DC) <= int.Parse(DateTime.Now.AddDays(-statisticsThresholdDays).ToString("yyyyMMdd")) &&
                                item.IDN == stat.IDN &&
                                item.KSE == stat.KSE &&
                                item.DC == stat.DTLY.ToString("yyyyMMdd"));
                            Assert.Equal(successComms.Count(), stat.NFSTO);

                            var partialSuccessComms = dataset.Where(
                                item => item.FSTC == MdmDeviceCommunicationResult.PartialSuccess &&
                                int.Parse(item.DC) <= int.Parse(DateTime.Now.AddDays(-statisticsThresholdDays).ToString("yyyyMMdd")) &&
                                item.IDN == stat.IDN &&
                                item.KSE == stat.KSE &&
                                item.DC == stat.DTLY.ToString("yyyyMMdd"));
                            Assert.Equal(partialSuccessComms.Count(), stat.NFSTK);
                        }

                        // check PTAG cleanup
                        qb = uow.CreateQueryBuilder();
                        qb.Append(@"select * from M_ICOMDP where PTAG is not null");
                        var processedItems = qb.Search<M_ICOMDP>();

                        Assert.Empty(processedItems);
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
        /// History cleanup step.
        /// </summary>
        /// <param name="cancellationToken"></param>
        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async void WFCleanupHistoryAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uow, "M_ECOMD", "M_ICOMDP", "M_ICOMDPH", "M_ICOMD", "M_LYCOMDSTAT");

                        var service = BuildService(uow);

                        var sinfo = SampleORM.BuildSampleSINFO();
                        SINFODB.Create(sinfo, uow);
                        uow.Context.User.CompanyIdItems.Add(new SINFOKEY() { IDN = sinfo.IDN }.GetId(uow.Encryptor));

                        var baseDate = DateTime.Now.AddMinutes(-1);
                        int nMeters = 30;
                        int nCommunications = 90;
                        int setImportedEveryNRecords = 9999; // never set
                        int setNoAnswerEveryNRecords = 9999; // never set
                        int setFailedEveryNRecords = 9999; // never set
                        var timeGap = new TimeSpan(-1, 0, 0, 0);
                        var cleanupThresholdDays = 60u;
                        var dataset = CreateInternalDataset(baseDate, sinfo.IDN, nMeters, nCommunications, timeGap, setNoAnswerEveryNRecords, setImportedEveryNRecords, setFailedEveryNRecords, uow);

                        var threshold = int.Parse(DateTime.Now.AddDays(-cleanupThresholdDays).ToString("yyyyMMdd"));
                        var nAboveThreshold = dataset.Count(item => int.Parse(item.DC) >= threshold);

                        // Import data
                        await service.ImportItemsForReportingAsync(nMeters * nCommunications, 1, cancellationToken).ConfigureAwait(false);

                        var qb = uow.CreateQueryBuilder();
                        qb.Append(@"select * from M_ICOMDPH");
                        var historyItems = qb.Search<M_ICOMDPH>();
                        Assert.Equal(nMeters * nCommunications, historyItems.Count);

                        await service.CleanupDeviceCommunicationHistoryAsync(nMeters * nCommunications, 1, cleanupThresholdDays, cancellationToken).ConfigureAwait(false);

                        qb = uow.CreateQueryBuilder();
                        qb.Append(@"select * from M_ICOMDPH");
                        historyItems = qb.Search<M_ICOMDPH>();
                        Assert.Equal(nAboveThreshold, historyItems.Count);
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
        /// All WF steps execution.
        /// </summary>
        /// <param name="cancellationToken"></param>
        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async void WFAllStepsAsync(CancellationToken cancellationToken)
        {
            var context = TestContext;
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(context))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uow, "SINFO", "M_ECOMD", "M_ICOMDP", "M_ICOMDPH", "M_ICOMD", "M_LYCOMDSTAT", "M_ICOMDA", "M_SCFG");

                        var commService = BuildService(uow);
                        var alarmSettingService = new AlarmSettingsV1Service() { UnitOfWork = uow };

                        var sinfo = SampleORM.BuildSampleSINFO();
                        SINFODB.Create(sinfo, uow);
                        
                        var companyAlarmSettings = new DeviceAlarmElectricSettingsV1()
                        {
                            Communications = new CommunicationsAlarmElectricSettingsV1()
                            {
                                DeviceNeverCommunicating = new DeviceNeverCommunicatingAlarmSettingsV1()
                                {
                                    IsEnabled = true
                                }
                            }
                        };
                        uow.Framework.CreateOrUpdateCompanySwSetting(sinfo.GetId(uow.Encryptor), MdmSwSettingConstants.ParamCodeForDeviceAlarmElectricConfiguration, companyAlarmSettings.TrySerializeAsJson(context));

                        var alarmSettings = new DeviceAlarmSettingsHelperV1(
                            () => uow.Framework.SearchCompanies(false, new CompanyV1Filters(), new TrnSearchSettingsV1()),
                            (companyId, settingService) => settingService.LoadDeviceAlarmElectricSettings(companyId),
                            (companyId) => TrnModelKey.FromId<SINFOKEY>(companyId, context.Encryptor).IDN);
                        alarmSettings.LoadIfNecessary(alarmSettingService);

                        var baseDate = DateTime.Now.AddMinutes(-1);
                        int nMeters = 100;
                        int nCommunications = 40;
                        var timeGap = new TimeSpan(-6, 0, 0);
                        var cleanupThresholdDays = 15u;
                        var nonRegisteredCommunications = 10;
                        var statisticsThresholdDays = 10u;
                        var dataset = CreateExternalDataset(baseDate, sinfo.IDN, nMeters, nCommunications, timeGap, uow, nonRegisteredCommunications);

                        var qb = uow.CreateQueryBuilder();
                        qb.Append(@"select * from M_ECOMD");
                        var datasetItems = qb.Search<M_ECOMD>();

                        var cleanupThreshold = int.Parse(DateTime.Now.AddDays(-cleanupThresholdDays).ToString("yyyyMMdd"));
                        var nAboveThreshold = dataset.Count(item => int.Parse(item.DTC.ToString("yyyyMMdd")) >= cleanupThreshold);

                        // Import new items from external tables
                        await commService.ImportNewItemsAsync(2 * nMeters, nCommunications, cancellationToken).ConfigureAwait(false);
                        qb.Append(@"select * from M_ICOMDP");
                        var processingItems = qb.Search<M_ICOMDP>();
                        foreach (var datasetItem in datasetItems)
                        {
                            var matchingItems = processingItems.Where(
                                procItem => procItem.FST == MdmDeviceCommunicationStatus.New && 
                                procItem.SRC == datasetItem.SRC &&
                                $"{procItem.DC}{procItem.TC}" == datasetItem.DTC.ToString("yyyyMMddHHmmss"));
                            Assert.Single(matchingItems);
                        }
                        qb = uow.CreateQueryBuilder();
                        qb.Append(@"select * from M_ECOMD");
                        var externalItems = qb.Search<M_ECOMD>();
                        Assert.Empty(externalItems);
                        // Import data into the reporting table
                        await commService.ImportItemsForReportingAsync(2 * nMeters * nCommunications, 1, cancellationToken).ConfigureAwait(false);
                        qb.Append(@"select * from M_ICOMD");
                        var reportItems = qb.Search<M_ICOMD>();
                        var statsThreshold = DateTime.Now.AddDays(-statisticsThresholdDays);
                        var nFailedCommAttempt = 0;
                        var nFailedCommOrNotRegistered = 0;
                        var nNotFailedNotRegistered = 0;
                        var nForStatistics = 0;
                        foreach (var datasetItem in datasetItems)
                        {
                            var matchingItems = reportItems.Where(
                                reportItem => reportItem.SRC == datasetItem.SRC && 
                                reportItem.DTC == datasetItem.DTC);
                            if (datasetItem.FST == MdmDeviceCommunicationResult.Failed)
                            {
                                Assert.Empty(matchingItems);
                                nFailedCommAttempt++;
                                nFailedCommOrNotRegistered++;
                            }
                            else
                            {
                                Assert.Single(matchingItems);
                                if (int.Parse(datasetItem.DTC.ToString("yyyyMMdd")) <= int.Parse(statsThreshold.ToString("yyyyMMdd"))) {
                                    nForStatistics++;
                                }

                                if (matchingItems.First().IDN == ORMConstants.IDNForUnmappedItems &&
                                    matchingItems.First().KSE == ORMConstants.Key6DigitsForUnmappedItems)
                                {
                                    nNotFailedNotRegistered++;
                                    nFailedCommOrNotRegistered++;
                                }
                            }
                        }
                        qb.Append(@"select * from M_ICOMDP where FST=@FST");
                        qb.AddParam("FST", MdmDeviceCommunicationStatus.Imported);
                        processingItems = qb.Search<M_ICOMDP>();
                        Assert.Equal(nMeters * nCommunications + nonRegisteredCommunications - nFailedCommAttempt, processingItems.Count);

                        qb.Append(@"select * from M_ICOMDPH where FSTO=@FSTO and FSTN=@FSTN");
                        qb.AddParam("FSTO", MdmDeviceCommunicationStatus.New);
                        qb.AddParam("FSTN", MdmDeviceCommunicationStatus.Imported);
                        var historyItems = qb.Search<M_ICOMDPH>();
                        Assert.Equal(nMeters * nCommunications + nonRegisteredCommunications - nFailedCommAttempt, historyItems.Count);

                        qb.Append(@"select * from M_ICOMDPH where FSTO=@FSTO and FSTN=@FSTN");
                        qb.AddParam("FSTO", MdmDeviceCommunicationStatus.New);
                        qb.AddParam("FSTN", MdmDeviceCommunicationStatus.Final);
                        historyItems = qb.Search<M_ICOMDPH>();
                        Assert.Equal(nFailedCommAttempt, historyItems.Count);

                        // Compute alarms
                        await commService.ProcessAlarmsAsync(2 * nMeters * nCommunications, 1, alarmSettings, cancellationToken).ConfigureAwait(false);

                        qb.Append(@"select * from M_ICOMDP where FST=@FST");
                        qb.AddParam("FST", MdmDeviceCommunicationStatus.ProcessedAlarms);
                        processingItems = qb.Search<M_ICOMDP>();
                        Assert.Equal(nMeters * nCommunications + nonRegisteredCommunications - nFailedCommOrNotRegistered, processingItems.Count);

                        qb.Append(@"select * from M_ICOMDA");
                        var alarmProcessingItems = qb.Search<M_ICOMDA>();
                        Assert.Equal(processingItems.Count, alarmProcessingItems.Count);

                        qb.Append(@"select * from M_ICOMDPH where FSTO=@FSTO and FSTN=@FSTN");
                        qb.AddParam("FSTO", MdmDeviceCommunicationStatus.Imported);
                        qb.AddParam("FSTN", MdmDeviceCommunicationStatus.ProcessedAlarms);
                        historyItems = qb.Search<M_ICOMDPH>();
                        //Assert.Equal(nMeters * nCommunications - nFailedCommAttempt, historyItems.Count);
                        Assert.Equal(nMeters * nCommunications + nonRegisteredCommunications - nFailedCommOrNotRegistered, historyItems.Count);

                        qb.Append(@"select * from M_ICOMDPH where FSTO=@FSTO and FSTN=@FSTN");
                        qb.AddParam("FSTO", MdmDeviceCommunicationStatus.Imported);
                        qb.AddParam("FSTN", MdmDeviceCommunicationStatus.Final);
                        historyItems = qb.Search<M_ICOMDPH>();
                        //Assert.Equal(nonRegisteredCommunications, historyItems.Count);
                        Assert.Equal(nNotFailedNotRegistered, historyItems.Count);

                        // Compute statistics
                        await commService.ImportDailyDeviceCommunicationStatisticItemsAsync(nMeters * nCommunications, nCommunications, statisticsThresholdDays, cancellationToken).ConfigureAwait(false);
                        qb.Append(@"select * from M_ICOMDP where FST=@FST");
                        qb.AddParam("FST", MdmDeviceCommunicationStatus.Final);
                        processingItems = qb.Search<M_ICOMDP>();
                        Assert.Empty(processingItems);

                        qb.Append(@"select * from M_ICOMDPH where FSTO=@FSTO and FSTN=@FSTN");
                        qb.AddParam("FSTO", MdmDeviceCommunicationStatus.ProcessedAlarms);
                        qb.AddParam("FSTN", MdmDeviceCommunicationStatus.Final);
                        historyItems = qb.Search<M_ICOMDPH>();
                        Assert.Equal(nForStatistics, historyItems.Count);

                        qb.Append(@"select * from M_ICOMDPH");
                        historyItems = qb.Search<M_ICOMDPH>();
                        Assert.Equal(
                            nFailedCommAttempt + // N->F
                            nForStatistics * 3 + // N->I, I->A, A->F
                            (nMeters * nCommunications - nFailedCommAttempt - nForStatistics) * 2 + // N->I, I->A
                            nonRegisteredCommunications * 2, // N->I, I->F
                            historyItems.Count);

                        var nRecentHistoryItems = historyItems.Count(item => int.Parse(item.DC) >= cleanupThreshold);

                        // Cleanup old history
                        await commService.CleanupDeviceCommunicationHistoryAsync(nMeters * nCommunications, 1, cleanupThresholdDays, cancellationToken).ConfigureAwait(false);

                        qb = uow.CreateQueryBuilder();
                        qb.Append(@"select * from M_ICOMDPH");
                        historyItems = qb.Search<M_ICOMDPH>();
                        Assert.Equal(nRecentHistoryItems, historyItems.Count);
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

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async void WFAlarmStepDifferentIDNSettingsAsync(CancellationToken cancellationToken)
        {
            var context = TestContext;
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(context))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uow, "SINFO", "MSE", "M_ICOMDP", "M_ICOMDPH", "M_ICOMDA", "M_SCFG");

                        var commService = BuildService(uow);
                        var alarmSettingService = new AlarmSettingsV1Service() { UnitOfWork = uow };

                        var idn1 = "ZZA1";
                        var sinfo1 = SampleORM.BuildSampleSINFO(idn: idn1);
                        SINFODB.Create(sinfo1, uow);
                        var idn2 = "ZZA2";
                        var sinfo2 = SampleORM.BuildSampleSINFO(idn: idn2);
                        SINFODB.Create(sinfo2, uow);

                        var company1AlarmSettings = new DeviceAlarmElectricSettingsV1()
                        {
                            Communications = new CommunicationsAlarmElectricSettingsV1()
                            {
                                DeviceNeverCommunicating = new DeviceNeverCommunicatingAlarmSettingsV1()
                                {
                                    IsEnabled = true
                                }
                            }
                        };
                        uow.Framework.CreateOrUpdateCompanySwSetting(sinfo1.GetId(uow.Encryptor), MdmSwSettingConstants.ParamCodeForDeviceAlarmElectricConfiguration, company1AlarmSettings.TrySerializeAsJson(context));

                        var company2AlarmSettings = new DeviceAlarmElectricSettingsV1()
                        {
                            Communications = new CommunicationsAlarmElectricSettingsV1()
                            {
                                DeviceNeverCommunicating = new DeviceNeverCommunicatingAlarmSettingsV1()
                                {
                                    IsEnabled = false
                                }
                            }
                        };
                        uow.Framework.CreateOrUpdateCompanySwSetting(sinfo2.GetId(uow.Encryptor), MdmSwSettingConstants.ParamCodeForDeviceAlarmElectricConfiguration, company2AlarmSettings.TrySerializeAsJson(context));

                        var alarmSettings = new DeviceAlarmSettingsHelperV1(
                            () => uow.Framework.SearchCompanies(false, new CompanyV1Filters(), new TrnSearchSettingsV1()),
                            (companyId, settingService) => settingService.LoadDeviceAlarmElectricSettings(companyId),
                            (companyId) => TrnModelKey.FromId<SINFOKEY>(companyId, context.Encryptor).IDN);
                        alarmSettings.LoadIfNecessary(alarmSettingService);

                        var idtlt1 = "11110001";
                        var idtlt2 = "11110002";

                        MSE mse1 = MSEDB.Create(SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, idn1, codmse: idtlt1, idtlt: idtlt1), uow);
                        mse1 = MSEDB.Load(mse1, uow);
                        MSE mse2 = MSEDB.Create(SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, idn2, codmse: idtlt2, idtlt: idtlt2), uow);
                        mse2 = MSEDB.Load(mse2, uow);

                        var qb = uow.CreateQueryBuilder();
                        var now = DateTime.Now;
                        var micomdp1 = new M_ICOMDP()
                        {
                            FST = MdmDeviceCommunicationStatus.Imported,
                            DC = now.ToString("yyyyMMdd"),
                            TC = now.ToString("HHmmss"),
                            SRC = idtlt1,
                            IDN = idn1,
                            KSE = mse1.KSE,
                            DTE = now,
                            FSTC = MdmDeviceCommunicationResult.Success,
                            UCD = now
                        };
                        qb.Append("insert into M_ICOMDP (FST, DC, TC, SRC, IDN, KSE, DTE, FSTC, UCD) values (@FST, @DC, @TC, @SRC, @IDN, @KSE, @DTE, @FSTC, @UCD)");
                        qb.AddParams(micomdp1);
                        qb.Execute();

                        var micomdp2 = new M_ICOMDP()
                        {
                            FST = MdmDeviceCommunicationStatus.Imported,
                            DC = now.ToString("yyyyMMdd"),
                            TC = now.ToString("HHmmss"),
                            SRC = idtlt2,
                            IDN = idn2,
                            KSE = mse2.KSE,
                            DTE = now,
                            FSTC = MdmDeviceCommunicationResult.Success,
                            UCD = now
                        };
                        qb.Append("insert into M_ICOMDP (FST, DC, TC, SRC, IDN, KSE, DTE, FSTC, UCD) values (@FST, @DC, @TC, @SRC, @IDN, @KSE, @DTE, @FSTC, @UCD)");
                        qb.AddParams(micomdp2);
                        qb.Execute();

                        // Compute alarms
                        await commService.ProcessAlarmsAsync(10, 1, alarmSettings, cancellationToken).ConfigureAwait(false);

                        qb.AppendSelectQuery<M_ICOMDP>();
                        var micomdp = qb.Search<M_ICOMDP>();
                        Assert.Equal(2, micomdp.Count);
                        var processed1 = micomdp.Where(i => i.IDN == idn1 && i.KSE == mse1.KSE && i.SRC == idtlt1 && i.FST == MdmDeviceCommunicationStatus.ProcessedAlarms).Single();
                        Assert.Single(micomdp.Where(i => i.IDN == idn2 && i.KSE == mse2.KSE && i.SRC == idtlt2 && i.FST == MdmDeviceCommunicationStatus.ProcessedAlarms));

                        qb.AppendSelectQuery<M_ICOMDA>();
                        var micomdpa = qb.Search<M_ICOMDA>();
                        Assert.Single(micomdpa);
                        Assert.Single(micomdpa.Where(i => i.IDN == idn1 && i.KSE == mse1.KSE && i.SRC == idtlt1 && i.DC == processed1.DC && i.TC == processed1.TC && i.DTE == processed1.DTE && i.FSTC == processed1.FSTC));

                        qb.AppendSelectQuery<M_ICOMDPH>();
                        var micomdph = qb.Search<M_ICOMDPH>();
                        Assert.Equal(2, micomdp.Count);
                        Assert.Single(micomdph.Where(i => i.IDN == idn1 && i.KSE == mse1.KSE && i.SRC == idtlt1));
                        Assert.Single(micomdph.Where(i => i.IDN == idn2 && i.KSE == mse2.KSE && i.SRC == idtlt2));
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

        private void CheckLoggedCommFailed(MdmV1UnitOfWork uow, List<M_ICOMDP> commFailedItems, List<M_ICOMD> impItems)
        {
            // check the history update
            var qb = uow.CreateQueryBuilder();
            qb.Append(@"select * from M_ICOMDPH");
            var historyItems = qb.Search<M_ICOMDPH>();

            foreach (var procItem in commFailedItems)
            {
                var loggedItem = historyItems.Find(histItem => histItem.FSTN == MdmDeviceCommunicationStatus.Final && histItem.FSTO == MdmDeviceCommunicationStatus.New && procItem.SRC == histItem.SRC && procItem.DC == histItem.DC && procItem.TC == histItem.TC);

                Assert.NotNull(loggedItem);

                CheckEqual(procItem, loggedItem);

                // the failed communication attempt should not be imported
                var impItem = impItems.Find(item => item.IDN == procItem.IDN && item.KSE == procItem.KSE && $"{procItem.DC}{procItem.TC}" == item.DTC.ToString("yyyyMMddHHmmss"));

                Assert.Null(impItem);
            }
        }

        private void CheckLoggedImport(MdmV1UnitOfWork uow, List<M_ICOMD> importedItems)
        {
            // check the history update
            var qb = uow.CreateQueryBuilder();
            qb.Append(@"select * from M_ICOMDPH");
            var historyItems = qb.Search<M_ICOMDPH>();
            foreach (var impItem in importedItems)
            {
                var loggedItem = historyItems.Find(histItem => histItem.FSTN == MdmDeviceCommunicationStatus.Imported && impItem.SRC == histItem.SRC && impItem.DTC.ToString("yyyyMMddHHmmss") == $"{histItem.DC}{histItem.TC}");

                Assert.NotNull(loggedItem);

                CheckEqual(impItem, loggedItem);
            }
        }

        private List<M_ICOMDPH> CreateHistory(List<M_ICOMDP> dataset, int setImportedEveryNRecords, MdmV1UnitOfWork uow)
        {
            var history = new List<M_ICOMDPH>();
            var historyDate = DateTime.Now.AddDays(-120);
            for (int idx = 0; idx < dataset.Count; idx++) 
            {
                var item = dataset[idx];

                M_ICOMDPH micomdph = new M_ICOMDPH()
                {
                    ID = -1,
                    DTP = historyDate,
                    FSTO = MdmDeviceCommunicationStatus.New,
                    FSTN = (idx + 1) % setImportedEveryNRecords == 0 ? MdmDeviceCommunicationStatus.Imported : MdmDeviceCommunicationStatus.Final,
                    DC = (idx + 1) % setImportedEveryNRecords == 0 ? item.DC : historyDate.ToString("yyyyMMdd"),
                    TC = (idx + 1) % setImportedEveryNRecords == 0 ? item.TC : historyDate.ToString("HHmmss"),
                    SRC = item.SRC,
                    IDN = item.IDN,
                    KSE = item.KSE,
                    DTE = historyDate,
                    FSTC = MdmDeviceCommunicationResult.Success,
                };
                history.Add(micomdph);

                var qb = uow.CreateQueryBuilder();
                qb = uow.CreateQueryBuilder();
                qb.Append(
                    @"insert into M_ICOMDPH (ID, DTP, FSTO, FSTN, DC, TC, SRC, IDN, KSE, DTE, FSTC)
                        values (@ID, @DTP, @FSTO, @FSTN, @DC, @TC, @SRC, @IDN, @KSE, @DTE, @FSTC)");
                qb.AddParams(micomdph);
                qb.Execute();

                historyDate = historyDate.AddHours(-1);
            }

            return history;
        }

        private IDeviceCommunicationSessionStatisticsV1Service BuildService(MdmV1UnitOfWork uow)
        {
            var repositoryRaw = new DeviceCommunicationSessionStatisticsRawDataV1DbRepository() { UnitOfWork = uow };
            var repositoryProcessing = new DeviceCommunicationSessionStatisticsProcessingDataV1Repository() { UnitOfWork = uow };
            var repository = new DeviceCommunicationSessionStatisticsV1DbRepository() { UnitOfWork = uow };
            var repositoryWarehouse = new WarehouseDeviceV1DbRepository() { UnitOfWork = uow };
            var repoPlugin = new HesPluginV1DbRepository() { UnitOfWork = uow };
            var hesFactory = new HesCommandFactoryV1();

            var service = new DeviceCommunicationSessionStatisticsV1Service(repository, repositoryRaw, repositoryProcessing, repositoryWarehouse, repoPlugin, hesFactory)
            { UnitOfWork = uow };

            return service;
        }

        private List<M_ECOMD> CreateExternalDataset(DateTime inBaseDate, string idn, int nMeters, int nCommunications, TimeSpan timeGap, MdmV1UnitOfWork uow, int nonRegisteredCommunications = 3)
        {
            var res = new List<M_ECOMD>();
            var serviceEE = MdmServiceKind.Electric;
            MSE mse = null;
            List<M_ECOMD> deviceCommData;

            for (int meterIdx = 0; meterIdx < nMeters; meterIdx++)
            {
                var meterIdxPadded = meterIdx.ToString().PadLeft(4, '0');
                string codUte = $"000000000000{meterIdxPadded}";
                string codMse = $"0000{meterIdxPadded}";
                Tuple<MMU, UTE, MSE> testData = CreateSampleDeviceData(serviceEE, uow, codmse: codMse, codute: codUte);
                mse = testData.Item3;
                mse.CODMSE = codMse;
                mse.IDTLT = codMse;

                deviceCommData = CreateExternalCommData(mse, inBaseDate, nCommunications, timeGap, uow);
                res.AddRange(deviceCommData);
            }

            if (mse != null)
            {
                // add non-registered device communications
                string codMse = $"{NonRegisteredPrefix}{DateTime.Now.ToString("HHmmssfff")}";
                mse.CODMSE = codMse;
                mse.IDTLT = codMse;
                deviceCommData = CreateExternalCommData(mse, inBaseDate, nonRegisteredCommunications, timeGap, uow);
                res.AddRange(deviceCommData);
            }

            return res;
        }

        private List<M_ICOMDP> CreateInternalDataset(DateTime inBaseDate, string idn, int nMeters, int nCommunications, TimeSpan timeGap, int setNoAnswerEveryNRecords, int setImportedEveryNRecords, int setFailedEveryNRecords, MdmV1UnitOfWork uow, int commTimeGapFactor = 2, int reduceTimeGapEveryNRecords = 0, int linkToNonRegisteredDeviceEveryNRecords = 0, int baseCodMse = 0)
        {
            var res = new List<M_ICOMDP>();
            var serviceEE = MdmServiceKind.Electric;
            MSE mse = null;
            List<M_ICOMDP> deviceCommData;

            for (int meterIdx = 0; meterIdx < nMeters; meterIdx++)
            {
                var reducedTimeGap = timeGap;
                var refinedBaseDate = inBaseDate;

                if (linkToNonRegisteredDeviceEveryNRecords > 0 && meterIdx % linkToNonRegisteredDeviceEveryNRecords == 0)
                {
                    mse = null;
                    refinedBaseDate = refinedBaseDate.AddSeconds(meterIdx);
                }
                else
                {
                    var meterIdxPadded = (meterIdx + baseCodMse).ToString().PadLeft(4, '0');
                    string codUte = $"000000000000{meterIdxPadded}";
                    string codMse = $"0000{meterIdxPadded}";
                    Tuple<MMU, UTE, MSE> testData = CreateSampleDeviceData(serviceEE, uow, codmse: codMse, codute: codUte);
                    mse = testData.Item3;
                    mse.CODMSE = codMse;
                    mse.IDTLT = codMse;
                }

                if (reduceTimeGapEveryNRecords > 0 && meterIdx % reduceTimeGapEveryNRecords == 0)
                {
                    reducedTimeGap = new TimeSpan(timeGap.Ticks / 2);
                    refinedBaseDate = inBaseDate.Add(new TimeSpan(reducedTimeGap.Ticks * nCommunications));
                }
                deviceCommData = CreateInternalCommData(mse, refinedBaseDate, nCommunications, reducedTimeGap, setNoAnswerEveryNRecords, setImportedEveryNRecords, setFailedEveryNRecords, uow, commTimeGapFactor);
                res.AddRange(deviceCommData);
            }

            return res;
        }

        private static Tuple<MMU, UTE, MSE> CreateSampleDeviceData(MdmServiceKind serviceKind, MdmV1UnitOfWork uow, string codmse = SampleORM.SampleCODMSE, string codute = SampleORM.SampleCODUTE)
        {
            UTE sampleUTE = SampleORM.CreateSampleUTE(serviceKind, codute, uow);
            MSE sampleMSE = MSEDB.Create(SampleORM.BuildSampleMSE(serviceKind, uow.Context, SampleORM.SampleIDN, codmse: codmse, idtlt: codmse), uow);

            MMU sampleMMU = SampleORM.CreateSampleMMU(sampleUTE, sampleMSE, uow);
            return new Tuple<MMU, UTE, MSE>(sampleMMU, sampleUTE, sampleMSE);
        }

        private List<M_ECOMD> CreateExternalCommData(MSE mse, DateTime inBaseDate, int nCommunications, TimeSpan timeGap, MdmV1UnitOfWork uow)
        {
            DateTime commDate = inBaseDate;
            var mecomdList = new List<M_ECOMD>();
            var now = DateTime.Now;

            var commTimeGap = timeGap.Add(timeGap);
            var dte = now.Add(timeGap);
            for (int commIdx = 0; commIdx < nCommunications; commIdx++)
            {
                M_ECOMD mecomd = new M_ECOMD()
                {
                    SRC = commIdx % 2 == 0 ? mse.CODMSE : mse.IDTLT,
                    DTC = commDate,
                    DTE = dte,
                    FST = buildCommResult(commIdx),
                    GRA = buildFailReason(commIdx),
                    MOD = buildCommMode(commIdx),
                    PRX = commIdx,
                    PTX = commIdx + 1,
                    BRX = commIdx + 2,
                    BTX = commIdx + 3,
                    DUR = commIdx + 4,
                    BMK = buildBookmark(commIdx),
                    // NOTE: sample data contains the KSE in the HESTKT to easily perform some checks
                    HESTKT = mse.KSE
                };

                var mecomdDb = M_ECOMDDB.Create(mecomd, uow);
                mecomdList.Add(mecomdDb);

                commDate = commDate.Add(commTimeGap);
                dte = dte.Add(timeGap);
            }

            return mecomdList;
        }


        private List<M_ICOMDP> CreateInternalCommData(MSE mse, DateTime inBaseDate, int nCommunications, TimeSpan timeGap, int setNoAnswerEveryNRecords, int setImportedEveryNRecords, int setFailedEveryNRecords, MdmV1UnitOfWork uow, int commTimeGapFactor = 2)
        {
            DateTime commDate = inBaseDate;
            var mecomdList = new List<M_ICOMDP>();
            var now = DateTime.Now;

            var factorToApply = commTimeGapFactor;
            var commTimeGap = timeGap;
            while (factorToApply > 1)
            {
                commTimeGap = commTimeGap.Add(timeGap);
                factorToApply--;
            }

            var dte = now.Add(timeGap);
            for (int commIdx = 0; commIdx < nCommunications; commIdx++)
            {
                M_ICOMDP micomdp = new M_ICOMDP()
                {
                    FST = (commIdx + 1) % setImportedEveryNRecords == 0 ? MdmDeviceCommunicationStatus.Imported : MdmDeviceCommunicationStatus.New,
                    DC = commDate.ToString("yyyyMMdd"),
                    TC = commDate.ToString("HHmmss"),
                    SRC = mse?.IDTLT ?? "NOT-REGISTERED",
                    IDN = mse?.IDN ?? ORMConstants.IDNForUnmappedItems,
                    KSE = mse?.KSE ?? ORMConstants.Key6DigitsForUnmappedItems,
                    DTE = dte,
                    FSTC = (commIdx + 1) % setFailedEveryNRecords == 0 ? MdmDeviceCommunicationResult.Failed : buildCommResultNoFailed(commIdx),
                    GRA = (commIdx + 1) % setNoAnswerEveryNRecords == 0 ? MdmDeviceCommunicationFailReason.NoAnswer : MdmDeviceCommunicationFailReason.RejectedRequest,
                    MOD = buildCommMode(commIdx),
                    PRX = commIdx,
                    PTX = commIdx + 1,
                    BRX = commIdx + 2,
                    BTX = commIdx + 3,
                    DUR = commIdx + 4,
                    BMK = buildBookmark(commIdx),
                    HESTKT = $"tkt-{commIdx}",
                    UCD = now
                };

                var qb = uow.CreateQueryBuilder();
                qb = uow.CreateQueryBuilder();
                qb.Append(
                    @"insert into M_ICOMDP (FST, DC, TC, SRC, IDN, KSE, DTE, FSTC, GRA, MOD, PRX, PTX, BRX, BTX, DUR, BMK, HESTKT, UCD)
                        values (@FST, @DC, @TC, @SRC, @IDN, @KSE, @DTE, @FSTC, @GRA, @MOD, @PRX, @PTX, @BRX, @BTX, @DUR, @BMK, @HESTKT, @UCD)");
                qb.AddParams(micomdp);
                qb.Execute();

                mecomdList.Add(micomdp);

                commDate = commDate.Add(commTimeGap);
                dte = dte.Add(timeGap);
            }

            return mecomdList;
        }

        private void CheckEqual(M_ICOMDP item, M_ICOMD imported)
        {
            Assert.NotNull(item);
            Assert.NotNull(imported);
            Assert.Equal($"{item.DC}{item.TC}", imported.DTC.ToString("yyyyMMddHHmmss"));
            Assert.Equal(item.SRC, imported.SRC);
            Assert.Equal(item.IDN, imported.IDN);
            Assert.Equal(item.KSE, imported.KSE);
            Assert.True(sameToMinute(item.DTE, imported.DTE));
            Assert.Equal(item.FSTC, imported.FST);
            Assert.Equal(item.GRA, imported.GRA);
            Assert.Equal(item.MOD, imported.MOD);
            Assert.Equal(item.PRX, imported.PRX);
            Assert.Equal(item.PTX, imported.PTX);
            Assert.Equal(item.BRX, imported.BRX);
            Assert.Equal(item.BTX, imported.BTX);
            Assert.Equal(item.DUR, imported.DUR);
            Assert.Equal(item.BMK, imported.BMK);
            Assert.Equal(item.HESTKT, imported.HESTKT);
            Assert.True(imported.DTIM > DateTime.MinValue);
        }

        private void CheckEqual(M_ICOMDP procItem, M_ICOMDR rejItem)
        {
            Assert.NotNull(procItem);
            Assert.NotNull(rejItem);
            Assert.Equal($"{procItem.DC}{procItem.TC}", rejItem.DTC.ToString("yyyyMMddHHmmss"));
            Assert.Equal(procItem.SRC, rejItem.SRC);
            Assert.Equal(procItem.IDN, rejItem.IDN);
            Assert.Equal(procItem.KSE, rejItem.KSE);
            Assert.True(sameToMinute(procItem.DTE, rejItem.DTE));
            Assert.Equal(procItem.FSTC, rejItem.FST);
            Assert.Equal(procItem.GRA, rejItem.GRA);
            Assert.Equal(procItem.MOD, rejItem.MOD);
            Assert.Equal(procItem.PRX, rejItem.PRX);
            Assert.Equal(procItem.PTX, rejItem.PTX);
            Assert.Equal(procItem.BRX, rejItem.BRX);
            Assert.Equal(procItem.BTX, rejItem.BTX);
            Assert.Equal(procItem.DUR, rejItem.DUR);
            Assert.Equal(procItem.BMK, rejItem.BMK);
            Assert.Equal(procItem.HESTKT, rejItem.HESTKT);
            Assert.True(rejItem.DTIM > DateTime.MinValue);
        }

        private void CheckEqual(M_ICOMD impItem, M_ICOMDPH loggedItem)
        {
            Assert.NotNull(impItem);
            Assert.NotNull(loggedItem);
            Assert.Equal(impItem.DTC.ToString("yyyyMMddHHmmss"), $"{loggedItem.DC}{loggedItem.TC}");
            Assert.Equal(impItem.SRC, loggedItem.SRC);
            Assert.Equal(impItem.IDN, loggedItem.IDN);
            Assert.Equal(impItem.KSE, loggedItem.KSE);
            Assert.True(sameToMinute(impItem.DTE, loggedItem.DTE));
            Assert.Equal(impItem.FST, loggedItem.FSTC);
            Assert.True(impItem.DTIM > DateTime.MinValue);
            Assert.True(loggedItem.DTP > DateTime.MinValue);
        }

        private void CheckEqual(M_ICOMDP item, M_ICOMDPH loggedItem)
        {
            Assert.NotNull(item);
            Assert.NotNull(loggedItem);
            Assert.Equal(item.DC, loggedItem.DC);
            Assert.Equal(item.TC, loggedItem.TC);
            Assert.Equal(item.SRC, loggedItem.SRC);
            Assert.Equal(item.IDN, loggedItem.IDN);
            Assert.Equal(item.KSE, loggedItem.KSE);
            Assert.True(sameToMinute(item.DTE, loggedItem.DTE));
            Assert.Equal(item.FSTC, loggedItem.FSTC);
        }
    }
}
