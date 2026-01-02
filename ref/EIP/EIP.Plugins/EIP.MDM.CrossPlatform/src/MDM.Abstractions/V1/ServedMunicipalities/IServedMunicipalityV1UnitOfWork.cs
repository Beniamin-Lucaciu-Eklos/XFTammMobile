using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.ServedMunicipalities
{
    public interface IServedMunicipalityV1UnitOfWork : IReportV1UnitOfWork<ServedMunicipalityV1Constraints, ServedMunicipalityV1Filters>
    {
        IServedMunicipalityV1Service ServedMunicipalityV1Service { get; }
    }
}
