using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Zecca;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTriggers;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Zecca
{
    public class ZeccaMasterfileCommandsV1UnitOfWork : MdmV1UnitOfWork, IZeccaMasterfileCommandsV1UnitOfWork
    {
        protected Lazy<IZeccaMasterfileCommandsV1Service> _svcZecMasterfileCommandsV1;

        public ZeccaMasterfileCommandsV1UnitOfWork(IMdmUnitOfWork parent)
            : base(parent)
        {
        }

        public ZeccaMasterfileCommandsV1UnitOfWork(IMdmContext context)
            : base(context)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            _svcZecMasterfileCommandsV1 = new Lazy<IZeccaMasterfileCommandsV1Service>(() =>
            {
                var repoEventTrigger = new EventTriggerV1DBRepository() { UnitOfWork = this };
                var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = this };

                var service = new ZeccaMasterfileCommandsV1Service(repoEventTrigger, repoCompanies)
                {
                    UnitOfWork = this
                };
                return service;
            });
        }

        public virtual IZeccaMasterfileCommandsV1Service ZecMasterfileCommandsV1Service => _svcZecMasterfileCommandsV1.Value;
    }
}
