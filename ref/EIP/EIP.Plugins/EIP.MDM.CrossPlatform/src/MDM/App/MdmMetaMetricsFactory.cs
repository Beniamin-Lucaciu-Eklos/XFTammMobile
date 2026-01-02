using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics;

namespace Terranova.EIP.Plugin.MDM.App
{
    public class MdmMetaMetricsFactory : IMdmMetaMetricsFactory
    {
        private static readonly Lazy<IMdmMetaMetricsFactory> _instance = new Lazy<IMdmMetaMetricsFactory>(() => new MdmMetaMetricsFactory());
        public static IMdmMetaMetricsFactory Instance => _instance.Value;

        protected readonly object _lock = new object();

        protected IMdmMetaMetrics _metrics;

        protected MdmMetaMetricsFactory()
        {
        }

        public virtual IMdmMetaMetrics Build()
        {
            if (_metrics == null)
            {
                lock (_lock)
                {
                    if (_metrics == null)
                    {
                        try
                        {
                            var settings = GetSettings();

                            MdmMetricsSettingsBuilder settingsBuilder = new MdmMetricsSettingsBuilder(settings);

                            var builtSettings = settingsBuilder.Build();

                            MdmMetaMetricsBuilder metricsBuilder = new MdmMetaMetricsBuilder(builtSettings);
                            _metrics = metricsBuilder.Build();
                        }
                        catch (Exception ex)
                        {
                            _ = ex;
                            _metrics = null;
                        }
                    }
                }
            }

            return _metrics;
        }

        ITrnMetrics ITrnMetaMetricsFactory.Build()
        {
            return Build();
        }

        public virtual void ForceReload()
        {
            lock (_lock)
            {
                _metrics?.ForceFlush(30000);
                _metrics?.Dispose();
                _metrics = null;
            }
        }

        protected virtual MdmMetricsSettings GetSettings()
        {
            string eipIdn = Model.Common.EIPEnvironment.IDNs.First();

            using var uow = DependencyResolverV1.GetMdmV1UnitOfWork(MdmApplication.Current.ContextFactory.Create(eipIdn));

            MdmMetricsSettings settings = uow.Framework.LoadMetricsSettings();

            try
            {
                if (settings != null)
                    settings.ServiceName = MdmConstants.MetaMetricsMdmServiceName;

                TrnMetricsGuard.ThrowIfInvalid(settings, nameof(MdmMetricsSettings));
            }
            catch
            {
                settings = new MdmMetricsSettings
                {
                    HostId = MdmConstants.AllHostsId,
                    ServiceName = MdmConstants.MetaMetricsMdmServiceName,
                    ServiceVersion = MdmConstants.MetricsMdmServiceVersion1,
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
                    MdmwCmoSentItemsMetricEnabled = false,

                    StartValidityDate = DateTime.MinValue,
                };

                settings.ExportSettings.Endpoint = null;
                settings.ExportSettings.Protocol = TrnMetricsProtocol.Grpc;
                settings.ExportSettings.PeriodMilliseconds = TrnMetricsExtensions.DefaultExportIntervalMilliseconds;
                settings.ExportSettings.TimeoutMilliseconds = TrnMetricsExtensions.DefaultExportTimeoutMilliseconds;
            }

            return settings;
        }
    }
}