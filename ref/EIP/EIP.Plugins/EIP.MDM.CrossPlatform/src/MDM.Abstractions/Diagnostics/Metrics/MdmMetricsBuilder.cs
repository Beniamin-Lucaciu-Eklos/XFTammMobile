using OpenTelemetry.Exporter;
using OpenTelemetry.Metrics;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Metrics;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Diagnostics.OpenTelemetry.Metrics;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public class MdmMetricsBuilder : TrnMetricsOpenTelemetryBuilder<IMdmMetrics, MdmMetricsSettings, MdmMetricsBuilder>
    {
        public MdmMetricsBuilder(MdmMetricsSettings settings)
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
        public MdmMetricsBuilder CreateCounter<T>(MdmMetricKey metricKey,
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

        public override MdmMetricsBuilder AddInMemoryExporter(ICollection<Metric> exportedItems)
        {
            Exporters.Add(new ExporterFactory(() =>
            {
                MeterProviderBuilder.AddInMemoryExporter(exportedItems);
            }));

            return this;
        }

        public override IMdmMetrics Build()
        {
            MdmLoadProfilesMetrics loadProfiles = BuildLoadProfiles();
            MdmReadingsMetrics readings = BuildReadings();
            MdmWorkOrdersMetrics workOrders = BuildWorkOrders();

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

                    metricReaderOptions.PeriodicExportingMetricReaderOptions.ExportIntervalMilliseconds = Settings.ExportSettings.PeriodMilliseconds;
                    metricReaderOptions.TemporalityPreference = MetricReaderTemporalityPreference.Delta;
                });
            }

            Exporters.Each(x => x.Export());

            var meterProvider = MeterProviderBuilder.Build();

            var metricsProvider = new TrnMetricsOpenTelemetryProvider(Settings, meterProvider);

            Dictionary<string, ITrnMetric> metrics = new Dictionary<string, ITrnMetric>();
            Metrics.Each(x => metrics.Add(x.Key, x.Value.Metric()));

            var sampleMetrics = new MdmMetrics(Settings, metricsProvider, Meters, metrics, loadProfiles, readings, workOrders);

            return sampleMetrics;
        }

        protected MdmLoadProfilesMetrics BuildLoadProfiles()
        {
            var loadProfiles = new MdmLoadProfilesMetrics();

            var scopeKeyLoadProfiles = new MdmMetricScopeKey(MdmLoadProfilesMetrics.LoadProfileScopeName, MdmLoadProfilesMetrics.LoadProfileScopeVersion);

            MdmMetricKey keyEnelAcquiredMessages = new MdmMetricKey(scopeKeyLoadProfiles, MdmLoadProfilesMetrics.EnelMeterLoadProfileAcquiredMessagesMetricName, "1.0");
            CreateCounter<int>
            (
                keyEnelAcquiredMessages,
                Settings.ProcessingAndExportEnabled && Settings.EnelMeterLoadProfileAcquiredMessagesMetricEnabled,
                counter => loadProfiles.EnelMeterAcquiredMessages = counter
            );

            MdmMetricKey keyEnelInsertedMessages = new MdmMetricKey(scopeKeyLoadProfiles, MdmLoadProfilesMetrics.EnelMeterLoadProfileInsertedItemsMetricName, "1.0");
            CreateCounter<int>
            (
                keyEnelInsertedMessages,
                Settings.ProcessingAndExportEnabled && Settings.EnelMeterLoadProfileInsertedItemsMetricEnabled,
                counter => loadProfiles.EnelMeterInsertedItems = counter
            );

            MdmMetricKey keyMcdmProcessedItems = new MdmMetricKey(scopeKeyLoadProfiles, MdmLoadProfilesMetrics.McdmLoadProfileProcessedItemsMetricName, "1.0");
            CreateCounter<int>
            (
                keyMcdmProcessedItems,
                Settings.ProcessingAndExportEnabled && Settings.McdmLoadProfileProcessedItemsMetricEnabled,
                counter => loadProfiles.McdmProcessedItems = counter
            );

            MdmMetricKey keyGMEAcquiredMessages = new MdmMetricKey(scopeKeyLoadProfiles, MdmLoadProfilesMetrics.GMELoadProfileAcquiredMessagesMetricName, "1.0");
            CreateCounter<int>
            (
                keyGMEAcquiredMessages,
                Settings.ProcessingAndExportEnabled && Settings.GMELoadProfileAcquiredMessagesMetricEnabled,
                counter => loadProfiles.GMEAcquiredMessages = counter
            );

            MdmMetricKey keyGMEInsertedMessages = new MdmMetricKey(scopeKeyLoadProfiles, MdmLoadProfilesMetrics.GMELoadProfileInsertedItemsMetricName, "1.0");
            CreateCounter<int>
            (
                keyGMEInsertedMessages,
                Settings.ProcessingAndExportEnabled && Settings.GMELoadProfileInsertedItemsMetricEnabled,
                counter => loadProfiles.GMEInsertedItems = counter
            );

            return loadProfiles;
        }

        protected MdmReadingsMetrics BuildReadings()
        {
            var readings = new MdmReadingsMetrics();

            var scopeKeyReadings = new MdmMetricScopeKey(MdmReadingsMetrics.ReadingsScopeName, MdmReadingsMetrics.ReadingsScopeVersion);

            MdmMetricKey keyAcquiredMessages = new MdmMetricKey(scopeKeyReadings, MdmReadingsMetrics.EnelMeterReadingAcquiredMessagesMetricName, "1.0");
            CreateCounter<int>
            (
                keyAcquiredMessages,
                Settings.ProcessingAndExportEnabled && Settings.EnelMeterReadingAcquiredMessagesMetricEnabled,
                counter => readings.EnelMeterAcquiredMessages = counter
            );

            MdmMetricKey keyInsertedItems = new MdmMetricKey(scopeKeyReadings, MdmReadingsMetrics.EnelMeterReadingInsertedItemsMetricName, "1.0");
            CreateCounter<int>
            (
                keyInsertedItems,
                Settings.ProcessingAndExportEnabled && Settings.EnelMeterReadingInsertedItemsMetricEnabled,
                counter => readings.EnelMeterInsertedItems = counter
            );

            MdmMetricKey keyProcessedItems = new MdmMetricKey(scopeKeyReadings, MdmReadingsMetrics.McdmReadingProcessedItemsMetricName, "1.0");
            CreateCounter<int>
            (
                keyProcessedItems,
                Settings.ProcessingAndExportEnabled && Settings.McdmReadingProcessedItemsMetricEnabled,
                counter => readings.McdmProcessedItems = counter
            );

            MdmMetricKey keyGMEAcquiredMessages = new MdmMetricKey(scopeKeyReadings, MdmReadingsMetrics.GMEReadingAcquiredMessagesMetricName, "1.0");
            CreateCounter<int>
            (
                keyGMEAcquiredMessages,
                Settings.ProcessingAndExportEnabled && Settings.GMEReadingAcquiredMessagesMetricEnabled,
                counter => readings.GMEAcquiredMessages = counter
            );

            MdmMetricKey keyGMEInsertedMessages = new MdmMetricKey(scopeKeyReadings, MdmReadingsMetrics.GMEReadingInsertedItemsMetricName, "1.0");
            CreateCounter<int>
            (
                keyGMEInsertedMessages,
                Settings.ProcessingAndExportEnabled && Settings.GMEReadingInsertedItemsMetricEnabled,
                counter => readings.GMEInsertedItems = counter
            );

            return readings;
        }

        protected MdmWorkOrdersMetrics BuildWorkOrders()
        {
            var workOrders = new MdmWorkOrdersMetrics();

            var scopeKeyWorkOrders = new MdmMetricScopeKey(MdmWorkOrdersMetrics.WorkOrdersScopeName, MdmWorkOrdersMetrics.WorkOrdersScopeVersion);

            MdmMetricKey keySentRequests = new MdmMetricKey(scopeKeyWorkOrders, MdmWorkOrdersMetrics.EnelMeterCmoSentRequestMessagesMetricName, "1.0");
            CreateCounter<int>
            (
                keySentRequests,
                Settings.ProcessingAndExportEnabled && Settings.EnelMeterCmoSentRequestMessagesMetricEnabled,
                counter => workOrders.EnelMeterCmoSentRequestMessages = counter
            );

            MdmMetricKey keyReceivedResponses = new MdmMetricKey(scopeKeyWorkOrders, MdmWorkOrdersMetrics.EnelMeterCmoAcquiredResponseMessagesMetricName, "1.0");
            CreateCounter<int>
            (
                keyReceivedResponses,
                Settings.ProcessingAndExportEnabled && Settings.EnelMeterCmoAcquiredResponseMessagesMetricEnabled,
                counter => workOrders.EnelMeterCmoAcquiredResponseMessages = counter
            );

            MdmMetricKey keyReceivedPublishes = new MdmMetricKey(scopeKeyWorkOrders, MdmWorkOrdersMetrics.EnelMeterCmoAcquiredPublishMessagesMetricName, "1.0");
            CreateCounter<int>
            (
                keyReceivedPublishes,
                Settings.ProcessingAndExportEnabled && Settings.EnelMeterCmoAcquiredPublishMessagesMetricEnabled,
                counter => workOrders.EnelMeterCmoAcquiredPublishMessages = counter
            );

            MdmMetricKey keySentItems = new MdmMetricKey(scopeKeyWorkOrders, MdmWorkOrdersMetrics.MdmwCmoSentItemsMetricName, "1.0");
            CreateCounter<int>
            (
                keySentItems,
                Settings.ProcessingAndExportEnabled && Settings.MdmwCmoSentItemsMetricEnabled,
                counter => workOrders.MdmwCmoSentItems = counter
            );

            return workOrders;
        }
    }
}
