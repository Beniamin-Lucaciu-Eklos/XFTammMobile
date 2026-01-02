using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.Readings;
using Terranova.EIP.Plugin.MDMM.Domain.V1;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings
{
    public interface IReadingV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        List<ReadingV1> Search(ReadingV1Constraints constraints, ReadingV1Filters filters, TrnSearchSettingsV1 settings);
        List<ReadingData> SearchForTerranovaReadings(ReadingV1Constraints constraints, ReadingDataFilters filters, TrnSearchSettingsV1 settings);

        ReadingV1 Create(ReadingV1 dto);

        int Create(InternalDeviceReadingV1 deviceReading);
        
        void CreateForProcessing(InternalDeviceReadingForProcessingV1 deviceReading);
        void BulkCreateForProcessing(List<InternalDeviceReadingForProcessingV1> deviceReadings);

        int MarkForPrevalidationBase(long marker, int maxItems);
        void PerformPrevalidationBase(long marker);
        int MarkForInsertIntoReportingTable(long marker, int maxItems);
        void InsertIntoReportingTable(long marker);
        int MarkForInsertIntoExportTable(long marker, int maxItems);
        void InsertIntoExportTable(long marker, List<KeyValuePair<string, MdmReadingValidity>> companyValidityConfiguration);
        int MarkForFinalizeProcessedItems(long marker, int maxItems);
        void FinalizeProcessedItems(long marker);
        void FinalizeProcessedItemsForAlarms(long marker, Dictionary<string, List<MdmServiceKind>> enabledServicesByIdn);
        int InsertIntoProcessingForAlarms(long marker, Dictionary<string, List<MdmServiceKind>> enabledServicesByIdn);
        int MarkForDeleteProcessedItems(long marker, int maxItems);
        int DeleteProcessedItems(long marker);
        int Unmark(long marker);
        int UnmarkProcessingAndExportingForCleanup(long cleanupMarker);
        int ProcessingHistoryCleanup(uint thresholdDays, int maxItems);
        int ExportHistoryCleanup(uint thresholdDays, int maxItems);
        int RejectedHistoryCleanup(uint thresholdDays, int maxItems);
        int SearchToImportInReportingTableRequestReadingsCount(string reqId, string deviceId);
    }
}