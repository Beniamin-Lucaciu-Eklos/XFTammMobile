using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics
{
    public interface IMdmDetailMetaMetrics
    {
        // MDM_LP
        IMdmMetricCounter<int> MetaEnelMeterLoadProfileAcquiredMessages { get; }
        IMdmMetricCounter<int> MetaEnelMeterLoadProfileInsertedItems { get; }
        IMdmMetricCounter<int> MetaMcdmLoadProfileProcessedItems { get; }
        IMdmMetricCounter<int> MetaGMELoadProfileAcquiredMessages { get; }
        IMdmMetricCounter<int> MetaGMELoadProfileInsertedItems { get; }

        // MDM_REA
        IMdmMetricCounter<int> MetaEnelMeterReadingAcquiredMessages { get; }
        IMdmMetricCounter<int> MetaEnelMeterReadingInsertedItems { get; }
        IMdmMetricCounter<int> MetaMcdmReadingProcessedItems { get; }
        IMdmMetricCounter<int> MetaGMEReadingAcquiredMessages { get; }
        IMdmMetricCounter<int> MetaGMEReadingInsertedItems { get; }

        // MDM_WO
        IMdmMetricCounter<int> MetaEnelMeterCmoSentRequestMessages { get; }
        IMdmMetricCounter<int> MetaEnelMeterCmoAcquiredResponseMessages { get; }
        IMdmMetricCounter<int> MetaEnelMeterCmoAcquiredPublishMessages { get; }
        IMdmMetricCounter<int> MetaMdmwCmoSentItems { get; }
    }

    [ExcludeFromCodeCoverage]
    public class MdmDetailMetaMetrics : IMdmDetailMetaMetrics
    {
        public const string MetaMetricsScopeName = "x-info-metric-";
        public const string MetaMetricsScopeVersion = "1.0";

        // MDM_LP
        public const string MetaEnelMeterLoadProfileAcquiredMessagesMetricName = "EnelMeterLoadProfileAcquiredMessages";
        public const string MetaEnelMeterLoadProfileInsertedItemsMetricName = "EnelMeterLoadProfileInsertedItems";
        public const string MetaMcdmLoadProfileProcessedItemsMetricName = "McdmLoadProfileProcessedItems";
        public const string MetaGMELoadProfileAcquiredMessagesMetricName = "GMELoadProfileAcquiredMessages";
        public const string MetaGMELoadProfileInsertedItemsMetricName = "GMELoadProfileInsertedItems";

        // MDM_REA
        public const string MetaEnelMeterReadingAcquiredMessagesMetricName = "EnelMeterReadingAcquiredMessages";
        public const string MetaEnelMeterReadingInsertedItemsMetricName = "EnelMeterReadingInsertedItems";
        public const string MetaMcdmReadingProcessedItemsMetricName = "McdmReadingProcessedItems";
        public const string MetaGMEReadingAcquiredMessagesMetricName = "GMEReadingAcquiredMessages";
        public const string MetaGMEReadingInsertedItemsMetricName = "GMEReadingInsertedItems";

        // MDM_WO
        public const string MetaEnelMeterCmoSentRequestMessagesMetricName = "EnelMeterCmoSentRequestMessages";
        public const string MetaEnelMeterCmoAcquiredResponseMessagesMetricName = "EnelMeterCmoAcquiredResponseMessages";
        public const string MetaEnelMeterCmoAcquiredPublishMessagesMetricName = "EnelMeterCmoAcquiredPublishMessages";
        public const string MetaMdmwCmoSentItemsMetricName = "MdmwCmoSentItems";

        // MDM_LP
        public IMdmMetricCounter<int> MetaEnelMeterLoadProfileAcquiredMessages { get; set; }
        public IMdmMetricCounter<int> MetaEnelMeterLoadProfileInsertedItems { get; set; }
        public IMdmMetricCounter<int> MetaMcdmLoadProfileProcessedItems { get; set; }
        public IMdmMetricCounter<int> MetaGMELoadProfileAcquiredMessages { get; set; }
        public IMdmMetricCounter<int> MetaGMELoadProfileInsertedItems { get; set; }

        // MDM_REA
        public IMdmMetricCounter<int> MetaEnelMeterReadingAcquiredMessages { get; set; }
        public IMdmMetricCounter<int> MetaEnelMeterReadingInsertedItems { get; set; }
        public IMdmMetricCounter<int> MetaMcdmReadingProcessedItems { get; set; }
        public IMdmMetricCounter<int> MetaGMEReadingAcquiredMessages { get; set; }
        public IMdmMetricCounter<int> MetaGMEReadingInsertedItems { get; set; }

        // MDM_WO
        public IMdmMetricCounter<int> MetaEnelMeterCmoSentRequestMessages { get; set; }
        public IMdmMetricCounter<int> MetaEnelMeterCmoAcquiredResponseMessages { get; set; }
        public IMdmMetricCounter<int> MetaEnelMeterCmoAcquiredPublishMessages { get; set; }
        public IMdmMetricCounter<int> MetaMdmwCmoSentItems { get; set; }
    }
}
