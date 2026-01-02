using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Model.WebPage;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues;
using Terranova.EIP.Plugin.MDM.App;

namespace Terranova.EIP.Plugin.MDM.Modules
{
    [ExcludeFromCodeCoverage]
    public partial class mConfigTab2_QUEUEVS_Queues : UserControlBase, UserControlVirtualService
    {
        public string VirtualServiceName { get => QueueVirtualServiceConfiguration.ServiceName; }
        public mConfigTab2 ParentControl { get; set; }

        public string Get()
        {
            try
            {
                var context = MdmApplication.Current.ContextFactory.Create(Terranova.EIP.Model.Common.EIPEnvironment.IDNs[0]);
                var configuration = new QueueVirtualServiceConfiguration();

                configuration.QueueProcessing = BaseQUEUEQueueProcessing.GetValues();
                configuration.MessageProcessing = BaseQUEUEMessageProcessing.GetValues();

                uint tempMaxThresholdForMessagesDequeue;
                configuration.MaxThresholdForMessagesDequeue = uint.TryParse(txtMaxThresholdForMessagesDequeue.Text, out tempMaxThresholdForMessagesDequeue) ? tempMaxThresholdForMessagesDequeue : (uint?)null;

                uint tempDelayWithoutMessagesToDisconnectMSec;
                configuration.DelayWithoutMessagesToDisconnectMSec = uint.TryParse(txtDelayWithoutMessagesToDisconnectMSec.Text, out tempDelayWithoutMessagesToDisconnectMSec) ? tempDelayWithoutMessagesToDisconnectMSec : (uint?)null;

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
                BaseQUEUEQueueProcessing.Reset();
                BaseQUEUEMessageProcessing.Reset();

                var parsed = ParentControl.ParseConfigurationOrDefault<QueueVirtualServiceConfiguration>(configurationAsJson);
                var configuration = parsed.Item1;
                var isDefault = parsed.Item2;
                if (!isDefault)
                {
                    var defaultConf = (QueueVirtualServiceConfiguration)configuration.GetDefault();
                    BaseQUEUEQueueProcessing.SetConfigureDefault(defaultConf.QueueProcessing);
                    lblMaxThresholdForMessagesDequeue.Text = " (default: " + defaultConf.MaxThresholdForMessagesDequeue.ToString() + ")";
                    lblDelayWithoutMessagesToDisconnectMSec.Text = " (default: " + defaultConf.DelayWithoutMessagesToDisconnectMSec.ToString() + ")";
                    BaseQUEUEMessageProcessing.SetConfigureDefault(defaultConf.MessageProcessing);
                }
                if (configuration != null)
                {
                    BaseQUEUEQueueProcessing.SetValues(configuration.QueueProcessing);
                    txtMaxThresholdForMessagesDequeue.Text = configuration.MaxThresholdForMessagesDequeue.ToString();
                    txtDelayWithoutMessagesToDisconnectMSec.Text = configuration.DelayWithoutMessagesToDisconnectMSec.ToString();
                    BaseQUEUEMessageProcessing.SetValues(configuration.MessageProcessing);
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

