using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace Terranova.CrossPlatform.Core.TEIPA.Testing.Extensions;

/// <summary>
/// Represents a test scope for managing service lifetimes and dependencies in tests.
/// </summary>
public class TrnTestScope : IServiceScope, ITrnDIDependent<IServiceProvider>
{
    private Lazy<IServiceScope> _scope;
    private readonly Lazy<TrnFakeServiceDescriptors> _descriptors;

    /// <summary>
    /// Initializes a new instance of the <see cref="TrnTestScope"/> class.
    /// </summary>
    public TrnTestScope()
    {
        _descriptors = new Lazy<TrnFakeServiceDescriptors>(() => ServiceProvider?.GetRequiredService<TrnFakeServiceDescriptors>());
    }

    /// <summary>
    /// Uses the specified lazy service provider dependency.
    /// </summary>
    /// <param name="dependency">The lazy service provider dependency.</param>
    public void Use(Lazy<IServiceProvider> dependency)
    {
        Dispose();
        _scope = new Lazy<IServiceScope>(() => dependency.Value.CreateScope());
    }

    /// <summary>
    /// Uses the specified service provider dependency.
    /// </summary>
    /// <param name="dependency">The service provider dependency.</param>
    public void Use(IServiceProvider dependency)
    {
        Dispose();
        _scope = new Lazy<IServiceScope>(() => dependency.CreateScope());
    }

    /// <summary>
    /// Creates a controller of the specified type.
    /// </summary>
    /// <typeparam name="T">The type of the controller.</typeparam>
    /// <returns>The created controller.</returns>
    public T CreateController<T>() where T : ControllerBase
    {
        return ActivatorUtilities.CreateInstance<T>(ServiceProvider, Array.Empty<object>());
    }

    /// <summary>
    /// Gets the service provider for the current scope.
    /// </summary>
    public IServiceProvider ServiceProvider => _scope.Value.ServiceProvider;

    /// <summary>
    /// Gets the fake service descriptors for the current scope.
    /// </summary>
    public TrnFakeServiceDescriptors Descriptors => _descriptors.Value;

    /// <summary>
    /// Gets the unique identifier for the current scope.
    /// </summary>
    public string Id => Guid.NewGuid().ToString("N");

    /// <summary>
    /// Releases all resources used by the <see cref="TrnTestScope"/>.
    /// </summary>
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Releases the unmanaged resources used by the <see cref="TrnTestScope"/> and optionally releases the managed resources.
    /// </summary>
    /// <param name="disposing">true to release both managed and unmanaged resources; false to release only unmanaged resources.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            if (_scope?.IsValueCreated ?? false)
            {
                _scope.Value?.Dispose();
            }
        }
    }

    /// <summary>
    /// Returns a string that represents the current object.
    /// </summary>
    /// <returns>A string that represents the current object.</returns>
    public override string ToString()
    {
        return Id;
    }
}
