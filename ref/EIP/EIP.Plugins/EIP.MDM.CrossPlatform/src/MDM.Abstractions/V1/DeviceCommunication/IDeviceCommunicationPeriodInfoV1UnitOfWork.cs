using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunicationPeriod
{
    public interface IDeviceCommunicationPeriodInfoV1UnitOfWork : IReportV1UnitOfWork<DeviceCommunicationPeriodInfoV1Constraints, WebDeviceCommunicationPeriodInfoV1Filters>
    {
        IDeviceCommunicationPeriodInfoV1Service DeviceCommunicationPeriodInfoV1Service { get; }
    }
}