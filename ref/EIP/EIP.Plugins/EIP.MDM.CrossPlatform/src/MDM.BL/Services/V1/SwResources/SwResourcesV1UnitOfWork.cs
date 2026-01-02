using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwResources;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwResources;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SwResources
{
    public interface ISwResourcesV1UnitOfWork : IMdmUnitOfWork
    {
        ISwResourcesV1Service SwResourcesV1Service { get; }
    }

    public class SwResourcesV1UnitOfWork : MdmV1UnitOfWork, ISwResourcesV1UnitOfWork
    {
        private readonly Lazy<ISwResourcesV1Service> _svcSwResourcesV1;

        public SwResourcesV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcSwResourcesV1 = new Lazy<ISwResourcesV1Service>(() =>
             {
                 var repository = new SwResourcesV1RESXRepository() { UnitOfWork = this };
                 var service = new SwResourcesV1Service(repository) { UnitOfWork = this };
                 return service;
             });
        }

        public ISwResourcesV1Service SwResourcesV1Service => _svcSwResourcesV1.Value;
    }
}