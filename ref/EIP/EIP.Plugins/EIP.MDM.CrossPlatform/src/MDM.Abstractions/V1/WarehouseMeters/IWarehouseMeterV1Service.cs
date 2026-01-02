using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseMeters
{
    public interface IWarehouseMeterV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDto> LoadForApi(MdmServiceKind service, string id, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForApi(WarehouseMeterV1Constraints constraints, WarehouseMeterV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDtoCollection SearchForReport(WarehouseMeterV1Constraints constraints, WarehouseMeterV1Filters filters, TrnReportSettingsV1 settings);

        List<WarehouseMeterV1> Search(WarehouseMeterV1Constraints constraints, WarehouseMeterV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDataOutcome<WarehouseMeterV1> Create(MdmServiceKind service, WarehouseMeterV1 dto);

        TrnDataOutcome<WarehouseMeterV1> Update(MdmServiceKind service, WarehouseMeterV1 dto);

        TrnDataOutcome<int> Delete(MdmServiceKind service, string id);

        TrnDataOutcome<int> DeleteForDataSet(MdmServiceKind service, List<string> idItems);

        void ValidateSearchConstraints(WarehouseMeterV1Constraints constraints);

        void ValidateSearchFilters(WarehouseMeterV1Filters filters);
    }
}