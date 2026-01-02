using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms
{
    public interface IAlarmV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        List<WebAlarmV1> Search(WebAlarmV1Constraints constraints, WebAlarmV1Filters filter, TrnSearchSettingsV1 settings);
        List<WebAlarmReportV1> SearchForReport(WebAlarmV1Constraints constraints, WebAlarmV1ReportFilters filter, TrnSearchSettingsV1 settings);
        WebAlarmExtendedV1 LoadForExtended(string id);
        List<string> Update(WebAlarmV1Constraints constraints, MassiveAlarmUpdateStatusRequestExtendedV1 request);
        List<TammAlarmDashboardV1> SearchForDashboard(MdmServiceKind service, string companyId, TammAlarmDashboardV1Filters filters, TrnSearchSettingsV1 settings);

        string GetCompanyIdFromDeviceId(string deviceId);
        string GetInternalCompanyIdFromDeviceId(string deviceId);
        string GetInternalCompanyIdFromProcessingAlarmId(string id, ITrnTextEncryptor encryptor);
        string GetDeviceIdFromProcessingAlarmId(string id);
        string TryGetInternalDeviceIdForLog(string deviceId);

        List<InternalDeviceClassAndCategory> GetDeviceClassAndCategory(string idn, List<string> deviceIds);

        AlarmInProgressV1 LoadAlarmInProgress(string warehouseDeviceId, int alarmValue, MdmAlarmType type);
        AlarmInProgressTimingInfoV1 LoadAlarmTimingInfo(string warehouseDeviceId, int alarmValue, MdmAlarmType type);
        void CreateOccurrence(IAlarmInProgressStartInfo alarmInProgress, DateTime alarmTimestamp, InternalBaseAlarmFurtherInfoV1 furtherInfo);
        void UpdateLastOccurrenceIfNewer(string alarmInProgressId, string reportingAlarmId, DateTime alarmTimestamp, InternalBaseAlarmFurtherInfoV1 furtherInfo, uint? alarmCounter = null);
        AlarmInProgressTimingInfoV1 CreateAlarm(InternalDataForAlarmProcessingBaseInfoV1 alarmData, InternalBaseAlarmFurtherInfoV1 furtherInfo, InternalDataForAlarmBaseInfoV1 alarmBaseInfo, string processingAlarmId = null, int alarmCounter = 0, DateTime? counterTimestamp = null);
        void SolveAlarmAndDeleteProcessing(string id, DateTime timestamp,string notes, string processingAlarmId = null);
        void DeleteProcessingAlarm(string processingAlarmId);
        void CreateProcessingAlarms(List<DeviceAlarmBaseInfoV1> deviceAlarmInfo);
        AlarmInProgressReferenceV1 CreateProcessingAlarm(DeviceAlarmBaseInfoV1 deviceAlarmInfo);
        bool IsInsideInstallationTolerance(string warehouseDeviceId, DateTime referenceDate, uint daysOfToleranceAfterInstallation);
        DateTime? LoadInstallationDate(string warehouseDeviceId, DateTime referenceDate);
        Dictionary<string, AlarmInProgressV1> GetProcessingAlarms(string idn, IEnumerable<string> deviceIds, MdmAlarmType alarmType, int alarmValue);

        int UnmarkForAlarmProcessingCleanup(long marker);
        int UnmarkProcessingAlarms(List<long> markers);
        void CreateAlarm(AlarmInProgressV1 item, string currentConfig);
        int UpdateLastOccurrenceAndDetectionDate(List<string> alarmIDs);
        int UpdateProcessingAlarmCounter(string processingAlarmId, int consecutiveKOs, DateTime occurrenceTimestamp);
        int CleanupManuallySolvedAlarms(uint thresholdDays, int maxItems);

        int CleanupDeviceEventForAlarmProcessingHistory(uint thresholdDays, int maxItemsPerIteration);
        void UnmarkDeviceEventsForAlarmProcessingCleanup(long cleanupMarker);
        MarkedData<InternalDeviceEventForAlarmProcessingV1> MarkDeviceEventsItems(long marker, int maxItems);
        void RemoveAndLogDeviceEvents(long marker);
        int DeleteDailyProcessedAlarmDevicesBefore(DateTime clearBefore);

        int CleanupCommunicationForAlarmProcessingHistory(uint thresholdDays, int maxItemsPerIteration);
        void UnmarkCommunicationForAlarmProcessingCleanup(long cleanupMarker);
        MarkedData<InternalCommunicationForAlarmProcessingV1> MarkCommunicationItems(long marker, int maxItems);
        void RemoveAndLogCommunications(long marker);
        bool IsManualResolutionRecent(string companyId, Dictionary<string, uint> thresholdDaysByIdn, DateTime manualResolutionDate);

        int CleanupReadingsForAlarmProcessingHistory(uint thresholdDays, int maxItemsPerIteration);
        void UnmarkReadingForAlarmProcessingCleanup(long cleanupMarker);
        MarkedData<InternalReadingForAlarmProcessingV1> MarkReadingItems(long marker, int maxItems);
        void RemoveAndLogReadings(long marker);
        uint CountLastImportedReadings(string deviceId, MdmReadingMeasureType measureType, MdmReadingValidity validity, int nReadingsToCheck, DateTime toDate);
        List<AlarmInProgressV1> GetDaysWithoutConsumptionProcessingAlarms(string idn, List<string> deviceIds, MdmAlarmType alarmType);
        List<InternalImportedReadingForAlarmV1> GetImportedReadingsFromDate(string deviceId, MdmReadingMeasureType measureType, DateTime startDate, bool includeStartDate, uint maxSearchDepthInReadingProcessingHistory);
        List<InternalImportedReadingForAlarmV1> GetLastImportedReadings(string deviceId, MdmReadingMeasureType measureType, uint nReadingsToCheck, DateTime fromDate, DateTime toDate);

        int CleanupLoadProfilesForAlarmProcessingHistory(uint thresholdDays, int maxItemsPerIteration);
        void UnmarkLoadProfileForAlarmProcessingCleanup(long cleanupMarker);
        MarkedData<InternalLoadProfileForAlarmProcessingV1> MarkLoadProfileItems(long marker, int maxItems);
        void RemoveAndLogLoadProfiles(long marker);

        int CleanupDeviceDataForAlarmProcessingHistory(uint thresholdDays, int maxItemsPerIteration);
        void UnmarkDeviceDataForAlarmProcessingCleanup(long cleanupMarker);
        MarkedData<InternalDeviceDataForAlarmProcessingV1> MarkDeviceDataItems(long marker, int maxItems);
        void RemoveAndLogDeviceData(long marker);
        IEnumerable<AlarmInProgressWithDeviceDataId> GetClockMisalignmentProcessingAlarms(IEnumerable<long> clockMisalignmentItemIds);

        MarkedData<AlarmInProgressV1> MarkNeverCommunicatingProcessingAlarmItems(long marker, int maxItems, Dictionary<string, Dictionary<MdmServiceKind, uint>> thresholdsDaysForIDN);
        IEnumerable<AlarmInProgressV1> GetNeverCommunicatingSolvingProcessingAlarms(IEnumerable<InternalCommunicationForAlarmProcessingV1> communicationItems);

        MarkedData<DailyProcessingAlarmDevice> MarkDailyAlarmItemsForCommunicationStability(MdmServiceKind service, DateTime processingDay, long marker, int maxItems, List<string> enabledIdns, Dictionary<string, uint> daysOfToleranceByIdn);
        IEnumerable<AlarmInProgressV1> GetCommunicationStabilitySolvingProcessingAlarms(IEnumerable<InternalCommunicationForAlarmProcessingV1> communicationItems);

        MarkedData<DailyProcessingAlarmDevice> MarkDailyAlarmItemsForMissingCommunications(MdmServiceKind service, DateTime processingDay, long marker, int maxItems, List<string> enabledIdns, Dictionary<string, uint> daysOfToleranceByIdn);
        IEnumerable<AlarmInProgressV1> GetMissingCommunicationsSolvingProcessingAlarms(IEnumerable<InternalCommunicationForAlarmProcessingV1> communicationItems);
        IEnumerable<ExpectedMissingCommunicationsDevice> GetLastMissingCommunications(DateTime processingDate, List<string> deviceIds, Dictionary<string, uint> thresholdDaysByIdn, bool onlySuccessfulComms);
        IEnumerable<AlarmInProgressV1> GetConsecutiveFailedCommunicationsSolvingProcessingAlarms(IEnumerable<InternalCommunicationForAlarmProcessingV1> communicationItems);
    }
}