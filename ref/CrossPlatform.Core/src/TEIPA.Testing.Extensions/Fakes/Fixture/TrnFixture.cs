using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Terranova.NETCore.TEIPA.Testing;
using Xunit.Abstractions;

namespace Terranova.CrossPlatform.Core.TEIPA.Testing.Extensions;

/// <summary>
/// Provides a fixture for testing with a specified application type.
/// </summary>
/// <typeparam name="TApplication">The type of the application.</typeparam>
public class TrnFixture<TApplication> : IDisposable
    where TApplication : ITestApplication
{
    private LoggingHostFactory<TApplication> _hostFactory;
    private ITestOutputHelper _outputHelper;
    protected Lazy<IHost> _host;
    private readonly TrnFakeServiceDescriptors _descriptors;
    private Lazy<Action<TrnFakesBuilder>> _buildFakes;

    /// <summary>
    /// Initializes a new instance of the <see cref="TrnFixture{TApplication}"/> class.
    /// </summary>
    public TrnFixture()
    {
        _descriptors = new TrnFakeServiceDescriptors();
    }

    /// <summary>
    /// Initializes the fixture with the specified build fakes action and output helper.
    /// </summary>
    /// <param name="buildFakes">The action to build fakes.</param>
    /// <param name="outputHelper">The output helper for logging.</param>
    public void Initialize(Action<TrnFakesBuilder> buildFakes, ITestOutputHelper outputHelper)
    {
        _outputHelper = outputHelper;

        if (!_buildFakes?.IsValueCreated ?? true)
        {
            _buildFakes = new Lazy<Action<TrnFakesBuilder>>(buildFakes);

            _hostFactory = new LoggingHostFactory<TApplication>(_outputHelper);

            _host = new Lazy<IHost>(() => _hostFactory.Create(sc => OnBuildFakes(new TrnFakesBuilder(sc, _descriptors))));
        }
        else
        {
            OnNewUnitTest();
        }
    }

    /// <summary>
    /// Builds the fakes using the specified builder.
    /// </summary>
    /// <param name="builder">The builder to configure fakes.</param>
    protected virtual void OnBuildFakes(TrnFakesBuilder builder)
    {
        builder.Services.AddSingleton(sp => _descriptors.Clone());

        _buildFakes.Value(builder);
    }

    /// <summary>
    /// Called when a new unit test is started.
    /// </summary>
    protected virtual void OnNewUnitTest()
    {
        RestoreOriginalDescriptors();
    }

    private void RestoreOriginalDescriptors()
    {
        var descriptors = _host.Value.Services.GetRequiredService<TrnFakeServiceDescriptors>();
        descriptors.Acquire(_descriptors);
    }

    /// <summary>
    /// Gets the service provider for the host.
    /// </summary>
    public IServiceProvider Services => _host.Value.Services;

    /// <summary>
    /// Gets or sets the logger for the fixture.
    /// </summary>
    public ITestOutputHelper Logger { get; set; }

    /// <summary>
    /// Releases all resources used by the <see cref="TrnFixture{TApplication}"/>.
    /// </summary>
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Releases the unmanaged resources used by the <see cref="TrnFixture{TApplication}"/> and optionally releases the managed resources.
    /// </summary>
    /// <param name="disposing">true to release both managed and unmanaged resources; false to release only unmanaged resources.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            if (_host?.IsValueCreated ?? false)
            {
                _host.Value.Dispose();
            }
        }
    }
}
