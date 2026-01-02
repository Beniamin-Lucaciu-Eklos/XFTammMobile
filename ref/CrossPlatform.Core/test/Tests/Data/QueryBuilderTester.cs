using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Tests.Dto;
using Terranova.CrossPlatform.Core.Tests.Model;
using Xunit;
using static Terranova.CrossPlatform.Core.Tests.SampleConstants;

namespace Terranova.CrossPlatform.Core.Tests.Data
{
    public partial class QueryBuilderTester : Tester
    {
        [Fact]
        public void TestTimeoutManagement()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            const int timeoutOf50Seconds = 50;
            ITrnQueryBuilder qb = uow.CreateQueryBuilder();
            qb.Timeout = timeoutOf50Seconds;
            qb.Append("select 'dummy' as dummy");
            qb.Execute();
            Assert.Equal(timeoutOf50Seconds, qb.Timeout);
            qb.Append("select 'another query for dummy' as dummy");
            qb.Execute();
            Assert.Equal(timeoutOf50Seconds, qb.Timeout);
        }

        [Fact]
        public void TestGuidFilters()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            TrnGuidFilter fltGuid;
            TrnStringFilter fltGuidAsString;

            fltGuid = new TrnGuidFilter(null);
            fltGuidAsString = fltGuid.ToStringFilter();
            Assert.NotNull(fltGuidAsString);

            fltGuid = new TrnGuidFilter(Guid.NewGuid());
            fltGuidAsString = fltGuid.ToStringFilter();
            Assert.Equal(fltGuid.Value, Guid.Parse(fltGuidAsString.Value));

            TrnGuidArrayFilter fltGuidArray;
            TrnStringArrayFilter fltGuidArrayAsString;

            fltGuidArray = new TrnGuidArrayFilter(null);
            fltGuidArrayAsString = fltGuidArray.ToStringArrayFilter();
            Assert.NotNull(fltGuidArrayAsString);

            fltGuidArray = new TrnGuidArrayFilter(new Guid?[] { null, null });
            Assert.False(fltGuidArray.IsValid);

            fltGuidArray = new TrnGuidArrayFilter(new Guid?[] { Guid.NewGuid(), Guid.NewGuid() });
            fltGuidArrayAsString = fltGuidArray.ToStringArrayFilter(); ;

            for (int i = 0; i < fltGuidArray.Value.Count; i++)
                Assert.Equal(fltGuidArray.Value[i], fltGuidArrayAsString.Value[i] is not null ? Guid.Parse(fltGuidArrayAsString.Value[i]) : (Guid?)null);

            ITrnQueryBuilder qbGuid = uow.CreateQueryBuilder().AddFilterClause(fltGuid, "TableName.ColumnName");
            Assert.Equal(" and TableName.ColumnName = @ColumnName1", qbGuid.CurrentQuery);
            Assert.Equal(fltGuid.Value.ToString(), qbGuid.Parameters.First(x => x.Name == "ColumnName1").Value);

