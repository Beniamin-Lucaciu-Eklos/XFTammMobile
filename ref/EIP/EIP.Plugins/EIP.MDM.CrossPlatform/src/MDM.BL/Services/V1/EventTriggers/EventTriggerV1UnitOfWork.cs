using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTriggers;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.EventTriggers
{
    public class EventTriggerV1UnitOfWork : MdmV1UnitOfWork, IEventTriggerV1UnitOfWork
    {
        private Lazy<IEventTriggerV1Service> _svcEventTriggerV1;

        public EventTriggerV1UnitOfWork(IMdmUnitOfWork parent)
            : base(parent)
        {
        }

        public EventTriggerV1UnitOfWork(IMdmContext context)
            : base(context)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            _svcEventTriggerV1 = new Lazy<IEventTriggerV1Service>(() =>
            {
                var repoTrigger = new EventTriggerV1DBRepository() { UnitOfWork = this };
                
                var service = new EventTriggerV1Service(repoTrigger)
                { UnitOfWork = this };
                return service;
            });
        }

        public IEventTriggerV1Service EventTriggerV1Service => _svcEventTriggerV1.Value;      
    }
}
