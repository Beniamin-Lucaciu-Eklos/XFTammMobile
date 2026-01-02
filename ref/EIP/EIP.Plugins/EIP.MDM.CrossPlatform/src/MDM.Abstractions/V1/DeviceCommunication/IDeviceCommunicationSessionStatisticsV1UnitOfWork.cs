using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication
{
    public interface IDeviceCommunicationSessionStatisticsV1UnitOfWork : IReportV1UnitOfWork<DeviceCommunicationSessionStatisticsV1Constraints, DeviceCommunicationSessionStatisticsV1Filters>
    {
        IDeviceCommunicationSessionStatisticsV1Service DeviceCommunicationSessionStatisticsV1Service { get; }

        Task ProcessAlarmsAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
    }
}
