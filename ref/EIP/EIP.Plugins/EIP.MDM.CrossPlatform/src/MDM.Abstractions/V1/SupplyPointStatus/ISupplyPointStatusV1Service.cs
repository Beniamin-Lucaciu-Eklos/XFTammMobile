using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointStatus
{
    public interface ISupplyPointStatusV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDto> LoadForApi(MdmServiceKind service, string id, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForApi(SupplyPointStatusV1Constraints constraints, SupplyPointStatusV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDtoCollection SearchForReport(SupplyPointStatusV1Constraints constraints, SupplyPointStatusV1Filters filters, TrnReportSettingsV1 settings);

        List<SupplyPointStatusV1> Search(SupplyPointStatusV1Constraints constraints, SupplyPointStatusV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDataOutcome<SupplyPointStatusV1> Create(MdmServiceKind service, SupplyPointStatusV1 dto);

        TrnDataOutcome<SupplyPointStatusV1> Update(MdmServiceKind service, SupplyPointStatusV1 dto);

        TrnDataOutcome<int> Delete(MdmServiceKind service, string id);

        void ValidateSearchConstraints(SupplyPointStatusV1Constraints constraints);

        void ValidateSearchFilters(SupplyPointStatusV1Filters filters);
    }
}