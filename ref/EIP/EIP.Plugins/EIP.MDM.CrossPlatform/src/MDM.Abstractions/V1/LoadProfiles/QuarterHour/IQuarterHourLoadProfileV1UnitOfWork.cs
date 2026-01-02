using System.Threading.Tasks;
using System.Threading;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour
{
    public interface IQuarterHourLoadProfileV1UnitOfWork : IReportV1UnitOfWork<QuarterHourlyLoadProfileV1Constraints, QuarterHourlyLoadProfileV1Filters>
    {
        IQuarterHourLoadProfileV1Service QuarterHourLoadProfileV1Service { get; }

        Task WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
    }
}
