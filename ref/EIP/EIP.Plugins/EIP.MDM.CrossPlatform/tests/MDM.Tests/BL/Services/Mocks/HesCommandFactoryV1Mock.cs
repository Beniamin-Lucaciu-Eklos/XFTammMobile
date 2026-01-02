using HesTerranova;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands.Hes;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services.Mocks
{
    public class HesCommandFactoryV1Mock : IHesCommandFactoryV1
    {
        public ICommandV1HesRepository CreateHesCommandRepository(InternalHesPluginMainInfoV1 plugin, IMdmUnitOfWork uow)
        {
            switch (plugin.Kind)
            {
                case MdmHesPluginKind.Terranova:
                    return new CommandV1HesTerranovaRepositoryMock(uow);

                case MdmHesPluginKind.EnelTwoBeat:
                    return new CommandV1HesEnelTwoBeatRepositoryMock(uow);

                default:
                    throw new TrnNotSupportedException($"{nameof(CreateHesCommandRepository)}: Device commands on Hes {plugin.Kind} not supported!");
            }
        }
    }

    public class CommandV1HesTerranovaRepositoryMock : ICommandV1HesRepository
    {
        private IMdmUnitOfWork UnitOfWork;

        public CommandV1HesTerranovaRepositoryMock(IMdmUnitOfWork uow)
        {
            UnitOfWork = uow;
        }

        public DeviceCommunicationTestOutcomeV1 SendCommunicationTestRequest(string hesTicket, DeviceCommunicationTestRequestV1 clientRequest)
        {
            CommandForUnknownDeviceRequest request = CommandV1HesTerranovaMappingHelper.BuildRequest(clientRequest, hesTicket, UnitOfWork.Context);

            DateTime requestSentDate = DateTime.Now;

            CommandForUnknownDeviceResponse hesResponse = new CommandForUnknownDeviceResponse() { CommandForUnknownDeviceResult = new Guid(hesTicket) };

            DeviceCommunicationTestOutcomeV1 result = new DeviceCommunicationTestOutcomeV1()
            {
                RequestSentDate = requestSentDate,
                RequestRawContent = request.SerializeAsJson(UnitOfWork.Context),
                ResponseRawContent = hesResponse.SerializeAsJson(UnitOfWork.Context),
                ResponseTicket = hesResponse.CommandForUnknownDeviceResult.ToString()
            };

            return result;
        }

        public QueueCommandV1 Enqueue(InternalCommandHesV1 command, string serverFeaturesRaw)
        {
            throw new NotImplementedException();
        }

        public List<QueueCommandV1> EnqueueGrouped(List<InternalCommandHesV1> commands, string serverFeaturesRaw)
        {
            throw new NotImplementedException();
        }

        public List<QueueCommandV1> EnqueueForDataset(List<InternalCommandHesV1> command, string marker = null, string serverFeaturesRaw = null)
        {
            throw new NotImplementedException();
        }
    }

    public class CommandV1HesEnelTwoBeatRepositoryMock : ICommandV1HesRepository
    {
        private IMdmUnitOfWork UnitOfWork;

        public CommandV1HesEnelTwoBeatRepositoryMock(IMdmUnitOfWork uow)
        {
            UnitOfWork = uow;
        }

        public DeviceCommunicationTestOutcomeV1 SendCommunicationTestRequest(string hesTicket, DeviceCommunicationTestRequestV1 clientRequest)
        {
            throw new NotImplementedException("Communication test not supported by EnelTwoBeat Hes");
        }

        public QueueCommandV1 Enqueue(InternalCommandHesV1 command, string serverFeaturesRaw)
        {
            throw new NotImplementedException();
        }

        public List<QueueCommandV1> EnqueueGrouped(List<InternalCommandHesV1> commands, string serverFeaturesRaw)
        {
            throw new NotImplementedException();
        }

        public List<QueueCommandV1> EnqueueForDataset(List<InternalCommandHesV1> command, string marker = null, string serverFeaturesRaw = null)
        {
            throw new NotImplementedException();
        }
    }
}
