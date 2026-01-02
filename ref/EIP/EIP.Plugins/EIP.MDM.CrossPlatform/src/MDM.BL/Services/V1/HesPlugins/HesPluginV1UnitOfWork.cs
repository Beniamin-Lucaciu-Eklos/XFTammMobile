using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesPlugin;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.HesPlugins
{
    public class HesPluginV1UnitOfWork : MdmV1UnitOfWork, IHesPluginV1UnitOfWork
    {
        private readonly Lazy<IHesPluginV1Service> _svcPluginV1;

        public HesPluginV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcPluginV1 = new Lazy<IHesPluginV1Service>(() =>
             {
                 var repoPlugin = new HesPluginV1DbRepository() { UnitOfWork = this };
                 var repoEventTrigger = new EventTriggerV1DBRepository() { UnitOfWork = this };
                 var service = new HesPluginV1Service(repoPlugin, repoEventTrigger) { UnitOfWork = this };
                 return service;
             });
        }

        public IHesPluginV1Service HesPluginV1Service => _svcPluginV1.Value;
    }
}
