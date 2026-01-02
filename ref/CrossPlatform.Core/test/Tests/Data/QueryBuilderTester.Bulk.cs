using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using TUFramework.TerranovaORM;
using Xunit;

namespace Terranova.CrossPlatform.Core.Tests.Data
{
    public partial class QueryBuilderTester : Tester
    {
        private const int MaxItemsCountForNewId = 4095;

        private class EntityData
        {
            public string Name { get; set; }

            [StringDate(8)]
            public DateTime StringDateProp { get; set; }

            public DateTime DateProp { get; set; }
        }

        private class NoIdentity : EntityData
        {
            public string Id { get; set; }

        }

        private class WithIdentity : EntityData
        {
            [IdentityColumn]
            public int Id { get; set; }
        }

        [Fact]
        public void TestNewId()
        {
            var items = BuildNoIdentityItems(MaxItemsCountForNewId);

            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            uow.Transactional(inTransaction =>
            {
                ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                Assert.Throws<ArgumentException>(() => qb.NewId(x => x.Idn(null).Sequence(null).Size(1).Count(0)));

                Assert.Throws<ArgumentException>(() => qb.NewId(x => x.Idn(null).Sequence(null).Size(0)));

                string newId = qb.NewId(x => x.Idn(null).Sequence("SINFOC").Size(2));
                Assert.True(Identifiers.IdToDec(newId) > 0);

                qb.FillWithNewId(items, x => x.Idn("025")
                                            .Sequence("OPE")
                                            .Size(3)
                                            .HexFormat(true)
                                            .Count(items.Count)
                                            .Property(y => y.Id));
                var nextIdAsNumber = Identifiers.IdToDec(qb.NewId(x => x.Idn("025").Sequence("OPE").Size(3)));
                Assert.Equal(nextIdAsNumber, Identifiers.IdToDec(items.Last().Id) + 1);

                inTransaction.Cancel = true;
            });
        }

        [Fact]
        public void TestBulkInsertWithSeparateNewId()
        {
            TestBulkInsertWithNewIdCore((items, qb) =>
            {
                qb.FillWithNewId(items, x => x.Idn("025")
                                                .Sequence("OPE")
                                                .Size(3)
                                                .HexFormat(true)
                                                .Count(items.Count)
                                                .Property(y => y.Id));
                qb.BulkInsert(items, b => b.TargetTable("#tbl"));


            });
        }

        [Fact(Skip = "to be completed")]
        public void TestBulkInsertWithContestualNewId()
        {
            TestBulkInsertWithNewIdCore((items, qb) =>
            {
                qb.BulkInsert(items, b => b.TargetTable("#tbl"), newId => newId.Idn("025")
                                                                            .Sequence("OPE")
                                                                            .Size(3)
                                                                            .HexFormat(true)
                                                                            .Property(y => y.Id));
            });
        }


        private void TestBulkInsertWithNewIdCore(Action<List<NoIdentity>, ITrnQueryBuilder> doWork)
        {
            int count = MaxItemsCountForNewId;
            var items = BuildNoIdentityItems(count);

            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            uow.Transactional(inTransaction =>
            {
                ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                qb.Append("CREATE TABLE #tbl (Id VARCHAR(100) NOT NULL PRIMARY KEY, Name VARCHAR(100), StringDateProp VARCHAR(8), DateProp DATETIME)");
                qb.Execute();

                doWork(items, qb);

                qb.Append("SELECT COUNT(*) FROM #tbl");
                int inserted = qb.QueryFirst<int>();
                Assert.Equal(count, inserted);
                Assert.Equal("001", items.First().Id);

                qb.Append("SELECT TOP 1 StringDateProp FROM #tbl");
                string insertedStringDate = qb.QueryFirst<string>();
                Assert.Equal("20190101", insertedStringDate);

                inTransaction.Cancel = true;
            });
        }

        [Fact]
        public void TestBulkInsertDirect()
        {
            const int count = 10000;
            var items = BuildNoIdentityItems(count);

            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            uow.Transactional(inTransaction =>
                {
                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                    qb.Append("CREATE TABLE #tbl (Id VARCHAR(100) NOT NULL PRIMARY KEY, Name VARCHAR(100), StringDateProp VARCHAR(8), DateProp DATETIME)");
                    qb.Execute();

                    qb.BulkInsert(items, b => b.TargetTable("#tbl"));

                    qb.Append("SELECT COUNT(*) FROM #tbl");
                    int inserted = qb.QueryFirst<int>();
                    Assert.Equal(count, inserted);
                    Assert.Equal("Not assigned Id for element 0", items[0].Id);

                    qb.Append("SELECT TOP 1 StringDateProp FROM #tbl");
                    string insertedStringDate = qb.QueryFirst<string>();
                    Assert.Equal("20190101", insertedStringDate);

                    inTransaction.Cancel = true;
                });
        }

