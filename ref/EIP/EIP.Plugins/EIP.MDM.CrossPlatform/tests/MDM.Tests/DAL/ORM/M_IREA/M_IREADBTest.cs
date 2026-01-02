using DBEnum;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using TUFramework.TerranovaORM;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class M_IREADBTest : MdmNonParallelTester
    {
        private static List<MdmReadingMeasureType> ExpectedReadingTypesElectric = new List<MdmReadingMeasureType>()
            {
                MdmReadingMeasureType.Tot_EnActive_Exc,
                MdmReadingMeasureType.Tot_EnActive_Wit,
                MdmReadingMeasureType.Tot_IndReactiveEn_Exc,
                MdmReadingMeasureType.Tot_IndReactiveEn_Wit,
                MdmReadingMeasureType.Tot_CapReactiveEn_Exc,
                MdmReadingMeasureType.Tot_CapReactiveEn_Wit,
                MdmReadingMeasureType.PeakPower_Active_Exc,
                MdmReadingMeasureType.PeakPower_Active_Wit,
                MdmReadingMeasureType.PeakPower_IndReactive_Exc,
                MdmReadingMeasureType.PeakPower_IndReactive_Wit,
                MdmReadingMeasureType.PeakPower_CapReactive_Exc,
                MdmReadingMeasureType.PeakPower_CapReactive_Wit,
                MdmReadingMeasureType.PeakPower_Average_Active_Exc,
                MdmReadingMeasureType.PeakPower_Average_Active_Wit
            };
        private static List<MdmReadingMeasureType> ExpectedReadingTypesWater = new List<MdmReadingMeasureType>()
            {
                MdmReadingMeasureType.MaxFlow_Measured,
                MdmReadingMeasureType.MinFlow_Measured,
                MdmReadingMeasureType.Tot_Volume_Measured,
                MdmReadingMeasureType.Tot_VolumeInError_Measured,
                MdmReadingMeasureType.Tot_VolumeBackflow_Measured,
                MdmReadingMeasureType.Environment_Temperature,
                MdmReadingMeasureType.Flow_Measured
            };
        private static List<MdmReadingMeasureType> ExpectedReadingTypesGas = new List<MdmReadingMeasureType>()
            {
                MdmReadingMeasureType.InstantaneousPressure,
                MdmReadingMeasureType.InstantaneousTemperature,
                MdmReadingMeasureType.MaxFlow_Measured,
                MdmReadingMeasureType.MinFlow_Measured,
                MdmReadingMeasureType.MaxFlow_Corrected,
                MdmReadingMeasureType.MinFlow_Corrected,
                MdmReadingMeasureType.Tot_Volume_Measured,
                MdmReadingMeasureType.Tot_VolumeInError_Measured,
                MdmReadingMeasureType.Tot_Volume_Corrected,
                MdmReadingMeasureType.Tot_VolumeInError_Corrected
            };

        [Fact(DisplayName = "M_IREADB.UpdateSentAndReturnAffectedRowsCount and M_IREADB.LoadBy commented. Waiting for implementation of MMU table")]
        public void TestSaveLoadUpdateDeleteM_IREA()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    M_IREA m_let = SampleORM.BuildSampleM_IREA(SampleORM.SampleKSE);

                    if (!NotNullAndEquals(m_let, M_IREADB.Create(m_let, uow)))
                        throw new InvalidOperationException("Create M_IREA failed!");

                    //if (M_LETDB.UpdateSentAndReturnAffectedRowsCount(m_let.IDN, MdmServiceKind.Gas, new List<string>() { "SMGR034017281225" }, m_let.DTCL, false, uow) != 1)
                    //    throw new InvalidOperationException("Update M_IREA SENT failed");

                    if (!NotNullAndEquals(m_let, M_IREADB.Load(m_let, uow)))
                        throw new InvalidOperationException("M_IREA is not equal to M_IREA in DB");

                    //if (M_LETDB.LoadBy(m_let.IDN, MdmServiceKind.Gas, MdmConstants.Tol, m_let.DTCL, true, uow).Count == 0)
                    //    throw new InvalidOperationException("M_IREA is not equal to M_IREA in DB");

                    if (M_IREADB.Delete(m_let, uow) != 1)
                        throw new InvalidOperationException("Delete M_IREA failed");

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void TestSearchForTerranovaReadings()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
            {
                var qb = uow.CreateQueryBuilder();

                var updateQuery = uow.Context.Data.Settings.DatabaseKind switch
                {
                    TrnDatabaseKind.SqlServer => "update top(10) M_IREA set DTCL = '202201010000', FSTPV = 'K'",
                    TrnDatabaseKind.Oracle => "update M_IREA set DTCL = '202201010000', FSTPV = 'K' where rownum<=10",
                    _ => throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}")
                };
                qb.Append(updateQuery);
                qb.Execute();

              var ireaList =  M_IREADB.SearchForTerranovaReadings(Abstractions.MdmServiceKind.Electric, null, null, null,
                    new CrossPlatform.Core.Abstractions.Data.TrnDateTimeFilter(new DateTime(2022, 1, 1, 1, 1, 0)), 1000, uow);
                Assert.Equal(10, ireaList.Count);
                inTransaction.Cancel = true;
            });                
            }
        }
        [Fact]
        public void TestBulkCreateM_IREA()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var sample_m_irea = SampleORM.BuildSampleM_IREA(SampleORM.SampleKSE);

                    var m_ireas = new System.Collections.Generic.List<M_IREA_INSERT>();

                    for (int i = 0; i < 10; i++)
                    {
                        var key = BuildM_IREAKEY(sample_m_irea);
                        key.DTCL = DateTime.Now.AddDays(-i);

                        var m_irea_bulk_insert = BuildM_IREA_BULK_INSERT(key, sample_m_irea);

                        m_ireas.Add(m_irea_bulk_insert);
                    }

                    var createdRowsCount = M_IREADB.BulkCreate(m_ireas, uow);

                    if (createdRowsCount != m_ireas.Count)
                        throw new InvalidOperationException("M_IREA bulk create failed!");

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        [Fact]
        public void TestGetReadingTypeM_IREA()
        {
            var measureTypes = M_IREADB.GetReadingTypeList(MdmServiceKind.Electric);
            Assert.Equal(ExpectedReadingTypesElectric.Count, measureTypes.Value.Count);
            Assert.True(measureTypes.Value.TrueForAll(x => ExpectedReadingTypesElectric.Contains(x)));

            measureTypes = M_IREADB.GetReadingTypeList(MdmServiceKind.Water);
            Assert.Equal(ExpectedReadingTypesWater.Count, measureTypes.Value.Count);
            Assert.True(measureTypes.Value.TrueForAll(x => ExpectedReadingTypesWater.Contains(x)));

            measureTypes = M_IREADB.GetReadingTypeList(MdmServiceKind.Gas);
            Assert.Equal(ExpectedReadingTypesGas.Count, measureTypes.Value.Count);
            Assert.True(measureTypes.Value.TrueForAll(x => ExpectedReadingTypesGas.Contains(x)));

            measureTypes = M_IREADB.GetReadingTypeList(MdmServiceKind.FineParticles);
            Assert.NotNull(measureTypes);
            Assert.NotNull(measureTypes.Value);
            Assert.Empty(measureTypes.Value);
        }

        [Fact]
        public void TestReadingTypeFilterOnSearch()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "UTE", "MMU", "MSE", "M_IREA");

                    var m_ireas = new List<M_IREA_INSERT>();

                    var allReadingTypeDBValues = DBEnum<MdmReadingMeasureType>.GetDBValues();
                    var expectedReadingTypes = new Dictionary<MdmServiceKind, List<MdmReadingMeasureType>>()
                    {
                        { MdmServiceKind.Electric, ExpectedReadingTypesElectric },
                        { MdmServiceKind.Gas, ExpectedReadingTypesGas },
                        { MdmServiceKind.Water, ExpectedReadingTypesWater },
                        { MdmServiceKind.Cathodic, new List<MdmReadingMeasureType>() },
                    };

                    SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO());

                    var now = DateTime.Now;
                    var nItem = 0;
                    foreach (var service in expectedReadingTypes.Keys)
                    {
                        var ute = UTEDB.Create(SampleORM.BuildSampleUTE(service, uow.Context, codute: $"{nItem}"), uow);

                        var sampleMse = SampleORM.BuildSampleMSE(service, uow.Context);
                        sampleMse.IDN = ute.IDN;
                        var mse = MSEDB.Create(sampleMse, uow);

                        var sampleMmu = SampleORM.BuildSampleMMU(uow.Context, kmu: $"{nItem}");
                        sampleMmu.IDN = mse.IDN;
                        sampleMmu.KSE = mse.KSE;
                        sampleMmu.KUT = ute.KUT;
                        var mmu = MMUDB.Create(sampleMmu, uow);

                        foreach (var dbVal in allReadingTypeDBValues)
                        {
                            var readingType = DBEnum<MdmReadingMeasureType>.ParseDBValue(dbVal);
                            var mirea = SampleORM.BuildSampleM_IREA(mmu.KSE);

                            mirea.DTCL = now;
                            mirea.IDN = mmu.IDN;
                            mirea.KSE = mmu.KSE;
                            mirea.TLE = mirea.TLE;
                            mirea.TYPL = readingType;

                            var m_irea_bulk_insert = BuildM_IREA_BULK_INSERT(mirea, mirea);
                            m_ireas.Add(m_irea_bulk_insert);
                        }

                        nItem++;
                    }

                    var createdRowsCount = M_IREADB.BulkCreate(m_ireas, uow);
                    if (createdRowsCount != m_ireas.Count)
                        throw new InvalidOperationException("M_IREA bulk create failed!");

                    foreach (var service in expectedReadingTypes.Keys)
                    {
                        var searchRes = M_IREADB.Search(service, null, null, new TrnStringArrayFilter(), new TrnStringFilter(), new TrnStringArrayFilter(), new TrnStringArrayFilter(), new TrnStringArrayFilter(), new TrnStringArrayFilter(), new TrnEnumArrayFilter<MdmReadingMeasureType>(), new TrnDateTimeFilter(), new TrnEnumArrayFilter<MdmReadingType>(), new TrnEnumArrayFilter<MdmExternalDataSource>(), new TrnEnumArrayFilter<MdmReadingValidity>(), new TrnEnumArrayFilter<MdmReadingOrigin>(), new TrnEnumArrayFilter<MdmSizeClassKind>(), new TrnEnumArrayFilter<MdmDeviceStatusKind>(), 1000, uow);

                        if (expectedReadingTypes[service].IsNullOrEmpty())
                            Assert.Equal(allReadingTypeDBValues.Count, searchRes.Count);
                        else
                        {
                            Assert.Equal(expectedReadingTypes[service].Count, searchRes.Count);
                            Assert.True(searchRes.TrueForAll(x => expectedReadingTypes[service].Contains(x.TYPL)));
                        }
                    }

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        private bool NotNullAndEquals(M_IREA mLetA, M_IREA mLetB)
        {
            return mLetA != null && mLetB != null
                && mLetA.IDN.Equals(mLetB.IDN)
                && mLetA.KSE.Equals(mLetB.KSE)
                && mLetA.FVAL.Equals(mLetB.FVAL)
                && mLetA.FVALD.Equals(mLetB.FVALD)
                && mLetA.TLE.Equals(mLetB.TLE)
                && mLetA.RSRC.Equals(mLetB.RSRC)
                && mLetA.TYPL.Equals(mLetB.TYPL)
                && mLetA.VR1.Equals(mLetB.VR1)
                && mLetA.VR2.Equals(mLetB.VR2)
                && mLetA.VR3.Equals(mLetB.VR3)
                && mLetA.VR4.Equals(mLetB.VR4)
                && mLetA.VR5.Equals(mLetB.VR5)
                && mLetA.VR6.Equals(mLetB.VR6)
                && mLetA.DTCL.GetDbValue(StringDateMode.yyyyMMddHHmm).Equals(mLetB.DTCL.GetDbValue(StringDateMode.yyyyMMddHHmm))
                && mLetA.DTE.GetDbValue(StringDateMode.yyyyMMddHHmm).Equals(mLetB.DTE.GetDbValue(StringDateMode.yyyyMMddHHmm));
        }

        private M_IREAKEY BuildM_IREAKEY(M_IREA m_irea)
        {
            return new M_IREAKEY
            {
                DTCL = m_irea.DTCL,
                IDN = m_irea.IDN,
                KSE = m_irea.KSE,
                TLE = m_irea.TLE,
                TYPL = m_irea.TYPL
            };
        }

        private M_IREA_INSERT BuildM_IREA_BULK_INSERT(M_IREAKEY m_ireaKey, M_IREA m_irea)
        {
            return new M_IREA_INSERT
            {
                Key = m_ireaKey,
                
                Dte = m_irea.DTE,
                Fval = m_irea.FVAL,
                Fvald = m_irea.FVALD,
                Rsrc = m_irea.RSRC,
                Vtot = m_irea.VTOT,
                Vr1 = m_irea.VR1,
                Vr2 = m_irea.VR2,
                Vr3 = m_irea.VR3,
                Vr4 = m_irea.VR4,
                Vr5 = m_irea.VR5,
                Vr6 = m_irea.VR6,
            };
        }
    }
}