using System.Collections;

namespace Terranova.CrossPlatform.Core.TEIPA.Testing.Extensions;

/// <summary>
/// Represents a collection of fake service descriptors for testing purposes.
/// </summary>
public class TrnFakeServiceDescriptors : IReadOnlyList<TrnFakeServiceDescriptor>,
                                            ITrnAcquireService<TrnFakeServiceDescriptors>,
                                            ITrnCloneService<TrnFakeServiceDescriptors>
{
    private readonly List<TrnFakeServiceDescriptor> _descriptors;

    /// <summary>
    /// Initializes a new instance of the <see cref="TrnFakeServiceDescriptors"/> class.
    /// </summary>
    public TrnFakeServiceDescriptors()
    {
        _descriptors = new List<TrnFakeServiceDescriptor>();
    }

    /// <summary>
    /// Adds a fake service descriptor to the collection.
    /// </summary>
    /// <param name="descriptor">The fake service descriptor to add.</param>
    /// <returns>The updated <see cref="TrnFakeServiceDescriptors"/>.</returns>
    public TrnFakeServiceDescriptors Add(TrnFakeServiceDescriptor descriptor)
    {
        _descriptors.Add(descriptor);
        return this;
    }

    /// <summary>
    /// Finds the enabled fake service descriptor for the specified service type.
    /// </summary>
    /// <param name="serviceType">The type of the service.</param>
    /// <returns>The enabled fake service descriptor, or <c>null</c> if not found.</returns>
    public TrnFakeServiceDescriptor FindEnabled(Type serviceType)
    {
        return this.FirstOrDefault(x => x.Descriptor.ServiceType == serviceType && x.Enabled);
    }

    /// <summary>
    /// Finds the fake service descriptor for the specified service key and service type.
    /// </summary>
    /// <param name="serviceKey">The service key.</param>
    /// <param name="serviceType">The type of the service.</param>
    /// <returns>The fake service descriptor, or <c>null</c> if not found.</returns>
    public TrnFakeServiceDescriptor Find(string serviceKey, Type serviceType)
    {
        return this.FirstOrDefault(x => x.Descriptor.ServiceType == serviceType && x.Descriptor.ServiceKey as string == serviceKey);
    }

    /// <summary>
    /// Enables or disables the fake service for the specified service type.
    /// </summary>
    /// <typeparam name="T">The type of the service.</typeparam>
    /// <param name="enabled">Indicates whether the fake service is enabled.</param>
    /// <returns>The updated <see cref="TrnFakeServiceDescriptors"/>.</returns>
    public TrnFakeServiceDescriptors Enable<T>(bool enabled = true)
    {
        return Enable(typeof(T), enabled);
    }

    /// <summary>
    /// Enables or disables the fake service for the specified service type.
    /// </summary>
    /// <param name="serviceType">The type of the service.</param>
    /// <param name="enabled">Indicates whether the fake service is enabled.</param>
    /// <returns>The updated <see cref="TrnFakeServiceDescriptors"/>.</returns>
    public TrnFakeServiceDescriptors Enable(Type serviceType, bool enabled = true)
    {
        var lastDescriptor = _descriptors.LastOrDefault(x => x.Descriptor.ServiceType == serviceType);

        if (lastDescriptor is null)
            throw new ArgumentException($"Fake {serviceType.Name} not registered");

        return EnableCore(serviceType, lastDescriptor.Descriptor.ServiceKey as string, enabled);
    }

    /// <summary>
    /// Enables or disables the specific fake service for the specified service type.
    /// </summary>
    /// <typeparam name="T">The type of the service.</typeparam>
    /// <param name="enabled">Indicates whether the fake service is enabled.</param>
    /// <returns>The updated <see cref="TrnFakeServiceDescriptors"/>.</returns>
    public TrnFakeServiceDescriptors EnableSpecificFake<T>(bool enabled = true)
    {
        Type serviceType = typeof(T);
        var serviceKey = serviceType.BuildFakeServiceKey();

        var descriptor = _descriptors.FirstOrDefault(x => x.Descriptor.ServiceKey as string == serviceKey);

        if (descriptor is null)
            throw new ArgumentException($"Fake {serviceType.Name} not registered");

        return EnableCore(descriptor.Descriptor.ServiceType, serviceKey, enabled);
    }

    private TrnFakeServiceDescriptors EnableCore(Type serviceType, string serviceKey, bool enabled = true)
    {
        var descriptors = this.Where(x => x.Descriptor.ServiceType == serviceType).ToList();

        if (enabled)
        {
            descriptors.Each(x => x.Enabled = false);
        }

        var descriptor = descriptors.FirstOrDefault(x => x.Descriptor.ServiceKey as string == serviceKey);

        if (descriptor is null)
            throw new ArgumentException($"Fake {serviceType.Name} not registered");

        descriptor.Enabled = enabled;

        return this;
    }

    /// <summary>
    /// Acquires the properties of another <see cref="TrnFakeServiceDescriptors"/>.
    /// </summary>
    /// <param name="other">The other <see cref="TrnFakeServiceDescriptors"/> to acquire properties from.</param>
    /// <returns>The updated <see cref="TrnFakeServiceDescriptors"/>.</returns>
    public TrnFakeServiceDescriptors Acquire(TrnFakeServiceDescriptors other)
    {
        if (other is not null && other != this)
        {
            _descriptors.Clear();
            _descriptors.AddRange(other.Select(x => x.Clone()));
        }

        return this;
    }

    /// <summary>
    /// Creates a new <see cref="TrnFakeServiceDescriptors"/> that is a copy of the current instance.
    /// </summary>
    /// <returns>A new <see cref="TrnFakeServiceDescriptors"/> that is a copy of this instance.</returns>
    public TrnFakeServiceDescriptors Clone()
    {
        return new TrnFakeServiceDescriptors().Acquire(this);
    }

    /// <summary>
    /// Gets the number of fake service descriptors in the collection.
    /// </summary>
    public int Count => _descriptors.Count;

    /// <summary>
    /// Gets the fake service descriptor at the specified index.
    /// </summary>
    /// <param name="index">The index of the fake service descriptor.</param>
    /// <returns>The fake service descriptor at the specified index.</returns>
    public TrnFakeServiceDescriptor this[int index] => _descriptors[index];

    /// <summary>
    /// Returns an enumerator that iterates through the collection.
    /// </summary>
    /// <returns>An enumerator that can be used to iterate through the collection.</returns>
    public IEnumerator<TrnFakeServiceDescriptor> GetEnumerator() => _descriptors.GetEnumerator();

    /// <summary>
    /// Returns an enumerator that iterates through the collection.
    /// </summary>
    /// <returns>An enumerator that can be used to iterate through the collection.</returns>
    IEnumerator IEnumerable.GetEnumerator() => _descriptors.GetEnumerator();
}
