using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Hes;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TerranovaHesIntegration
{
    public interface ITerranovaHesIntegrationV1UnitOfWork : IMdmUnitOfWork
    {
        ITerranovaHesIntegrationV1Service TerranovaHesIntegrationV1Service { get; }
    }
}