            ITrnQueryBuilder qbGuidArray = uow.CreateQueryBuilder().AddFilterClause(fltGuidArray, "TableName.ColumnName");
            Assert.Equal(" and TableName.ColumnName in (@ColumnName1,@ColumnName2)", qbGuidArray.CurrentQuery);
            for (int i = 0; i < fltGuidArray.Value.Count; i++)
                Assert.Equal(fltGuidArray.Value[i].ToString(), qbGuidArray.Parameters.ElementAt(i).Value);
        }

        [Fact]
        public void TestModelKeyFilterOneId()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            string id = new SampleModelKey
            {
                IDH = "0001",
                SampleEnumValue = Dto.SampleEnum.Second,
                DTG = DateTime.Now
            }
                .GetId(uow.Encryptor);

            TrnModelKeyArrayFilter<SampleModelKey> filter;

            filter = new TrnModelKeyArrayFilter<SampleModelKey>(id, uow.Encryptor);
            ITrnQueryBuilder qbWithoutTableNames = uow.CreateQueryBuilder().AddFilterClause(filter);
            Assert.Equal(" and (1=1 and IDH = @IDH1 and SampleEnumValue = @SampleEnumValue2 and DTG = @DTG3)", qbWithoutTableNames.CurrentQuery);
            Assert.Equal(3, qbWithoutTableNames.Parameters.Count);

            filter = new TrnModelKeyArrayFilter<SampleModelKey>(id, uow.Encryptor);
            ITrnQueryBuilder qbWithTableName = uow.CreateQueryBuilder().AddFilterClause(filter, "TABLE");
            Assert.Equal(" and (1=1 and TABLE.IDH = @IDH1 and TABLE.SampleEnumValue = @SampleEnumValue2 and TABLE.DTG = @DTG3)", qbWithTableName.CurrentQuery);
            Assert.Equal(3, qbWithTableName.Parameters.Count);

            filter = new TrnModelKeyArrayFilter<SampleModelKey>(id, uow.Encryptor);
            ITrnQueryBuilder qbWithTableNames = uow.CreateQueryBuilder().AddFilterClause(filter, "TABLEIDH", "TABLELNG", "TABLEDTG");
            Assert.Equal(" and (1=1 and TABLEIDH.IDH = @IDH1 and TABLELNG.SampleEnumValue = @SampleEnumValue2 and TABLEDTG.DTG = @DTG3)", qbWithTableNames.CurrentQuery);
            Assert.Equal(3, qbWithTableNames.Parameters.Count);

            Assert.Throws<ArgumentException>(() =>
            {
                filter = new TrnModelKeyArrayFilter<SampleModelKey>(id, uow.Encryptor);
                ITrnQueryBuilder qbWithWrongTableNames = uow.CreateQueryBuilder().AddFilterClause(filter, "TABLEIDH", "TABLELNG");
            });
        }

        [Fact]
        public void TestModelKeyFilterManyId()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            List<string> iditems = new List<string>();

            iditems.Add(new SampleModelKey
            {
                IDH = "0001",
                SampleEnumValue = Dto.SampleEnum.First,
                DTG = DateTime.Now
            }
            .GetId(uow.Encryptor));

            iditems.Add(new SampleModelKey
            {
                IDH = "0002",
                SampleEnumValue = Dto.SampleEnum.Second,
                DTG = DateTime.MinValue
            }
            .GetId(uow.Encryptor));

            TrnModelKeyArrayFilter<SampleModelKey> filter;

            filter = new TrnModelKeyArrayFilter<SampleModelKey>(iditems, uow.Encryptor);
            ITrnQueryBuilder qbWithoutTableNames = uow.CreateQueryBuilder().AddFilterClause(filter);
            Assert.Equal(" and ((1=1 and IDH = @IDH1 and SampleEnumValue = @SampleEnumValue2 and DTG = @DTG3) or (1=1 and IDH = @IDH4 and SampleEnumValue = @SampleEnumValue5 and DTG = @DTG6))", qbWithoutTableNames.CurrentQuery);
            Assert.Equal(6, qbWithoutTableNames.Parameters.Count);

            filter = new TrnModelKeyArrayFilter<SampleModelKey>(iditems, uow.Encryptor);
            ITrnQueryBuilder qbWithTableName = uow.CreateQueryBuilder().AddFilterClause(filter, "TABLE");
            Assert.Equal(" and ((1=1 and TABLE.IDH = @IDH1 and TABLE.SampleEnumValue = @SampleEnumValue2 and TABLE.DTG = @DTG3) or (1=1 and TABLE.IDH = @IDH4 and TABLE.SampleEnumValue = @SampleEnumValue5 and TABLE.DTG = @DTG6))", qbWithTableName.CurrentQuery);
            Assert.Equal(6, qbWithTableName.Parameters.Count);

            filter = new TrnModelKeyArrayFilter<SampleModelKey>(iditems, uow.Encryptor);
            ITrnQueryBuilder qbWithTableNames = uow.CreateQueryBuilder().AddFilterClause(filter, "TABLEIDH", "TABLELNG", "TABLEDTG");
            Assert.Equal(" and ((1=1 and TABLEIDH.IDH = @IDH1 and TABLELNG.SampleEnumValue = @SampleEnumValue2 and TABLEDTG.DTG = @DTG3) or (1=1 and TABLEIDH.IDH = @IDH4 and TABLELNG.SampleEnumValue = @SampleEnumValue5 and TABLEDTG.DTG = @DTG6))", qbWithTableNames.CurrentQuery);
            Assert.Equal(6, qbWithTableNames.Parameters.Count);

            Assert.Throws<ArgumentException>(() =>
            {
                filter = new TrnModelKeyArrayFilter<SampleModelKey>(iditems, uow.Encryptor);
                ITrnQueryBuilder qbWithWrongTableNames = uow.CreateQueryBuilder().AddFilterClause(filter, "TABLEIDH", "TABLELNG");
            });
        }

        [Fact]
        public void TestContainsClauseWithStringArray()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            TrnStringArrayFilter filter = new TrnStringArrayFilter(new string[] { "Item1", "Item2" });

            qb.AddFilterContainsClause(filter, "columnName");

            Assert.Equal(" and (columnName like '%'  +  @columnName1  +  '%' or columnName like '%'  +  @columnName2  +  '%')", qb.CurrentQuery);

            Assert.Equal("columnName1", qb.Parameters.First().Name);
            Assert.Equal("Item1", qb.Parameters.First().Value);
            Assert.Equal("columnName2", qb.Parameters.Skip(1).First().Name);
            Assert.Equal("Item2", qb.Parameters.Skip(1).First().Value);
        }

        [Fact]
        public void TestContainsClauseWithEnums()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            TrnEnumArrayFilter<SampleEnum> filter = new TrnEnumArrayFilter<SampleEnum>(new SampleEnum[] { SampleEnum.First, SampleEnum.Second });

            qb.AddFilterContainsClause(filter, "OPE.SampleColumn");

            Assert.Equal(" and (OPE.SampleColumn like '%'  +  @SampleColumn1  +  '%' or OPE.SampleColumn like '%'  +  @SampleColumn2  +  '%')", qb.CurrentQuery);

            Assert.Equal("SampleColumn1", qb.Parameters.First().Name);
            Assert.Equal("1", qb.Parameters.First().Value);
            Assert.Equal("SampleColumn2", qb.Parameters.Skip(1).First().Name);
            Assert.Equal("2", qb.Parameters.Skip(1).First().Value);
        }

        [Fact]
        public void TestTopClause()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            string sql = "select * from (select 'column1' as C1 union select 'column2' as C2) as C1C2 where 1=1";
            qb.Append(sql);

            qb.ApplyTopClause(10);

            qb.Execute();

            switch (uow.Context.Data.Options.DatabaseKind)
            {
                case TrnDatabaseKind.SqlServer:
                    Assert.Equal("select top 10 * from (select 'column1' as C1 union select 'column2' as C2) as C1C2 where 1=1", qb.LastQuery);
                    break;

                case TrnDatabaseKind.Oracle:
                    Assert.Equal("select * from (select 'column1' as C1 union select 'column2' as C2) as C1C2 where 1=1 and rownum<=10", qb.LastQuery);
                    break;

                case TrnDatabaseKind.PostgreSQL:
                    Assert.Equal("select * from (select 'column1' as C1 union select 'column2' as C2) as C1C2 where 1=1 limit 10", qb.LastQuery);
                    break;
            }

            qb.Reset();

            sql = "select * from (select 'column1' as C1 union select 'column2' as C2) as C1C2";
            qb.Append(sql);

            qb.ApplyTopClause(10, true);

            qb.Execute();

            switch (uow.Context.Data.Options.DatabaseKind)
            {
                case TrnDatabaseKind.SqlServer:
                    Assert.Equal("select top 10 * from (select 'column1' as C1 union select 'column2' as C2) as C1C2", qb.LastQuery);
                    break;

                case TrnDatabaseKind.Oracle:
                    Assert.Equal("select * from (select 'column1' as C1 union select 'column2' as C2) as C1C2 where 1=1 and rownum<=10", qb.LastQuery);
                    break;

                case TrnDatabaseKind.PostgreSQL:
                    Assert.Equal("select * from (select 'column1' as C1 union select 'column2' as C2) as C1C2 limit 10", qb.LastQuery);
                    break;
            }
        }

        [Fact]
        public void TestGenericExecuteScalar()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            uow.Transactional(inTransaction =>
            {
                ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                var kop = SampleSqlQueries.AppendInsertOPEQuery(qb);
                qb.ExecuteScalar();

                SampleSqlQueries.AppendCountOPEQuery(qb, kop);
                var actualRowsCount = qb.ExecuteScalar<int>();
                Assert.Equal(1, actualRowsCount);

                SampleSqlQueries.AppendSelectOPEQuery(qb, kop);
                string actualUsername = qb.ExecuteScalar<string>();
                Assert.Equal(SampleUserName, actualUsername);

                SampleSqlQueries.AppendSelectOPEQuery(qb, kop);
                object actualUsernameAsObject = qb.ExecuteScalar();
                Assert.Equal(SampleUserName, actualUsernameAsObject);

                inTransaction.Cancel = true;
            },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.Fail(afterRollbackByError.Exception.Message);
                });
        }

        [Fact]
        public async Task TestObjectExecuteScalarAsync()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            var ct = CancellationToken.None;

            await uow.TransactionalAsync(async inTransaction =>
            {
                ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                var kop = SampleSqlQueries.AppendInsertOPEQuery(qb);
                await qb.ExecuteScalarAsync(ct);

                SampleSqlQueries.AppendCountOPEQuery(qb, kop);
                var actualRowsCount = await qb.ExecuteScalarAsync<int>(ct);
                Assert.Equal(1, actualRowsCount);

                SampleSqlQueries.AppendSelectOPEQuery(qb, kop);
                var actualUsername = await qb.ExecuteScalarAsync<string>(ct);
                Assert.Equal(SampleUserName, actualUsername);

                SampleSqlQueries.AppendSelectOPEQuery(qb, kop);
                var actualUsername2 = await qb.ExecuteScalarAsync(ct);
                Assert.Equal(SampleUserName, actualUsername2);

                inTransaction.Cancel = true;
            },
            afterCommit => Task.CompletedTask,
            afterRollbackByError =>
            {
                throw afterRollbackByError.Exception;
            });
        }

        [Fact]
        public async Task TestExecuteAsync()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            var ct = CancellationToken.None;

            await uow.TransactionalAsync(async inTransaction =>
            {
                ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                qb.Append("select 1");
                var rowsAffected = await qb.ExecuteAsync(ct);
                Assert.Equal(-1, rowsAffected);

                inTransaction.Cancel = true;
            },
            afterCommit => Task.CompletedTask,
            afterRollbackByError =>
            {
                Assert.Fail(afterRollbackByError.Exception.Message);
                return Task.CompletedTask;
            });
        }

        [Fact]
        public async Task TestAsyncMethodsAsync()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            var ct = CancellationToken.None;

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();
            qb.Append("select count(*) from CAL");
            var count = await qb.ExecuteScalarAsync<int>(ct);
            Assert.True(count > 0);
        }

        [Fact]
        public void TestExecuteLoad()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            var ct = CancellationToken.None;

            uow.Transactional(inTransaction =>
            {
                ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                SampleSqlQueries.AppendInsertCFGNEGQuery(qb);
                qb.ExecuteScalar();

                qb.AppendSelectQuery<CFGNEG>();
                var cFGNEG = qb.Load<CFGNEG>();
                Assert.NotNull(cFGNEG);

                qb.AppendSelectQuery<CFGNEG>();
                var cFGNEG2 = qb.Load<CFGNEG>();
                Assert.NotNull(cFGNEG2);

                inTransaction.Cancel = true;
            },
            afterCommit => { },
            afterRollbackByError =>
            {
                Assert.Fail(afterRollbackByError.Exception.Message);
            });
        }

        [Fact]
        public void TestExecuteSearch()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            uow.Transactional(inTransaction =>
            {
                ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                SampleSqlQueries.AppendInsertCFGNEGQuery(qb);
                qb.ExecuteScalar();

                qb.AppendSelectQuery<CFGNEG>();
                var cfgs = qb.Search<CFGNEG>();
                Assert.True(cfgs?.Count > 0);

                inTransaction.Cancel = true;
            },
            afterCommit => { },
            afterRollbackByError =>
            {
                Assert.Fail(afterRollbackByError.Exception.Message);
            });
        }

        [Fact]
        public void TestExecuteReader()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            uow.Transactional(inTransaction =>
            {
                ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                SampleSqlQueries.AppendInsertCFGNEGQuery(qb);
                qb.ExecuteScalar();

                qb.AppendSelectQuery<CFGNEG>();
                qb.ApplyTopClause(1);
                using (var dr = qb.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        string idn = dr.GetString(0);
                        Assert.NotNull(idn);
                    }
                }

                qb.AppendSelectQuery<CFGNEG>();
                qb.ApplyTopClause(1);
                using (var dr2 = qb.ExecuteReader())
                {
                    while (dr2.Read())
                    {
                        string idn = dr2.GetString(0);
                        Assert.NotNull(idn);
                    }
                }

                inTransaction.Cancel = true;
            },
            afterCommit => { },
            afterRollbackByError =>
            {
                Assert.Fail(afterRollbackByError.Exception.Message);
            });
        }

        [Fact]
        public void TestExecuteQueryMethods()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            uow.Transactional(inTransaction =>
            {
                ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                string helloWorld = "Hello World";
                qb.Append($"SELECT '{helloWorld}'");
                var helloWorldString = qb.Query<string>().Single();
                Assert.Equal(helloWorldString, helloWorld);

                qb.Reset();
                qb.AppendSelectQuery<CAL>();
                qb.ApplyTopClause(1);
                var cal = qb.Query<CAL>().FirstOrDefault();
                Assert.NotNull(cal);

                inTransaction.Cancel = true;
            },
            afterCommit => { },
            afterRollbackByError =>
            {
                Assert.Fail(afterRollbackByError.Exception.Message);
            });
        }

        [Fact(Skip = "To complete")]
        public async Task TestQueryMethods()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            var ct = CancellationToken.None;

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();
            qb.AppendSelectQuery<CAL>();
            var cal = qb.QueryFirst<CAL>();
            Assert.NotNull(cal);

            qb.Reset();
            qb.AppendSelectQuery<CFGNEG>();
            var cfgnegAsync = await qb.QueryFirstAsync<CFGNEG>(ct);
            Assert.NotNull(cfgnegAsync);

            qb.Reset();
            qb.AppendSelectQuery<OPE>();
            TrnEnumArrayFilter<SampleEnum> filter = new TrnEnumArrayFilter<SampleEnum>(new SampleEnum[] { SampleEnum.Second });
            qb.AddFilterContainsClause(filter, "LKS");
            var ope = await qb.QueryFirstOrDefaultAsync<OPE>(ct);
            Assert.Null(ope);
        }

        [Fact]
        public async Task TestTransactionalAsyncFailed()
        {
            await Assert.ThrowsAsync<SqlException>(async () =>
            {
                using var scope = Application.Services.CreateScope();

                var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

                using var uow = uowFactory.Create().Value;

                var ct = CancellationToken.None;

                await uow.TransactionalAsync(async inTransaction =>
                {
                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                    qb.Append("SELECT TOP 1 StringDateProp FROM #tbl");
                    string insertedStringDate = await qb.QueryFirstAsync<string>(ct);
                    Assert.Equal("20190101", insertedStringDate);

                    inTransaction.Cancel = true;
                });
            });
        }

        [Fact]
        public async Task TestLastParametersWithWrongParametNames()
        {
            await Assert.ThrowsAsync<SqlException>(async () =>
            {
                using var scope = Application.Services.CreateScope();

                var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

                using var uow = uowFactory.Create().Value;

                var ct = CancellationToken.None;

                ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                qb.Append("INSERT INTO CFGNEG(IDN, PARAM, VALPARAM) VALUES(@IDN,@PARAM, @VALPARAM)");
                qb.AddParam("@IDN", 1);
                qb.AddParam("@IDN1", 2);
                qb.AddParam("@IDN2", 3);

                await qb.ExecuteAsync(ct);
            });
        }

        [Fact]
        public async Task TestDateTimeOffsetFilter()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            await uow.TransactionalAsync(async inTransaction =>
            {
                inTransaction.Cancel = true;

                var ct = CancellationToken.None;

                ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                qb.Append(@"
                    CREATE TABLE TestTable (
                        Id INT IDENTITY(1, 1) PRIMARY KEY,
                        Description nvarchar(255),
                        DateTime datetimeoffset
                    )
                ");
                await qb.ExecuteAsync(ct);

                qb.Append(@"
                    INSERT INTO TestTable
                        (Description, DateTime)
                    VALUES
                        ('null date', null),
                        ('date1', @date1),
                        ('date2', @date2),
                        ('date3', @date3)
                ");
                qb.AddParam("date1", new DateTimeOffset(2020, 1, 1, 0, 0, 0, TimeSpan.Zero));
                qb.AddParam("date2", new DateTimeOffset(2024, 11, 16, 10, 30, 0, new TimeSpan(2, 0, 0)));
                qb.AddParam("date3", new DateTimeOffset(2024, 11, 17, 10, 30, 0, new TimeSpan(2, 0, 0)));
                await qb.ExecuteAsync(ct);

                IEnumerable<TestTable> resultItems;

                var nullFilter = new TrnDateTimeOffsetFilter()
                {
                    Mode = TrnFilterMode.Null
                };
                qb.AppendSelectQuery<TestTable>();
                qb.AddFilterClause(nullFilter, "DateTime");
                resultItems = await qb.QueryAsync<TestTable>(ct);
                Assert.Single(resultItems);
                Assert.Equal("null date", resultItems.Single().Description);

                var notNullFilter = new TrnDateTimeOffsetFilter()
                {
                    Mode = TrnFilterMode.NotNull
                };
                qb.AppendSelectQuery<TestTable>();
                qb.AddFilterClause(notNullFilter, "DateTime");
                resultItems = await qb.QueryAsync<TestTable>(ct);
                Assert.Equal(3, resultItems.Count());

                var equalFilter = new TrnDateTimeOffsetFilter()
                {
                    Value = new DateTimeOffset(2024, 11, 16, 9, 30, 0, new TimeSpan(1, 0, 0)),
                    Mode = TrnFilterMode.Equal
                };
                qb.AppendSelectQuery<TestTable>();
                qb.AddFilterClause(equalFilter, "DateTime");
                resultItems = await qb.QueryAsync<TestTable>(ct);
                Assert.Single(resultItems);
                Assert.Equal("date2", resultItems.Single().Description);

                var betweenFilter = new TrnDateTimeOffsetFilter()
                {
                    FromValue = new DateTimeOffset(2024, 11, 16, 11, 30, 0, new TimeSpan(3, 0, 0)),
                    ToValue = new DateTimeOffset(2024, 11, 18, 0, 0, 0, new TimeSpan(2, 0, 0)),
                    Mode = TrnFilterMode.Between
                };
                qb.AppendSelectQuery<TestTable>();
                qb.AddFilterClause(betweenFilter, "DateTime");
                resultItems = await qb.QueryAsync<TestTable>(ct);
                Assert.Equal(2, resultItems.Count());
            });
        }

        private class TestTable
        {
            public int Id { get; set; }
            public string Description { get; set; }
            public DateTimeOffset? DateTime { get; set; }
        }
    }
}