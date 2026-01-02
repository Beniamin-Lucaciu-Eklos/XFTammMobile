using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Metrics;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Diagnostics;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics
{
    public interface IMdmMetrics : ITrnMetrics
    {
        IMdmLoadProfilesMetrics LoadProfiles { get; }
        IMdmReadingsMetrics Readings { get; }
        IMdmWorkOrdersMetrics WorkOrders { get; }

        new MdmMetricsSettings Settings { get; }
    }

    [ExcludeFromCodeCoverage]
    public class MdmMetrics : TrnMetrics, IMdmMetrics
    {
        public MdmMetrics(MdmMetricsSettings settings,
                            ITrnMetricsProvider metricsProvider,
                            Dictionary<string, Meter> meters,
                            Dictionary<string, ITrnMetric> metrics,
                            IMdmLoadProfilesMetrics loadProfiles,
                            IMdmReadingsMetrics readings,
                            IMdmWorkOrdersMetrics workOrders)
            : base(settings, metricsProvider, meters, metrics)
        {
            LoadProfiles = TrnGuard.ThrowIfNull(loadProfiles, nameof(loadProfiles));
            Readings = TrnGuard.ThrowIfNull(readings, nameof(readings));
            WorkOrders = TrnGuard.ThrowIfNull(workOrders, nameof(workOrders));
        }

        public IMdmLoadProfilesMetrics LoadProfiles { get; }
        public IMdmReadingsMetrics Readings { get; }
        public IMdmWorkOrdersMetrics WorkOrders { get; }

        public new MdmMetricsSettings Settings => (MdmMetricsSettings)base.Settings;
    }
}
