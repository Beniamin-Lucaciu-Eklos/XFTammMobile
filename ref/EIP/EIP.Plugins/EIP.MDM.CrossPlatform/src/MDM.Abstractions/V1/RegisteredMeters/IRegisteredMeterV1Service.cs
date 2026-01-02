using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.RegisteredMeters
{
    public interface IRegisteredMeterV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDto> LoadForApi(MdmServiceKind service, string id, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForApi(RegisteredMeterV1Constraints constraints, RegisteredMeterV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDtoCollection SearchForReport(RegisteredMeterV1Constraints constraints, RegisteredMeterV1Filters filters, TrnReportSettingsV1 settings);

        List<RegisteredMeterV1> Search(RegisteredMeterV1Constraints constraints, RegisteredMeterV1Filters filters, TrnSearchSettingsV1 settings);

        void ValidateSearchConstraints(RegisteredMeterV1Constraints constraints);

        void ValidateSearchFilters(RegisteredMeterV1Filters filters);
    }
}