using System;
using Terranova.CrossPlatform.Mobile.MVVM.AppModel;

namespace Terranova.CrossPlatform.Mobile.MVVM
{
    public interface IPlatform
    {
        RuntimePlatform RuntimePlatform { get; }

        Type ViewType { get; }
    }

    public class Platform<TView> : IPlatform
    {
        public RuntimePlatform RuntimePlatform { get; }

        public Type ViewType => typeof(TView);

        public Platform(RuntimePlatform runtimePlatform)
        {
            RuntimePlatform = runtimePlatform;
        }
    }
}
