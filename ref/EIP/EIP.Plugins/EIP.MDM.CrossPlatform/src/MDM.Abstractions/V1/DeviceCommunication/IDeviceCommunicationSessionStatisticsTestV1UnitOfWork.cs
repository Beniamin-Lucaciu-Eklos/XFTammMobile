using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication
{
    public interface IDeviceCommunicationSessionStatisticsTestV1UnitOfWork : IReportV1UnitOfWork<DeviceCommunicationSessionStatisticsTestV1Constraints, DeviceCommunicationTestV1Filters>
    {
        IDeviceCommunicationSessionStatisticsV1Service DeviceCommunicationSessionStatisticsV1Service { get; }
    }
}
