using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.Daily
{
    public interface IDailyLoadProfileV1UnitOfWork : IReportV1UnitOfWork<DailyLoadProfileV1Constraints, DailyLoadProfileV1Filters>
    {
        IDailyLoadProfileV1Service DailyLoadProfileV1Service { get; }
    }
}
