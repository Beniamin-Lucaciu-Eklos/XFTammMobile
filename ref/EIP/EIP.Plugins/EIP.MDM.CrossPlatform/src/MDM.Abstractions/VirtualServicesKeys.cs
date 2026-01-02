namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    public static class VirtualServicesKeys
    {
        public static TaskVirtualServiceConfiguration SetDefault(this TaskVirtualServiceConfiguration input)
        {
            input.Enabled = MdmConstants.DefaultVirtualServiceEnabling;
            input.Delay = MdmConstants.DefaultVirtualServiceDelay;
            input.MaxIterations = MdmConstants.DefaultMaxIterations;
            input.MaxItemsPerIteration = MdmConstants.DefaultMaxItemsPerIteration;
            return input;

        }

        #region MCDM Integration

        public class McdmIntegrationVirtualServiceConfiguration : IVirtualServiceConfiguration
        {
            public const string ServiceName = "MCDOPEVS";
            public const string SendQuarterlyHourLoadProfilesTaskName = nameof(SendQuarterlyHourLoadProfiles);
            public const string SendSupplyPointChangeTaskName = nameof(SendSupplyPointChange);
            public const string SendToValidationAndReconstructionModuleTaskName = nameof(SendToValidationAndReconstructionModule);

            public IVirtualServiceConfiguration GetDefault()
            {
                var sendQuarterlyHourLoadProfiles = new TaskVirtualServiceConfiguration().SetDefault();
                sendQuarterlyHourLoadProfiles.Delay = 600;

                var sendSupplyPointChange = new TaskVirtualServiceConfiguration().SetDefault();
                sendSupplyPointChange.Delay = 86400;

                var sendToValidationAndReconstructionModule = new TaskVirtualServiceConfiguration().SetDefault();
                sendToValidationAndReconstructionModule.Delay = 600;

                return new McdmIntegrationVirtualServiceConfiguration()
                {
                    SendQuarterlyHourLoadProfiles = sendQuarterlyHourLoadProfiles,
                    SendSupplyPointChange = sendSupplyPointChange,
                    SendToValidationAndReconstructionModule = sendToValidationAndReconstructionModule
                };
            }
            public TaskVirtualServiceConfiguration SendQuarterlyHourLoadProfiles { get; set; }
            public TaskVirtualServiceConfiguration SendSupplyPointChange { get; set; }
            public TaskVirtualServiceConfiguration SendToValidationAndReconstructionModule { get; set; }

        }

        #endregion

        #region SW Massive operation

        public class SwMassiveOperationVirtualServiceConfiguration : IVirtualServiceConfiguration
        {
            public const string ServiceName = "MASOPEVS";
            public const string ManagePendingRequestsTaskName = nameof(ManagePendingRequests);
            public const string ProcessDataRequestsTaskName = nameof(ProcessDataRequests);
            public IVirtualServiceConfiguration GetDefault()
            {
                return new SwMassiveOperationVirtualServiceConfiguration()
                {
                    ManagePendingRequests = new TaskVirtualServiceConfiguration().SetDefault(),
                    ProcessDataRequests = new TaskVirtualServiceConfiguration().SetDefault()
                };
            }
            public TaskVirtualServiceConfiguration ManagePendingRequests { get; set; }
            public TaskVirtualServiceConfiguration ProcessDataRequests { get; set; }
        }

        #endregion

        #region Alarms
        public class AlarmsVirtualServiceConfiguration : IVirtualServiceConfiguration
        {
            public static readonly uint DefaultAlarmsHistoryCleanupDays = 60;
            public static readonly uint DefaultManuallySolvedCleanupDays = 30;

            public const string ServiceName = "ALARMSVS";
            public const string DeviceEventAlarmsProcessingTaskName = nameof(DeviceEventAlarmsProcessing);
            public const string CommunicationAlarmsProcessingTaskName = nameof(CommunicationAlarmsProcessing);
            public const string ReadingAlarmsProcessingTaskName = nameof(ReadingAlarmsProcessing);
            public const string LoadProfileAlarmsProcessingTaskName = nameof(LoadProfileAlarmsProcessing);
            public const string DeviceDataAlarmsProcessingTaskName = nameof(DeviceDataAlarmsProcessing);
            public const string ElaborateAlarmTriggersTaskName = nameof(ElaborateAlarmTriggers);
            public const string AlarmsCleanupTaskName = nameof(AlarmsCleanup);
            public const string NeverCommunicatingTaskName = nameof(NeverCommunicating);
            public const string CommunicationStabilityTaskName = nameof(CommunicationStability);
            public const string MissingCommunicationsTaskName = nameof(MissingCommunications);

            public IVirtualServiceConfiguration GetDefault()
            {
                var deviceEventAlarmsProcessing = new TaskVirtualServiceConfiguration().SetDefault();
                deviceEventAlarmsProcessing.Delay = 3600;
                var communicationAlarmsProcessing = new TaskVirtualServiceConfiguration().SetDefault();
                communicationAlarmsProcessing.Delay = 3600;
                var readingAlarmsProcessing = new TaskVirtualServiceConfiguration().SetDefault();
                readingAlarmsProcessing.Delay = 3600;
                var loadProfileAlarmsProcessing = new TaskVirtualServiceConfiguration().SetDefault();
                loadProfileAlarmsProcessing.Delay = 3600;
                var deviceDataAlarmProcessing = new TaskVirtualServiceConfiguration().SetDefault();
                deviceDataAlarmProcessing.Delay = 3600;
                var elaborateAlarmTriggers = new TaskVirtualServiceConfiguration().SetDefault();
                elaborateAlarmTriggers.Delay = 3600;
                var alarmsCleanup = new TaskVirtualServiceConfiguration().SetDefault();
                alarmsCleanup.Delay = 86400;
                var neverCommunicating = new TaskVirtualServiceConfiguration().SetDefault();
                neverCommunicating.Delay = 86400;
                var communicationStability = new TaskVirtualServiceConfiguration().SetDefault();
                communicationStability.Delay = 86400;
                var missingCommunications = new TaskVirtualServiceConfiguration().SetDefault();
                missingCommunications.Delay = 86400;

                return new AlarmsVirtualServiceConfiguration()
                {
                    DeviceEventAlarmsProcessing = deviceEventAlarmsProcessing,
                    CommunicationAlarmsProcessing = communicationAlarmsProcessing,
                    ReadingAlarmsProcessing = readingAlarmsProcessing,
                    LoadProfileAlarmsProcessing = loadProfileAlarmsProcessing,
                    DeviceDataAlarmsProcessing = deviceDataAlarmProcessing,
                    ElaborateAlarmTriggers = elaborateAlarmTriggers,
                    AlarmsCleanup = alarmsCleanup,
                    AlarmsHistoryCleanupDays = DefaultAlarmsHistoryCleanupDays,
                    ManuallySolvedCleanupDays = DefaultManuallySolvedCleanupDays,
                    NeverCommunicating = neverCommunicating,
                    CommunicationStability = communicationStability,
                    MissingCommunications = missingCommunications
                };
            }
            public TaskVirtualServiceConfiguration DeviceEventAlarmsProcessing { get; set; }
            public TaskVirtualServiceConfiguration CommunicationAlarmsProcessing { get; set; }
            public TaskVirtualServiceConfiguration ReadingAlarmsProcessing { get; set; }
            public TaskVirtualServiceConfiguration LoadProfileAlarmsProcessing { get; set; }
            public TaskVirtualServiceConfiguration DeviceDataAlarmsProcessing { get; set; }
            public TaskVirtualServiceConfiguration ElaborateAlarmTriggers { get; set; }
            public TaskVirtualServiceConfiguration AlarmsCleanup { get; set; }
            public uint? AlarmsHistoryCleanupDays { get; set; }
            public uint? ManuallySolvedCleanupDays { get; set; }
            public TaskVirtualServiceConfiguration NeverCommunicating { get; set; }
            public TaskVirtualServiceConfiguration CommunicationStability { get; set; }
            public TaskVirtualServiceConfiguration MissingCommunications { get; set; }
        }
        #endregion

        #region Device Diagnostic

        public class DeviceDiagnosticVirtualServiceConfiguration : IVirtualServiceConfiguration
        {
            public static readonly uint DefaultDailyDeviceCommunicationStatisticsThreshold = 0;
            public static readonly uint DefaultDeviceCommunicationsCleanupThresholdDays = 60;
            public static readonly uint DefaultDeviceProcessedDataCleanupDays = 60;
            public static readonly uint DefaultDeviceEventsCleanupDays = 60;
            public static readonly uint DefaultDeviceProcessedDataCleanupExportDays = 60;
            public static readonly uint DefaultExpectedDailyDeviceCommunicationsDayToGenerate = 60;
            public static readonly uint DefaultPendingCommunicationTestsDaysThreshold = MdmConstants.DefaultDaysThresholdForPendingDeviceCommunicationTest;

            public const string ServiceName = "DIAGOPVS";
            public const string DeviceEventsImportTaskName = nameof(DeviceEventsImport);
            public const string DeviceEventsProcessingTaskName = nameof(DeviceEventsProcessing);
            public const string DeviceEventsCleanupTaskName = nameof(DeviceEventsCleanup);
            public const string DeviceEventsRejectedVerificationTaskName = nameof(DeviceEventsRejectedVerification);

            public const string DeviceDataSequentialProcessingTaskName = nameof(DeviceDataSequentialProcessing);
            public const string DeviceDataImportForProcessingTaskName = nameof(DeviceDataImportForProcessing);
            public const string DeviceDataImportForReportingTaskName = nameof(DeviceDataImportForReporting);
            public const string DeviceDataPrepareExportTaskName = nameof(DeviceDataPrepareExport);
            public const string DeviceDataAlarmsTaskName = nameof(DeviceDataAlarms);
            public const string DeviceProcessedDataCleanupTaskName = nameof(DeviceProcessedDataCleanup);

            public const string ElaborateTriggerDailyDeviceCommunicationTaskName = nameof(ElaborateTriggerDailyDeviceCommunication);

            public const string DeviceCommunicationSequentialProcessingTaskName = nameof(DeviceCommunicationSequentialProcessing);
            public const string DeviceCommunicationImportForProcessingTaskName = nameof(DeviceCommunicationImportForProcessing);
            public const string DeviceCommunicationImportForReportingTaskName = nameof(DeviceCommunicationsImportForReporting);
            public const string DeviceCommunicationsAlarmsTaskName = nameof(DeviceCommunicationsAlarms);
            public const string DailyDeviceCommunicationsStatisticsTaskName = nameof(DailyDeviceCommunicationsStatistics);
            public const string DeviceCommunicationsCleanupTaskName = nameof(DeviceCommunicationsCleanup);

            public const string ExpectedDailyDeviceCommunicationsTaskName = nameof(ExpectedDailyDeviceCommunications);
            public const string PendingCommunicationTestsTaskName = nameof(PendingCommunicationTests);

            public IVirtualServiceConfiguration GetDefault()
            {
                // Device Events

                var deviceEventsImport = new TaskVirtualServiceConfiguration().SetDefault();
                deviceEventsImport.Delay = 600;

                var deviceEventsProcessing = new TaskVirtualServiceConfiguration().SetDefault();
                deviceEventsProcessing.Delay = 600;

                var deviceEventsCleanup = new TaskVirtualServiceConfiguration().SetDefault();
                deviceEventsCleanup.Delay = 86400;

                var deviceEventsRejectedVerification = new TaskVirtualServiceConfiguration().SetDefault();
                deviceEventsRejectedVerification.Delay = 3600;

                // Device Data
                var deviceDataSequentialProcessing = new TaskVirtualServiceConfiguration().SetDefault();
                deviceDataSequentialProcessing.Delay = 600;

                var deviceDataImportForProcessing = new TaskVirtualServiceConfiguration().SetDefault();
                deviceDataImportForProcessing.Delay = 600;

                var deviceDataImportForReporting = new TaskVirtualServiceConfiguration().SetDefault();
                deviceDataImportForReporting.Delay = 600;

                var deviceDataPrepareExport = new TaskVirtualServiceConfiguration().SetDefault();
                deviceDataPrepareExport.Delay = 600;

                var deviceDataAlarms = new TaskVirtualServiceConfiguration().SetDefault();
                deviceDataAlarms.Delay = 600;

                var deviceProcessedDataCleanup = new TaskVirtualServiceConfiguration().SetDefault();
                deviceProcessedDataCleanup.Delay = 86400;

                // Device Communication

                var deviceCommunicationSequentialProcessing = new TaskVirtualServiceConfiguration().SetDefault();
                deviceCommunicationSequentialProcessing.Delay = 1200;

                var deviceCommunicationSessionStatisticsImport = new TaskVirtualServiceConfiguration().SetDefault();
                deviceCommunicationSessionStatisticsImport.Delay = 600;

                var deviceCommunicationsImportForReporting = new TaskVirtualServiceConfiguration().SetDefault();
                deviceCommunicationsImportForReporting.Delay = 600;

                var deviceCommunicationsAlarms = new TaskVirtualServiceConfiguration().SetDefault();
                deviceCommunicationsAlarms.Delay = 600;

                var dailyDeviceCommunicationsStatistics = new TaskVirtualServiceConfiguration().SetDefault();
                dailyDeviceCommunicationsStatistics.Delay = 3600;

                var deviceCommunicationsCleanup = new TaskVirtualServiceConfiguration().SetDefault();
                deviceCommunicationsCleanup.Delay = 86400;

                var elaborateTriggerDailyDeviceCommunication = new TaskVirtualServiceConfiguration().SetDefault();
                elaborateTriggerDailyDeviceCommunication.Delay = 3600;

                var expectedDailyDeviceCommunications = new TaskVirtualServiceConfiguration().SetDefault();
                expectedDailyDeviceCommunications.Delay = 3600;

                var pendingCommunicationTests = new TaskVirtualServiceConfiguration().SetDefault();
                pendingCommunicationTests.Delay = 3600;

                return new DeviceDiagnosticVirtualServiceConfiguration()
                {
                    DeviceEventsImport = deviceEventsImport,
                    DeviceEventsProcessing = deviceEventsProcessing,
                    DeviceEventsCleanup = deviceEventsCleanup,
                    DeviceEventsCleanupDays = DefaultDeviceEventsCleanupDays,
                    DeviceEventsRejectedVerification = deviceEventsRejectedVerification,

                    DeviceDataSequentialProcessing = deviceDataSequentialProcessing,
                    DeviceDataImportForProcessing = deviceDataImportForProcessing,
                    DeviceDataImportForReporting = deviceDataImportForReporting,
                    DeviceDataPrepareExport = deviceDataPrepareExport,
                    DeviceDataAlarms = deviceDataAlarms,
                    DeviceProcessedDataCleanup = deviceProcessedDataCleanup,
                    DeviceProcessedDataCleanupDays = DefaultDeviceProcessedDataCleanupDays,
                    DeviceProcessedDataCleanupExportDays = DefaultDeviceProcessedDataCleanupExportDays,

                    DeviceCommunicationSequentialProcessing = deviceCommunicationSequentialProcessing,
                    DailyDeviceCommunicationStatisticsThresholdSequential = DefaultDailyDeviceCommunicationStatisticsThreshold,

                    DeviceCommunicationImportForProcessing = deviceCommunicationSessionStatisticsImport,
                    DeviceCommunicationsImportForReporting = deviceCommunicationsImportForReporting,
                    DeviceCommunicationsAlarms = deviceCommunicationsAlarms,
                    DailyDeviceCommunicationsStatistics = dailyDeviceCommunicationsStatistics,
                    DailyDeviceCommunicationStatisticsThreshold = DefaultDailyDeviceCommunicationStatisticsThreshold,
                    DeviceCommunicationsCleanup = deviceCommunicationsCleanup,
                    DeviceCommunicationsCleanupThresholdDays = DefaultDeviceCommunicationsCleanupThresholdDays,
                    ElaborateTriggerDailyDeviceCommunication = elaborateTriggerDailyDeviceCommunication,
                    ExpectedDailyDeviceCommunications = expectedDailyDeviceCommunications,
                    ExpectedDailyDeviceCommunicationsDayToGenerate = DefaultExpectedDailyDeviceCommunicationsDayToGenerate,
                    PendingCommunicationTests = pendingCommunicationTests,
                    PendingCommunicationTestsDaysThreshold = DefaultPendingCommunicationTestsDaysThreshold
                };
            }
            // Device Events
            public TaskVirtualServiceConfiguration DeviceEventsImport { get; set; }
            public TaskVirtualServiceConfiguration DeviceEventsProcessing { get; set; }
            public TaskVirtualServiceConfiguration DeviceEventsCleanup { get; set; }
            public uint? DeviceEventsCleanupDays { get; set; }
            public TaskVirtualServiceConfiguration DeviceEventsRejectedVerification { get; set; }

            // Device Data
            public TaskVirtualServiceConfiguration DeviceDataSequentialProcessing { get; set; }
            public TaskVirtualServiceConfiguration DeviceDataImportForProcessing { get; set; }
            public TaskVirtualServiceConfiguration DeviceDataImportForReporting { get; set; }
            public TaskVirtualServiceConfiguration DeviceDataPrepareExport { get; set; }
            public TaskVirtualServiceConfiguration DeviceDataAlarms { get; set; }
            public TaskVirtualServiceConfiguration DeviceProcessedDataCleanup { get; set; }
            public uint? DeviceProcessedDataCleanupDays { get; set; }
            public uint? DeviceProcessedDataCleanupExportDays { get; set; }

            // Device Communications
            public TaskVirtualServiceConfiguration DeviceCommunicationSequentialProcessing { get; set; }
            public uint? DailyDeviceCommunicationStatisticsThresholdSequential { get; set; }
            public TaskVirtualServiceConfiguration DeviceCommunicationImportForProcessing { get; set; }
            public TaskVirtualServiceConfiguration DeviceCommunicationsImportForReporting { get; set; }
            public TaskVirtualServiceConfiguration DeviceCommunicationsAlarms { get; set; }
            public TaskVirtualServiceConfiguration DailyDeviceCommunicationsStatistics { get; set; }
            public uint? DailyDeviceCommunicationStatisticsThreshold { get; set; }
            public TaskVirtualServiceConfiguration DeviceCommunicationsCleanup { get; set; }
            public uint? DeviceCommunicationsCleanupThresholdDays { get; set; }
            public TaskVirtualServiceConfiguration ElaborateTriggerDailyDeviceCommunication { get; set; }
            public TaskVirtualServiceConfiguration ExpectedDailyDeviceCommunications { get; set; }
            public uint? ExpectedDailyDeviceCommunicationsDayToGenerate { get; set; }
            public TaskVirtualServiceConfiguration PendingCommunicationTests { get; set; }
            public uint? PendingCommunicationTestsDaysThreshold { get; set; }
        }

        #endregion

        #region Masterfiles Management
        public class MasterfilesManagementVirtualServiceConfiguration : IVirtualServiceConfiguration
        {
            public static readonly int DefaultUpdateThresholdInHours = 24;

            public const string ServiceName = "MSFMGTVS";
            public const string MasterfilesSynchronizationTaskName = nameof(MasterfileSynchronization);
            public const string TriggerHesConfigurationTaskName = nameof(TriggerHesConfiguration);
            public const string WorkforceSynchronizationTaskName = nameof(WorkforceSynchronization);

            public IVirtualServiceConfiguration GetDefault()
            {
                var masterfileSynchronizationSynchronizationSynchronization = new TaskVirtualServiceConfiguration().SetDefault();
                masterfileSynchronizationSynchronizationSynchronization.Delay = 3600;

                var triggerHesConfiguration = new TaskVirtualServiceConfiguration().SetDefault();
                triggerHesConfiguration.Delay = 3600;

                var workforceSynchronization = new TaskVirtualServiceConfiguration().SetDefault();
                workforceSynchronization.Delay = 3600;

                return new MasterfilesManagementVirtualServiceConfiguration()
                {
                    MasterfileSynchronization = masterfileSynchronizationSynchronizationSynchronization,
                    SupplyPointSynchronization_UpdateTresholdInHours = DefaultUpdateThresholdInHours, // update rows older than X hours
                    SupplyPointMeterSynchronization_UpdateTresholdInHours = DefaultUpdateThresholdInHours, // update rows older than X hours
                    WarehouseDevicesSynchronization_UpdateTresholdInHours = DefaultUpdateThresholdInHours, // update rows older than X hours
                    TriggerHesConfiguration = triggerHesConfiguration,
                    WorkforceSynchronization = workforceSynchronization,
                    WorkforceSynchronization_UpdateTresholdInHours = DefaultUpdateThresholdInHours
                };
            }

            public TaskVirtualServiceConfiguration MasterfileSynchronization { get; set; }
            public int? WarehouseDevicesSynchronization_UpdateTresholdInHours { get; set; }
            public int? SupplyPointMeterSynchronization_UpdateTresholdInHours { get; set; }
            public int? SupplyPointSynchronization_UpdateTresholdInHours { get; set; }


            public TaskVirtualServiceConfiguration TriggerHesConfiguration { get; set; }
            public TaskVirtualServiceConfiguration WorkforceSynchronization { get; set; }
            public int? WorkforceSynchronization_UpdateTresholdInHours { get; set; }
        }

        public class AtlMasterfilesCommandsVirtualServiceConfiguration : IVirtualServiceConfiguration
        {
            public const string ServiceName = "ATLMFCVS";
            public const string AtlMasterfileCommandsTaskName = nameof(AtlMasterfileCommands);

            public IVirtualServiceConfiguration GetDefault()
            {
                var atlMasterfileCommands = new TaskVirtualServiceConfiguration().SetDefault();
                atlMasterfileCommands.Delay = 3600;

                return new AtlMasterfilesCommandsVirtualServiceConfiguration()
                {
                    AtlMasterfileCommands = atlMasterfileCommands
                };
            }

            public TaskVirtualServiceConfiguration AtlMasterfileCommands { get; set; }
        }

        public class ZecMasterfilesCommandsVirtualServiceConfiguration : IVirtualServiceConfiguration
        {
            public const string ServiceName = "ZECMFCVS";
            public const string ZecMasterfileCommandsTaskName = nameof(ZecMasterfileCommands);

            public IVirtualServiceConfiguration GetDefault()
            {
                var zecMasterfileCommands = new TaskVirtualServiceConfiguration().SetDefault();
                zecMasterfileCommands.Delay = 3600;

                return new ZecMasterfilesCommandsVirtualServiceConfiguration()
                {
                    ZecMasterfileCommands = zecMasterfileCommands
                };
            }

            public TaskVirtualServiceConfiguration ZecMasterfileCommands { get; set; }
        }

        public class IBMMasterfilesCommandsVirtualServiceConfiguration : IVirtualServiceConfiguration
        {
            public const string ServiceName = "IBMMFCVS";
            public const string IBMMasterfileCommandsTaskName = nameof(IBMMasterfileCommands);

            public IVirtualServiceConfiguration GetDefault()
            {
                var ibmMasterfileCommands = new TaskVirtualServiceConfiguration().SetDefault();
                ibmMasterfileCommands.Delay = 3600;

                return new IBMMasterfilesCommandsVirtualServiceConfiguration()
                {
                    IBMMasterfileCommands = ibmMasterfileCommands
                };
            }

            public TaskVirtualServiceConfiguration IBMMasterfileCommands { get; set; }
        }

        #endregion

        #region MDM Core Operation
        public class MdmCoreOperationsVirtualServiceConfiguration : IVirtualServiceConfiguration
        {
            public const string ServiceName = "COREVS";

            public const uint DefaultCommunicationsTraceLoggedCleanUpDays = 60;

            public const string UnmarkForCleanupTaskName = nameof(UnmarkForCleanup);
            public const string CommunicationsTraceLoggedCleanUpTaskName = nameof(CommunicationsTraceLoggedCleanUp);
            public const string ProcessBufferedCommunicationsTraceTaskName = nameof(ProcessBufferedCommunicationsTrace);

            public const int DefaultReloadPluginConfigurationDelay = 60;
            public const string ReloadPluginConfigurationTaskName = nameof(ReloadPluginConfiguration);

            public const int DefaultSendMetaMetricsDelay = 3600;
            public const string SendMetaMetricsTaskName = nameof(SendMetaMetrics);

            public const int DefaultMetricsExporterRecreateDelay = 7260;
            public const string MetricsExporterRecreateTaskName = nameof(MetricsExporterRecreate);

            public const int DefaultAddZeroToMetricsDelay = 60;
            public const string AddZeroToMetricsTaskName = nameof(AddZeroToMetrics);

            public IVirtualServiceConfiguration GetDefault()
            {
                var unmarkForCleanup = new TaskVirtualServiceConfiguration().SetDefault();
                unmarkForCleanup.Delay = 1800;

                var communicationsTraceLoggedCleanUp = new TaskVirtualServiceConfiguration().SetDefault();
                communicationsTraceLoggedCleanUp.Delay = 3600;

                var processBufferedCommunicationsTrace = new TaskVirtualServiceConfiguration().SetDefault();
                processBufferedCommunicationsTrace.MaxItemsPerIteration = 1000;
                processBufferedCommunicationsTrace.MaxIterations = 10000;

                var reloadPluginConfiguration = new TaskVirtualServiceConfiguration().SetDefault();
                reloadPluginConfiguration.Delay = DefaultReloadPluginConfigurationDelay;

                var sendMetaMetrics = new TaskVirtualServiceConfiguration().SetDefault();
                sendMetaMetrics.Delay = DefaultSendMetaMetricsDelay;

                var metricsExporterRecreate = new TaskVirtualServiceConfiguration().SetDefault();
                metricsExporterRecreate.Delay = DefaultMetricsExporterRecreateDelay;

                var addZeroToMetrics = new TaskVirtualServiceConfiguration().SetDefault();
                addZeroToMetrics.Delay = DefaultAddZeroToMetricsDelay;

                return new MdmCoreOperationsVirtualServiceConfiguration()
                {
                    UnmarkForCleanup = unmarkForCleanup,
                    CommunicationsTraceLoggedCleanUp = communicationsTraceLoggedCleanUp,
                    CommunicationsTraceLoggedCleanUpDays = DefaultCommunicationsTraceLoggedCleanUpDays,
                    ProcessBufferedCommunicationsTrace = processBufferedCommunicationsTrace,
                    ReloadPluginConfiguration = reloadPluginConfiguration,
                    SendMetaMetrics = sendMetaMetrics,
                    MetricsExporterRecreate = metricsExporterRecreate,
                    AddZeroToMetrics = addZeroToMetrics
                };
            }
            public TaskVirtualServiceConfiguration UnmarkForCleanup { get; set; }
            public TaskVirtualServiceConfiguration CommunicationsTraceLoggedCleanUp { get; set; }
            public uint? CommunicationsTraceLoggedCleanUpDays { get; set; }
            public TaskVirtualServiceConfiguration ProcessBufferedCommunicationsTrace { get; set; }
            public TaskVirtualServiceConfiguration ReloadPluginConfiguration { get; set; }
            public TaskVirtualServiceConfiguration SendMetaMetrics { get; set; }
            public TaskVirtualServiceConfiguration MetricsExporterRecreate { get; set; }
            public TaskVirtualServiceConfiguration AddZeroToMetrics { get; set; }
        }
        #endregion

        #region Terranova Tamm (MDM) Integration
        public class TerranovaRetiAMMVirtualServiceConfiguration : IVirtualServiceConfiguration
        {
            public const string ServiceName = "RETIAMVS";

            public const uint DefaultHistoricalDataCleanUpDays = 30;

            public const string SendingDeviceEventsTaskName = nameof(SendingDeviceEvents);
            public const string SendingReadingsTaskName = nameof(SendingReadings);
            public const string SendingHourlyLoadProfilesTaskName = nameof(SendingHourlyLoadProfiles);
            public const string HistoricalSendingDeviceEventsCleanUpTaskName = nameof(HistoricalSendingDeviceEventsCleanUp);
            public const string HistoricalSendingReadingsCleanUpTaskName = nameof(HistoricalSendingReadingsCleanUp);
            public const string HistoricalSendingHourlyLoadProfilesCleanUpTaskName = nameof(HistoricalSendingHourlyLoadProfilesCleanUp);

            public IVirtualServiceConfiguration GetDefault()
            {
                var sendingEventsConfiguration = new TaskVirtualServiceConfiguration().SetDefault();
                sendingEventsConfiguration.MaxIterations = 10000;
                sendingEventsConfiguration.Delay = 3600;

                var sendingHourlyLoadProfilesConfiguration = new TaskVirtualServiceConfiguration().SetDefault();
                sendingHourlyLoadProfilesConfiguration.MaxIterations = 10000;
                sendingHourlyLoadProfilesConfiguration.Delay = 3600;

                var sendingReadingsConfiguration = new TaskVirtualServiceConfiguration().SetDefault();
                sendingReadingsConfiguration.MaxIterations = 10000;
                sendingReadingsConfiguration.Delay = 3600;

                var historicalSendingEventsCleanUp = new TaskVirtualServiceConfiguration().SetDefault();
                historicalSendingEventsCleanUp.Delay = 86400;

                var historicalSendingReadingsCleanUp = new TaskVirtualServiceConfiguration().SetDefault();
                historicalSendingReadingsCleanUp.Delay = 86400;

                var historicalSendingHourlyLoadProfilesCleanUp = new TaskVirtualServiceConfiguration().SetDefault();
                historicalSendingHourlyLoadProfilesCleanUp.Delay = 86400;

                return new TerranovaRetiAMMVirtualServiceConfiguration()
                {
                    SendingDeviceEvents = sendingEventsConfiguration,
                    SendingReadings = sendingReadingsConfiguration,
                    SendingHourlyLoadProfiles = sendingHourlyLoadProfilesConfiguration,
                    HistoricalSendingDeviceEventsCleanUp = historicalSendingEventsCleanUp,
                    HistoricalSendingDeviceEventsCleanUpDays = DefaultHistoricalDataCleanUpDays,
                    HistoricalSendingReadingsCleanUp = historicalSendingReadingsCleanUp,
                    HistoricalSendingReadingsCleanUpDays = DefaultHistoricalDataCleanUpDays,
                    HistoricalSendingHourlyLoadProfilesCleanUp = historicalSendingHourlyLoadProfilesCleanUp,
                    HistoricalSendingHourlyLoadProfilesCleanUpDays = DefaultHistoricalDataCleanUpDays,
                };
            }
            public TaskVirtualServiceConfiguration SendingDeviceEvents { get; set; }
            public TaskVirtualServiceConfiguration SendingHourlyLoadProfiles { get; set; }
            public TaskVirtualServiceConfiguration SendingReadings { get; set; }
            public TaskVirtualServiceConfiguration HistoricalSendingDeviceEventsCleanUp { get; set; }
            public uint? HistoricalSendingDeviceEventsCleanUpDays { get; set; }
            public TaskVirtualServiceConfiguration HistoricalSendingReadingsCleanUp { get; set; }
            public uint? HistoricalSendingReadingsCleanUpDays { get; set; }
            public TaskVirtualServiceConfiguration HistoricalSendingHourlyLoadProfilesCleanUp { get; set; }
            public uint? HistoricalSendingHourlyLoadProfilesCleanUpDays { get; set; }
        }
        #endregion

        #region Terranova Hes (SAC) Integration
        public class TerranovaHesIntegrationVirtualServiceConfiguration : IVirtualServiceConfiguration
        {
            public const string ServiceName = "HESMGTVS";
            public const string MasterfilesCreateAndUpdateTaskName = nameof(MasterfilesCreateAndUpdate);
            public const string SendCommandsTaskName = nameof(SendCommands);
            public const string FirmwareAlignmentTaskName = nameof(FirmwareAlignment);
            public IVirtualServiceConfiguration GetDefault()
            {
                var masterfilesCreateAndUpdate = new TaskVirtualServiceConfiguration().SetDefault();
                masterfilesCreateAndUpdate.Delay = 3600;

                var sendCommands = new TaskVirtualServiceConfiguration().SetDefault();
                sendCommands.Delay = 60;

                var firmwareAlignment = new TaskVirtualServiceConfiguration().SetDefault();
                firmwareAlignment.Delay = 3600;

                return new TerranovaHesIntegrationVirtualServiceConfiguration()
                {

                    MasterfilesCreateAndUpdate = masterfilesCreateAndUpdate,
                    SendCommands = sendCommands,
                    FirmwareAlignment = firmwareAlignment,
                };
            }

            public TaskVirtualServiceConfiguration MasterfilesCreateAndUpdate { get; set; }
            public TaskVirtualServiceConfiguration SendCommands { get; set; }
            public TaskVirtualServiceConfiguration FirmwareAlignment { get; set; }
        }

        #endregion

        #region Measurements
        public class MeasurementsVirtualServiceConfiguration : IVirtualServiceConfiguration
        {
            public const string ServiceName = "MEASVS";

            public static readonly uint DefaultReadingHistoryCleanupDays = 60;
            public static readonly uint DefaultQuarterHourLoadProfileHistoryCleanupDays = 60;
            public static readonly uint DefaultMonthsBackward = 1;

            public const string LoadProfileSequentialProcessingTaskName = nameof(LoadProfileSequentialProcessing);
            public const string InsertIntoQuarterHourLoadProfilesProcessingTableTaskName = nameof(InsertIntoQuarterHourLoadProfilesProcessingTable);
            public const string QuarterHourLoadProfilesPrevalidationTaskName = nameof(QuarterHourLoadProfilesPrevalidation);
            public const string ImportQuarterHourLoadProfileElaboratedTaskName = nameof(ImportQuarterHourLoadProfileElaborated);
            public const string ExportQuarterHourLoadProfileElaboratedTaskName = nameof(ExportQuarterHourLoadProfileElaborated);
            public const string FinalizeQuarterHourLoadProfileProcessedItemsTaskName = nameof(FinalizeQuarterHourLoadProfileProcessedItems);
            public const string DeleteQuarterHourLoadProfileProcessedItemsTaskName = nameof(DeleteQuarterHourLoadProfileProcessedItems);
            public const string CleanupQuarterHourLoadProfileHistoryTaskName = nameof(CleanupQuarterHourLoadProfileHistory);
            public const string RejectedDataVerificationTaskName = nameof(RejectedDataVerification);

            public const string ReadingSequentialProcessingTaskName = nameof(ReadingSequentialProcessing);
            public const string ReadingsImportTaskName = nameof(ReadingsImport);
            public const string PerformPrevalidationReadingElaboratedTaskName = nameof(PerformPrevalidationReadingElaborated);
            public const string PerformImportReadingElaboratedTaskName = nameof(PerformImportReadingElaborated);
            public const string PerformExportReadingElaboratedTaskName = nameof(PerformExportReadingElaborated);
            public const string PerformFinalizeReadingProcessedItemsTaskName = nameof(PerformFinalizeReadingProcessedItems);
            public const string PerformDeleteReadingProcessedItemsTaskName = nameof(PerformDeleteReadingProcessedItems);
            public const string PerfomCleanupReadingHistoryItemsTaskName = nameof(PerfomCleanupReadingHistoryItems);

            public IVirtualServiceConfiguration GetDefault()
            {
                var readingSequentialProcessing = new TaskVirtualServiceConfiguration().SetDefault();
                readingSequentialProcessing.Delay = 600;

                var readingsImport = new TaskVirtualServiceConfiguration().SetDefault();
                readingsImport.Delay = 600;

                var performPrevalidationReadingElaborated = new TaskVirtualServiceConfiguration().SetDefault();
                performPrevalidationReadingElaborated.Delay = 600;

                var performImportReadingElaborated = new TaskVirtualServiceConfiguration().SetDefault();
                performImportReadingElaborated.Delay = 600;

                var performExportReadingElaborated = new TaskVirtualServiceConfiguration().SetDefault();
                performExportReadingElaborated.Delay = 600;

                var performFinalizeReadingProcessedItems = new TaskVirtualServiceConfiguration().SetDefault();
                performFinalizeReadingProcessedItems.Delay = 600;

                var performDeleteReadingProcessedItems = new TaskVirtualServiceConfiguration().SetDefault();
                performDeleteReadingProcessedItems.Delay = 600;

                var perfomCleanupReadingHistoryItems = new TaskVirtualServiceConfiguration().SetDefault();
                perfomCleanupReadingHistoryItems.Delay = 14400;
                perfomCleanupReadingHistoryItems.MaxItemsPerIteration = 1000;
                perfomCleanupReadingHistoryItems.MaxIterations = 10000;

                var insertIntoQuarterHourLoadProfilesProcessingTable = new TaskVirtualServiceConfiguration().SetDefault();
                insertIntoQuarterHourLoadProfilesProcessingTable.Delay = 600;

                var loadProfileSequentialProcessing = new TaskVirtualServiceConfiguration().SetDefault();
                loadProfileSequentialProcessing.Delay = 600;

                var quarterHourLoadProfilesPrevalidation = new TaskVirtualServiceConfiguration().SetDefault();
                quarterHourLoadProfilesPrevalidation.Delay = 600;

                var importQuarterHourLoadProfileElaborated = new TaskVirtualServiceConfiguration().SetDefault();
                importQuarterHourLoadProfileElaborated.Delay = 600;

                var exportQuarterHourLoadProfileElaborated = new TaskVirtualServiceConfiguration().SetDefault();
                exportQuarterHourLoadProfileElaborated.Delay = 600;

                var finalizeQuarterHourLoadProfileProcessedItems = new TaskVirtualServiceConfiguration().SetDefault();
                finalizeQuarterHourLoadProfileProcessedItems.Delay = 600;

                var deleteQuarterHourLoadProfileProcessedItems = new TaskVirtualServiceConfiguration().SetDefault();
                deleteQuarterHourLoadProfileProcessedItems.Delay = 600;

                var cleanupQuarterHourLoadProfileHistory = new TaskVirtualServiceConfiguration().SetDefault();
                cleanupQuarterHourLoadProfileHistory.Delay = 14400;
                cleanupQuarterHourLoadProfileHistory.MaxItemsPerIteration = 1000;
                cleanupQuarterHourLoadProfileHistory.MaxIterations = 10000;

                var rejectedDataVerification = new TaskVirtualServiceConfiguration().SetDefault();
                rejectedDataVerification.Delay = 3600;

                return new MeasurementsVirtualServiceConfiguration()
                {
                    ReadingsImport = readingsImport,
                    ReadingSequentialProcessing = readingSequentialProcessing,
                    PerformPrevalidationReadingElaborated = performPrevalidationReadingElaborated,
                    PerformImportReadingElaborated = performImportReadingElaborated,
                    PerformExportReadingElaborated = performExportReadingElaborated,
                    PerformFinalizeReadingProcessedItems = performFinalizeReadingProcessedItems,
                    PerformDeleteReadingProcessedItems = performDeleteReadingProcessedItems,
                    PerfomCleanupReadingHistoryItems = perfomCleanupReadingHistoryItems,
                    ReadingHistoryCleanupDays = DefaultReadingHistoryCleanupDays,

                    InsertIntoQuarterHourLoadProfilesProcessingTable = insertIntoQuarterHourLoadProfilesProcessingTable,
                    LoadProfileSequentialProcessing = loadProfileSequentialProcessing,
                    QuarterHourLoadProfilesPrevalidation = quarterHourLoadProfilesPrevalidation,
                    ImportQuarterHourLoadProfileElaborated = importQuarterHourLoadProfileElaborated,
                    ExportQuarterHourLoadProfileElaborated = exportQuarterHourLoadProfileElaborated,
                    FinalizeQuarterHourLoadProfileProcessedItems = finalizeQuarterHourLoadProfileProcessedItems,
                    DeleteQuarterHourLoadProfileProcessedItems = deleteQuarterHourLoadProfileProcessedItems,
                    QuarterHourLoadProfilesCutOff = MdmConstants.DefaultLoadProfileCutOffMinutesThresholdForExport,
                    DataExportSendQuarterHourLoadProfileToErpMonthsBackward = DefaultMonthsBackward,
                    CleanupQuarterHourLoadProfileHistory = cleanupQuarterHourLoadProfileHistory,
                    QuarterHourLoadProfileCleanupDays = DefaultQuarterHourLoadProfileHistoryCleanupDays,

                    RejectedDataVerification = rejectedDataVerification
                };
            }
            public TaskVirtualServiceConfiguration ReadingSequentialProcessing { get; set; }
            public TaskVirtualServiceConfiguration ReadingsImport { get; set; }
            public TaskVirtualServiceConfiguration PerformPrevalidationReadingElaborated { get; set; }
            public TaskVirtualServiceConfiguration PerformImportReadingElaborated { get; set; }
            public TaskVirtualServiceConfiguration PerformExportReadingElaborated { get; set; }
            public TaskVirtualServiceConfiguration PerformFinalizeReadingProcessedItems { get; set; }
            public TaskVirtualServiceConfiguration PerformDeleteReadingProcessedItems { get; set; }
            public TaskVirtualServiceConfiguration PerfomCleanupReadingHistoryItems { get; set; }
            public uint? ReadingHistoryCleanupDays { get; set; }

            public TaskVirtualServiceConfiguration LoadProfileSequentialProcessing { get; set; }
            public TaskVirtualServiceConfiguration InsertIntoQuarterHourLoadProfilesProcessingTable { get; set; }
            public TaskVirtualServiceConfiguration QuarterHourLoadProfilesPrevalidation { get; set; }
            public TaskVirtualServiceConfiguration ImportQuarterHourLoadProfileElaborated { get; set; }
            public TaskVirtualServiceConfiguration ExportQuarterHourLoadProfileElaborated { get; set; }
            public TaskVirtualServiceConfiguration FinalizeQuarterHourLoadProfileProcessedItems { get; set; }
            public TaskVirtualServiceConfiguration DeleteQuarterHourLoadProfileProcessedItems { get; set; }
            public TaskVirtualServiceConfiguration CleanupQuarterHourLoadProfileHistory { get; set; }
            public TaskVirtualServiceConfiguration RejectedDataVerification { get; set; }
            public uint? QuarterHourLoadProfileCleanupDays { get; set; }
            public uint? DataExportSendQuarterHourLoadProfileToErpMonthsBackward { get; set; }
            public int? QuarterHourLoadProfilesCutOff { get; set; }
        }

        #endregion

        #region Health Collector
        public class MdmServicesHealthCollectorVirtualServiceConfiguration : IVirtualServiceConfiguration
        {
            public const string ServiceName = "HEALTHVS";

            public const string MonitoringVirtualServiceTaskName = nameof(MonitoringVirtualService);
            public IVirtualServiceConfiguration GetDefault()

            {
                return new MdmServicesHealthCollectorVirtualServiceConfiguration()
                {
                    MonitoringVirtualService = new TaskVirtualServiceConfiguration() { Delay = 30, Enabled = true },
                };
            }
            public TaskVirtualServiceConfiguration MonitoringVirtualService { get; set; }
        }

        #endregion

        #region EnelTwoBeat Request Sender
        public class EnelTwoBeatRequestSenderVirtualServiceConfiguration : IVirtualServiceConfiguration
        {
            public const string ServiceName = "TBSENDVS";
            public const string RequestSenderTaskName = nameof(EnelTwoBeatRequestSender);

            public IVirtualServiceConfiguration GetDefault()
            {
                return new EnelTwoBeatRequestSenderVirtualServiceConfiguration()
                {
                    EnelTwoBeatRequestSender = new TaskVirtualServiceConfiguration().SetDefault()
                };
            }

            public TaskVirtualServiceConfiguration EnelTwoBeatRequestSender { get; set; }
        }

        public class EnelTwoBeatWSRequestSenderVirtualServiceConfiguration : IVirtualServiceConfiguration
        {
            public const string ServiceName = "TBWSSENDVS";
            public const string WSRequestSenderTaskName = nameof(WSEnelTwoBeatRequestSender);

            public IVirtualServiceConfiguration GetDefault()
            {
                return new EnelTwoBeatWSRequestSenderVirtualServiceConfiguration()
                {
                    WSEnelTwoBeatRequestSender = new TaskVirtualServiceConfiguration().SetDefault()
                };
            }

            public TaskVirtualServiceConfiguration WSEnelTwoBeatRequestSender { get; set; }
        }

        #endregion

        #region TAMM Mobile
        public class TammMobileVirtualServiceConfiguration : IVirtualServiceConfiguration
        {
            public const string ServiceName = "TMOBVS";
            public const string LicenseManagementTaskName = nameof(LicenseManagement);
            public const string WorkForceOrderWorkflowManagementTaskName = nameof(WorkForceOrderWorkflowManagement);
            public const string WorkForceDataReadingOrderWorkflowManagementTaskName = nameof(WorkForceDataReadingOrderWorkflowManagement);

            public IVirtualServiceConfiguration GetDefault()
            {
                var licenseManagement = new TaskVirtualServiceConfiguration().SetDefault();
                licenseManagement.Delay = 3600;
                var workForceOrderWorkflowManagement = new TaskVirtualServiceConfiguration().SetDefault();
                workForceOrderWorkflowManagement.Delay = 3600;
                var workForceDataReadingOrderWorkflowManagement = new TaskVirtualServiceConfiguration().SetDefault();
                workForceDataReadingOrderWorkflowManagement.Delay = 3600;

                return new TammMobileVirtualServiceConfiguration()
                {
                    LicenseManagement = licenseManagement,
                    WorkForceOrderWorkflowManagement = workForceOrderWorkflowManagement,
                    WorkForceDataReadingOrderWorkflowManagement = workForceDataReadingOrderWorkflowManagement
                };
            }

            public TaskVirtualServiceConfiguration LicenseManagement { get; set; }
            public TaskVirtualServiceConfiguration WorkForceOrderWorkflowManagement { get; set; }
            public TaskVirtualServiceConfiguration WorkForceDataReadingOrderWorkflowManagement { get; set; }
        }
        #endregion

        #region Reti Energia
        public class RetiEnergiaVirtualServiceConfiguration : IVirtualServiceConfiguration
        {


            public const string ServiceName = "RETIEVS";
            public const string NotifyStandAloneCommandsOutcomeToErpTaskName = nameof(NotifyStandAloneCommandsOutcomeToErp);
            public const string WorkOrderNotifyOutcomeToErpTaskName = nameof(WorkOrdersNotifyOutcomeToErp);
            public const string SupplyPointMetersCommissioningAndNotifyToErpTaskName = nameof(SupplyPointMetersCommissioningAndNotifyToErp);
            public const string SupplyPointMeters2GEnablingAndNotifyToErpTaskName = nameof(SupplyPointMeters2GEnablingAndNotifyToErp);
            public const string DataExportSendQuarterHourLoadProfileToErpTaskName = nameof(DataExportSendQuarterHourLoadProfileToErp);
            public const string WorkOrdersComputePerformanceAndNotifyForRetiEnergiaTaskName = nameof(WorkOrdersComputePerformanceAndNotifyForRetiEnergia);
            public const string SendSendDeviceDataToRetiEnergiaTaskName = nameof(SendDeviceDataToRetiEnergia);


            public IVirtualServiceConfiguration GetDefault()
            {
                var notifyStandAloneCommandsOutcomeToErp = new TaskVirtualServiceConfiguration().SetDefault();
                notifyStandAloneCommandsOutcomeToErp.Delay = 1800;

                var workOrdersNotifyOutcomeToErp = new TaskVirtualServiceConfiguration().SetDefault();
                workOrdersNotifyOutcomeToErp.Delay = 1800;
                workOrdersNotifyOutcomeToErp.MaxItemsPerIteration = 500;

                var supplyPointMetersCommissioningAndNotifyToErp = new TaskVirtualServiceConfiguration().SetDefault();
                supplyPointMetersCommissioningAndNotifyToErp.Delay = 86400;

                var supplyPointMeters2GEnablingAndNotifyToErp = new TaskVirtualServiceConfiguration().SetDefault();
                supplyPointMeters2GEnablingAndNotifyToErp.Delay = 86400;

                var dataExportSendQuarterHourLoadProfileToErp = new TaskVirtualServiceConfiguration().SetDefault();
                dataExportSendQuarterHourLoadProfileToErp.MaxItemsPerIteration = 500;
                dataExportSendQuarterHourLoadProfileToErp.Delay = 3600;

                var workOrdersComputePerformanceAndNotifyForRetiEnergia = new TaskVirtualServiceConfiguration().SetDefault();
                workOrdersComputePerformanceAndNotifyForRetiEnergia.Delay = 3600;

                var sendDeviceDataToRetiEnergia = new TaskVirtualServiceConfiguration().SetDefault();
                sendDeviceDataToRetiEnergia.Delay = 86400;

                return new RetiEnergiaVirtualServiceConfiguration()
                {
                    NotifyStandAloneCommandsOutcomeToErp = notifyStandAloneCommandsOutcomeToErp,
                    WorkOrdersNotifyOutcomeToErp = workOrdersNotifyOutcomeToErp,
                    SupplyPointMetersCommissioningAndNotifyToErp = supplyPointMetersCommissioningAndNotifyToErp,
                    SupplyPointMeters2GEnablingAndNotifyToErp = supplyPointMeters2GEnablingAndNotifyToErp,
                    DataExportSendQuarterHourLoadProfileToErp = dataExportSendQuarterHourLoadProfileToErp,
                    //DataExportSendQuarterHourLoadProfileToErpMonthsBackward = DefaultMonthsBackward,
                    WorkOrdersComputePerformanceAndNotifyForRetiEnergia = workOrdersComputePerformanceAndNotifyForRetiEnergia,
                    SendDeviceDataToRetiEnergia = sendDeviceDataToRetiEnergia,
                };
            }

            public TaskVirtualServiceConfiguration NotifyStandAloneCommandsOutcomeToErp { get; set; }
            public TaskVirtualServiceConfiguration WorkOrdersNotifyOutcomeToErp { get; set; }
            public TaskVirtualServiceConfiguration SupplyPointMetersCommissioningAndNotifyToErp { get; set; }
            public TaskVirtualServiceConfiguration SupplyPointMeters2GEnablingAndNotifyToErp { get; set; }
            public TaskVirtualServiceConfiguration DataExportSendQuarterHourLoadProfileToErp { get; set; }
            //public uint? DataExportSendQuarterHourLoadProfileToErpMonthsBackward { get; set; }
            public TaskVirtualServiceConfiguration WorkOrdersComputePerformanceAndNotifyForRetiEnergia { get; set; }
            public TaskVirtualServiceConfiguration SendDeviceDataToRetiEnergia { get; set; }
        }

        #endregion

        #region Telemanagement
        public class TelemanagementVirtualServiceConfiguration : IVirtualServiceConfiguration
        {
            public const string ServiceName = "TLMNGVS";
            public const string WorkOrdersValidateAndProcessIncomingRequestsTaskName = nameof(WorkOrdersValidateAndProcessIncomingRequests);
            public const string WorkOrdersWorkFlowManagerTaskName = nameof(WorkOrdersWorkFlowManager);
            public const string WorkOrdersProcessExpiredTaskName = nameof(WorkOrdersProcessExpired);
            public const string WorkOrdersApplyMassiveWorkOrdersUpdateProceduresTaskName = nameof(WorkOrdersApplyMassiveWorkOrdersUpdateProcedures);
            public const string WorkOrdersImportCommandsRawDataTaskName = nameof(WorkOrdersImportCommandsRawData);
            public const string CommandsProcessStandAloneCommandsTaskName = nameof(CommandsProcessStandAloneCommands);
            /// <summary>
            /// Automatic RRO
            /// </summary>
            public const string ProcessAutomaticMassiveWorkOrdersTaskName = nameof(ProcessAutomaticMassiveWorkOrders);

            public IVirtualServiceConfiguration GetDefault()
            {
                var workOrdersValidateAndProcessIncomingRequests = new TaskVirtualServiceConfiguration().SetDefault();
                workOrdersValidateAndProcessIncomingRequests.Delay = 60;
                var workOrdersWorkFlowManager = new TaskVirtualServiceConfiguration().SetDefault();
                workOrdersWorkFlowManager.Delay = 60;
                var workOrdersProcessExpired = new TaskVirtualServiceConfiguration().SetDefault();
                workOrdersProcessExpired.Delay = 3600;
                var workOrdersApplyMassiveWorkOrdersUpdateProcedures = new TaskVirtualServiceConfiguration().SetDefault();
                workOrdersApplyMassiveWorkOrdersUpdateProcedures.Delay = 60;
                var workOrdersImportCommandsRawData = new TaskVirtualServiceConfiguration().SetDefault();
                workOrdersImportCommandsRawData.Delay = 60;
                var commandsProcessStandAloneCommands = new TaskVirtualServiceConfiguration().SetDefault();
                commandsProcessStandAloneCommands.Delay = 60;
                var ProcessAutomaticMassiveWorkOrders = new TaskVirtualServiceConfiguration().SetDefault();
                ProcessAutomaticMassiveWorkOrders.Delay = 3600;
                return new TelemanagementVirtualServiceConfiguration()
                {
                    WorkOrdersValidateAndProcessIncomingRequests = workOrdersValidateAndProcessIncomingRequests,
                    WorkOrdersWorkFlowManager = workOrdersWorkFlowManager,
                    WorkOrdersProcessExpired = workOrdersProcessExpired,
                    WorkOrdersApplyMassiveWorkOrdersUpdateProcedures = workOrdersApplyMassiveWorkOrdersUpdateProcedures,
                    WorkOrdersImportCommandsRawData = workOrdersImportCommandsRawData,
                    CommandsProcessStandAloneCommands = commandsProcessStandAloneCommands,
                    ProcessAutomaticMassiveWorkOrders = ProcessAutomaticMassiveWorkOrders
                };
            }

            public TaskVirtualServiceConfiguration WorkOrdersValidateAndProcessIncomingRequests { get; set; }
            public TaskVirtualServiceConfiguration WorkOrdersWorkFlowManager { get; set; }
            public TaskVirtualServiceConfiguration WorkOrdersProcessExpired { get; set; }
            public TaskVirtualServiceConfiguration WorkOrdersApplyMassiveWorkOrdersUpdateProcedures { get; set; }
            public TaskVirtualServiceConfiguration WorkOrdersImportCommandsRawData { get; set; }
            public TaskVirtualServiceConfiguration CommandsProcessStandAloneCommands { get; set; }
            /// <summary>
            /// Automatic RRO
            /// </summary>
            public TaskVirtualServiceConfiguration ProcessAutomaticMassiveWorkOrders { get; set; }
        }

        #endregion

        #region Atlantica Request Sender
        public class AtlanticaRequestSenderVirtualServiceConfiguration : IVirtualServiceConfiguration
        {
            public const string ServiceName = "ATSENDVS";
            public const string RequestSenderTaskName = nameof(AtlanticaRequestSender);

            public IVirtualServiceConfiguration GetDefault()
            {
                return new AtlanticaRequestSenderVirtualServiceConfiguration()
                {
                    AtlanticaRequestSender = new TaskVirtualServiceConfiguration().SetDefault()
                };
            }

            public TaskVirtualServiceConfiguration AtlanticaRequestSender { get; set; }
        }

        #endregion

        public interface IVirtualServiceConfiguration
        {
            IVirtualServiceConfiguration GetDefault();
        }

        public class TaskVirtualServiceConfiguration
        {
            public bool Enabled { get; set; }
            public int? Delay { get; set; }
            public int? MaxIterations { get; set; }
            public int? MaxItemsPerIteration { get; set; }
        }
    }
}