using Terranova.EIP.Plugin.MDM.Abstractions.V1.Interruptions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Interruptions
{
    public interface IInterruptionV1UnitOfWork : IReportV1UnitOfWork<InterruptionV1Constraints, ElectricInterruptionV1Filters>
    {
        IInterruptionV1Service InterruptionV1Service { get; }
    }
}