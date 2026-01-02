using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceFirmware
{
    public interface IDeviceFirmwareV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDto> LoadForApi(string id, TrnSearchSettingsV1 settings);
        TrnDataOutcome<TrnDtoCollection> SearchForApi(DeviceFirmwareInfoV1Filters filters, TrnSearchSettingsV1 settings);
        TrnDtoCollection SearchForReport(DeviceFirmwareInfoV1Filters filters, TrnReportSettingsV1 settings);
        TrnDataOutcome<DeviceFirmwareInfoV1> Create(DeviceFirmwareV1 dto);
        TrnDataOutcome<DeviceFirmwareInfoV1> Update(DeviceFirmwareEditV1 dto);
        TrnDataOutcome<int> Delete(string id);
        void ValidateSearchFilters(DeviceFirmwareInfoV1Filters filters);
        Task AlignOnHesAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        bool AlignOnHes(InternalDeviceFirmwareV1 firmware, InternalHesPluginMainInfoV1 plugin);
    }
}