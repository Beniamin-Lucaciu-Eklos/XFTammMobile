using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.Abstractions.VirtualService;
using Terranova.EIP.Plugin.MDM.App;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.VirtualServices.Queues
{
    public abstract class QueueVirtualService : MdmVirtualService<IMdmUnitOfWork, QueueVirtualServiceConfiguration>
    {
        public abstract string VirtualServiceName { get; }
        public abstract bool ConnectToPrimaryServer { get; }
        public abstract MdmCommunicationsTraceExternalSystem ExternalSystem { get; }
        public abstract MdmHesPluginKind HesPluginKind { get; }
        public abstract string OperatorDescription { get; }
        protected abstract List<StandardHesIntegrationQueueInfo> GetManagedQueues();

        public QueueVirtualService(string serviceName, Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(serviceName, provider, logger)
        {
            Logger.WriteDebug("Instantiate", Tag);
        }

        protected override IMdmUnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return new MdmV1UnitOfWork(context);
        }

        protected virtual IMdmContext BuildContext()
        {
            var context = MdmApplication.Current.ContextFactory.Create(Terranova.EIP.Model.Common.EIPEnvironment.IDNs[0]); ;
            return context;
        }

        protected virtual IQueueV1UnitOfWork BuildQueueV1UnitOfWork()
        {
            var uow = DependencyResolverV1.GetQueueV1UnitOfWork(BuildContext());
            uow.SetDefaultOperatorDescription(OperatorDescription);
            uow.SetHesPluginKind(HesPluginKind);
            uow.SetExternalSystem(ExternalSystem);

            return uow;
        }

        protected override string GetConfigurationParamName()
        {
            string configurationServiceName;
            var configurationType = typeof(QueueVirtualServiceConfiguration);
            var fieldServiceName = configurationType.GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy).Where(tt => tt.Name == nameof(QueueVirtualServiceConfiguration.ServiceName)).FirstOrDefault();
            configurationServiceName = fieldServiceName.GetValue(configurationType).ToString();

            return configurationServiceName;
        }

        protected override void OnStart()
        {
            Logger.WriteDebug($"Starting {nameof(QueueVirtualService)} ({Tag})", Tag);
            try
            {
                var configuration = GetVirtualServiceConfiguration();

                if (configuration == null) //only for Sonarqube
                    return;

                using (var uow = BuildQueueV1UnitOfWork())
                {
                    var managedQueues = GetManagedQueues();

                    if (managedQueues.IsNullOrEmpty())
                        Logger.WriteWarning($"No queue managed by {nameof(QueueVirtualService)} ({Tag})");
                    else
                        CreateMessagingTasks(configuration, managedQueues, uow);
                }

                Logger.WriteDebug($"Started {nameof(QueueVirtualService)} ({Tag})", Tag);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex, $"Error starting {nameof(QueueVirtualService)} ({Tag})");
            }
        }

        private void CreateMessagingTasks(QueueVirtualServiceConfiguration configuration, List<StandardHesIntegrationQueueInfo> managedQueues, IQueueV1UnitOfWork uow)
        {
            var companies = uow.Framework.SearchCompanies(false, new CompanyV1Filters(), new TrnSearchSettingsV1());
            foreach (CompanyV1 company in companies)
            {
                var enabledQueuesByHesPlugin = uow.SearchEnabledQueuesForAddress(ConnectToPrimaryServer, company.Id, managedQueues);

                if (enabledQueuesByHesPlugin?.EnabledQueues.IsNullOrEmpty() ?? true)
                    continue;

                var enabledQueue = enabledQueuesByHesPlugin.EnabledQueues;
                foreach (var queueInfo in enabledQueue)
                {
                    try
                    {
                        UnitOfWork.Logger.WriteInfo($"Starting task for queue processing: Company \"{company.Description}\" (InternalId: {company.InternalId}) Queue Name \"{queueInfo.QueueName}\"");

                        StartTaskForQueueProcessing(configuration, queueInfo, company.InternalId);
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex, $"Error starting dequeue tasks for queue: {queueInfo.QueueName} at address: {queueInfo.ServerAddress}");
                        throw;
                    }

                    var isListenerQueue = uow.IsListenerQueue(queueInfo.QueueName);
                    if (isListenerQueue)
                    {
                        try
                        {
                            UnitOfWork.Logger.WriteInfo($"Starting task for queue message processing: Company \"{company.Description}\" (InternalId: {company.InternalId}) Queue Name \"{queueInfo.QueueName}\"");

                            StartTaskForMessageProcessing(configuration, queueInfo);
                        }
                        catch (Exception ex)
                        {
                            UnitOfWork.Logger.WriteError(ex, $"Error starting processing tasks for queue: {queueInfo.QueueName} at address: {queueInfo.ServerAddress}");
                            throw;
                        }
                    }
                }
            }
        }

        private void StartTaskForQueueProcessing(QueueVirtualServiceConfiguration configuration, QueueInfo queueInfo, string companyInternalId)
        {
            var taskName = $"{QueueVirtualServiceConfiguration.QueueProcessingTaskBaseName}-{queueInfo.ServerAddress}-{queueInfo.QueueName}";

            if (queueInfo is RabbitMQQueueInfo rabbitQueueInfo && !rabbitQueueInfo.VirtualHost.IsNullOrEmpty())
            {
                taskName += $"-{rabbitQueueInfo.VirtualHost}";
            }

            CreateTask(VirtualServiceName, taskName, BuildUnitOfWork(),
                   async (maxItemsPerIteration, maxIterations) =>
                   {
                       var maxThresholdForMessagesDequeue = configuration.MaxThresholdForMessagesDequeue ?? QueueVirtualServiceConfiguration.DefaultMaxThresholdForMessagesDequeue;
                       var delayWithoutMessagesToDisconnectMSec = configuration.DelayWithoutMessagesToDisconnectMSec ?? QueueVirtualServiceConfiguration.DefaultDelayWithoutMessagesToDisconnectMSec;
                       using (IQueueV1UnitOfWork internaluow = BuildQueueV1UnitOfWork())
                       {
                           await internaluow.ProcessQueueAsync(companyInternalId, queueInfo, maxItemsPerIteration, maxIterations, maxThresholdForMessagesDequeue, delayWithoutMessagesToDisconnectMSec, CancellationTokenSource.Token).ConfigureAwait(false);
                       }
                   },
                   configuration.QueueProcessing);
        }

        private void StartTaskForMessageProcessing(QueueVirtualServiceConfiguration configuration, QueueInfo queueInfo)
        {
            var taskName = $"{QueueVirtualServiceConfiguration.MessageProcessingTaskBaseName}-{queueInfo.ServerAddress}-{queueInfo.QueueName}";

            if (queueInfo is RabbitMQQueueInfo rabbitQueueInfo && !rabbitQueueInfo.VirtualHost.IsNullOrEmpty())
            {
                taskName += $"-{rabbitQueueInfo.VirtualHost}";
            }

            CreateTask(VirtualServiceName, taskName, BuildUnitOfWork(),
                   async (maxItemsPerIteration, maxIterations) =>
                   {
                       using (IQueueV1UnitOfWork internaluow = BuildQueueV1UnitOfWork())
                       {
                           await internaluow.ProcessMessagesAsync(queueInfo, maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                       }
                   },
                   configuration.MessageProcessing);
        }
    }
}