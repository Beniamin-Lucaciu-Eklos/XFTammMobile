using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.Tests.VirtualServices.Mocks
{
    public static class VirtualServiceConfigurationFactory
    {
        public static QueueVirtualServiceConfiguration DefaultQueueVirtualServiceConfiguration()
        {
            var configuration = new QueueVirtualServiceConfiguration();
            configuration.MessageProcessing = DefaultTaskVirtualServiceConfiguration();
            configuration.MessageProcessing.Enabled = false;
            configuration.QueueProcessing = DefaultTaskVirtualServiceConfiguration();
            configuration.QueueProcessing.Enabled = false;
            configuration.MaxThresholdForMessagesDequeue = 0; // QueueVirtualServiceConfiguration.DefaultMaxThresholdForMessagesDequeue;
            configuration.DelayWithoutMessagesToDisconnectMSec = 0; //QueueVirtualServiceConfiguration.DefaultDelayWithoutMessagesToDisconnectMSec;
            return configuration;
        }

        public static AtlMasterfilesCommandsVirtualServiceConfiguration DefaultAtlMasterfilesCommandsVirtualServiceConfiguration()
        {
            var configuration = new AtlMasterfilesCommandsVirtualServiceConfiguration();
            configuration.AtlMasterfileCommands = DefaultTaskVirtualServiceConfiguration();
            return configuration;
        }

        public static ZecMasterfilesCommandsVirtualServiceConfiguration DefaultZecMasterfilesCommandsVirtualServiceConfiguration()
        {
            var configuration = new ZecMasterfilesCommandsVirtualServiceConfiguration();
            configuration.ZecMasterfileCommands = DefaultTaskVirtualServiceConfiguration();
            return configuration;
        }

        public static IBMMasterfilesCommandsVirtualServiceConfiguration DefaultIBMMasterfilesCommandsVirtualServiceConfiguration()
        {
            var configuration = new IBMMasterfilesCommandsVirtualServiceConfiguration();
            configuration.IBMMasterfileCommands = DefaultTaskVirtualServiceConfiguration();
            return configuration;
        }

        public static MasterfilesManagementVirtualServiceConfiguration DefaultMasterfilesManagementVirtualServiceConfiguration()
        {
            var configuration = new MasterfilesManagementVirtualServiceConfiguration();
            configuration.MasterfileSynchronization = DefaultTaskVirtualServiceConfiguration();
            configuration.SupplyPointMeterSynchronization_UpdateTresholdInHours = MasterfilesManagementVirtualServiceConfiguration.DefaultUpdateThresholdInHours;
            configuration.WarehouseDevicesSynchronization_UpdateTresholdInHours = MasterfilesManagementVirtualServiceConfiguration.DefaultUpdateThresholdInHours;
            configuration.TriggerHesConfiguration = DefaultTaskVirtualServiceConfiguration();
            configuration.WorkforceSynchronization = DefaultTaskVirtualServiceConfiguration();
            configuration.WorkforceSynchronization_UpdateTresholdInHours = MasterfilesManagementVirtualServiceConfiguration.DefaultUpdateThresholdInHours;
            return configuration;
        }

        public static DeviceDiagnosticVirtualServiceConfiguration DefaultDeviceDiagnosticVirtualServiceConfiguration()
        {
            var configuration = new DeviceDiagnosticVirtualServiceConfiguration();
            configuration.ElaborateTriggerDailyDeviceCommunication = DefaultTaskVirtualServiceConfiguration();
            configuration.DeviceDataImportForProcessing = DefaultTaskVirtualServiceConfiguration();
            configuration.DeviceDataSequentialProcessing = DefaultTaskVirtualServiceConfiguration();
            configuration.DeviceDataSequentialProcessing.Enabled = false;
            configuration.DeviceDataImportForReporting = DefaultTaskVirtualServiceConfiguration();
            configuration.DeviceDataPrepareExport = DefaultTaskVirtualServiceConfiguration();
            configuration.DeviceDataAlarms = DefaultTaskVirtualServiceConfiguration();
            configuration.DeviceProcessedDataCleanup = DefaultTaskVirtualServiceConfiguration();
            configuration.DeviceProcessedDataCleanupDays = DeviceDiagnosticVirtualServiceConfiguration.DefaultDeviceProcessedDataCleanupDays;
            configuration.DeviceEventsImport = DefaultTaskVirtualServiceConfiguration();
            configuration.DeviceEventsProcessing = DefaultTaskVirtualServiceConfiguration();
            configuration.DeviceEventsCleanup = DefaultTaskVirtualServiceConfiguration();
            configuration.DeviceEventsCleanupDays = DeviceDiagnosticVirtualServiceConfiguration.DefaultDeviceEventsCleanupDays;
            configuration.DeviceEventsRejectedVerification = DefaultTaskVirtualServiceConfiguration();

            configuration.DeviceCommunicationImportForProcessing = DefaultTaskVirtualServiceConfiguration();
            configuration.DeviceCommunicationImportForProcessing.MaxIterations = 100;
            configuration.DeviceCommunicationImportForProcessing.MaxItemsPerIteration = 10;
            configuration.DeviceCommunicationSequentialProcessing = DefaultTaskVirtualServiceConfiguration();
            configuration.DeviceCommunicationSequentialProcessing.Enabled = false;
            configuration.DeviceCommunicationsImportForReporting = DefaultTaskVirtualServiceConfiguration();
            configuration.DeviceCommunicationsAlarms = DefaultTaskVirtualServiceConfiguration();
            configuration.DailyDeviceCommunicationsStatistics = DefaultTaskVirtualServiceConfiguration();
            configuration.DailyDeviceCommunicationStatisticsThreshold = 0;
            configuration.DeviceCommunicationsCleanup = DefaultTaskVirtualServiceConfiguration();
            configuration.DeviceCommunicationsCleanupThresholdDays = DeviceDiagnosticVirtualServiceConfiguration.DefaultDeviceCommunicationsCleanupThresholdDays;

            configuration.ExpectedDailyDeviceCommunications = DefaultTaskVirtualServiceConfiguration();
            configuration.ExpectedDailyDeviceCommunicationsDayToGenerate = 0;
            configuration.PendingCommunicationTests = DefaultTaskVirtualServiceConfiguration();
            configuration.PendingCommunicationTestsDaysThreshold = DeviceDiagnosticVirtualServiceConfiguration.DefaultPendingCommunicationTestsDaysThreshold;

            return configuration;
        }

        public static McdmIntegrationVirtualServiceConfiguration DefaultCdmIntegrationVirtualServiceConfiguration()
        {
            var configuration = new McdmIntegrationVirtualServiceConfiguration();
            configuration.SendQuarterlyHourLoadProfiles = DefaultTaskVirtualServiceConfiguration();
            configuration.SendSupplyPointChange = DefaultTaskVirtualServiceConfiguration();
            configuration.SendToValidationAndReconstructionModule = DefaultTaskVirtualServiceConfiguration();
            return configuration;
        }

        public static MdmCoreOperationsVirtualServiceConfiguration DefaultTriggerManagementVirtualServiceConfiguration()
        {
            var configuration = new MdmCoreOperationsVirtualServiceConfiguration();
            configuration.UnmarkForCleanup = DefaultTaskVirtualServiceConfiguration();
            return configuration;
        }
        public static MdmServicesHealthCollectorVirtualServiceConfiguration DefaultMdmServicesHealthCollectorVirtualServiceConfiguration()
        {
            var configuration = new MdmServicesHealthCollectorVirtualServiceConfiguration();
            configuration.MonitoringVirtualService = DefaultTaskVirtualServiceConfiguration();
            return configuration;
        }

        public static MeasurementsVirtualServiceConfiguration DefaultMeasurementsVirtualServiceConfiguration()
        {
            var configuration = new MeasurementsVirtualServiceConfiguration();
            configuration.ReadingsImport = DefaultTaskVirtualServiceConfiguration();
            configuration.ReadingSequentialProcessing = DefaultTaskVirtualServiceConfiguration();
            configuration.ReadingSequentialProcessing.Enabled = false;
            configuration.PerformPrevalidationReadingElaborated = DefaultTaskVirtualServiceConfiguration();
            configuration.PerformImportReadingElaborated = DefaultTaskVirtualServiceConfiguration();
            configuration.PerformExportReadingElaborated = DefaultTaskVirtualServiceConfiguration();
            configuration.PerformFinalizeReadingProcessedItems = DefaultTaskVirtualServiceConfiguration();
            configuration.PerformDeleteReadingProcessedItems = DefaultTaskVirtualServiceConfiguration();
            configuration.PerfomCleanupReadingHistoryItems = DefaultTaskVirtualServiceConfiguration();
            configuration.ReadingHistoryCleanupDays = 60;

            configuration.ReadingsImport.MaxItemsPerIteration = 100;
            configuration.LoadProfileSequentialProcessing = DefaultTaskVirtualServiceConfiguration();
            configuration.LoadProfileSequentialProcessing.Enabled = false;
            configuration.InsertIntoQuarterHourLoadProfilesProcessingTable = DefaultTaskVirtualServiceConfiguration();
            configuration.InsertIntoQuarterHourLoadProfilesProcessingTable.MaxItemsPerIteration = 100;
            configuration.QuarterHourLoadProfilesPrevalidation = DefaultTaskVirtualServiceConfiguration();
            configuration.ImportQuarterHourLoadProfileElaborated = DefaultTaskVirtualServiceConfiguration();
            configuration.ExportQuarterHourLoadProfileElaborated = DefaultTaskVirtualServiceConfiguration();
            configuration.FinalizeQuarterHourLoadProfileProcessedItems = DefaultTaskVirtualServiceConfiguration();
            configuration.DeleteQuarterHourLoadProfileProcessedItems = DefaultTaskVirtualServiceConfiguration();
            configuration.CleanupQuarterHourLoadProfileHistory = DefaultTaskVirtualServiceConfiguration();

            configuration.RejectedDataVerification = DefaultTaskVirtualServiceConfiguration();

            configuration.QuarterHourLoadProfileCleanupDays = 60;

            configuration.QuarterHourLoadProfilesCutOff = 0;
            return configuration;
        }

        public static TerranovaRetiAMMVirtualServiceConfiguration DefaultTerranovaTammIntegrationVirtualServiceConfiguration()
        {
            var configuration = new TerranovaRetiAMMVirtualServiceConfiguration();

            configuration.SendingDeviceEvents = new TaskVirtualServiceConfiguration() { Delay = 3600, Enabled = false, MaxIterations = 10000, MaxItemsPerIteration = 1000, };

            configuration.SendingReadings = new TaskVirtualServiceConfiguration() { Delay = 3600, Enabled = false, MaxIterations = 10000, MaxItemsPerIteration = 1000, };

            configuration.SendingHourlyLoadProfiles = new TaskVirtualServiceConfiguration() { Delay = 3600, Enabled = false, MaxIterations = 10000, MaxItemsPerIteration = 1000, };

            configuration.HistoricalSendingDeviceEventsCleanUp = new TaskVirtualServiceConfiguration() { Delay = 86400, Enabled = false, MaxIterations = 1000, MaxItemsPerIteration = 1000, };

            configuration.HistoricalSendingDeviceEventsCleanUpDays = 60;

            configuration.HistoricalSendingReadingsCleanUp = new TaskVirtualServiceConfiguration() { Delay = 86400, Enabled = false, MaxIterations = 1000, MaxItemsPerIteration = 1000, };

            configuration.HistoricalSendingReadingsCleanUpDays = 60;

            configuration.HistoricalSendingHourlyLoadProfilesCleanUp = new TaskVirtualServiceConfiguration() { Delay = 86400, Enabled = false, MaxIterations = 1000, MaxItemsPerIteration = 1000, };

            configuration.HistoricalSendingHourlyLoadProfilesCleanUpDays = 60;

            return configuration;
        }

        public static TerranovaHesIntegrationVirtualServiceConfiguration DefaultTerranovaHesIntegrationVirtualServiceConfiguration()
        {
            var configuration = new TerranovaHesIntegrationVirtualServiceConfiguration();
            configuration.MasterfilesCreateAndUpdate = new TaskVirtualServiceConfiguration() { Delay = 100, Enabled = false, MaxIterations = 1000, MaxItemsPerIteration = 1000 };
            configuration.SendCommands = new TaskVirtualServiceConfiguration() { Delay = 100, Enabled = false, MaxIterations = 1000, MaxItemsPerIteration = 1000 }; 
            configuration.FirmwareAlignment = new TaskVirtualServiceConfiguration() { Delay = 100, Enabled = false, MaxIterations = 1000, MaxItemsPerIteration = 1000 };
            return configuration;
        }

        public static TammMobileVirtualServiceConfiguration DefaultTammMobileVirtualServiceConfiguration()
        {
            var configuration = new TammMobileVirtualServiceConfiguration();
            configuration.LicenseManagement = new TaskVirtualServiceConfiguration() { Delay = 3600, Enabled = false, MaxIterations = 1000, MaxItemsPerIteration = 1000 };
            configuration.WorkForceOrderWorkflowManagement = new TaskVirtualServiceConfiguration() { Delay = 120, Enabled = false, MaxIterations = null, MaxItemsPerIteration = 1000 };
            return configuration;
        }

        public static TelemanagementVirtualServiceConfiguration DefaultTelemanagementVirtualServiceConfiguration()
        {
            var configuration = new TelemanagementVirtualServiceConfiguration();
            configuration.WorkOrdersValidateAndProcessIncomingRequests = new TaskVirtualServiceConfiguration() { Delay = 60, Enabled = false, MaxIterations = 1000, MaxItemsPerIteration = 1000 };
            configuration.WorkOrdersWorkFlowManager = new TaskVirtualServiceConfiguration() { Delay = 60, Enabled = false, MaxIterations = 1000, MaxItemsPerIteration = 1000 };
            configuration.WorkOrdersProcessExpired = new TaskVirtualServiceConfiguration() { Delay = 3600, Enabled = false, MaxIterations = 1000, MaxItemsPerIteration = 1000 };
            configuration.WorkOrdersApplyMassiveWorkOrdersUpdateProcedures = new TaskVirtualServiceConfiguration() { Delay = 60, Enabled = false, MaxIterations = 1000, MaxItemsPerIteration = 1000 };
            configuration.WorkOrdersImportCommandsRawData = new TaskVirtualServiceConfiguration() { Delay = 60, Enabled = false, MaxIterations = 1000, MaxItemsPerIteration = 1000 };
            configuration.CommandsProcessStandAloneCommands = new TaskVirtualServiceConfiguration() { Delay = 60, Enabled = false, MaxIterations = 1000, MaxItemsPerIteration = 1000 };
            return configuration;
        }

        public static RetiEnergiaVirtualServiceConfiguration DefaultRetiEnergiaVirtualServiceConfiguration()
        {
            var configuration = new RetiEnergiaVirtualServiceConfiguration();
            configuration.NotifyStandAloneCommandsOutcomeToErp = new TaskVirtualServiceConfiguration() { Delay = 60, MaxItemsPerIteration = 1000, MaxIterations = 1000, Enabled = false };
            configuration.WorkOrdersNotifyOutcomeToErp = new TaskVirtualServiceConfiguration() { Delay = 60, MaxItemsPerIteration = 500, MaxIterations = 1000, Enabled = false };
            configuration.SupplyPointMetersCommissioningAndNotifyToErp = new TaskVirtualServiceConfiguration() { Delay = 3600, MaxItemsPerIteration = 1000, MaxIterations = 1000, Enabled = false };
            configuration.SupplyPointMeters2GEnablingAndNotifyToErp = new TaskVirtualServiceConfiguration() { Delay = 3600, MaxItemsPerIteration = 1000, MaxIterations = 1000, Enabled = false };
            configuration.DataExportSendQuarterHourLoadProfileToErp = new TaskVirtualServiceConfiguration() { Delay = 300, MaxItemsPerIteration = 500, MaxIterations = 1000, Enabled = false };
            configuration.WorkOrdersComputePerformanceAndNotifyForRetiEnergia = new TaskVirtualServiceConfiguration() { Delay = 3600, MaxItemsPerIteration = 1000, MaxIterations = 1000, Enabled = false };
            configuration.SendDeviceDataToRetiEnergia = new TaskVirtualServiceConfiguration() { Delay = 3600, MaxItemsPerIteration = 1000, MaxIterations = 1000, Enabled = false };

            return configuration;
        }

        public static MdmCoreOperationsVirtualServiceConfiguration DefaultMdmCoreOperationsVirtualServiceConfiguration(bool unmarkForCleanupEnabled = false, bool processBufferedTraceEnabled = false, bool traceLoggedCleanUpEnabled = false, bool reloadPluginConfigurationEnabled = false, bool sendMetaMetricsEnabled = false)
        {
            var configuration = new MdmCoreOperationsVirtualServiceConfiguration();
            configuration.UnmarkForCleanup = new TaskVirtualServiceConfiguration() { Delay = 100, Enabled = unmarkForCleanupEnabled, MaxIterations = 1, MaxItemsPerIteration = 1 };

            configuration.ProcessBufferedCommunicationsTrace = new TaskVirtualServiceConfiguration() { Delay = 100, Enabled = processBufferedTraceEnabled, MaxIterations = 1, MaxItemsPerIteration = 1 };

            configuration.CommunicationsTraceLoggedCleanUp = new TaskVirtualServiceConfiguration() { Delay = 100, Enabled = traceLoggedCleanUpEnabled, MaxIterations = 1, MaxItemsPerIteration = 1 };

            configuration.ReloadPluginConfiguration = new TaskVirtualServiceConfiguration() { Delay = 100, Enabled = reloadPluginConfigurationEnabled, MaxIterations = 1, MaxItemsPerIteration = 1 };

            configuration.SendMetaMetrics = new TaskVirtualServiceConfiguration() { Delay = 100, Enabled = sendMetaMetricsEnabled };

            return configuration;
        }

        public static AlarmsVirtualServiceConfiguration DefaultAlarmsVirtualServiceConfiguration()
        {
            var configuration = new AlarmsVirtualServiceConfiguration();
            configuration.DeviceEventAlarmsProcessing = DefaultTaskVirtualServiceConfiguration();
            configuration.CommunicationAlarmsProcessing = DefaultTaskVirtualServiceConfiguration();
            configuration.ReadingAlarmsProcessing = DefaultTaskVirtualServiceConfiguration();
            configuration.LoadProfileAlarmsProcessing = DefaultTaskVirtualServiceConfiguration();
            configuration.DeviceDataAlarmsProcessing = DefaultTaskVirtualServiceConfiguration();
            configuration.ElaborateAlarmTriggers = DefaultTaskVirtualServiceConfiguration();
            configuration.AlarmsCleanup = DefaultTaskVirtualServiceConfiguration();
            configuration.AlarmsHistoryCleanupDays = 60;
            configuration.ManuallySolvedCleanupDays = 30;
            configuration.NeverCommunicating = DefaultTaskVirtualServiceConfiguration();
            configuration.CommunicationStability = DefaultTaskVirtualServiceConfiguration();
            configuration.MissingCommunications = DefaultTaskVirtualServiceConfiguration();
            return configuration;
        }

        public static TaskVirtualServiceConfiguration DefaultTaskVirtualServiceConfiguration()
        {
            return new TaskVirtualServiceConfiguration() { Delay = 100, Enabled = false, MaxIterations = 1, MaxItemsPerIteration = 100 };
        }
    }
}
