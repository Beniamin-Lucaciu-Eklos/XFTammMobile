using Microsoft.Extensions.DependencyInjection;
using Terranova.AspNetCore.Abstractions;
using Terranova.AspNetCore.Data;
using Terranova.AspNetCore.EIP;
using Xunit;
using Xunit.Abstractions;

namespace Terranova.CrossPlatform.Core.TEIPA.Testing.Extensions.Tests.Fakes;

public class DefaultMockesTester : TrnFixturedTester<TestApp>
{
    private const string Mode = "MDM";
    private const string Idn = "0101";

    public DefaultMockesTester(TrnFixture<TestApp> fixture, ITestOutputHelper outputHelper)
        : base(fixture, outputHelper)
    {
    }

    protected override void OnBuildFakes(TrnFakesBuilder builder)
    {
        base.OnBuildFakes(builder);

        builder
            .MockTestLogger(OutputHelper)
            .MockConnectionConfig<TestDbContext>(() => TestDbContext.LocalConnectionString, () => ProviderType.SqlServer)
            .MockUser(TestDbContext.TestUserName)
            .MockModeContext<TestDbContext>(() => Mode, () => Idn)
            .MockDateTimeProvider();
    }

    [Fact]
    public void Mock_ConnectionConfig()
    {
        using var scope = Fixture.Services.CreateTestScope<FakesTestScope>();

        var service = scope.ServiceProvider.GetRequiredService<IDbConnectionConfig<TestDbContext>>();

        Assert.Equal(TestDbContext.LocalConnectionString, service.ConnectionString);
    }

    [Fact]
    public void Mock_User()
    {
        using var scope = Fixture.Services.CreateTestScope<FakesTestScope>();

        var service = scope.ServiceProvider.GetRequiredService<IEIPUserContext>();

        Assert.Equal(TestDbContext.TestUserName, service.GetUserCode());
        Assert.Equal(TestDbContext.TestUserName, service.GetUsername());
    }

    [Fact]
    public void Mock_ModeContext()
    {
        using var scope = Fixture.Services.CreateTestScope<FakesTestScope>();

        var service = scope.ServiceProvider.GetRequiredService<IModeContext>();

        Assert.Equal(Mode, service.Mode);
        Assert.Equal(Idn, service.IDN);
    }
}