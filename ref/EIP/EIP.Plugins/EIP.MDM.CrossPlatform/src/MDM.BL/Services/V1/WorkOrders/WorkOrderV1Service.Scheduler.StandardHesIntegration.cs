using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.Massive;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Commands;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands.Hes;
using Terranova.Tamm.Abstractions;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders
{
    public partial class WorkOrderV1Service
    {
        public List<QueueCommandV1> MarkAndBuildCustomerManagementOrderRequestsForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"{nameof(MarkAndBuildCustomerManagementOrderRequestsForStandardHesIntegration)}: {message}";
            };

            maxItemsPerIteration = ApplyDefaultMaxIterationsIfNeeded(maxItemsPerIteration);

            var cmo = new string[] {
            MdmWorkOrderCode.SupplyActivation,
            MdmWorkOrderCode.SupplyDisconnection,
            MdmWorkOrderCode.ContractDataVariations,
            MdmWorkOrderCode.AccountTransfer,
            MdmWorkOrderCode.DeviceReprogramming,
            MdmWorkOrderCode.DeviceReprogrammingCustom,
            MdmWorkOrderCode.DeviceDataReading,
            MdmWorkOrderCode.DataReading,
            MdmWorkOrderCode.SupplyReductionForArrearage,
            MdmWorkOrderCode.SupplyDisconnectionForArrearage,
            MdmWorkOrderCode.SupplyActivationPostArrearage,
            MdmWorkOrderCode.Installation,
            MdmWorkOrderCode.EmergencyInstallation,
            MdmWorkOrderCode.Removal,
            MdmWorkOrderCode.EmergencyRemoval,
            MdmWorkOrderCode.Shifting,
            MdmWorkOrderCode.Substitution,
            MdmWorkOrderCode.EmergencySubstitution,
            MdmWorkOrderCode.UnplannedSubstitution,
            MdmWorkOrderCode.SubstitutionWithoutReprogramming};

            var cmoFilter = new TrnStringArrayFilter(cmo);

            Func<List<InternalCommandHesV1>> Mark = () =>
            {
                var markedCmds = new List<InternalCommandHesV1>();

                var marker = GetNewProcessingMarker();
                var standardCmo = _repoCommands.MarkWorkOrderCommandsToSend(marker, hesPlugin, null, cmoFilter, null, new TrnBooleanFilter(false), true, maxItemsPerIteration, companyInternalId);
                if (!standardCmo.IsNullOrEmpty())
                    markedCmds.AddRange(standardCmo);

                var cmoWithoutDataReading = cmo.Where(x => x != MdmWorkOrderCode.DataReading).ToArray();
                var filtersMassiveWo = new InternalMassiveWorkOrderV1Filters()
                {
                    Status = new TrnEnumFilter<MdmMassiveWorkOrderStatus>(MdmMassiveWorkOrderStatus.InProgress),
                    Code = new TrnStringArrayFilter(cmoWithoutDataReading),
                };
                var massiveWorkOrders = _repoMassiveWorkOrders.Search(filtersMassiveWo, new TrnSearchSettingsV1());
                if (!massiveWorkOrders.IsNullOrEmpty())
                {
                    foreach (var imwo in massiveWorkOrders)
                    {
                        marker = GetNewProcessingMarker();
                        var massiveCmds = _repoCommands.MarkWorkOrderCommandsToSend(marker, hesPlugin, null, null, new TrnStringFilter(imwo.Id), null, true, maxItemsPerIteration, companyInternalId);
                        if (!massiveCmds.IsNullOrEmpty())
                            markedCmds.AddRange(massiveCmds);
                    }
                }

                filtersMassiveWo = new InternalMassiveWorkOrderV1Filters()
                {
                    Status = new TrnEnumFilter<MdmMassiveWorkOrderStatus>(MdmMassiveWorkOrderStatus.InProgress),
                    Code = new TrnStringArrayFilter(MdmWorkOrderCode.DataReading),
                    ExecutionMode = new TrnEnumArrayFilter<MdmWorkOrderExecutionMode>(MdmWorkOrderExecutionMode.WorkForce),
                };
                massiveWorkOrders = _repoMassiveWorkOrders.Search(filtersMassiveWo, new TrnSearchSettingsV1());
                if (!massiveWorkOrders.IsNullOrEmpty())
                {
                    foreach (var imwo in massiveWorkOrders)
                    {
                        marker = GetNewProcessingMarker();
                        var massiveCmds = _repoCommands.MarkWorkOrderCommandsToSend(marker, hesPlugin, null, null, new TrnStringFilter(imwo.Id), null, true, maxItemsPerIteration, companyInternalId);
                        if (!massiveCmds.IsNullOrEmpty())
                            markedCmds.AddRange(massiveCmds);
                    }
                }

                marker = GetNewProcessingMarker();
                var cancellationCmds = _repoCommands.MarkWorkOrderAdditionalCommandsToSend(marker, hesPlugin, new TrnStringArrayFilter(MdmCommandCode.Cancellation), new TrnEnumArrayFilter<MdmCommandStatus>(MdmCommandStatus.Pending), true, null, new TrnBooleanFilter(false), false, maxItemsPerIteration, companyInternalId);
                if (!cancellationCmds.IsNullOrEmpty())
                    markedCmds.AddRange(cancellationCmds);

                return markedCmds;
            };

            var queueCommands = MarkAndBuildSingleSendStrategyCommandsForStandardHesIntegration(hesPlugin, Mark, GetCompleteLogMessage);
            return queueCommands;
        }

        public List<QueueCommandV1> MarkAndBuildUnplannedOrderResponsesForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"{nameof(MarkAndBuildUnplannedOrderResponsesForStandardHesIntegration)}: {message}";
            };

            maxItemsPerIteration = ApplyDefaultMaxIterationsIfNeeded(maxItemsPerIteration);

            Func<List<InternalCommandHesV1>> Mark = () =>
            {
                var markedCmds = new List<InternalCommandHesV1>();

                var marker = GetNewNumericProcessingMarker();

                var responseCmds = _repoWorkOrders.MarkWorkOrderResponseCommandsToSend(marker, new TrnEnumArrayFilter<MdmWorkOrderAction>(MdmWorkOrderAction.HesUnplannedOrderResponse), new TrnEnumFilter<MdmHesPluginKind>(hesPlugin), new TrnSearchSettingsV1() { MaxItems = maxItemsPerIteration }, companyInternalId);

                if (!responseCmds.IsNullOrEmpty())
                    markedCmds.AddRange(responseCmds);

                return markedCmds;
            };

            var queueCommands = MarkAndBuildSingleSendStrategyCommandsForStandardHesIntegration(hesPlugin, Mark, GetCompleteLogMessage);
            return queueCommands;
        }

        private List<QueueCommandV1> MarkAndBuildSingleSendStrategyCommandsForStandardHesIntegration(MdmHesPluginKind hesPlugin, Func<List<InternalCommandHesV1>> Mark, Func<string, string> GetCompleteLogMessage)
        {
            var queueCommands = new List<QueueCommandV1>();

            try
            {
                var markedCmds = Mark();

                if (!markedCmds.IsNullOrEmpty())
                {
                    List<QueueCommandV1> queueCmds = UnitOfWork.Telemanagement.BuildQueueCommandsForStandardHesIntegrationSingleSendStrategy(hesPlugin, markedCmds);

                    queueCommands.AddRange(queueCmds);
                }
                else
                {
                    UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"No commands found!"));
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage($"Unable to mark commands!"));
                throw;
            }

            return queueCommands;
        }

        public List<QueueCommandV1> MarkAndBuildGroupedReadingOrderRequestsForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"{nameof(MarkAndBuildGroupedReadingOrderRequestsForStandardHesIntegration)}: {message}";
            };

            maxItemsPerIteration = ApplyDefaultMaxIterationsIfNeeded(maxItemsPerIteration);

            int chunckSize = 500;

            switch (hesPlugin)
            {
                case MdmHesPluginKind.Atlantica:
                    {
                        chunckSize = MdmConstants.DefaultEnqueueForAtlanticaGroupedRequestChunkSize;
                    }
                    break;

                case MdmHesPluginKind.Zecca:
                    {
                        chunckSize = MdmConstants.DefaultEnqueueForZeccaGroupedRequestChunkSize;
                    }
                    break;

                case MdmHesPluginKind.IBM:
                    {
                        chunckSize = MdmConstants.DefaultEnqueueForIBMGroupedRequestChunkSize;
                    }
                    break;
            }

            var queueCommands = new List<QueueCommandV1>();

            try
            {
                var filtersMassiveWo = new InternalMassiveWorkOrderV1Filters()
                {
                    Status = new TrnEnumFilter<MdmMassiveWorkOrderStatus>(MdmMassiveWorkOrderStatus.InProgress),
                    Code = new TrnStringArrayFilter(MdmWorkOrderCode.DataReading),
                    ExecutionMode = new TrnEnumArrayFilter<MdmWorkOrderExecutionMode>(MdmWorkOrderExecutionMode.Remote),
                };

                var massiveWorkOrders = _repoMassiveWorkOrders.Search(filtersMassiveWo, new TrnSearchSettingsV1());

                foreach (var imwo in massiveWorkOrders)
                {
                    try
                    {
                        var marker = GetNewProcessingMarker();

                        var markedCmds = _repoCommands.MarkWorkOrderCommandsToSend(marker, hesPlugin, null, null, new TrnStringFilter(imwo.Id), null, true, maxItemsPerIteration, companyInternalId);

                        if (!markedCmds.IsNullOrEmpty())
                        {
                            markedCmds.ForEach(x =>
                            {
                                x.IsMassiveWorkOrder = true;
                            });

                            List<QueueCommandV1> queueCmds = BuildQueueCommandsForStandardHesIntegrationElectricGroupedCommandsStrategy(markedCmds, hesPlugin, chunckSize);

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

            return queueCommands;
        }

        private List<QueueCommandV1> BuildQueueCommandsForStandardHesIntegrationElectricGroupedCommandsStrategy(List<InternalCommandHesV1> commands, MdmHesPluginKind expectedHesPlugin, int chunckSize)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"{nameof(BuildQueueCommandsForStandardHesIntegrationElectricGroupedCommandsStrategy)}: {message}";
            };

            List<QueueCommandV1> commandResponses = new List<QueueCommandV1>();

            InternalHesPluginV1 plugin = null;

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
                string message = $"Could not send grouped command for {expectedHesPlugin}. Target plugin not found.";
                UnitOfWork.Logger.WriteError(GetCompleteLogMessage(message));

                throw new InvalidOperationException(message);
            }

            if (plugin.Kind != expectedHesPlugin)
            {
                string message = $"Could not send grouped command for {expectedHesPlugin}. Loaded plugin: {plugin.Kind}";
                UnitOfWork.Logger.WriteError(GetCompleteLogMessage(message));

                throw new InvalidOperationException(message);
            }

            string moduleCodeFor1GMeter = null;
            string moduleCodeFor1GMeterDescription = null;

            string moduleCodeFor2GMeter = null;
            string moduleCodeFor2GMeterDescription = null;


            switch (plugin.Kind)
            {
                case MdmHesPluginKind.Atlantica:
                    {
                        moduleCodeFor1GMeter = MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem;
                        moduleCodeFor1GMeterDescription = "T-ECON060";

                        moduleCodeFor2GMeter = MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem;
                        moduleCodeFor2GMeterDescription = "T-ECON061";
                    }
                    break;

                case MdmHesPluginKind.Zecca:
                    {
                        moduleCodeFor1GMeter = MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem;
                        moduleCodeFor1GMeterDescription = "T-ECON020";

                        moduleCodeFor2GMeter = MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem;
                        moduleCodeFor2GMeterDescription = "T-ECON021";
                    }
                    break;

                case MdmHesPluginKind.IBM:
                    {
                        moduleCodeFor1GMeter = MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem;
                        moduleCodeFor1GMeterDescription = "T-ECON050";

                        moduleCodeFor2GMeter = MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem;
                        moduleCodeFor2GMeterDescription = "T-ECON051";
                    }
                    break;
            }

            var sendableCommands = new List<InternalCommandHesV1>();
            var enabledModules = UnitOfWork.Framework.SearchForEnabledModuleCodes(plugin.CompanyId, moduleCodeFor1GMeter, moduleCodeFor2GMeter);

            foreach (var command in commands)
            {
                try
                {
                    if (!moduleCodeFor1GMeter.IsNullOrEmpty())
                    {
                        if (CommandV1Helper.IsEnel1GOrComparableDevice(command.HesProtocolCode) && !enabledModules.Contains(moduleCodeFor1GMeter))
                        {
                            string messageForLog = $"(Id: {command.CleanId} Serial number: {command.DeviceSerialNumber} Hes protocol code: {command.HesProtocolCode}): failed command for absence of {moduleCodeFor1GMeterDescription} module";

                            UnitOfWork.Logger.WriteInfo(GetCompleteLogMessage(messageForLog));

                            UnitOfWork.Framework.ThrowForAbsenceOfModule(moduleCodeFor1GMeterDescription);
                        }
                    }

                    if (!moduleCodeFor2GMeter.IsNullOrEmpty())
                    {
                        if (CommandV1Helper.IsEnel2GDevice(command.HesProtocolCode) && !enabledModules.Contains(moduleCodeFor2GMeter))
                        {
                            string messageForLog = $"(Id: {command.CleanId} Serial number: {command.DeviceSerialNumber} Hes protocol code: {command.HesProtocolCode}): failed command for absence of {moduleCodeFor2GMeterDescription} module";

                            UnitOfWork.Logger.WriteInfo(GetCompleteLogMessage(messageForLog));

                            UnitOfWork.Framework.ThrowForAbsenceOfModule(moduleCodeFor2GMeterDescription);
                        }
                    }

                    sendableCommands.Add(command);
                }
                catch (Exception ex)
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

                    commandResponses.Add(new QueueCommandV1 { Command = command, EnqueuingResponse = failureResponse });
                }
            }

            ICommandV1HesRepository commandRepository = CommandV1HesResolver.LoadHesCommandV1Repository(plugin, UnitOfWork);

            IEnumerable<IEnumerable<InternalCommandHesV1>> commandGroupPartitioned = sendableCommands.Partition(chunckSize);

            foreach (List<InternalCommandHesV1> commandGroup in commandGroupPartitioned)
            {
                try
                {
                    UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Start to build command group for {plugin.Kind} Hes of {commandGroup?.Count} items"));

                    List<QueueCommandV1> queueCommands = commandRepository.EnqueueGrouped(commandGroup, plugin.PrimaryAddressFeatures);

                    // return only a response, containing the grouped XML request
                    QueueCommandV1 queueCommand = queueCommands.First();
                    queueCommand.LinkedCommands = queueCommands.Select(r => r.Command).ToList();

                    commandResponses.Add(queueCommand);

                    UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Builded command group for {expectedHesPlugin} Hes of {commandGroup?.Count} items"));

                }
                catch (Exception ex)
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

                    commandGroup.ForEach(x =>
                    {
                        commandResponses.Add(new QueueCommandV1 { Command = x, EnqueuingResponse = failureResponse });
                    });

                    UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage($"Error while enqueue command group for {plugin.Kind} Hes of ({commandGroup.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}): {failureResponse?.FailureInfo?.Message}"));
                }
            }

            return commandResponses;
        }

    }
}