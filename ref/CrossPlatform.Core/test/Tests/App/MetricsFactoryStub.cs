using OpenTelemetry.Metrics;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.CrossPlatform.Core.Tests;

public interface IMetricsFactoryStub : ITrnMetricsFactory
{
    new IMetricsStub Build();
}

public class MetricsFactoryStub : IMetricsFactoryStub
{
    private static readonly Lazy<IMetricsFactoryStub> _instance = new Lazy<IMetricsFactoryStub>(() => new MetricsFactoryStub());
    public static IMetricsFactoryStub Instance => _instance.Value;

    public const string ServiceName = "Terranova_CrossPlatform_Core_Metrics";
    public const string ServiceVersion = "1.0";

    protected readonly object _lock = new object();

    protected IMetricsStub _metrics;

    private MetricsFactoryStub()
    {
        InMemoryExportedItems = new List<Metric>();
    }

    public virtual IMetricsStub Build()
    {
        if (_metrics is null)
        {
            lock (_lock)
            {
                if (_metrics is null)
                {
                    try
                    {
                        var settings = GetSettings();

                        MetricsOptionsBuilderStub settingsBuilder = new MetricsOptionsBuilderStub(settings);

                        var builtSettings = settingsBuilder.Build();

                        MetricsBuilderStub metricsBuilder = new MetricsBuilderStub(builtSettings);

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
        }

        return _metrics;
    }

    ITrnMetrics ITrnMetricsFactory.Build()
    {
        return Build();
    }

    public virtual void ForceReload()
    {
        lock (_lock)
        {
            _metrics?.Dispose();
            _metrics = null;

            InMemoryExportedItems.Clear();
        }
    }

    protected virtual MetricsOptionsStub GetSettings()
    {
        MetricsOptionsStub settings = new MetricsOptionsStub
        {
            HostId = "ALL",
            ServiceName = ServiceName,
            ServiceVersion = ServiceVersion,
            ProcessingAndExportEnabled = false,
            EnelMeterInsertedLoadProfilesMetricEnabled = false,
            EnelMeterLoadProfileAcquiredMessagesMetricEnabled = false,
            McdmProcessedLoadProfilesMetricEnabled = false,
            StartValidityDate = DateTime.MinValue,
        };

        settings.ExportSettings.Endpoint = null;
        settings.ExportSettings.Protocol = TrnMetricsProtocol.Grpc;
        settings.ExportSettings.PeriodMilliseconds = TrnMetricsExtensions.DefaultExportIntervalMilliseconds;
        settings.ExportSettings.TimeoutMilliseconds = TrnMetricsExtensions.DefaultExportTimeoutMilliseconds;

        return settings;
    }

    public List<Metric> InMemoryExportedItems { get; }
}