using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class MSEDBTest : MdmNonParallelTester
    {
        [Fact]
        public void TestMSEMeterCreateLoadSearchUpdateDelete()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    MSE mse = SampleORM.BuildSampleMSE(MdmServiceKind.Gas, uow.Context);
                    mse.KSE = null;
                    mse.TYP = null; //MSE.TYP := Meter

                    MSE mseCreated = MSEDB.Create(mse, uow);
                    mse.KSE = mseCreated.KSE;
                    if (!NotNullAndEquals(mse, mseCreated))
                        throw new InvalidOperationException("Create MMU failed!");

                    UTE ute = SampleORM.BuildSampleUTE(MdmServiceKind.Gas, uow.Context);
                    ute.KUT = null;
                    ute = UTEDB.Create(ute, uow);

                    MMU mmu = SampleORM.BuildSampleMMU(uow.Context);
                    mmu.IDN = ute.IDN;
                    mmu.KMU = null;
                    mmu.KUT = ute.KUT;
                    mmu.KSE = mse.KSE;
                    mmu = MMUDB.Create(mmu, uow);

                    if (!NotNullAndEquals(mse, MSEDB.Load(mse, uow)))
                        throw new InvalidOperationException("Load MMU failed!");

                    if (!NotNullAndEquals(mse, MSEDB.LoadWarehouseDevice(mse, uow)))
                        throw new InvalidOperationException("Load MMUEx WarehouseDevice failed!");

                    if (!NotNullAndEquals(mse, MSEDB.LoadWarehouseMeter(mse, uow)))
                        throw new InvalidOperationException("Load MMUEx WarehouseMeter failed!");

                    if (!NotNullAndEquals(ute, mmu, mse, MSEDB.LoadRegisteredMeter(mse, uow)))
                        throw new InvalidOperationException("Load MMUEx RegisteredMeter failed!");

                    if (!NotNullAndEquals(mse, MSEDB.Search(new TrnModelKeyArrayFilter<MSEKEY>(mse, uow.Encryptor), null, null, 0, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search MMU failed!");

                    if (!NotNullAndEquals(mse, MSEDB.SearchforWarehouseDevice(mse.KS, new TrnModelKeyArrayFilter<MSEKEY>(mse, uow.Encryptor), null, null, null, null, null, null, null, 100, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search MMUEx WarehouseDevice failed!");

                    if (!NotNullAndEquals(mse, MSEDB.SearchforWarehouseMeter(mse.KS, new TrnModelKeyArrayFilter<MSEKEY>(mse, uow.Encryptor), null, null, null, null, null, null, null, null, null, null, null, null, null, null, 100, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search MMUEx WarehouseMeter failed!");

                    if (!NotNullAndEquals(ute, mmu, mse, MSEDB.SearchforRegisteredMeter(mse.KS, new TrnModelKeyArrayFilter<MSEKEY>(mse, uow.Encryptor), null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 100, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search MMUEx RegisteredMeter failed!");

                    mse.IDTLT = null;
                    if (!NotNullAndEquals(mse, MSEDB.Update(mse, uow)))
                        throw new InvalidOperationException("Update MMU failed!");

                    if (MSEDB.Delete(mse, uow) != 1)
                        throw new InvalidOperationException("Delete MMU failed");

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
        public void TestMSEMeterSearchFilterIsInstalledMeter()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    MSE mse = SampleORM.BuildSampleMSE(MdmServiceKind.Gas, uow.Context);
                    mse.KSE = null;
                    mse.TYP = null; //MSE.TYP := Meter

                    MSE mseCreated = MSEDB.Create(mse, uow);
                    mse.KSE = mseCreated.KSE;
                    if (!NotNullAndEquals(mse, mseCreated))
                        throw new InvalidOperationException("Create MMU failed!");

                    if (!NotNullAndEquals(mse, MSEDB.Load(mse, uow)))
                        throw new InvalidOperationException("Load MMU failed!");

                    UTE uteFake = new UTE() { IDN = mse.IDN, KUT = string.Empty };
                    MMU mmuFake = new MMU() { IDN = mse.IDN, KMU = string.Empty };

                    if (!NotNullAndEquals(uteFake, mmuFake, mse, MSEDB.SearchforRegisteredMeter(mse.KS, new TrnModelKeyArrayFilter<MSEKEY>(mse, uow.Encryptor), null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, new TrnBooleanFilter(false), null, null, 100, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search MMUEx RegisteredMeter failed!");

                    UTE ute = SampleORM.BuildSampleUTE(MdmServiceKind.Gas, uow.Context);
                    ute.KUT = null;
                    ute = UTEDB.Create(ute, uow);

                    MMU mmu = SampleORM.BuildSampleMMU(uow.Context);
                    mmu.IDN = ute.IDN;
                    mmu.KMU = null;
                    mmu.KUT = ute.KUT;
                    mmu.KSE = mse.KSE;
                    mmu = MMUDB.Create(mmu, uow);

                    if (!NotNullAndEquals(ute, mmu, mse, MSEDB.SearchforRegisteredMeter(mse.KS, new TrnModelKeyArrayFilter<MSEKEY>(mse, uow.Encryptor), null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, new TrnBooleanFilter(true), null, null, 100, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search MMUEx RegisteredMeter failed!");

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
        public void TestMSESIMCreateLoadSearch()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    MSE mse = SampleORM.BuildSampleMSE(MdmServiceKind.Gas, uow.Context);
                    mse.KSE = null;
                    mse.TYP = MdmConnectedEquipmentKind.Sim.GetDbValue();

                    MSE mseCreated = MSEDB.Create(mse, uow);
                    mse.KSE = mseCreated.KSE;
                    if (!NotNullAndEquals(mse, mseCreated))
                        throw new InvalidOperationException("Create MSE failed!");

                    MMC mmcFake = new MMC() { IDN = mse.IDN, KMC = string.Empty };
                    MMU mmuFake = new MMU() { IDN = mse.IDN, KMU = string.Empty };

                    if (!NotNullAndEquals(mmcFake, mse, MSEDB.LoadforWarehouseConnectedEquipment(mse.KS, mse, uow)))
                        throw new InvalidOperationException("Load MSEEx WarehouseConnectedEquipment failed!");

                    if (!NotNullAndEquals(mmcFake, mse, MSEDB.SearchforWarehouseConnectedEquipment(mse.KS, new TrnModelKeyArrayFilter<MSEKEY>(mse, uow.Encryptor), null, null, null, null, null, null, 100, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search MSEEx WarehouseConnectedEquipment failed!");

                    if (!NotNullAndEquals(mmcFake, mse, MSEDB.SearchforRegisteredConnectedEquipment(mse.KS, new TrnModelKeyArrayFilter<MSEKEY>(mse, uow.Encryptor), null, null, null, null, null, null, null, null, null, 100, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search MSEEx RegisteredConnectedEquipment failed!");

                    if (!NotNullAndEquals(mmcFake, mse, MSEDB.SearchforRegisteredConnectedEquipment(mse.KS, new TrnModelKeyArrayFilter<MSEKEY>(mse, uow.Encryptor), null, null, null, null, null, null, new TrnBooleanFilter(false), null, null, 100, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search MSEEx RegisteredConnectedEquipment failed with filter isInstalledConnectedEquipment == false !");

                    UTE ute = SampleORM.BuildSampleUTE(MdmServiceKind.Gas, uow.Context);
                    ute.KUT = null;
                    ute = UTEDB.Create(ute, uow);

                    MMC mmc = SampleORM.BuildSampleMMC(uow.Context);
                    mmc.IDN = mse.IDN;
                    mmc.KMC = null;
                    mmc.KUT = ute.KUT;
                    mmc.KSE = mse.KSE;
                    mmc = MMCDB.Create(mmc, uow);

                    if (!NotNullAndEquals(mmc, mse, MSEDB.SearchforRegisteredConnectedEquipment(mse.KS, new TrnModelKeyArrayFilter<MSEKEY>(mse, uow.Encryptor), null, null, null, null, null, null, null, null, null, 100, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search MMUEx RegisteredConnectedEquipment failed!");

                    if (!NotNullAndEquals(mmc, mse, MSEDB.SearchforRegisteredConnectedEquipment(mse.KS, new TrnModelKeyArrayFilter<MSEKEY>(mse, uow.Encryptor), null, null, null, null, null, null, new TrnBooleanFilter(true), null, null, 100, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search MMUEx RegisteredConnectedEquipment failed with filter isInstalledConnectedEquipment == false !");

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
        public void TestBuildEnabledMasterfileServiceFilter()
        {
            // NOTE: the correctness of query filters must be checked by inspection
            //       This UT just checks that queries do not throw exceptions

            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var companyId1 = new SINFOKEY() { IDN = "0001" };
                var companyId2 = new SINFOKEY() { IDN = "0002" };
                var companyId3 = new SINFOKEY() { IDN = "0003" };
                var companyId4 = new SINFOKEY() { IDN = "0004" };

                var qb = uow.CreateQueryBuilder();

                // case 1
                var enabledMasterfilesMgmtByCompanyId = new Dictionary<string, List<MdmServiceKind>>()
                {
                };
                var filter = MSEDB.BuildEnabledMasterfileServiceFilter(enabledMasterfilesMgmtByCompanyId, uow);
                Assert.Empty(filter);

                // case 2
                enabledMasterfilesMgmtByCompanyId = new Dictionary<string, List<MdmServiceKind>>()
                {
                    { companyId1.GetId(uow.Encryptor), new List<MdmServiceKind>() { } }
                };
                filter = MSEDB.BuildEnabledMasterfileServiceFilter(enabledMasterfilesMgmtByCompanyId, uow);
                Assert.Empty(filter);

                // case 3
                enabledMasterfilesMgmtByCompanyId = new Dictionary<string, List<MdmServiceKind>>()
                {
                    { companyId1.GetId(uow.Encryptor), new List<MdmServiceKind>() { MdmServiceKind.Electric } }
                };
                filter = MSEDB.BuildEnabledMasterfileServiceFilter(enabledMasterfilesMgmtByCompanyId, uow);
                qb.Append($"select * from MSE where 1=1 and {filter}");
                _ = qb.Search<MSE>();

                // case 4
                enabledMasterfilesMgmtByCompanyId = new Dictionary<string, List<MdmServiceKind>>()
                {
                    { companyId1.GetId(uow.Encryptor), new List<MdmServiceKind>() { MdmServiceKind.Electric, MdmServiceKind.Gas } }
                };
                filter = MSEDB.BuildEnabledMasterfileServiceFilter(enabledMasterfilesMgmtByCompanyId, uow);
                qb.Append($"select * from MSE where 1=1 and {filter}");
                _ = qb.Search<MSE>();

                // case 5
                enabledMasterfilesMgmtByCompanyId = new Dictionary<string, List<MdmServiceKind>>()
                {
                    { companyId1.GetId(uow.Encryptor), new List<MdmServiceKind>() { } },
                    { companyId2.GetId(uow.Encryptor), new List<MdmServiceKind>() { } }
                };
                filter = MSEDB.BuildEnabledMasterfileServiceFilter(enabledMasterfilesMgmtByCompanyId, uow);
                Assert.Empty(filter);

                // case 6
                enabledMasterfilesMgmtByCompanyId = new Dictionary<string, List<MdmServiceKind>>()
                {
                    { companyId1.GetId(uow.Encryptor), new List<MdmServiceKind>() { MdmServiceKind.Electric } },
                    { companyId2.GetId(uow.Encryptor), new List<MdmServiceKind>() { MdmServiceKind.Electric } },
                };
                filter = MSEDB.BuildEnabledMasterfileServiceFilter(enabledMasterfilesMgmtByCompanyId, uow);
                qb.Append($"select * from MSE where 1=1 and {filter}");
                _ = qb.Search<MSE>();

                // case 7
                enabledMasterfilesMgmtByCompanyId = new Dictionary<string, List<MdmServiceKind>>()
                {
                    { companyId1.GetId(uow.Encryptor), new List<MdmServiceKind>() { MdmServiceKind.Electric, MdmServiceKind.Gas } },
                    { companyId2.GetId(uow.Encryptor), new List<MdmServiceKind>() { MdmServiceKind.Water, MdmServiceKind.Electric } },
                    { companyId3.GetId(uow.Encryptor), new List<MdmServiceKind>() { MdmServiceKind.Electric } },
                    { companyId4.GetId(uow.Encryptor), new List<MdmServiceKind>() { } },
                };
                filter = MSEDB.BuildEnabledMasterfileServiceFilter(enabledMasterfilesMgmtByCompanyId, uow);
                qb.Append($"select * from MSE where 1=1 and {filter}");
                _ = qb.Search<MSE>();
            }
        }

        private bool NotNullAndEquals(MSE a, MSE b)
        {
            return (a != null && b != null &&
                a.IDN == b.IDN &&
                a.KSE == b.KSE &&
                a.CODMSE == b.CODMSE &&
                (a.TYP.IsNullOrWhiteSpace() ? null : a.TYP) == (b.TYP.IsNullOrWhiteSpace() ? null : b.TYP));
        }

        private bool NotNullAndEquals(UTE a, MMU b, MSE c, MSEEx abc)
        {
            return (a != null && c != null && abc != null &&
                a.IDN == abc.IDN &&
                (a.KUT.IsNullOrWhiteSpace() ? null : a.KUT) == (abc.KUT.IsNullOrWhiteSpace() ? null : abc.KUT) &&
                (b.KMU.IsNullOrWhiteSpace() ? null : b.KMU) == (abc.KMU.IsNullOrWhiteSpace() ? null : abc.KMU) &&
                b.DMON == abc.DMON &&
                b.DMOF == abc.DMOF &&
                c.KSE == abc.KSE &&
                (c.TYP.IsNullOrWhiteSpace() ? null : c.TYP) == (abc.TYP.IsNullOrWhiteSpace() ? null : abc.TYP) &&
                c.CODMSE == abc.CODMSE);
        }

        private bool NotNullAndEquals(MMC a, MSE b, MSEEx ab)
        {
            return (a != null && b != null && ab != null &&
                (a.KMC.IsNullOrWhiteSpace() ? null : a.KMC) == (ab.KMC.IsNullOrWhiteSpace() ? null : ab.KMC) &&
                b.IDN == ab.IDN &&
                b.KSE == ab.KSE &&
                (b.TYP.IsNullOrWhiteSpace() ? null : b.TYP) == (ab.TYP.IsNullOrWhiteSpace() ? null : ab.TYP) &&
                b.CODMSE == ab.CODMSE);
        }
    }
}