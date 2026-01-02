using Microsoft.Extensions.DependencyInjection;
using System.Collections.Generic;
using System.Linq;
using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Xunit;
using TUFramework.TerranovaORM;

namespace Terranova.CrossPlatform.Core.Tests.Data
{
    public partial class QueryBuilderTester
    {
        [Fact]
        public void TestAddFilterClauseIntArrayFilterEquals()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            TrnIntArrayFilter fltIntArray = new TrnIntArrayFilter(1, 2, 3);

            qb.AddFilterClause(fltIntArray, "columnName");

            Assert.Equal(" and (columnName = @columnName1 or columnName = @columnName2 or columnName = @columnName3)", qb.CurrentQuery);

            Assert.Equal("columnName1", qb.Parameters.ElementAt(0).Name);
            Assert.Equal("columnName2", qb.Parameters.ElementAt(1).Name);
            Assert.Equal("columnName3", qb.Parameters.ElementAt(2).Name);
            Assert.Equal(1, qb.Parameters.ElementAt(0).Value);
            Assert.Equal(2, qb.Parameters.ElementAt(1).Value);
            Assert.Equal(3, qb.Parameters.ElementAt(2).Value);
        }

        [Fact]
        public void TestAddFilterClauseIntArrayFilterNotEqual()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            TrnIntArrayFilter fltIntArray = new TrnIntArrayFilter(1, 2, 3) { Mode = TrnFilterMode.NotEqual };

            qb.AddFilterClause(fltIntArray, "columnName");

            Assert.Equal(" and (columnName <> @columnName1 and columnName <> @columnName2 and columnName <> @columnName3)", qb.CurrentQuery);

