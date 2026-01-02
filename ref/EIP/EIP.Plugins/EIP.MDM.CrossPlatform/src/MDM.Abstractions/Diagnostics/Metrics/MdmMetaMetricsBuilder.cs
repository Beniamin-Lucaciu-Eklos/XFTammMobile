using OpenTelemetry.Exporter;
using OpenTelemetry.Metrics;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Metrics;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Diagnostics;
using Terranova.CrossPlatform.Core.Diagnostics.OpenTelemetry.Metrics;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public class MdmMetaMetricsBuilder : TrnMetricsOpenTelemetryBuilder<IMdmMetaMetrics, MdmMetricsSettings, MdmMetaMetricsBuilder>
    {
        public MdmMetaMetricsBuilder(MdmMetricsSettings settings)
            : base(settings)
        {
        }

        protected class MdmMetricFactory : MetricFactory
        {
            public MdmMetricFactory(MdmMetricKey key, Meter meter, Func<MdmMetricKey, Meter, ITrnMetric> metric)
                : base(key, meter, (k, m) => metric((MdmMetricKey)k, m))
            {
            }
        }

        /// <summary>
        /// Scope must be max 29 chars length
        /// </summary>
        /// <param name="scope"></param>
        /// <returns></returns>
        public MdmMetaMetricsBuilder CreateCounter<T>(MdmMetricKey metricKey,
                                                    bool enabled,
                                                    Action<MdmMetricCounter<T>> acquireCounter,
                                                    string unit = null,
                                                    string description = null)
            where T : struct, IConvertible
        {
            TrnGuard.ThrowIfNull(metricKey, nameof(metricKey));

            ValidateMetricsStreamsAvalability();

            ValidateUniqueMetricKey(metricKey);

            Meter meter = GetOrAddScope(metricKey.Scope);

            var metric = new MdmMetricFactory(metricKey, meter, (mk, m) =>
            {
                var underlyingCounter = m.CreateCounter<T>(mk, unit, description);
                var counter = new MdmMetricCounter<T>(mk, underlyingCounter);
                counter.SetEnabled(enabled);
                acquireCounter(counter);
                return counter;
            });

            Metrics.Add(metric.Key, metric);

            return this;
        }

        public override MdmMetaMetricsBuilder AddInMemoryExporter(ICollection<Metric> exportedItems)
        {
            Exporters.Add(new ExporterFactory(() =>
            {
                MeterProviderBuilder.AddInMemoryExporter(exportedItems);
            }));

            return this;
        }

        public override IMdmMetaMetrics Build()
        {
            MdmAppMetaMetrics appMetaMetrics = BuildAppMetaMetrics();
            MdmDetailMetaMetrics metaMetrics = BuildMetaMetrics();

            //MeterProviderBuilder.AddMeter($"{Settings.ServiceId}*");
            Meters.Each(x => MeterProviderBuilder.AddMeter(x.Key));

#if DEBUG
            MeterProviderBuilder.AddConsoleExporter((exporterOptions, metricReaderOptions) =>
            {
                exporterOptions.Targets = ConsoleExporterOutputTargets.Console;
            });
#endif
            if (!Settings.ExportSettings.Endpoint.IsNullOrWhiteSpace())
            {
                MeterProviderBuilder.AddOtlpExporter((exporterOptions, metricReaderOptions) =>
                {
                    exporterOptions.Endpoint = Settings.ExportSettings.Endpoint;
                    exporterOptions.Protocol = Settings.ExportSettings.Protocol switch
                    {
                        TrnMetricsProtocol.Grpc => OtlpExportProtocol.Grpc,
                        TrnMetricsProtocol.ProtocolBuffer => OtlpExportProtocol.HttpProtobuf,
                        _ => OtlpExportProtocol.Grpc
                    };

                    exporterOptions.TimeoutMilliseconds = Settings.ExportSettings.TimeoutMilliseconds;

                    metricReaderOptions.PeriodicExportingMetricReaderOptions.ExportIntervalMilliseconds = MdmMetricsSettings.MetaMetricsExportPeriodMilliseconds;
                    metricReaderOptions.TemporalityPreference = MetricReaderTemporalityPreference.Delta;
                });
            }

            Exporters.Each(x => x.Export());

            var meterProvider = MeterProviderBuilder.Build();

            var metricsProvider = new TrnMetricsOpenTelemetryProvider(Settings, meterProvider);

            Dictionary<string, ITrnMetric> metrics = new Dictionary<string, ITrnMetric>();
            Metrics.Each(x => metrics.Add(x.Key, x.Value.Metric()));

            var sampleMetrics = new MdmMetaMetrics(Settings, metricsProvider, Meters, metrics, appMetaMetrics, metaMetrics);

            return sampleMetrics;
        }

        protected MdmAppMetaMetrics BuildAppMetaMetrics()
        {
            var appMetaMetrics = new MdmAppMetaMetrics();

            var scopeKeyAppMetaMetrics = new MdmMetricScopeKey(MdmAppMetaMetrics.MetaMetricsScopeName, MdmAppMetaMetrics.MetaMetricsScopeVersion);

            MdmMetricKey keyAppMetaMetrics = new MdmMetricKey(scopeKeyAppMetaMetrics, MdmAppMetaMetrics.AppInfoMetricName, "1.0");
            CreateCounter<int>
            (
                keyAppMetaMetrics,
                Settings.ProcessingAndExportEnabled,
                counter => appMetaMetrics.AppInfo = counter
            );

            return appMetaMetrics;
        }

        protected MdmDetailMetaMetrics BuildMetaMetrics()
        {
            var metaMetrics = new MdmDetailMetaMetrics();

            var scopeKeyMetaMetrics = new MdmMetricScopeKey(MdmDetailMetaMetrics.MetaMetricsScopeName, MdmDetailMetaMetrics.MetaMetricsScopeVersion);

            // MDM_LP

            MdmMetricKey keyMetaEnelMeterLoadProfileAcquiredMessages = new MdmMetricKey(scopeKeyMetaMetrics, MdmDetailMetaMetrics.MetaEnelMeterLoadProfileAcquiredMessagesMetricName, "1.0");
            CreateCounter<int>
            (
                keyMetaEnelMeterLoadProfileAcquiredMessages,
                Settings.ProcessingAndExportEnabled,
                counter => metaMetrics.MetaEnelMeterLoadProfileAcquiredMessages = counter
            );

            MdmMetricKey keyMetaEnelMeterLoadProfileInsertedItems = new MdmMetricKey(scopeKeyMetaMetrics, MdmDetailMetaMetrics.MetaEnelMeterLoadProfileInsertedItemsMetricName, "1.0");
            CreateCounter<int>
            (
                keyMetaEnelMeterLoadProfileInsertedItems,
                Settings.ProcessingAndExportEnabled,
                counter => metaMetrics.MetaEnelMeterLoadProfileInsertedItems = counter
            );

            MdmMetricKey keyMetaMcdmLoadProfileProcessedItems = new MdmMetricKey(scopeKeyMetaMetrics, MdmDetailMetaMetrics.MetaMcdmLoadProfileProcessedItemsMetricName, "1.0");
            CreateCounter<int>
            (
                keyMetaMcdmLoadProfileProcessedItems,
                Settings.ProcessingAndExportEnabled,
                counter => metaMetrics.MetaMcdmLoadProfileProcessedItems = counter
            );

            MdmMetricKey keyMetaGMELoadProfileAcquiredMessages = new MdmMetricKey(scopeKeyMetaMetrics, MdmDetailMetaMetrics.MetaGMELoadProfileAcquiredMessagesMetricName, "1.0");
            CreateCounter<int>
            (
                keyMetaGMELoadProfileAcquiredMessages,
                Settings.ProcessingAndExportEnabled,
                counter => metaMetrics.MetaGMELoadProfileAcquiredMessages = counter
            );

            MdmMetricKey keyMetaGMELoadProfileInsertedItems = new MdmMetricKey(scopeKeyMetaMetrics, MdmDetailMetaMetrics.MetaGMELoadProfileInsertedItemsMetricName, "1.0");
            CreateCounter<int>
            (
                keyMetaGMELoadProfileInsertedItems,
                Settings.ProcessingAndExportEnabled,
                counter => metaMetrics.MetaGMELoadProfileInsertedItems = counter
            );

            // MDM_REA
            MdmMetricKey keyMetaEnelMeterReadingAcquiredMessages = new MdmMetricKey(scopeKeyMetaMetrics, MdmDetailMetaMetrics.MetaEnelMeterReadingAcquiredMessagesMetricName, "1.0");
            CreateCounter<int>
            (
                keyMetaEnelMeterReadingAcquiredMessages,
                Settings.ProcessingAndExportEnabled,
                counter => metaMetrics.MetaEnelMeterReadingAcquiredMessages = counter
            );

            MdmMetricKey keyMetaEnelMeterReadingInsertedItems = new MdmMetricKey(scopeKeyMetaMetrics, MdmDetailMetaMetrics.MetaEnelMeterReadingInsertedItemsMetricName, "1.0");
            CreateCounter<int>
            (
                keyMetaEnelMeterReadingInsertedItems,
                Settings.ProcessingAndExportEnabled,
                counter => metaMetrics.MetaEnelMeterReadingInsertedItems = counter
            );

            MdmMetricKey keyMetaMcdmReadingProcessedItems = new MdmMetricKey(scopeKeyMetaMetrics, MdmDetailMetaMetrics.MetaMcdmReadingProcessedItemsMetricName, "1.0");
            CreateCounter<int>
            (
                keyMetaMcdmReadingProcessedItems,
                Settings.ProcessingAndExportEnabled,
                counter => metaMetrics.MetaMcdmReadingProcessedItems = counter
            );

            MdmMetricKey keyMetaGMEReadingAcquiredMessages = new MdmMetricKey(scopeKeyMetaMetrics, MdmDetailMetaMetrics.MetaGMEReadingAcquiredMessagesMetricName, "1.0");
            CreateCounter<int>
            (
                keyMetaGMEReadingAcquiredMessages,
                Settings.ProcessingAndExportEnabled,
                counter => metaMetrics.MetaGMEReadingAcquiredMessages = counter
            );

            MdmMetricKey keyMetaGMEReadingInsertedItems = new MdmMetricKey(scopeKeyMetaMetrics, MdmDetailMetaMetrics.MetaGMEReadingInsertedItemsMetricName, "1.0");
            CreateCounter<int>
            (
                keyMetaGMEReadingInsertedItems,
                Settings.ProcessingAndExportEnabled,
                counter => metaMetrics.MetaGMEReadingInsertedItems = counter
            );

            // MDM_WO
            MdmMetricKey keyMetaEnelMeterCmoSentRequestMessages = new MdmMetricKey(scopeKeyMetaMetrics, MdmDetailMetaMetrics.MetaEnelMeterCmoSentRequestMessagesMetricName, "1.0");
            CreateCounter<int>
            (
                keyMetaEnelMeterCmoSentRequestMessages,
                Settings.ProcessingAndExportEnabled,
                counter => metaMetrics.MetaEnelMeterCmoSentRequestMessages = counter
            );

            MdmMetricKey keyMetaEnelMeterCmoAcquiredResponseMessages = new MdmMetricKey(scopeKeyMetaMetrics, MdmDetailMetaMetrics.MetaEnelMeterCmoAcquiredResponseMessagesMetricName, "1.0");
            CreateCounter<int>
            (
                keyMetaEnelMeterCmoAcquiredResponseMessages,
                Settings.ProcessingAndExportEnabled,
                counter => metaMetrics.MetaEnelMeterCmoAcquiredResponseMessages = counter
            );

            MdmMetricKey keyMetaEnelMeterCmoAcquiredPublishMessages = new MdmMetricKey(scopeKeyMetaMetrics, MdmDetailMetaMetrics.MetaEnelMeterCmoAcquiredPublishMessagesMetricName, "1.0");
            CreateCounter<int>
            (
                keyMetaEnelMeterCmoAcquiredPublishMessages,
                Settings.ProcessingAndExportEnabled,
                counter => metaMetrics.MetaEnelMeterCmoAcquiredPublishMessages = counter
            );

            MdmMetricKey keyMetaMdmwCmoSentItems = new MdmMetricKey(scopeKeyMetaMetrics, MdmDetailMetaMetrics.MetaMdmwCmoSentItemsMetricName, "1.0");
            CreateCounter<int>
            (
                keyMetaMdmwCmoSentItems,
                Settings.ProcessingAndExportEnabled,
                counter => metaMetrics.MetaMdmwCmoSentItems = counter
            );

            return metaMetrics;
        }
    }
}
