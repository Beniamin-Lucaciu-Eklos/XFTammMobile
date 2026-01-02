using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.RegisteredConnectedEquipments
{
    public interface IRegisteredConnectedEquipmentV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDto> LoadForApi(MdmServiceKind service, string id, TrnSearchSettingsV1 settings);
        TrnDataOutcome<TrnDtoCollection> SearchForApi(RegisteredConnectedEquipmentV1Constraints constraints, RegisteredConnectedEquipmentV1Filters filters, TrnSearchSettingsV1 settings);
        TrnDtoCollection SearchForReport(RegisteredConnectedEquipmentV1Constraints constraints, RegisteredConnectedEquipmentV1Filters filters, TrnReportSettingsV1 settings);
        List<RegisteredConnectedEquipmentV1> Search(RegisteredConnectedEquipmentV1Constraints constraints, RegisteredConnectedEquipmentV1Filters filters, TrnSearchSettingsV1 settings);
        void ValidateSearchConstraints(RegisteredConnectedEquipmentV1Constraints constraints);
        void ValidateSearchFilters(RegisteredConnectedEquipmentV1Filters filters);
    }
}