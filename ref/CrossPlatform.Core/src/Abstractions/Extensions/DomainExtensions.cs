#if !NETSTANDARD2_0
using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace Terranova.CrossPlatform.Core.Abstractions;

[ExcludeFromCodeCoverage]
public class TrnDomainProxy : MarshalByRefObject
{
    private static readonly Type _type = typeof(TrnDomainProxy);

    public static TrnDomainProxy Create(AppDomain domain)
    {
        var proxy = (TrnDomainProxy)domain.CreateInstanceAndUnwrap(_type.Assembly.FullName, _type.FullName);
        return proxy;
    }

    public Assembly LoadAssembly(string assemblyLocation)
    {
        try
        {
            var assembly = Assembly.LoadFile(assemblyLocation);
            LastError = null;
            return assembly;
        }
        catch (Exception ex)
        {
            LastError = ex;
            return null;
        }
    }

    public Exception LastError { get; private set; }
}
#endif
