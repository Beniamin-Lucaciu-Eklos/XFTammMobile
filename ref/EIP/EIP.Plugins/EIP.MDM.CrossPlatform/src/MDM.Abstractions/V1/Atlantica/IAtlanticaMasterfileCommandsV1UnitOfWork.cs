using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Atlantica
{
    public interface IAtlanticaMasterfileCommandsV1UnitOfWork : IMdmUnitOfWork
    {
        IAtlanticaMasterfileCommandsV1Service AtlMasterfileCommandsV1Service { get; }
    }
}
