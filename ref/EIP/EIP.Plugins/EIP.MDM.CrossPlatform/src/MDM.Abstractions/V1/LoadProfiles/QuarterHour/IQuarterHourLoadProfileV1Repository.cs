using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.QuarterHour;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour
{
    public interface IQuarterHourLoadProfileV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        MonthlyLoadProfileAggregatedV1 LoadMonthly(MonthlyLoadProfileV1Constraints constraints, string supplyPointCode);
        List<MonthlyLoadProfileAggregatedV1> SearchMonthly(MonthlyLoadProfileV1Constraints constraints, MonthlyLoadProfileV1Filters filters, TrnSearchSettingsV1 settings);
        DailyLoadProfileAggregatedV1 LoadDaily(DailyLoadProfileV1Constraints constraints, string supplyPointCode);
        List<DailyLoadProfileAggregatedV1> SearchDaily(DailyLoadProfileV1Constraints constraints, DailyLoadProfileV1Filters filters, TrnSearchSettingsV1 settings);
        HourlyLoadProfileAggregatedV1 LoadHourly(MdmServiceKind service, uint version, MdmQuarterHourLoadProfileMeasureType physicalQuantity, DateTime date, string supplyPointCode);
        List<HourlyLoadProfileAggregatedV1> SearchHourly(HourlyLoadProfileV1Constraints constraints, HourlyLoadProfileV1Filters filters, TrnSearchSettingsV1 settings);
        QuarterHourlyLoadProfileAggregatedV1 LoadQuarterHourly(MdmServiceKind service, uint version, MdmQuarterHourLoadProfileMeasureType physicalQuantity, DateTime date, string supplyPointCode);
        List<RateStatistics> LoadRateStatistics(MdmServiceKind service, uint version, MdmQuarterHourLoadProfileMeasureType physicalQuantity, DateTime dateFrom, DateTime dateTo, string supplyPointCode);
        List<QuarterHourlyLoadProfileAggregatedV1> SearchQuarterHourly(QuarterHourlyLoadProfileV1Constraints constraints, QuarterHourlyLoadProfileV1Filters filters, TrnSearchSettingsV1 settings);
        int UnmarkProcessingAndExportingForCleanup(long cleanupMarker);
        int MarkForPrevalidationBase(long marker, int maxItems);
        void PerformPrevalidationBase(long marker);
        void InsertIntoReportingTable(long marker);
        int MarkForInsertIntoReportingTable(long marker, int maxItems);

        int MarkForInsertIntoExportingTableOnlyExportMcdm(long marker, int maxItems);
       int MarkForInsertIntoExportingTableOnlyExportMdmm(long marker, int maxItems);
        void InsertIntoExportingTableOnlyExportMdmm(long marker, uint monthsBackward);
        void InsertIntoExportingTableOnlyExportMcdm(long marker, int cutOffMinutesThresholdForExport);

        int MarkForInsertIntoExportingTable(long marker, int maxItems);
        void InsertIntoExportingTable(long marker, int cutOffMinutesThresholdForExport, uint monthsBackward);


        int MarkForFinalizeProcessedItems(long marker, int maxItems);
        int InsertIntoProcessingForAlarms(long marker, Dictionary<string, List<MdmServiceKind>> enabledServicesByIdn);
        void FinalizeProcessedItemsForAlarms(long marker, Dictionary<string, List<MdmServiceKind>> enabledServicesByIdn);
        void FinalizeProcessedItems(long marker);
        int MarkForDeleteProcessedItems(long marker, int maxItems);
        int DeleteProcessedItems(long marker);

        int ProcessingHistoryCleanup(uint thresholdDays, int maxItems);
        int ExportHistoryCleanup(uint thresholdDays, int maxItems);
        int RejectedHistoryCleanup(uint thresholdDays, int maxItems);

        int UnmarkRejectedForCleanup(long cleanupMarker);
        int MarkForImportMobileRejectedData(long marker, int maxItems);
        int TryImportMobileRejectedData(long marker, int maxItems);
        int UpdateVerificationDateAndUnmark(long marker);
    }
}