using System.Threading;
using System.Threading.Tasks;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Zecca
{
    public interface IZeccaMasterfileCommandsV1Service
    {
        Task ProcessTriggersForCommandCreationAsync(int maxItemsPerIteration, int maxIterations, CancellationToken token);
    }
}
