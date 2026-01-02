using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Model.WebPage;
using Terranova.EIP.Plugin.MDM.App;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.Modules
{
    [ExcludeFromCodeCoverage]
    public partial class mConfigTab2_DIAGOPVS_DeviceDiagnostic : UserControlBase, UserControlVirtualService
    {
        public string VirtualServiceName { get => DeviceDiagnosticVirtualServiceConfiguration.ServiceName; }
        public mConfigTab2 ParentControl { get; set; }

        protected void ChangeDeviceDataSequentialProcessingStatus(object sequentialProcessingEnabled, EventArgs e)
        {
            if (sequentialProcessingEnabled is bool sequentialEnabled)
            {
                ManageSequentialConfigurationActivation(nameof(BaseDIAGOPEDeviceDataSequentialProcessing), sequentialEnabled);
            }
        }

        protected void ChangeDeviceCommunicationsSequentialProcessingStatus(object sequentialProcessingEnabled, EventArgs e)
        {
            if (sequentialProcessingEnabled is bool sequentialEnabled)
            {
                ManageSequentialConfigurationActivation(nameof(BaseDIAGOPEDeviceCommunicationSequentialProcessing), sequentialEnabled);
            }
        }

        public string Get()
        {
            try
            {
                var context = MdmApplication.Current.ContextFactory.Create(Terranova.EIP.Model.Common.EIPEnvironment.IDNs[0]);
                var configuration = new DeviceDiagnosticVirtualServiceConfiguration();

                // Device Data
                configuration.DeviceDataSequentialProcessing = BaseDIAGOPEDeviceDataSequentialProcessing.GetValues();
                configuration.DeviceDataImportForProcessing = BaseDIAGOPEDeviceDataImportForProcessing.GetValues();
                configuration.DeviceDataImportForReporting = BaseDIAGOPEDeviceDataImportForReporting.GetValues();
                configuration.DeviceDataPrepareExport = BaseDIAGOPEDeviceDataPrepareExport.GetValues();
                configuration.DeviceDataAlarms = BaseDIAGOPEDeviceDataAlarms.GetValues();
                configuration.DeviceProcessedDataCleanup = BaseDIAGOPEDeviceDataProcessedCleanup.GetValues();

                uint tempProcessedCleanupDaysVal;
                configuration.DeviceProcessedDataCleanupDays = uint.TryParse(txtDeviceDataProcessedCleanupDays.Text, out tempProcessedCleanupDaysVal) ? tempProcessedCleanupDaysVal : (uint?)null;
                uint tempProcessedCleanupExportDaysVal;
                configuration.DeviceProcessedDataCleanupExportDays = uint.TryParse(txtDeviceDataProcessedCleanupExportDays.Text, out tempProcessedCleanupExportDaysVal) ? tempProcessedCleanupExportDaysVal : (uint?)null;

                // Device Events
                configuration.DeviceEventsImport = BaseDIAGOPEDeviceEventImport.GetValues();
                configuration.DeviceEventsProcessing = BaseDIAGOPEDeviceEventProcessing.GetValues();
                configuration.DeviceEventsCleanup = BaseDIAGOPEDeviceEventsCleanup.GetValues();
                uint tempDeviceEventsCleanupDaysVal;
                configuration.DeviceEventsCleanupDays = uint.TryParse(txtDeviceEventsCleanupDays.Text, out tempDeviceEventsCleanupDaysVal) ? tempDeviceEventsCleanupDaysVal : (uint?)null;
                configuration.DeviceEventsRejectedVerification = BaseDIAGOPEDeviceEventRejectVerification.GetValues();

                // Device Communications
                uint tempVal;
                configuration.DeviceCommunicationSequentialProcessing = BaseDIAGOPEDeviceCommunicationSequentialProcessing.GetValues();
                configuration.DailyDeviceCommunicationStatisticsThresholdSequential = uint.TryParse(txtDailyDeviceCommunicationStatisticsThresholdSequential.Text, out tempVal) ? tempVal : (uint?)null;
                configuration.DeviceCommunicationImportForProcessing = BaseDIAGOPEDeviceCommunicationImportForProcessing.GetValues();
                configuration.DeviceCommunicationsImportForReporting =
                    BaseDIAGOPEDeviceCommunicationsImportForReporting.GetValues();
                configuration.DeviceCommunicationsAlarms =
                    BaseDIAGOPEDeviceCommunicationsAlarms.GetValues();
                configuration.DailyDeviceCommunicationsStatistics = BaseDailyDeviceCommunicationsStatistics.GetValues();
                configuration.DailyDeviceCommunicationStatisticsThreshold = uint.TryParse(txtDailyDeviceCommunicationStatisticsThreshold.Text, out tempVal) ? tempVal : (uint?)null;
                configuration.DeviceCommunicationsCleanup =
                    BaseDIAGOPEDeviceCommunicationsCleanup.GetValues();
                configuration.DeviceCommunicationsCleanupThresholdDays = uint.TryParse(txtCommunicationCleanupThresholdDays.Text, out tempVal) ? tempVal : (uint?)null;
                configuration.ElaborateTriggerDailyDeviceCommunication = BaseDIAGOPEElaborateTriggerDailyDeviceCommunication.GetValues();
                configuration.ExpectedDailyDeviceCommunications = BaseExpectedDailyDeviceCommunications.GetValues();
                configuration.ExpectedDailyDeviceCommunicationsDayToGenerate = uint.TryParse(txtExpectedDailyDeviceCommunicationsDayToGenerate.Text, out tempVal) ? tempVal : (uint?)null;
                uint tempPendingVal;
                configuration.PendingCommunicationTests = BasePendingCommunicationTests.GetValues();
                configuration.PendingCommunicationTestsDaysThreshold = uint.TryParse(txtPendingCommunicationTestsDaysThreshold.Text, out tempPendingVal) ? tempPendingVal : (uint?)null;

                return configuration.SerializeAsJson(context);
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        public void Set(string configurationAsJson)
        {
            try
            {
                BaseDIAGOPEDeviceDataSequentialProcessing.Reset();
                BaseDIAGOPEDeviceDataImportForProcessing.Reset();
                BaseDIAGOPEDeviceDataImportForReporting.Reset();
                BaseDIAGOPEDeviceDataPrepareExport.Reset();
                BaseDIAGOPEDeviceDataAlarms.Reset();
                BaseDIAGOPEDeviceDataProcessedCleanup.Reset();
                txtDeviceDataProcessedCleanupDays.Text = string.Empty;
                txtDeviceDataProcessedCleanupExportDays.Text = string.Empty;

                BaseDIAGOPEDeviceEventImport.Reset();
                BaseDIAGOPEDeviceEventProcessing.Reset();
                BaseDIAGOPEDeviceEventsCleanup.Reset();
                txtDeviceEventsCleanupDays.Text = string.Empty;
                BaseDIAGOPEDeviceEventRejectVerification.Reset();

                BaseDIAGOPEDeviceCommunicationImportForProcessing.Reset();
                BaseDIAGOPEDeviceCommunicationSequentialProcessing.Reset();
                lblDailyDeviceCommunicationStatisticsThresholdSequential.Text = string.Empty;
                txtDailyDeviceCommunicationStatisticsThresholdSequential.Text = string.Empty;
                BaseDIAGOPEDeviceCommunicationsImportForReporting.Reset();
                BaseDIAGOPEDeviceCommunicationsAlarms.Reset();
                BaseDailyDeviceCommunicationsStatistics.Reset();
                txtDailyDeviceCommunicationStatisticsThreshold.Text = string.Empty;
                lblDailyDeviceCommunicationStatisticsThreshold.Text = string.Empty;
                BaseDIAGOPEDeviceCommunicationsCleanup.Reset();
                txtCommunicationCleanupThresholdDays.Text = string.Empty;
                lblCommunicationCleanupThresholdDays.Text = string.Empty;
                BaseDIAGOPEElaborateTriggerDailyDeviceCommunication.Reset();
                BaseExpectedDailyDeviceCommunications.Reset();
                txtExpectedDailyDeviceCommunicationsDayToGenerate.Text = string.Empty;
                lblExpectedDailyDeviceCommunicationsDayToGenerate.Text = string.Empty;
                BasePendingCommunicationTests.Reset();
                txtPendingCommunicationTestsDaysThreshold.Text = string.Empty;
                lblPendingCommunicationTestsDaysThreshold.Text = string.Empty;

                var parsed = ParentControl.ParseConfigurationOrDefault<DeviceDiagnosticVirtualServiceConfiguration>(configurationAsJson);
                var configuration = parsed.Item1;
                var isDefault = parsed.Item2;
                if (!isDefault)
                {
                    // Device Data
                    var defaultConf = (DeviceDiagnosticVirtualServiceConfiguration)configuration.GetDefault();
                    BaseDIAGOPEDeviceDataSequentialProcessing.SetConfigureDefault(defaultConf.DeviceDataSequentialProcessing);
                    BaseDIAGOPEDeviceDataImportForProcessing.SetConfigureDefault(defaultConf.DeviceDataImportForProcessing);
                    BaseDIAGOPEDeviceDataImportForReporting.SetConfigureDefault(defaultConf.DeviceDataImportForReporting);
                    BaseDIAGOPEDeviceDataPrepareExport.SetConfigureDefault(defaultConf.DeviceDataPrepareExport);
                    BaseDIAGOPEDeviceDataAlarms.SetConfigureDefault(defaultConf.DeviceDataAlarms);
                    BaseDIAGOPEDeviceDataProcessedCleanup.SetConfigureDefault(defaultConf.DeviceProcessedDataCleanup);
                    lblDeviceDataProcessedCleanupDays.Text = " (default: " + defaultConf.DeviceProcessedDataCleanupDays.ToString() + ")";
                    lblDeviceDataProcessedCleanupExportDays.Text = " (default: " + defaultConf.DeviceProcessedDataCleanupExportDays.ToString() + ")";

                    // Device Events
                    BaseDIAGOPEDeviceEventImport.SetConfigureDefault(defaultConf.DeviceEventsImport);
                    BaseDIAGOPEDeviceEventProcessing.SetConfigureDefault(defaultConf.DeviceEventsProcessing);
                    BaseDIAGOPEDeviceEventsCleanup.SetConfigureDefault(defaultConf.DeviceEventsCleanup);
                    lblDeviceEventsCleanupDays.Text = " (default: " + defaultConf.DeviceEventsCleanupDays.ToString() + ")";
                    BaseDIAGOPEDeviceEventRejectVerification.SetConfigureDefault(defaultConf.DeviceEventsRejectedVerification);

                    // Device Communications
                    BaseDIAGOPEDeviceCommunicationSequentialProcessing.SetConfigureDefault(defaultConf.DeviceCommunicationSequentialProcessing);
                    lblDailyDeviceCommunicationStatisticsThresholdSequential.Text = " (default: " + defaultConf.DailyDeviceCommunicationStatisticsThresholdSequential.ToString() + ")";
                    BaseDIAGOPEDeviceCommunicationImportForProcessing.SetConfigureDefault(defaultConf.DeviceCommunicationImportForProcessing);
                    BaseDIAGOPEDeviceCommunicationsImportForReporting.SetConfigureDefault(defaultConf.DeviceCommunicationsImportForReporting);
                    BaseDIAGOPEDeviceCommunicationsAlarms.SetConfigureDefault(defaultConf.DeviceCommunicationsAlarms);
                    BaseDailyDeviceCommunicationsStatistics.SetConfigureDefault(defaultConf.DailyDeviceCommunicationsStatistics);
                    lblDailyDeviceCommunicationStatisticsThreshold.Text = " (default: " + defaultConf.DailyDeviceCommunicationStatisticsThreshold.ToString() + ")";
                    BaseDIAGOPEDeviceCommunicationsCleanup.SetConfigureDefault(defaultConf.DeviceCommunicationsCleanup);
                    lblCommunicationCleanupThresholdDays.Text = " (default: " + defaultConf.DeviceCommunicationsCleanupThresholdDays.ToString() + ")";
                    BaseDIAGOPEElaborateTriggerDailyDeviceCommunication.SetConfigureDefault(defaultConf.ElaborateTriggerDailyDeviceCommunication);
                    BaseExpectedDailyDeviceCommunications.SetConfigureDefault(defaultConf.ExpectedDailyDeviceCommunications);
                    lblExpectedDailyDeviceCommunicationsDayToGenerate.Text = " (default: " + defaultConf.ExpectedDailyDeviceCommunicationsDayToGenerate.ToString() + ")";
                    BasePendingCommunicationTests.SetConfigureDefault(defaultConf.PendingCommunicationTests);
                    lblPendingCommunicationTestsDaysThreshold.Text = " (default: " + defaultConf.PendingCommunicationTestsDaysThreshold.ToString() + ")";
                }
                if (configuration != null)
                {
                    // Device Data
                    BaseDIAGOPEDeviceDataSequentialProcessing.SetValues(configuration.DeviceDataSequentialProcessing);
                    BaseDIAGOPEDeviceDataImportForProcessing.SetValues(configuration.DeviceDataImportForProcessing);
                    BaseDIAGOPEDeviceDataImportForReporting.SetValues(configuration.DeviceDataImportForReporting);
                    BaseDIAGOPEDeviceDataPrepareExport.SetValues(configuration.DeviceDataPrepareExport);
                    BaseDIAGOPEDeviceDataAlarms.SetValues(configuration.DeviceDataAlarms);
                    BaseDIAGOPEDeviceDataProcessedCleanup.SetValues(configuration.DeviceProcessedDataCleanup);
                    txtDeviceDataProcessedCleanupDays.Text = configuration.DeviceProcessedDataCleanupDays.ToString();
                    txtDeviceDataProcessedCleanupExportDays.Text = configuration.DeviceProcessedDataCleanupExportDays.ToString();

                    // Device Events
                    BaseDIAGOPEDeviceEventImport.SetValues(configuration.DeviceEventsImport);
                    BaseDIAGOPEDeviceEventProcessing.SetValues(configuration.DeviceEventsProcessing);
                    BaseDIAGOPEDeviceEventsCleanup.SetValues(configuration.DeviceEventsCleanup);
                    txtDeviceEventsCleanupDays.Text = configuration.DeviceEventsCleanupDays.ToString();
                    BaseDIAGOPEDeviceEventRejectVerification.SetValues(configuration.DeviceEventsRejectedVerification);

                    // Device Communications
                    BaseDIAGOPEDeviceCommunicationSequentialProcessing.SetValues(configuration.DeviceCommunicationSequentialProcessing);
                    txtDailyDeviceCommunicationStatisticsThresholdSequential.Text = configuration.DailyDeviceCommunicationStatisticsThresholdSequential.ToString();
                    BaseDIAGOPEDeviceCommunicationImportForProcessing.SetValues(configuration.DeviceCommunicationImportForProcessing);
                    BaseDIAGOPEDeviceCommunicationsImportForReporting.SetValues(configuration.DeviceCommunicationsImportForReporting);
                    BaseDIAGOPEDeviceCommunicationsAlarms.SetValues(configuration.DeviceCommunicationsAlarms);
                    BaseDailyDeviceCommunicationsStatistics.SetValues(configuration.DailyDeviceCommunicationsStatistics);
                    txtDailyDeviceCommunicationStatisticsThreshold.Text = configuration.DailyDeviceCommunicationStatisticsThreshold.ToString();
                    BaseDIAGOPEDeviceCommunicationsCleanup.SetValues(configuration.DeviceCommunicationsCleanup);
                    txtCommunicationCleanupThresholdDays.Text = configuration.DeviceCommunicationsCleanupThresholdDays.ToString();
                    BaseDIAGOPEDeviceCommunicationImportForProcessing.SetValues(configuration.DeviceCommunicationImportForProcessing);
                    BaseDIAGOPEElaborateTriggerDailyDeviceCommunication.SetValues(configuration.ElaborateTriggerDailyDeviceCommunication);
                    BaseExpectedDailyDeviceCommunications.SetValues(configuration.ExpectedDailyDeviceCommunications);
                    txtExpectedDailyDeviceCommunicationsDayToGenerate.Text = configuration.ExpectedDailyDeviceCommunicationsDayToGenerate.ToString();
                    BasePendingCommunicationTests.SetValues(configuration.PendingCommunicationTests);
                    txtPendingCommunicationTestsDaysThreshold.Text = configuration.PendingCommunicationTestsDaysThreshold.ToString();
                }

                ManageSequentialConfigurationActivation(nameof(BaseDIAGOPEDeviceDataSequentialProcessing), configuration.DeviceDataSequentialProcessing?.Enabled ?? false);
                ManageSequentialConfigurationActivation(nameof(BaseDIAGOPEDeviceCommunicationSequentialProcessing), configuration.DeviceCommunicationSequentialProcessing?.Enabled ?? false);
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        public string GetTaskResourceName(string taskName)
        {
            return GetLocalResourceObject(taskName).ToString();
        }

        private void ManageSequentialConfigurationActivation(string configurationTaskName, bool isSequentialEnabled)
        {
            if (configurationTaskName.IsNullOrEmpty())
                return;

            switch (configurationTaskName)
            {
                case nameof(BaseDIAGOPEDeviceDataSequentialProcessing):
                    //NameTaskDeviceDataImportForReporting.Visible = !isSequentialEnabled;
                    BaseDIAGOPEDeviceDataImportForReporting.Visible = !isSequentialEnabled;
                    IncludedSequentialDeviceDataImportForReporting.Visible = isSequentialEnabled;

                    //NameTaskDeviceDataPrepareExport.Visible = !isSequentialEnabled;
                    BaseDIAGOPEDeviceDataPrepareExport.Visible = !isSequentialEnabled;
                    IncludedSequentialDeviceDataPrepareExport.Visible = isSequentialEnabled;

                    //NameTaskDeviceDataAlarms.Visible = !isSequentialEnabled;
                    BaseDIAGOPEDeviceDataAlarms.Visible = !isSequentialEnabled;
                    IncludedSequentialDeviceDataAlarms.Visible = isSequentialEnabled;
                    break;
                case nameof(BaseDIAGOPEDeviceCommunicationSequentialProcessing):
                    //NameTaskDeviceCommunicationsImportForReporting.Visible = !isSequentialEnabled;
                    BaseDIAGOPEDeviceCommunicationsImportForReporting.Visible = !isSequentialEnabled;
                    IncludedSequentialDeviceCommunicationsImportForReporting.Visible = isSequentialEnabled;

                    //NameTaskDeviceCommunicationsAlarms.Visible = !isSequentialEnabled;
                    BaseDIAGOPEDeviceCommunicationsAlarms.Visible = !isSequentialEnabled;
                    IncludedSequentialDeviceCommunicationsAlarms.Visible = isSequentialEnabled;

                    //NameTaskDailyDeviceCommunicationsStatistics.Visible = !isSequentialEnabled;
                    BaseDailyDeviceCommunicationsStatistics.Visible = !isSequentialEnabled;
                    IncludedSequentialDeviceCommunicationsStatistics.Visible = isSequentialEnabled;
                    break;
                default:
                    break;
            }
        }
    }
}