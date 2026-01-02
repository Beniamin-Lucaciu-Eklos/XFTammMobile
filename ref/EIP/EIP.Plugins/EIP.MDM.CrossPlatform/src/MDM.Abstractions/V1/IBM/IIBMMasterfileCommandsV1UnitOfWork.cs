using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.IBM
{
    public interface IIBMMasterfileCommandsV1UnitOfWork : IMdmUnitOfWork
    {
        IIBMMasterfileCommandsV1Service IBMMasterfileCommandsV1Service { get; }
    }
}
