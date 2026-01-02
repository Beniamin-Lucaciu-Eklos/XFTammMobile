using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Atlantica;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTriggers;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Atlantica
{
    public class AtlanticaMasterfileCommandsV1UnitOfWork : MdmV1UnitOfWork, IAtlanticaMasterfileCommandsV1UnitOfWork
    {
        protected Lazy<IAtlanticaMasterfileCommandsV1Service> _svcAtlMasterfileCommandsV1;

        public AtlanticaMasterfileCommandsV1UnitOfWork(IMdmUnitOfWork parent)
            : base(parent)
        {
        }

        public AtlanticaMasterfileCommandsV1UnitOfWork(IMdmContext context)
            : base(context)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            _svcAtlMasterfileCommandsV1 = new Lazy<IAtlanticaMasterfileCommandsV1Service>(() =>
            {
                var repoEventTrigger = new EventTriggerV1DBRepository() { UnitOfWork = this };
                var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = this };

                var service = new AtlanticaMasterfileCommandsV1Service(repoEventTrigger, repoCompanies)
                {
                    UnitOfWork = this
                };
                return service;
            });
        }

        public virtual IAtlanticaMasterfileCommandsV1Service AtlMasterfileCommandsV1Service => _svcAtlMasterfileCommandsV1.Value;
    }
}
