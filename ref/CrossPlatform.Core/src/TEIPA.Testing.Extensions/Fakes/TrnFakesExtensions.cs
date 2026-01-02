using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Terranova.CrossPlatform.Core.TEIPA.Testing.Extensions;

/// <summary>
/// Provides extension methods for configuring and using fake services in tests.
/// </summary>
public static class TrnFakesExtensions
{
    /// <summary>
    /// Creates a test scope using the specified service provider.
    /// </summary>
    /// <typeparam name="TTestScope">The type of the test scope.</typeparam>
    /// <param name="services">The service provider.</param>
    /// <returns>The created test scope.</returns>
    public static TTestScope CreateTestScope<TTestScope>(this IServiceProvider services)
        where TTestScope : TrnTestScope, new()
    {
        var scope = new TTestScope();
        scope.Use(services);
        return scope;
    }

    /// <summary>
    /// Creates a test mode scope using the specified service provider and mode.
    /// </summary>
    /// <typeparam name="TTestScope">The type of the test scope.</typeparam>
    /// <param name="services">The service provider.</param>
    /// <param name="mode">The mode to use in the test scope.</param>
    /// <returns>The created test mode scope.</returns>
    public static TTestScope CreateTestModeScope<TTestScope>(this IServiceProvider services, string mode)
        where TTestScope : TrnTestScope, new()
    {
        var scope = services.CreateTestScope<TTestScope>();

        scope.UseMode(mode);

        return scope;
    }

    /// <summary>
    /// Replaces the specified service type with a fake factory in the service collection.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="serviceType">The type of the service to replace.</param>
    /// <param name="lifetime">The lifetime of the service.</param>
    /// <returns>The updated service collection.</returns>
    public static IServiceCollection ReplaceWithFakeFactory(this IServiceCollection services, Type serviceType, ServiceLifetime lifetime)
    {
        var factoryDescriptor = new ServiceDescriptor(serviceType, sp =>
        {
            var descriptors = sp.GetRequiredService<TrnFakeServiceDescriptors>();

            var fakeServiceDescriptor = descriptors.FindEnabled(serviceType);

            if (fakeServiceDescriptor?.Enabled ?? false)
            {
                return sp.GetRequiredKeyedService(serviceType, fakeServiceDescriptor.Descriptor.ServiceKey);
            }
            else
            {
                return sp.GetRequiredKeyedService(serviceType, serviceType.BuildDefaultServiceKey());
            }
        },
        lifetime);

        services.Replace(factoryDescriptor);

        return services;
    }

    /// <summary>
    /// Clones the specified service descriptor.
    /// </summary>
    /// <param name="descriptor">The service descriptor to clone.</param>
    /// <returns>The cloned service descriptor.</returns>
    public static ServiceDescriptor Clone(this ServiceDescriptor descriptor)
    {
        return Clone(descriptor, descriptor.ServiceKey);
    }

    /// <summary>
    /// Clones the specified service descriptor with the specified key.
    /// </summary>
    /// <param name="descriptor">The service descriptor to clone.</param>
    /// <param name="key">The key for the cloned service descriptor.</param>
    /// <returns>The cloned service descriptor.</returns>
    public static ServiceDescriptor Clone(this ServiceDescriptor descriptor, object key = null)
    {
        ServiceDescriptor keyedDescriptor;

        var serviceType = descriptor.ServiceType;

        if (descriptor.IsKeyedService)
        {
            if (descriptor.KeyedImplementationFactory is not null)
            {
                keyedDescriptor = new ServiceDescriptor(serviceType, key, (sp, sk) => descriptor.KeyedImplementationFactory(sp, sk), descriptor.Lifetime);
            }
            else if (descriptor.KeyedImplementationInstance is not null)
            {
                keyedDescriptor = new ServiceDescriptor(serviceType, key, descriptor.KeyedImplementationInstance);
            }
            else
            {
                keyedDescriptor = new ServiceDescriptor(serviceType, key, descriptor.KeyedImplementationType, descriptor.Lifetime);
            }
        }
        else
        {
            if (descriptor.ImplementationFactory is not null)
            {
                keyedDescriptor = new ServiceDescriptor(serviceType, key, (sp, sk) => descriptor.ImplementationFactory(sp), descriptor.Lifetime);
            }
            else if (descriptor.ImplementationInstance is not null)
            {
                keyedDescriptor = new ServiceDescriptor(serviceType, key, descriptor.ImplementationInstance);
            }
            else
            {
                keyedDescriptor = new ServiceDescriptor(serviceType, key, descriptor.ImplementationType, descriptor.Lifetime);
            }
        }

        return keyedDescriptor;
    }

    /// <summary>
    /// Builds the default service key for the specified service type.
    /// </summary>
    /// <param name="serviceType">The type of the service.</param>
    /// <returns>The default service key.</returns>
    public static string BuildDefaultServiceKey(this Type serviceType)
    {
        return $"{serviceType.Name}Original";
    }

    /// <summary>
    /// Builds the fake service key for the specified service type.
    /// </summary>
    /// <param name="serviceType">The type of the service.</param>
    /// <returns>The fake service key.</returns>
    public static string BuildFakeServiceKey(this Type serviceType)
    {
        return $"{serviceType.Name}Fake";
    }
}
