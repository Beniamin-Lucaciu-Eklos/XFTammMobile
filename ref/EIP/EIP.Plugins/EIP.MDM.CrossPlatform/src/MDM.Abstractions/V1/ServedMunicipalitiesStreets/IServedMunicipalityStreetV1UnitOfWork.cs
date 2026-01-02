using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.ServedMunicipalitiesStreets
{
    public interface IServedMunicipalityStreetV1UnitOfWork : IReportV1UnitOfWork<ServedMunicipalityStreetV1Constraints, ServedMunicipalityStreetV1Filters>
    {
        IServedMunicipalityStreetV1Service ServedMunicipalityStreetV1Service { get; }
    }
}
