using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammResources;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammResources;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.TammResources
{
    public interface ITammResourceV1UnitOfWork : IMdmUnitOfWork
    {
        ITammResourceV1Service TammResourceV1Service { get; }
    }

    public class TammResourceV1UnitOfWork : MdmV1UnitOfWork, ITammResourceV1UnitOfWork
    {
        private readonly Lazy<ITammResourceV1Service> _svcTammResourceV1;

        public TammResourceV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcTammResourceV1 = new Lazy<ITammResourceV1Service>(() =>
             {
                 var repoUserResources = new TammResourceV1DbRepository() { UnitOfWork = this };
                 var repoGeneralResources = new TammResourceV1EnumRepository() { UnitOfWork = this };
                 var service = new TammResourceV1Service(repoGeneralResources, repoUserResources) { UnitOfWork = this };
                 return service;
             });
        }

        public ITammResourceV1Service TammResourceV1Service => _svcTammResourceV1.Value;
    }
}
