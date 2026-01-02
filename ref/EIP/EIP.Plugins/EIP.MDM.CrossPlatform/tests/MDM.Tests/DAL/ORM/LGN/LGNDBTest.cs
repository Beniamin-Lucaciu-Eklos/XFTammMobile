using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LNG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class LGNDBTest : MdmNonParallelTester
    {
        [Fact]
        public void LGNDB_CreateLoadSearchUpdate()
        {
            using (var uow = DependencyResolverV1.GetCompanyProfileV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    LGN lgn = SampleORM.BuildSampleLGN(uow.Context);

                    string sampleCompanyProfileId = SampleDto.CreateSampleCompanyProfile(uow);
                    SINFOCKEY sinfocKey = TrnModelKey.FromId<SINFOCKEY>(sampleCompanyProfileId, uow.Encryptor);
                    lgn.IDH = sinfocKey.IDH;

                    if (!NotNullAndEquals(lgn, LGNDB.Create(lgn, uow)))
                        throw new InvalidOperationException("Create LGN failed!");

                    Assert.Throws<TrnDataInvalidKeyException>(() => LGNDB.LoadByKauth(null, uow));
                    Assert.Throws<TrnDataInvalidKeyException>(() => LGNDB.Load(null, null, null, uow));
                    Assert.Throws<TrnDataInvalidKeyException>(() => LGNDB.Load(lgn.IDH, null, null, uow));
                    Assert.Throws<TrnDataInvalidKeyException>(() => LGNDB.Load(null, lgn.KLGN, null, uow));

                    if (LGNDB.LoadByKauth(lgn.KAUTH, uow) == null)
                        throw new InvalidOperationException($"Load LGN fails with KAUTH: {lgn.KAUTH}");

                    LGNEx lgnEx = LGNDB.Load(lgn.IDH, lgn.KLGN, null, uow);
                    if (lgnEx == null)
                        throw new InvalidOperationException($"Load LGN fails with IDH: {lgn.IDH}, KLGN: {lgn.KLGN}");

                    LGN searchedLogin = LGNDB.Search(new TrnModelKeyArrayFilter<LGNKEY>(lgnEx, uow.Encryptor), new TrnStringArrayFilter(lgnEx.KAUTH), null, null, null, new TrnStringFilter(lgn.EML), null, null, null, null, null, 0, uow).FirstOrDefault();
                    if (searchedLogin?.KAUTH != lgn.KAUTH)
                        throw new InvalidOperationException($"Search LGN fails with idh: {lgn.IDH}, KAUTH: {lgn.KAUTH}");

                    if (LGNDB.Update(lgnEx, uow) != lgnEx)
                        throw new InvalidOperationException($"Update LGN fails with {lgnEx.SerializeAsJson(TrnJsonSettings.ForLog)}");

                    LGNKEY lgnKey = new LGNKEY() { IDH = lgn.IDH, KLGN = lgn.KLGN, KAUTH = lgn.KAUTH };

                    if (LGNDB.Delete(lgnKey, uow) != 1)
                        throw new InvalidOperationException("Delete LGN failed");

                    inTransaction.Cancel = true;
                });
            }
        }

        private bool NotNullAndEquals(LGN a, LGN b)
        {
            return (a != null && b != null &&
                a.IDH == b.IDH &&
                a.KLGN == b.KLGN &&
                a.KAUTH == b.KAUTH &&
                a.NOM == b.NOM &&
                a.COG == b.COG &&
                a.EML == b.EML &&
                a.USN == b.USN &&
                a.FST == b.FST &&
                a.LNG == b.LNG &&
                a.DTLA == b.DTLA);
        }
    }
}