using System.Threading;
using System.Threading.Tasks;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Atlantica
{
    public interface IAtlanticaMasterfileCommandsV1Service
    {
        Task ProcessTriggersForCommandCreationAsync(int maxItemsPerIteration, int maxIterations, CancellationToken token);
    }
}
