using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTV;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class UTVDBTest : MdmNonParallelTester
    {
        //TODO: WIP
        [Fact]
        public void UTVDB_LoadSearch()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    UTV utv = SampleORM.BuildSampleUTV(uow.Context);

                    UTVEx utvEx = UTVDB.Load(MdmServiceKind.Gas, new UTVKEY() { IDN = utv.IDN, KUV = utv.KUV }, uow);
                    //if (utvEx == null)
                    //    throw new InvalidOperationException($"Load UTVEx fails with IDN: {utv.IDN}, KUT: {utv.KUV}");

                    UTVEx searchedUTV = UTVDB.Search(MdmServiceKind.Gas, null, null, null, null, null, null, null, null, 100, uow).FirstOrDefault();
                    //if (searchedUTV?.IDN != utv.IDN && searchedUTV?.KUV != utv.KUV)
                    //    throw new InvalidOperationException($"Load UTVEx fails with IDN: {utv.IDN}, KUT: {utv.KUV}");

                    inTransaction.Cancel = true;
                });
            }
        }
        [Fact]
        public void UTVDB_CreateLoadSearchUpdateDelete()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    UTE ute = SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context);
                    UTC utc = SampleORM.BuildSampleUTC(uow.Context);

                    ute.KUT = null;
                    ute = UTEDB.Create(ute, uow);

                    utc.IDN = ute.IDN;
                    utc.KUC = null;
                    utc.KUT = ute.KUT;
                    utc = UTCDB.Create(utc, uow);

                    UTV utv = SampleORM.BuildSampleUTV(uow.Context);
                    utv.IDN = ute.IDN;
                    utv.KUT = ute.KUT;
                    utv.KUC = utc.KUC;
                    utv.KUV = null;
                    utv.TTE = MdmPhysicalQuantityRangeKind.Medium;

                    UTV utvCreated = UTVDB.Create(utv, uow);
                    utv.KUV = utvCreated.KUV;
                    if (!NotNullAndEquals(utv, utvCreated))
                        throw new InvalidOperationException("Create UTV failed!");

                    if (!NotNullAndEquals(utv, UTVDB.Load(utv, uow)))
                        throw new InvalidOperationException("Load UTV failed!");

                    if (!NotNullAndEquals(ute, utv, UTVDB.Load(ute.KS, utv, uow)))
                        throw new InvalidOperationException("Load UTVEx failed!");

                    if (!NotNullAndEquals(ute, utv, UTVDB.Search(ute.KS, null, null, null, null, null, new TrnModelKeyArrayFilter<UTEKEY>(ute, uow.Encryptor), null, null, 100, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search UTVEx failed!");

                    utv.AMEN = DateTime.Now;
                    utv.DVOF = DateTime.Now;
                    if (!NotNullAndEquals(utv, UTVDB.Update(utv, uow)))
                        throw new InvalidOperationException("Update UTV failed!");

                    if (UTVDB.Delete(utv, uow) != 1)
                        throw new InvalidOperationException("Delete UTV failed");

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        private bool NotNullAndEquals(UTV a, UTV b)
        {
            return (a != null && b != null &&
                a.IDN == b.IDN &&
                a.KUV == b.KUV &&
                a.KUT == b.KUT &&
                a.KUC == b.KUC &&
                a.TTE == b.TTE &&
                a.AMIN == b.AMIN &&
                a.AMEN == b.AMEN &&
                a.DVON == b.DVON &&
                a.DVOF == b.DVOF &&
                a.UPV == b.UPV &&
                a.DTV == b.DTV);
        }

        private bool NotNullAndEquals(UTE a, UTV b, UTVEx ab)
        {
            return (a != null && b != null && ab != null &&
                a.IDN == ab.IDN &&
                a.KUT == ab.KUT &&
                b.KUV == ab.KUV &&
                b.KUC == ab.KUC &&
                b.TTE == ab.TTE &&
                b.AMIN == b.AMIN &&
                b.AMEN == b.AMEN &&
                b.DVON == ab.DVON &&
                b.DVOF == ab.DVOF);
        }
    }
}