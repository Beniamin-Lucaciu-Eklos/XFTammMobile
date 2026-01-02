using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CoreTablesExtension;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices
{
    public interface IWarehouseDeviceV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        WarehouseDeviceV1 Load(MdmServiceKind service, string id);
        List<WarehouseDeviceV1> Search(WarehouseDeviceV1Constraints constraints, WarehouseDeviceV1Filters filters, TrnSearchSettingsV1 settings);
        List<WarehouseDeviceExtendedV1> SearchExtended(WarehouseDeviceV1Constraints constraints, WarehouseDeviceV1Filters filters, TrnSearchSettingsV1 settings);
        List<WarehouseDeviceV1> SearchByExternalIdentifier(MdmServiceKind service, string companyId, TrnStringFilter serialNumberFilter, TrnStringFilter remoteReadingIdFilter, TrnSearchSettingsV1 settings);
        WarehouseDeviceV1 LoadByExternalIdentifier(TrnStringFilter serialNumber, TrnStringFilter remoteReadingId);

        int CreateMissingRowsFromMasterTableToTammExtendedTable(int maxItems, Dictionary<string, List<MdmServiceKind>> managedMasterfilesOfAllCompanies);
        MarkedData<InternalCoreTablesExtension<InternalWarehouseDeviceForTammSynchronizationV1>> MarkNewItems(long marker, int maxItems, int processLinesOlderInHour, Dictionary<string, List<MdmServiceKind>> managedMasterfilesOfAllCompanies);
        int UpdateForDataChange(List<InternalCoreTablesExtension<InternalWarehouseDeviceForTammSynchronizationV1>> items);
        int Delete(List<InternalCoreTablesExtension<InternalWarehouseDeviceForTammSynchronizationV1>> items, long marker);
        void Unmark(long marker);
        void UnmarkForCleanup(long marker);

        MarkedData<InternalExpectedDeviceComunication> MarkForExpectedDailyDeviceCommunicationsCalculation(long marker, int maxItems, uint numberOfDaysToGenerate);
        void UnmarkAndUpdateCalculatedExpectedDailyDeviceCommunications(string deviceId, DateTime computationDay);
        void UpdateImportExpectedDailyDeviceCommunicationsItems(string deviceId, DateTime computationDay);
        bool CheckIsInstalled(DateTime expectedDay, InternalExpectedDeviceComunication extectedCommunication);
        void UpdateHesPluginDeviceComputationDay(string deviceId, DateTime computationDay);
    }
}
