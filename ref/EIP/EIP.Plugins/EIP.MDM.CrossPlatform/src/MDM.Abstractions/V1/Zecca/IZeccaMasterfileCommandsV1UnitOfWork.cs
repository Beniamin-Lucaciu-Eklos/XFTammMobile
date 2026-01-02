using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Zecca
{
    public interface IZeccaMasterfileCommandsV1UnitOfWork : IMdmUnitOfWork
    {
        IZeccaMasterfileCommandsV1Service ZecMasterfileCommandsV1Service { get; }
    }
}
