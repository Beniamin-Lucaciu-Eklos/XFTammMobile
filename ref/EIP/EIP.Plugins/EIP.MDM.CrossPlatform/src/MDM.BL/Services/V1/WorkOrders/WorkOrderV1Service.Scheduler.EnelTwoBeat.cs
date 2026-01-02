using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanySettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointData;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.Massive;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointData;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders
{
    public partial class WorkOrderV1Service
    {
        private List<QueueCommandV1> BuildQueueCommandsForEnelTwoBeatGroupedCommandsStrategy(List<InternalCommandHesV1> commands)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"BuildQueueCommandsForEnelTwoBeatGroupedCommandsStrategy: {message}";
            };

            List<QueueCommandV1> commandResponses = new List<QueueCommandV1>();

            InternalHesPluginV1 plugin = null;

            //Cerco il primo plugin configurato, pezza momentanea (il plugin va determinato prima di arrivare all'invio a gruppi!)
            foreach (var command in commands)
            {
                try
                {
                    if (!command.HesPluginId.IsNullOrEmpty())
                        plugin = UnitOfWork.Masterfiles.LoadHesPlugin(command.HesPluginId);

                    if (plugin == null)
                        plugin = LoadPluginByDeviceSerialNumberOrSupplyPointCodeOrCompanyDefault(command.DeviceSerialNumber, command.SupplyPointCode, command.CompanyId);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(GetCompleteLogMessage($"Unable to load Plugin for command ({command.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}). Errore: {ex.Message}"));

                    plugin = null;
                }

                if (plugin != null)
                    break;
            }

            if (plugin == null)
            {
                string message = $"Could not send grouped command. Target plugin not found.";
                UnitOfWork.Logger.WriteError(GetCompleteLogMessage(message));

                throw new InvalidOperationException(message);
            }

            ICommandV1HesRepository commandRepository = CommandV1HesResolver.LoadHesCommandV1Repository(plugin, UnitOfWork);

            //send command group on chunks of 500 items each
            IEnumerable<IEnumerable<InternalCommandHesV1>> commandGroupPartitioned = commands.Partition(MdmConstants.DefaultEnqueueForEnelTwoBeatGroupedRequestChunkSize);

            foreach (List<InternalCommandHesV1> commandGroup in commandGroupPartitioned)
            {
                try
                {
                    UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"InternalCommandHesV1: send command group to Hes of {commandGroup?.Count} items"));

                    List<QueueCommandV1> queueCommands = commandRepository.EnqueueGrouped(commandGroup, plugin.PrimaryAddressFeatures);

                    // return only a response, containing the grouped XML request
                    QueueCommandV1 queueCommand = queueCommands.First();
                    queueCommand.LinkedCommands = queueCommands.Select(r => r.Command).ToList();

                    commandResponses.Add(queueCommand);

                    UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"InternalCommandHesV1: update Status to command group of {commandGroup?.Count} items"));

                    if (plugin.Kind != MdmHesPluginKind.EnelTwoBeat)
                    {
                        queueCommands.ForEach(q =>
                        {
                            InternalCommandHesV1 command = commandGroup.Where(c => c.HesTicket == q.Command.HesTicket).First();
                            UpdateCommandByResponse(command, q.EnqueuingResponse);
                        });
                    }
                }
                catch (Exception ex)
                {
                    CommandEnqueuingResponseV1 failureResponse = new CommandEnqueuingResponseV1()
                    {
                        Status = MdmCommandRequestedStatus.Failed,
                        FailureInfo = new CommandFailureInfoV1()
                        {
                            Code = MdmCommandErrorCode.GenericError,
                            Message = ex.Message
                        }
                    };

                    // Note: cancel the ticket assigned to the command in the Enqueue method
                    commandGroup.ForEach(c => c.HesTicket = null);

                    UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage($"InternalCommandHesV1 command group ({commandGroup.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}): {failureResponse?.FailureInfo?.Message}"));

                    if (plugin.Kind != MdmHesPluginKind.EnelTwoBeat)
                    {
                        commandGroup.ForEach(c => UpdateCommandByResponse(c, failureResponse));
                    }

                    continue;
                }
            }

            return commandResponses;
        }

        [Obsolete]
        private List<QueueCommandV1> EnqueueForSingleCommandStrategy(List<InternalCommandHesV1> commands)
        {

            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"EnqueueForHesSingle: {message}";
            };

            List<QueueCommandV1> queueCommands = new List<QueueCommandV1>();

            foreach (var command in commands)
            {
                InternalHesPluginV1 plugin = null;

                try
                {
                    plugin = LoadPluginByDeviceSerialNumberOrSupplyPointCodeOrCompanyDefault(command.DeviceSerialNumber, command.SupplyPointCode, command.CompanyId);

                    if (plugin == null || (plugin.Kind != MdmHesPluginKind.EnelTwoBeat))
                    {
                        string commandMainInfoMessage = $"(Id: {command.Id} Serial number: {command.DeviceSerialNumber} Pdm: {command.SupplyPointCode})";
                        string message = plugin == null ? $"Could not send command {commandMainInfoMessage}." : $"Could not send command {commandMainInfoMessage}. Service not supported by Enel TB Hes.";

                        UnitOfWork.Logger.WriteError(GetCompleteLogMessage(message));

                        throw new InvalidOperationException(message);
                    }

                    ICommandV1HesRepository commandRepository = CommandV1HesResolver.LoadHesCommandV1Repository(plugin, UnitOfWork);

                    QueueCommandV1 queueCommand = commandRepository.Enqueue(command, plugin.PrimaryAddressFeatures);

                    if (plugin.Kind != MdmHesPluginKind.EnelTwoBeat)
                    {
                        UpdateCommandByResponse(command, queueCommand.EnqueuingResponse);
                    }

                    queueCommands.Add(queueCommand);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex);

                    try
                    {
                        CommandEnqueuingResponseV1 failureResponse = new CommandEnqueuingResponseV1()
                        {
                            Status = MdmCommandRequestedStatus.Failed,
                            FailureInfo = new CommandFailureInfoV1()
                            {
                                Code = MdmCommandErrorCode.GenericError,
                                Message = ex.Message
                            }
                        };

                        queueCommands.Add(new QueueCommandV1 { Command = command, EnqueuingResponse = failureResponse });

                        if (plugin != null && plugin.Kind != MdmHesPluginKind.EnelTwoBeat)
                        {
                            UpdateCommandByResponse(command, failureResponse);
                        }
                    }
                    catch (Exception exSavingFailure)
                    {
                        UnitOfWork.Logger.WriteError(exSavingFailure);
                    }

                    continue;
                }
                finally
                {
                    if (command.WorkOrder != null && !command.WorkOrder.Id.IsNullOrEmpty() && plugin != null && plugin.Kind != MdmHesPluginKind.EnelTwoBeat)
                    {
                        WorkOrderFailureInfoV1 failureInfo = null;

                        if (command.Status == MdmCommandStatus.Failed)
                        {
                            failureInfo = new WorkOrderFailureInfoV1()
                            {
                                Code = command.FailureInfo?.Code,
                                Message = command.FailureInfo?.Message,
                            };
                        }

                        var log = InternalWorkOrderLogV1.Create(MdmWorkOrderPhaseKind.RequestSent, command.Code, command.WorkOrder.Id, DateTime.Now, null, MdmWorkOrderSoftwareCode.Tamm, MdmWorkOrderSoftwareCode.HesGeneric, command.Status != MdmCommandStatus.Failed, failureInfo, MdmConstants.DefaultOperatorDescriptionForScheduler);
                        SafeCreateLog(log);
                    }
                }
            }

            return queueCommands;
        }

        public List<QueueCommandV1> MarkAndBuildSingleSendStrategyWorkOrderCommandsForEnelTwoBeatQueues(int maxItemsPerIteration)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"{nameof(MarkAndBuildSingleSendStrategyWorkOrderCommandsForEnelTwoBeatQueues)}: {message}";
            };

            maxItemsPerIteration = ApplyDefaultMaxIterationsIfNeeded(maxItemsPerIteration);

            Func<List<InternalCommandHesV1>> Mark = () =>
            {
                var markedCmds = new List<InternalCommandHesV1>();

                var marker = GetNewProcessingMarker();

                var workOrderCodesForWS = EnelTwoBeatHelper.WorkOrderCodesForWS;

                var filterWorkOrder = new TrnStringArrayFilter(workOrderCodesForWS.ToArray()) { Mode = TrnFilterMode.NotEqual };

                var standardCmds = _repoCommands.MarkWorkOrderCommandsToSend(marker, MdmHesPluginKind.EnelTwoBeat, null, filterWorkOrder, null, new TrnBooleanFilter(false), false, maxItemsPerIteration);
                if (!standardCmds.IsNullOrEmpty())
                    markedCmds.AddRange(standardCmds);

                var workOrderCodesToExclude = new List<string> {
                    MdmWorkOrderCode.DataReading
                };
                foreach (var wsWorkOrderCode in workOrderCodesForWS)
                {
                    workOrderCodesToExclude.Add(wsWorkOrderCode);
                }

                var filtersMassiveWo = new InternalMassiveWorkOrderV1Filters()
                {
                    Status = new TrnEnumFilter<MdmMassiveWorkOrderStatus>(MdmMassiveWorkOrderStatus.InProgress),
                    Code = new TrnStringArrayFilter(workOrderCodesToExclude.ToArray()) { Mode = TrnFilterMode.NotEqual },
                };

                var massiveWorkOrders = _repoMassiveWorkOrders.Search(filtersMassiveWo, new TrnSearchSettingsV1());

                foreach (var imwo in massiveWorkOrders)
                {
                    marker = GetNewProcessingMarker();

                    var massiveCmds = _repoCommands.MarkWorkOrderCommandsToSend(marker, MdmHesPluginKind.EnelTwoBeat, null, null, new TrnStringFilter(imwo.Id), null, false, maxItemsPerIteration);
                    if (!massiveCmds.IsNullOrEmpty())
                        markedCmds.AddRange(massiveCmds);
                }

                marker = GetNewProcessingMarker();

                var cancellationCmds = _repoCommands.MarkWorkOrderAdditionalCommandsToSend(marker, MdmHesPluginKind.EnelTwoBeat, new TrnStringArrayFilter(MdmCommandCode.Cancellation), new TrnEnumArrayFilter<MdmCommandStatus>(MdmCommandStatus.Pending), true, null, new TrnBooleanFilter(false), false, maxItemsPerIteration);
                if (!cancellationCmds.IsNullOrEmpty())
                    markedCmds.AddRange(cancellationCmds);

                return markedCmds;
            };

            var queueCommands = MarkAndBuildSingleSendStrategyCommandsForEnelTwoBeat(Mark, GetCompleteLogMessage, CommandTargetTechnology.Queue);
            return queueCommands;
        }

        public List<QueueCommandV1> MarkAndBuildSingleSendStrategyWorkOrderCommandsForEnelTwoBeatWS(int maxItemsPerIteration)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"{nameof(MarkAndBuildSingleSendStrategyWorkOrderCommandsForEnelTwoBeatWS)}: {message}";
            };

            maxItemsPerIteration = ApplyDefaultMaxIterationsIfNeeded(maxItemsPerIteration);

            Func<List<InternalCommandHesV1>> Mark = () =>
            {
                var markedCmds = new List<InternalCommandHesV1>();

                var marker = GetNewProcessingMarker();

                var workOrderCodesForWS = EnelTwoBeatHelper.WorkOrderCodesForWS.ToArray();
                var filterStandardCmds = new TrnStringArrayFilter(workOrderCodesForWS)
                {
                    Mode = TrnFilterMode.Equal
                };

                var standardCmds = _repoCommands.MarkWorkOrderCommandsToSend(marker, MdmHesPluginKind.EnelTwoBeat, null, filterStandardCmds, null, new TrnBooleanFilter(false), false, maxItemsPerIteration);
                if (!standardCmds.IsNullOrEmpty())
                    markedCmds.AddRange(standardCmds);

                return markedCmds;
            };

            var queueCommands = MarkAndBuildSingleSendStrategyCommandsForEnelTwoBeat(Mark, GetCompleteLogMessage, CommandTargetTechnology.WebService);
            return queueCommands;
        }

        public List<QueueCommandV1> MarkAndBuildSingleSendStrategyWorkForceOrderCommandsForEnelTwoBeat(int maxItemsPerIteration)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"MarkAndBuildSingleSendStrategyWorkForceOrderCommandsForEnelTwoBeat: {message}";
            };

            maxItemsPerIteration = ApplyDefaultMaxIterationsIfNeeded(maxItemsPerIteration);

            Func<List<InternalCommandHesV1>> Mark = () =>
            {
                var marker = GetNewProcessingMarker();

                var markedCmds = _repoCommands.MarkWorkForceOrderCommandsToSend(marker, maxItemsPerIteration);

                return markedCmds;
            };

            var queueCommands = MarkAndBuildSingleSendStrategyCommandsForEnelTwoBeat(Mark, GetCompleteLogMessage, CommandTargetTechnology.Queue);
            return queueCommands;
        }

        private List<QueueCommandV1> MarkAndBuildSingleSendStrategyCommandsForEnelTwoBeat(Func<List<InternalCommandHesV1>> Mark, Func<string, string> GetCompleteLogMessage, CommandTargetTechnology commandTargetTechnology)
        {
            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

            var queueCommands = new List<QueueCommandV1>();

            try
            {
                var markedCmds = Mark();

                if (markedCmds.IsNullOrEmpty())
                {
                    UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"No commands found!"));
                }
                else
                {
                    List<QueueCommandV1> queueCmds = UnitOfWork.Telemanagement.BuildQueueCommandsForEnelTwoBeatSingleSendStrategy(markedCmds, commandTargetTechnology);

                    queueCommands.AddRange(queueCmds);
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage($"Unable to mark commands!"));
                throw;
            }

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));

            return queueCommands;
        }

        public List<QueueCommandV1> MarkAndBuildGroupedSendStrategyWorkOrderCommandsForEnelTwoBeat(int maxItemsPerIteration)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"MarkAndBuildGroupedSendStrategyWorkOrderCommandsForEnelTwoBeat: {message}";
            };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

            maxItemsPerIteration = ApplyDefaultMaxIterationsIfNeeded(maxItemsPerIteration);

            var queueCommands = new List<QueueCommandV1>();

            try
            {
                var filtersMassiveWo = new InternalMassiveWorkOrderV1Filters()
                {
                    Status = new TrnEnumFilter<MdmMassiveWorkOrderStatus>(MdmMassiveWorkOrderStatus.InProgress),
                    Code = new TrnStringArrayFilter(MdmWorkOrderCode.DataReading),
                };

                var massiveWorkOrders = _repoMassiveWorkOrders.Search(filtersMassiveWo, new TrnSearchSettingsV1());

                foreach (var imwo in massiveWorkOrders)
                {
                    try
                    {
                        var marker = GetNewProcessingMarker();

                        var markedCmds = _repoCommands.MarkWorkOrderCommandsToSend(marker, MdmHesPluginKind.EnelTwoBeat, null, null, new TrnStringFilter(imwo.Id), null, false, maxItemsPerIteration);

                        if (markedCmds.IsNullOrEmpty())
                        {
                            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("No commands found! Exiting..."));
                        }
                        else
                        {
                            List<QueueCommandV1> queueCmds = BuildQueueCommandsForEnelTwoBeatGroupedCommandsStrategy(markedCmds);

                            queueCommands.AddRange(queueCmds);
                        }
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage($"Unable to mark and enqueue commands for massive work order id {imwo.CleanId}!"));
                    }
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage($"Unable to mark commands!"));
                throw;
            }

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));

            return queueCommands;
        }
    }
}