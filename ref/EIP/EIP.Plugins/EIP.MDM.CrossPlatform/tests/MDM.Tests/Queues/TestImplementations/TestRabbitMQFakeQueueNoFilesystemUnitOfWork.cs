using System;
using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Queues;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.QuarterHourLoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Readings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Tests.Queues.TestImplementations;

namespace Terranova.EIP.Plugin.MDM.Tests.Queues
{
    public class TestRabbitMQFakeQueueNoFilesystemUnitOfWork : TestRabbitMQUnitOfWorkBase, IQueueV1UnitOfWork
    {
        private TestQueueRepository _repoQueue;

        public TestRabbitMQFakeQueueNoFilesystemUnitOfWork(IMdmUnitOfWork parent, int messageIntervalMsec, MdmHesPluginKind hesKind, MdmCommunicationsTraceExternalSystem externalSystem, int nMessagesToPublish = 0)
            : base(parent)
        {
            InitUow(messageIntervalMsec, hesKind, externalSystem, nMessagesToPublish);
        }

        public TestRabbitMQFakeQueueNoFilesystemUnitOfWork(IMdmContext context, int messageIntervalMsec, MdmHesPluginKind hesKind, MdmCommunicationsTraceExternalSystem externalSystem, int nMessagesToPublish = 0)
            : base(context)
        {
            InitUow(messageIntervalMsec, hesKind, externalSystem, nMessagesToPublish);
        }

        private void InitUow(int messageIntervalMsec, MdmHesPluginKind hesKind, MdmCommunicationsTraceExternalSystem externalSystem, int nMessagesToPublish = 0)
        {
            ExternalSystem = externalSystem;
            DefaultOperatorDescription = "TESTOPFAKENOF";
            HesPluginKind = hesKind;

            _repoFileStorage = new TestDequeuedMessagesFileV1Repository() { UnitOfWork = this };

            _svcQueue = new Lazy<IQueueV1Service>(() =>
            {
                IHesPluginV1Repository repoHesPlugin = new HesPluginV1DbRepository() { UnitOfWork = this };
                _repoQueue = new TestQueueRepository(messageIntervalMsec, nMessagesToPublish) { UnitOfWork = this };
                IStandardHesIntegrationCommandV1Repository repoXml = new StandardHesIntegrationV1XmlRepository() { UnitOfWork = this };
                ICommandV1Repository repoCommands = new CommandV1DbRepository() { UnitOfWork = this };
                IQuarterHourLoadProfileRawDataV1Repository repoQuarterHourLoadProfilesRawData = new QuarterHourLoadProfileRawDataV1DbRepository() { UnitOfWork = this };
                IReadingRawDataV1Repository repoReadingsRawData = new ReadingRawDataV1DBRepository() { UnitOfWork = this };
                ICommandRawDataV1Repository repoBufferedCommands = new CommandRawDataV1DbRepository() { UnitOfWork = this };
                IWorkOrderV1Repository repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = this };

                var service = new RabbitMQQueueService(ExternalSystem, HesPluginKind, repoHesPlugin, _repoFileStorage, _repoQueue, repoXml, repoCommands, repoQuarterHourLoadProfilesRawData, repoReadingsRawData, repoBufferedCommands, repoWorkOrders, DefaultOperatorDescription) { UnitOfWork = this };

                return service;
            });
        }

        public void StoreTestMessage(string messageContent, QueueInfo queueInfo)
        {
            var path = GetNormalizedQueuePath(string.Empty, queueInfo);
            _repoFileStorage.StoreMessage(path, messageContent);
        }

        public List<string> GetSentMessages()
        {
            return _repoQueue.SentMessages;
        }

        public void ClearSentMessages()
        {
            _repoQueue.SentMessages.Clear();
        }
    }
}
