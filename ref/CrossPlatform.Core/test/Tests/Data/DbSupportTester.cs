using Microsoft.Extensions.DependencyInjection;
using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Tests.App;
using Xunit;

namespace Terranova.CrossPlatform.Core.Tests.Data
{
    public class DbSupportTester : Tester
    {
        [Fact]
        public void ExtractUserIdFromConnectionString()
        {
            string userId = "system";

            string connectionString = $"Data Source=(DESCRIPTION=(ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST=127.0.0.1)(PORT=1521)))(CONNECT_DATA=(SERVER=DEDICATED)(SERVICE_NAME=xe)));User ID={userId};password=sasasa";

            string schema = connectionString.ExtractValueFromConnectionString("User ID");

            Assert.Equal(userId, schema);
        }

        [Fact(Skip = "Needs specific DB Connection")]
        public void SetCurrentSessionSchema()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create(b => b.UseContext
            (
                c => c
                .Data
                .AppCode($"Terranova.CrossPlatform.Core.{nameof(ApplicationStub)}")
                .ConnectionString("Data Source=(DESCRIPTION=(ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST=127.0.0.1)(PORT=1521)))(CONNECT_DATA=(SERVER=DEDICATED)(SERVICE_NAME=xe)));User ID=system;password=sasasa")
                .DatabaseKind(TrnDatabaseKind.Oracle)
                .MapperBehaviourKind(TrnMapperBehaviourKind.TerranovaAnsiDefaultMapperBehaviour)
            )).Value;

            var qb = uow.CreateQueryBuilder();
        }

        [Fact(Skip = "Needs specific DB Connection")]
        public void TestOracleIsUniqueConstraintViolatedException()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create(b => b.UseContext(c => c.Data.UseOracle())).Value;

            var qb = uow.CreateQueryBuilder();
            qb.Append("CREATE TABLE t1(id int primary key)");
            qb.Execute();

            try
            {
                qb.Append("INSERT INTO t1(id) VALUES(1)");
                qb.Execute();
                qb.Append("INSERT INTO t1(id) VALUES(1)");
                qb.Execute();
            }
            catch (Exception ex)
            {
                Assert.True(uow.Context.Data.IsUniqueConstraintViolatedException(ex));
            }

            qb.Append("DROP TABLE t1");
            qb.Execute();
        }

        [Fact(Skip = "Needs specific DB Connection")]
        public void TestPostgreSQLIsUniqueConstraintViolatedException()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create(b => b.UseContext(c => c.Data.UsePostgreSQL())).Value;

            var qb = uow.CreateQueryBuilder();
            qb.Append("CREATE TABLE public.t1(id integer NOT NULL, PRIMARY KEY(id)); ");
            qb.Execute();
            qb.Append("ALTER TABLE public.t1 OWNER to postgres; ");
            qb.Execute();

            try
            {
                qb.Append("INSERT INTO t1(id) VALUES(1)");
                qb.Execute();
                qb.Append("INSERT INTO t1(id) VALUES(1)");
                qb.Execute();
            }
            catch (Exception ex)
            {
                Assert.True(uow.Context.Data.IsUniqueConstraintViolatedException(ex));
            }

            qb.Append("DROP TABLE t1");
            qb.Execute();
        }

        [Fact(Skip = "Needs specific DB Connection")]
        public void TestSqliteIsUniqueConstraintViolatedException()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create(b => b.UseContext(c => c.Data.UseSqLiteInMemory())).Value;

            var qb = uow.CreateQueryBuilder();
            qb.Append("CREATE TABLE t1(id int primary key)");
            qb.Execute();

            try
            {
                qb.Append("INSERT INTO t1(id) VALUES(1)");
                qb.Execute();
                qb.Append("INSERT INTO t1(id) VALUES(1)");
                qb.Execute();
            }
            catch (Exception ex)
            {
                Assert.True(uow.Context.Data.IsUniqueConstraintViolatedException(ex));
            }

            qb.Append("DROP TABLE t1");
            qb.Execute();
        }

        [Fact(Skip = "Needs specific DB Connection")]
        public void TestSqlServerIsUniqueConstraintViolatedException()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create(b => b.UseContext(c => c.Data.UseLocalSqlServer())).Value;

            var qb = uow.CreateQueryBuilder();
            qb.Append("CREATE TABLE t1(id int primary key)");
            qb.Execute();

            try
            {
                qb.Append("INSERT INTO t1(id) VALUES(1)");
                qb.Execute();
                qb.Append("INSERT INTO t1(id) VALUES(1)");
                qb.Execute();
            }
            catch (Exception ex)
            {
                Assert.True(uow.Context.Data.IsUniqueConstraintViolatedException(ex));
            }

            qb.Append("DROP TABLE t1");
            qb.Execute();
        }
    }
}