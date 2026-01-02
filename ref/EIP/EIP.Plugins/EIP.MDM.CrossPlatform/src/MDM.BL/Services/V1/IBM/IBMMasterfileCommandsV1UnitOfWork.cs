using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.IBM;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTriggers;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.IBM
{
    public class IBMMasterfileCommandsV1UnitOfWork : MdmV1UnitOfWork, IIBMMasterfileCommandsV1UnitOfWork
    {
        protected Lazy<IIBMMasterfileCommandsV1Service> _svcIBMMasterfileCommandsV1;

        public IBMMasterfileCommandsV1UnitOfWork(IMdmUnitOfWork parent)
            : base(parent)
        {
        }

        public IBMMasterfileCommandsV1UnitOfWork(IMdmContext context)
            : base(context)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            _svcIBMMasterfileCommandsV1 = new Lazy<IIBMMasterfileCommandsV1Service>(() =>
            {
                var repoEventTrigger = new EventTriggerV1DBRepository() { UnitOfWork = this };
                var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = this };

                var service = new IBMMasterfileCommandsV1Service(repoEventTrigger, repoCompanies)
                {
                    UnitOfWork = this
                };
                return service;
            });
        }

        public virtual IIBMMasterfileCommandsV1Service IBMMasterfileCommandsV1Service => _svcIBMMasterfileCommandsV1.Value;
    }
}
