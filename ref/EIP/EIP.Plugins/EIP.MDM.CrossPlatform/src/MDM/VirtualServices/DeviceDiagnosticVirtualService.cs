using System;
using System.Threading;
using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunicationPeriod;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.Abstractions.VirtualService;
using Terranova.EIP.Plugin.MDM.App;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    [VirtualService(VirtualServicesKeys.DeviceDiagnosticVirtualServiceConfiguration.ServiceName, typeof(GlobalResources.VirtualServices))]
    public class DeviceDiagnosticVirtualService : MdmVirtualService<IMdmUnitOfWork, DeviceDiagnosticVirtualServiceConfiguration>
    {

        public DeviceDiagnosticVirtualService(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
             : base(VirtualServiceLogTags.DeviceDiagnostic, provider, logger)
        {
        }

        protected override IMdmUnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return new MdmV1UnitOfWork(context);
        }

        protected virtual IMdmContext BuildContext()
        {
            var context = MdmApplication.Current.ContextFactory.Create(Terranova.EIP.Model.Common.EIPEnvironment.IDNs[0]);
            return context;
        }
        public virtual ICompanyV1UnitOfWork GetCompanyV1UnitOfWork()
        {
            return DependencyResolverV1.GetCompanyV1UnitOfWork(BuildContext());
        }

        public virtual IAlarmSettingsV1UnitOfWork GetAlarmSettingsV1UnitOfWork()
        {
            return DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(BuildContext());
        }

        public virtual IDeviceEventV1UnitOfWork BuildDeviceEventV1UnitOfWork()
        {
            return DependencyResolverV1.GetDeviceEventV1UnitOfWork(BuildContext());
        }

        public virtual IDeviceDataV1UnitOfWork BuildDeviceDataV1UnitOfWork()
        {
            return DependencyResolverV1.GetDeviceDataV1UnitOfWork(BuildContext());
        }

        public virtual IDeviceCommunicationPeriodInfoV1UnitOfWork BuildDeviceCommunicationPeriodInfoV1UnitOfWork()
        {
            return DependencyResolverV1.GetDeviceCommunicationPeriodInfoV1UnitOfWork(BuildContext());
        }

        public virtual IDeviceCommunicationSessionStatisticsV1UnitOfWork BuildDeviceCommunicationSessionStatisticsV1UnitOfWork()
        {
            return DependencyResolverV1.GetDeviceCommunicationSessionStatisticsV1UnitOfWork(BuildContext());
        }
        public virtual IWarehouseDeviceV1UnitOfWork BuildWarehouseDeviceV1UnitOfWork()
        {
            return DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(BuildContext());
        }
        protected override void OnStart()
        {
            Logger.WriteDebug($"Starting {nameof(DeviceDiagnosticVirtualService)}", Tag);
            try
            {
                var configuration = this.GetVirtualServiceConfiguration();

                if (configuration == null) //only for Sonarqube
                    return;

                // Device Events
                StartTaskForDeviceEventsImport(configuration);
                StartTaskForDeviceEventsProcessing(configuration);
                StartTaskForDeviceEventsCleanup(configuration);
                StartTaskForRejectedEventsVerification(configuration);

                // Device Data
                StartTaskForWorkflowDeviceDataImportForProcessing(configuration);
                if (configuration.DeviceDataSequentialProcessing?.Enabled ?? false)
                {
                    StartTaskForWorkflowDeviceDataSequentialProcessing(configuration);
                }
                else
                {
                    StartTaskForWorkflowDeviceDataImportForReporting(configuration);
                    StartTaskForWorkflowDeviceDataPrepareExport(configuration);
                    StartTaskForWorkflowDeviceDataAlarms(configuration);
                }
                StartTaskForWorkflowDeviceProcessedDataCleanup(configuration);

                StartTaskForDailyDeviceCommunicationTriggerProcessing(configuration);

                // Device Communications
                StartTaskForDeviceCommunicationsImportForProcessing(configuration);
                if (configuration.DeviceCommunicationSequentialProcessing?.Enabled ?? false)
                {
                    StartTaskForWorkflowDeviceCommunicationsSequentialProcessing(configuration);
                }
                else
                {
                    StartTaskForDeviceCommunicationsImportForReporting(configuration);
                    StartTaskForDeviceCommunicationsAlarms(configuration);
                    StartTaskForDeviceCommunicationsDailyStatistics(configuration);
                }
                StartTaskForDeviceCommunicationsCleanup(configuration);

                StartTaskForExpectedDailyDeviceCommunicationsProcessing(configuration);
                StartTaskForPendingCommunicationTestsProcessing(configuration);

                Logger.WriteDebug($"Started {nameof(DeviceDiagnosticVirtualService)}", Tag);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
            }
        }

        private void StartTaskForDeviceEventsImport(DeviceDiagnosticVirtualServiceConfiguration configuration)
        {
            CreateTask(DeviceDiagnosticVirtualServiceConfiguration.ServiceName, DeviceDiagnosticVirtualServiceConfiguration.DeviceEventsImportTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IDeviceEventV1UnitOfWork internaluow = BuildDeviceEventV1UnitOfWork())
                    {
                        await internaluow.DeviceEventsImportAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.DeviceEventsImport);
        }

        private void StartTaskForDeviceEventsProcessing(DeviceDiagnosticVirtualServiceConfiguration configuration)
        {
            CreateTask(DeviceDiagnosticVirtualServiceConfiguration.ServiceName, DeviceDiagnosticVirtualServiceConfiguration.DeviceEventsProcessingTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IDeviceEventV1UnitOfWork internaluow = BuildDeviceEventV1UnitOfWork())
                    {
                        await internaluow.DeviceEventsProcessingAsync(maxItemsPerIteration, maxIterations,  CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.DeviceEventsProcessing);
        }

        private void StartTaskForDeviceEventsCleanup(DeviceDiagnosticVirtualServiceConfiguration configuration)
        {
            CreateTask(DeviceDiagnosticVirtualServiceConfiguration.ServiceName, DeviceDiagnosticVirtualServiceConfiguration.DeviceEventsCleanupTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    var thresholdDays = configuration.DeviceEventsCleanupDays ?? DeviceDiagnosticVirtualServiceConfiguration.DefaultDeviceEventsCleanupDays;
                    using (IDeviceEventV1UnitOfWork internaluow = BuildDeviceEventV1UnitOfWork())
                    {
                        await internaluow.DeviceEventV1Service.DeviceEventsCleanupAsync(maxItemsPerIteration, maxIterations, thresholdDays, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.DeviceEventsCleanup);
        }

        private void StartTaskForRejectedEventsVerification(DeviceDiagnosticVirtualServiceConfiguration configuration)
        {
            CreateTask(DeviceDiagnosticVirtualServiceConfiguration.ServiceName, DeviceDiagnosticVirtualServiceConfiguration.DeviceEventsRejectedVerificationTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IDeviceEventV1UnitOfWork internaluow = BuildDeviceEventV1UnitOfWork())
                    {
                        await internaluow.DeviceEventV1Service.VerifyRejectedForImportAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.DeviceEventsRejectedVerification);
        }

        private void StartTaskForWorkflowDeviceDataImportForProcessing(DeviceDiagnosticVirtualServiceConfiguration configuration)
        {
            CreateTask(DeviceDiagnosticVirtualServiceConfiguration.ServiceName, DeviceDiagnosticVirtualServiceConfiguration.DeviceDataImportForProcessingTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IDeviceDataV1UnitOfWork internaluow = BuildDeviceDataV1UnitOfWork())
                    {
                        await internaluow.DeviceDataV1Service.ImportNewItemsAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.DeviceDataImportForProcessing);
        }

        private void StartTaskForWorkflowDeviceDataSequentialProcessing(DeviceDiagnosticVirtualServiceConfiguration configuration)
        {
            CreateTask(DeviceDiagnosticVirtualServiceConfiguration.ServiceName, DeviceDiagnosticVirtualServiceConfiguration.DeviceDataSequentialProcessingTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IDeviceDataV1UnitOfWork internaluow = BuildDeviceDataV1UnitOfWork())
                    {
                        await internaluow.DeviceDataV1Service.ImportForReportingAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);

                        await internaluow.DeviceDataV1Service.PrepareExportAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);

                        await internaluow.ProcessForAlarmGenerationAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.DeviceDataSequentialProcessing);
        }

        private void StartTaskForWorkflowDeviceDataImportForReporting(DeviceDiagnosticVirtualServiceConfiguration configuration)
        {
            CreateTask(DeviceDiagnosticVirtualServiceConfiguration.ServiceName, DeviceDiagnosticVirtualServiceConfiguration.DeviceDataImportForReportingTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IDeviceDataV1UnitOfWork internaluow = BuildDeviceDataV1UnitOfWork())
                    {
                        await internaluow.DeviceDataV1Service.ImportForReportingAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.DeviceDataImportForReporting);
        }

        private void StartTaskForWorkflowDeviceDataPrepareExport(DeviceDiagnosticVirtualServiceConfiguration configuration)
        {
            CreateTask(DeviceDiagnosticVirtualServiceConfiguration.ServiceName, DeviceDiagnosticVirtualServiceConfiguration.DeviceDataPrepareExportTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IDeviceDataV1UnitOfWork internaluow = BuildDeviceDataV1UnitOfWork())
                    {
                        await internaluow.DeviceDataV1Service.PrepareExportAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.DeviceDataPrepareExport);
        }

        private void StartTaskForWorkflowDeviceDataAlarms(DeviceDiagnosticVirtualServiceConfiguration configuration)
        {
            CreateTask(DeviceDiagnosticVirtualServiceConfiguration.ServiceName, DeviceDiagnosticVirtualServiceConfiguration.DeviceDataAlarmsTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IDeviceDataV1UnitOfWork internaluow = BuildDeviceDataV1UnitOfWork())
                    {
                        await internaluow.ProcessForAlarmGenerationAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.DeviceDataAlarms);
        }

        private void StartTaskForWorkflowDeviceProcessedDataCleanup(DeviceDiagnosticVirtualServiceConfiguration configuration)
        {
            CreateTask(DeviceDiagnosticVirtualServiceConfiguration.ServiceName, DeviceDiagnosticVirtualServiceConfiguration.DeviceProcessedDataCleanupTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    var processedDataCleanupDays = configuration.DeviceProcessedDataCleanupDays ?? DeviceDiagnosticVirtualServiceConfiguration.DefaultDeviceProcessedDataCleanupDays;
                    var processedDataCleanupExportDays = configuration.DeviceProcessedDataCleanupExportDays ?? DeviceDiagnosticVirtualServiceConfiguration.DefaultDeviceProcessedDataCleanupExportDays;
                    using (IDeviceDataV1UnitOfWork internaluow = BuildDeviceDataV1UnitOfWork())
                    {
                        await internaluow.DeviceDataV1Service.CleanProcessedDataAsync(maxItemsPerIteration, maxIterations, processedDataCleanupDays, processedDataCleanupExportDays, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.DeviceProcessedDataCleanup);
        }

        private void StartTaskForDailyDeviceCommunicationTriggerProcessing(DeviceDiagnosticVirtualServiceConfiguration configuration)
        {
            CreateTask(DeviceDiagnosticVirtualServiceConfiguration.ServiceName, DeviceDiagnosticVirtualServiceConfiguration.ElaborateTriggerDailyDeviceCommunicationTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IDeviceCommunicationPeriodInfoV1UnitOfWork internaluow = BuildDeviceCommunicationPeriodInfoV1UnitOfWork())
                    {
                        await internaluow.DeviceCommunicationPeriodInfoV1Service.ElaborateTriggerDailyDeviceCommunicationAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.ElaborateTriggerDailyDeviceCommunication);
        }

        private void StartTaskForDeviceCommunicationsImportForProcessing(DeviceDiagnosticVirtualServiceConfiguration configuration)
        {
            CreateTask(DeviceDiagnosticVirtualServiceConfiguration.ServiceName, DeviceDiagnosticVirtualServiceConfiguration.DeviceCommunicationImportForProcessingTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IDeviceCommunicationSessionStatisticsV1UnitOfWork internaluow = BuildDeviceCommunicationSessionStatisticsV1UnitOfWork())
                    {
                        await internaluow.DeviceCommunicationSessionStatisticsV1Service.ImportNewItemsAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.DeviceCommunicationImportForProcessing);
        }

        private void StartTaskForWorkflowDeviceCommunicationsSequentialProcessing(DeviceDiagnosticVirtualServiceConfiguration configuration)
        {
            CreateTask(DeviceDiagnosticVirtualServiceConfiguration.ServiceName, DeviceDiagnosticVirtualServiceConfiguration.DeviceCommunicationSequentialProcessingTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IDeviceCommunicationSessionStatisticsV1UnitOfWork internaluow = BuildDeviceCommunicationSessionStatisticsV1UnitOfWork())
                    {
                        await internaluow.DeviceCommunicationSessionStatisticsV1Service.ImportItemsForReportingAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);

                        await internaluow.ProcessAlarmsAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);

                        var threshold = configuration.DailyDeviceCommunicationStatisticsThreshold ?? DeviceDiagnosticVirtualServiceConfiguration.DefaultDailyDeviceCommunicationStatisticsThreshold;
                        await internaluow.DeviceCommunicationSessionStatisticsV1Service.ImportDailyDeviceCommunicationStatisticItemsAsync(maxItemsPerIteration, maxIterations, threshold, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.DeviceCommunicationSequentialProcessing);
        }

        private void StartTaskForDeviceCommunicationsImportForReporting(DeviceDiagnosticVirtualServiceConfiguration configuration)
        {
            CreateTask(DeviceDiagnosticVirtualServiceConfiguration.ServiceName, DeviceDiagnosticVirtualServiceConfiguration.DeviceCommunicationImportForReportingTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IDeviceCommunicationSessionStatisticsV1UnitOfWork internaluow = BuildDeviceCommunicationSessionStatisticsV1UnitOfWork())
                    {
                        await internaluow.DeviceCommunicationSessionStatisticsV1Service.ImportItemsForReportingAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.DeviceCommunicationsImportForReporting);
        }

        private void StartTaskForDeviceCommunicationsAlarms(DeviceDiagnosticVirtualServiceConfiguration configuration)
        {
            CreateTask(DeviceDiagnosticVirtualServiceConfiguration.ServiceName, DeviceDiagnosticVirtualServiceConfiguration.DeviceCommunicationsAlarmsTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IDeviceCommunicationSessionStatisticsV1UnitOfWork internaluow = BuildDeviceCommunicationSessionStatisticsV1UnitOfWork())
                    {
                        await internaluow.ProcessAlarmsAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.DeviceCommunicationsAlarms);
        }

        private void StartTaskForDeviceCommunicationsDailyStatistics(DeviceDiagnosticVirtualServiceConfiguration configuration)
        {
            CreateTask(DeviceDiagnosticVirtualServiceConfiguration.ServiceName, DeviceDiagnosticVirtualServiceConfiguration.DailyDeviceCommunicationsStatisticsTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    var threshold = configuration.DailyDeviceCommunicationStatisticsThreshold ?? DeviceDiagnosticVirtualServiceConfiguration.DefaultDailyDeviceCommunicationStatisticsThreshold;
                    using (IDeviceCommunicationSessionStatisticsV1UnitOfWork internaluow = BuildDeviceCommunicationSessionStatisticsV1UnitOfWork())
                    {
                        await internaluow.DeviceCommunicationSessionStatisticsV1Service.ImportDailyDeviceCommunicationStatisticItemsAsync(maxItemsPerIteration, maxIterations, threshold, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.DailyDeviceCommunicationsStatistics);
        }

        private void StartTaskForDeviceCommunicationsCleanup(DeviceDiagnosticVirtualServiceConfiguration configuration)
        {
            CreateTask(DeviceDiagnosticVirtualServiceConfiguration.ServiceName, DeviceDiagnosticVirtualServiceConfiguration.DeviceCommunicationsCleanupTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    var thresholdDays = configuration.DeviceCommunicationsCleanupThresholdDays ?? DeviceDiagnosticVirtualServiceConfiguration.DefaultDeviceCommunicationsCleanupThresholdDays;
                    using (IDeviceCommunicationSessionStatisticsV1UnitOfWork internaluow = BuildDeviceCommunicationSessionStatisticsV1UnitOfWork())
                    {
                        await internaluow.DeviceCommunicationSessionStatisticsV1Service.CleanupDeviceCommunicationHistoryAsync(maxItemsPerIteration, maxIterations, thresholdDays, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.DeviceCommunicationsCleanup);
        }

        private void StartTaskForExpectedDailyDeviceCommunicationsProcessing(DeviceDiagnosticVirtualServiceConfiguration configuration)
        {
            CreateTask(DeviceDiagnosticVirtualServiceConfiguration.ServiceName, DeviceDiagnosticVirtualServiceConfiguration.ExpectedDailyDeviceCommunicationsTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IDeviceCommunicationSessionStatisticsV1UnitOfWork internaluow = BuildDeviceCommunicationSessionStatisticsV1UnitOfWork())
                    {
                        var dayToGenerate = configuration.ExpectedDailyDeviceCommunicationsDayToGenerate ?? DeviceDiagnosticVirtualServiceConfiguration.DefaultExpectedDailyDeviceCommunicationsDayToGenerate;
                        await internaluow.DeviceCommunicationSessionStatisticsV1Service.CalculatesExpectedDailyDeviceCommunicationsAsync(maxItemsPerIteration, maxIterations, dayToGenerate, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.ExpectedDailyDeviceCommunications);
        }

        private void StartTaskForPendingCommunicationTestsProcessing(DeviceDiagnosticVirtualServiceConfiguration configuration)
        {
            CreateTask(DeviceDiagnosticVirtualServiceConfiguration.ServiceName, DeviceDiagnosticVirtualServiceConfiguration.PendingCommunicationTestsTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IDeviceCommunicationSessionStatisticsV1UnitOfWork internaluow = BuildDeviceCommunicationSessionStatisticsV1UnitOfWork())
                    {
                        var pendingDaysThreshold = configuration.PendingCommunicationTestsDaysThreshold ?? DeviceDiagnosticVirtualServiceConfiguration.DefaultPendingCommunicationTestsDaysThreshold;
                        await internaluow.DeviceCommunicationSessionStatisticsV1Service.MarkAsFailedPendingCommunicationTestsAsync(maxItemsPerIteration, maxIterations, pendingDaysThreshold, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.PendingCommunicationTests);
        }
    }
}
