using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Metrics;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Diagnostics;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics
{
    public interface IMdmMetaMetrics : ITrnMetrics
    {
        IMdmAppMetaMetrics AppMetaMetrics { get; }
        IMdmDetailMetaMetrics DetailMetaMetrics { get; }

        new MdmMetricsSettings Settings { get; }
    }

    [ExcludeFromCodeCoverage]
    public class MdmMetaMetrics : TrnMetrics, IMdmMetaMetrics
    {
        public MdmMetaMetrics(MdmMetricsSettings settings,
                            ITrnMetricsProvider metricsProvider,
                            Dictionary<string, Meter> meters,
                            Dictionary<string, ITrnMetric> metrics,
                            IMdmAppMetaMetrics appMetaMetrics,
                            IMdmDetailMetaMetrics metaMetrics)
            : base(settings, metricsProvider, meters, metrics)
        {
            AppMetaMetrics = TrnGuard.ThrowIfNull(appMetaMetrics, nameof(appMetaMetrics));
            DetailMetaMetrics = TrnGuard.ThrowIfNull(metaMetrics, nameof(metaMetrics));
        }

        public IMdmAppMetaMetrics AppMetaMetrics { get; }
        public IMdmDetailMetaMetrics DetailMetaMetrics { get; }

        public new MdmMetricsSettings Settings => (MdmMetricsSettings)base.Settings;
    }
}
