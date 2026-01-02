using OpenTelemetry.Metrics;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics;
using Terranova.EIP.Plugin.MDM.App;

namespace Terranova.EIP.Plugin.MDM.Tests
{
    public class MdmMetricsFactoryStub : MdmMetricsFactory
    {
        private static readonly Lazy<IMdmMetricsFactory> _instance = new Lazy<IMdmMetricsFactory>(() => new MdmMetricsFactoryStub());
        public static new IMdmMetricsFactory Instance => _instance.Value;

        public const string ServiceName = "MDM_Metrics_Test";
        public const string ServiceVersion = "1.0";

        private MdmMetricsFactoryStub()
        {
            InMemoryExportedItems = new List<Metric>();
            Settings = GetSettings();
        }

        public override void ForceReload()
        {
            base.ForceReload();

            InMemoryExportedItems.Clear();
        }

        protected override MdmMetricsSettings GetSettings()
        {
            var settings = new MdmMetricsSettings
            {
                HostId = MdmConstants.AllHostsId,
                ServiceName = ServiceName,
                ServiceVersion = ServiceVersion,
                ProcessingAndExportEnabled = false,

                EnelMeterLoadProfileInsertedItemsMetricEnabled = false,
                EnelMeterLoadProfileAcquiredMessagesMetricEnabled = false,
                McdmLoadProfileProcessedItemsMetricEnabled = false,

                EnelMeterReadingAcquiredMessagesMetricEnabled = false,
                EnelMeterReadingInsertedItemsMetricEnabled = false,
                McdmReadingProcessedItemsMetricEnabled = false,

                EnelMeterCmoSentRequestMessagesMetricEnabled = false,
                EnelMeterCmoAcquiredResponseMessagesMetricEnabled = false,
                EnelMeterCmoAcquiredPublishMessagesMetricEnabled = false,
                MdmwCmoSentItemsMetricEnabled = false
            };

            settings.ExportSettings.Endpoint = new Uri("http://192.168.68.82:4317");
            settings.ExportSettings.Protocol = TrnMetricsProtocol.Grpc;
            settings.ExportSettings.PeriodMilliseconds = TrnMetricsExtensions.DefaultExportIntervalMilliseconds;
            settings.ExportSettings.TimeoutMilliseconds = TrnMetricsExtensions.DefaultExportTimeoutMilliseconds;

            return settings;
        }

        public override IMdmMetrics Build()
        {
            lock (_lock)
            {
                if (_metrics == null)
                {
                    try
                    {
                        MdmMetricsSettingsBuilder settingsBuilder = new MdmMetricsSettingsBuilder(Settings);

                        var builtSettings = settingsBuilder.Build();

                        MdmMetricsBuilder metricsBuilder = new MdmMetricsBuilder(builtSettings);

                        metricsBuilder.AddInMemoryExporter(InMemoryExportedItems);

                        _metrics = metricsBuilder.Build();
                    }
                    catch (Exception ex)
                    {
                        _ = ex;
                        _metrics = null;
                        InMemoryExportedItems.Clear();
                    }
                }
            }

            return _metrics;
        }

        public List<Metric> InMemoryExportedItems { get; }

        public MdmMetricsSettings Settings { get; private set; }
    }
}