using Microsoft.Extensions.DependencyInjection;
using Xunit;
using Xunit.Abstractions;

namespace Terranova.CrossPlatform.Core.TEIPA.Testing.Extensions.Tests.Fakes;

public class FakesFactoryTester : TrnFixturedTester<TestApp>
{
    public FakesFactoryTester(TrnFixture<TestApp> fixture, ITestOutputHelper outputHelper)
        : base(fixture, outputHelper)
    {
    }

    protected override void OnBuildFakes(TrnFakesBuilder builder)
    {
        base.OnBuildFakes(builder);

        builder.Services.AddTransient<ISampleService, SampleServiceA>();

        builder.Fake<ISampleService, SampleServiceB>(enabled: false);
        builder.Fake<ISampleService, SampleServiceC>(enabled: false);
    }

    [Fact]
    public void FakeDisableAll()
    {
        using var scope = Fixture.Services.CreateTestScope<FakesTestScope>();

        var service = scope.ServiceProvider.GetRequiredService<ISampleService>();

        Assert.Equal(typeof(SampleServiceA), service.GetType());

        scope.Descriptors.Enable<ISampleService>();

        var serviceC = scope.ServiceProvider.GetRequiredService<ISampleService>();
        Assert.Equal(typeof(SampleServiceC), serviceC.GetType());

        scope.Descriptors.EnableSpecificFake<SampleServiceC>();

        serviceC = scope.ServiceProvider.GetRequiredService<ISampleService>();
        Assert.Equal(typeof(SampleServiceC), serviceC.GetType());

        scope.Descriptors.EnableSpecificFake<SampleServiceB>();

        var serviceB = scope.ServiceProvider.GetRequiredService<ISampleService>();
        Assert.Equal(typeof(SampleServiceB), serviceB.GetType());
    }

    [Fact]
    public void FakeEnableSampleServiceB()
    {
        using var scope = Fixture.Services.CreateTestScope<FakesTestScope>();

        scope.Descriptors.EnableSpecificFake<SampleServiceB>();

        var serviceB = scope.ServiceProvider.GetRequiredService<ISampleService>();
        Assert.Equal(typeof(SampleServiceB), serviceB.GetType());
    }

    [Fact]
    public void FakeEnableSampleServiceC()
    {
        using var scope = Fixture.Services.CreateTestScope<FakesTestScope>();

        scope.Descriptors.EnableSpecificFake<SampleServiceC>();

        var serviceC = scope.ServiceProvider.GetRequiredService<ISampleService>();
        Assert.Equal(typeof(SampleServiceC), serviceC.GetType());
    }

    [Fact]
    public void FakeEnableDisableSpecificFake()
    {
        using var scope = Fixture.Services.CreateTestScope<FakesTestScope>();

        var service = scope.ServiceProvider.GetRequiredService<ISampleService>();

        Assert.Equal(typeof(SampleServiceA), service.GetType());

        scope.Descriptors.Enable<ISampleService>();

        var serviceC = scope.ServiceProvider.GetRequiredService<ISampleService>();
        Assert.Equal(typeof(SampleServiceC), serviceC.GetType());

        scope.Descriptors.EnableSpecificFake<SampleServiceC>();

        serviceC = scope.ServiceProvider.GetRequiredService<ISampleService>();
        Assert.Equal(typeof(SampleServiceC), serviceC.GetType());

        scope.Descriptors.EnableSpecificFake<SampleServiceB>();

        var serviceB = scope.ServiceProvider.GetRequiredService<ISampleService>();
        Assert.Equal(typeof(SampleServiceB), serviceB.GetType());
    }

    [Fact]
    public void FakeEnableDisable()
    {
        using var scope = Fixture.Services.CreateTestScope<FakesTestScope>();

        var service = scope.ServiceProvider.GetRequiredService<ISampleService>();

        Assert.Equal(typeof(SampleServiceA), service.GetType());

        scope.Descriptors.Enable<ISampleService>();

        var serviceC = scope.ServiceProvider.GetRequiredService<ISampleService>();
        Assert.Equal(typeof(SampleServiceC), serviceC.GetType());
    }
}