        [Fact]
        public void TestBulkInsertIdentity()
        {
            const int count = 10000;
            var items = BuildWithIdentityItems(count);

            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            uow.Transactional(inTransaction =>
            {
                ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                qb.Append("CREATE TABLE #tbl (Id INT NOT NULL IDENTITY(1, 1) PRIMARY KEY, Name VARCHAR(100), StringDateProp VARCHAR(8), DateProp DATETIME)");
                qb.Execute();

                qb.BulkInsert(items, b => b.TargetTable("#tbl"));

                qb.Append("SELECT COUNT(*) FROM #tbl");
                int inserted = qb.QueryFirst<int>();
                Assert.Equal(count, inserted);
                Assert.Equal(1, items[0].Id);

                qb.Append("SELECT TOP 1 StringDateProp FROM #tbl");
                string insertedStringDate = qb.QueryFirst<string>();
                Assert.Equal("20190101", insertedStringDate);

                inTransaction.Cancel = true;
            });
        }

        [Fact]
        public async Task TestBulkInsertAsyncDirect()
        {
            const int count = 10000;
            var items = BuildNoIdentityItems(count);

            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            var ct = CancellationToken.None;

            await uow.TransactionalAsync(async inTransaction =>
            {
                ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                qb.Append("CREATE TABLE #tbl (Id VARCHAR(100) PRIMARY KEY, Name VARCHAR(100), StringDateProp VARCHAR(8), DateProp DATETIME)");
                await qb.ExecuteAsync(ct);

                await qb.BulkInsertAsync(items, b => b.TargetTable("#tbl"), ct);

                qb.Append("SELECT COUNT(*) FROM #tbl");
                int inserted = await qb.QueryFirstAsync<int>(ct);
                Assert.Equal(count, inserted);
                Assert.Equal("Not assigned Id for element 0", items[0].Id);

                qb.Append("SELECT TOP 1 StringDateProp FROM #tbl");
                string insertedStringDate = await qb.QueryFirstAsync<string>(ct);
                Assert.Equal("20190101", insertedStringDate);

                inTransaction.Cancel = true;
            });
        }

        [Fact]
        public async Task TestBulkInsertAsyncIdentity()
        {
            const int count = 10000;
            var items = BuildWithIdentityItems(count);

            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            var ct = CancellationToken.None;

            await uow.TransactionalAsync(async inTransaction =>
            {
                ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                qb.Append("CREATE TABLE #tbl (Id INT NOT NULL IDENTITY(1, 1) PRIMARY KEY, Name VARCHAR(100), StringDateProp VARCHAR(8), DateProp DATETIME)");
                await qb.ExecuteAsync(ct);

                await qb.BulkInsertAsync(items, b => b.TargetTable("#tbl"), ct);

                qb.Append("SELECT COUNT(*) FROM #tbl");
                int inserted = await qb.QueryFirstAsync<int>(ct);
                Assert.Equal(count, inserted);
                Assert.Equal(1, items[0].Id);

                qb.Append("SELECT TOP 1 StringDateProp FROM #tbl");
                string insertedStringDate = await qb.QueryFirstAsync<string>(ct);
                Assert.Equal("20190101", insertedStringDate);

                inTransaction.Cancel = true;
            });
        }

        private List<NoIdentity> BuildNoIdentityItems(int count)
        {
            return Enumerable.Range(0, count).Select(i => new NoIdentity
            {
                Id = $"Not assigned Id for element {i}",
                Name = $"Item {i}",
                StringDateProp = new DateTime(2019, 1, 1),
                DateProp = new DateTime(2019, 1, 1)
            }).ToList();
        }

        private List<WithIdentity> BuildWithIdentityItems(int count)
        {
            return Enumerable.Range(0, count).Select(i => new WithIdentity
            {
                Name = $"Item {i}",
                StringDateProp = new DateTime(2019, 1, 1),
                DateProp = new DateTime(2019, 1, 1)
            }).ToList();
        }
    }
}