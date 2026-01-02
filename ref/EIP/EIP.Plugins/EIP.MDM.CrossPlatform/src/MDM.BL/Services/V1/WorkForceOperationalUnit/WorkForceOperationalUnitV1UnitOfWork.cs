using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperationalUnit;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkForceOperationalUnit;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkForceOperationalUnit;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkForceOperationalUnit
{
    public class WorkForceOperationalUnitV1UnitOfWork : MdmV1UnitOfWork, IWorkForceOperationalUnitV1UnitOfWork
    {
        protected Lazy<IWorkForceOperationalUnitV1Service> _svcWorkforceOperationalUnitV1;
    

        public WorkForceOperationalUnitV1UnitOfWork(IMdmUnitOfWork parent)
            : base(parent)
        {
        }

        public WorkForceOperationalUnitV1UnitOfWork(IMdmContext context)
            : base(context)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            _svcWorkforceOperationalUnitV1 = new Lazy<IWorkForceOperationalUnitV1Service>(() =>
            {
                var repoWorkforceOperationalUnit = new WorkForceOperationalUnitV1DbRepository() { UnitOfWork = this };
                var repoEventTrigger = new EventTriggerV1DBRepository() { UnitOfWork = this };

                var service = new WorkForceOperationalUnitV1Service(repoWorkforceOperationalUnit, repoEventTrigger)
                {
                    UnitOfWork = this
                };
                return service;
            });

        }

        public virtual IWorkForceOperationalUnitV1Service WorkForceOperationalUnitV1Service => _svcWorkforceOperationalUnitV1.Value;
    }
}
