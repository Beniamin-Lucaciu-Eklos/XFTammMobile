using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication
{
    public interface IDeviceCommunicationSessionStatisticsRejectedV1UnitOfWork : IReportV1UnitOfWork<DeviceCommunicationSessionStatisticsRejectedV1Constraints, DeviceCommunicationSessionStatisticsRejectedExtendedV1Filters>
    {
        IDeviceCommunicationSessionStatisticsRejectedV1Service DeviceCommunicationSessionStatisticsRejectedV1Service { get; }
    }
}
