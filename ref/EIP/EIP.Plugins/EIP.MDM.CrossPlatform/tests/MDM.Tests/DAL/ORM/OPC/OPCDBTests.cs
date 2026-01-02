using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.OPC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class OPCDBTests : MdmNonParallelTester
    {
        [Fact]
        public void OPCDB_CreateUpdateSearchDelete()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SINFO sinfo = SampleORM.BuildSampleSINFO();
                    SINFOKEY sinfoKey = new SINFOKEY() { IDN = sinfo.IDN };
                    if (SINFODB.Create(sinfo, uow) != sinfo)
                        throw new InvalidOperationException("Dummy SINFO Create failed");

                    OPCEx opcExt = SampleORM.BuildSampleOPCEx();

                    if (!NotNullAndEquals(opcExt, OPCDB.Create(opcExt, uow)))
                        throw new InvalidOperationException("Create OPCExt failed");

                    OPCKEY opcKey = new OPCKEY() { IDN = opcExt.IDN, KOC = opcExt.KOC };

                    opcExt.TYPP = MdmSwProfileKind.Operator;
                    if (!NotNullAndEquals(opcExt, OPCDB.Update(opcExt, uow)))
                        throw new InvalidOperationException("Update OPCExt failed");

                    bool found = false;
                    OPCDB.Search(new TrnModelKeyArrayFilter<OPCKEY>(opcExt, uow.Encryptor), null, null, null, null, null, null, null, 0, uow)
                    .ForEach(x => found |= NotNullAndEquals(opcExt, x));
                    if (!found)
                        throw new InvalidOperationException("OPCExt was not found by Search method");

                    if (OPCDB.Delete(opcKey, uow) != 1)
                        throw new InvalidOperationException("Delete OPCExt failed");

                    if (SINFODB.Delete(sinfoKey, uow) != 1)
                        throw new InvalidOperationException("Delete SINFO failed");

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        private bool NotNullAndEquals(OPC a, OPC b)
        {
            return a != null && b != null
                    && a.IDN == b.IDN
                    && a.KOC == b.KOC
                    && a.DOC == b.DOC
                    && a.DOCEX == b.DOCEX
                    && a.TYPP.Value.Equals(b.TYPP.Value)
                    && a.APPN.Equals(b.APPN);
        }
    }
}