using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.Monthly
{
    public interface IMonthlyLoadProfileV1UnitOfWork : IReportV1UnitOfWork<MonthlyLoadProfileV1Constraints, MonthlyLoadProfileV1Filters>
    {
        IMonthlyLoadProfileV1Service MonthlyLoadProfileV1Service { get; }
    }
}