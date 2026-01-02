using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Commands
{
    public partial class CommandV1Service
    {
        public CommandOutcomeInfoV1 GetCommandOutcomeInfo(InternalCommandV1 command)
        {
            string errorMessage = null;
            InternalCommandV1 parsedCommand = null;

            var outcomeContent = command.OutcomeContent;
            try
            {
                switch (outcomeContent.Source)
                {
                    case MdmCommandOutcomeSource.EnelTwoBeatEnterLVNResponse:
                        {
                            parsedCommand = ParseEnelTwoBeatEnterLvnResponse(outcomeContent.Raw);
                        }
                        break;

                    case MdmCommandOutcomeSource.EnelTwoBeatPublishViro:
                        {
                            parsedCommand = ParseEnelTwoBeatPublishViroForInternalCommand(outcomeContent.Raw);
                        }
                        break;

                    case MdmCommandOutcomeSource.EnelTwoBeatPublishVvro:
                        {
                            parsedCommand = ParseEnelTwoBeatPublishVvroForInternalCommand(outcomeContent.Raw);
                        }
                        break;

                    case MdmCommandOutcomeSource.TammHesUpdate:
                        {
                            parsedCommand = ParseTammHesOutcomeContentForInternalCommand(outcomeContent.Raw);
                        }
                        break;

                    case MdmCommandOutcomeSource.TammHesResponse:
                        {
                            parsedCommand = ParseTammHesResponseAsOutcomeForInternalCommand(outcomeContent.Raw);
                        }
                        break;

                    case MdmCommandOutcomeSource.DeviceCommunicationSessionStatistics:
                        {
                            parsedCommand = ParseDeviceCommunicationSessionStatisticsAsOutcomeForInternalCommand(outcomeContent.Raw);
                        }
                        break;

                    case MdmCommandOutcomeSource.StandardXmlHesIntegrationLowVoltageNetworkInventoryResponse:
                        {
                            parsedCommand = ParseStandardHesIntegrationLowVoltageNetworkInventoryResponse(outcomeContent.Raw);
                        }
                        break;

                    case MdmCommandOutcomeSource.StandardXmlHesIntegrationSupplyPointResponse:
                        {
                            parsedCommand = ParseStandardHesIntegrationSupplyPointResponse(outcomeContent.Raw);
                        }
                        break;

                    case MdmCommandOutcomeSource.StandardXmlHesIntegrationMeterResponse:
                        {
                            parsedCommand = ParseStandardHesIntegrationMeterResponse(outcomeContent.Raw);
                        }
                        break;

                    case MdmCommandOutcomeSource.StandardXmlHesIntegrationSupplyPointMeterInventoryResponse:
                        {
                            parsedCommand = ParseStandardHesIntegrationSupplyPointMeterInventoryResponse(outcomeContent.Raw);
                        }
                        break;

                    case MdmCommandOutcomeSource.StandardXmlHesIntegrationOperationalUnitResponse:
                        {
                            parsedCommand = ParseStandardHesIntegrationOperationalUnitResponse(outcomeContent.Raw);
                        }
                        break;

                    case MdmCommandOutcomeSource.StandardXmlHesIntegrationOperatorResponse:
                        {
                            parsedCommand = ParseStandardHesIntegrationOperatorResponse(outcomeContent.Raw);
                        }
                        break;

                    default:
                        throw new TrnNotSupportedException($"GetCommandOutcomeInfo for source {outcomeContent.Source} not supported");
                }

            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
            }

            var commandInfo = new CommandOutcomeInfoV1()
            {
                Source = outcomeContent.Source,
            };

            if (parsedCommand != null)
            {
                commandInfo.Status = parsedCommand.Status;
                commandInfo.ExecutionDate = parsedCommand.ExecutionDate ?? parsedCommand.OutcomeDate;
                if (parsedCommand.Status == MdmCommandStatus.Completed)
                    commandInfo.Data = GetCommandOutcomeExtraData(command.OutcomeContent);

                if (parsedCommand.Status != MdmCommandStatus.Completed)
                {
                    commandInfo.FailureInfo = parsedCommand.FailureInfo;
                }
            }
            else
            {
                commandInfo.Status = MdmCommandStatus.Failed;
                commandInfo.FailureInfo = new CommandFailureInfoV1()
                {
                    Code = MdmCommandErrorCode.WrongFormat,
                    Message = errorMessage,
                };
            }

            return commandInfo;
        }

        public CommandOutcomeDataV1 GetCommandOutcomeExtraData(CommandOutcomeContentV1 outcomeContent)
        {
            var data = new CommandOutcomeDataV1();

            if (outcomeContent != null)
            {
                switch (outcomeContent.Source)
                {
                    case MdmCommandOutcomeSource.EnelTwoBeatPublishViro:
                        {
                            data.ElectricInterruptions = ParsePublishViroForInterruptions(outcomeContent.Raw);
                        }
                        break;

                    case MdmCommandOutcomeSource.EnelTwoBeatPublishVvro:
                        {
                            data.ElectricVoltageVariations = ParsePublishVvroForVoltageVariations(outcomeContent.Raw);
                        }
                        break;

                    default:
                        //Nothing to do
                        break;
                }
            }

            return data;
        }
    }
}
