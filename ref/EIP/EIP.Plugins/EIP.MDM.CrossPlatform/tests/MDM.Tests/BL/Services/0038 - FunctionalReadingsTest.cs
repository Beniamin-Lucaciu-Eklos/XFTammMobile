using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.WebApi.Query;
using Terranova.WebApi.Query.V1;
using TUFramework.TerranovaORM;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class FunctionalReadingsTests : MdmNonParallelTester
    {
        [Fact(DisplayName = "0038 - #1: Reading with the year of the sampling date equal to 1970")]
        public async Task ReadingsPastDateAsync()
        {
            using var uow = DependencyResolverV1.GetReadingsV1UnitOfWork(TestContext);

            await uow.TransactionalAsync(async inTransaction =>
            {
                inTransaction.Cancel = true;

                CleanUpDbTables(uow, "SINFO", "MSE", "MMU", "UTE", "M_EREAR", "M_EREA", "M_IREA", "M_IREAR", "M_IREAP", "M_IREAPH", "M_IREA", "M_IREAT", "M_IREATH");

                var service = uow.ReadingV1Service;
                var alarmService = new AlarmSettingsV1Service() { UnitOfWork = uow };

                var measurementAlarmSettings = GetCompaniesMeasurementAlarmSettings(uow);
                measurementAlarmSettings.LoadIfNecessary(alarmService);

                var dataSet = SampleDto.BuildSampleInternalReadingRawDataSet(uow, 4);

                dataSet[0].Timestamp = dataSet[0].Timestamp.Value.AddYears(1970 - dataSet[0].Timestamp.Value.Year);
                dataSet[1].Timestamp = dataSet[1].Timestamp.Value.AddYears(1970 - dataSet[1].Timestamp.Value.Year);

                service.CreateForDataSet(
                    dataSet,
                    MdmExternalDataSource.Hes,
                    new TrnUploadDataSettings() { RequestId = null });

                await service.ImportNewItemsAsync(1000, 100, CancellationToken.None)
                    .ConfigureAwait(false);
                await service.WorkFlowElaboratedManagerAsync(1000, 100, measurementAlarmSettings, CancellationToken.None)
                    .ConfigureAwait(false);

                // Past reading
                var qb = uow.CreateQueryBuilder();
                qb.Append(@"select count(*) from M_IREAR");
                Assert.True(qb.QuerySingle<int>() == 2, "Unexpected number of rows in M_IREAR (expected: 1)");

                // Valid Reading
                qb = uow.CreateQueryBuilder();
                qb.Append(@"select count(*) from M_IREA");
                Assert.True(qb.QuerySingle<int>() == 2, "Unexpected number of rows in M_IREA (expected: 1)");

                qb = uow.CreateQueryBuilder();
                qb.Append(@"select count(*) from M_IREAPH");
                Assert.True(qb.QuerySingle<int>() == 12, "Unexpected number of rows in M_IREARPH (expected: 6)");

                qb = uow.CreateQueryBuilder();
                qb.Append(@"select count(*) from M_IREAP");
                Assert.True(qb.QuerySingle<int>() == 0, "Unexpected number of rows in M_IREAP (expected: 0)");

                qb = uow.CreateQueryBuilder();
                qb.Append($@"select * from M_IREAR order by DTCL desc");
                var mirearItems = qb.Search<M_IREAR>();
                var mirear = mirearItems.First();
                var originalItem = dataSet[0];
                Assert.Equal(SampleORM.SampleIDN, mirear.IDN);
                Assert.Equal(SampleORM.SampleKSE, mirear.KSE);
                Assert.Equal(originalItem.Timestamp, mirear.DTCL);
                Assert.Equal(originalItem.Origin, mirear.TSRC);
                Assert.Equal(originalItem.PhysicalQuantity.Value, mirear.TYPL);
                Assert.Equal(originalItem.ReadingType, mirear.TLE);
                Assert.Equal(originalItem.Source, mirear.RSRC);
                Assert.Equal(originalItem.ValidationDetail, mirear.FVALD);
                Assert.Equal(originalItem.ValidationStatus, mirear.FVAL);
                Assert.Equal(originalItem.Value, mirear.VTOT);
                Assert.Equal(originalItem.ValueRate1, mirear.VR1);
                Assert.Equal(originalItem.ValueRate2, mirear.VR2);
                Assert.Equal(originalItem.ValueRate3, mirear.VR3);
                Assert.Equal(originalItem.ValueRate4, mirear.VR4);
                Assert.Equal(originalItem.ValueRate5, mirear.VR5);
                Assert.Equal(originalItem.ValueRate6, mirear.VR6);

                qb = uow.CreateQueryBuilder();
                qb.Append($@"select * from M_IREA order by DTCL desc");
                var mireaItems = qb.Search<M_IREA>();
                var mirea = mireaItems.First();
                var originalItem2 = dataSet[2];
                Assert.Equal(SampleORM.SampleIDN, mirea.IDN);
                Assert.Equal(SampleORM.SampleKSE, mirea.KSE);
                Assert.Equal(originalItem2.Timestamp, mirea.DTCL);
                Assert.Equal(originalItem2.Origin, mirea.TSRC);
                Assert.Equal(originalItem2.PhysicalQuantity.Value, mirea.TYPL);
                Assert.Equal(originalItem2.ReadingType, mirea.TLE);
                Assert.Equal(originalItem2.Source, mirea.RSRC);
                Assert.Equal(originalItem2.ValidationDetail, mirea.FVALD);
                Assert.Equal(originalItem2.ValidationStatus, mirea.FVAL);
                Assert.Equal(originalItem2.Value, mirea.VTOT);
                Assert.Equal(originalItem2.ValueRate1, mirea.VR1);
                Assert.Equal(originalItem2.ValueRate2, mirea.VR2);
                Assert.Equal(originalItem2.ValueRate3, mirea.VR3);
                Assert.Equal(originalItem2.ValueRate4, mirea.VR4);
                Assert.Equal(originalItem2.ValueRate5, mirea.VR5);
                Assert.Equal(originalItem2.ValueRate6, mirea.VR6);

                // DELETION OF M_IREAR rows with DTIM older than DefaultReadingHistoryCleanupDays
                // Test deletetion of only the rows with DTP older than DefaultReadingHistoryCleanupDays.
                // Must not delete rows with older DTCL
                qb.Append($@"update top(1) M_IREAR set DTIM = @OLDDT;
                            update M_IREAR set DTCL = @OLDEST");
                qb.AddParam("@OLDDT", DateTime.Now.AddDays(-(MeasurementsVirtualServiceConfiguration.DefaultReadingHistoryCleanupDays + 1)), StringDateMode.yyyyMMddHHmm);
                qb.AddParam("@OLDEST", DateTime.Now.AddDays(-(365 + 1)), StringDateMode.yyyyMMddHHmm);
                var nRowsAffected = qb.Execute();

                await service.WorkFlowElaboratedManager_PerfomCleanupReadingHistoryItemsAsync(1000, 100, MeasurementsVirtualServiceConfiguration.DefaultReadingHistoryCleanupDays, CancellationToken.None);
                qb = uow.CreateQueryBuilder();
                qb.Append(@"select count(*) from M_IREAR");
                Assert.True(qb.QuerySingle<int>() == 1, "Unexpected number of rows in M_IREAR (expected: 1)");
            });
        }

        private static MeasurementAlarmSettingsHelperV1 GetCompaniesMeasurementAlarmSettings(IMdmUnitOfWork uow)
        {
            return new MeasurementAlarmSettingsHelperV1(
                () => uow.Framework.SearchCompanies(false, new CompanyV1Filters(), new TrnSearchSettingsV1()),
                (companyId, settingsService) => settingsService.LoadMeasurementAlarmElectricSettings(companyId),
                (companyId) => TrnModelKey.FromId<SINFOKEY>(companyId, uow.Encryptor).IDN);
        }
    }
}
