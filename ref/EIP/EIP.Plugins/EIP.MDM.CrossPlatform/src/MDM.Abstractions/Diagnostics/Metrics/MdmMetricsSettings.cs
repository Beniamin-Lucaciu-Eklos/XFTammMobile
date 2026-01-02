using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public class MdmMetricsSettings : TrnMetricsSettings
    {
        public const int MetaMetricsExportPeriodMilliseconds = 3600000;

        public bool ProcessingAndExportEnabled { get; set; }

        public bool EnelMeterLoadProfileAcquiredMessagesMetricEnabled { get; set; }
        public bool EnelMeterLoadProfileInsertedItemsMetricEnabled { get; set; }
        public bool McdmLoadProfileProcessedItemsMetricEnabled { get; set; }
        public bool GMELoadProfileAcquiredMessagesMetricEnabled { get; set; }
        public bool GMELoadProfileInsertedItemsMetricEnabled { get; set; }

        public bool EnelMeterReadingAcquiredMessagesMetricEnabled { get; set; }
        public bool EnelMeterReadingInsertedItemsMetricEnabled { get; set; }
        public bool McdmReadingProcessedItemsMetricEnabled { get; set; }
        public bool GMEReadingAcquiredMessagesMetricEnabled { get; set; }
        public bool GMEReadingInsertedItemsMetricEnabled { get; set; }

        public bool EnelMeterCmoSentRequestMessagesMetricEnabled { get; set; }
        public bool EnelMeterCmoAcquiredResponseMessagesMetricEnabled { get; set; }
        public bool EnelMeterCmoAcquiredPublishMessagesMetricEnabled { get; set; }
        public bool MdmwCmoSentItemsMetricEnabled { get; set; }

        public DateTime StartValidityDate { get; set; }

        public string MetricsDefaultIDN { get; set; }

        public bool IsValid => StartValidityDate != DateTime.MinValue && StartValidityDate != DateTime.MaxValue;
    }
}
