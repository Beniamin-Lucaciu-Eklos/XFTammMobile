using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.OPE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class OPEDBTest : MdmNonParallelTester
    {
        [Fact]
        public void OPEDB_CreateUpdateLoadSearchDelete()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SINFO sinfo = SampleORM.BuildSampleSINFO();
                    SINFOKEY sinfoKey = new SINFOKEY() { IDN = sinfo.IDN };
                    if (SINFODB.Create(sinfo, uow) != sinfo)
                        throw new InvalidOperationException("Dummy SINFO Create failed");

                    OPE ope = SampleORM.BuildSampleOPE();

                    OPE createdOPE = OPEDB.Create(ope, uow);
                    if (createdOPE == null)
                        throw new InvalidOperationException("Create OPE failed");

                    OPEKEY opeKey = new OPEKEY() { IDN = createdOPE.IDN, KOP = createdOPE.KOP };

                    ope = createdOPE;
                    ope.DOP = "Updated OPE.DOP";
                    if (OPEDB.Update(ope, uow) == null)
                        throw new InvalidOperationException("Update OPE failed");

                    if (!NotNullAndEquals(ope, OPEDB.LoadExtended(ope, uow)))
                        throw new InvalidOperationException("OPE is not equal to OPE in DB");

                    bool found = false;
                    OPEDB.Search(new TrnModelKeyArrayFilter<OPEKEY>(ope, uow.Encryptor), new TrnStringFilter(ope.DOP), null, null,
                        null, null, null, new TrnStringArrayFilter(new string[] { ope.KOCW }), null, null, null, null, null, 0, uow)
                    .ForEach(x => found |= NotNullAndEquals(ope, x));
                    if (!found)
                        throw new InvalidOperationException("OPE was not found by Search method");

                    if (OPEDB.Delete(opeKey, uow) != 1)
                        throw new InvalidOperationException("Delete OPE failed");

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

        private bool NotNullAndEquals(OPE a, OPE b)
        {
            return (a != null && b != null &&
                !a.IDN.IsNullOrWhiteSpace() && !a.KOP.IsNullOrWhiteSpace() &&
                !b.IDN.IsNullOrWhiteSpace() && !b.KOP.IsNullOrWhiteSpace() &&
                a.IDN.Equals(b.IDN) && a.KOP.Equals(b.KOP));
        }

        [Fact]
        public void TestOPEDBGetEnabledServices()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                // Arrange
                OPE opeLKS = new OPE() { LKS = "G$E" };
                OPE opeLKSSG = new OPE() { LKSSG = "G$E" };
                OPE opeLKSSL = new OPE() { LKSSL = "G$E" };
                OPE opeLKSSN = new OPE() { LKSSN = "G$E" };
                OPE opeLKSST = new OPE() { LKSST = "G$E" };

                // Act
                Dictionary<MdmEnvironmentKind, TrnEnumCollection<MdmServiceKind>> actLKS = OPEHelper.GetEnabledServices(opeLKS, uow.Context);
                Dictionary<MdmEnvironmentKind, TrnEnumCollection<MdmServiceKind>> actLKSSG = OPEHelper.GetEnabledServices(opeLKSSG, uow.Context);
                Dictionary<MdmEnvironmentKind, TrnEnumCollection<MdmServiceKind>> actLKSSL = OPEHelper.GetEnabledServices(opeLKSSL, uow.Context);
                Dictionary<MdmEnvironmentKind, TrnEnumCollection<MdmServiceKind>> actLKSSN = OPEHelper.GetEnabledServices(opeLKSSN, uow.Context);
                Dictionary<MdmEnvironmentKind, TrnEnumCollection<MdmServiceKind>> actLKSST = OPEHelper.GetEnabledServices(opeLKSST, uow.Context);

                //Assets
                Assert.NotNull(actLKS);
                Assert.NotNull(actLKSSG);
                Assert.NotNull(actLKSSL);
                Assert.NotNull(actLKSSN);
                Assert.NotNull(actLKSST);
            }
        }
    }
}