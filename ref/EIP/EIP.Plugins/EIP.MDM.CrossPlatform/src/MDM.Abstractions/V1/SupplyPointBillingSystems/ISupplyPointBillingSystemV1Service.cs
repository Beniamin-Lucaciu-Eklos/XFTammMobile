using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointBillingSystems
{
    public interface ISupplyPointBillingSystemV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDto> LoadForApi(MdmServiceKind service, string id, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForApi(SupplyPointBillingSystemV1Constraints constraints, SupplyPointBillingSystemV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDtoCollection SearchForReport(SupplyPointBillingSystemV1Constraints constraints, SupplyPointBillingSystemV1Filters filters, TrnReportSettingsV1 settings);

        List<SupplyPointBillingSystemV1> Search(SupplyPointBillingSystemV1Constraints constraints, SupplyPointBillingSystemV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDataOutcome<SupplyPointBillingSystemV1> Create(MdmServiceKind service, SupplyPointBillingSystemV1 dto);

        TrnDataOutcome<SupplyPointBillingSystemV1> Update(MdmServiceKind service, SupplyPointBillingSystemV1 dto);

        TrnDataOutcome<int> Delete(MdmServiceKind service, string id);

        void ValidateSearchConstraints(SupplyPointBillingSystemV1Constraints constraints);

        void ValidateSearchFilters(SupplyPointBillingSystemV1Filters filters);
    }
}