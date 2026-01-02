using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.Hourly
{
    public interface IHourlyLoadProfileV1UnitOfWork : IReportV1UnitOfWork<HourlyLoadProfileV1Constraints, HourlyLoadProfileV1Filters>
    {
        IHourlyLoadProfileV1Service HourlyLoadProfileV1Service { get; }
    }
}
