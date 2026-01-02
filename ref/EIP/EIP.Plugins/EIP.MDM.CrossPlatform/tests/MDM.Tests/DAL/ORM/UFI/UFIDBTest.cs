using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using TUFramework.TerranovaORM;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class UFIDBTest : MdmNonParallelTester
    {
        [Fact]
        public void TestUFICreateLoadSearchUpdateDelete()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    UFI ufi = SampleORM.BuildSampleUFI(uow.Context);

                    UFI createdUFI = UFIDB.Create(ufi, uow);
                    if (!NotNullAndEquals(ufi, createdUFI))
                        throw new InvalidOperationException("Create UFI failed!");

                    ufi = createdUFI;
                    UFIKEY keyufi = new UFIKEY() { IDN = ufi.IDN, KUF = ufi.KUF };

                    if (!NotNullAndEquals(ufi, UFIDB.Load(keyufi, uow)))
                        throw new InvalidOperationException("UFI is not equal to UFI in DB");

                    bool found = false;
                    UFIDB.Search(null, null, null, new TrnStringFilter(ufi.CF), null, null, null, null, null, null, null, null, null, null, 0, uow)
                    .ForEach(x => found |= NotNullAndEquals(ufi, x));
                    if (!found)
                        throw new InvalidOperationException("UFI was not found by Search method by CF");

                    found = false;
                    UFIDB.Search(new TrnModelKeyArrayFilter<UFIKEY>(ufi, uow.Encryptor), null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow)
                    .ForEach(x => found |= NotNullAndEquals(ufi, x));
                    if (!found)
                        throw new InvalidOperationException("UFI was not found by Search method by Id");

                    ufi.CODUFI = "Updated CODUFI";
                    if (!NotNullAndEquals(ufi, UFIDB.Update(ufi, uow)))
                        throw new InvalidOperationException("Update UFI failed!");

                    if (UFIDB.Delete(keyufi, uow) != 1)
                        throw new InvalidOperationException("Delete UFI failed");

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        private bool NotNullAndEquals(UFI a, UFI b)
        {
            var dtNow = DateTime.Now;

            return a != null && b != null &&
                a.IDN.Equals(b.IDN) &&
                a.KUF.Equals(b.KUF) &&
                a.CODUFI.Equals(b.CODUFI) &&
                a.CF.Equals(b.CF) &&
                a.COG.Equals(b.COG) &&
                a.NOM.Equals(b.NOM) &&
                a.RAG.Equals(b.RAG) &&
                a.FTU.Equals(b.FTU) &&
                (a.DTIN.HasValue ? a.DTIN.Value : dtNow).GetDbValue(StringDateMode.yyyyMMdd)
                .Equals((b.DTIN.HasValue ? b.DTIN.Value : dtNow).GetDbValue(StringDateMode.yyyyMMdd)) &&
                a.EML.Equals(b.EML) &&
                a.FST.Equals(b.FST);
        }
    }
}