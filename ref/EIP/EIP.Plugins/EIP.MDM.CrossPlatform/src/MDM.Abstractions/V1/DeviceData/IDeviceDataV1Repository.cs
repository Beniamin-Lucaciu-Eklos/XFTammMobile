using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData
{
    public interface IDeviceDataV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        DeviceDataV1 Load(MdmServiceKind service, string id);
        DeviceDataExtendedV1 LoadForExtended(MdmServiceKind service, string id);
        DeviceDataExtendedV1 LoadForCurrentDeviceDataExtended(MdmServiceKind service, string id);
        List<DeviceDataV1> Search(DeviceDataV1Constraints constraints, DeviceDataV1Filters filters, TrnSearchSettingsV1 settings);
        List<DeviceDataExtendedV1> SearchForExtended(DeviceDataV1Constraints constraints, DeviceDataExtendedV1Filters filters, TrnSearchSettingsV1 settings);
        List<DeviceDataExtendedV1> SearchForCurrentDeviceDataExtended(CurrentDeviceDataV1Constraints constraints, CurrentDeviceDataV1Filters filters, TrnSearchSettingsV1 settings);
        int UnmarkElaboratedForCleanup(long cleanupMarker);
        int MarkForInsertIntoReportingTable(long marker, int maxItems);
        int MarkForExportPreparation(long marker, int maxItems);
        int ChangeStatusAndLog(long marker, MdmInternalDeviceDataStatus currentStatus, MdmInternalDeviceDataStatus newStatus);
        void InsertHistoryIntoReportingTable(long marker);
        void InsertChangesIntoReportingTable(long marker);
        int PrepareExport(long marker, IEnumerable<string> internalEnabledCompanyIds, MdmDeviceDataDestinationType destination);

        int MarkForAlarmsProcessing(long marker, int maxItems);
        int InsertIntoProcessingForAlarms(long marker, Dictionary<string, List<MdmServiceKind>> enabledServicesByIdn, List<string> configuredDataCodes);

        int CleanupHistoryProcessedData(int maxItems);
        int CleanupChangesProcessedData(int maxItems, uint processedDataCleanupDays);
        int DeleteProcessedAndLog(long marker, MdmInternalDeviceDataStatus currentStatus, MdmInternalDeviceDataStatus newStatus);
        int DeleteProcessedAndLog(long marker, MdmInternalDeviceDataStatus currentStatus, MdmInternalDeviceDataStatus newStatus, Dictionary<string, List<MdmServiceKind>> servicesByIdn);

        List<InternalDeviceRawDataToExportV1> MarkForExport(long marker, TrnSearchSettingsV1 settings);
        void BulkInsertForExportedItems(List<InternalSentErpDeviceDataV1> sentErpDeviceData);
        int UnmarkExport(List<string> markers);
        int UnmarkExportForCleanup(string cleanupMarker);
        int DeleteItemsToExport(List<InternalSentErpDeviceDataV1> sentDeviceData);
        int CleanupExportedData(int maxItems, uint processedDataCleanupExportDays);
    }
}
