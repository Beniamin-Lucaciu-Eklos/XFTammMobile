using System;
using Terranova.CrossPlatform.Mobile.MVVM.Ioc;

namespace Terranova.CrossPlatform.Mobile.MVVM.Modularity
{
    public class ModuleInitializer : IModuleInitializer
    {
        readonly IContainerExtension _container;

        public ModuleInitializer(IContainerExtension container)
        {
            _container = container;
        }

        public void Initialize(IModuleInfo moduleInfo)
        {
            var module = CreateModule(Type.GetType(moduleInfo.ModuleType, true));
            if (module is not null)
            {
                //module.RegisterTypes(_container);
                module.OnInitialized(_container);
            }
        }

        protected virtual IModule CreateModule(Type moduleType)
        {
            return (IModule)_container.Resolve(moduleType);
        }
    }
}
