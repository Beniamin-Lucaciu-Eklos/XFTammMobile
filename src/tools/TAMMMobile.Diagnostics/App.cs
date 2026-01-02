using System;
using Terranova.CrossPlatform.Mobile.MVVM;
using Terranova.CrossPlatform.Mobile.MVVM.DryIoc;
using Terranova.CrossPlatform.Mobile.MVVM.Ioc;

namespace TAMMMobile.Diagnostics
{
    public class LaucherApplication : MvvmApplication
    {
        public LaucherApplication()
            : this(null)
        {
        }

        public LaucherApplication(IPlatformInitializer initializer)
            : base(initializer)
        {
        }

        protected override void OnInitialized()
        {
            throw new NotImplementedException();
        }

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            throw new NotImplementedException();
        }
    }
}