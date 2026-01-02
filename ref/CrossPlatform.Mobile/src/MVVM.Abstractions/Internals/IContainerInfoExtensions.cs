using System;
using System.ComponentModel;


#nullable enable
namespace Terranova.CrossPlatform.Mobile.MVVM.Ioc.Internals;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class IContainerInfoExtensions
{
    [EditorBrowsable(EditorBrowsableState.Never)]
    public static Type? GetRegistrationType(this IContainerExtension container, string key) => container is IContainerInfo containerInfo ? containerInfo.GetRegistrationType(key) : (Type)null;

    [EditorBrowsable(EditorBrowsableState.Never)]
    public static Type? GetRegistrationType(this IContainerExtension container, Type type) => container is IContainerInfo containerInfo ? containerInfo.GetRegistrationType(type) : (Type)null;
}
