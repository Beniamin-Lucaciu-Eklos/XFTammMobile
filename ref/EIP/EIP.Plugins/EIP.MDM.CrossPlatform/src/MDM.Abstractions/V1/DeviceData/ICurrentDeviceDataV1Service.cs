using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData
{
    public interface ICurrentDeviceDataV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDto> LoadForExtendedApi(CurrentDeviceDataV1Constraints constraints, string id, TrnSearchSettingsV1 settings);
        TrnDataOutcome<TrnDtoCollection> SearchForExtendedApi(CurrentDeviceDataV1Constraints constraints, CurrentDeviceDataV1Filters filters, TrnSearchSettingsV1 settings);
        TrnDtoCollection SearchForReport(CurrentDeviceDataV1Constraints constraints, CurrentDeviceDataV1Filters filters, TrnReportSettingsV1 settings);
        void ValidateSearchConstraints(CurrentDeviceDataV1Constraints constraints);
        void ValidateSearchFilters(CurrentDeviceDataV1Filters filters);
        List<DeviceDataExtendedV1> SearchForExtended(CurrentDeviceDataV1Constraints constraints, CurrentDeviceDataV1Filters filters, TrnSearchSettingsV1 settings);
    }
}