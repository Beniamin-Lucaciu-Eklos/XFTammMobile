using System;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Services
{
    public interface IMdmCoreServicesDIFactory
    {
        Lazy<IMdmCoreServices> Use(Func<IMdmUnitOfWork> uow);
    }
}