            Assert.Equal("columnName1", qb.Parameters.ElementAt(0).Name);
            Assert.Equal("columnName2", qb.Parameters.ElementAt(1).Name);
            Assert.Equal("columnName3", qb.Parameters.ElementAt(2).Name);
            Assert.Equal(1, qb.Parameters.ElementAt(0).Value);
            Assert.Equal(2, qb.Parameters.ElementAt(1).Value);
            Assert.Equal(3, qb.Parameters.ElementAt(2).Value);
        }

        [Fact]
        public void TestAddFilterClauseIntArrayFilterGreater()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            TrnIntArrayFilter fltIntArray = new TrnIntArrayFilter(1, 2, 3) { Mode = TrnFilterMode.Greater };

            qb.AddFilterClause(fltIntArray, "columnName");

            Assert.Equal(" and (columnName > @columnName1 or columnName > @columnName2 or columnName > @columnName3)", qb.CurrentQuery);

            Assert.Equal("columnName1", qb.Parameters.ElementAt(0).Name);
            Assert.Equal("columnName2", qb.Parameters.ElementAt(1).Name);
            Assert.Equal("columnName3", qb.Parameters.ElementAt(2).Name);
            Assert.Equal(1, qb.Parameters.ElementAt(0).Value);
            Assert.Equal(2, qb.Parameters.ElementAt(1).Value);
            Assert.Equal(3, qb.Parameters.ElementAt(2).Value);
        }


        [Fact]
        public void TestAddFilterClauseIntArrayFilterGreaterOrEqual()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            TrnIntArrayFilter fltIntArray = new TrnIntArrayFilter(1, 2, 3) { Mode = TrnFilterMode.GreaterOrEqual };

            qb.AddFilterClause(fltIntArray, "columnName");

            Assert.Equal(" and (columnName >= @columnName1 or columnName >= @columnName2 or columnName >= @columnName3)", qb.CurrentQuery);

            Assert.Equal("columnName1", qb.Parameters.ElementAt(0).Name);
            Assert.Equal("columnName2", qb.Parameters.ElementAt(1).Name);
            Assert.Equal("columnName3", qb.Parameters.ElementAt(2).Name);
            Assert.Equal(1, qb.Parameters.ElementAt(0).Value);
            Assert.Equal(2, qb.Parameters.ElementAt(1).Value);
            Assert.Equal(3, qb.Parameters.ElementAt(2).Value);
        }

        [Fact]
        public void TestAddFilterClauseIntArrayFilterLesser()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            TrnIntArrayFilter fltIntArray = new TrnIntArrayFilter(1, 2, 3) { Mode = TrnFilterMode.Lesser };

            qb.AddFilterClause(fltIntArray, "columnName");

            Assert.Equal(" and (columnName < @columnName1 or columnName < @columnName2 or columnName < @columnName3)", qb.CurrentQuery);

            Assert.Equal("columnName1", qb.Parameters.ElementAt(0).Name);
            Assert.Equal("columnName2", qb.Parameters.ElementAt(1).Name);
            Assert.Equal("columnName3", qb.Parameters.ElementAt(2).Name);
            Assert.Equal(1, qb.Parameters.ElementAt(0).Value);
            Assert.Equal(2, qb.Parameters.ElementAt(1).Value);
            Assert.Equal(3, qb.Parameters.ElementAt(2).Value);
        }

        [Fact]
        public void TestAddFilterClauseIntArrayFilterLesserOrEqual()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            TrnIntArrayFilter fltIntArray = new TrnIntArrayFilter(1, 2, 3) { Mode = TrnFilterMode.LesserOrEqual };

            qb.AddFilterClause(fltIntArray, "columnName");

            Assert.Equal(" and (columnName <= @columnName1 or columnName <= @columnName2 or columnName <= @columnName3)", qb.CurrentQuery);

            Assert.Equal("columnName1", qb.Parameters.ElementAt(0).Name);
            Assert.Equal("columnName2", qb.Parameters.ElementAt(1).Name);
            Assert.Equal("columnName3", qb.Parameters.ElementAt(2).Name);
            Assert.Equal(1, qb.Parameters.ElementAt(0).Value);
            Assert.Equal(2, qb.Parameters.ElementAt(1).Value);
            Assert.Equal(3, qb.Parameters.ElementAt(2).Value);
        }

        [Fact]
        public void TestAddFilterClauseIntArrayFilterNull()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            TrnIntArrayFilter fltIntArray = new TrnIntArrayFilter() { Mode = TrnFilterMode.Null };
            qb.AddFilterClause(fltIntArray, "columnName");

            Assert.Equal(" and (columnName IS NULL)", qb.CurrentQuery);

            Assert.Null(qb.Parameters.FirstOrDefault());
        }

        [Fact]
        public void TestAddFilterClauseIntArrayFilterNotNull()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            TrnIntArrayFilter fltIntArray = new TrnIntArrayFilter() { Mode = TrnFilterMode.NotNull };
            qb.AddFilterClause(fltIntArray, "columnName");

            Assert.Equal(" and (columnName IS NOT NULL)", qb.CurrentQuery);

            Assert.Null(qb.Parameters.FirstOrDefault());
        }

        [Fact]
        public void TestAddFilterClauseIntArrayFilterBetween()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            TrnIntArrayFilter fltIntArray = new TrnIntArrayFilter(1, 2);
            fltIntArray.FromValue = new List<int?>() { 4, 5, 6 };
            fltIntArray.ToValue = new List<int?>() { 7, 8 };
            fltIntArray.Mode = TrnFilterMode.Between;
            qb.AddFilterClause(fltIntArray, "columnName");

            Assert.Equal(" and (columnName between @columnName1 and @columnName2 or columnName between @columnName3 and @columnName4)", qb.CurrentQuery);

            Assert.Equal("columnName1", qb.Parameters.ElementAt(0).Name);
            Assert.Equal("columnName2", qb.Parameters.ElementAt(1).Name);
            Assert.Equal("columnName3", qb.Parameters.ElementAt(2).Name);
            Assert.Equal("columnName4", qb.Parameters.ElementAt(3).Name);
            Assert.Equal(4, qb.Parameters.ElementAt(0).Value);
            Assert.Equal(7, qb.Parameters.ElementAt(1).Value);
            Assert.Equal(5, qb.Parameters.ElementAt(2).Value);
            Assert.Equal(8, qb.Parameters.ElementAt(3).Value);
        }

        [Fact]
        public void TestAddFilterClauseLongArrayFilterEquals()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            TrnLongArrayFilter fltLongArray = new TrnLongArrayFilter(1L, 2L, 3L);

            qb.AddFilterClause(fltLongArray, "columnName");

            Assert.Equal(" and (columnName = @columnName1 or columnName = @columnName2 or columnName = @columnName3)", qb.CurrentQuery);

            Assert.Equal("columnName1", qb.Parameters.ElementAt(0).Name);
            Assert.Equal("columnName2", qb.Parameters.ElementAt(1).Name);
            Assert.Equal("columnName3", qb.Parameters.ElementAt(2).Name);
            Assert.Equal(1L, qb.Parameters.ElementAt(0).Value);
            Assert.Equal(2L, qb.Parameters.ElementAt(1).Value);
            Assert.Equal(3L, qb.Parameters.ElementAt(2).Value);
        }

        [Fact]
        public void TestAddFilterClauseLongArrayFilterNotEqual()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            TrnLongArrayFilter fltLongArray = new TrnLongArrayFilter(1L, 2L, 3L) { Mode = TrnFilterMode.NotEqual };

            qb.AddFilterClause(fltLongArray, "columnName");

            Assert.Equal(" and (columnName <> @columnName1 and columnName <> @columnName2 and columnName <> @columnName3)", qb.CurrentQuery);

            Assert.Equal("columnName1", qb.Parameters.ElementAt(0).Name);
            Assert.Equal("columnName2", qb.Parameters.ElementAt(1).Name);
            Assert.Equal("columnName3", qb.Parameters.ElementAt(2).Name);
            Assert.Equal(1L, qb.Parameters.ElementAt(0).Value);
            Assert.Equal(2L, qb.Parameters.ElementAt(1).Value);
            Assert.Equal(3L, qb.Parameters.ElementAt(2).Value);
        }

        [Fact]
        public void TestAddFilterClauseLongArrayFilterGreater()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            TrnLongArrayFilter fltLongArray = new TrnLongArrayFilter(1L, 2L, 3L) { Mode = TrnFilterMode.Greater };

            qb.AddFilterClause(fltLongArray, "columnName");

            Assert.Equal(" and (columnName > @columnName1 or columnName > @columnName2 or columnName > @columnName3)", qb.CurrentQuery);

            Assert.Equal("columnName1", qb.Parameters.ElementAt(0).Name);
            Assert.Equal("columnName2", qb.Parameters.ElementAt(1).Name);
            Assert.Equal("columnName3", qb.Parameters.ElementAt(2).Name);
            Assert.Equal(1L, qb.Parameters.ElementAt(0).Value);
            Assert.Equal(2L, qb.Parameters.ElementAt(1).Value);
            Assert.Equal(3L, qb.Parameters.ElementAt(2).Value);
        }

        [Fact]
        public void TestAddFilterClauseLongArrayFilterGreaterOrEqual()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            TrnLongArrayFilter fltLongArray = new TrnLongArrayFilter(1L, 2L, 3L) { Mode = TrnFilterMode.GreaterOrEqual };

            qb.AddFilterClause(fltLongArray, "columnName");

            Assert.Equal(" and (columnName >= @columnName1 or columnName >= @columnName2 or columnName >= @columnName3)", qb.CurrentQuery);

            Assert.Equal("columnName1", qb.Parameters.ElementAt(0).Name);
            Assert.Equal("columnName2", qb.Parameters.ElementAt(1).Name);
            Assert.Equal("columnName3", qb.Parameters.ElementAt(2).Name);
            Assert.Equal(1L, qb.Parameters.ElementAt(0).Value);
            Assert.Equal(2L, qb.Parameters.ElementAt(1).Value);
            Assert.Equal(3L, qb.Parameters.ElementAt(2).Value);
        }

        [Fact]
        public void TestAddFilterClauseLongArrayFilterLesser()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            TrnLongArrayFilter fltLongArray = new TrnLongArrayFilter(1L, 2L, 3L) { Mode = TrnFilterMode.Lesser };

            qb.AddFilterClause(fltLongArray, "columnName");

            Assert.Equal(" and (columnName < @columnName1 or columnName < @columnName2 or columnName < @columnName3)", qb.CurrentQuery);

            Assert.Equal("columnName1", qb.Parameters.ElementAt(0).Name);
            Assert.Equal("columnName2", qb.Parameters.ElementAt(1).Name);
            Assert.Equal("columnName3", qb.Parameters.ElementAt(2).Name);
            Assert.Equal(1L, qb.Parameters.ElementAt(0).Value);
            Assert.Equal(2L, qb.Parameters.ElementAt(1).Value);
            Assert.Equal(3L, qb.Parameters.ElementAt(2).Value);
        }

        [Fact]
        public void TestAddFilterClauseLongArrayFilterLesserOrEqual()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            TrnLongArrayFilter fltLongArray = new TrnLongArrayFilter(1, 2, 3) { Mode = TrnFilterMode.LesserOrEqual };

            qb.AddFilterClause(fltLongArray, "columnName");

            Assert.Equal(" and (columnName <= @columnName1 or columnName <= @columnName2 or columnName <= @columnName3)", qb.CurrentQuery);

            Assert.Equal("columnName1", qb.Parameters.ElementAt(0).Name);
            Assert.Equal("columnName2", qb.Parameters.ElementAt(1).Name);
            Assert.Equal("columnName3", qb.Parameters.ElementAt(2).Name);
            Assert.Equal(1L, qb.Parameters.ElementAt(0).Value);
            Assert.Equal(2L, qb.Parameters.ElementAt(1).Value);
            Assert.Equal(3L, qb.Parameters.ElementAt(2).Value);
        }

        [Fact]
        public void TestAddFilterClauseLongArrayFilterNull()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            TrnLongArrayFilter fltLongArray = new TrnLongArrayFilter() { Mode = TrnFilterMode.Null };
            qb.AddFilterClause(fltLongArray, "columnName");

            Assert.Equal(" and (columnName IS NULL)", qb.CurrentQuery);

            Assert.Null(qb.Parameters.FirstOrDefault());
        }

        [Fact]
        public void TestAddFilterClauseLongArrayFilterNotNull()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            TrnLongArrayFilter fltLongArray = new TrnLongArrayFilter() { Mode = TrnFilterMode.NotNull };
            qb.AddFilterClause(fltLongArray, "columnName");

            Assert.Equal(" and (columnName IS NOT NULL)", qb.CurrentQuery);

            Assert.Null(qb.Parameters.FirstOrDefault());
        }

        [Fact]
        public void TestAddFilterClauseLongArrayFilterBetween()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            TrnLongArrayFilter fltLongArray = new TrnLongArrayFilter(1L, 2L);
            fltLongArray.FromValue = new List<long?>() { 4L, 5L, 6L };
            fltLongArray.ToValue = new List<long?>() { 7L, 8L };
            fltLongArray.Mode = TrnFilterMode.Between;
            qb.AddFilterClause(fltLongArray, "columnName");

            Assert.Equal(" and (columnName between @columnName1 and @columnName2 or columnName between @columnName3 and @columnName4)", qb.CurrentQuery);

            Assert.Equal("columnName1", qb.Parameters.ElementAt(0).Name);
            Assert.Equal("columnName2", qb.Parameters.ElementAt(1).Name);
            Assert.Equal("columnName3", qb.Parameters.ElementAt(2).Name);
            Assert.Equal("columnName4", qb.Parameters.ElementAt(3).Name);
            Assert.Equal(4L, qb.Parameters.ElementAt(0).Value);
            Assert.Equal(7L, qb.Parameters.ElementAt(1).Value);
            Assert.Equal(5L, qb.Parameters.ElementAt(2).Value);
            Assert.Equal(8L, qb.Parameters.ElementAt(3).Value);
        }

        [Fact]
        public void TestAddFilterClauseFloatArrayFilterGreater()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            TrnFloatArrayFilter fltFloatArray = new TrnFloatArrayFilter(1.1f, 2.2f, 3.3f) { Mode = TrnFilterMode.Greater };

            qb.AddFilterClause(fltFloatArray, "columnName");

            Assert.Equal(" and (columnName > @columnName1 or columnName > @columnName2 or columnName > @columnName3)", qb.CurrentQuery);

            Assert.Equal("columnName1", qb.Parameters.ElementAt(0).Name);
            Assert.Equal("columnName2", qb.Parameters.ElementAt(1).Name);
            Assert.Equal("columnName3", qb.Parameters.ElementAt(2).Name);
            Assert.Equal(1.1f, qb.Parameters.ElementAt(0).Value);
            Assert.Equal(2.2f, qb.Parameters.ElementAt(1).Value);
            Assert.Equal(3.3f, qb.Parameters.ElementAt(2).Value);
        }

        [Fact]
        public void TestAddFilterClauseFloatArrayFilterGreaterOrEqual()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            TrnFloatArrayFilter fltFloatArray = new TrnFloatArrayFilter(1f, 2f, 3f) { Mode = TrnFilterMode.GreaterOrEqual };

            qb.AddFilterClause(fltFloatArray, "columnName");

            Assert.Equal(" and (columnName >= @columnName1 or columnName >= @columnName2 or columnName >= @columnName3)", qb.CurrentQuery);

            Assert.Equal("columnName1", qb.Parameters.ElementAt(0).Name);
            Assert.Equal("columnName2", qb.Parameters.ElementAt(1).Name);
            Assert.Equal("columnName3", qb.Parameters.ElementAt(2).Name);
            Assert.Equal(1f, qb.Parameters.ElementAt(0).Value);
            Assert.Equal(2f, qb.Parameters.ElementAt(1).Value);
            Assert.Equal(3f, qb.Parameters.ElementAt(2).Value);
        }

        [Fact]
        public void TestAddFilterClauseFloatArrayFilterLesser()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            TrnFloatArrayFilter fltFloatArray = new TrnFloatArrayFilter(1f, 2f, 3f) { Mode = TrnFilterMode.Lesser };

            qb.AddFilterClause(fltFloatArray, "columnName");

            Assert.Equal(" and (columnName < @columnName1 or columnName < @columnName2 or columnName < @columnName3)", qb.CurrentQuery);

            Assert.Equal("columnName1", qb.Parameters.ElementAt(0).Name);
            Assert.Equal("columnName2", qb.Parameters.ElementAt(1).Name);
            Assert.Equal("columnName3", qb.Parameters.ElementAt(2).Name);
            Assert.Equal(1f, qb.Parameters.ElementAt(0).Value);
            Assert.Equal(2f, qb.Parameters.ElementAt(1).Value);
            Assert.Equal(3f, qb.Parameters.ElementAt(2).Value);
        }

        [Fact]
        public void TestAddFilterClauseFloatArrayFilterLesserOrEqual()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            TrnFloatArrayFilter fltFloatArray = new TrnFloatArrayFilter(1f, 2f, 3f) { Mode = TrnFilterMode.LesserOrEqual };

            qb.AddFilterClause(fltFloatArray, "columnName");

            Assert.Equal(" and (columnName <= @columnName1 or columnName <= @columnName2 or columnName <= @columnName3)", qb.CurrentQuery);

            Assert.Equal("columnName1", qb.Parameters.ElementAt(0).Name);
            Assert.Equal("columnName2", qb.Parameters.ElementAt(1).Name);
            Assert.Equal("columnName3", qb.Parameters.ElementAt(2).Name);
            Assert.Equal(1f, qb.Parameters.ElementAt(0).Value);
            Assert.Equal(2f, qb.Parameters.ElementAt(1).Value);
            Assert.Equal(3f, qb.Parameters.ElementAt(2).Value);
        }

        [Fact]
        public void TestAddFilterClauseFloatArrayFilterNull()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            TrnFloatArrayFilter fltFloatArray = new TrnFloatArrayFilter() { Mode = TrnFilterMode.Null };
            qb.AddFilterClause(fltFloatArray, "columnName");

            Assert.Equal(" and (columnName IS NULL)", qb.CurrentQuery);

            Assert.Null(qb.Parameters.FirstOrDefault());
        }

        [Fact]
        public void TestAddFilterClauseFloatArrayFilterNotNull()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            TrnFloatArrayFilter fltFloatArray = new TrnFloatArrayFilter() { Mode = TrnFilterMode.NotNull };
            qb.AddFilterClause(fltFloatArray, "columnName");

            Assert.Equal(" and (columnName IS NOT NULL)", qb.CurrentQuery);

            Assert.Null(qb.Parameters.FirstOrDefault());
        }

        [Fact]
        public void TestAddFilterClauseFloatArrayFilterBetween()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            TrnFloatArrayFilter fltFloatArray = new TrnFloatArrayFilter(1f, 2f);
            fltFloatArray.FromValue = new List<float?>() { 4.4f, 5f, 6f };
            fltFloatArray.ToValue = new List<float?>() { 7.7f, 8.8f };
            fltFloatArray.Mode = TrnFilterMode.Between;
            qb.AddFilterClause(fltFloatArray, "columnName");

            Assert.Equal(" and (columnName between @columnName1 and @columnName2 or columnName between @columnName3 and @columnName4)", qb.CurrentQuery);

            Assert.Equal("columnName1", qb.Parameters.ElementAt(0).Name);
            Assert.Equal("columnName2", qb.Parameters.ElementAt(1).Name);
            Assert.Equal("columnName3", qb.Parameters.ElementAt(2).Name);
            Assert.Equal("columnName4", qb.Parameters.ElementAt(3).Name);
            Assert.Equal(4.4f, qb.Parameters.ElementAt(0).Value);
            Assert.Equal(7.7f, qb.Parameters.ElementAt(1).Value);
            Assert.Equal(5f, qb.Parameters.ElementAt(2).Value);
            Assert.Equal(8.8f, qb.Parameters.ElementAt(3).Value);
        }

        [Fact]
        public void TestAddFilterClauseDoubleArrayFilterGreater()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            TrnDoubleArrayFilter fltDoubleArray = new TrnDoubleArrayFilter(1.1d, 2.2d, 3.3d) { Mode = TrnFilterMode.Greater };

            qb.AddFilterClause(fltDoubleArray, "columnName");

            Assert.Equal(" and (columnName > @columnName1 or columnName > @columnName2 or columnName > @columnName3)", qb.CurrentQuery);

            Assert.Equal("columnName1", qb.Parameters.ElementAt(0).Name);
            Assert.Equal("columnName2", qb.Parameters.ElementAt(1).Name);
            Assert.Equal("columnName3", qb.Parameters.ElementAt(2).Name);
            Assert.Equal(1.1d, qb.Parameters.ElementAt(0).Value);
            Assert.Equal(2.2d, qb.Parameters.ElementAt(1).Value);
            Assert.Equal(3.3d, qb.Parameters.ElementAt(2).Value);
        }

        [Fact]
        public void TestAddFilterClauseDoubleArrayFilterGreaterOrEqual()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            TrnDoubleArrayFilter fltDoubleArray = new TrnDoubleArrayFilter(1d, 2d, 3d) { Mode = TrnFilterMode.GreaterOrEqual };

            qb.AddFilterClause(fltDoubleArray, "columnName");

            Assert.Equal(" and (columnName >= @columnName1 or columnName >= @columnName2 or columnName >= @columnName3)", qb.CurrentQuery);

            Assert.Equal("columnName1", qb.Parameters.ElementAt(0).Name);
            Assert.Equal("columnName2", qb.Parameters.ElementAt(1).Name);
            Assert.Equal("columnName3", qb.Parameters.ElementAt(2).Name);
            Assert.Equal(1d, qb.Parameters.ElementAt(0).Value);
            Assert.Equal(2d, qb.Parameters.ElementAt(1).Value);
            Assert.Equal(3d, qb.Parameters.ElementAt(2).Value);
        }

        [Fact]
        public void TestAddFilterClauseDoubleArrayFilterLesser()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            TrnDoubleArrayFilter fltDoubleArray = new TrnDoubleArrayFilter(1d, 2d, 3d) { Mode = TrnFilterMode.Lesser };

            qb.AddFilterClause(fltDoubleArray, "columnName");

            Assert.Equal(" and (columnName < @columnName1 or columnName < @columnName2 or columnName < @columnName3)", qb.CurrentQuery);

            Assert.Equal("columnName1", qb.Parameters.ElementAt(0).Name);
            Assert.Equal("columnName2", qb.Parameters.ElementAt(1).Name);
            Assert.Equal("columnName3", qb.Parameters.ElementAt(2).Name);
            Assert.Equal(1d, qb.Parameters.ElementAt(0).Value);
            Assert.Equal(2d, qb.Parameters.ElementAt(1).Value);
            Assert.Equal(3d, qb.Parameters.ElementAt(2).Value);
        }

        [Fact]
        public void TestAddFilterClauseDoubleArrayFilterLesserOrEqual()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            TrnDoubleArrayFilter fltDoubleArray = new TrnDoubleArrayFilter(1d, 2d, 3d) { Mode = TrnFilterMode.LesserOrEqual };

            qb.AddFilterClause(fltDoubleArray, "columnName");

            Assert.Equal(" and (columnName <= @columnName1 or columnName <= @columnName2 or columnName <= @columnName3)", qb.CurrentQuery);

            Assert.Equal("columnName1", qb.Parameters.ElementAt(0).Name);
            Assert.Equal("columnName2", qb.Parameters.ElementAt(1).Name);
            Assert.Equal("columnName3", qb.Parameters.ElementAt(2).Name);
            Assert.Equal(1d, qb.Parameters.ElementAt(0).Value);
            Assert.Equal(2d, qb.Parameters.ElementAt(1).Value);
            Assert.Equal(3d, qb.Parameters.ElementAt(2).Value);
        }

        [Fact]
        public void TestAddFilterClauseDoubleArrayFilterNull()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            TrnDoubleArrayFilter fltDoubleArray = new TrnDoubleArrayFilter() { Mode = TrnFilterMode.Null };
            qb.AddFilterClause(fltDoubleArray, "columnName");

            Assert.Equal(" and (columnName IS NULL)", qb.CurrentQuery);

            Assert.Null(qb.Parameters.FirstOrDefault());
        }

        [Fact]
        public void TestAddFilterClauseDoubleArrayFilterNotNull()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            TrnDoubleArrayFilter fltDoubleArray = new TrnDoubleArrayFilter() { Mode = TrnFilterMode.NotNull };
            qb.AddFilterClause(fltDoubleArray, "columnName");

            Assert.Equal(" and (columnName IS NOT NULL)", qb.CurrentQuery);

            Assert.Null(qb.Parameters.FirstOrDefault());
        }

        [Fact]
        public void TestAddFilterClauseDoubleArrayFilterBetween()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            TrnDoubleArrayFilter fltDoubleArray = new TrnDoubleArrayFilter();
            fltDoubleArray.FromValue = new List<double?>() { 4.4d, 5d, 6d };
            fltDoubleArray.ToValue = new List<double?>() { 7.7d, 8.8d };
            fltDoubleArray.Mode = TrnFilterMode.Between;
            qb.AddFilterClause(fltDoubleArray, "columnName");

            Assert.Equal(" and (columnName between @columnName1 and @columnName2 or columnName between @columnName3 and @columnName4)", qb.CurrentQuery);

            Assert.Equal("columnName1", qb.Parameters.ElementAt(0).Name);
            Assert.Equal("columnName2", qb.Parameters.ElementAt(1).Name);
            Assert.Equal("columnName3", qb.Parameters.ElementAt(2).Name);
            Assert.Equal("columnName4", qb.Parameters.ElementAt(3).Name);
            Assert.Equal(4.4d, qb.Parameters.ElementAt(0).Value);
            Assert.Equal(7.7d, qb.Parameters.ElementAt(1).Value);
            Assert.Equal(5d, qb.Parameters.ElementAt(2).Value);
            Assert.Equal(8.8d, qb.Parameters.ElementAt(3).Value);
        }

        [Fact]
        public void TestAddFilterClauseDateTimeOffsetFilterNull()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            TrnDateTimeOffsetFilter flt = new()
            {
                Mode = TrnFilterMode.Null
            };

            qb.AddFilterClause(flt, "columnName");

            Assert.Equal(" and columnName IS NULL", qb.CurrentQuery);
            Assert.Null(qb.Parameters.FirstOrDefault());
        }

        [Fact]
        public void TestAddFilterClauseDateTimeOffsetFilterNotNull()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            TrnDateTimeOffsetFilter flt = new()
            {
                Mode = TrnFilterMode.NotNull
            };

            qb.AddFilterClause(flt, "columnName");

            Assert.Equal(" and columnName IS NOT NULL", qb.CurrentQuery);
            Assert.Null(qb.Parameters.FirstOrDefault());
        }

        [Fact]
        public void TestAddFilterClauseDateTimeOffsetFilterBetween()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            TimeSpan offset = new(2, 0, 0);

            TrnDateTimeOffsetFilter flt = new()
            {
                FromValue = new DateTimeOffset(2024, 11, 16, 12, 30, 0, offset),
                ToValue = new DateTimeOffset(2024, 11, 17, 12, 30, 0, offset),
                Mode = TrnFilterMode.Between
            };

            qb.AddFilterClause(flt, "columnName");

            Assert.Equal(" and columnName between @dbFrom1 and @dbTo2", qb.CurrentQuery);
            Assert.Equal("dbFrom1", qb.Parameters.ElementAt(0).Name);
            Assert.Equal("dbTo2", qb.Parameters.ElementAt(1).Name);
            Assert.Equal(flt.FromValue, qb.Parameters.ElementAt(0).Value);
            Assert.Equal(flt.ToValue, qb.Parameters.ElementAt(1).Value);
        }

        [Fact]
        public void TestAddFilterClauseDateTimeOffsetFilterEqual()
        {
            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            using var uow = uowFactory.Create().Value;

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            TimeSpan offset = new(2, 0, 0);

            TrnDateTimeOffsetFilter flt = new()
            {
                Value = new DateTimeOffset(2024, 11, 16, 12, 30, 0, offset),
                Mode = TrnFilterMode.Equal
            };

            qb.AddFilterClause(flt, "columnName");

            Assert.Equal(" and columnName = @columnName1", qb.CurrentQuery);
            Assert.Equal("columnName1", qb.Parameters.Single().Name);
            Assert.Equal(flt.Value, qb.Parameters.Single().Value);
        }
    }
}
