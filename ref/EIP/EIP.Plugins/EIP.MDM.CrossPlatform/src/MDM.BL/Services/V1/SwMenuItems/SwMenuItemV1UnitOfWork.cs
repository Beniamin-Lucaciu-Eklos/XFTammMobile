using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMenuItems;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwMenuItems;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SwMenuItems
{
    public interface ISwMenuItemV1UnitOfWork : IMdmUnitOfWork
    {
        ISwMenuItemV1Service SwMenuItemV1Service { get; }
    }

    public class SwMenuItemV1UnitOfWork : MdmV1UnitOfWork, ISwMenuItemV1UnitOfWork
    {
        private readonly Lazy<ISwMenuItemV1Service> _svcSwMenuItemV1;

        public SwMenuItemV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcSwMenuItemV1 = new Lazy<ISwMenuItemV1Service>(() =>
             {
                 var repository = new SwMenuItemV1DbRepository() { UnitOfWork = this };
                 var service = new SwMenuItemV1Service(repository) { UnitOfWork = this };
                 return service;
             });
        }

        public ISwMenuItemV1Service SwMenuItemV1Service => _svcSwMenuItemV1.Value;
    }
}