using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperator;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkForceOperator;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkForceOperator
{
    public class WorkForceOperatorV1UnitOfWork : MdmV1UnitOfWork, IWorkForceOperatorV1UnitOfWork
    {
        protected Lazy<IWorkForceOperatorV1Service> _svcWorkforceOperatorV1;

        public virtual IWorkForceOperatorV1Service WorkforceOperatorV1Service => _svcWorkforceOperatorV1.Value;

        public WorkForceOperatorV1UnitOfWork(IMdmContext context)
            : base(context)
        {
        }

        public IWorkForceOperatorV1Service WorkForceOperatorV1Service => _svcWorkforceOperatorV1.Value;
        protected override void Initialize()
        {
            base.Initialize();

         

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
    }
}
