using System;
using System.ComponentModel;


#nullable enable
namespace Terranova.CrossPlatform.Mobile.MVVM.Ioc.Internals;

[EditorBrowsable(EditorBrowsableState.Never)]
public interface IContainerInfo
{
    [EditorBrowsable(EditorBrowsableState.Never)]
    Type? GetRegistrationType(string key);

    [EditorBrowsable(EditorBrowsableState.Never)]
    Type? GetRegistrationType(Type serviceType);
}
