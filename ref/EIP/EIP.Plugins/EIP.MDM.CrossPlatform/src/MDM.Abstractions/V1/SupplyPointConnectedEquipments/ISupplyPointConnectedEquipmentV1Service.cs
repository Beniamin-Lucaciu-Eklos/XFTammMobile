using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointConnectedEquipments
{
    public interface ISupplyPointConnectedEquipmentV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDto> LoadForApi(MdmServiceKind service, string id, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForApi(SupplyPointConnectedEquipmentV1Constraints constraints, SupplyPointConnectedEquipmentV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDtoCollection SearchForReport(SupplyPointConnectedEquipmentV1Constraints constraints, SupplyPointConnectedEquipmentV1Filters filters, TrnReportSettingsV1 settings);

        List<SupplyPointConnectedEquipmentV1> Search(SupplyPointConnectedEquipmentV1Constraints constraints, SupplyPointConnectedEquipmentV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDataOutcome<SupplyPointConnectedEquipmentV1> Create(MdmServiceKind service, SupplyPointConnectedEquipmentV1 dto);

        TrnDataOutcome<SupplyPointConnectedEquipmentV1> Update(MdmServiceKind service, SupplyPointConnectedEquipmentV1 dto);

        TrnDataOutcome<int> Delete(MdmServiceKind service, string id);

        void ValidateSearchConstraints(SupplyPointConnectedEquipmentV1Constraints constraints);

        void ValidateSearchFilters(SupplyPointConnectedEquipmentV1Filters filters);
    }
}