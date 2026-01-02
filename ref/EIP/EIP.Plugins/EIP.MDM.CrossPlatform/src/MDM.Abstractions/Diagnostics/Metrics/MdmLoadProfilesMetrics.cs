using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics
{
    public interface IMdmLoadProfilesMetrics
    {
        IMdmMetricQueueCounter<int> EnelMeterAcquiredMessages { get; }

        IMdmMetricQueueCounter<int> EnelMeterInsertedItems { get; }

        IMdmMetricCounter<int> McdmProcessedItems { get; }

        IMdmMetricCounter<int> GMEAcquiredMessages { get; }

        IMdmMetricCounter<int> GMEInsertedItems { get; }
    }

    [ExcludeFromCodeCoverage]
    public class MdmLoadProfilesMetrics : IMdmLoadProfilesMetrics
    {
        public const string LoadProfileScopeName = "MDM_LP";
        public const string LoadProfileScopeVersion = "1.0";
        public const string EnelMeterLoadProfileAcquiredMessagesMetricName = "EnelMeterLoadProfileAcquiredMessages";
        public const string EnelMeterLoadProfileInsertedItemsMetricName = "EnelMeterLoadProfileInsertedItems";
        public const string McdmLoadProfileProcessedItemsMetricName = "McdmLoadProfileProcessedItems";
        public const string GMELoadProfileAcquiredMessagesMetricName = "GMELoadProfileAcquiredMessages";
        public const string GMELoadProfileInsertedItemsMetricName = "GMELoadProfileInsertedItems";

        public IMdmMetricQueueCounter<int> EnelMeterAcquiredMessages { get; set; }

        public IMdmMetricQueueCounter<int> EnelMeterInsertedItems { get; set; }

        public IMdmMetricCounter<int> McdmProcessedItems { get; set; }

        public IMdmMetricCounter<int> GMEAcquiredMessages { get; set; }

        public IMdmMetricCounter<int> GMEInsertedItems { get; set; }
    }
}
