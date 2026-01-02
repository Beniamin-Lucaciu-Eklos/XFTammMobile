using System;
using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.LoadProfiles.QuarterHour;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Readings;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.CFGNEG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPQx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.Tests.VirtualServices.Mocks;
using Terranova.EIP.Plugin.MDM.VirtualServices;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.VirtualServices
{
    [Collection(NonParallelCollection)]
    public class MeasurementsVirtualServiceTester : MdmNonParallelTester
    {
        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestReadingsImportVirtualServiceAsync(CancellationToken cancellationToken)
        {
            try
            {
                var context = TestContext;
                using (var uowReadings = DependencyResolverV1.GetReadingsV1UnitOfWork(TestContext))
                using (var uowLoadProfiles = new QuarterHourLoadProfileV1UnitOfWork(uowReadings))
                {
                    await uowReadings.TransactionalAsync(inTransaction =>
                    {
                        CleanUpDbTables(uowReadings, "M_EREA", "SINFO", "MSE", "MMU", "M_IREA", "UTE");

                        var dataSet = SampleDto.CreateSampleInternalReadingRawDataSet(uowReadings);

                        RunReadingTasks(uowReadings, uowLoadProfiles, true, false, false, false, false, false, false, cancellationToken);
                        RunReadingTasks(uowReadings, uowLoadProfiles, false, true, false, false, false, false, false, cancellationToken);
                        RunReadingTasks(uowReadings, uowLoadProfiles, false, false, true, false, false, false, false, cancellationToken);
                        RunReadingTasks(uowReadings, uowLoadProfiles, false, false, false, true, false, false, false, cancellationToken);
                        RunReadingTasks(uowReadings, uowLoadProfiles, false, false, false, false, true, false, false, cancellationToken);
                        RunReadingTasks(uowReadings, uowLoadProfiles, false, false, false, false, false, true, false, cancellationToken);
                        RunReadingTasks(uowReadings, uowLoadProfiles, false, false, false, false, false, false, true, cancellationToken);


                        var qb = uowReadings.CreateQueryBuilder();
                        qb.AddLine($" select * from M_IREA where IDN = '{SampleORM.SampleIDN}' ");
                        var importedItems = qb.Search<M_IREA>();

                        Assert.True(importedItems.Count == dataSet.Count);

                        RunReadingTasks(uowReadings, uowLoadProfiles, true, false, false, false, false, false, false, cancellationToken);
                        RunReadingTasks(uowReadings, uowLoadProfiles, false, true, false, false, false, false, false, cancellationToken);
                        RunReadingTasks(uowReadings, uowLoadProfiles, false, false, true, false, false, false, false, cancellationToken);
                        RunReadingTasks(uowReadings, uowLoadProfiles, false, false, false, true, false, false, false, cancellationToken);
                        RunReadingTasks(uowReadings, uowLoadProfiles, false, false, false, false, true, false, false, cancellationToken);
                        RunReadingTasks(uowReadings, uowLoadProfiles, false, false, false, false, false, true, false, cancellationToken);
                        RunReadingTasks(uowReadings, uowLoadProfiles, false, false, false, false, false, false, true, cancellationToken);

                        inTransaction.Cancel = true;
                        return Task.CompletedTask;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException.Message);
            }
        }

        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestLoadProfileImportVirtualServiceAsync(CancellationToken cancellationToken)
        {
            try
            {
                var context = TestContext;
                using (var uowReadings = DependencyResolverV1.GetReadingsV1UnitOfWork(TestContext))
                using (var uow = new QuarterHourLoadProfileV1UnitOfWork(uowReadings))
                {
                    await uowReadings.TransactionalAsync(inTransaction =>
                    {
                        CleanUpDbTables(uow, "SINFO", "MSE", "MMU", "UTE", "M_ELPQ", "M_ELPQR", "M_IREA", "M_ILPQP", "M_ILPQPH", "M_ILPQ", "M_ILPQT", "M_ILPQTH", "M_ILPDE", "M_ILPQR", "UTPAR");

                        var service = uow.QuarterHourLoadProfileV1Service;

                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);

                        var ute = UTEDB.Load(new UTEKEY() { IDN = SampleORM.SampleIDN, KUT = SampleORM.SampleKUT }, uow) ?? Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN), uow);
                        var mse = MSEDB.Load(new MSEKEY() { IDN = ute.IDN, KSE = SampleORM.SampleKSE }, uow) ?? Create(SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context), uow);
                        MMU sampleMMU = SampleORM.CreateSampleMMU(ute, mse, uow);
                        ConfigureDB(SampleORM.SampleIDN, ute.KUT, ute.KPP, sampleMMU.KTM, "gme", uow);

                        var dataSet = SampleDto.BuildSampleQuarterHourLoadProfileRawDataV1List(mse.CODMSE, DateTime.Now.Date, DateTime.Now.Date, uow);

                        var unknowMSE = dataSet[0];
                        unknowMSE.DeviceSerialNumber = "Fake1";
                        unknowMSE.RemoteReadingId = "Fake";

                        service.CreateForDataSet(dataSet, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });

                        var qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_ELPQ");
                        Assert.True(qb.QuerySingle<int>() == 5, "Error on insert M_ELPQ");

                        RunLoadProfileImportFromExternalTask(uowReadings, uow, cancellationToken);
                        RunLoadProfileTasksSequentialProcessing(uowReadings, uow, cancellationToken);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select * from M_ILPQ");
                        Assert.Equal(4, qb.Search<M_ILPQ>().Count);

                        inTransaction.Cancel = true;
                        return Task.CompletedTask;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException.Message);
            }
        }

        [Fact]
        public async Task TestReadingsSequentialProcessingVirtualServiceAsync()
        {
            try
            {
                var cancellationToken = CancellationToken.None;
                var context = TestContext;
                using (var uowReadings = DependencyResolverV1.GetReadingsV1UnitOfWork(TestContext))
                using (var uowLoadProfiles = new QuarterHourLoadProfileV1UnitOfWork(uowReadings))
                {
                    await uowReadings.TransactionalAsync(inTransaction =>
                    {
                        CleanUpDbTables(uowReadings, "M_EREA", "SINFO", "MSE", "MMU", "M_IREA", "UTE");

                        var dataSet = SampleDto.CreateSampleInternalReadingRawDataSet(uowReadings);

                        RunReadingTasks(uowReadings, uowLoadProfiles, true, false, false, false, false, false, false, cancellationToken);

                        RunReadingTasksSequentialProcessing(uowReadings, uowLoadProfiles, false, false, cancellationToken);

                        var qb = uowReadings.CreateQueryBuilder();
                        qb.AddLine($" select * from M_IREA where IDN = '{SampleORM.SampleIDN}' ");
                        var importedItems = qb.Search<M_IREA>();

                        Assert.True(importedItems.Count == dataSet.Count);

                        inTransaction.Cancel = true;
                        return Task.CompletedTask;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException.Message);
            }
        }

        private void RunReadingTasks(IReadingV1UnitOfWork uowReadings, IQuarterHourLoadProfileV1UnitOfWork uowLoadProfiles, bool readingsImport, bool readingsPrevalidation,
            bool readingsImportElaborated, bool readingsExport,
            bool readingsFinalize, bool readingsDelete, bool readingsRejectedVerification, CancellationToken cancellationToken)
        {
            var configuration = VirtualServiceConfigurationFactory.DefaultMeasurementsVirtualServiceConfiguration();
            configuration.ReadingsImport.Enabled = readingsImport;
            configuration.ReadingSequentialProcessing.Enabled = false;
            configuration.PerformPrevalidationReadingElaborated.Enabled = readingsPrevalidation;
            configuration.PerformImportReadingElaborated.Enabled = readingsImportElaborated;
            configuration.PerformExportReadingElaborated.Enabled = readingsExport;
            configuration.PerformFinalizeReadingProcessedItems.Enabled = readingsFinalize;
            configuration.PerformDeleteReadingProcessedItems.Enabled = readingsDelete;
            configuration.RejectedDataVerification.Enabled = readingsRejectedVerification;

            var readingUow = new ReadingV1UnitOfWork(uowReadings);
            var mock = MockUtils.CreateVirtualServiceMock<MeasurementsVirtualService
                , MeasurementsVirtualServiceConfiguration>(readingUow, configuration, cancellationToken);
            mock.Setup(x => x.BuildReadingV1UnitOfWork()).Returns(readingUow);
            var loadProfileUow = new QuarterHourLoadProfileV1UnitOfWork(uowLoadProfiles);
            mock.Setup(x => x.BuildQuarterHourLoadProfileV1UnitOfWork()).Returns(loadProfileUow);
            var virtualService = mock.Object;
            virtualService.Start();

            Task.WaitAll(virtualService.ShowVirtualServices);
        }

        private void RunReadingTasksSequentialProcessing(IReadingV1UnitOfWork uowReadings, IQuarterHourLoadProfileV1UnitOfWork uowLoadProfiles, bool readingsImport, bool readingsRejectedVerification, CancellationToken cancellationToken)
        {
            var configuration = VirtualServiceConfigurationFactory.DefaultMeasurementsVirtualServiceConfiguration();
            configuration.ReadingsImport.Enabled = readingsImport;
            configuration.ReadingSequentialProcessing.Enabled = true;
            configuration.PerformPrevalidationReadingElaborated.Enabled = false;
            configuration.PerformImportReadingElaborated.Enabled = false;
            configuration.PerformExportReadingElaborated.Enabled = false;
            configuration.PerformFinalizeReadingProcessedItems.Enabled = false;
            configuration.PerformDeleteReadingProcessedItems.Enabled = false;
            configuration.RejectedDataVerification.Enabled = readingsRejectedVerification;

            var readingUow = new ReadingV1UnitOfWork(uowReadings);
            var mock = MockUtils.CreateVirtualServiceMock<MeasurementsVirtualService
                , MeasurementsVirtualServiceConfiguration>(readingUow, configuration, cancellationToken);
            mock.Setup(x => x.BuildReadingV1UnitOfWork()).Returns(readingUow);
            var loadProfileUow = new QuarterHourLoadProfileV1UnitOfWork(uowLoadProfiles);
            mock.Setup(x => x.BuildQuarterHourLoadProfileV1UnitOfWork()).Returns(loadProfileUow);
            var virtualService = mock.Object;
            virtualService.Start();

            Task.WaitAll(virtualService.ShowVirtualServices);
        }

        private void RunLoadProfileImportFromExternalTask(IReadingV1UnitOfWork uowReadings, IQuarterHourLoadProfileV1UnitOfWork uowLoadProfiles, CancellationToken cancellationToken)
        {
            var configuration = VirtualServiceConfigurationFactory.DefaultMeasurementsVirtualServiceConfiguration();
            configuration.LoadProfileSequentialProcessing.Enabled = false;
            configuration.InsertIntoQuarterHourLoadProfilesProcessingTable.Enabled = true;
            configuration.QuarterHourLoadProfilesPrevalidation.Enabled = false;
            configuration.ImportQuarterHourLoadProfileElaborated.Enabled = false;
            configuration.ExportQuarterHourLoadProfileElaborated.Enabled = false;
            configuration.FinalizeQuarterHourLoadProfileProcessedItems.Enabled = false;
            configuration.DeleteQuarterHourLoadProfileProcessedItems.Enabled = false;
            configuration.CleanupQuarterHourLoadProfileHistory.Enabled = false;
            configuration.RejectedDataVerification.Enabled = false;

            var readingUow = new ReadingV1UnitOfWork(uowReadings);
            var mock = MockUtils.CreateVirtualServiceMock<MeasurementsVirtualService
                , MeasurementsVirtualServiceConfiguration>(readingUow, configuration, cancellationToken);
            mock.Setup(x => x.BuildReadingV1UnitOfWork()).Returns(readingUow);
            var loadProfileUow = new QuarterHourLoadProfileV1UnitOfWork(uowLoadProfiles);
            mock.Setup(x => x.BuildQuarterHourLoadProfileV1UnitOfWork()).Returns(loadProfileUow);
            var virtualService = mock.Object;
            virtualService.Start();

            Task.WaitAll(virtualService.ShowVirtualServices);
        }

        private void RunLoadProfileTasksSequentialProcessing(IReadingV1UnitOfWork uowReadings, IQuarterHourLoadProfileV1UnitOfWork uowLoadProfiles, CancellationToken cancellationToken)
        {
            var configuration = VirtualServiceConfigurationFactory.DefaultMeasurementsVirtualServiceConfiguration();
            configuration.LoadProfileSequentialProcessing.Enabled = true;
            configuration.InsertIntoQuarterHourLoadProfilesProcessingTable.Enabled = false;
            configuration.QuarterHourLoadProfilesPrevalidation.Enabled = false;
            configuration.ImportQuarterHourLoadProfileElaborated.Enabled = false;
            configuration.ExportQuarterHourLoadProfileElaborated.Enabled = false;
            configuration.FinalizeQuarterHourLoadProfileProcessedItems.Enabled = false;
            configuration.DeleteQuarterHourLoadProfileProcessedItems.Enabled = false;
            configuration.CleanupQuarterHourLoadProfileHistory.Enabled = false;
            configuration.RejectedDataVerification.Enabled = false;

            var readingUow = new ReadingV1UnitOfWork(uowReadings);
            var mock = MockUtils.CreateVirtualServiceMock<MeasurementsVirtualService
                , MeasurementsVirtualServiceConfiguration>(readingUow, configuration, cancellationToken);
            mock.Setup(x => x.BuildReadingV1UnitOfWork()).Returns(readingUow);
            var loadProfileUow = new QuarterHourLoadProfileV1UnitOfWork(uowLoadProfiles);
            mock.Setup(x => x.BuildQuarterHourLoadProfileV1UnitOfWork()).Returns(loadProfileUow);
            var virtualService = mock.Object;
            virtualService.Start();

            Task.WaitAll(virtualService.ShowVirtualServices);
        }

        private static void ConfigureDB(string IDN, string KUT, string KPP, string KTM, string CODMTM, IMdmUnitOfWork uow)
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

            var qb = uow.CreateQueryBuilder();
            qb.Append($@"insert into UTPAR (IDN, PAR,KUT, DTIN, DTEN, VAS) values ('{IDN}', 'TRT', '{KUT}', '00000000','99999999', 'ORARIO'); 
                         
                         IF NOT EXISTS (SELECT * FROM PPR WHERE KPP='{KPP}' and IDN = '{IDN}') BEGIN  insert into PPR (IDN, KPP, DPP, KCOM, FTYPR, FCAT, TTL_TCON) values ('{IDN}', '{KPP}', 'TEST', '000121','E', 'E', 'B') END
                        
                         IF NOT EXISTS (SELECT * FROM MTM WHERE KTM='{KTM}' and IDN = '{IDN}') BEGIN   insert into MTM (IDN, KTM, KS, DTM, CODMTM, TTM, XRD,KTE) values ('{IDN}', '{KTM}', 'E', 'test','{CODMTM}', {(CODMTM?.ToLower() == "gme" ? "'C'" : "'E'")}, 'X', {GetKTE(CODMTM)}) END                    
            ");
            qb.Execute();
        }

        private static string GetKTE(string codmtm)
        {
            if (string.IsNullOrWhiteSpace(codmtm))
                return "null";

            switch (codmtm.ToLower())
            {
                case "gemis":
                    return "'01'";
                case "gesis":
                    return "'02'";
                case "getis":
                    return "'03'";
                case "gism":
                    return "'04'";
                case "giss":
                    return "'05'";
                case "gist":
                    return "'06'";
                default:
                    return "null";
            }
        }
    }
}
