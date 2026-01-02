using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Queues;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;

namespace Terranova.EIP.Plugin.MDM.Tests.Queues.TestImplementations
{
    public class RabbitMQFakeTelemanagementQueueService : RabbitMQQueueService
    {
        private IMdmTelemanagementServices _telemanagement;
        public RabbitMQFakeTelemanagementQueueService(MdmCommunicationsTraceExternalSystem externalSystem, MdmHesPluginKind hesPluginKind, IHesPluginV1Repository repoHesPlugin, IDequeuedMessagesV1Repository repoDequeuedFiles, IQueueV1Repository repoQueue, IStandardHesIntegrationCommandV1Repository repoXml, ICommandV1Repository repoCommands, IQuarterHourLoadProfileRawDataV1Repository repoQuarterHourLoadProfilesRawData, IReadingRawDataV1Repository readingsRawDataRepository, ICommandRawDataV1Repository repoBufferedCommands, IWorkOrderV1Repository repoWorkOrders, string defaultOperatorDescription, IMdmTelemanagementServices telemanagement) : base(externalSystem, hesPluginKind, repoHesPlugin, repoDequeuedFiles, repoQueue, repoXml, repoCommands, repoQuarterHourLoadProfilesRawData, readingsRawDataRepository, repoBufferedCommands, repoWorkOrders, defaultOperatorDescription)
        {
            _telemanagement = telemanagement;
            SendTryCycleDelayMsec = 50;
        }

        protected override ProcessingCommands MarkAndBuildCommands(string companyInternalId, MdmHesPluginKind hesPluginKind, string queueName, int maxItems)
        {
            var result = new ProcessingCommands()
            {
                CommandsToSend = new List<QueueCommandV1>(),
                FailedCommands = new List<QueueCommandV1>()
            };

            if (queueName.IsNullOrWhiteSpace())
                return result;

            string baseQueueName = StandardHesIntegrationConstants.GetBaseQueueName(queueName);

            try
            {
                List<QueueCommandV1> commands;
                switch (baseQueueName)
                {
                    case StandardHesIntegrationConstants.LowVoltageNetworkInventoryRequestQueueName:
                        commands = _telemanagement.MarkAndBuildLowVoltageNetworkInventoryRequestsForStandardHesIntegration(hesPluginKind, maxItems);
                        SetProcessingCommandsByStatus(commands, result);
                        break;
                    case StandardHesIntegrationConstants.SupplyPointRequestQueueName:
                        commands = _telemanagement.MarkAndBuildMasterfileSupplyPointRequestsForStandardHesIntegration(hesPluginKind, maxItems);
                        SetProcessingCommandsByStatus(commands, result);
                        break;
                    case StandardHesIntegrationConstants.MeterRequestQueueName:
                        commands = _telemanagement.MarkAndBuildMasterfileMeterRequestsForStandardHesIntegration(hesPluginKind, maxItems);
                        SetProcessingCommandsByStatus(commands, result);
                        break;
                    case StandardHesIntegrationConstants.SupplyPointMeterInventoryRequestQueueName:
                        commands = _telemanagement.MarkAndBuildMasterfileSupplyPointMeterInventoryRequestsForStandardHesIntegration(hesPluginKind, maxItems);
                        SetProcessingCommandsByStatus(commands, result);
                        break;
                    case StandardHesIntegrationConstants.OperatorRequestQueueName:
                        commands = _telemanagement.MarkAndBuildMasterfileOperatorRequestsForStandardHesIntegration(hesPluginKind, maxItems);
                        SetProcessingCommandsByStatus(commands, result);
                        break;
                    case StandardHesIntegrationConstants.OperationalUnitRequestQueueName:
                        commands = _telemanagement.MarkAndBuildMasterfileOperationalUnitRequestsForStandardHesIntegration(hesPluginKind, maxItems);
                        SetProcessingCommandsByStatus(commands, result);
                        break;
                    case StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName:
                        commands = _telemanagement.MarkAndBuildCustomerManagementOrderRequestsForStandardHesIntegration(hesPluginKind, maxItems);
                        SetProcessingCommandsByStatus(commands, result);
                        break;
                    case StandardHesIntegrationConstants.ReadingOrderRequestQueueName:
                        commands = _telemanagement.MarkAndBuildGroupedReadingOrderRequestsForStandardHesIntegration(hesPluginKind, maxItems);
                        SetProcessingCommandsByStatus(commands, result);

                        var linkedFailedCommands = new List<QueueCommandV1>();
                        foreach (var failedCommand in result.FailedCommands)
                        {
                            if (!failedCommand.LinkedCommands.IsNullOrEmpty())
                            {
                                foreach (var linkedCmd in failedCommand.LinkedCommands)
                                {
                                    var linkedQueueCommand = new QueueCommandV1()
                                    {
                                        Command = linkedCmd,
                                        EnqueuingResponse = failedCommand.EnqueuingResponse,
                                    };
                                    linkedFailedCommands.Add(linkedQueueCommand);
                                }
                            }
                        }

                        var completeFailedList = result.FailedCommands.ToList();
                        completeFailedList.AddRange(linkedFailedCommands);
                        result.FailedCommands = completeFailedList;
                        break;
                    case StandardHesIntegrationConstants.UnplannedOrderResponseQueueName:
                        commands = _telemanagement.MarkAndBuildUnplannedOrderResponsesForStandardHesIntegration(hesPluginKind, maxItems);
                        SetProcessingCommandsByStatus(commands, result);
                        break;
                    default:
                        throw new Exception($"Unexpected queue name not managed for command sending: {queueName}");
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Error while marking and building commands", QueueLogTags.EnqueueCommand);

                if (UnitOfWork.ConnectionState != TrnConnectionState.Open)
                    throw;
            }

            return result;
        }

        private void SetProcessingCommandsByStatus(List<QueueCommandV1> commands, ProcessingCommands result)
        {
            result.CommandsToSend = commands.Where(cmd => cmd.EnqueuingResponse?.Status != MdmCommandRequestedStatus.Failed);
            result.FailedCommands = commands.Where(cmd => cmd.EnqueuingResponse?.Status == MdmCommandRequestedStatus.Failed);
        }
    }
}
