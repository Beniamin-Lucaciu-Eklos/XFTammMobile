using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperator;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperationalUnit;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkForceOperator;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkForceOperator;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceSynchronization;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkForceOperationalUnit;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkForceOperationalUnit;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkForceSynchronization
{
    public class WorkForceSynchronizationV1UnitOfWork : MdmV1UnitOfWork, IWorkForceSynchronizationV1UnitOfWork
    {
        protected Lazy<IWorkForceOperationalUnitV1Service> _svcWorkforceOperationalUnitV1;
        protected Lazy<IWorkForceOperatorV1Service> _svcWorkforceOperatorV1;

        public WorkForceSynchronizationV1UnitOfWork(IMdmUnitOfWork parent)
            : base(parent)
        {
        }

        public WorkForceSynchronizationV1UnitOfWork(IMdmContext context)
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

            _svcWorkforceOperatorV1 = new Lazy<IWorkForceOperatorV1Service>(() =>
            {
                var repoWorkforceOperator = new WorkForceOperatorV1DbRepository() { UnitOfWork = this };
                var repoEventTrigger = new EventTriggerV1DBRepository() { UnitOfWork = this };

                var service = new WorkForceOperatorV1Service(repoWorkforceOperator, repoEventTrigger)
                {
                    UnitOfWork = this
                };
                return service;
            });
        }

        public virtual IWorkForceOperationalUnitV1Service WorkforceOperationalUnitV1Service => _svcWorkforceOperationalUnitV1.Value;

        public virtual IWorkForceOperatorV1Service WorkforceOperatorV1Service => _svcWorkforceOperatorV1.Value;
    }
}
