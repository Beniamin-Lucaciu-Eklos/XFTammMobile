using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics
{
    public interface IMdmReadingsMetrics
    {
        IMdmMetricQueueCounter<int> EnelMeterAcquiredMessages { get; }

        IMdmMetricQueueCounter<int> EnelMeterInsertedItems { get; }

        IMdmMetricCounter<int> McdmProcessedItems { get; }

        IMdmMetricCounter<int> GMEAcquiredMessages { get; }

        IMdmMetricCounter<int> GMEInsertedItems { get; }
    }

    [ExcludeFromCodeCoverage]
    public class MdmReadingsMetrics : IMdmReadingsMetrics
    {
        public const string ReadingsScopeName = "MDM_REA";
        public const string ReadingsScopeVersion = "1.0";
        public const string EnelMeterReadingAcquiredMessagesMetricName = "EnelMeterReadingAcquiredMessages";
        public const string EnelMeterReadingInsertedItemsMetricName = "EnelMeterReadingInsertedItems";
        public const string McdmReadingProcessedItemsMetricName = "McdmReadingProcessedItems";
        public const string GMEReadingAcquiredMessagesMetricName = "GMEReadingAcquiredMessages";
        public const string GMEReadingInsertedItemsMetricName = "GMEReadingInsertedItems";

        public IMdmMetricQueueCounter<int> EnelMeterAcquiredMessages { get; set; }

        public IMdmMetricQueueCounter<int> EnelMeterInsertedItems { get; set; }

        public IMdmMetricCounter<int> McdmProcessedItems { get; set; }

        public IMdmMetricCounter<int> GMEAcquiredMessages { get; set; }

        public IMdmMetricCounter<int> GMEInsertedItems { get; set; }
    }
}
