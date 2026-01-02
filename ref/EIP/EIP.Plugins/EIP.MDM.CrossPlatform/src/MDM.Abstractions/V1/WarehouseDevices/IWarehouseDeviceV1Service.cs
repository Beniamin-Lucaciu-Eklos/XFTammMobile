using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseMeters;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices
{
    public interface IWarehouseDeviceV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDto> LoadForApi(MdmServiceKind service, string id, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForApi(WarehouseDeviceV1Constraints constraints, WarehouseDeviceV1Filters filters, TrnSearchSettingsV1 settings);
        
        TrnDataOutcome<TrnDtoCollection> SearchForApiExtended(WarehouseDeviceV1Constraints constraints, WarehouseDeviceV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDtoCollection SearchForReport(WarehouseDeviceV1Constraints constraints, WarehouseDeviceV1Filters filters, TrnReportSettingsV1 settings);

        List<WarehouseDeviceV1> Search(WarehouseDeviceV1Constraints constraints, WarehouseDeviceV1Filters filters, TrnSearchSettingsV1 settings, bool applyLoggedUserRules);
        List<WarehouseDeviceV1> SearchByExternalIdentifier(MdmServiceKind service, string companyId, TrnStringFilter serialNumberFilter, TrnStringFilter remoteReadingIdFilter, TrnSearchSettingsV1 searchSettings);
        List<WarehouseDeviceExtendedV1> SearchExtended(WarehouseDeviceV1Constraints constraints, WarehouseDeviceV1Filters filters, TrnSearchSettingsV1 settings, bool applyLoggedUserRules);
        
        WarehouseDeviceV1 LoadByExternalIdentifier(TrnStringFilter serialNumber, TrnStringFilter remoteReadingId);

        void ValidateSearchConstraints(WarehouseDeviceV1Constraints constraints);
        void ValidateSearchFilters(WarehouseDeviceV1Filters filters);


        Task SynchronizeFromMasterTableToTammExtendedTableAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        Task CheckDataChangeForTriggerCreationAsync(int maxItemsPerIteration, int maxIterations, int updateTresholdInHours, CancellationToken cancellationToken);

        Task ElaborateTriggerHesConfigurationAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
    }
}