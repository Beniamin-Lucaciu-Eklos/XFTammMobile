using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;

namespace Terranova.CrossPlatform.Core.Abstractions;

/// <summary>
/// Marks a class to be registered as a service
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public class TrnDIRegisterServiceAttribute : Attribute
{
    /// <summary>
    /// Add services of the specified types with an implementation of the marked class
    /// </summary>
    /// <param name="serviceTypes">Types with which the marked class is registered in the <see cref="IServiceCollection"/>. The same type of the implementation if not specified.</param>
    public TrnDIRegisterServiceAttribute(params Type[] serviceTypes)
    {
        ServiceTypes = serviceTypes ?? new Type[] { };
    }

    /// <summary>
    /// Types with which the marked class is registered in the <see cref="IServiceCollection"/>
    /// </summary>
    public IEnumerable<Type> ServiceTypes { get; set; }

    /// <summary>
    /// Service Lifetime with which the service is registered in the <see cref="IServiceCollection"/>. The default is <see cref="ServiceLifetime.Scoped"/>.
    /// </summary>
    public ServiceLifetime Lifetime { get; set; } = ServiceLifetime.Scoped;
}
