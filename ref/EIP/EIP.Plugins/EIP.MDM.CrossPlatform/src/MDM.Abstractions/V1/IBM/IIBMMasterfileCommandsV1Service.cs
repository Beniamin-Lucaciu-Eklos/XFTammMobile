using System.Threading;
using System.Threading.Tasks;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.IBM
{
    public interface IIBMMasterfileCommandsV1Service
    {
        Task ProcessTriggersForCommandCreationAsync(int maxItemsPerIteration, int maxIterations, CancellationToken token);
    }
}
