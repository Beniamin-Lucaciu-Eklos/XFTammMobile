using Microsoft.Extensions.DependencyInjection;

namespace Terranova.CrossPlatform.Core.TEIPA.Testing.Extensions;

/// <summary>
/// Provides methods to configure and build fake services for testing.
/// </summary>
public class TrnFakesBuilder
{
    private readonly TrnFakeServiceDescriptors _descriptors;

    /// <summary>
    /// Initializes a new instance of the <see cref="TrnFakesBuilder"/> class.
    /// </summary>
    /// <param name="services">The service collection to add fakes to.</param>
    /// <param name="descriptors">The descriptors for the fake services.</param>
    public TrnFakesBuilder(IServiceCollection services, TrnFakeServiceDescriptors descriptors)
    {
        Services = services;
        _descriptors = descriptors;
    }

    /// <summary>
    /// Adds a fake service to the service collection.
    /// </summary>
    /// <typeparam name="TService">The type of the service to fake.</typeparam>
    /// <typeparam name="TImplementation">The type of the fake implementation.</typeparam>
    /// <param name="enabled">Indicates whether the fake service is enabled.</param>
    /// <returns>The updated <see cref="TrnFakesBuilder"/>.</returns>
    public TrnFakesBuilder Fake<TService, TImplementation>(bool enabled = true)
        where TService : class
        where TImplementation : class, TService
    {
        return Fake(typeof(TService), typeof(TImplementation), enabled);
    }

    /// <summary>
    /// Adds a fake service to the service collection.
    /// </summary>
    /// <param name="serviceType">The type of the service to fake.</param>
    /// <param name="implementationType">The type of the fake implementation.</param>
    /// <param name="enabled">Indicates whether the fake service is enabled.</param>
    /// <returns>The updated <see cref="TrnFakesBuilder"/>.</returns>
    public TrnFakesBuilder Fake(Type serviceType, Type implementationType, bool enabled = true)
    {
        return FakeCore(serviceType, implementationType.BuildFakeServiceKey(),
                            (serviceKey, lifetime) => new ServiceDescriptor(serviceType, serviceKey, implementationType, lifetime), enabled);
    }

    private TrnFakesBuilder FakeCore(Type serviceType, string serviceKey, Func<string, ServiceLifetime, ServiceDescriptor> buildFakeDescriptor, bool enabled)
    {
        var existingDescriptor = Services.FirstOrDefault(s => s.ServiceType == serviceType && s.ServiceKey == null);

        if (existingDescriptor is null)
        {
            throw new InvalidOperationException($"{serviceType.Name} is not registered so no fake can be use");
        }

        var existingFakeDescriptor = _descriptors.FirstOrDefault(x => x.Descriptor.ServiceType == serviceType
                                                                        && x.Descriptor.ServiceKey as string == serviceKey);
        if (existingFakeDescriptor is not null)
        {
            throw new InvalidOperationException($"{serviceType.Name} is already registered with key {serviceKey}");
        }

        var isFakeFactoryInitialized = _descriptors.Any(x => x.Descriptor.ServiceType == serviceType);

        if (!isFakeFactoryInitialized)
        {
            var keyedExistingDescriptor = existingDescriptor.Clone(serviceType.BuildDefaultServiceKey());
            Services.Add(keyedExistingDescriptor);

            Services.ReplaceWithFakeFactory(serviceType, existingDescriptor.Lifetime);
        }

        var fakeDescriptor = buildFakeDescriptor(serviceKey, existingDescriptor.Lifetime);
        Services.Add(fakeDescriptor);

        _descriptors.Add(new TrnFakeServiceDescriptor(fakeDescriptor));
        
        if (enabled)
        {
            _descriptors.Enable(fakeDescriptor.ServiceType);
        }

        return this;
    }

    /// <summary>
    /// Gets the service collection to which fakes are added.
    /// </summary>
    public IServiceCollection Services { get; private set; }
}
