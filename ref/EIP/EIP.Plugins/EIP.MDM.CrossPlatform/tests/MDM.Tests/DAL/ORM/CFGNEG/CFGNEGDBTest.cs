using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.DAL.ORM.CFGNEG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_SCFG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class CFGNEGDBTest : MdmNonParallelTester
    {
        [Fact]
        public void CFGNEGDB_CreateUpdateLoadExistsDelete()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CFGNEG cfgneg = SampleORM.BuildSampleCFGNEG(null, SampleORM.SampleKey3Digit, SampleORM.SampleKey6Numbers);
                    M_SCFGKEY cfgnegKey = new M_SCFGKEY() { IDN = cfgneg.IDN, PARAM = cfgneg.PARAM };

                    if (!NotNullAndEquals(cfgneg, CFGNEGDB.Create(cfgneg, uow)))
                        throw new InvalidOperationException("Create CFGNEG failed");

                    cfgneg.VALPARAM = "Y";
                    if (!NotNullAndEquals(cfgneg, CFGNEGDB.Update(cfgneg, uow)))
                        throw new InvalidOperationException("Update CFGNEG failed");

                    if (!NotNullAndEquals(cfgneg, CFGNEGDB.Load(cfgneg, uow)))
                        throw new InvalidOperationException("Updated CFGNEG differs from the loaded CFGNEG");

                    if (!CFGNEGDB.Exists(cfgnegKey, uow))
                        throw new InvalidOperationException("Updated CFGNEG differs from the loaded CFGNEG by Exists method");

                    if (CFGNEGDB.Delete(cfgnegKey, uow) != 1)
                        throw new InvalidOperationException("Delete CFGNEG failed");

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
        public void CFGNEGDB_CreateSearch()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    List<string> paramList = new List<string> { "C10", "C40" };

                    foreach (string param in paramList)
                    {
                        CFGNEG cfgneg = new CFGNEG(SampleORM.SampleIDN, param, "X");
                        M_SCFGKEY cfgnegKey = new M_SCFGKEY() { IDN = cfgneg.IDN, PARAM = cfgneg.PARAM };

                        if (!NotNullAndEquals(cfgneg, CFGNEGDB.Create(cfgneg, uow)))
                            throw new InvalidOperationException("Create CFGNEG failed");
                    }

                    SINFO sinfo = SampleORM.BuildSampleSINFO();
                    if (SINFODB.Create(sinfo, uow) != sinfo)
                        throw new InvalidOperationException("Dummy SINFO Create failed");

                    SINFOH sinfoH = SampleORM.BuildSampleSINFOH();
                    if (SINFOHDB.Create(sinfoH, uow) != sinfoH)
                        throw new InvalidOperationException("Dummy SINFOH Create failed");

                    List<CFGNEGEx> cfgnegExS = CFGNEGDB.SearchForExtended(new TrnStringArrayFilter(SampleORM.SampleIDH), new TrnStringArrayFilter(paramList.ToArray()), null, 0, uow);

                    if (!cfgnegExS.Any(x => x.PARAM == paramList.First()) || !cfgnegExS.Any(x => x.PARAM == paramList.Last()))
                        throw new InvalidOperationException("CFGNEG Search failed");

                    inTransaction.Cancel = true;
                },
                afterCommit =>
                {
                },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        [Fact]
        public void CFGNEGDB_CreateSearchAndManageUnicodeValParam()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    string param = "TEST";
                    string valParam = "这是一个非常漫长的中文长期考试";

                    CFGNEG cfgneg = new CFGNEG(SampleORM.SampleIDN, param, valParam);
                    M_SCFGKEY cfgnegKey = new M_SCFGKEY() { IDN = cfgneg.IDN, PARAM = cfgneg.PARAM };

                    Assert.True(NotNullAndEquals(cfgneg, CFGNEGDB.Create(cfgneg, uow)));

                    CFGNEG loadedItem = CFGNEGDB.Load(cfgnegKey, uow);

                    Assert.Equal(param, loadedItem.PARAM);
                    Assert.Equal(valParam, loadedItem.VALPARAM);

                    SINFO sinfo = SampleORM.BuildSampleSINFO();
                    if (SINFODB.Create(sinfo, uow) != sinfo)
                        throw new InvalidOperationException("Dummy SINFO Create failed");

                    SINFOH sinfoH = SampleORM.BuildSampleSINFOH();
                    if (SINFOHDB.Create(sinfoH, uow) != sinfoH)
                        throw new InvalidOperationException("Dummy SINFOH Create failed");

                    var searchedItem = CFGNEGDB.SearchForExtended((TrnStringArrayFilter)null, null, new TrnStringArrayFilter(valParam), 1, uow).First();

                    Assert.Equal(param, searchedItem.PARAM);
                    Assert.Equal(valParam, searchedItem.VALPARAM);

                    var qb = uow.CreateQueryBuilder();

                    string query = @"select SINFO.DNE1, CFGNEG.*
                            from CFGNEG
                            inner join SINFOH on SINFOH.IDN = CFGNEG.IDN
                            inner join SINFO on SINFO.IDN = SINFOH.IDN
                            where CFGNEG.VALPARAM = @VALPARAM ";

                    qb.Append(query);
                    qb.AddParam("VALPARAM", valParam);
                    qb.ApplyTopClause(1);
                    searchedItem = qb.Search<CFGNEGEx>().FirstOrDefault();
                    Assert.Null(searchedItem);

                    qb.Append(query);
                    qb.AddParam("VALPARAM", valParam, DbType.String);
                    qb.ApplyTopClause(1);
                    searchedItem = qb.Search<CFGNEGEx>().First();
                    Assert.Equal(valParam, searchedItem.VALPARAM);

                    inTransaction.Cancel = true;
                },
                afterCommit =>
                {
                },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        private bool NotNullAndEquals(CFGNEG a, CFGNEG b)
        {
            return (a != null && b != null &&
                !a.IDN.IsNullOrWhiteSpace() && !a.PARAM.IsNullOrWhiteSpace() && !a.VALPARAM.IsNullOrWhiteSpace() &&
                !b.IDN.IsNullOrWhiteSpace() && !b.PARAM.IsNullOrWhiteSpace() && !b.VALPARAM.IsNullOrWhiteSpace() &&
                a.IDN.Equals(b.IDN) && a.PARAM.Equals(b.PARAM) && a.VALPARAM.Equals(b.VALPARAM));
        }
    }
}