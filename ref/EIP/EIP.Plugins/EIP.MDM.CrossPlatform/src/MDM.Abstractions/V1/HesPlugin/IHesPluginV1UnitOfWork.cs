using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin
{
    public interface IHesPluginV1UnitOfWork : IMdmUnitOfWork
    {
        IHesPluginV1Service HesPluginV1Service { get; }
    }
}
