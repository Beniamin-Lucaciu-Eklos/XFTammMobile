using System;
using System.Collections.Generic;
using System.Globalization;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MMUEX;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class M_MMUEXDBTest : MdmNonParallelTester
    {
        [Fact]
        public void CreateMissingRowsFromMMU_SingleRow_Ok()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "MMU", "MSE");

                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    var mse = SampleORM.BuildSampleMSE(MdmServiceKind.Gas, uow.Context);
                    mse = SampleORM.CreateSampleMSE(uow);

                    var kpp = CreateSamplePPR(mse.IDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);

                    var sampleUte = UTEDB.Create(SampleORM.BuildSampleUTE(mse.KS, uow.Context, mse.IDN, SampleORM.SampleCODUTE, kpp), uow);

                    var mmu = SampleORM.BuildSampleMMU(uow.Context);
                    mmu.KSE = mse.KSE;
                    mmu.KUT = sampleUte.KUT;
                    mmu = SampleORM.CreateSampleMMU(uow, mmu);

                    var enabledMasterfilesMgmtByCompanyId = new Dictionary<string, List<MdmServiceKind>>()
                    {
                        { (new SINFOKEY() { IDN = mse.IDN }).GetId(uow.Encryptor), new List<MdmServiceKind>() { MdmServiceKind.Gas } }
                    };

                    var affectedRows = M_MMUEXDB.CreateMissingRowsFromMMU(1, enabledMasterfilesMgmtByCompanyId, uow);
                    Assert.Equal(1, affectedRows);

                    var loadedMMMUEX = M_MMUEXDB.Load(mmu, uow);
                    Assert.Equal(mmu.GetId(uow.Encryptor), loadedMMMUEX.GetId(uow.Encryptor));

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
        public void GetMarkedItems_Ok()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "MMU", "MSE");

                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    var mse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                    mse.PRT = "06";
                    mse = SampleORM.CreateSampleMSE(uow, mse);

                    var kpp = CreateSamplePPR(mse.IDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);
                    var sampleUte = UTEDB.Create(SampleORM.BuildSampleUTE(mse.KS, uow.Context, mse.IDN, SampleORM.SampleCODUTE, kpp), uow);

                    var mmu1 = SampleORM.BuildSampleMMU(uow.Context);
                    mmu1.KSE = mse.KSE;
                    mmu1.KUT = sampleUte.KUT;
                    mmu1 = SampleORM.CreateSampleMMU(uow, mmu1);

                    var mmu2 = SampleORM.BuildSampleMMU(uow.Context);
                    mmu2.KSE = mse.KSE;
                    mmu2.KUT = sampleUte.KUT;
                    mmu2 = SampleORM.CreateSampleMMU(uow, mmu2);

                    var enabledMasterfilesMgmtByCompanyId = new Dictionary<string, List<MdmServiceKind>>()
                    {
                        { (new SINFOKEY() { IDN = mse.IDN }).GetId(uow.Encryptor), new List<MdmServiceKind>() { MdmServiceKind.Electric } }
                    };

                    var affectedRows = M_MMUEXDB.CreateMissingRowsFromMMU(2, enabledMasterfilesMgmtByCompanyId, uow);
                    Assert.Equal(2, affectedRows);

                    var numericMarker = long.Parse(SampleORM.SampleMarker);
                    var loadedMMMUEX = M_MMUEXDB.Load(mmu1, uow);
                    Mark(loadedMMMUEX, numericMarker, uow);

                    var markedItems = M_MMUEXDB.GetMarkedItems(numericMarker, uow);
                    Assert.Single(markedItems);
                    Assert.Equal(loadedMMMUEX.GetId(uow.Encryptor), markedItems[0].GetId(uow.Encryptor));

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
        public void MarkNewItemsForEnabledServices_Ok()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "MMU", "MSE");

                    var idn1 = "ZZZ1";
                    var codute1 = "0011223344556688";
                    var kmu1 = "999001";
                    var kse1 = "999001";
                    SampleDto.CreateSampleCompany(idn1, uow);
                    // MSE 1 GAS
                    var mse1 = SampleORM.BuildSampleMSE(MdmServiceKind.Gas, uow.Context, idn: idn1, kse: kse1);
                    mse1 = SampleORM.CreateSampleMSE(uow, MdmServiceKind.Gas, idn: idn1);
                    var kpp1 = CreateSamplePPR(mse1.IDN, MdmServiceKind.Gas, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);
                    var sampleUte1 = UTEDB.Create(SampleORM.BuildSampleUTE(mse1.KS, uow.Context, mse1.IDN, codute1, kpp1), uow);
                    var mmu1 = SampleORM.BuildSampleMMU(uow.Context, mse1.IDN, kmu1, kse1, sampleUte1.KUT, mse1.CODMSE);
                    mmu1.KSE = mse1.KSE;
                    mmu1.KUT = sampleUte1.KUT;
                    mmu1 = SampleORM.CreateSampleMMU(uow, mmu1);
                    var mmu2 = SampleORM.BuildSampleMMU(uow.Context, mse1.IDN, kmu1, kse1, sampleUte1.KUT, mse1.CODMSE, mmu1.UPS);
                    mmu2.KSE = mse1.KSE;
                    mmu2.KUT = sampleUte1.KUT;
                    mmu2 = SampleORM.CreateSampleMMU(uow, mmu2);

                    var idn2 = "ZZZ2";
                    var codute2 = "1011223344556688";
                    var codute3 = "2011223344556688";
                    var codute4 = "3011223344556688";
                    var kmu2 = "999002";
                    var kmu3 = "999003";
                    var kse2 = "999002";
                    var kse3 = "999003";
                    var kse4 = "999004";
                    SampleDto.CreateSampleCompany(idn2, uow);
                    // MSE 2 ELECTRIC
                    var mse2 = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, idn: idn2, kse: kse2);
                    mse2 = SampleORM.CreateSampleMSE(uow, MdmServiceKind.Electric, idn: idn2);
                    var kpp2 = CreateSamplePPR(mse2.IDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);
                    var sampleUte2 = UTEDB.Create(SampleORM.BuildSampleUTE(mse2.KS, uow.Context, mse2.IDN, codute2, kpp2), uow);
                    var mmu3 = SampleORM.BuildSampleMMU(uow.Context, mse2.IDN, kmu2, kse2, sampleUte2.KUT, mse2.CODMSE);
                    mmu3.KSE = mse2.KSE;
                    mmu3.KUT = sampleUte2.KUT;
                    mmu3 = SampleORM.CreateSampleMMU(uow, mmu3);
                    // MSE 3 GAS
                    var mse3 = SampleORM.BuildSampleMSE(MdmServiceKind.Gas, uow.Context, idn: idn2, kse: kse3);
                    mse3 = SampleORM.CreateSampleMSE(uow, MdmServiceKind.Gas, idn: idn2);
                    var kpp3 = CreateSamplePPR(mse3.IDN, MdmServiceKind.Gas, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);
                    var sampleUte3 = UTEDB.Create(SampleORM.BuildSampleUTE(mse3.KS, uow.Context, mse3.IDN, codute3, kpp3), uow);
                    var mmu4 = SampleORM.BuildSampleMMU(uow.Context, mse3.IDN, kmu2, kse3, sampleUte3.KUT, mmu3.CODMSE, mmu3.UPS);
                    mmu4.KSE = mse3.KSE;
                    mmu4.KUT = sampleUte3.KUT;
                    mmu4 = SampleORM.CreateSampleMMU(uow, mmu4);
                    // MSE 4 WATER
                    var mse4 = SampleORM.BuildSampleMSE(MdmServiceKind.Water, uow.Context, idn: idn2, kse: kse4);
                    mse4 = SampleORM.CreateSampleMSE(uow, MdmServiceKind.Water, idn: idn2);
                    var kpp4 = CreateSamplePPR(mse4.IDN, MdmServiceKind.Water, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);
                    var sampleUte4 = UTEDB.Create(SampleORM.BuildSampleUTE(mse4.KS, uow.Context, mse4.IDN, codute4, kpp4), uow);
                    var mmu5 = SampleORM.BuildSampleMMU(uow.Context, mse4.IDN, kmu3, kse4, sampleUte4.KUT, mmu4.CODMSE, mmu4.UPS);
                    mmu5.KSE = mse4.KSE;
                    mmu5.KUT = sampleUte4.KUT;
                    mmu5 = SampleORM.CreateSampleMMU(uow, mmu5);

                    var enabledMasterfilesMgmtByCompanyId = new Dictionary<string, List<MdmServiceKind>>()
                    {
                        { (new SINFOKEY() { IDN = mse1.IDN }).GetId(uow.Encryptor), new List<MdmServiceKind>() { MdmServiceKind.Gas } },
                        { (new SINFOKEY() { IDN = mse2.IDN }).GetId(uow.Encryptor), new List<MdmServiceKind>() { MdmServiceKind.Water, MdmServiceKind.Electric } },
                    };

                    // Only items of enabled services are considered
                    var affectedRows = M_MMUEXDB.CreateMissingRowsFromMMU(100, enabledMasterfilesMgmtByCompanyId, uow);
                    Assert.Equal(4, affectedRows);

                    var dbmmu1 = M_MMUEXDB.Load(mmu1, uow);
                    Assert.NotNull(dbmmu1);
                    var dbmmu2 = M_MMUEXDB.Load(mmu2, uow);
                    Assert.NotNull(dbmmu2);
                    var dbmmu3 = M_MMUEXDB.Load(mmu3, uow);
                    Assert.NotNull(dbmmu3);
                    var dbmmu5 = M_MMUEXDB.Load(mmu5, uow);
                    Assert.NotNull(dbmmu5);

                    // MMU 1, 3, and 5 UPD is updated to avoid the marking
                    var forcedMMMUEX = M_MMUEXDB.Load(mmu2, uow);
                    ForceUPDToRecentValue(forcedMMMUEX, uow);

                    var numericMarker = long.Parse(SampleORM.SampleMarker);

                    // update the enabled services for IDN2 so that not all MMU are considered
                    enabledMasterfilesMgmtByCompanyId = new Dictionary<string, List<MdmServiceKind>>()
                    {
                        { (new SINFOKEY() { IDN = mse1.IDN }).GetId(uow.Encryptor), new List<MdmServiceKind>() { MdmServiceKind.Gas } },
                        { (new SINFOKEY() { IDN = mse2.IDN }).GetId(uow.Encryptor), new List<MdmServiceKind>() { MdmServiceKind.Electric } },
                    };

                    var markedItemsCount = M_MMUEXDB.MarkNewItems(numericMarker, 100, 24, enabledMasterfilesMgmtByCompanyId, uow);
                    Assert.Equal(2, markedItemsCount);

                    var markedMMMUEX = M_MMUEXDB.Load(mmu1, uow);
                    Assert.Equal(mmu1.GetId(uow.Encryptor), markedMMMUEX.GetId(uow.Encryptor));
                    Assert.Equal(numericMarker, markedMMMUEX.PTAG);

                    markedMMMUEX = M_MMUEXDB.Load(mmu3, uow);
                    Assert.Equal(mmu3.GetId(uow.Encryptor), markedMMMUEX.GetId(uow.Encryptor));
                    Assert.Equal(numericMarker, markedMMMUEX.PTAG);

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
        public void MarkNewItems_Unmark_Ok()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "MMU", "MSE");

                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    var mse = SampleORM.BuildSampleMSE(MdmServiceKind.Gas, uow.Context);
                    mse = SampleORM.CreateSampleMSE(uow);

                    var kpp = CreateSamplePPR(mse.IDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);

                    var sampleUte = UTEDB.Create(SampleORM.BuildSampleUTE(mse.KS, uow.Context, mse.IDN, SampleORM.SampleCODUTE, kpp), uow);

                    var mmu1 = SampleORM.BuildSampleMMU(uow.Context);
                    mmu1.KSE = mse.KSE;
                    mmu1.KUT = sampleUte.KUT;
                    mmu1 = SampleORM.CreateSampleMMU(uow, mmu1);

                    var mmu2 = SampleORM.BuildSampleMMU(uow.Context);
                    mmu2.KSE = mse.KSE;
                    mmu2.KUT = sampleUte.KUT;
                    mmu2 = SampleORM.CreateSampleMMU(uow, mmu2);

                    var enabledMasterfilesMgmtByCompanyId = new Dictionary<string, List<MdmServiceKind>>()
                    {
                        { (new SINFOKEY() { IDN = mse.IDN }).GetId(uow.Encryptor), new List<MdmServiceKind>() { MdmServiceKind.Gas } }
                    };

                    var affectedRows = M_MMUEXDB.CreateMissingRowsFromMMU(2, enabledMasterfilesMgmtByCompanyId, uow);
                    Assert.Equal(2, affectedRows);

                    var forcedMMMUEX = M_MMUEXDB.Load(mmu1, uow);
                    ForceUPDToRecentValue(forcedMMMUEX, uow);

                    var numericMarker = long.Parse(SampleORM.SampleMarker);

                    var markedItemsCount = M_MMUEXDB.MarkNewItems(numericMarker, 2, 24, enabledMasterfilesMgmtByCompanyId, uow);
                    Assert.Equal(1, markedItemsCount);

                    var markedMMMUEX = M_MMUEXDB.Load(mmu2, uow);
                    Assert.Equal(mmu2.GetId(uow.Encryptor), markedMMMUEX.GetId(uow.Encryptor));
                    Assert.Equal(numericMarker, markedMMMUEX.PTAG);

                    var unmarkedMMMUEX = M_MMUEXDB.Load(mmu1, uow);
                    Assert.Null(unmarkedMMMUEX.PTAG);

                    var unmarkedItemsCount = M_MMUEXDB.Unmark(numericMarker, uow);
                    Assert.Equal(1, unmarkedItemsCount);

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
        public void Unmark_UnmarkForCleanup_Ok()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "MMU", "MSE");

                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    var mse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                    mse = SampleORM.CreateSampleMSE(uow, mse);

                    var kpp = CreateSamplePPR(mse.IDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);
                    var sampleUte = UTEDB.Create(SampleORM.BuildSampleUTE(mse.KS, uow.Context, mse.IDN, SampleORM.SampleCODUTE, kpp), uow);

                    var mmu1 = SampleORM.BuildSampleMMU(uow.Context);
                    mmu1.KSE = mse.KSE;
                    mmu1.KUT = sampleUte.KUT;
                    mmu1 = SampleORM.CreateSampleMMU(uow, mmu1);

                    var mmu2 = SampleORM.BuildSampleMMU(uow.Context);
                    mmu2.KSE = mse.KSE;
                    mmu2.KUT = sampleUte.KUT;
                    mmu2 = SampleORM.CreateSampleMMU(uow, mmu2);

                    var enabledMasterfilesMgmtByCompanyId = new Dictionary<string, List<MdmServiceKind>>()
                    {
                        { (new SINFOKEY() { IDN = mse.IDN }).GetId(uow.Encryptor), new List<MdmServiceKind>() { MdmServiceKind.Electric } }
                    };

                    var affectedRows = M_MMUEXDB.CreateMissingRowsFromMMU(2, enabledMasterfilesMgmtByCompanyId, uow);
                    Assert.Equal(2, affectedRows);

                    var mmmuexForVeryOldMarking = M_MMUEXDB.Load(mmu1, uow);
                    var veryOldMarker = long.Parse(DateTime.Now.AddYears(-100).ToString("yyyyMMddHHmmss"));
                    Mark(mmmuexForVeryOldMarking, veryOldMarker, uow);

                    var numericMarker = long.Parse(SampleORM.SampleMarker);
                    var mmmuexForRecentMarking = M_MMUEXDB.Load(mmu2, uow);
                    Mark(mmmuexForRecentMarking, numericMarker, uow);

                    var unmarkedItemsCount = M_MMUEXDB.Unmark(numericMarker, uow);
                    Assert.Equal(1, unmarkedItemsCount);

                    unmarkedItemsCount = M_MMUEXDB.UnmarkForCleanup(numericMarker, uow);
                    Assert.Equal(1, unmarkedItemsCount);

                    unmarkedItemsCount = M_MMUEXDB.UnmarkForCleanup(numericMarker, uow);
                    Assert.Equal(0, unmarkedItemsCount);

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
        public void UpdateDataChange_Ok()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "MMU", "MSE");

                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    var mse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                    mse = SampleORM.CreateSampleMSE(uow, mse);

                    var kpp = CreateSamplePPR(mse.IDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);
                    var sampleUte = UTEDB.Create(SampleORM.BuildSampleUTE(mse.KS, uow.Context, mse.IDN, SampleORM.SampleCODUTE, kpp), uow);

                    var mmu1 = SampleORM.BuildSampleMMU(uow.Context);
                    mmu1.KSE = mse.KSE;
                    mmu1.KUT = sampleUte.KUT;
                    mmu1 = SampleORM.CreateSampleMMU(uow, mmu1);

                    var mmu2 = SampleORM.BuildSampleMMU(uow.Context);
                    mmu2.KSE = mse.KSE;
                    mmu2.KUT = sampleUte.KUT;
                    mmu2 = SampleORM.CreateSampleMMU(uow, mmu2);

                    var enabledMasterfilesMgmtByCompanyId = new Dictionary<string, List<MdmServiceKind>>()
                    {
                        { (new SINFOKEY() { IDN = mse.IDN }).GetId(uow.Encryptor), new List<MdmServiceKind>() { MdmServiceKind.Electric } }
                    };

                    var affectedRows = M_MMUEXDB.CreateMissingRowsFromMMU(2, enabledMasterfilesMgmtByCompanyId, uow);
                    Assert.Equal(2, affectedRows);

                    var mmmuex1 = M_MMUEXDB.Load(mmu1, uow);
                    var mmmuex2 = M_MMUEXDB.Load(mmu2, uow);

                    var vcheckStr1 = "Changes for mmmuex1";
                    mmmuex1.VCHECK = vcheckStr1;
                    mmmuex2.VCHECK = "just another string";

                    string updateDate = DateTime.Now.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);
                    var updatedItemsCount = M_MMUEXDB.UpdateDataChange(new List<M_MMUEX>() { mmmuex1, mmmuex2 }, updateDate, uow);
                    Assert.Equal(2, updatedItemsCount);

                    var mmmuex1AfterUpdate = M_MMUEXDB.Load(mmu1, uow);
                    Assert.Equal(vcheckStr1, mmmuex1AfterUpdate.VCHECK);

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        private void Mark(M_MMUEX m_mmuex, long marker, MdmV1UnitOfWork uow)
        {
            ITrnQueryBuilder qb = uow.CreateQueryBuilder();
            MMUKEY keyMMMUEX = TrnModelKey.FromId<MMUKEY>(m_mmuex.GetId(uow.Context.Encryptor), uow.Context.Encryptor);
            qb.Append($"update M_MMUEX set PTAG = {marker} where 1=1 ");
            qb.AddFilterClause(keyMMMUEX);
            qb.Execute();
        }

        private void ForceUPDToRecentValue(M_MMUEX m_mmuex, MdmV1UnitOfWork uow)
        {
            ITrnQueryBuilder qb = uow.CreateQueryBuilder();
            MMUKEY keyMMMUEX = TrnModelKey.FromId<MMUKEY>(m_mmuex.GetId(uow.Context.Encryptor), uow.Context.Encryptor);

            var dtNow = DateTime.Now.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);
            qb.Append($"update M_MMUEX set UPD = {long.Parse(dtNow)} where 1=1 ");
            qb.AddFilterClause(keyMMMUEX);
            qb.Execute();
        }
    }
}
