using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings
{
    public interface IAlarmV1UnitOfWork : IReportV1UnitOfWork<WebAlarmV1Constraints, WebAlarmV1ReportFilters>
    {
        IAlarmV1Service AlarmV1Service { get; }

        Task ElaborateAlarmTriggersAsync(int maxItemsPerIteration, int maxIterations, CancellationToken token);
        Task DeviceEventAlarmsProcessAsync(int maxItemsPerIteration, int maxIterations, CancellationToken token);
        Task CommunicationAlarmsProcessAsync(int maxItemsPerIteration, int maxIterations, CancellationToken token);
        Task ReadingAlarmsProcessAsync(int maxItemsPerIteration, int maxIterations, CancellationToken token);
        Task LoadProfileAlarmsProcessAsync(int maxItemsPerIteration, int maxIterations, CancellationToken token);
        Task DeviceDataAlarmsProcessAsync(int maxItemsPerIteration, int maxIterations, CancellationToken token);
        Task NeverCommunicatingDeviceProcessAsync(int maxItemsPerIteration, CancellationToken token);
        Task CommunicationStabilityProcessAsync(int maxItemsPerIteration, CancellationToken token);

        Task MissingCommunicationsProcessAsync(int maxItemsPerIteration, CancellationToken token);
    }
}
