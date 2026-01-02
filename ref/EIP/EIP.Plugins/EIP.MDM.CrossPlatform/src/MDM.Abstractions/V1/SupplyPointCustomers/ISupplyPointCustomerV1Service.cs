using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointCustomers
{
    public interface ISupplyPointCustomerV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDto> LoadForApi(MdmServiceKind service, string id, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForApi(SupplyPointCustomerV1Constraints constraints, SupplyPointCustomerV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDtoCollection SearchForReport(SupplyPointCustomerV1Constraints constraints, SupplyPointCustomerV1Filters filters, TrnReportSettingsV1 settings);

        List<SupplyPointCustomerV1> Search(SupplyPointCustomerV1Constraints constraints, SupplyPointCustomerV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDataOutcome<SupplyPointCustomerV1> Create(MdmServiceKind service, SupplyPointCustomerV1 dto);

        TrnDataOutcome<SupplyPointCustomerV1> Update(MdmServiceKind service, SupplyPointCustomerV1 dto);

        TrnDataOutcome<int> Delete(MdmServiceKind service, string id);

        void ValidateSearchConstraints(SupplyPointCustomerV1Constraints constraints);

        void ValidateSearchFilters(SupplyPointCustomerV1Filters filters);
    }
}