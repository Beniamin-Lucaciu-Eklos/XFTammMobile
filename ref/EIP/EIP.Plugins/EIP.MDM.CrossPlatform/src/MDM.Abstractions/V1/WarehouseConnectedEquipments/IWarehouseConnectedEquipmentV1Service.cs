using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseConnectedEquipments
{
    public interface IWarehouseConnectedEquipmentV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDto> LoadForApi(MdmServiceKind service, string id, TrnSearchSettingsV1 settings);
        TrnDataOutcome<TrnDtoCollection> SearchForApi(WarehouseConnectedEquipmentV1Constraints constraints, WarehouseConnectedEquipmentV1Filters filters, TrnSearchSettingsV1 settings);
        TrnDtoCollection SearchForReport(WarehouseConnectedEquipmentV1Constraints constraints, WarehouseConnectedEquipmentV1Filters filters, TrnReportSettingsV1 settings);
        List<WarehouseConnectedEquipmentV1> Search(WarehouseConnectedEquipmentV1Constraints constraints, WarehouseConnectedEquipmentV1Filters filters, TrnSearchSettingsV1 settings);
        TrnDataOutcome<WarehouseConnectedEquipmentV1> Create(MdmServiceKind service, WarehouseConnectedEquipmentV1 dto);
        TrnDataOutcome<WarehouseConnectedEquipmentV1> Update(MdmServiceKind service, WarehouseConnectedEquipmentV1 dto);
        TrnDataOutcome<int> Delete(MdmServiceKind service, string id);
        TrnDataOutcome<int> DeleteForDataSet(MdmServiceKind service, List<string> idItems);
        void ValidateSearchConstraints(WarehouseConnectedEquipmentV1Constraints constraints);
        void ValidateSearchFilters(WarehouseConnectedEquipmentV1Filters filters);
    }
}