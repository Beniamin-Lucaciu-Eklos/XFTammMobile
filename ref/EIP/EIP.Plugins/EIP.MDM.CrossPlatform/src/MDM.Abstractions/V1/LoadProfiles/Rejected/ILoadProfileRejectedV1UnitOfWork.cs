using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.Rejected
{
    public interface ILoadProfileRejectedV1UnitOfWork : IReportV1UnitOfWork<LoadProfileRejectedV1Constraints, LoadProfileRejectedV1Filters>
    {
        ILoadProfileRejectedV1Service LoadProfileRejectedService { get; }
    }
}