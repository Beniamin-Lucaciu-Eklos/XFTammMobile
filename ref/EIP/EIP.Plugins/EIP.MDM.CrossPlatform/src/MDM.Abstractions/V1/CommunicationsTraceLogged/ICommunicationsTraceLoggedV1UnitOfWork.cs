using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged
{
    public interface ICommunicationsTraceLoggedV1UnitOfWork : IReportV1UnitOfWork<CommunicationsTraceLoggedV1Constraints, CommunicationsTraceLoggedV1Filters>
    {
        ICommunicationsTraceLoggedV1Service CommunicationsTraceLoggedV1Service { get; }
    }
}
