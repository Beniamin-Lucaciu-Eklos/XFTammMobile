using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Model.WebPage;
using Terranova.EIP.Plugin.MDM.App;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.Modules
{
    [ExcludeFromCodeCoverage]
    public partial class mConfigTab2_COREVS_TriggerManagement : UserControlBase, UserControlVirtualService
    {
        public string VirtualServiceName { get => MdmCoreOperationsVirtualServiceConfiguration.ServiceName; }
        public mConfigTab2 ParentControl { get; set; }

        public MeasurementsVirtualServiceConfiguration CreateServiceConfiguration()
        {
            return new MeasurementsVirtualServiceConfiguration();
        }

        public string Get()
        {
            var context = MdmApplication.Current.ContextFactory.Create(Terranova.EIP.Model.Common.EIPEnvironment.IDNs[0]);

            var defaultConfiguration = (MdmCoreOperationsVirtualServiceConfiguration)((IVirtualServiceConfiguration)"{}".TryDeserializeJson<MdmCoreOperationsVirtualServiceConfiguration>(context)).GetDefault();

            var configuration = new MdmCoreOperationsVirtualServiceConfiguration();

            configuration.UnmarkForCleanup = BaseTRGMGTUnmarkForCleanup.GetValues();
            if (configuration.UnmarkForCleanup != null && configuration.UnmarkForCleanup.Enabled)
            {
                configuration.UnmarkForCleanup.Delay = configuration.UnmarkForCleanup.Delay ?? defaultConfiguration.UnmarkForCleanup.Delay;
                configuration.UnmarkForCleanup.MaxIterations = configuration.UnmarkForCleanup.MaxIterations ?? defaultConfiguration.UnmarkForCleanup.MaxIterations;
                configuration.UnmarkForCleanup.MaxItemsPerIteration = configuration.UnmarkForCleanup.MaxItemsPerIteration ?? defaultConfiguration.UnmarkForCleanup.MaxItemsPerIteration;
            }

            configuration.ReloadPluginConfiguration = BaseReloadPluginConfiguration.GetValues();
            if (configuration.ReloadPluginConfiguration != null && configuration.ReloadPluginConfiguration.Enabled)
            {
                configuration.ReloadPluginConfiguration.Delay = configuration.ReloadPluginConfiguration.Delay ?? defaultConfiguration.ReloadPluginConfiguration.Delay;
                configuration.ReloadPluginConfiguration.MaxIterations = configuration.ReloadPluginConfiguration.MaxIterations ?? defaultConfiguration.ReloadPluginConfiguration.MaxIterations;
                configuration.ReloadPluginConfiguration.MaxItemsPerIteration = configuration.ReloadPluginConfiguration.MaxItemsPerIteration ?? defaultConfiguration.ReloadPluginConfiguration.MaxItemsPerIteration;
            }

            configuration.ProcessBufferedCommunicationsTrace = BaseProcessBufferedCommunicationsTrace.GetValues();
            if (configuration.ProcessBufferedCommunicationsTrace != null && configuration.ProcessBufferedCommunicationsTrace.Enabled)
            {
                configuration.ProcessBufferedCommunicationsTrace.Delay = configuration.ProcessBufferedCommunicationsTrace.Delay ?? defaultConfiguration.ProcessBufferedCommunicationsTrace.Delay;
                configuration.ProcessBufferedCommunicationsTrace.MaxIterations = configuration.ProcessBufferedCommunicationsTrace.MaxIterations ?? defaultConfiguration.ProcessBufferedCommunicationsTrace.MaxIterations;
                configuration.ProcessBufferedCommunicationsTrace.MaxItemsPerIteration = configuration.ProcessBufferedCommunicationsTrace.MaxItemsPerIteration ?? defaultConfiguration.ProcessBufferedCommunicationsTrace.MaxItemsPerIteration;
            }

            configuration.CommunicationsTraceLoggedCleanUp = BaseCommunicationsTraceLoggedCleanUp.GetValues();
            if (configuration.CommunicationsTraceLoggedCleanUp != null && configuration.CommunicationsTraceLoggedCleanUp.Enabled)
            {
                configuration.CommunicationsTraceLoggedCleanUp.Delay = configuration.CommunicationsTraceLoggedCleanUp.Delay ?? defaultConfiguration.CommunicationsTraceLoggedCleanUp.Delay;
                configuration.CommunicationsTraceLoggedCleanUp.MaxIterations = configuration.CommunicationsTraceLoggedCleanUp.MaxIterations ?? defaultConfiguration.CommunicationsTraceLoggedCleanUp.MaxIterations;
                configuration.CommunicationsTraceLoggedCleanUp.MaxItemsPerIteration = configuration.CommunicationsTraceLoggedCleanUp.MaxItemsPerIteration ?? defaultConfiguration.CommunicationsTraceLoggedCleanUp.MaxItemsPerIteration;
                configuration.CommunicationsTraceLoggedCleanUpDays = uint.TryParse(txtTraceLoggedHistoryCleanupDays.Text, out uint tempProcessedCleanupDaysVal) ? tempProcessedCleanupDaysVal : defaultConfiguration.CommunicationsTraceLoggedCleanUpDays;
            }

            configuration.SendMetaMetrics = BaseSendMetaMetrics.GetValues();
            if (configuration.SendMetaMetrics != null && configuration.SendMetaMetrics.Enabled)
            {
                configuration.SendMetaMetrics.Delay = configuration.SendMetaMetrics.Delay ?? defaultConfiguration.SendMetaMetrics.Delay;
                configuration.SendMetaMetrics.MaxIterations = configuration.SendMetaMetrics.MaxIterations ?? defaultConfiguration.SendMetaMetrics.MaxIterations;
                configuration.SendMetaMetrics.MaxItemsPerIteration = configuration.SendMetaMetrics.MaxItemsPerIteration ?? defaultConfiguration.SendMetaMetrics.MaxItemsPerIteration;
            }

            return configuration.SerializeAsJson(context);
        }

        public void Set(string configurationAsJson)
        {
            BaseTRGMGTUnmarkForCleanup.Reset();
            BaseReloadPluginConfiguration.Reset();
            BaseProcessBufferedCommunicationsTrace.Reset();
            BaseCommunicationsTraceLoggedCleanUp.Reset();
            BaseSendMetaMetrics.Reset();
            txtTraceLoggedHistoryCleanupDays.Text = string.Empty;

            var parsed = ParentControl.ParseConfigurationOrDefault<MdmCoreOperationsVirtualServiceConfiguration>(configurationAsJson);
            var configuration = parsed.Item1;
            var isDefault = parsed.Item2;
            if (!isDefault)
            {
                var defaultConf = (MdmCoreOperationsVirtualServiceConfiguration)configuration.GetDefault();
                BaseTRGMGTUnmarkForCleanup.SetConfigureDefault(defaultConf.UnmarkForCleanup);
                BaseReloadPluginConfiguration.SetConfigureDefault(defaultConf.ReloadPluginConfiguration);
                BaseProcessBufferedCommunicationsTrace.SetConfigureDefault(defaultConf.ProcessBufferedCommunicationsTrace);
                BaseCommunicationsTraceLoggedCleanUp.SetConfigureDefault(defaultConf.CommunicationsTraceLoggedCleanUp);
                lblTraceLoggedHistoryCleanupDays.Text = " (default: " + defaultConf.CommunicationsTraceLoggedCleanUpDays.ToString() + ")";
                BaseSendMetaMetrics.SetConfigureDefault(defaultConf.SendMetaMetrics);
            }
            if (configuration != null)
            {
                BaseTRGMGTUnmarkForCleanup.SetValues(configuration.UnmarkForCleanup);
                BaseReloadPluginConfiguration.SetValues(configuration.ReloadPluginConfiguration);
                BaseProcessBufferedCommunicationsTrace.SetValues(configuration.ProcessBufferedCommunicationsTrace);
                BaseCommunicationsTraceLoggedCleanUp.SetValues(configuration.CommunicationsTraceLoggedCleanUp);
                txtTraceLoggedHistoryCleanupDays.Text = configuration.CommunicationsTraceLoggedCleanUpDays.ToString();
                BaseSendMetaMetrics.SetValues(configuration.SendMetaMetrics);
            }
        }

        public string GetTaskResourceName(string taskName)
        {
            return GetLocalResourceObject(taskName).ToString();
        }
    }
}