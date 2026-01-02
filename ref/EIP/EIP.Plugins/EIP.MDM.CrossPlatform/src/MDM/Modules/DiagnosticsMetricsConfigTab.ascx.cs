using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Web.UI.WebControls;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Diagnostics;
using Terranova.EIP.Controls.Server;
using Terranova.EIP.Model.BusinessLogic;
using Terranova.EIP.Model.WebPage;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.MdmSettings;
using Terranova.EIP.Plugin.MDM.App;
using Terranova.WebApi.Query.V1;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.Modules
{
    [ExcludeFromCodeCoverage]
    public partial class DiagnosticsMetricsConfigTab : UserControlBase
    {
        private const uint DefaultOpenTelemetryPeriodMilliseconds = 60000;
        private const uint MinimumOpenTelemetryPeriodMilliseconds = 1000;
        private const uint DefaultOpenTelemetryTimeoutMilliseconds = 10000;
        private const uint MinimumOpenTelemetryTimeoutMilliseconds = 5000;

        private static string NoCustomConfiguration = "Nessuna configurazione custom";

        public static uint CustomConfigurationsNumber => _customConfigurationsNumber;
        private static uint _customConfigurationsNumber;

        public override void Inizialize()
        {
            try
            {
                InitializeDefaults();
                LoadDiagnosticParameters();
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        private void LoadDiagnosticParameters()
        {
            try
            {
                var context = MdmApplication.Current.ContextFactory.Create(Terranova.EIP.Model.Common.EIPEnvironment.IDNs[0]);

                using (var uow = DependencyResolverV1.GetMdmSettingUnitOfWorkV1UnitOfWork(context))
                {
                    var serverName = ddlServers.SelectedValue;
                    var settings = uow.Framework.LoadMetricsSettings(serverName);

                    btnReset.Visible = serverName != MdmConstants.AllHostsId;

                    if (settings != null)
                    {
                        ckProcessingAndExportEnabled.Checked = settings.ProcessingAndExportEnabled;

                        panelMetricsSettings.Enabled = settings.ProcessingAndExportEnabled;

                        ckEnelLoadProfileAcquiredMessagesMetricEnabled.Checked = settings.EnelMeterLoadProfileAcquiredMessagesMetricEnabled;
                        ckEnelInsertedLoadProfilesMetricEnabled.Checked = settings.EnelMeterLoadProfileInsertedItemsMetricEnabled;
                        ckMCDMProcessedLoadProfilesMetricEnabled.Checked = settings.McdmLoadProfileProcessedItemsMetricEnabled;
                        ckGMELoadProfileAcquiredMessagesMetricEnabled.Checked = settings.GMELoadProfileAcquiredMessagesMetricEnabled;
                        ckGMELoadProfileInsertedMessagesMetricEnabled.Checked = settings.GMELoadProfileInsertedItemsMetricEnabled;

                        ckReadingAcquiredMessagesMetricEnabled.Checked = settings.EnelMeterReadingAcquiredMessagesMetricEnabled;
                        ckReadingInsertedItemsMetricEnabled.Checked = settings.EnelMeterReadingInsertedItemsMetricEnabled;
                        ckReadingProcessedItemsMetricEnabled.Checked = settings.McdmReadingProcessedItemsMetricEnabled;
                        ckGMEReadingAcquiredMessagesMetricEnabled.Checked = settings.GMEReadingAcquiredMessagesMetricEnabled;
                        ckGMEReadingInsertedMessagesMetricEnabled.Checked = settings.GMEReadingInsertedItemsMetricEnabled;

                        ckWorkOrderSentRequestsMetricEnabled.Checked = settings.EnelMeterCmoSentRequestMessagesMetricEnabled;
                        ckWorkOrderReceivedResponsesMetricEnabled.Checked = settings.EnelMeterCmoAcquiredResponseMessagesMetricEnabled;
                        ckWorkOrderReceivedPublishesMetricEnabled.Checked = settings.EnelMeterCmoAcquiredPublishMessagesMetricEnabled;
                        ckWorkOrderSentItemsMetricEnabled.Checked = settings.MdmwCmoSentItemsMetricEnabled;

                        txtOpenTelemetryEndpoint.Text = settings.ExportSettings.Endpoint?.ToString();
                        txtOpenTelemetryPeriodMs.Text = settings.ExportSettings.PeriodMilliseconds.ToString();
                        txtOpenTelemetryTimeoutMs.Text = settings.ExportSettings.TimeoutMilliseconds.ToString();

                        ListItem selectedCompany = null;
                        if (settings.MetricsDefaultIDN != null)
                        {
                            selectedCompany = ddlCompanies.Items?.FindByValue(settings.MetricsDefaultIDN);
                        }
                        if (selectedCompany == null)
                        {
                            ddlCompanies.SelectedIndex = 0;
                        } 
                        else
                        {
                            ddlCompanies.SelectedIndex = ddlCompanies.Items.IndexOf(selectedCompany);
                        }

                        switch (settings.ExportSettings.Protocol)
                        {
                            case TrnMetricsProtocol.Grpc:
                                ddlOpenTelemetryProtocol.SelectedValue = MdmConstants.MetricsProtocolGRPC;
                                break;
                            case TrnMetricsProtocol.ProtocolBuffer:
                                ddlOpenTelemetryProtocol.SelectedValue = MdmConstants.MetricsProtocolBuffer;
                                break;
                            default:
                                ddlOpenTelemetryProtocol.SelectedValue = MdmConstants.MetricsProtocolGRPC;
                                break;
                        }

                        var customConfigurationServerIds = uow.Framework.GetCustomMetricsConfigurationServers();
                        SetCustomConfigurationsNumber(customConfigurationServerIds);
                    }
                    else
                    {
                        ckProcessingAndExportEnabled.Checked = false;
                        panelMetricsSettings.Enabled = false;

                        SetCustomConfigurationsNumber(null);
                    }
                }
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                APS.MBox.ShowError(PluginSettings.TAMMPluginCode, $"Cannot load diagnostic settings: {ex.Message}");
            }
        }

        private void InitializeDefaults()
        {
            ckProcessingAndExportEnabled.Checked = false;
            ckEnelLoadProfileAcquiredMessagesMetricEnabled.Checked = false;
            ckEnelInsertedLoadProfilesMetricEnabled.Checked = false;
            ckMCDMProcessedLoadProfilesMetricEnabled.Checked = false;
            ckGMELoadProfileAcquiredMessagesMetricEnabled.Checked = false;
            ckGMELoadProfileInsertedMessagesMetricEnabled.Checked = false;

            ckReadingAcquiredMessagesMetricEnabled.Checked = false;
            ckReadingInsertedItemsMetricEnabled.Checked = false;
            ckReadingProcessedItemsMetricEnabled.Checked = false;
            ckGMEReadingAcquiredMessagesMetricEnabled.Checked = false;
            ckGMEReadingInsertedMessagesMetricEnabled.Checked = false;

            ckWorkOrderSentRequestsMetricEnabled.Checked = false;
            ckWorkOrderReceivedResponsesMetricEnabled.Checked = false;
            ckWorkOrderReceivedPublishesMetricEnabled.Checked = false;
            ckWorkOrderSentItemsMetricEnabled.Checked = false;

            txtOpenTelemetryEndpoint.Text = string.Empty;
            txtOpenTelemetryPeriodMs.Text = DefaultOpenTelemetryPeriodMilliseconds.ToString();
            txtOpenTelemetryTimeoutMs.Text = DefaultOpenTelemetryTimeoutMilliseconds.ToString();

            LoadDropdowns();
        }

        private void SetCustomConfigurationsNumber(List<string> customConfigurationServerIds)
        {
            if (customConfigurationServerIds != null)
            {
                _customConfigurationsNumber = (uint)customConfigurationServerIds.Count();
                if (_customConfigurationsNumber == 0)
                    lblCustomConfigsList.Text = NoCustomConfiguration;
                else
                {
                    var lserver = new lServer(APS.DP);
                    var servers = lserver.Load().Where(tt => tt.ComponentType == Model.ORMapping.MachineComponentType.Core).ToList();

                    var serverNames = customConfigurationServerIds.Select(configId =>
                    {
                        var configIdValue = configId.TryParseAsInt();
                        if (configIdValue == null)
                            return null;

                        return servers.FirstOrDefault(server => server.UniqueID == configIdValue)?.Name;
                    }).Where(name => name != null && name != string.Empty);

                    lblCustomConfigsList.Text = serverNames.SafeJoin(", ");
                }
            }
            else
            {
                _customConfigurationsNumber = 0;
                lblCustomConfigsList.Text = NoCustomConfiguration;
            }
        }

        private void LoadDropdowns()
        {
            var lserver = new lServer(APS.DP);
            var servers = lserver.Load().Where(tt => tt.ComponentType == Model.ORMapping.MachineComponentType.Core).ToList();

            ddlServers.Items.Clear();
            ddlServers.DataTextField = "name";
            ddlServers.DataValueField = "UniqueID";
            ddlServers.DataSource = servers;
            ddlServers.DataBind();
            ddlServers.Items.Insert(0, new ListItem("Default", MdmConstants.AllHostsId));
            ddlServers.SelectedIndex = 0;

            ddlOpenTelemetryProtocol.Items.Clear();
            ddlOpenTelemetryProtocol.DataSource = new List<string>() { MdmConstants.MetricsProtocolGRPC, MdmConstants.MetricsProtocolBuffer };
            ddlOpenTelemetryProtocol.DataBind();
            ddlOpenTelemetryProtocol.SelectedIndex = 0;

            LoadDropdownCompanies(ddlCompanies);
        }

        private void LoadDropdownCompanies(EIPDropDownList ddl)
        {
            var context = MdmApplication.Current.ContextFactory.Create(Terranova.EIP.Model.Common.EIPEnvironment.IDNs[0]);

            using (var uowCompany = DependencyResolverV1.GetCompanyV1UnitOfWork(context))
            {
                List<CompanyV1> companyItems = uowCompany.CompanyV1Service.Search(false, new CompanyV1Filters(), new TrnSearchSettingsV1());

                ddl.Items.Clear();
                ddl.DataTextField = "Description";
                ddl.DataValueField = "InternalId";
                ddl.DataSource = companyItems;
                ddl.DataBind();
                ddl.Items.Insert(0, new ListItem("Seleziona", string.Empty));
                ddl.SelectedIndex = 0;
            }
        }

        protected void ProcessingAndExportEnabled_Changed(object sender, EventArgs e)
        {
            try
            {
                panelMetricsSettings.Enabled = ckProcessingAndExportEnabled.Checked;
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                APS.MBox.ShowError(PluginSettings.TAMMPluginCode, ex.Message);
            }
        }

        protected void ddlServers_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                LoadDiagnosticParameters();
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                APS.MBox.ShowError(PluginSettings.TAMMPluginCode, ex.Message);
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                Validate();

                var context = MdmApplication.Current.ContextFactory.Create(Terranova.EIP.Model.Common.EIPEnvironment.IDNs[0]);

                using (var uow = DependencyResolverV1.GetMdmSettingUnitOfWorkV1UnitOfWork(context))
                {
                    CreateOpenTelemetrySetting(uow);

                    var customConfigurationServerIds = uow.Framework.GetCustomMetricsConfigurationServers();
                    SetCustomConfigurationsNumber(customConfigurationServerIds);
                }

                var applyDelay = MdmCoreOperationsVirtualServiceConfiguration.DefaultReloadPluginConfigurationDelay;

                APS.MBox.ShowValid(PluginSettings.TAMMPluginCode, $"Data successfully saved. Changes will be active within {applyDelay} seconds if the MDM Core Virtual Service is enabled, otherwise you need to restart the plugin manually.");
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                APS.MBox.ShowError(PluginSettings.TAMMPluginCode, ex.Message);
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            try
            {
                var context = MdmApplication.Current.ContextFactory.Create(Terranova.EIP.Model.Common.EIPEnvironment.IDNs[0]);

                using (var uow = DependencyResolverV1.GetMdmSettingUnitOfWorkV1UnitOfWork(context))
                {
                    var serverName = ddlServers.SelectedValue;
                    uow.Framework.ResetMetricsSettings(serverName);

                    LoadDiagnosticParameters();

                    var customConfigurationServerIds = uow.Framework.GetCustomMetricsConfigurationServers();
                    SetCustomConfigurationsNumber(customConfigurationServerIds);
                }

                var applyDelay = MdmCoreOperationsVirtualServiceConfiguration.DefaultReloadPluginConfigurationDelay;

                APS.MBox.ShowValid(PluginSettings.TAMMPluginCode, $"Data successfully saved. Changes will be active within {applyDelay} seconds if the MDM Core Virtual Service is enabled, otherwise you need to restart the plugin manually.");
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                APS.MBox.ShowError(PluginSettings.TAMMPluginCode, ex.Message);
            }
        }

        protected void btnTest_Click(object sender, EventArgs e)
        {
            try
            {
                var context = MdmApplication.Current.ContextFactory.Create(Terranova.EIP.Model.Common.EIPEnvironment.IDNs[0]);

                throw new Exception("TODO");

                //APS.MBox.ShowValid(PluginSettings.TAMMPluginCode, "Open Telemetry test successfully completed");
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                APS.MBox.ShowError(PluginSettings.TAMMPluginCode, ex.Message);
            }
        }

        private void CreateOpenTelemetrySetting(IMdmSettingV1UnitOfWork uow)
        {
            var metricsSettings = new MdmMetricsSettings();

            metricsSettings.ServiceName = MdmConstants.MetricsMdmServiceName;
            metricsSettings.ServiceVersion = MdmConstants.MetricsMdmServiceVersion1;
            metricsSettings.ProcessingAndExportEnabled = ckProcessingAndExportEnabled.Checked;

            metricsSettings.EnelMeterLoadProfileAcquiredMessagesMetricEnabled = ckEnelLoadProfileAcquiredMessagesMetricEnabled.Checked;
            metricsSettings.EnelMeterLoadProfileInsertedItemsMetricEnabled = ckEnelInsertedLoadProfilesMetricEnabled.Checked;
            metricsSettings.McdmLoadProfileProcessedItemsMetricEnabled = ckMCDMProcessedLoadProfilesMetricEnabled.Checked;
            metricsSettings.GMELoadProfileAcquiredMessagesMetricEnabled = ckGMELoadProfileAcquiredMessagesMetricEnabled.Checked;
            metricsSettings.GMELoadProfileInsertedItemsMetricEnabled = ckGMELoadProfileInsertedMessagesMetricEnabled.Checked;

            metricsSettings.EnelMeterReadingAcquiredMessagesMetricEnabled = ckReadingAcquiredMessagesMetricEnabled.Checked;
            metricsSettings.EnelMeterReadingInsertedItemsMetricEnabled = ckReadingInsertedItemsMetricEnabled.Checked;
            metricsSettings.McdmReadingProcessedItemsMetricEnabled = ckReadingProcessedItemsMetricEnabled.Checked;
            metricsSettings.GMEReadingAcquiredMessagesMetricEnabled = ckGMEReadingAcquiredMessagesMetricEnabled.Checked;
            metricsSettings.GMEReadingInsertedItemsMetricEnabled = ckGMEReadingInsertedMessagesMetricEnabled.Checked;

            metricsSettings.EnelMeterCmoSentRequestMessagesMetricEnabled = ckWorkOrderSentRequestsMetricEnabled.Checked;
            metricsSettings.EnelMeterCmoAcquiredResponseMessagesMetricEnabled = ckWorkOrderReceivedResponsesMetricEnabled.Checked;
            metricsSettings.EnelMeterCmoAcquiredPublishMessagesMetricEnabled = ckWorkOrderReceivedPublishesMetricEnabled.Checked;
            metricsSettings.MdmwCmoSentItemsMetricEnabled = ckWorkOrderSentItemsMetricEnabled.Checked;

            metricsSettings.ExportSettings.Endpoint = new Uri(txtOpenTelemetryEndpoint.Text);

            switch (ddlOpenTelemetryProtocol.SelectedValue)
            {
                case MdmConstants.MetricsProtocolGRPC:
                    metricsSettings.ExportSettings.Protocol = TrnMetricsProtocol.Grpc;
                    break;
                case MdmConstants.MetricsProtocolBuffer:
                    metricsSettings.ExportSettings.Protocol = TrnMetricsProtocol.ProtocolBuffer;
                    break;
                default:
                    metricsSettings.ExportSettings.Protocol = TrnMetricsProtocol.Grpc;
                    break;
            }

            metricsSettings.ExportSettings.PeriodMilliseconds = int.Parse(txtOpenTelemetryPeriodMs.Text);

            metricsSettings.ExportSettings.TimeoutMilliseconds = int.Parse(txtOpenTelemetryTimeoutMs.Text);

            metricsSettings.MetricsDefaultIDN = ddlCompanies.SelectedValue;

            var serverName = ddlServers.SelectedValue;
            uow.Framework.SaveMetricsSettings(metricsSettings, serverName);
        }

        private void Validate()
        {
            if (ckProcessingAndExportEnabled.Checked)
            {
                if (!ckEnelLoadProfileAcquiredMessagesMetricEnabled.Checked && 
                    !ckEnelInsertedLoadProfilesMetricEnabled.Checked && 
                    !ckMCDMProcessedLoadProfilesMetricEnabled.Checked &&
                    !ckGMELoadProfileAcquiredMessagesMetricEnabled.Checked &&
                    !ckGMELoadProfileInsertedMessagesMetricEnabled.Checked &&
                    !ckReadingAcquiredMessagesMetricEnabled.Checked &&
                    !ckReadingInsertedItemsMetricEnabled.Checked &&
                    !ckReadingProcessedItemsMetricEnabled.Checked &&
                    !ckGMEReadingAcquiredMessagesMetricEnabled.Checked &&
                    !ckGMEReadingInsertedMessagesMetricEnabled.Checked &&
                    !ckWorkOrderSentRequestsMetricEnabled.Checked &&
                    !ckWorkOrderReceivedResponsesMetricEnabled.Checked &&
                    !ckWorkOrderReceivedPublishesMetricEnabled.Checked &&
                    !ckWorkOrderSentItemsMetricEnabled.Checked)
                    throw new TrnValidationException("Processing enabled with no metric selected");

                if (txtOpenTelemetryEndpoint.Text.IsNullOrWhiteSpace())
                    throw new TrnValidationException("Endpoint not specified");

                if (!ValidateUrl(txtOpenTelemetryEndpoint.Text))
                    throw new TrnValidationException("Invalid EndPoint");

                if (!int.TryParse(txtOpenTelemetryPeriodMs.Text, out int openTelemetryPeriod))
                    throw new TrnValidationException("Interval not specified");

                if (openTelemetryPeriod < MinimumOpenTelemetryPeriodMilliseconds)
                    throw new TrnValidationException($"Interval must be greater than or equal to {MinimumOpenTelemetryPeriodMilliseconds}");

                if (txtOpenTelemetryTimeoutMs.IsNullOrWhiteSpace())
                    throw new TrnValidationException("Timeout not specified");

                if (!int.TryParse(txtOpenTelemetryTimeoutMs.Text, out int openTelemetryTimeoutMs))
                    throw new TrnValidationException("Timeout not specified");

                if (openTelemetryTimeoutMs < MinimumOpenTelemetryTimeoutMilliseconds)
                    throw new TrnValidationException($"Timeout must be greater than or equal to {MinimumOpenTelemetryTimeoutMilliseconds}");
            }
        }

        private bool ValidateUrl(string url)
        {
            if (Uri.TryCreate(url, UriKind.Absolute, out Uri validatedUri))
            {
                return (validatedUri.Scheme == Uri.UriSchemeHttp || validatedUri.Scheme == Uri.UriSchemeHttps);
            }
            return false;
        }
    }
}