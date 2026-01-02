using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Web.UI.WebControls;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Model.BusinessLogic;
using Terranova.EIP.Model.WebPage;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.MdmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues;
using Terranova.EIP.Plugin.MDM.App;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualService.HealthItemVirtualService;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.Modules
{
    [ExcludeFromCodeCoverage]
    public partial class mConfigTab2 : UserControlBase
    {
        private static string NoCustomConfiguration = "Nessuna configurazione custom";

        private readonly Lazy<Dictionary<string, UserControlVirtualService>> _configurations;
        private Dictionary<string, UserControlVirtualService> Configurations => _configurations.Value;

        public static uint CustomConfigurationsNumber => _customConfigurationsNumber;
        private static uint _customConfigurationsNumber;

        public mConfigTab2()
        {
            _configurations = new Lazy<Dictionary<string, UserControlVirtualService>>(() =>
            {
                var configurations = new Dictionary<string, UserControlVirtualService>();

                void register(UserControlVirtualService uc)
                {
                    uc.ParentControl = this;
                    configurations.Add(uc.VirtualServiceName, uc);
                }

                register(USMEASVS);     // "Measurements (MEASVS)"
                register(USMASOPEVS);   // "Massive Operation (MASOPEVS)"
                register(USMCDOPEVS);   // "SupplyPointDataOperation (MCDOPEVS)"
                register(USDIAGOPVS);   // "Device Diagnostic (DIAGOPVS)"
                register(USCOREVS);     // "Trigger Management (COREVS)"
                register(USRETIAMVS);   // "TAMM Proxy (RETIAMVS)"
                register(USHESMGTVS);   // "Terranova Hes(SAC) Integration (HESMGTVS)"
                register(USMSFMGTVS);   // "Masterfiles Management (MSFMGTVS)"
                register(USTMOBVS);     // "TAMM Mobile (TMOBVS)"
                register(USRETIEVS);    // "Reti Energia (RETIEVS)"
                register(USTLMNGVS);    // "Telemanagement (TLMNGVS)"
                register(ALARMSVS);     // "Alarms (ALARMSVS)"
                register(USATLMFCVS);   // "Atlantica Mastefiles Commands (ATLMFCVS)"
                register(QUEUEVS);      // "Queues management (QUEUEVS)"
                register(USZECMFCVS);   // "Zecca Mastefiles Commands (ZECMFCVS)"
                register(USIBMMFCVS);   // "IBM Mastefiles Commands (IBMMFCVS)"

                return configurations;
            });
        }

        protected void Page_Init(object sender, EventArgs e)
        {
        }

        public override void Inizialize()
        {
            try
            {
                HideAll();
                LoadDropdown();
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        private void LoadDropdown()
        {
            var lserver = new lServer(APS.DP);
            var servers = lserver.Load().Where(tt => tt.ComponentType == Model.ORMapping.MachineComponentType.Core).ToList();

            ddlServices.Items.Clear();

            ddlServices.Items.Insert(0, new ListItem(Terranova.EIP.Plugin.MDM.GlobalResources.VirtualServices.ResourceManager.GetObject(VirtualServicesKeys.SwMassiveOperationVirtualServiceConfiguration.ServiceName).ToString(), VirtualServicesKeys.SwMassiveOperationVirtualServiceConfiguration.ServiceName));
            ddlServices.Items.Insert(0, new ListItem(Terranova.EIP.Plugin.MDM.GlobalResources.VirtualServices.ResourceManager.GetObject(VirtualServicesKeys.McdmIntegrationVirtualServiceConfiguration.ServiceName).ToString(), VirtualServicesKeys.McdmIntegrationVirtualServiceConfiguration.ServiceName));
            ddlServices.Items.Insert(0, new ListItem(Terranova.EIP.Plugin.MDM.GlobalResources.VirtualServices.ResourceManager.GetObject(VirtualServicesKeys.DeviceDiagnosticVirtualServiceConfiguration.ServiceName).ToString(), VirtualServicesKeys.DeviceDiagnosticVirtualServiceConfiguration.ServiceName));
            ddlServices.Items.Insert(0, new ListItem(Terranova.EIP.Plugin.MDM.GlobalResources.VirtualServices.ResourceManager.GetObject(VirtualServicesKeys.MdmCoreOperationsVirtualServiceConfiguration.ServiceName).ToString(), VirtualServicesKeys.MdmCoreOperationsVirtualServiceConfiguration.ServiceName));

            ddlServices.Items.Insert(0, new ListItem(Terranova.EIP.Plugin.MDM.GlobalResources.VirtualServices.ResourceManager.GetObject(VirtualServicesKeys.TerranovaRetiAMMVirtualServiceConfiguration.ServiceName).ToString(), VirtualServicesKeys.TerranovaRetiAMMVirtualServiceConfiguration.ServiceName));

            ddlServices.Items.Insert(0, new ListItem(Terranova.EIP.Plugin.MDM.GlobalResources.VirtualServices.ResourceManager.GetObject(VirtualServicesKeys.TerranovaHesIntegrationVirtualServiceConfiguration.ServiceName).ToString(), VirtualServicesKeys.TerranovaHesIntegrationVirtualServiceConfiguration.ServiceName));
            ddlServices.Items.Insert(0, new ListItem(Terranova.EIP.Plugin.MDM.GlobalResources.VirtualServices.ResourceManager.GetObject(VirtualServicesKeys.MasterfilesManagementVirtualServiceConfiguration.ServiceName).ToString(), VirtualServicesKeys.MasterfilesManagementVirtualServiceConfiguration.ServiceName));
            ddlServices.Items.Insert(0, new ListItem(Terranova.EIP.Plugin.MDM.GlobalResources.VirtualServices.ResourceManager.GetObject(VirtualServicesKeys.MeasurementsVirtualServiceConfiguration.ServiceName).ToString(), VirtualServicesKeys.MeasurementsVirtualServiceConfiguration.ServiceName));
            ddlServices.Items.Insert(0, new ListItem(Terranova.EIP.Plugin.MDM.GlobalResources.VirtualServices.ResourceManager.GetObject(VirtualServicesKeys.TammMobileVirtualServiceConfiguration.ServiceName).ToString(), VirtualServicesKeys.TammMobileVirtualServiceConfiguration.ServiceName));
            ddlServices.Items.Insert(0, new ListItem(Terranova.EIP.Plugin.MDM.GlobalResources.VirtualServices.ResourceManager.GetObject(VirtualServicesKeys.RetiEnergiaVirtualServiceConfiguration.ServiceName).ToString(), VirtualServicesKeys.RetiEnergiaVirtualServiceConfiguration.ServiceName));
            ddlServices.Items.Insert(0, new ListItem(Terranova.EIP.Plugin.MDM.GlobalResources.VirtualServices.ResourceManager.GetObject(VirtualServicesKeys.TelemanagementVirtualServiceConfiguration.ServiceName).ToString(), VirtualServicesKeys.TelemanagementVirtualServiceConfiguration.ServiceName));
            ddlServices.Items.Insert(0, new ListItem(Terranova.EIP.Plugin.MDM.GlobalResources.VirtualServices.ResourceManager.GetObject(VirtualServicesKeys.AlarmsVirtualServiceConfiguration.ServiceName).ToString(), VirtualServicesKeys.AlarmsVirtualServiceConfiguration.ServiceName));
            ddlServices.Items.Insert(0, new ListItem(Terranova.EIP.Plugin.MDM.GlobalResources.VirtualServices.ResourceManager.GetObject(VirtualServicesKeys.AtlMasterfilesCommandsVirtualServiceConfiguration.ServiceName).ToString(), VirtualServicesKeys.AtlMasterfilesCommandsVirtualServiceConfiguration.ServiceName));
            ddlServices.Items.Insert(0, new ListItem(Terranova.EIP.Plugin.MDM.GlobalResources.VirtualServices.ResourceManager.GetObject(QueueVirtualServiceConfiguration.ServiceName).ToString(), QueueVirtualServiceConfiguration.ServiceName));
            ddlServices.Items.Insert(0, new ListItem(Terranova.EIP.Plugin.MDM.GlobalResources.VirtualServices.ResourceManager.GetObject(VirtualServicesKeys.ZecMasterfilesCommandsVirtualServiceConfiguration.ServiceName).ToString(), VirtualServicesKeys.ZecMasterfilesCommandsVirtualServiceConfiguration.ServiceName));
            ddlServices.Items.Insert(0, new ListItem(Terranova.EIP.Plugin.MDM.GlobalResources.VirtualServices.ResourceManager.GetObject(VirtualServicesKeys.IBMMasterfilesCommandsVirtualServiceConfiguration.ServiceName).ToString(), VirtualServicesKeys.IBMMasterfilesCommandsVirtualServiceConfiguration.ServiceName));

            ddlServices.SelectedIndex = 0;
            ddlServices.Items.Insert(0, new ListItem("Select", string.Empty));
            ddlServices.SelectedIndex = 0;

            ddlServers.Items.Clear();
            ddlServers.DataTextField = "name";
            ddlServers.DataValueField = "UniqueID";
            ddlServers.DataSource = servers;
            ddlServers.DataBind();
            ddlServers.Items.Insert(0, new ListItem("Default", MdmConstants.AllHostsId));
            ddlServers.SelectedIndex = 0;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                var serviceName = ckCustomConfigurationEnabled.Checked ? Configurations[ddlServices.SelectedValue].Get() : string.Empty;

                var context = MdmApplication.Current.ContextFactory.Create(Terranova.EIP.Model.Common.EIPEnvironment.IDNs[0]);
                using (var uow = DependencyResolverV1.GetMdmSettingUnitOfWorkV1UnitOfWork(context))
                {
                    MdmSettingV1 item = new MdmSettingV1();
                    item.Configuration = serviceName;
                    item.HostId = ddlServers.SelectedValue;
                    item.Param = ddlServices.SelectedValue;
                    uow.MdmSettingV1Service.Create(item);
                    RefreshControls();
                }

                APS.MBox.ShowValid(PluginSettings.TAMMPluginCode, "Data successfully saved");
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                APS.MBox.ShowError(PluginSettings.TAMMPluginCode, ex.Message);
            }
        }

        protected void btnRemoveConfiguration_Click(object sender, EventArgs e)
        {
            try
            {
                string emptySetting = string.Empty;

                var context = MdmApplication.Current.ContextFactory.Create(Terranova.EIP.Model.Common.EIPEnvironment.IDNs[0]);
                using (var uow = DependencyResolverV1.GetMdmSettingUnitOfWorkV1UnitOfWork(context))
                {
                    MdmSettingV1 item = new MdmSettingV1();
                    item.Configuration = emptySetting;
                    item.HostId = ddlServers.SelectedValue;
                    item.Param = ddlServices.SelectedValue;
                    uow.MdmSettingV1Service.Create(item);
                    RefreshControls();
                }

                APS.MBox.ShowValid(PluginSettings.TAMMPluginCode, "Data successfully removed");
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                APS.MBox.ShowError(PluginSettings.TAMMPluginCode, ex.Message);
            }
        }

        protected void ddlServices_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ddlServers.Enabled = ddlServices.SelectedIndex > 0;
                ddlServers.SelectedIndex = 0;
                btnCleanHealth.Visible = ddlServices.SelectedIndex > 0;
                RefreshControls();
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
                RefreshControls();
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                APS.MBox.ShowError(PluginSettings.TAMMPluginCode, ex.Message);
            }
        }

        private void RefreshControls()
        {
            string configuration = LoadServiceConfiguration(ddlServices.SelectedValue, ddlServers.SelectedValue);

            var context = MdmApplication.Current.ContextFactory.Create(Terranova.EIP.Model.Common.EIPEnvironment.IDNs[0]);
            using (var uow = DependencyResolverV1.GetMdmSettingUnitOfWorkV1UnitOfWork(context))
            {
                var customConfigurationServerIds = uow.Framework.GetCustomVSConfigurationServers(ddlServices.SelectedValue);
                SetCustomConfigurationsNumber(customConfigurationServerIds);
            }

            HideAll();

            if (!Configurations.ContainsKey(ddlServices.SelectedValue))
            {
                return;
            }

            IsActiveDefaultConfiguration.Visible = true;

            bool isdefaultConfiguration = string.IsNullOrEmpty(configuration);
            ckCustomConfigurationEnabled.Checked = dvCustomConfiguration.Enabled = !isdefaultConfiguration;
            IsActiveDefaultConfiguration.Enabled = isdefaultConfiguration;

            Configurations[ddlServices.SelectedValue].Visible = true;
            Configurations[ddlServices.SelectedValue].Set(configuration);

            btnSave.Visible = !isdefaultConfiguration;
            btnRemove.Visible = !isdefaultConfiguration;
        }

        public Tuple<T, bool> ParseConfigurationOrDefault<T>(string configurationAsJson)
        {
            try
            {
                var isDefault = string.IsNullOrWhiteSpace(configurationAsJson);

                var context = MdmApplication.Current.ContextFactory.Create(Terranova.EIP.Model.Common.EIPEnvironment.IDNs[0]);

                T configurationObject;

                if (isDefault)
                {
                    if (ddlServers.SelectedValue != MdmConstants.AllHostsId)
                    {
                        string configuration = LoadServiceConfiguration(ddlServices.SelectedValue, MdmConstants.AllHostsId);
                        if (!string.IsNullOrWhiteSpace(configuration))
                        {
                            configurationObject = configuration.TryDeserializeJson<T>(context);
                        }
                        else
                        {
                            configurationObject = (T)((IVirtualServiceConfiguration)"{}".TryDeserializeJson<T>(context)).GetDefault();
                        }
                    }
                    else
                    {
                        configurationObject = (T)((IVirtualServiceConfiguration)"{}".TryDeserializeJson<T>(context)).GetDefault();
                    }
                }
                else
                {
                    configurationObject = configurationAsJson.TryDeserializeJson<T>(context);
                }


                return new Tuple<T, bool>(configurationObject, isDefault);
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        protected void CustomConfiguration_Changed(object sender, EventArgs e)
        {
            try
            {
                dvCustomConfiguration.Enabled = ckCustomConfigurationEnabled.Checked;
                btnSave.Visible = ckCustomConfigurationEnabled.Checked;
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                APS.MBox.ShowError(PluginSettings.TAMMPluginCode, ex.Message);
            }
        }

        private void HideAll()
        {
            btnRemove.Visible = btnSave.Visible = dvCustomConfiguration.Enabled = IsActiveDefaultConfiguration.Visible = IsActiveDefaultConfiguration.Visible = false;

            foreach (var control in Configurations)
            {
                control.Value.Visible = false;
            }
        }

        private string LoadServiceConfiguration(string virtualServiceName, string serverName)
        {
            var context = MdmApplication.Current.ContextFactory.Create(Terranova.EIP.Model.Common.EIPEnvironment.IDNs[0]);
            string configuration = string.Empty;

            using (var uow = DependencyResolverV1.GetMdmSettingUnitOfWorkV1UnitOfWork(context))
            {
                try
                {
                    MdmSettingV1 serviceItem = uow.MdmSettingV1Service.Load(virtualServiceName, serverName);

                    var currentService = serviceItem ?? (new MdmSettingV1() { HostId = serverName, Param = virtualServiceName, Configuration = string.Empty });
                    configuration = currentService.Configuration;
                    var itemsActiveConfigurations = uow.MdmSettingV1Service.SearchActiveVirtualServiceConfiguration(virtualServiceName);

                    if (itemsActiveConfigurations.Count > 0)
                    {
                        List<ServiceConfiguration> lstServerData = new List<ServiceConfiguration>();
                        List<ServiceConfiguration> lstTasks = new List<ServiceConfiguration>();

                        foreach (var item in itemsActiveConfigurations)
                        {
                            string localizedServerName = null;

                            var lserver = new lServer(APS.DP);

                            var servers = lserver.Load().Where(tt => tt.ComponentType == Model.ORMapping.MachineComponentType.Core).ToList();

                            if (long.TryParse(item.HostId, out long result))
                            {
                                var server = servers.FirstOrDefault(tt => tt.UniqueID == result);
                                localizedServerName = server?.Name;
                            }

                            if (localizedServerName.IsNullOrWhiteSpace())
                            {
                                localizedServerName = "n.d.";
                            }

                            if (item.TaskName == MdmConstants.AllTasksName)
                            {
                                lstServerData.Add(new ServiceConfiguration()
                                {
                                    Timestamp = DateTime.Now.Ticks.ToString(),
                                    Server = localizedServerName,
                                    Status = item.Status,
                                    StatusIcon = GetStatusIcon(item.Status),
                                    LastUpdate = item.LastRefresh.ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture),
                                    Settings = item.Configuration,
                                    TaskName = item.TaskName,
                                });
                            }
                            else
                            {
                                    lstTasks.Add(new ServiceConfiguration()
                                    {
                                    Server = localizedServerName,
                                        Status = item.Status,
                                        StatusIcon = GetStatusIcon(item.Status),
                                        LastUpdate = item.LastRefresh.ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture),
                                        Settings = item.Configuration,
                                        TaskName = item.TaskName,
                                    });
                            }
                        }

                        foreach (var item in lstServerData)
                        {
                            item.ServerTasks = lstTasks.Where(x => x.Server == item.Server).OrderByDescending(x => x.LastUpdate);
                            item.CountDisabled = lstTasks.Where(x => x.Server == item.Server && (x.Status == HealthItemStatus.Disabled || x.Status == HealthItemStatus.Stopped)).Count();
                            item.CountRunning = lstTasks.Where(x => x.Server == item.Server && x.Status == HealthItemStatus.Running).Count();
                            item.CountDelay = lstTasks.Where(x => x.Server == item.Server && x.Status == HealthItemStatus.Delay).Count();
                            item.CountError = lstTasks.Where(x => x.Server == item.Server && x.Status == HealthItemStatus.Error).Count();
                        }

                        repData.DataSource = lstServerData.ToArray();
                        repData.DataBind();
                    }
                    else
                    {
                        repData.DataSource = new List<ServiceConfiguration>();
                        repData.DataBind();
                    }
                }
                catch (Exception ex)
                {
                    TrnLogger.Instance.WriteError($"{nameof(LoadServiceConfiguration)} for Virtual Service {virtualServiceName} and Server {serverName}: {ex.Message}{Environment.NewLine}{Environment.StackTrace}");
                    configuration = string.Empty;
                }
            }

            return configuration;
        }

        private string GetStatusIcon(HealthItemStatus status)
        {
            switch (status)
            {
                case HealthItemStatus.Delay:
                    return "bullet-yellow";
                case HealthItemStatus.Error:
                    return "bullet-red";
                case HealthItemStatus.Running:
                    return "bullet-green";
                case HealthItemStatus.Disabled:
                case HealthItemStatus.Stopped:
                    return "bullet-gray";
                default:
                    return string.Empty;
            }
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


        protected void CleanupHealth_Click(object sender, EventArgs e)
        {
            var context = MdmApplication.Current.ContextFactory.Create(Terranova.EIP.Model.Common.EIPEnvironment.IDNs[0]);

            if (ddlServices.SelectedValue == string.Empty) { return; }

            using (var uow = DependencyResolverV1.GetMdmSettingUnitOfWorkV1UnitOfWork(context))
            {
                uow.MdmSettingV1Service.RemoveTaskVirtualServiceConfiguration(ddlServices.SelectedValue);
            }
            try
            {
                LoadServiceConfiguration(ddlServices.SelectedValue, ddlServers.SelectedValue);
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
            }
        }

        protected void gridTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                LoadServiceConfiguration(ddlServices.SelectedValue, ddlServers.SelectedValue);
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
            }
        }

        protected string GetTaskName(string taskName)
        {
            try
            {
                return Configurations[ddlServices.SelectedValue].GetTaskResourceName(taskName);
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                return taskName;
            }
        }

        protected void repData_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            try
            {
                var repTasks = e.Item.FindControl("repTasks") as Repeater;
                repTasks.DataSource = (e.Item.DataItem as ServiceConfiguration).ServerTasks;
                repTasks.DataBind();
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }
    }

    public class ServiceConfiguration
    {
        public string Timestamp { get; set; }
        public string TaskName { get; set; }
        public string Server { get; set; }
        public HealthItemStatus Status { get; set; }
        public string StatusIcon { get; set; }
        public string LastUpdate { get; set; }
        public string Settings { get; set; }
        public int CountDisabled { get; set; }
        public int CountRunning { get; set; }
        public int CountDelay { get; set; }
        public int CountError { get; set; }
        public IEnumerable<ServiceConfiguration> ServerTasks { get; set; }
    }

    public interface UserControlVirtualService
    {
        string VirtualServiceName { get; }
        string Get();
        void Set(string configurationAsJson);
        mConfigTab2 ParentControl { get; set; }
        bool Visible { get; set; }
        string GetTaskResourceName(string taskName);
    }
}
