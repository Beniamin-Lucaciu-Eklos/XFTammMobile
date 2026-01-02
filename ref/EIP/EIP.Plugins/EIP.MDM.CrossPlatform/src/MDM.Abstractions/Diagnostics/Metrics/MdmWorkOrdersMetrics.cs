using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics
{
    public interface IMdmWorkOrdersMetrics
    {
        IMdmMetricQueueCounter<int> EnelMeterCmoSentRequestMessages { get; }

        IMdmMetricQueueCounter<int> EnelMeterCmoAcquiredResponseMessages { get; }

        IMdmMetricQueueCounter<int> EnelMeterCmoAcquiredPublishMessages { get; }

        IMdmMetricCounter<int> MdmwCmoSentItems { get; }
    }

    [ExcludeFromCodeCoverage]
    public class MdmWorkOrdersMetrics : IMdmWorkOrdersMetrics
    {
        public const string WorkOrdersScopeName = "MDM_WO";
        public const string WorkOrdersScopeVersion = "1.0";
        public const string EnelMeterCmoSentRequestMessagesMetricName = "EnelMeterCmoSentRequestMessages";
        public const string EnelMeterCmoAcquiredResponseMessagesMetricName = "EnelMeterCmoAcquiredResponseMessages";
        public const string EnelMeterCmoAcquiredPublishMessagesMetricName = "EnelMeterCmoAcquiredPublishMessages";
        public const string MdmwCmoSentItemsMetricName = "MdmwCmoSentItems";

        public IMdmMetricQueueCounter<int> EnelMeterCmoSentRequestMessages { get; set; }

        public IMdmMetricQueueCounter<int> EnelMeterCmoAcquiredResponseMessages { get; set; }

        public IMdmMetricQueueCounter<int> EnelMeterCmoAcquiredPublishMessages { get; set; }

        public IMdmMetricCounter<int> MdmwCmoSentItems { get; set; }
    }
}
