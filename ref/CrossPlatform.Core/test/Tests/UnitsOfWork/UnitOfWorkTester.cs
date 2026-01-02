using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.App;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Tests.App;
using Terranova.CrossPlatform.Core.Tests.Data;
using Xunit;

namespace Terranova.CrossPlatform.Core.Tests.UnitsOfWork;

public class UnitOfWorkTester : Tester
{
    [Fact]
    public void CreateUnitOfWorkWithOracleByName()
    {
        var appBuilder = new AppBuilderStub();

        appBuilder.Services.Configure<TrnDataSupportOptions>(DataSupportOptionsServiceStub.LocalDbSectionKey,
                                                    appBuilder.Configuration.GetSection(DataSupportOptionsServiceStub.LocalDbSectionKey));

        appBuilder.Services.Configure<TrnDataSupportOptions>(DataSupportOptionsServiceStub.OracleDbSectionKey,
                                                            appBuilder.Configuration.GetSection(DataSupportOptionsServiceStub.OracleDbSectionKey));

        appBuilder.Services.AddSingleton<IDataSupportOptionsServiceFactoryStub, DataSupportOptionsServiceFactoryStub>();
        appBuilder.Services.TryAddEnumerable(ServiceDescriptor.Transient<ITrnDIInitializeService, DataSupportOptionsInitializerStub>());

        var application = appBuilder.Build();

        var optionsMonitor = application.Services.GetRequiredService<IOptionsMonitor<TrnDataSupportOptions>>();

        Assert.Null(optionsMonitor.CurrentValue.ConnectionString);

        var oracleDataSupportOptions = optionsMonitor.Get(DataSupportOptionsServiceStub.OracleDbSectionKey);

        var factory = application.Services.GetRequiredService<IDataSupportOptionsServiceFactoryStub>();
        var oracleDataSupportOptionsFromFactory = factory[DataSupportOptionsServiceStub.OracleDbSectionKey]();

        Assert.Equal(oracleDataSupportOptions.ConnectionString, oracleDataSupportOptionsFromFactory.ConnectionString);

        using var scope = application.Services.CreateScope();

        var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

        var uow = uowFactory.Create(b => b.UseContext(c => c.Data.UseOracle())).Value;

        var data = uow.Context.Data;

        Assert.Equal(oracleDataSupportOptions.ConnectionString, data.Options.ConnectionString);
    }

    [Fact]
    public void ScopedUnitOfWork()
    {
        using var scope = Application.Services.CreateScope();

        var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

        var firstUow = uowFactory.Create().Value;

        var secondUow = scope.ServiceProvider.GetRequiredService<IUnitOfWorkStub>();

        Assert.Equal(firstUow, secondUow);
    }

    [Fact]
    public void ConnectionIsLost()
    {
        try
        {
            var svcTrnAppOptions = ((ITrnApplication)Application).Options;
            var trnAppOptions = svcTrnAppOptions.GetOptions();
            var trnAppOptionsClone = trnAppOptions.Clone();


            var svcAppOptions = Application.Options;
            var appOptions = svcAppOptions.GetOptions();

            var svcTrnFileStorageOptions = ((ITrnApplication)Application).Options;
            var trnFileStorageOptions = svcTrnFileStorageOptions.GetOptions();
            var trnFileStorageOptionsClone = trnFileStorageOptions.Clone();

            var svcFileStorageOptions = Application.FileStorageOptions;
            var fileStorageOptions = svcFileStorageOptions.GetOptions();

            using var scope = Application.Services.CreateScope();

            var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

            var uow = uowFactory.Create().Value;

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();
            qb.Append("select TOP 1 * from UTE");
            uow.CloseConnection();
            uow.ThrowIfNotConnected();
            qb.Execute();
        }
        catch (TrnCommunicationException ex)
        {
            _ = ex;
            //success
        }
        catch (Exception ex)
        {
            Assert.Fail(ex.Message);
        }
    }

    [Theory]
    [InlineData(0, 1000)]
    public async Task ConnnectionRecoverAsync(int pollingIntervalMsecs, int cancelAfterMsecs)
    {
        using var cts = new CancellationTokenSource(cancelAfterMsecs);

        using var scope = Application.Services.CreateScope();

        var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

        using var uow = uowFactory.Create(b => b.UseContext(c => c.Data
                                                                .ConnectionString("Invalid ConnectionString")
                                                                .DatabaseKind(TrnDatabaseKind.SqlServer))).Value;

        Stopwatch sw = Stopwatch.StartNew();
        await uow.ConnectAndWaitAsync(TimeSpan.FromMilliseconds(pollingIntervalMsecs), cts.Token);

        var elapsed = sw.ElapsedMilliseconds;
        Assert.True(elapsed < cancelAfterMsecs);
    }

    [Fact]
    public void TestTimeoutManagement()
    {
        using var scope = Application.Services.CreateScope();

        var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

        using var uow = uowFactory.Create(b => b.UseContext(c => c.Data.FastQueryTimeout(1))).Value;

        ITrnQueryBuilder qb = uow.CreateQueryBuilder();
        qb.Append("select TOP 1 * from UTE");
        qb.Execute();
    }

    [Fact]
    public void TestParentUnitOfWork()
    {
        using var scope = Application.Services.CreateScope();

        var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

        using var uow = uowFactory.Create().Value;

        ITrnQueryBuilder qb = uow.CreateQueryBuilder();
        qb.Append("select TOP 1 * from UTE");
        qb.Execute();

        var childUowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IChildUnitOfWorkStub>>();

        using var uowChild = childUowFactory.Create(b => b.UseParent(uow)).Value;

        uowChild.Transactional(inTransaction2 =>
        {
            Assert.True(uow.IsTransactionActive);
            Assert.True(uowChild.IsTransactionActive);

            ITrnQueryBuilder qb2 = uow.CreateQueryBuilder();
            qb2.Append("select TOP 1 * from UTE");
            qb2.Execute();

            inTransaction2.Cancel = true;
        });

        Assert.False(uow.IsTransactionActive);
        Assert.False(uowChild.IsTransactionActive);
    }

    [Fact]
    public async Task TestSubsequentTransactions()
    {
        using var scope = Application.Services.CreateScope();

        var uowFactory = scope.ServiceProvider.GetRequiredService<IUnitOfWorkFactoryStub<IUnitOfWorkStub>>();

        using var uow = uowFactory.Create().Value;

        for (int i = 0; i < 2; i++)
        {
            await uow.TransactionalAsync(async inTransaction =>
            {
                Assert.True(uow.IsTransactionActive);

                ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                qb.Append("INSERT INTO CFGNEG(IDN, PARAM, VALPARAM) VALUES(@IDN,@PARAM, @VALPARAM)");
                qb.AddParam("@IDN", 1);
                qb.AddParam("@PARAM", 2);
                qb.AddParam("@VALPARAM", 3);
                await qb.ExecuteAsync(CancellationToken.None);

                inTransaction.Cancel = true;
            });

            Assert.False(uow.IsTransactionActive);
        }
    }
}