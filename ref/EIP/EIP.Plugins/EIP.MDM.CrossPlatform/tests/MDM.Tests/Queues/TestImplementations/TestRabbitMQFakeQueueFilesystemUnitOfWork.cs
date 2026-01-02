using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Queues;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.QuarterHourLoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Queueing;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Readings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Tests.Queues.TestImplementations;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.Queues
{
    public class TestRabbitMQFakeQueueFilesystemUnitOfWork : TestRabbitMQUnitOfWorkBase, IQueueV1UnitOfWork
    {
        public TestRabbitMQFakeQueueFilesystemUnitOfWork(IMdmUnitOfWork parent, int messageIntervalMsec, MdmHesPluginKind hesPluginKind, int nMessagesToPublish = 0)
            : base(parent)
        {
            InitUow(messageIntervalMsec, hesPluginKind, nMessagesToPublish);
        }

        public TestRabbitMQFakeQueueFilesystemUnitOfWork(IMdmContext context, int messageIntervalMsec, MdmHesPluginKind hesPluginKind, int nMessagesToPublish = 0)
            : base(context)
        {
            InitUow(messageIntervalMsec, hesPluginKind, nMessagesToPublish);
        }

        private void InitUow(int messageIntervalMsec, MdmHesPluginKind hesPluginKind, int nMessagesToPublish = 0)
        {
            MdmCommunicationsTraceExternalSystem externalSystem = MdmCommunicationsTraceExternalSystem.Unknown;
            if (MdmHesPluginKind.Zecca == hesPluginKind)
                externalSystem = MdmCommunicationsTraceExternalSystem.ZeccaHes;
            else if (MdmHesPluginKind.IBM == hesPluginKind)
                externalSystem = MdmCommunicationsTraceExternalSystem.IBMHes;
            else
                Assert.True(false, $"Unexpected Hes Plugin Kind: {hesPluginKind}");

            ExternalSystem = externalSystem;
            DefaultOperatorDescription = "TESTOPFAKENOF";
            HesPluginKind = hesPluginKind;

            _repoFileStorage = new DequeuedMessagesFileV1Repository() { UnitOfWork = this };

            _svcQueue = new Lazy<IQueueV1Service>(() =>
            {
                IHesPluginV1Repository repoHesPlugin = new HesPluginV1DbRepository() { UnitOfWork = this };
                IQueueV1Repository repoQueue = new TestQueueRepository(messageIntervalMsec, nMessagesToPublish) { UnitOfWork = this };
                IStandardHesIntegrationCommandV1Repository repoXml = new StandardHesIntegrationV1XmlRepository() { UnitOfWork = this };
                ICommandV1Repository repoCommands = new CommandV1DbRepository() { UnitOfWork = this };
                IQuarterHourLoadProfileRawDataV1Repository repoQuarterHourLoadProfilesRawData = new QuarterHourLoadProfileRawDataV1DbRepository() { UnitOfWork = this };
                IReadingRawDataV1Repository repoReadingsRawData = new ReadingRawDataV1DBRepository() { UnitOfWork = this };
                ICommandRawDataV1Repository repoBufferedCommands = new CommandRawDataV1DbRepository() { UnitOfWork = this };
                IWorkOrderV1Repository repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = this };

                var service = new RabbitMQQueueService(ExternalSystem, HesPluginKind, repoHesPlugin, _repoFileStorage, repoQueue, repoXml, repoCommands, repoQuarterHourLoadProfilesRawData, repoReadingsRawData, repoBufferedCommands, repoWorkOrders, DefaultOperatorDescription) { UnitOfWork = this };

                return service;
            });
        }

        public void StoreTestMessage(string messageContent, QueueInfo queueInfo)
        {
            var path = GetNormalizedQueuePath(string.Empty, queueInfo);
            _repoFileStorage.StoreMessage(path, messageContent);
        }

        public void ClearMessages(QueueInfo queueInfo)
        {
            var path = GetNormalizedQueuePath(string.Empty, queueInfo);
            int? nProcessedItems = 0;
            while (nProcessedItems != null)
            {
                nProcessedItems = _repoFileStorage.ReadAndProcessMessageItems(queueInfo, new Func<QueueInfo, string, int>((qinfo, msg) => { /* consume from filesystem */ return 0; }));
            }
        }
    }
}
