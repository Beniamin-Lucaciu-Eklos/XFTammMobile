using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class MMUDBTest : MdmNonParallelTester
    {
        [Fact]
        public void TestMMUCreateLoadSearchUpdateDelete()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    var service = MdmServiceKind.Gas;

                    UTE ute = SampleORM.BuildSampleUTE(service, uow.Context);
                    ute.KUT = null;
                    ute = UTEDB.Create(ute, uow);

                    MSE mse = SampleORM.BuildSampleMSE(service, uow.Context);
                    mse.KSE = null;
                    mse.TYP = null; //MSE.TYP := Meter
                    mse = MSEDB.Create(mse, uow);

                    MMU mmu = SampleORM.BuildSampleMMU(uow.Context);
                    mmu.IDN = ute.IDN;
                    mmu.KMU = null;
                    mmu.KUT = ute.KUT;
                    mmu.KSE = mse.KSE;
                    mmu.CODMSE = mse.CODMSE;
                    mmu.MOM = "MOM";
                    mmu.MAM = "MAM";

                    MMU mmuCreated = MMUDB.Create(mmu, uow);
                    mmu.KMU = mmuCreated.KMU;
                    if (!NotNullAndEquals(mmu, mmuCreated))
                        throw new InvalidOperationException("Create MMU failed!");

                    if (!NotNullAndEquals(mmu, MMUDB.Load(mmu, uow)))
                        throw new InvalidOperationException("Load MMU failed!");

                    if (!NotNullAndEquals(ute, mmu, MMUDB.Load(ute.KS, mmu, uow)))
                        throw new InvalidOperationException("Load MMUEx failed!");

                    if (MMUDB.LoadForInternal(ute.KS, new TrnModelKeyArrayFilter<SINFOKEY>(new SINFOKEY() { IDN = ute.IDN }, uow.Encryptor), ute.CODUTE, mse.CODMSE, uow) == null)
                        throw new InvalidOperationException("LoadforInternal MMUEx failed!");

                    if (!NotNullAndEquals(mmu, MMUDB.Search(null, new TrnModelKeyArrayFilter<UTEKEY>(ute, uow.Encryptor), 100, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search MMU failed!");

                    if (!NotNullAndEquals(ute, mmu, MMUDB.Search(ute.KS, null, null, null, null, null, null, null, null, null, null, new TrnModelKeyArrayFilter<UTEKEY>(ute, uow.Encryptor), null, 100, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search MMUEx failed!");

                    if (!MMUDB.DistinctDeviceBrand(new TrnStringArrayFilter(mmu.IDN), new TrnEnumArrayFilter<MdmServiceKind>(ute.KS), 100, uow).Select(x => x.MAM).ToList().Contains(mmu.MAM))
                        throw new InvalidOperationException("DistinctDeviceBrand failed!");

                    if (!MMUDB.DistinctDeviceModel(new TrnStringArrayFilter(mmu.IDN), new TrnEnumArrayFilter<MdmServiceKind>(ute.KS), 100, uow).Select(x => x.MOM).ToList().Contains(mmu.MOM))
                        throw new InvalidOperationException("DistinctDeviceModel failed!");

                    if (!MMUDB.DistinctDeviceBrandModel(new TrnStringArrayFilter(mmu.IDN), new TrnEnumArrayFilter<MdmServiceKind>(ute.KS), false, 100, uow).Select(x => x.BRAND_MODEL).ToList().Contains($"{mmu.MAM} {mmu.MOM}"))
                        throw new InvalidOperationException("DistinctDeviceBrandModel failed!");

                    if (!MMUDB.DistinctDeviceBrandModel(new TrnStringArrayFilter(mmu.IDN), new TrnEnumArrayFilter<MdmServiceKind>(ute.KS), true, 100, uow).Select(x => x.BRAND_MODEL).ToList().Contains($"{mmu.MAM};{mmu.MOM}"))
                        throw new InvalidOperationException("DistinctDeviceBrandModel failed!");

                    mmu.DMOF = DateTime.Now;
                    if (!NotNullAndEquals(mmu, MMUDB.Update(mmu, uow)))
                        throw new InvalidOperationException("Update MMU failed!");

                    if (MMUDB.Delete(mmu, uow) != 1)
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
                var filter = UTEDB.BuildEnabledMasterfileServiceFilter(enabledMasterfilesMgmtByCompanyId, null, null, uow);
                qb.Append($"select * from UTE where 1=1 {filter}");
                _ = qb.Search<UTE>();

                // case 2
                enabledMasterfilesMgmtByCompanyId = new Dictionary<string, List<MdmServiceKind>>()
                {
                    { companyId1.GetId(uow.Encryptor), new List<MdmServiceKind>() { } }
                };
                filter = UTEDB.BuildEnabledMasterfileServiceFilter(enabledMasterfilesMgmtByCompanyId, null, null, uow);
                qb.Append($"select * from UTE where 1=1 {filter}");
                _ = qb.Search<UTE>();

                // case 3
                enabledMasterfilesMgmtByCompanyId = new Dictionary<string, List<MdmServiceKind>>()
                {
                    { companyId1.GetId(uow.Encryptor), new List<MdmServiceKind>() { MdmServiceKind.Electric } }
                };
                filter = UTEDB.BuildEnabledMasterfileServiceFilter(enabledMasterfilesMgmtByCompanyId, null, null, uow);
                qb.Append($"select * from UTE where 1=1 {filter}");
                _ = qb.Search<UTE>();

                // case 4
                enabledMasterfilesMgmtByCompanyId = new Dictionary<string, List<MdmServiceKind>>()
                {
                    { companyId1.GetId(uow.Encryptor), new List<MdmServiceKind>() { MdmServiceKind.Electric, MdmServiceKind.Gas } }
                };
                filter = UTEDB.BuildEnabledMasterfileServiceFilter(enabledMasterfilesMgmtByCompanyId, null, null, uow);
                qb.Append($"select * from UTE where 1=1 {filter}");
                _ = qb.Search<UTE>();

                // case 5
                enabledMasterfilesMgmtByCompanyId = new Dictionary<string, List<MdmServiceKind>>()
                {
                    { companyId1.GetId(uow.Encryptor), new List<MdmServiceKind>() { } },
                    { companyId2.GetId(uow.Encryptor), new List<MdmServiceKind>() { } }
                };
                filter = UTEDB.BuildEnabledMasterfileServiceFilter(enabledMasterfilesMgmtByCompanyId, null, null, uow);
                qb.Append($"select * from UTE where 1=1 {filter}");
                _ = qb.Search<UTE>();

                // case 6
                enabledMasterfilesMgmtByCompanyId = new Dictionary<string, List<MdmServiceKind>>()
                {
                    { companyId1.GetId(uow.Encryptor), new List<MdmServiceKind>() { MdmServiceKind.Electric } },
                    { companyId2.GetId(uow.Encryptor), new List<MdmServiceKind>() { MdmServiceKind.Electric } },
                };
                filter = UTEDB.BuildEnabledMasterfileServiceFilter(enabledMasterfilesMgmtByCompanyId, null, null, uow);
                qb.Append($"select * from UTE where 1=1 {filter}");
                _ = qb.Search<UTE>();

                // case 7
                enabledMasterfilesMgmtByCompanyId = new Dictionary<string, List<MdmServiceKind>>()
                {
                    { companyId1.GetId(uow.Encryptor), new List<MdmServiceKind>() { MdmServiceKind.Electric, MdmServiceKind.Gas } },
                    { companyId2.GetId(uow.Encryptor), new List<MdmServiceKind>() { MdmServiceKind.Water, MdmServiceKind.Electric } },
                    { companyId3.GetId(uow.Encryptor), new List<MdmServiceKind>() { MdmServiceKind.Electric } },
                    { companyId4.GetId(uow.Encryptor), new List<MdmServiceKind>() { } },
                };
                filter = UTEDB.BuildEnabledMasterfileServiceFilter(enabledMasterfilesMgmtByCompanyId, null, null, uow);
                qb.Append($"select * from UTE where 1=1 {filter}");
                _ = qb.Search<UTE>();

                // case 8
                enabledMasterfilesMgmtByCompanyId = new Dictionary<string, List<MdmServiceKind>>()
                {
                    { companyId1.GetId(uow.Encryptor), new List<MdmServiceKind>() { MdmServiceKind.Electric, MdmServiceKind.Gas } },
                    { companyId2.GetId(uow.Encryptor), new List<MdmServiceKind>() { MdmServiceKind.Water, MdmServiceKind.Electric } },
                    { companyId3.GetId(uow.Encryptor), new List<MdmServiceKind>() { MdmServiceKind.Electric } },
                    { companyId4.GetId(uow.Encryptor), new List<MdmServiceKind>() { } },
                };
                filter = UTEDB.BuildEnabledMasterfileServiceFilter(enabledMasterfilesMgmtByCompanyId, new List<MdmServiceKind>() { MdmServiceKind.Electric }, null, uow);
                qb.Append($"select * from UTE where 1=1 {filter}");
                _ = qb.Search<UTE>();

                // case 9
                enabledMasterfilesMgmtByCompanyId = new Dictionary<string, List<MdmServiceKind>>()
                {
                    { companyId1.GetId(uow.Encryptor), new List<MdmServiceKind>() { MdmServiceKind.Electric, MdmServiceKind.Gas } },
                    { companyId2.GetId(uow.Encryptor), new List<MdmServiceKind>() { MdmServiceKind.Water, MdmServiceKind.Electric } },
                    { companyId3.GetId(uow.Encryptor), new List<MdmServiceKind>() { MdmServiceKind.Electric } },
                    { companyId4.GetId(uow.Encryptor), new List<MdmServiceKind>() { } },
                };
                filter = UTEDB.BuildEnabledMasterfileServiceFilter(enabledMasterfilesMgmtByCompanyId, null, new List<MdmServiceKind>() { MdmServiceKind.Electric }, uow);
                qb.Append($"select * from UTE where 1=1 {filter}");
                _ = qb.Search<UTE>();
            }
        }

        [Fact]
        public void LoadNonExistingInstallationDate()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var mseKey = new MSEKEY()
                {
                    IDN = "Fake",
                    KSE = "987123"
                };
                var referenceDate = DateTime.Now;
                var installationInfo = MMUDB.LoadInstallationInfo(mseKey, referenceDate, uow);
                Assert.Null(installationInfo);
            }
        }

        private bool NotNullAndEquals(MMU a, MMU b)
        {
            return (a != null && b != null &&
                a.IDN == b.IDN &&
                a.KMU == b.KMU &&
                a.KSE == b.KSE &&
                a.KUT == b.KUT &&
                a.CODMSE == b.CODMSE &&
                a.DMON == b.DMON &&
                a.DMOF == b.DMOF &&
                a.UPS == b.UPS &&
                a.UPD == b.UPD);
        }

        private bool NotNullAndEquals(UTE a, MMU b, MMUEx ab)
        {
            return (a != null && b != null && ab != null &&
                a.IDN == ab.IDN &&
                a.KUT == ab.KUT &&
                b.KMU == ab.KMU &&
                b.KSE == ab.KSE &&
                b.CODMSE == ab.CODMSE &&
                b.DMON == ab.DMON &&
                b.DMOF == ab.DMOF);
        }
    }
}