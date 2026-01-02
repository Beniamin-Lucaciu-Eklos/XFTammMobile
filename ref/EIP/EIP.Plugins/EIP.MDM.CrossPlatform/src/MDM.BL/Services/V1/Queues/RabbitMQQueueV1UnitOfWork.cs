using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.QuarterHourLoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Queueing;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Readings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Queues
{
    public class RabbitMQQueueV1UnitOfWork : QueueV1UnitOfWorkBase, IQueueV1UnitOfWork
    {
        public RabbitMQQueueV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcQueue = new Lazy<IQueueV1Service>(() =>
            {
                IHesPluginV1Repository repoHesPlugin = new HesPluginV1DbRepository() { UnitOfWork = this };
                IDequeuedMessagesV1Repository repoFileStorage = new DequeuedMessagesFileV1Repository() { UnitOfWork = this };
                IQueueV1Repository repoQueue = new RabbitMQQueueRepository() { UnitOfWork = this };
                IStandardHesIntegrationCommandV1Repository repoXml = new StandardHesIntegrationV1XmlRepository() { UnitOfWork = this };
                ICommandV1Repository repoCommands = new CommandV1DbRepository() { UnitOfWork = this };
                IQuarterHourLoadProfileRawDataV1Repository repoQuarterHourLoadProfilesRawData = new QuarterHourLoadProfileRawDataV1DbRepository() { UnitOfWork = this };
                IReadingRawDataV1Repository repoReadingsRawData = new ReadingRawDataV1DBRepository() { UnitOfWork = this };
                ICommandRawDataV1Repository repoBufferedCommands = new CommandRawDataV1DbRepository() { UnitOfWork = this };
                IWorkOrderV1Repository repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = this };

                var service = new RabbitMQQueueService(ExternalSystem, HesPluginKind, repoHesPlugin, repoFileStorage, repoQueue, repoXml, repoCommands, repoQuarterHourLoadProfilesRawData, repoReadingsRawData, repoBufferedCommands, repoWorkOrders, DefaultOperatorDescription) { UnitOfWork = this };

                return service;
            });
        }
    }
}