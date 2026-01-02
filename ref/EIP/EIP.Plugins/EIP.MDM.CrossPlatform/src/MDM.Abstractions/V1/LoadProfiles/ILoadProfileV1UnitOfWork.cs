using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles
{
    public interface ILoadProfileV1UnitOfWork : IReportV1UnitOfWork<VersionedLoadProfileInfoV1Constraints, VersionedLoadProfileInfoV1Filters>
    {
        ILoadProfileV1Service LoadProfileService { get; }
    }
}