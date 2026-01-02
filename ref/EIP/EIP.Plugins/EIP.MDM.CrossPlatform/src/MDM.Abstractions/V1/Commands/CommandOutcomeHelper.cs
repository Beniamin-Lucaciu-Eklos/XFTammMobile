using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.FailureInfo;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    public static class CommandOutcomeHelper
    {
        public static List<InternalReadingRawDataV1> GetTammMobileBillingPeriodReadings(InternalCommandV1 command, ITrnContext context)
        {
            var readings = new List<InternalReadingRawDataV1>();
            var outcomeContent = command.OutcomeContent;

            if (outcomeContent != null && outcomeContent.Source == MdmCommandOutcomeSource.WorkForceFinalize)
            {
                var tammMobileOutcome = TammMobileActivityOutcomeV1Helper.GetTammMobileOutcome(outcomeContent, context);
                var mobileReadings = TammMobileActivityOutcomeV1Helper.ExtractRawReadings(tammMobileOutcome);
                readings = mobileReadings?.Where(x => x.ReadingType == MdmReadingType.BillingPeriod).ToList() ?? new List<InternalReadingRawDataV1>();
            }

            return readings;
        }

        public static void SetWorkOrderReadingsInfoByCommandCodeIfNeeded(IEnumerable<InternalReadingRawDataV1> readings, string commandCode)
        {
            if (readings == null || commandCode.IsNullOrWhiteSpace())
                return;

            readings.Each(reading =>
            {
                if (!reading.Origin.HasValue || !reading.Origin.HasDefinedValue() || !reading.ReadingType.HasValue || !reading.ReadingType.HasDefinedValue())
                {
                    var info = commandCode.ComputeDefaultReadingsInfoByCommandCode();

                    switch (commandCode)
                    {
                        case MdmCommandCode.SupplyActivation:
                        case MdmCommandCode.SupplyActivationPostArrearage:
                        case MdmCommandCode.SupplyDisconnection:
                        case MdmCommandCode.SupplyDisconnectionForArrearage:
                        case MdmCommandCode.SupplyReductionForArrearage:
                        case MdmCommandCode.AccountTransfer:
                        case MdmCommandCode.DeviceReprogramming:
                        case MdmCommandCode.ContractDataVariations:
                        case MdmCommandCode.DeviceDisplayLanguageReprogramming:
                        case MdmCommandCode.DeviceDisplayReprogramming:
                        case MdmCommandCode.TariffReprogramming:
                        case MdmCommandCode.DiagnosticsReset:
                        case MdmCommandCode.Installation:
                        case MdmCommandCode.Removal:
                            {
                                reading.ReadingType = info.Item1;
                                reading.Origin = info.Item2;
                            }
                            break;

                        case MdmCommandCode.DataReadingLoadCurves:
                        case MdmCommandCode.DataReadingTotalizers:
                        case MdmCommandCode.LoadProfilesReading:
                        case MdmCommandCode.TotalizersReading:
                        case MdmCommandCode.CompleteMeasuresReading:
                            {
                                if (!reading.ReadingType.HasValue || !reading.ReadingType.HasDefinedValue())
                                    reading.ReadingType = info.Item1;

                                reading.Origin = MdmReadingOrigin.DataReading;
                            }
                            break;

                        default:
                            {
                                if (!reading.ReadingType.HasValue || !reading.ReadingType.HasDefinedValue())
                                    reading.ReadingType = info.Item1;

                                if (!reading.Origin.HasValue || !reading.Origin.HasDefinedValue())
                                    reading.Origin = info.Item2;
                            }
                            break;
                    }
                }
            });
        }

        public static InternalCommandV1 ParseTammHesOutcomeContentForInternalCommand(string raw, ITrnContext context)
        {
            TammHesCommandActionRequestV1 outcome = raw.TryDeserializeJson<TammHesCommandActionRequestV1>(context);

            InternalCommandV1 command = new InternalCommandV1();
            Guid ticket;

            if (Guid.TryParse(outcome.ExternalId, out ticket))
                command.HesTicket = ticket;

            command.ExecutionDate = outcome.ExecutionDate;
            switch (outcome.Status)
            {
                case MdmCommandRequestedStatus.Completed:
                    command.Status = MdmCommandStatus.Completed;
                    break;
                case MdmCommandRequestedStatus.Delivered:
                    command.Status = MdmCommandStatus.Pending;
                    break;
                case MdmCommandRequestedStatus.Failed:
                    command.Status = MdmCommandStatus.Failed;
                    if (outcome.FailureInfo != null)
                    {
                        command.FailureInfo = new CommandFailureInfoV1() { Code = outcome.FailureInfo.Code, Message = outcome.FailureInfo.Message };
                    }
                    break;
            }

            return command;
        }

        public static InternalCommandV1 ParseTammHesResponseAsOutcomeForInternalCommand(string raw, ITrnContext context)
        {
            var response = raw.TryDeserializeJson<TammHesCommandResponseV1>(context);

            InternalCommandV1 command = new InternalCommandV1();
            command.HesTicket = response.Ticket;
            command.ExecutionDate = response.ExecutionDate;

            if (response.IsAccepted())
            {
                command.Status = MdmCommandStatus.Completed;
            }
            else
            {
                command.Status = MdmCommandStatus.Failed;
                command.FailureInfo = new CommandFailureInfoV1()
                {
                    Code = MdmCommandErrorCode.GenericError,
                    Message = new string[] { $"{response.ErrorCode}", response.ErrorDescription }.SafeJoinNoNulls(TrnSeparators.ValuesSeparator)
                };
            }

            return command;
        }

        public static InternalCommandV1 ParseDeviceCommunicationSessionStatisticsAsOutcomeForInternalCommand(string raw, ITrnContext context)
        {
            var response = raw.TryDeserializeJson<DeviceCommunicationSessionStatisticsRawDataV1>(context);

            Guid tempHesTkt;
            Guid? responseTicket = null;
            if (Guid.TryParse(response.CommandExternalId, out tempHesTkt))
                responseTicket = tempHesTkt;


            InternalCommandV1 command = new InternalCommandV1();
            command.HesTicket = responseTicket;
            command.ExecutionDate = response.Date;

            if (response.Result == MdmDeviceCommunicationResult.Success)
            {
                command.Status = MdmCommandStatus.Completed;
            }
            else
            {
                command.Status = MdmCommandStatus.Failed;

                var compressedInfo = new CommandDeviceCommunicationSessionStatisticsHesFailureInfoV1()
                {
                    FailReason = response.FailReason?.GetDbValue(),
                    LastStep = response.LastHesStrategyStep?.GetDbValue(),
                    Result = response.Result?.GetDbValue(),
                    CompletedSteps = response.HesStrategyCompletedSteps?.Select(x=>x.GetDbValue())?.ToArray().SafeJoinNoNulls(TrnSeparators.ValuesSeparator)
                };

                command.FailureInfo = new CommandFailureInfoV1()
                {
                    Code = MdmCommandErrorCode.GenericError,
                    Message = compressedInfo.TrySerializeAsJson(context),
                };
            }

            return command;
        }
    }
}
