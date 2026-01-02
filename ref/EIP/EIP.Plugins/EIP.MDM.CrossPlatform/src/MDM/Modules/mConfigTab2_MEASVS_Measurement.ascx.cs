using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Model.WebPage;
using Terranova.EIP.Plugin.MDM.App;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.Modules
{
    [ExcludeFromCodeCoverage]
    public partial class mConfigTab2_MEASVS_Measurement : UserControlBase, UserControlVirtualService
    {
        public string VirtualServiceName { get => MeasurementsVirtualServiceConfiguration.ServiceName; }
        public mConfigTab2 ParentControl { get; set; }

        protected void ChangeReadingSequentialProcessingStatus(object sequentialProcessingEnabled, EventArgs e)
        {
            if (sequentialProcessingEnabled is bool sequentialEnabled)
            {
                ManageSequentialConfigurationActivation(nameof(BaseReadingSequentialProcessing), sequentialEnabled);
            }
        }

        protected void ChangeLoadProfileSequentialProcessingStatus(object sequentialProcessingEnabled, EventArgs e)
        {
            if (sequentialProcessingEnabled is bool sequentialEnabled)
            {
                ManageSequentialConfigurationActivation(nameof(BaseLoadProfileSequentialProcessing), sequentialEnabled);
            }
        }

        public string Get()
        {
            try
            {
                var context = MdmApplication.Current.ContextFactory.Create(Terranova.EIP.Model.Common.EIPEnvironment.IDNs[0]);
                var configuration = new MeasurementsVirtualServiceConfiguration();

                configuration.ReadingSequentialProcessing = BaseReadingSequentialProcessing.GetValues();
                configuration.ReadingsImport = BaseMEASReadingsImport.GetValues();
                configuration.PerformPrevalidationReadingElaborated = BasePerformPrevalidationReadingElaborated.GetValues();
                configuration.PerformImportReadingElaborated = BasePerformImportReadingElaborated.GetValues();
                configuration.PerformExportReadingElaborated = BasePerformExportReadingElaborated.GetValues();
                configuration.PerformFinalizeReadingProcessedItems = BasePerformFinalizeProcessedItems.GetValues();
                configuration.PerformDeleteReadingProcessedItems = BasePerformDeleteProcessedItems.GetValues();
                configuration.PerfomCleanupReadingHistoryItems = BasePerfomCleanupReadingHistoryItems.GetValues();
                uint tempCleanupReadingHistoryDaysVal;
                configuration.ReadingHistoryCleanupDays = uint.TryParse(txtCleanupReadingHistoryDays.Text, out tempCleanupReadingHistoryDaysVal) ? tempCleanupReadingHistoryDaysVal : (uint?)null;

                configuration.LoadProfileSequentialProcessing = BaseLoadProfileSequentialProcessing.GetValues();
                configuration.InsertIntoQuarterHourLoadProfilesProcessingTable = BaseInsertIntoQuarterHourLoadProfilesProcessingTable.GetValues();
                configuration.QuarterHourLoadProfilesPrevalidation = BaseQuarterHourLoadProfilesPrevalidation.GetValues();
                configuration.ImportQuarterHourLoadProfileElaborated = BaseImportQuarterHourLoadProfileElaborated.GetValues();
                configuration.ExportQuarterHourLoadProfileElaborated = BaseExportQuarterHourLoadProfileElaborated.GetValues();

                configuration.FinalizeQuarterHourLoadProfileProcessedItems = BaseFinalizeQuarterHourLoadProfileProcessedItems.GetValues();
                configuration.DeleteQuarterHourLoadProfileProcessedItems = BaseDeleteQuarterHourLoadProfileProcessedItems.GetValues();
                configuration.CleanupQuarterHourLoadProfileHistory = BaseCleanupQuarterHourLoadProfileHistory.GetValues();

                configuration.RejectedDataVerification = BaseTaskRejectedDataVerification.GetValues();

                int tempValCutOff;
                configuration.QuarterHourLoadProfilesCutOff = int.TryParse(txtQuarterHourLoadProfilesCutOff.Text, out tempValCutOff) ? tempValCutOff : (int?)null;
                uint tempValCleanup;
                configuration.QuarterHourLoadProfileCleanupDays = uint.TryParse(txtCleanupQuarterHourLoadProfileHistoryDays.Text, out tempValCleanup) ? tempValCleanup : (uint?)null;

                uint tempDataExportSendQuarterHourLoadProfileToErpMonthsBackward;
                configuration.DataExportSendQuarterHourLoadProfileToErpMonthsBackward = uint.TryParse(txtDataExportSendQuarterHourLoadProfileToErpMonthsBackward.Text, out tempDataExportSendQuarterHourLoadProfileToErpMonthsBackward) ? tempDataExportSendQuarterHourLoadProfileToErpMonthsBackward : (uint?)null;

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
                BaseReadingSequentialProcessing.Reset();
                BaseMEASReadingsImport.Reset();
                BasePerformPrevalidationReadingElaborated.Reset();
                BasePerformImportReadingElaborated.Reset();
                BasePerformExportReadingElaborated.Reset();
                BasePerformFinalizeProcessedItems.Reset();
                BasePerformDeleteProcessedItems.Reset();
                BasePerfomCleanupReadingHistoryItems.Reset();

                BaseLoadProfileSequentialProcessing.Reset();
                BaseInsertIntoQuarterHourLoadProfilesProcessingTable.Reset();
                BaseQuarterHourLoadProfilesPrevalidation.Reset();
                BaseImportQuarterHourLoadProfileElaborated.Reset();
                BaseExportQuarterHourLoadProfileElaborated.Reset();
                BaseFinalizeQuarterHourLoadProfileProcessedItems.Reset();
                BaseDeleteQuarterHourLoadProfileProcessedItems.Reset();
                BaseCleanupQuarterHourLoadProfileHistory.Reset();

                BaseTaskRejectedDataVerification.Reset();

                lblQuarterHourLoadProfilesCutOffDefault.Text = "";
                var parsed = ParentControl.ParseConfigurationOrDefault<MeasurementsVirtualServiceConfiguration>(configurationAsJson);
                var configuration = parsed.Item1;
                var isDefault = parsed.Item2;
                if (!isDefault)
                {
                    var defaultConf = (MeasurementsVirtualServiceConfiguration)configuration.GetDefault();
                    BaseReadingSequentialProcessing.SetConfigureDefault(defaultConf.ReadingSequentialProcessing);
                    BaseMEASReadingsImport.SetConfigureDefault(defaultConf.ReadingsImport);
                    BasePerformPrevalidationReadingElaborated.SetConfigureDefault(defaultConf.PerformPrevalidationReadingElaborated);
                    BasePerformImportReadingElaborated.SetConfigureDefault(defaultConf.PerformImportReadingElaborated);
                    BasePerformExportReadingElaborated.SetConfigureDefault(defaultConf.PerformExportReadingElaborated);
                    BasePerformFinalizeProcessedItems.SetConfigureDefault(defaultConf.PerformFinalizeReadingProcessedItems);
                    BasePerformDeleteProcessedItems.SetConfigureDefault(defaultConf.PerformDeleteReadingProcessedItems);
                    BasePerfomCleanupReadingHistoryItems.SetConfigureDefault(defaultConf.PerfomCleanupReadingHistoryItems);
                    lblCleanupReadingHistoryDays.Text = " (default: " + defaultConf.ReadingHistoryCleanupDays.ToString() + ")";

                    BaseLoadProfileSequentialProcessing.SetConfigureDefault(defaultConf.LoadProfileSequentialProcessing);
                    BaseInsertIntoQuarterHourLoadProfilesProcessingTable.SetConfigureDefault(defaultConf.InsertIntoQuarterHourLoadProfilesProcessingTable);
                    BaseQuarterHourLoadProfilesPrevalidation.SetConfigureDefault(defaultConf.QuarterHourLoadProfilesPrevalidation);
                    BaseImportQuarterHourLoadProfileElaborated.SetConfigureDefault(defaultConf.ImportQuarterHourLoadProfileElaborated);
                    BaseExportQuarterHourLoadProfileElaborated.SetConfigureDefault(defaultConf.ExportQuarterHourLoadProfileElaborated);
                    BaseFinalizeQuarterHourLoadProfileProcessedItems.SetConfigureDefault(defaultConf.FinalizeQuarterHourLoadProfileProcessedItems);
                    BaseDeleteQuarterHourLoadProfileProcessedItems.SetConfigureDefault(defaultConf.DeleteQuarterHourLoadProfileProcessedItems);
                    BaseCleanupQuarterHourLoadProfileHistory.SetConfigureDefault(defaultConf.CleanupQuarterHourLoadProfileHistory);

                    BaseTaskRejectedDataVerification.SetConfigureDefault(defaultConf.RejectedDataVerification);

                    lblQuarterHourLoadProfilesCutOffDefault.Text = " (default: " + defaultConf.QuarterHourLoadProfilesCutOff.ToString() + ")";
                    lblDataExportSendQuarterHourLoadProfileToErpMonthsBackward.Text = " (default: " + defaultConf.DataExportSendQuarterHourLoadProfileToErpMonthsBackward.ToString() + ")";
                    lblCleanupQuarterHourLoadProfileHistoryDays.Text = " (default: " + defaultConf.QuarterHourLoadProfileCleanupDays.ToString() + ")";
                }
                if (configuration != null)
                {
                    BaseReadingSequentialProcessing.SetValues(configuration.ReadingSequentialProcessing);
                    BaseMEASReadingsImport.SetValues(configuration.ReadingsImport);
                    BasePerformPrevalidationReadingElaborated.SetValues(configuration.PerformPrevalidationReadingElaborated);
                    BasePerformImportReadingElaborated.SetValues(configuration.PerformImportReadingElaborated);
                    BasePerformExportReadingElaborated.SetValues(configuration.PerformExportReadingElaborated);
                    BasePerformFinalizeProcessedItems.SetValues(configuration.PerformFinalizeReadingProcessedItems);
                    BasePerformDeleteProcessedItems.SetValues(configuration.PerformDeleteReadingProcessedItems);
                    BasePerfomCleanupReadingHistoryItems.SetValues(configuration.PerfomCleanupReadingHistoryItems);
                    txtCleanupReadingHistoryDays.Text = configuration.ReadingHistoryCleanupDays.ToString();

                    BaseLoadProfileSequentialProcessing.SetValues(configuration.LoadProfileSequentialProcessing);
                    BaseInsertIntoQuarterHourLoadProfilesProcessingTable.SetValues(configuration.InsertIntoQuarterHourLoadProfilesProcessingTable);
                    BaseQuarterHourLoadProfilesPrevalidation.SetValues(configuration.QuarterHourLoadProfilesPrevalidation);
                    BaseImportQuarterHourLoadProfileElaborated.SetValues(configuration.ImportQuarterHourLoadProfileElaborated);
                    BaseExportQuarterHourLoadProfileElaborated.SetValues(configuration.ExportQuarterHourLoadProfileElaborated);
                    BaseFinalizeQuarterHourLoadProfileProcessedItems.SetValues(configuration.FinalizeQuarterHourLoadProfileProcessedItems);
                    BaseDeleteQuarterHourLoadProfileProcessedItems.SetValues(configuration.DeleteQuarterHourLoadProfileProcessedItems);
                    BaseCleanupQuarterHourLoadProfileHistory.SetValues(configuration.CleanupQuarterHourLoadProfileHistory);

                    BaseTaskRejectedDataVerification.SetValues(configuration.RejectedDataVerification);

                    txtQuarterHourLoadProfilesCutOff.Text = configuration.QuarterHourLoadProfilesCutOff.ToString();

                    txtDataExportSendQuarterHourLoadProfileToErpMonthsBackward.Text = configuration.DataExportSendQuarterHourLoadProfileToErpMonthsBackward.ToString();

                    txtCleanupQuarterHourLoadProfileHistoryDays.Text = configuration.QuarterHourLoadProfileCleanupDays.ToString();
                }

                ManageSequentialConfigurationActivation(nameof(BaseReadingSequentialProcessing), configuration.ReadingSequentialProcessing?.Enabled ?? false);
                ManageSequentialConfigurationActivation(nameof(BaseLoadProfileSequentialProcessing), configuration.LoadProfileSequentialProcessing?.Enabled ?? false);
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
                case nameof(BaseReadingSequentialProcessing):
                    BasePerformPrevalidationReadingElaborated.Visible = !isSequentialEnabled;
                    IncludedSequentialPrevalidationReading.Visible = isSequentialEnabled;

                    BasePerformImportReadingElaborated.Visible = !isSequentialEnabled;
                    IncludedSequentialImportReading.Visible = isSequentialEnabled;

                    BasePerformExportReadingElaborated.Visible = !isSequentialEnabled;
                    IncludedSequentialExportReading.Visible = isSequentialEnabled;

                    BasePerformFinalizeProcessedItems.Visible = !isSequentialEnabled;
                    IncludedSequentialFinalizeProcessedReading.Visible = isSequentialEnabled;

                    BasePerformDeleteProcessedItems.Visible = !isSequentialEnabled;
                    IncludedSequentialDeleteProcessedReading.Visible = isSequentialEnabled;
                    break;
                case nameof(BaseLoadProfileSequentialProcessing):
                    BaseQuarterHourLoadProfilesPrevalidation.Visible = !isSequentialEnabled;
                    IncludedSequentialLoadProfilePrevalidation.Visible = isSequentialEnabled;

                    BaseImportQuarterHourLoadProfileElaborated.Visible = !isSequentialEnabled;
                    IncludedSequentialLoadProfileImport.Visible = isSequentialEnabled;

                    BaseExportQuarterHourLoadProfileElaborated.Visible = !isSequentialEnabled;
                    IncludedSequentialLoadProfileExport.Visible = isSequentialEnabled;

                    BaseFinalizeQuarterHourLoadProfileProcessedItems.Visible = !isSequentialEnabled;
                    IncludedSequentialLoadProfileFinalize.Visible = isSequentialEnabled;

                    BaseDeleteQuarterHourLoadProfileProcessedItems.Visible = !isSequentialEnabled;
                    IncludedSequentialLoadProfileDelete.Visible = isSequentialEnabled;
                    break;
                default:
                    break;
            }
        }
    }
}