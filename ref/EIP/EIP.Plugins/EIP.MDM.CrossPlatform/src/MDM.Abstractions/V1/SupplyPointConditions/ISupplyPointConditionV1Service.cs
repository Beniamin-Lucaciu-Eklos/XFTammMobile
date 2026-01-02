using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointConditions
{
    public interface ISupplyPointConditionV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDto> LoadForApi(MdmServiceKind service, string id, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForApi(SupplyPointConditionV1Constraints constraints, SupplyPointConditionV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDtoCollection SearchForReport(SupplyPointConditionV1Constraints constraints, SupplyPointConditionV1Filters filters, TrnReportSettingsV1 settings);

        List<SupplyPointConditionV1> Search(SupplyPointConditionV1Constraints constraints, SupplyPointConditionV1Filters filters, TrnSearchSettingsV1 settings);

        void ValidateSearchConstraints(SupplyPointConditionV1Constraints constraints);
        void ValidateSearchFilters(SupplyPointConditionV1Filters filters);
    }
}