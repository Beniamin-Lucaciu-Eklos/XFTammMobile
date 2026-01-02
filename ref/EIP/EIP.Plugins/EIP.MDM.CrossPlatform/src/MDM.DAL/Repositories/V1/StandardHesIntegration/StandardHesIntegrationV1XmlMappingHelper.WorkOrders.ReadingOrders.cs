using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.ReadingOrders;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration
{
    public static partial class StandardHesIntegrationV1XmlMappingHelper
    {
        public static string GetReadingOrdersRequest(List<InternalCommandHesV1> requests, Guid hesTicketForGroup, ITrnContext context)
        {
            var rroRequest = new ReadingOrderRequest()
            {
                RequestId = hesTicketForGroup.ToString(),
                Action = ReadingOrderRequestAction.Create,
                RequestTimestamp = DateTime.Now.AsUnspecified(),
                RequestTimestampSpecified = true,
            };

            rroRequest.Create = new ReadingOrderRequestCreate()
            {
                OrdersCount = requests.Count.ToString(),
                Order = new ReadingOrderRequestCreateOrder[requests.Count]
            };

            for (int i = 0; i < requests.Count; i++)
            {
                WorkOrderDataReadingElectricContentExtendedV1 woDrReq = requests[i].Content.DeserializeJson<WorkOrderDataReadingElectricContentExtendedV1>(context);

                rroRequest.CompanyCode = woDrReq.CompanyCode;

                rroRequest.Create.Order[i] = new ReadingOrderRequestCreateOrder()
                {
                    RequestId = requests[i].HesTicket?.ToString() ?? requests[i].WorkOrder?.RequestId,
                    SupplyPointCode = requests[i].SupplyPointCode,
                    MeterSerialNumber = requests[i].TargetExternalId.IfNullOrEmpty(() => requests[i].DeviceSerialNumber),
                    StartDate = (requests[i].StartDate ?? DateTime.Now).AsUnspecified(),
                    DueDate = requests[i].DueDate.AsUnspecified(),
                    ExecutionMode = MapExecutionModeForReadingOrderRequest(requests[i].WorkOrderExecutionMode, requests[i].WorkOrderExecutionModeStrategy),
                    ReadingPeriod = MapReadingPeriodType(woDrReq, context),
                    ExternalId = requests[i].WorkOrder?.ExternalId,
                };
            };

            return rroRequest.SerializeAsXml(Encoding.UTF8);
        }

        public static string GetCancellationReadingOrdersRequest(List<InternalCommandHesV1> requests, Guid hesTicketForGroup, ITrnContext context)
        {
            var rroRequest = new ReadingOrderRequest()
            {
                RequestId = hesTicketForGroup.ToString(),
                Action = ReadingOrderRequestAction.Cancel,
                RequestTimestamp = DateTime.Now.AsUnspecified(),
                RequestTimestampSpecified = true,
            };

            rroRequest.Cancel = new ReadingOrderRequestCancel()
            {
                OrdersCount = requests.Count.ToString(),
            };

            var requestIdList = new List<string>();

            for (int i = 0; i < requests.Count; i++)
            {
                var canc = requests[i].Content.DeserializeJson<CancellationCommandContentExtendedV1>(context);

                rroRequest.CompanyCode = canc.CompanyCode;
                requestIdList.Add(canc.RequestIdToCancel);
            };

            rroRequest.Cancel.RequestId = requestIdList.ToArray();

            return rroRequest.SerializeAsXml(Encoding.UTF8);
        }

        private static ReadingPeriodType MapReadingPeriodType(WorkOrderDataReadingElectricContentV1 woDrReq, ITrnContext context)
        {
            switch (woDrReq.Criteria.Value)
            {
                case MdmDataReadingFilterMode.Equal:
                    // Gabriele: currently (1G meters) only 1st day of current month is supported
                    if (woDrReq.Day.Value.Year == DateTime.Now.Year && woDrReq.Day.Value.Month == DateTime.Now.Month && woDrReq.Day.Value.Day == 1)
                    {
                        return ReadingPeriodType.Current;
                    }
                    else
                    {
                        throw new TrnWrongParameterException(context.Resources, MdmProperty.Day.ToKvp(woDrReq.Day.Value));
                    }
                case MdmDataReadingFilterMode.Billing:
                    if (woDrReq.BillingPeriod.HasValue && woDrReq.BillingPeriod.Value == MdmDataReadingBillingPeriod.Last)
                    {
                        return ReadingPeriodType.LastBillingPeriod;
                    }
                    else if (woDrReq.BillingPeriod.HasValue && woDrReq.BillingPeriod.Value == MdmDataReadingBillingPeriod.Previous)
                    {
                        return ReadingPeriodType.PreviousBillingPeriod;
                    }
                    else
                    {
                        throw new TrnWrongParameterException(context.Resources, MdmProperty.BillingPeriod.ToKvp(woDrReq.BillingPeriod.Value));
                    }
                default:
                    throw new TrnWrongParameterException(context.Resources, MdmProperty.Criteria.ToKvp(woDrReq.Criteria.Value));
            }
        }

        public static InternalCommandV1 MapReadingOrderResponse(ReadingOrderResponse responseItem)
        {
            if (responseItem == null)
                return null;

            Guid tempHesTkt;

            Guid? responseTicket = null;
            if (Guid.TryParse(responseItem.RequestId, out tempHesTkt))
                responseTicket = tempHesTkt;

            var item = new InternalCommandV1()
            {
                HesTicket = responseTicket,
                Status = MapMdmCommandStatus(responseItem.Outcome),
                RequestAnswerDate = responseItem.MessageTimestamp,
                RequestAnswerContent = new CommandAnswerContentV1()
                {
                    Source = MdmCommandAnswerSource.StandardXmlHesIntegrationReadingOrderResponse,
                    Raw = responseItem.SerializeAsXml(Encoding.UTF8),
                }
            };

            if (responseItem.Outcome == OutcomeType.Failed)
            {
                item.FailureInfo = new CommandFailureInfoV1()
                {
                    Code = MdmCommandErrorCode.GenericError,
                    Message = BuildFailureInfoMessageFromXmlErrorInfo(responseItem.ErrorCode, responseItem.ErrorMessage)
                };
            }

            return item;
        }


        private static MdmCommandStatus MapMdmCommandStatus(OutcomeType outcome)
        {
            switch (outcome)
            {
                case OutcomeType.Success:
                    return MdmCommandStatus.Completed;
                case OutcomeType.Failed:
                    return MdmCommandStatus.Failed;
                default:
                    throw new TrnNotSupportedException($"OutcomeType \"{outcome}\" not supported");
            }
        }

        public static InternalReadingRawDataV1 MapReadingOrderPublishData(ReadingOrderPublishReadingOrderInfo info, ReadingOrderPublishExecutionReading reading)
        {
            var item = new InternalReadingRawDataV1()
            {
                DeviceSerialNumber = info.MeterSerialNumber,
                Timestamp = reading.Timestamp,
                Source = MdmExternalDataSource.Hes,
                RemoteReadingId = MdmConstants.DefaultRemoteReadingId,
                ValidationStatus = MdmReadingValidity.Ok,
                Origin = MdmReadingOrigin.DataReading,
                ReadingType = MdmReadingType.BillingPeriod,
            };

            item.PhysicalQuantity = MapMdmReadingMeasureType(reading.PhysicalQuantity);

            item.ValidationStatus = MapMdmReadingValidity(reading.Validity);

            FillValues(item, reading.Values);

            return item;
        }

        private static MdmReadingValidity MapMdmReadingValidity(ValidityType validity)
        {
            switch (validity)
            {
                case ValidityType.Valid:
                    return MdmReadingValidity.Ok;
                case ValidityType.Partial:
                case ValidityType.Invalid:
                    return MdmReadingValidity.Invalid;
                default:
                    throw new TrnNotSupportedException($"ValidityType \"{validity}\" not supported");
            }
        }

        public static InternalCommandRawDataV1 MapPublishReadingOrderForInternalCommandRawData(ReadingOrderPublish publishItem)
        {
            InternalCommandRawDataV1 item = new InternalCommandRawDataV1()
            {
                HesTicket = Guid.Parse(publishItem.RequestId),
                OutcomeDate = DateTime.Now,
                OutcomeContent = new CommandOutcomeContentV1()
                {
                    Source = MdmCommandOutcomeSource.StandardXmlHesIntegrationPublishReadingOrder,
                    Raw = publishItem.SerializeAsXml(Encoding.UTF8),
                },
            };

            return item;
        }

        public static InternalCommandV1 MapPublishReadingOrderOutcome(ReadingOrderPublish publishItem)
        {
            Guid tempHesTkt;

            InternalCommandV1 item = new InternalCommandV1()
            {
                HesTicket = Guid.TryParse(publishItem.RequestId, out tempHesTkt) ? Guid.Parse(publishItem.RequestId) : (Guid?)null,
                ExecutionDate = publishItem.Execution?.ExecutionTimestamp,
                OutcomeDate = DateTime.Now,
                OutcomeContent = new CommandOutcomeContentV1()
                {
                    Source = MdmCommandOutcomeSource.StandardXmlHesIntegrationPublishReadingOrder,
                    Raw = publishItem.SerializeAsXml(Encoding.UTF8),
                },
                Status = MapMdmCommandStatus(publishItem.Outcome)
            };

            if (publishItem.Outcome == OutcomeType.Failed)
            {
                item.FailureInfo = new CommandFailureInfoV1()
                {
                    Code = MdmCommandErrorCode.GenericError,
                    Message = BuildFailureInfoMessageFromXmlErrorInfo(publishItem.ErrorCode, publishItem.ErrorMessage)
                };
            }

            return item;
        }


        private static ExecutionModeType MapExecutionModeForReadingOrderRequest(MdmWorkOrderExecutionMode? executionMode, MdmWorkOrderExecutionModeStrategy? executionModeStrategy)
        {
            if (!executionMode.HasValue)
                return ExecutionModeType.Remote;

            switch (executionMode.Value)
            {
                case MdmWorkOrderExecutionMode.Remote:
                    if (executionModeStrategy.HasValue && executionModeStrategy.Value == MdmWorkOrderExecutionModeStrategy.SwitchToWorkForceIfRemoteExecutionFailed)
                        return ExecutionModeType.Auto;
                    else
                        return ExecutionModeType.Remote;
                case MdmWorkOrderExecutionMode.WorkForce:
                    return ExecutionModeType.WorkForce;
                default:
                    throw new TrnNotSupportedException($"MdmWorkOrderExecutionMode \"{executionMode}\" not supported");
            }
        }
    }
}
