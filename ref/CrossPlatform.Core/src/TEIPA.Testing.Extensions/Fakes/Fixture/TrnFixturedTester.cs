using Terranova.NETCore.TEIPA.Testing;
using Xunit;
using Xunit.Abstractions;

namespace Terranova.CrossPlatform.Core.TEIPA.Testing.Extensions;

/// <summary>
/// Provides a base class for test classes that use a <see cref="TrnFixture{TApplication}"/>.
/// </summary>
/// <typeparam name="TApplication">The type of the application.</typeparam>
public abstract class TrnFixturedTester<TApplication> : IClassFixture<TrnFixture<TApplication>>
    where TApplication : ITestApplication
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TrnFixturedTester{TApplication}"/> class.
    /// </summary>
    /// <param name="fixture">The fixture to be used by the test class.</param>
    /// <param name="outputHelper">The output helper for logging.</param>
    protected TrnFixturedTester(TrnFixture<TApplication> fixture, ITestOutputHelper outputHelper)
    {
        Fixture = fixture;
        OutputHelper = outputHelper;
        Fixture.Initialize(OnBuildFakes, OutputHelper);
    }

    /// <summary>
    /// Builds the fakes using the specified builder.
    /// </summary>
    /// <param name="builder">The builder to configure fakes.</param>
    protected virtual void OnBuildFakes(TrnFakesBuilder builder)
    {
    }

    /// <summary>
    /// Gets the fixture used by the test class.
    /// </summary>
    protected TrnFixture<TApplication> Fixture { get; }

    /// <summary>
    /// Gets the output helper for logging.
    /// </summary>
    protected ITestOutputHelper OutputHelper { get; }
}
