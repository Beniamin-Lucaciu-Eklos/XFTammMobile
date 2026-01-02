using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands.Hes;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Commands
{
    public partial class CommandV1Service
    {
        public InternalCommandV1 ParseStandardHesIntegrationLowVoltageNetworkInventoryResponse(string raw)
        {
            var command = _repoStandardHesIntegrationXml.ParseLowVoltageNetworkInventoryResponseForInternalCommand(raw);
            return command;
        }

        public InternalCommandV1 ParseStandardHesIntegrationSupplyPointResponse(string raw)
        {
            var command = _repoStandardHesIntegrationXml.ParseSupplyPointResponseForInternalCommand(raw);
            return command;
        }

        public InternalCommandV1 ParseStandardHesIntegrationMeterResponse(string raw)
        {
            var command = _repoStandardHesIntegrationXml.ParseMeterResponseForInternalCommand(raw);
            return command;
        }

        public InternalCommandV1 ParseStandardHesIntegrationSupplyPointMeterInventoryResponse(string raw)
        {
            var command = _repoStandardHesIntegrationXml.ParseSupplyPointMeterInventoryResponseForInternalCommand(raw);
            return command;
        }

        public InternalCommandV1 ParseStandardHesIntegrationOperationalUnitResponse(string raw)
        {
            var command = _repoStandardHesIntegrationXml.ParseOperationalUnitResponseForInternalCommand(raw);
            return command;
        }

        public InternalCommandV1 ParseStandardHesIntegrationOperatorResponse(string raw)
        {
            var command = _repoStandardHesIntegrationXml.ParseOperatorResponseForInternalCommand(raw);
            return command;
        }

        public List<QueueCommandV1> BuildQueueCommandsForStandardHesIntegrationSingleSendStrategy(MdmHesPluginKind hesPlugin, List<InternalCommandHesV1> commands)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"{nameof(BuildQueueCommandsForStandardHesIntegrationSingleSendStrategy)}: {message}";
            };

            CleanInternalHesPluginContextCache();

            var enabledModulesDictionary = new Dictionary<string, List<string>>();

            var queueCommands = new List<QueueCommandV1>();

            string moduleCodeFor1GMeter = null;
            string moduleCodeFor1GMeterDescription = null;

            string moduleCodeFor2GMeter = null;
            string moduleCodeFor2GMeterDescription = null;

            string moduleCodeForFieldOrder = null;
            string moduleCodeForFieldOrderDescription = null;

            string moduleCodeForLVN = null;
            string moduleCodeForLVNDescription = null;

            string moduleCodeForMasterData = null;
            string moduleCodeForMasterDataDescription = null;

            string moduleCodeForTechnicalData = null;
            string moduleCodeForTechnicalDataDescription = null;

            switch (hesPlugin)
            {
                case MdmHesPluginKind.Atlantica:
                    {
                        moduleCodeFor1GMeter = MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem;
                        moduleCodeFor1GMeterDescription = "T-ECON060";

                        moduleCodeFor2GMeter = MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem;
                        moduleCodeFor2GMeterDescription = "T-ECON061";

                        moduleCodeForFieldOrder = MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem;
                        moduleCodeForFieldOrderDescription = "T-ECON062";

                        moduleCodeForLVN = MdmSwSettingConstants.ModuleCodeForAtlanticaLVNRemoteManagementSystem;
                        moduleCodeForLVNDescription = "T-ECON063";

                        moduleCodeForMasterData = MdmSwSettingConstants.ModuleCodeForAtlanticaMasterDataInterfaceVsRemoteManagementSystem;
                        moduleCodeForMasterDataDescription = "T-ECON064";
                    }
                    break;

                case MdmHesPluginKind.Zecca:
                    {
                        moduleCodeFor1GMeter = MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem;
                        moduleCodeFor1GMeterDescription = "T-ECON020";

                        moduleCodeFor2GMeter = MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem;
                        moduleCodeFor2GMeterDescription = "T-ECON021";

                        moduleCodeForFieldOrder = MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem;
                        moduleCodeForFieldOrderDescription = "T-ECON022";

                        moduleCodeForLVN = MdmSwSettingConstants.ModuleCodeForZeccaLVNRemoteManagementSystem;
                        moduleCodeForLVNDescription = "T-ECON023";

                        moduleCodeForMasterData = MdmSwSettingConstants.ModuleCodeForZeccaMasterDataInterfaceVsRemoteManagementSystem;
                        moduleCodeForMasterDataDescription = "T-ECON024";
                    }
                    break;

                case MdmHesPluginKind.IBM:
                    {
                        moduleCodeFor1GMeter = MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem;
                        moduleCodeFor1GMeterDescription = "T-ECON050";

                        moduleCodeFor2GMeter = MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem;
                        moduleCodeFor2GMeterDescription = "T-ECON051";

                        moduleCodeForFieldOrder = MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem;
                        moduleCodeForFieldOrderDescription = "T-ECON054";

                        moduleCodeForLVN = MdmSwSettingConstants.ModuleCodeForIBMLVNRemoteManagementSystem;
                        moduleCodeForLVNDescription = "T-ECON053";

                        moduleCodeForMasterData = MdmSwSettingConstants.ModuleCodeForIBMMasterDataInterfaceVsRemoteManagementSystem;
                        moduleCodeForMasterDataDescription = "T-ECON055";

                        moduleCodeForTechnicalData = MdmSwSettingConstants.ModuleCodeForIBMTechnicalDataVsRemoteManagementSystem;
                        moduleCodeForTechnicalDataDescription = "T-ECON052";
                    }
                    break;
            }

            foreach (var command in commands)
            {
                try
                {
                    var plugin = GetInternalHesPlugin(command.HesPluginId, command.CompanyId);

                    if (plugin == null && command.IsResponse)
                    {
                        var plugins = UnitOfWork.Masterfiles.SearchHesPlugins(false, new HesPluginV1Constraints() { CompanyId = command.CompanyId }, new HesPluginV1Filters() { Kind = new TrnEnumArrayFilter<MdmHesPluginKind>(hesPlugin) }, new TrnSearchSettingsV1());
                        if (plugins != null && plugins.Count == 1)
                            plugin = plugins.First();
                    }

                    if (plugin == null || (plugin.Kind != hesPlugin))
                    {
                        string message = $"(Id: {command.CleanId} Serial number: {command.DeviceSerialNumber} Pdm: {command.SupplyPointCode}): {hesPlugin} HES plugin not configured";

                        UnitOfWork.Logger.WriteError(GetCompleteLogMessage(message));

                        throw new InvalidOperationException(message);
                    }

                    if (command.IsRequest && command.Code != MdmCommandCode.Cancellation)
                    {
                        if (!enabledModulesDictionary.ContainsKey(command.CompanyId))
                        {
                            var modulesToSearch = new List<string>()
                            {
                                moduleCodeFor1GMeter,
                                moduleCodeFor2GMeter,
                                moduleCodeForFieldOrder,
                                moduleCodeForLVN,
                                moduleCodeForMasterData
                            };

                            if (moduleCodeForTechnicalData != null)
                                modulesToSearch.Add(moduleCodeForTechnicalData);

                            var modules = UnitOfWork.Framework.SearchForEnabledModuleCodes(command.CompanyId,
                               modulesToSearch.ToArray());

                            enabledModulesDictionary.Add(command.CompanyId, modules ?? new List<string>());
                        }

                        var enabledModules = enabledModulesDictionary[command.CompanyId];

                        var commandSettings = command.Code.GetCommandCodeSettings();

                        if (command.Source == MdmCommandSource.WorkOrder || commandSettings.Category == MdmCommandCategory.CustomerManagementOrder)
                        {
                            bool check1G2GModule = true;

                            if (command.Code.IsSubstitutionCommandCode())
                            {
                                var expectedMeterInfo = command.Content.TryDeserializeJson<InstallationExpectedInfoElectricCommandContentV1>(UnitOfWork.Context);
                                if (expectedMeterInfo != null && !expectedMeterInfo.ExpectedMeterCode.IsNullOrEmpty())
                                {
                                    if (CommandV1Helper.IsEnel1GOrComparableDevice(command.HesProtocolCode) && MdmElectricMeterCode.Enel2GMeterCodes.Contains(expectedMeterInfo.ExpectedMeterCode))
                                    {
                                        if (!enabledModules.Contains(moduleCodeFor2GMeter))
                                        {
                                            string messageForLog = $"(Id: {command.CleanId} Hes protocol code: {command.HesProtocolCode}) Expected meter code: {expectedMeterInfo.ExpectedMeterCode}: failed command for absence of {moduleCodeFor2GMeterDescription} module";

                                            UnitOfWork.Logger.WriteError(GetCompleteLogMessage(messageForLog));

                                            UnitOfWork.Framework.ThrowForAbsenceOfModule(moduleCodeFor2GMeterDescription);
                                        }

                                        check1G2GModule = false;
                                    }
                                }
                            }
                            else if (command.Code.IsInstallationCommandCode())
                            {
                                var expectedMeterInfo = command.Content.TryDeserializeJson<InstallationExpectedInfoElectricCommandContentV1>(UnitOfWork.Context);
                                if (expectedMeterInfo != null && !expectedMeterInfo.ExpectedMeterCode.IsNullOrEmpty())
                                {
                                    if (expectedMeterInfo.ExpectedMeterCode.IsEnel2GDevice())
                                    {
                                        if (!enabledModules.Contains(moduleCodeFor2GMeter))
                                        {
                                            string messageForLog = $"(Id: {command.CleanId} Expected meter code: {expectedMeterInfo.ExpectedMeterCode}: failed command for absence of {moduleCodeFor2GMeterDescription} module";

                                            UnitOfWork.Logger.WriteError(GetCompleteLogMessage(messageForLog));

                                            UnitOfWork.Framework.ThrowForAbsenceOfModule(moduleCodeFor2GMeterDescription);
                                        }

                                        check1G2GModule = false;
                                    }
                                    else
                                    {
                                        if (!enabledModules.Contains(moduleCodeFor1GMeter))
                                        {
                                            string messageForLog = $"(Id: {command.CleanId} Expected meter code: {expectedMeterInfo.ExpectedMeterCode}: failed command for absence of {moduleCodeFor1GMeterDescription} module";

                                            UnitOfWork.Logger.WriteError(GetCompleteLogMessage(messageForLog));

                                            UnitOfWork.Framework.ThrowForAbsenceOfModule(moduleCodeFor1GMeterDescription);
                                        }

                                        check1G2GModule = false;
                                    }
                                }
                            }

                            if (check1G2GModule)
                            {
                                if (CommandV1Helper.IsEnel1GOrComparableDevice(command.HesProtocolCode) && !enabledModules.Contains(moduleCodeFor1GMeter))
                                {
                                    string messageForLog = $"(Id: {command.CleanId} Serial number: {command.DeviceSerialNumber} Hes protocol code: {command.HesProtocolCode}): failed command for absence of {moduleCodeFor1GMeterDescription} module";

                                    UnitOfWork.Logger.WriteError(GetCompleteLogMessage(messageForLog));

                                    UnitOfWork.Framework.ThrowForAbsenceOfModule(moduleCodeFor1GMeterDescription);
                                }

                                if (CommandV1Helper.IsEnel2GDevice(command.HesProtocolCode) && !enabledModules.Contains(moduleCodeFor2GMeter))
                                {
                                    string messageForLog = $"(Id: {command.CleanId} Serial number: {command.DeviceSerialNumber} Hes protocol code: {command.HesProtocolCode}): failed command for absence of {moduleCodeFor2GMeterDescription} module";

                                    UnitOfWork.Logger.WriteError(GetCompleteLogMessage(messageForLog));

                                    UnitOfWork.Framework.ThrowForAbsenceOfModule(moduleCodeFor2GMeterDescription);
                                }
                            }

                            if (command.WorkOrderExecutionMode.HasValue && command.WorkOrderExecutionMode.Value == MdmWorkOrderExecutionMode.WorkForce && !enabledModules.Contains(moduleCodeForFieldOrder))
                            {
                                string messageForLog = $"(Id: {command.CleanId} Serial number: {command.DeviceSerialNumber} Hes protocol code: {command.HesProtocolCode}): failed command for absence of {moduleCodeForFieldOrderDescription} module";

                                UnitOfWork.Logger.WriteError(GetCompleteLogMessage(messageForLog));

                                UnitOfWork.Framework.ThrowForAbsenceOfModule(moduleCodeForFieldOrderDescription);
                            }
                        }
                        else
                        {
                            switch (commandSettings.Category)
                            {
                                case MdmCommandCategory.NetworkInventoryManagement:
                                    {
                                        if (!enabledModules.Contains(moduleCodeForLVN))
                                        {
                                            string messageForLog = $"(Id: {command.CleanId} Target external id: {command.TargetExternalId}): failed command for absence of {moduleCodeForLVNDescription} module";

                                            UnitOfWork.Logger.WriteError(GetCompleteLogMessage(messageForLog));

                                            UnitOfWork.Framework.ThrowForAbsenceOfModule(moduleCodeForLVNDescription);
                                        }
                                    }
                                    break;

                                case MdmCommandCategory.HesInventoryManagement:
                                    {
                                        if (!enabledModules.Contains(moduleCodeForMasterData))
                                        {
                                            string messageForLog = $"(Id: {command.CleanId} Target external id: {command.TargetExternalId}): failed command for absence of {moduleCodeForMasterDataDescription} module";

                                            UnitOfWork.Logger.WriteError(GetCompleteLogMessage(messageForLog));

                                            UnitOfWork.Framework.ThrowForAbsenceOfModule(moduleCodeForMasterDataDescription);
                                        }
                                    }
                                    break;
                                case MdmCommandCategory.QualityOfService:
                                    {
                                        if (!moduleCodeForTechnicalData.IsNullOrEmpty() && !enabledModules.Contains(moduleCodeForTechnicalData))
                                        {
                                            string messageForLog = $"(Id: {command.CleanId} Target external id: {command.TargetExternalId}): failed command for absence of {moduleCodeForTechnicalDataDescription} module";

                                            UnitOfWork.Logger.WriteError(GetCompleteLogMessage(messageForLog));

                                            UnitOfWork.Framework.ThrowForAbsenceOfModule(moduleCodeForTechnicalDataDescription);
                                        }
                                    }
                                    break;
                            }
                        }
                    }

                    var commandRepository = CommandV1HesResolver.LoadHesCommandV1Repository(plugin, UnitOfWork);

                    var queueCommand = commandRepository.Enqueue(command, plugin.PrimaryAddressFeatures);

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

        public List<QueueCommandV1> MarkAndBuildLowVoltageNetworkInventoryRequestsForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"{nameof(MarkAndBuildLowVoltageNetworkInventoryRequestsForStandardHesIntegration)}: {message}";
            };

            var commandCodeFilter = new TrnStringArrayFilter(CommandExtensions.Search(MdmServiceKind.Electric, MdmCommandCategory.NetworkInventoryManagement, hesPlugin)?.ToArray());

            var queueCommands = MarkAndBuildStandAloneCommandsForStandardHesIntegration(hesPlugin, commandCodeFilter, maxItemsPerIteration, GetCompleteLogMessage, "low voltage network inventory", companyInternalId);
            return queueCommands;
        }

        public List<QueueCommandV1> MarkAndBuildMasterfileMeterRequestsForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"{nameof(MarkAndBuildMasterfileMeterRequestsForStandardHesIntegration)}: {message}";
            };

            var commandCodeFilter = new TrnStringArrayFilter(MdmCommandCode.AddDeviceinHes, MdmCommandCode.AddDeviceToHes, MdmCommandCode.UpdateDeviceinHes, MdmCommandCode.UpdateDeviceToHes, MdmCommandCode.RemoveDeviceFromHes);

            var queueCommands = MarkAndBuildStandAloneCommandsForStandardHesIntegration(hesPlugin, commandCodeFilter, maxItemsPerIteration, GetCompleteLogMessage, "meter masterfile", companyInternalId);
            return queueCommands;
        }

        public List<QueueCommandV1> MarkAndBuildMasterfileOperationalUnitRequestsForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"{nameof(MarkAndBuildMasterfileOperationalUnitRequestsForStandardHesIntegration)}: {message}";
            };

            var commandCodeFilter = new TrnStringArrayFilter(MdmCommandCode.AddOperationalUnitToHes, MdmCommandCode.UpdateOperationalUnitToHes, MdmCommandCode.RemoveOperationalUnitFromHes);

            var queueCommands = MarkAndBuildStandAloneCommandsForStandardHesIntegration(hesPlugin, commandCodeFilter, maxItemsPerIteration, GetCompleteLogMessage, "operational unit masterfile", companyInternalId);
            return queueCommands;
        }

        public List<QueueCommandV1> MarkAndBuildMasterfileOperatorRequestsForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"{nameof(MarkAndBuildMasterfileOperatorRequestsForStandardHesIntegration)}: {message}";
            };

            var commandCodeFilter = new TrnStringArrayFilter(MdmCommandCode.AddWorkForceOperatorToHes, MdmCommandCode.UpdateWorkForceOperatorToHes, MdmCommandCode.RemoveWorkForceOperatorFromHes);

            var queueCommands = MarkAndBuildStandAloneCommandsForStandardHesIntegration(hesPlugin, commandCodeFilter, maxItemsPerIteration, GetCompleteLogMessage, "operator masterfile", companyInternalId);
            return queueCommands;
        }

        public List<QueueCommandV1> MarkAndBuildMasterfileSupplyPointMeterInventoryRequestsForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"{nameof(MarkAndBuildMasterfileSupplyPointMeterInventoryRequestsForStandardHesIntegration)}: {message}";
            };

            var commandCodeFilter = new TrnStringArrayFilter(MdmCommandCode.AddDeviceToSupplyPointLinkToHes, MdmCommandCode.UpdateDeviceToSupplyPointLinkToHes, MdmCommandCode.RemoveDeviceToSupplyPointLinkFromHes);

            var queueCommands = MarkAndBuildStandAloneCommandsForStandardHesIntegration(hesPlugin, commandCodeFilter, maxItemsPerIteration, GetCompleteLogMessage, "supply point meter inventory", companyInternalId);
            return queueCommands;
        }

        public List<QueueCommandV1> MarkAndBuildMasterfileSupplyPointRequestsForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"{nameof(MarkAndBuildMasterfileSupplyPointRequestsForStandardHesIntegration)}: {message}";
            };

            var commandCodeFilter = new TrnStringArrayFilter(MdmCommandCode.AddSupplyPointToHes, MdmCommandCode.UpdateSupplyPointToHes, MdmCommandCode.RemoveSupplyPointFromHes);

            var queueCommands = MarkAndBuildStandAloneCommandsForStandardHesIntegration(hesPlugin, commandCodeFilter, maxItemsPerIteration, GetCompleteLogMessage, "supply point masterfile", companyInternalId);
            return queueCommands;
        }

        private List<QueueCommandV1> MarkAndBuildStandAloneCommandsForStandardHesIntegration(MdmHesPluginKind hesPlugin, TrnStringArrayFilter commandCodeFilter, int maxItemsPerIteration, Func<string, string> GetCompleteLogMessage, string commandsDescriptionForLog, string companyInternalId = null)
        {
            var queueCommands = new List<QueueCommandV1>();

            try
            {
                maxItemsPerIteration = ApplyDefaultMaxIterationsIfNeeded(maxItemsPerIteration);

                var marker = GetNewProcessingMarker();

                var markedCmds = _repoCommands.MarkStandAloneCommandsToSend(marker, hesPlugin, commandCodeFilter, maxItemsPerIteration, companyInternalId);

                if (!markedCmds.IsNullOrEmpty())
                {
                    List<QueueCommandV1> queueCmds = BuildQueueCommandsForStandardHesIntegrationSingleSendStrategy(hesPlugin, markedCmds);

                    queueCommands.AddRange(queueCmds);
                }
                else
                {
                    UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"No {commandsDescriptionForLog} commands found!"));
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage($"Unable to mark {commandsDescriptionForLog} commands!"));
                throw;
            }

            return queueCommands;
        }
    }
}