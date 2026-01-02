using HesTerranova;
using SimpleOrm;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.WebServiceClients.Terranova;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands.Hes
{
    public class CommandV1HesTerranovaRepository : HesTerranovaClientProxyLogger, ICommandV1HesRepository
    {
        //private ITrnUnitOfWork UnitOfWork { get; }

        public CommandV1HesTerranovaRepository(InternalHesPluginMainInfoV1 plugin, IMdmUnitOfWork uow) : base(plugin, uow)
        {
            //UnitOfWork = uow;
        }

        [Obsolete("Use EnqueueForDataset")]
        public QueueCommandV1 Enqueue(InternalCommandHesV1 command, string serverFeaturesRaw)
        {
            QueueCommandV1 queueCommand = new QueueCommandV1
            {
                Command = command,
                EnqueuingResponse = new CommandEnqueuingResponseV1()
                {
                    Id = command.Id,
                }
            };

            try
            {
                var request = CommandV1HesTerranovaMappingHelper.BuildRequestForSingleSending(command, UnitOfWork.Context);

                var requestRawContent = request.TrySerializeAsJson(UnitOfWork.Context);

                FillResponseWithRequestInfo(queueCommand.EnqueuingResponse, DateTime.Now, requestRawContent);

                // var hesResponse = Client.ConfiguraPDR(request);
                var hesResponse = InvokeConfiguraPDRAndLogTrace(request);
                var trnResponse = CommandV1HesTerranovaMappingHelper.Map(hesResponse, UnitOfWork.Context);

                var responseRawContent = trnResponse.TrySerializeAsJson(UnitOfWork.Context);

                if (trnResponse.IsAccepted())
                {
                    MdmCommandRequestedStatus status = CommandV1HesTerranovaMappingHelper.WaitForDeviceOutcome(command.Code) ? MdmCommandRequestedStatus.Delivered : MdmCommandRequestedStatus.Completed;
                    if (status == MdmCommandRequestedStatus.Completed)
                    {
                        trnResponse.ExecutionDate = DateTime.Now;
                        responseRawContent = trnResponse.TrySerializeAsJson(UnitOfWork.Context);
                    }

                    FillResponseForSentCommand(queueCommand.EnqueuingResponse, status, DateTime.Now, responseRawContent, null);

                    UnitOfWork.Logger.WriteInfo($"Successfully sent command ({command?.CleanId}). Sent message: {Environment.NewLine}{request.TrySerializeAsJson(UnitOfWork.Context)}{Environment.NewLine} Response message: {Environment.NewLine}{responseRawContent}{Environment.NewLine}", TerranovaHesLogTags.EnqueueCommand);
                }
                else if (trnResponse.IsUndelivered())
                {
                    UnitOfWork.Logger.WriteInfo($"Undelivered command ({command?.CleanId}). Sent message: {Environment.NewLine}{request.TrySerializeAsJson(UnitOfWork.Context)}{Environment.NewLine} Response message: {Environment.NewLine}{responseRawContent}{Environment.NewLine}", TerranovaHesLogTags.EnqueueCommand);

                    var failureInfo = CommandV1HesTerranovaMappingHelper.MapCommandFailureInfo(trnResponse);

                    FillResponseForUndeliveredCommand(queueCommand.EnqueuingResponse, failureInfo);
                }
                else
                {
                    var failureInfo = CommandV1HesTerranovaMappingHelper.MapCommandFailureInfo(trnResponse);

                    FillResponseForSentCommand(queueCommand.EnqueuingResponse, MdmCommandRequestedStatus.Failed, DateTime.Now, responseRawContent, failureInfo);

                    UnitOfWork.Logger.WriteInfo($"Rejected command ({command?.CleanId}). Sent message: {Environment.NewLine}{request.TrySerializeAsJson(UnitOfWork.Context)}{Environment.NewLine} Response message: {Environment.NewLine}{responseRawContent}{Environment.NewLine}", TerranovaHesLogTags.EnqueueCommand);
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Error while sending command ({command?.CleanId})", TerranovaHesLogTags.EnqueueCommand);

                var failureInfo = new CommandFailureInfoV1() { Code = MdmCommandErrorCode.GenericError, Message = ex.Message };

                FillResponseForUndeliveredCommand(queueCommand.EnqueuingResponse, failureInfo);
            }

            return queueCommand;
        }

        private Tuple<QueueCommandV1, CommandRequestParameter> BuildDataForSendCommand(InternalCommandHesV1 command)
        {
            var queueCommand = BuildQueueCommand(command);

            var request = CommandV1HesTerranovaMappingHelper.BuildRequestForMultipleSending(command, UnitOfWork.Context);

            var requestRawContent = request.TrySerializeAsJson(UnitOfWork.Context);

            FillResponseWithRequestInfo(queueCommand.EnqueuingResponse, DateTime.Now, requestRawContent);

            return new Tuple<QueueCommandV1, CommandRequestParameter>(queueCommand, request);
        }

        private QueueCommandV1 BuildQueueCommand(InternalCommandHesV1 command)
        {
            var queueCommand = new QueueCommandV1
            {
                Command = command,
                EnqueuingResponse = new CommandEnqueuingResponseV1() { Id = command.Id }
            };

            return queueCommand;
        }

        public List<QueueCommandV1> EnqueueForDataset(List<InternalCommandHesV1> commands, string marker = null, string serverFeaturesRaw = null)
        {
            string logBase = "EnqueueForDataset commands";
            Func<QueueCommandV1, string, string> getLogForSentInfo = (qc, resRaw) =>
            {
                return $"Sent message: {Environment.NewLine}{qc.EnqueuingResponse.RequestContent.TrySerializeAsJson(UnitOfWork.Context)}{Environment.NewLine} Response message: {Environment.NewLine}{resRaw}{Environment.NewLine}";
            };

            var queueCommands = new Dictionary<Guid, QueueCommandV1>();
            var requestsParameter = new List<CommandRequestParameter>();

            try
            {
                foreach (var command in commands)
                {
                    try
                    {
                        var data = BuildDataForSendCommand(command);

                        queueCommands.Add(command.HesTicket.Value, data.Item1);
                        requestsParameter.Add(data.Item2);
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex, $"Error while building command ({command.CleanId})", TerranovaHesLogTags.EnqueueCommand, command.CleanId, command.RemoteReadingId, command.DeviceSerialNumber);

                        var queueCommand = BuildQueueCommand(command);
                        var failureInfo = new CommandFailureInfoV1() { Code = MdmCommandErrorCode.GenericError, Message = ex.Message };

                        FillResponseForWrongCommandUnsendable(queueCommand.EnqueuingResponse, failureInfo);

                        queueCommands.Add(command.HesTicket.Value, queueCommand);
                    }
                }

                var multipleRequest = new ConfiguraPdrMultipliRequest()
                {
                    requests = requestsParameter.ToArray()
                };

                // var hesResults = Client.ConfiguraPdrMultipli(multipleRequest);
                var hesResults = InvokeConfiguraPdrMultipliAndLogTrace(multipleRequest);

                foreach (var queueCommand in queueCommands)
                {
                    if (queueCommand.Value.EnqueuingResponse != null && queueCommand.Value.EnqueuingResponse.Status.HasValue && queueCommand.Value.EnqueuingResponse.Status == MdmCommandRequestedStatus.Failed)
                        continue;

                    try
                    {
                        var hesResponse = hesResults.ConfiguraPdrMultipliResult.First(x => x.TKT == queueCommand.Key);

                        var trnResponse = CommandV1HesTerranovaMappingHelper.Map(hesResponse, UnitOfWork.Context);

                        var responseRawContent = trnResponse.TrySerializeAsJson(UnitOfWork.Context);

                        if (trnResponse.IsAccepted())
                        {
                            UnitOfWork.Logger.WriteInfo($"Successfully sent command ({queueCommand.Value.Command.CleanId}). {getLogForSentInfo(queueCommand.Value, responseRawContent)}", TerranovaHesLogTags.EnqueueCommand, queueCommand.Value.Command.CleanId, queueCommand.Value.Command.RemoteReadingId, queueCommand.Value.Command.DeviceSerialNumber);

                            MdmCommandRequestedStatus status = CommandV1HesTerranovaMappingHelper.WaitForDeviceOutcome(queueCommand.Value.Command.Code) ? MdmCommandRequestedStatus.Delivered : MdmCommandRequestedStatus.Completed;
                            if (status == MdmCommandRequestedStatus.Completed)
                            {
                                trnResponse.ExecutionDate = DateTime.Now;
                                responseRawContent = trnResponse.TrySerializeAsJson(UnitOfWork.Context);
                            }

                            FillResponseForSentCommand(queueCommand.Value.EnqueuingResponse, status, DateTime.Now, responseRawContent, null);
                        }
                        else if (trnResponse.IsUndelivered())
                        {
                            UnitOfWork.Logger.WriteInfo($"Undelivered command ({queueCommand.Value.Command.CleanId}). {getLogForSentInfo(queueCommand.Value, responseRawContent)}", TerranovaHesLogTags.EnqueueCommand, queueCommand.Value.Command.CleanId, queueCommand.Value.Command.RemoteReadingId, queueCommand.Value.Command.DeviceSerialNumber);

                            var failureInfo = CommandV1HesTerranovaMappingHelper.MapCommandFailureInfo(trnResponse);

                            FillResponseForUndeliveredCommand(queueCommand.Value.EnqueuingResponse, failureInfo);
                        }
                        else
                        {
                            UnitOfWork.Logger.WriteWarning($"Rejected command ({queueCommand.Value.Command?.CleanId}). {getLogForSentInfo(queueCommand.Value, responseRawContent)}", TerranovaHesLogTags.EnqueueCommand, queueCommand.Value.Command.CleanId, queueCommand.Value.Command.RemoteReadingId, queueCommand.Value.Command.DeviceSerialNumber);

                            var failureInfo = CommandV1HesTerranovaMappingHelper.MapCommandFailureInfo(trnResponse);

                            FillResponseForSentCommand(queueCommand.Value.EnqueuingResponse, MdmCommandRequestedStatus.Failed, DateTime.Now, responseRawContent, failureInfo);
                        }
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex, $"Error while verify result of sent command ({queueCommand.Value.Command.CleanId})", TerranovaHesLogTags.EnqueueCommand, queueCommand.Value.Command.CleanId, queueCommand.Value.Command.RemoteReadingId, queueCommand.Value.Command.DeviceSerialNumber);

                        var failureInfo = new CommandFailureInfoV1() { Code = MdmCommandErrorCode.GenericError, Message = ex.Message };
                        FillResponseForUndeliveredCommand(queueCommand.Value.EnqueuingResponse, failureInfo);
                    }
                }

                var successfullySentCommands = queueCommands.Where(tt => tt.Value.EnqueuingResponse.Status.HasValue && (tt.Value.EnqueuingResponse.Status.Value == MdmCommandRequestedStatus.Completed || tt.Value.EnqueuingResponse.Status.Value == MdmCommandRequestedStatus.Delivered)).Select(tt => tt.Key).ToArray();
                var rejectedCommands = queueCommands.Where(tt => tt.Value.EnqueuingResponse.Status.HasValue && tt.Value.EnqueuingResponse.Status.Value == MdmCommandRequestedStatus.Failed).Select(tt => tt.Key).ToArray();
                var undeliveredCommands = queueCommands.Where(tt => !tt.Value.EnqueuingResponse.Status.HasValue).Select(tt => tt.Key).ToArray();


                UnitOfWork.Logger.WriteDebug($"{logBase}: successfully sent {successfullySentCommands.Length} commands with marker {marker}", TerranovaHesLogTags.EnqueueCommand);
                UnitOfWork.Logger.WriteDebug($"{logBase}: rejected {successfullySentCommands.Length} commands with marker {marker}", TerranovaHesLogTags.EnqueueCommand);
                UnitOfWork.Logger.WriteDebug($"{logBase}: undeliveredCommands {successfullySentCommands.Length} commands with marker {marker}", TerranovaHesLogTags.EnqueueCommand);

            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Error while sending command with marker {marker}", TerranovaHesLogTags.EnqueueCommand);

                var failureInfo = new CommandFailureInfoV1() { Code = MdmCommandErrorCode.GenericError, Message = ex.Message };
                queueCommands.Each(queueCommand =>
                        {
                            FillResponseForUndeliveredCommand(queueCommand.Value.EnqueuingResponse, failureInfo);
                        });
            }

            return queueCommands.Select(tt => tt.Value).ToList();
        }

        private void FillResponseWithRequestInfo(CommandEnqueuingResponseV1 response, DateTime requestSentDate, string sentRawContent)
        {
            response.RequestContent = new CommandRequestContentV1() { Target = MdmCommandRequestTarget.TerranovaHes, Raw = sentRawContent, Address = Settings.Address };
            response.RequestSentDate = requestSentDate;
        }

        private void FillResponseForSentCommand(CommandEnqueuingResponseV1 response, MdmCommandRequestedStatus status, DateTime answerDate, string answerRawContent, CommandFailureInfoV1 failureInfo)
        {
            response.Status = status;
            response.RequestAnswerDate = answerDate;
            response.RequestAnswerContent = new CommandAnswerContentV1() { Source = MdmCommandAnswerSource.TerranovaHes, Raw = answerRawContent, Address = Settings.Address };
            response.FailureInfo = failureInfo;

            if (status == MdmCommandRequestedStatus.Completed)
            {
                response.OutcomeContent = new CommandOutcomeContentV1 { Source = MdmCommandOutcomeSource.TammHesResponse, Raw = answerRawContent, Address = Settings.Address };
                response.OutcomeDate = DateTime.Now;
            }
        }

        private void FillResponseForWrongCommandUnsendable(CommandEnqueuingResponseV1 response, CommandFailureInfoV1 failureInfo)
        {
            response.Status = MdmCommandRequestedStatus.Failed;
            response.FailureInfo = failureInfo;
        }

        private void FillResponseForUndeliveredCommand(CommandEnqueuingResponseV1 response, CommandFailureInfoV1 failureInfo)
        {
            response.FailureInfo = failureInfo;
        }

        public DeviceCommunicationTestOutcomeV1 SendCommunicationTestRequest(string hesTicket, DeviceCommunicationTestRequestV1 clientRequest)
        {
            try
            {
                CommandForUnknownDeviceRequest request = CommandV1HesTerranovaMappingHelper.BuildRequest(clientRequest, hesTicket, UnitOfWork.Context);

                DateTime requestSentDate = DateTime.Now;

                // CommandForUnknownDeviceResponse hesResponse = Client.CommandForUnknownDevice(request);
                CommandForUnknownDeviceResponse hesResponse = InvokeCommandForUnknownDeviceAndLogTrace(request);

                DeviceCommunicationTestOutcomeV1 result = new DeviceCommunicationTestOutcomeV1()
                {
                    RequestSentDate = requestSentDate,
                    RequestRawContent = request.SerializeAsJson(UnitOfWork.Context),
                    ResponseRawContent = hesResponse.SerializeAsJson(UnitOfWork.Context),
                    ResponseTicket = hesResponse.CommandForUnknownDeviceResult.ToString(),
                };

                return result;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Error while sending communication test request ({hesTicket})");
                throw ex;
            }
        }

        public List<QueueCommandV1> EnqueueGrouped(List<InternalCommandHesV1> commands, string serverFeaturesRaw)
        {
            throw new TrnNotSupportedException("Must use EnqueueForDataset for Terranova Hes");
        }
    }
}
