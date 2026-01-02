using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.ServedMunicipalitiesStreets
{
    public interface IServedMunicipalityStreetV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDto> LoadForApi(string companyId, string id, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForApi(ServedMunicipalityStreetV1Constraints constraints, ServedMunicipalityStreetV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDtoCollection SearchForReport(ServedMunicipalityStreetV1Constraints constraints, ServedMunicipalityStreetV1Filters filters, TrnReportSettingsV1 settings);

        List<ServedMunicipalityStreetV1> Search(ServedMunicipalityStreetV1Constraints constraints, ServedMunicipalityStreetV1Filters filters, TrnSearchSettingsV1 settings);

        void ValidateSearchConstraints(ServedMunicipalityStreetV1Constraints constraints);

        void ValidateSearchFilters(ServedMunicipalityStreetV1Filters filters);
    }
}