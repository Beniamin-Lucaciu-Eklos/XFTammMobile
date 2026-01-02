using SimpleOrm;
using System;
using System.Linq;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests
{
    [Collection(NonParallelCollection)]
    public class TerranovaORMTest : MdmNonParallelTester
    {
        public enum MyEnum : int
        {
            Zero = 0,
            Two = 2,
            Four = 4,
            Seven = 7
        }

        private class NoIdentity
        {
            public string Name { get; set; }
            public int Id { get; set; }
            [StringDate(8)]
            public DateTime StringDateProp { get; set; }

            public DateTime DateProp { get; set; }

            public MyEnum EnumProp { get; set; }
        }

        [Fact]
        public void BulkInsertAsync_EnumZero()
        {
            var cancellationToken = CancellationToken.None;
            try
            {
                using (var uow = DependencyResolverV1.GetDeviceEventV1UnitOfWork(TestContext))
                {
                    uow.Transactional(inTransaction =>
                    {
                        const int count = 10;
                        var items = Enumerable.Range(0, count).Select(i => new NoIdentity
                        {
                            Name = $"Item {i}",
                            Id = i,
                            StringDateProp = new DateTime(2019, 1, 1),
                            DateProp = new DateTime(2019, 1, 1),
                            EnumProp = MyEnum.Zero
                        }).ToList();

                        var qb = uow.CreateQueryBuilder();

                        qb.Append("CREATE TABLE #tbl (Id INT NOT NULL PRIMARY KEY, Name VARCHAR(100), StringDateProp VARCHAR(8), DateProp DATETIME, EnumProp smallint not null)");
                        qb.Execute();

                        qb.BulkInsert(items, b => b.TargetTable("#tbl"));

                        qb.Append("SELECT COUNT(*) FROM #tbl");
                        int inserted = qb.QuerySingle<int>();
                        Assert.Equal(count, inserted);
                        Assert.Equal(0, items[0].Id);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }
        }
    }
}
