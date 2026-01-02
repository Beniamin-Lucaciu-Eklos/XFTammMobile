using Microsoft.Extensions.DependencyInjection;

namespace Terranova.CrossPlatform.Core.TEIPA.Testing.Extensions;

/// <summary>
/// Represents a fake service descriptor for testing purposes.
/// </summary>
public class TrnFakeServiceDescriptor : ITrnAcquireService<TrnFakeServiceDescriptor>, ITrnCloneService<TrnFakeServiceDescriptor>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TrnFakeServiceDescriptor"/> class.
    /// </summary>
    public TrnFakeServiceDescriptor()
        : this(null)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="TrnFakeServiceDescriptor"/> class with the specified service descriptor.
    /// </summary>
    /// <param name="descriptor">The service descriptor.</param>
    public TrnFakeServiceDescriptor(ServiceDescriptor descriptor)
    {
        Descriptor = descriptor;
    }

    /// <summary>
    /// Acquires the properties of another <see cref="TrnFakeServiceDescriptor"/>.
    /// </summary>
    /// <param name="other">The other <see cref="TrnFakeServiceDescriptor"/> to acquire properties from.</param>
    /// <returns>The updated <see cref="TrnFakeServiceDescriptor"/>.</returns>
    public TrnFakeServiceDescriptor Acquire(TrnFakeServiceDescriptor other)
    {
        if (other is not null && other != this)
        {
            Descriptor = other.Descriptor.Clone();
            Enabled = other.Enabled;
        }

        return this;
    }

    /// <summary>
    /// Creates a new <see cref="TrnFakeServiceDescriptor"/> that is a copy of the current instance.
    /// </summary>
    /// <returns>A new <see cref="TrnFakeServiceDescriptor"/> that is a copy of this instance.</returns>
    public TrnFakeServiceDescriptor Clone()
    {
        return new TrnFakeServiceDescriptor().Acquire(this);
    }

    /// <summary>
    /// Gets the service descriptor.
    /// </summary>
    public ServiceDescriptor Descriptor { get; private set; }

    /// <summary>
    /// Gets or sets a value indicating whether the fake service is enabled.
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// Returns a string that represents the current object.
    /// </summary>
    /// <returns>A string that represents the current object.</returns>
    public override string ToString()
    {
        return new TrnStringBuilder(nameof(Descriptor.ServiceType), Descriptor.ServiceType)
                                    .Add(" " + nameof(Descriptor.ServiceKey), Descriptor.ServiceKey)
                                    .Add(" " + nameof(Enabled), Enabled);
    }
}
