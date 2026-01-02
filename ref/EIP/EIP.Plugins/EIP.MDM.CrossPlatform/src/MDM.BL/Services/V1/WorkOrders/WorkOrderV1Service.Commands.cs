using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders
{
    public partial class WorkOrderV1Service
    {
        public List<InternalCommandV1> BuildDefaultWorkOrderCommands(InternalWorkOrderV1 wo, DefaultWorkOrderCommandSettingsV1 defaultWoSettings, MdmHesPluginKind? hesPlugin = null)
        {
            return BuildNewCommands(wo, new List<InternalCommandV1>(), defaultWoSettings, hesPlugin);
        }

        private List<InternalCommandV1> BuildNewCommands(InternalWorkOrderV1 wo, List<InternalCommandV1> existingCommands, DefaultWorkOrderCommandSettingsV1 defaultWoSettings, MdmHesPluginKind? hesPlugin = null)
        {
            var newCommands = new List<InternalCommandV1>();
            IEnumerable<InternalCommandV1> defaultCommands = null;

            try
            {
                switch (wo.Code)
                {
                    case MdmWorkOrderCode.AccountTransfer:
                        {
                            defaultCommands = BuildDefaultCommandsForAccountTransferWorkOrder(wo, defaultWoSettings);
                        }
                        break;
                    case MdmWorkOrderCode.ContractDataVariations:
                        {
                            defaultCommands = BuildDefaultCommandsForContractDataVariationsWorkOrder(wo, defaultWoSettings);
                        }
                        break;
                    case MdmWorkOrderCode.DataReading:
                        {
                            defaultCommands = BuildDefaultCommandsForDataReadingWorkOrder(wo, defaultWoSettings, hesPlugin);
                        }
                        break;
                    case MdmWorkOrderCode.DeviceDataReading:
                        {
                            defaultCommands = BuildDefaultCommandsForDeviceDataReadingWorkOrder(wo, defaultWoSettings, hesPlugin);
                        }
                        break;
                    case MdmWorkOrderCode.DeviceReprogramming:
                        {
                            defaultCommands = BuildDefaultCommandsForDeviceReprogrammingWorkOrder(wo, defaultWoSettings);
                        }
                        break;
                    case MdmWorkOrderCode.DeviceReprogrammingCustom:
                        {
                            defaultCommands = BuildDefaultCommandsForDeviceReprogrammingCustomWorkOrder(wo, defaultWoSettings);
                        }
                        break;
                    case MdmWorkOrderCode.EmergencySubstitution:
                    case MdmWorkOrderCode.Shifting:
                    case MdmWorkOrderCode.Substitution:
                    case MdmWorkOrderCode.UnplannedSubstitution:
                    case MdmWorkOrderCode.SubstitutionWithoutReprogramming:
                        {
                            defaultCommands = BuildDefaultCommandsForAllSubstitutionWorkOrder(wo, defaultWoSettings);
                        }
                        break;
                    case MdmWorkOrderCode.Installation:
                        {
                            defaultCommands = BuildDefaultCommandsForInstallationWorkOrder(wo, defaultWoSettings);
                        }
                        break;
                    case MdmWorkOrderCode.EmergencyInstallation:
                        {
                            defaultCommands = BuildDefaultCommandsForEmergencyInstallationWorkOrder(wo, defaultWoSettings);
                        }
                        break;
                    case MdmWorkOrderCode.Removal:
                        {
                            defaultCommands = BuildDefaultCommandsForRemovalWorkOrder(wo, defaultWoSettings);
                        }
                        break;
                    case MdmWorkOrderCode.SupplyActivation:
                        {
                            defaultCommands = BuildDefaultCommandsForSupplyActivationWorkOrder(wo, defaultWoSettings);
                        }
                        break;
                    case MdmWorkOrderCode.SupplyActivationPostArrearage:
                        {
                            defaultCommands = BuildDefaultCommandsForSupplyActivationPostArrearageWorkOrder(wo, defaultWoSettings);
                        }
                        break;
                    case MdmWorkOrderCode.SupplyDisconnection:
                        {
                            defaultCommands = BuildDefaultCommandsForSupplyDisconnectionWorkOrder(wo, defaultWoSettings);
                        }
                        break;
                    case MdmWorkOrderCode.SupplyDisconnectionForArrearage:
                        {
                            defaultCommands = BuildDefaultCommandsForSupplyDisconnectionForArrearageWorkOrder(wo, defaultWoSettings);
                        }
                        break;
                    case MdmWorkOrderCode.SupplyReductionForArrearage:
                        {
                            defaultCommands = BuildDefaultCommandsForSupplyReductionForArrearageWorkOrder(wo, defaultWoSettings);
                        }
                        break;
                    case MdmWorkOrderCode.HesUpdate:
                        {
                            defaultCommands = BuildDefaultCommandsForHesUpdateWorkOrder(wo, defaultWoSettings);
                        }
                        break;
                    case MdmWorkOrderCode.OutboundCallingSlotsConfiguration:
                        {
                            defaultCommands = BuildDefaultCommandsForOutboundCallingSlotsConfigurationWorkOrder(wo, defaultWoSettings);
                        }
                        break;
                    case MdmWorkOrderCode.EndDeviceConfiguration:
                        {
                            defaultCommands = BuildDefaultCommandsForEndDeviceConfigurationWorkOrder(wo, defaultWoSettings);
                        }
                        break;

                    default:
                        throw new TrnNotSupportedException($"Build of Commands for Work Order Code {wo.Code} and Service {wo.Service} not supported");
                }

                if (!existingCommands.IsNullOrEmpty())
                    newCommands = GetRemainingOrNextCommands(wo, existingCommands, defaultCommands, defaultWoSettings, hesPlugin);
                else
                    newCommands.AddRange(defaultCommands);
            }
            catch (Exception ex)
            {
                throw new TrnCriticalException(UnitOfWork.Resources, $"Error while building Commands for Work Order Code {wo.Code} and Service {wo.Service}", ex.Message, null);
            }

            return newCommands;
        }

        private List<InternalCommandV1> GetRemainingOrNextCommands(InternalWorkOrderV1 wo, IEnumerable<InternalCommandV1> existingCommands, IEnumerable<InternalCommandV1> neededCommands, DefaultWorkOrderCommandSettingsV1 defaultWoSettings, MdmHesPluginKind? hesPlugin = null)
        {
            var newCommands = new List<InternalCommandV1>();

            var remainingCommands = existingCommands.GetRemainingCommands(neededCommands);

            if (remainingCommands?.Count() > 0)
            {
                newCommands.AddRange(remainingCommands);
                return newCommands;
            }

            bool allExecuted = existingCommands.AreAllExecutedAndProcessed();
            if (!allExecuted)
            {
                return new List<InternalCommandV1>();
            }

            switch (wo.Service)
            {
                case MdmServiceKind.Electric:
                    {
                        if (hesPlugin.HasValue && hesPlugin.Value == MdmHesPluginKind.EnelTwoBeat)
                        {
                            if (wo.ExecutionMode == MdmWorkOrderExecutionMode.WorkForce)
                            {
                                remainingCommands = GetNextCommandsForEnelTwoBeatPluginWorkForceWokOrder(wo, existingCommands, defaultWoSettings);
                            }
                            else
                            {
                                remainingCommands = GetNextCommandsForEnelTwoBeatPluginRemoteWokOrder(wo, existingCommands, defaultWoSettings);
                            }

                            if (remainingCommands?.Count() > 0)
                                newCommands.AddRange(remainingCommands);
                        }
                    }
                    break;

                default:
                    break;
            }

            return newCommands;
        }

        private List<InternalCommandV1> BuildAllExpectedCommands(InternalWorkOrderV1 wo, List<InternalCommandV1> existingCommands, MdmHesPluginKind? hesPlugin)
        {
            var expectedCommands = new List<InternalCommandV1>();

            if (existingCommands != null && existingCommands.Count > 0)
                expectedCommands.AddRange(existingCommands);

            var defaultWoSettings = _repoSwSettings.SearchForCompanyDefaultWorkOrderCommandSettings(wo.Company.Id);

            while (true)
            {
                expectedCommands.ForEach(x =>
                {
                    x.Status = MdmCommandStatus.Completed;
                });

                var newCommands = BuildNewCommands(wo, expectedCommands, defaultWoSettings, hesPlugin);

                if (newCommands == null || newCommands.Count == 0)
                    break;

                expectedCommands.AddRange(newCommands);
            }

            return expectedCommands;
        }


        [Obsolete("Da rimuovere dopo aver spostato l'invio dei comandi nei singoli servizi virtuali dei sac e gestire correttamente l'assegnazione delle proprietà")]
        public void UpdateCommandByResponse(InternalCommandHesV1 command, CommandEnqueuingResponseV1 response)
        {
            //vecchia gestione
            if (response.Status.HasValue)
            {
                switch (response.Status.Value)
                {
                    case MdmCommandRequestedStatus.Completed:
                        {
                            command.Status = MdmCommandStatus.Received;
                        }
                        break;
                    case MdmCommandRequestedStatus.Delivered:
                        {
                            command.Status = MdmCommandStatus.Pending;
                        }
                        break;
                    case MdmCommandRequestedStatus.Failed:
                        {
                            command.Status = MdmCommandStatus.Failed;
                            command.FailureInfo = response.FailureInfo;
                        }
                        break;
                }
            }

            if (!command.RequestSentDate.HasValue)
                command.RequestSentDate = response.RequestSentDate;

            if (command.RequestContent == null)
                command.RequestContent = response.RequestContent;

            if (!command.RequestAnswerDate.HasValue)
                command.RequestAnswerDate = response.RequestAnswerDate;

            if (command.RequestAnswerContent == null)
                command.RequestAnswerContent = response.RequestAnswerContent;

            if (command.OutcomeContent == null)
                command.OutcomeContent = response.OutcomeContent;

            if (!command.OutcomeDate.HasValue)
                command.OutcomeDate = response.OutcomeDate;

            if (command.OutcomeContent != null && !command.OutcomeDate.HasValue)
                command.OutcomeDate = DateTime.Now;

            if (!command.ExecutionDate.HasValue)
                command.ExecutionDate = response.ExecutionDate;

            if (!command.HesTicket.HasValue)
                command.HesTicket = response.HesTicket;

            if (!command.HesTicketForGroup.HasValue)
                command.HesTicketForGroup = response.HesTicketForGroup;

            _repoCommands.Update(command);
        }

        public void BulkUpdateForSuccessfulSentCommandsIfAllowed(List<InternalSentWithoutResponseCommandInfoV1> sentCommandsInfo)
        {
            _repoCommands.BulkUpdateForSentCommandsIfAllowed(sentCommandsInfo);
        }

        public void BulkUpdateForSuccessfulSentCommandsIfAllowed(MdmCommandSource commandSource, List<InternalSentCommandInfoV1> sentCommandsInfo)
        {
            _repoCommands.BulkUpdateForSentCommandsIfAllowed(commandSource, sentCommandsInfo);
        }

        public void BulkUpdateForRejectedCommandsIfAllowed(List<InternalRejectedCommandInfoV1> rejectedCommandsInfo)
        {
            _repoCommands.BulkUpdateForRejectedCommandsIfAllowed(rejectedCommandsInfo);
        }

        private void FillWithCommandContentOrFailedInfo(InternalCommandV1 command, ICommandContent commandContent)
        {
            if (commandContent != null)
            {
                command.Content = commandContent.TrySerializeAsJson(UnitOfWork.Context);
            }
            else
            {
                FillWithFailedInfo(command);
            }
        }

        private void FillWithFailedInfo(InternalCommandV1 command)
        {
            command.Status = MdmCommandStatus.Failed;
            command.FailureInfo = new CommandFailureInfoV1() { Code = MdmCommandErrorCode.MissingWorkForceData };
        }
    }
}
