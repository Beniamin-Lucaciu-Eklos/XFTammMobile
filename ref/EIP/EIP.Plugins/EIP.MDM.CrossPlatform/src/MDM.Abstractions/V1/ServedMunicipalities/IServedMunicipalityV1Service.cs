using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.ServedMunicipalities
{
    public interface IServedMunicipalityV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDto> LoadForApi(string companyId, string id, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForApi(ServedMunicipalityV1Constraints constraints, ServedMunicipalityV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDtoCollection SearchForReport(ServedMunicipalityV1Constraints constraints, ServedMunicipalityV1Filters filters, TrnReportSettingsV1 settings);

        List<ServedMunicipalityV1> Search(ServedMunicipalityV1Constraints constraints, ServedMunicipalityV1Filters filters, TrnSearchSettingsV1 settings);

        void ValidateSearchConstraints(ServedMunicipalityV1Constraints constraints);

        void ValidateSearchFilters(ServedMunicipalityV1Filters filters);
    }
}