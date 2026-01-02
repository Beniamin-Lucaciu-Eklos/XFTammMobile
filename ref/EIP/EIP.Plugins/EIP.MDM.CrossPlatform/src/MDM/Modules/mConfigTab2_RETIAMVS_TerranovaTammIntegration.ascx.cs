using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Model.WebPage;
using Terranova.EIP.Plugin.MDM.App;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.Modules
{
    [ExcludeFromCodeCoverage]
    public partial class mConfigTab2_RETIAMVS_TerranovaTammIntegration : UserControlBase, UserControlVirtualService
    {
        public string VirtualServiceName { get => TerranovaRetiAMMVirtualServiceConfiguration.ServiceName; }
        public mConfigTab2 ParentControl { get; set; }

        public string Get()
        {
            var context = MdmApplication.Current.ContextFactory.Create(Terranova.EIP.Model.Common.EIPEnvironment.IDNs[0]);

            var defaultConfiguration = (TerranovaRetiAMMVirtualServiceConfiguration)((IVirtualServiceConfiguration)"{}".TryDeserializeJson<TerranovaRetiAMMVirtualServiceConfiguration>(context)).GetDefault();

            var configuration = new TerranovaRetiAMMVirtualServiceConfiguration();

            configuration.SendingDeviceEvents = BaseSendingDeviceEvents.GetValues();
            if (configuration.SendingDeviceEvents != null && configuration.SendingDeviceEvents.Enabled)
            {
                configuration.SendingDeviceEvents.Delay = configuration.SendingDeviceEvents.Delay ?? defaultConfiguration.SendingDeviceEvents.Delay;
                configuration.SendingDeviceEvents.MaxIterations = configuration.SendingDeviceEvents.MaxIterations ?? defaultConfiguration.SendingDeviceEvents.MaxIterations;
                configuration.SendingDeviceEvents.MaxItemsPerIteration = configuration.SendingDeviceEvents.MaxItemsPerIteration ?? defaultConfiguration.SendingDeviceEvents.MaxItemsPerIteration;
            }

            configuration.SendingReadings = BaseSendingReadings.GetValues();
            if (configuration.SendingReadings != null && configuration.SendingReadings.Enabled)
            {
                configuration.SendingReadings.Delay = configuration.SendingReadings.Delay ?? defaultConfiguration.SendingReadings.Delay;
                configuration.SendingReadings.MaxIterations = configuration.SendingReadings.MaxIterations ?? defaultConfiguration.SendingReadings.MaxIterations;
                configuration.SendingReadings.MaxItemsPerIteration = configuration.SendingReadings.MaxItemsPerIteration ?? defaultConfiguration.SendingReadings.MaxItemsPerIteration;
            }

            configuration.SendingHourlyLoadProfiles = BaseSendingHourlyLoadProfiles.GetValues();
            if (configuration.SendingHourlyLoadProfiles != null && configuration.SendingHourlyLoadProfiles.Enabled)
            {
                configuration.SendingHourlyLoadProfiles.Delay = configuration.SendingHourlyLoadProfiles.Delay ?? defaultConfiguration.SendingHourlyLoadProfiles.Delay;
                configuration.SendingHourlyLoadProfiles.MaxIterations = configuration.SendingHourlyLoadProfiles.MaxIterations ?? defaultConfiguration.SendingHourlyLoadProfiles.MaxIterations;
                configuration.SendingHourlyLoadProfiles.MaxItemsPerIteration = configuration.SendingHourlyLoadProfiles.MaxItemsPerIteration ?? defaultConfiguration.SendingHourlyLoadProfiles.MaxItemsPerIteration;
            }

            configuration.HistoricalSendingDeviceEventsCleanUp = BaseHistoricalSendingEventsCleanUp.GetValues();
            if (configuration.HistoricalSendingDeviceEventsCleanUp != null && configuration.HistoricalSendingDeviceEventsCleanUp.Enabled)
            {
                configuration.HistoricalSendingDeviceEventsCleanUp.Delay = configuration.HistoricalSendingDeviceEventsCleanUp.Delay ?? defaultConfiguration.HistoricalSendingDeviceEventsCleanUp.Delay;
                configuration.HistoricalSendingDeviceEventsCleanUp.MaxIterations = configuration.HistoricalSendingDeviceEventsCleanUp.MaxIterations ?? defaultConfiguration.HistoricalSendingDeviceEventsCleanUp.MaxIterations;
                configuration.HistoricalSendingDeviceEventsCleanUp.MaxItemsPerIteration = configuration.HistoricalSendingDeviceEventsCleanUp.MaxItemsPerIteration ?? defaultConfiguration.HistoricalSendingDeviceEventsCleanUp.MaxItemsPerIteration;
                configuration.HistoricalSendingDeviceEventsCleanUpDays = uint.TryParse(txtHistoricalSendingEventsCleanUpDays.Text, out uint tempProcessedCleanupDaysVal) ? tempProcessedCleanupDaysVal : defaultConfiguration.HistoricalSendingDeviceEventsCleanUpDays;
            }

            configuration.HistoricalSendingReadingsCleanUp = BaseHistoricalSendingReadingsCleanUp.GetValues();
            if (configuration.HistoricalSendingReadingsCleanUp != null && configuration.HistoricalSendingReadingsCleanUp.Enabled)
            {
                configuration.HistoricalSendingReadingsCleanUp.Delay = configuration.HistoricalSendingReadingsCleanUp.Delay ?? defaultConfiguration.HistoricalSendingReadingsCleanUp.Delay;
                configuration.HistoricalSendingReadingsCleanUp.MaxIterations = configuration.HistoricalSendingReadingsCleanUp.MaxIterations ?? defaultConfiguration.HistoricalSendingReadingsCleanUp.MaxIterations;
                configuration.HistoricalSendingReadingsCleanUp.MaxItemsPerIteration = configuration.HistoricalSendingReadingsCleanUp.MaxItemsPerIteration ?? defaultConfiguration.HistoricalSendingReadingsCleanUp.MaxItemsPerIteration;
                configuration.HistoricalSendingReadingsCleanUpDays = uint.TryParse(txtHistoricalSendingReadingsCleanUpDays.Text, out uint tempProcessedCleanupDaysVal) ? tempProcessedCleanupDaysVal : defaultConfiguration.HistoricalSendingReadingsCleanUpDays;
            }

            configuration.HistoricalSendingHourlyLoadProfilesCleanUp = BaseHistoricalSendingHourlyLoadProfilesCleanUp.GetValues();
            if (configuration.HistoricalSendingHourlyLoadProfilesCleanUp != null && configuration.HistoricalSendingHourlyLoadProfilesCleanUp.Enabled)
            {
                configuration.HistoricalSendingHourlyLoadProfilesCleanUp.Delay = configuration.HistoricalSendingHourlyLoadProfilesCleanUp.Delay ?? defaultConfiguration.HistoricalSendingHourlyLoadProfilesCleanUp.Delay;
                configuration.HistoricalSendingHourlyLoadProfilesCleanUp.MaxIterations = configuration.HistoricalSendingHourlyLoadProfilesCleanUp.MaxIterations ?? defaultConfiguration.HistoricalSendingHourlyLoadProfilesCleanUp.MaxIterations;
                configuration.HistoricalSendingHourlyLoadProfilesCleanUp.MaxItemsPerIteration = configuration.HistoricalSendingHourlyLoadProfilesCleanUp.MaxItemsPerIteration ?? defaultConfiguration.HistoricalSendingHourlyLoadProfilesCleanUp.MaxItemsPerIteration;
                configuration.HistoricalSendingHourlyLoadProfilesCleanUpDays = uint.TryParse(txtHistoricalSendingHourlyLoadProfilesCleanUpDays.Text, out uint tempProcessedCleanupDaysVal) ? tempProcessedCleanupDaysVal : defaultConfiguration.HistoricalSendingHourlyLoadProfilesCleanUpDays;
            }

            return configuration.SerializeAsJson(context);
        }

        public void Set(string configurationAsJson)
        {
            BaseSendingDeviceEvents.Reset();
            BaseSendingReadings.Reset();
            BaseSendingHourlyLoadProfiles.Reset();
            BaseHistoricalSendingEventsCleanUp.Reset();
            BaseHistoricalSendingReadingsCleanUp.Reset();
            BaseHistoricalSendingHourlyLoadProfilesCleanUp.Reset();
            txtHistoricalSendingEventsCleanUpDays.Text = string.Empty;
            txtHistoricalSendingReadingsCleanUpDays.Text = string.Empty;
            txtHistoricalSendingHourlyLoadProfilesCleanUpDays.Text = string.Empty;

            var parsed = ParentControl.ParseConfigurationOrDefault<TerranovaRetiAMMVirtualServiceConfiguration>(configurationAsJson);
            var configuration = parsed.Item1;
            var isDefault = parsed.Item2;
            if (!isDefault)
            {
                var defaultConf = (TerranovaRetiAMMVirtualServiceConfiguration)configuration.GetDefault();
                BaseSendingDeviceEvents.SetConfigureDefault(defaultConf.SendingDeviceEvents);
                BaseSendingReadings.SetConfigureDefault(defaultConf.SendingReadings);
                BaseSendingHourlyLoadProfiles.SetConfigureDefault(defaultConf.SendingHourlyLoadProfiles);
                BaseHistoricalSendingEventsCleanUp.SetConfigureDefault(defaultConf.HistoricalSendingDeviceEventsCleanUp);
                lblHistoricalSendingEventsCleanUpDays.Text = " (default: " + defaultConf.HistoricalSendingDeviceEventsCleanUpDays.ToString() + ")";
                BaseHistoricalSendingReadingsCleanUp.SetConfigureDefault(defaultConf.HistoricalSendingReadingsCleanUp);
                lblHistoricalSendingReadingsCleanUpDays.Text = " (default: " + defaultConf.HistoricalSendingReadingsCleanUpDays.ToString() + ")";
                BaseHistoricalSendingHourlyLoadProfilesCleanUp.SetConfigureDefault(defaultConf.HistoricalSendingHourlyLoadProfilesCleanUp);
                lblHistoricalSendingHourlyLoadProfilesCleanUpDays.Text = " (default: " + defaultConf.HistoricalSendingHourlyLoadProfilesCleanUpDays.ToString() + ")";
            }
            if (configuration != null)
            {
                BaseSendingDeviceEvents.SetValues(configuration.SendingDeviceEvents);
                BaseSendingReadings.SetValues(configuration.SendingReadings);
                BaseSendingHourlyLoadProfiles.SetValues(configuration.SendingHourlyLoadProfiles);
                BaseHistoricalSendingEventsCleanUp.SetValues(configuration.HistoricalSendingDeviceEventsCleanUp);
                txtHistoricalSendingEventsCleanUpDays.Text = configuration.HistoricalSendingDeviceEventsCleanUpDays.ToString();
                BaseHistoricalSendingReadingsCleanUp.SetValues(configuration.HistoricalSendingReadingsCleanUp);
                txtHistoricalSendingReadingsCleanUpDays.Text = configuration.HistoricalSendingReadingsCleanUpDays.ToString();
                BaseHistoricalSendingHourlyLoadProfilesCleanUp.SetValues(configuration.HistoricalSendingHourlyLoadProfilesCleanUp);
                txtHistoricalSendingHourlyLoadProfilesCleanUpDays.Text = configuration.HistoricalSendingHourlyLoadProfilesCleanUpDays.ToString();
            }
        }

        public string GetTaskResourceName(string taskName)
        {
            return GetLocalResourceObject(taskName).ToString();
        }
    }
}