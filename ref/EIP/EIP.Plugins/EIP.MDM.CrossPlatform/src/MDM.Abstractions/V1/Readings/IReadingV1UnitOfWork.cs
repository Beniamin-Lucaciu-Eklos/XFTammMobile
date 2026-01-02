using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings
{
    public interface IReadingV1UnitOfWork : IReportV1UnitOfWork<ReadingV1Constraints, ReadingV1Filters>
    {
        IReadingV1Service ReadingV1Service { get; }

        Task WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
    }
}
