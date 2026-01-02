using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.RegisteredMeters
{
    public interface IRegisteredMeterV1UnitOfWork : IReportV1UnitOfWork<RegisteredMeterV1Constraints, RegisteredMeterV1Filters>
    {
        IRegisteredMeterV1Service RegisteredMeterV1Service { get; }
    }
}
