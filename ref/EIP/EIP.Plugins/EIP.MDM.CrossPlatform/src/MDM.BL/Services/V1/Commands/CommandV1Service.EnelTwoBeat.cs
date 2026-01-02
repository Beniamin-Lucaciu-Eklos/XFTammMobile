using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Interruptions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.VoltageVariations;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Commands
{
    public partial class CommandV1Service
    {
        public InternalCommandV1 ParsePublishRroForInternalCommand(string raw)
        {
            var commands = _repoEnelTwoBeatXml.ParsePublishRroForInternalCommands(raw);
            return commands?.FirstOrDefault();
        }

        public List<InternalReadingRawDataV1> ParsePublishRroForReadings(string raw)
        {
            var readings = _repoEnelTwoBeatXml.ParsePublishRroForReadings(raw);
            return readings;
        }

        public InternalCommandV1 ParsePublishCmoForInternalCommand(string raw)
        {
            var commands = _repoEnelTwoBeatXml.ParsePublishCmoForInternalCommands(raw);
            return commands?.FirstOrDefault();
        }

        public List<InternalReadingRawDataV1> ParsePublishCmoForReadings(string raw, bool isCommandForBillingReadings)
        {
            var readings = _repoEnelTwoBeatXml.ParsePublishCmoForReadings(raw, isCommandForBillingReadings);
            return readings;
        }

        public InternalCommandV1 ParseEnterMeterResponse(string raw)
        {
            var commands = _repoEnelTwoBeatXml.ParseEnterMeterResponse(raw);
            return commands?.FirstOrDefault();
        }

        public InternalCommandV1 ParseEnterLpResponse(string raw)
        {
            var commands = _repoEnelTwoBeatXml.ParseEnterLpResponse(raw);
            return commands?.FirstOrDefault();
        }

        public InternalCommandV1 ParseEnelTwoBeatEnterLvnResponse(string raw)
        {
            var commands = _repoEnelTwoBeatXml.ParseEnterLvnResponse(raw);
            return commands?.FirstOrDefault();
        }

        public InternalCommandV1 ParseEnelTwoBeatPublishViroForInternalCommand(string raw)
        {
            var commands = _repoEnelTwoBeatXml.ParsePublishViroForInternalCommands(raw);
            return commands?.FirstOrDefault();
        }

        public InternalCommandV1 ParseEnelTwoBeatPublishVvroForInternalCommand(string raw)
        {
            var commands = _repoEnelTwoBeatXml.ParsePublishVvroForInternalCommands(raw);
            return commands?.FirstOrDefault();
        }

        public List<ElectricInterruptionRawDataV1> ParsePublishViroForInterruptions(string raw)
        {
            var interruptions = _repoEnelTwoBeatXml.ParsePublishViroForInterruptions(raw);
            return interruptions;
        }

        public List<ElectricVoltageVariationRawDataV1> ParsePublishVvroForVoltageVariations(string raw)
        {
            var voltageVariations = _repoEnelTwoBeatXml.ParsePublishVvroForVoltageVariations(raw);
            return voltageVariations;
        }

        public List<QueueCommandV1> BuildQueueCommandsForEnelTwoBeatSingleSendStrategy(List<InternalCommandHesV1> commands, CommandTargetTechnology commandTargetTechnology)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"BuildQueueCommandsForEnelTwoBeatSingleSendStrategy: {message}";
            };

            CleanInternalHesPluginContextCache();

            var queueCommands = new List<QueueCommandV1>();

            foreach (var command in commands)
            {
                try
                {
                    var plugin = GetInternalHesPlugin(command.HesPluginId, command.CompanyId);

                    if (plugin == null || (plugin.Kind != MdmHesPluginKind.EnelTwoBeat))
                    {
                        string message = $"(Id: {command.CleanId} Serial number: {command.DeviceSerialNumber} Pdm: {command.SupplyPointCode}): ENEL TB plugin not configured";

                        UnitOfWork.Logger.WriteError(GetCompleteLogMessage(message));

                        throw new InvalidOperationException(message);
                    }

                    var commandRepository = CommandV1HesResolver.LoadHesCommandV1Repository(plugin, UnitOfWork);

                    string serverFeaturesRaw;
                    switch (commandTargetTechnology)
                    {
                        case CommandTargetTechnology.WebService:
                            serverFeaturesRaw = plugin.WSServerFeatures;
                            break;

                        case CommandTargetTechnology.Queue:
                        default:
                            serverFeaturesRaw = plugin.PrimaryAddressFeatures;
                            break;
                    }

                    var queueCommand = commandRepository.Enqueue(command, serverFeaturesRaw);

                    queueCommands.Add(queueCommand);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex);

                    try
                    {
                        var failureResponse = new CommandEnqueuingResponseV1()
                        {
                            Status = MdmCommandRequestedStatus.Failed,
                            FailureInfo = new CommandFailureInfoV1()
                            {
                                Code = MdmCommandErrorCode.GenericError,
                                Message = ex.Message
                            }
                        };

                        queueCommands.Add(new QueueCommandV1 { Command = command, EnqueuingResponse = failureResponse });
                    }
                    catch (Exception exSavingFailure)
                    {
                        UnitOfWork.Logger.WriteError(exSavingFailure);
                    }

                    continue;
                }
            }

            return queueCommands;
        }

        public List<QueueCommandV1> MarkAndBuildSingleSendStrategyCommandsForEnelTwoBeat(int maxItemsPerIteration, CommandTargetTechnology commandTargetTechnology)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"MarkSingleSendStrategyCommandsForEnelTwoBeat: {message}";
            };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

            maxItemsPerIteration = ApplyDefaultMaxIterationsIfNeeded(maxItemsPerIteration);

            var queueCommands = new List<QueueCommandV1>();

            try
            {
                var marker = GetNewProcessingMarker();

                var commandCodesForWS = EnelTwoBeatHelper.CommandCodesForWS.ToArray();
                var filterCmds = new TrnStringArrayFilter(commandCodesForWS)
                {
                    Mode = TrnFilterMode.NotEqual
                };

                var markedCmds = _repoCommands.MarkStandAloneCommandsToSend(marker, MdmHesPluginKind.EnelTwoBeat, filterCmds, maxItemsPerIteration);

                if (!markedCmds.IsNullOrEmpty())
                {
                    List<QueueCommandV1> queueCmds = BuildQueueCommandsForEnelTwoBeatSingleSendStrategy(markedCmds, commandTargetTechnology);

                    queueCommands.AddRange(queueCmds);
                }
                else
                {
                    UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"No stand alone commands found!"));
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage($"Unable to mark stand alone commands!"));
                throw;
            }

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));

            return queueCommands;
        }
    }
}
