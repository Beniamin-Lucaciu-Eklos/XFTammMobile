using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Model.WebPage;
using Terranova.EIP.Plugin.MDM.App;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.Modules
{
    [ExcludeFromCodeCoverage]
    public partial class mConfigTab2_ALARMSVS_Alarms : UserControlBase, UserControlVirtualService
    {
        public string VirtualServiceName { get => AlarmsVirtualServiceConfiguration.ServiceName; }
        public mConfigTab2 ParentControl { get; set; }

        public string Get()
        {
            try
            {
                var context = MdmApplication.Current.ContextFactory.Create(Terranova.EIP.Model.Common.EIPEnvironment.IDNs[0]);
                var configuration = new AlarmsVirtualServiceConfiguration();

                configuration.DeviceEventAlarmsProcessing = BaseALARMSEventAlarmProcessing.GetValues();
                configuration.CommunicationAlarmsProcessing = BaseALARMSCommunicationAlarmProcessing.GetValues();
                configuration.ReadingAlarmsProcessing = BaseALARMSReadingAlarmsProcessing.GetValues();
                configuration.LoadProfileAlarmsProcessing = BaseALARMSLoadProfileAlarmsProcessing.GetValues();
                configuration.DeviceDataAlarmsProcessing = BaseALARMSDeviceDataAlarmsProcessing.GetValues();
                configuration.ElaborateAlarmTriggers = BaseALARMSElaborateAlarmTriggers.GetValues();
                configuration.AlarmsCleanup = BaseALARMSAlarmHistoryCleanup.GetValues();
                configuration.NeverCommunicating = BaseALARMSAlarmNeverCommunicating.GetValues();
                configuration.CommunicationStability = BaseALARMSAlarmCommunicationStability.GetValues();
                configuration.MissingCommunications = BaseALARMSAlarmMissingCommunications.GetValues();

                uint tempProcessedCleanupDaysVal;
                configuration.AlarmsHistoryCleanupDays = uint.TryParse(txtAlarmsHistoryCleanupDays.Text, out tempProcessedCleanupDaysVal) ? tempProcessedCleanupDaysVal : (uint?)null;
                uint tempManuallyCleanupDaysVal;
                configuration.ManuallySolvedCleanupDays = uint.TryParse(txtManuallySolvedCleanupDays.Text, out tempManuallyCleanupDaysVal) ? tempManuallyCleanupDaysVal : (uint?)null;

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
                BaseALARMSEventAlarmProcessing.Reset();
                BaseALARMSCommunicationAlarmProcessing.Reset();
                BaseALARMSReadingAlarmsProcessing.Reset();
                BaseALARMSLoadProfileAlarmsProcessing.Reset();
                BaseALARMSDeviceDataAlarmsProcessing.Reset();
                BaseALARMSElaborateAlarmTriggers.Reset();
                BaseALARMSAlarmHistoryCleanup.Reset();
                txtAlarmsHistoryCleanupDays.Text = string.Empty;
                txtManuallySolvedCleanupDays.Text = string.Empty;
                BaseALARMSAlarmNeverCommunicating.Reset();
                BaseALARMSAlarmCommunicationStability.Reset();
                BaseALARMSAlarmMissingCommunications.Reset();

                var parsed = ParentControl.ParseConfigurationOrDefault<AlarmsVirtualServiceConfiguration>(configurationAsJson);
                var configuration = parsed.Item1;
                var isDefault = parsed.Item2;
                if (!isDefault)
                {
                    var defaultConf = (AlarmsVirtualServiceConfiguration)configuration.GetDefault();
                    BaseALARMSEventAlarmProcessing.SetConfigureDefault(defaultConf.DeviceEventAlarmsProcessing);
                    BaseALARMSCommunicationAlarmProcessing.SetConfigureDefault(defaultConf.CommunicationAlarmsProcessing);
                    BaseALARMSReadingAlarmsProcessing.SetConfigureDefault(defaultConf.ReadingAlarmsProcessing);
                    BaseALARMSLoadProfileAlarmsProcessing.SetConfigureDefault(defaultConf.LoadProfileAlarmsProcessing);
                    BaseALARMSDeviceDataAlarmsProcessing.SetConfigureDefault(defaultConf.DeviceDataAlarmsProcessing);
                    BaseALARMSElaborateAlarmTriggers.SetConfigureDefault(defaultConf.ElaborateAlarmTriggers);
                    BaseALARMSAlarmHistoryCleanup.SetConfigureDefault(defaultConf.AlarmsCleanup);
                    lblAlarmsHistoryCleanupDays.Text = " (default: " + defaultConf.AlarmsHistoryCleanupDays.ToString() + ")";
                    lblManuallySolvedCleanupDays.Text = " (default: " + defaultConf.ManuallySolvedCleanupDays.ToString() + ")";
                    BaseALARMSAlarmNeverCommunicating.SetConfigureDefault(defaultConf.NeverCommunicating);
                    BaseALARMSAlarmCommunicationStability.SetConfigureDefault(defaultConf.CommunicationStability);
                    BaseALARMSAlarmMissingCommunications.SetConfigureDefault(defaultConf.MissingCommunications);
                }
                if (configuration != null)
                {
                    BaseALARMSEventAlarmProcessing.SetValues(configuration.DeviceEventAlarmsProcessing);
                    BaseALARMSCommunicationAlarmProcessing.SetValues(configuration.CommunicationAlarmsProcessing);
                    BaseALARMSReadingAlarmsProcessing.SetValues(configuration.ReadingAlarmsProcessing);
                    BaseALARMSLoadProfileAlarmsProcessing.SetValues(configuration.LoadProfileAlarmsProcessing);
                    BaseALARMSDeviceDataAlarmsProcessing.SetValues(configuration.DeviceDataAlarmsProcessing);
                    BaseALARMSElaborateAlarmTriggers.SetValues(configuration.ElaborateAlarmTriggers);
                    BaseALARMSAlarmHistoryCleanup.SetValues(configuration.AlarmsCleanup);
                    txtAlarmsHistoryCleanupDays.Text = configuration.AlarmsHistoryCleanupDays.ToString();
                    txtManuallySolvedCleanupDays.Text = configuration.ManuallySolvedCleanupDays.ToString();
                    BaseALARMSAlarmNeverCommunicating.SetValues(configuration.NeverCommunicating);
                    BaseALARMSAlarmCommunicationStability.SetValues(configuration.CommunicationStability);
                    BaseALARMSAlarmMissingCommunications.SetValues(configuration.MissingCommunications);
                }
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
    }
}

