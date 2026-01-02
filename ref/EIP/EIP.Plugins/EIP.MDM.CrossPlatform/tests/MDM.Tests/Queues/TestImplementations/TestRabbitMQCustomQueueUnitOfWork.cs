using System;
using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues;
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

namespace Terranova.EIP.Plugin.MDM.Tests.Queues
{
    public class TestRabbitMQCustomQueueUnitOfWork : TestRabbitMQUnitOfWorkBase, IQueueV1UnitOfWork
    {
        private FakeTelemanagement _telemanagement;
        private TestQueueRepository _testQueueRepo;

        public TestRabbitMQCustomQueueUnitOfWork(IMdmContext context, int messageIntervalMsec, MdmHesPluginKind hesPluginKind, int nMessagesToPublish = 0, Func<int, int, IMdmUnitOfWork, IQueueV1Repository> getQueueRepository = null, int nNonGroupedMessagesToBuild = 1, bool fakeTelemanagement = true)
            : base(context)
        {
            if (MdmHesPluginKind.Zecca == hesPluginKind)
                ExternalSystem = MdmCommunicationsTraceExternalSystem.ZeccaHes;
            else if (MdmHesPluginKind.IBM == hesPluginKind)
                ExternalSystem = MdmCommunicationsTraceExternalSystem.IBMHes;
            DefaultOperatorDescription = "TESTOPFAKE";
            HesPluginKind = hesPluginKind;

            _repoFileStorage = new DequeuedMessagesFileV1Repository() { UnitOfWork = this };

            _svcQueue = new Lazy<IQueueV1Service>(() =>
            {
                IHesPluginV1Repository repoHesPlugin = new HesPluginV1DbRepository() { UnitOfWork = this };
                IQueueV1Repository repoQueue;
                if (getQueueRepository == null)
                {
                    repoQueue = new TestQueueRepository(messageIntervalMsec, nMessagesToPublish) { UnitOfWork = this };
                    _testQueueRepo = (TestQueueRepository)repoQueue;
                }
                else
                {
                    repoQueue = getQueueRepository(messageIntervalMsec, nMessagesToPublish, this);
                    if (repoQueue is TestQueueRepository tqr)
                    {
                        _testQueueRepo = tqr;
                    }
                    else
                    {
                        _testQueueRepo = null;
                    }
                }
                IStandardHesIntegrationCommandV1Repository repoXml = new StandardHesIntegrationV1XmlRepository() { UnitOfWork = this };
                ICommandV1Repository repoCommands = new CommandV1DbRepository() { UnitOfWork = this };
                IQuarterHourLoadProfileRawDataV1Repository repoQuarterHourLoadProfilesRawData = new QuarterHourLoadProfileRawDataV1DbRepository() { UnitOfWork = this };
                IReadingRawDataV1Repository repoReadingsRawData = new ReadingRawDataV1DBRepository() { UnitOfWork = this };
                ICommandRawDataV1Repository repoBufferedCommands = new CommandRawDataV1DbRepository() { UnitOfWork = this };
                IWorkOrderV1Repository repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = this };

                IQueueV1Service service;
                if (fakeTelemanagement)
                {
                    _telemanagement = new FakeTelemanagement(Context.Encryptor, nNonGroupedMessagesToBuild);

                    service = new RabbitMQFakeTelemanagementQueueService(ExternalSystem, HesPluginKind, repoHesPlugin, _repoFileStorage, repoQueue, repoXml, repoCommands, repoQuarterHourLoadProfilesRawData, repoReadingsRawData, repoBufferedCommands, repoWorkOrders, DefaultOperatorDescription, _telemanagement) { UnitOfWork = this };
                }
                else
                {
                    service = new RabbitMQQueueService(ExternalSystem, HesPluginKind, repoHesPlugin, _repoFileStorage, repoQueue, repoXml, repoCommands, repoQuarterHourLoadProfilesRawData, repoReadingsRawData, repoBufferedCommands, repoWorkOrders, DefaultOperatorDescription) { UnitOfWork = this };
                }

                return service;
            });
        }

        public void SetFirstProcactId(long id)
        {
            _telemanagement.SetFirstProcactId(id);
        }

        public int GetTotNonFailedMessages()
        {
            return _telemanagement.GetTotNonFailedMessages();
        }

        public List<string> GetNonFailedMessages()
        {
            return _telemanagement.GetNonFailedMessages();
        }

        public List<string> GetSentMessages()
        {
            if (_testQueueRepo == null)
                return new List<string>();

            return _testQueueRepo.SentMessages;
        }

        public string QueueName { get => _testQueueRepo?.QueueName; }
    }
}
