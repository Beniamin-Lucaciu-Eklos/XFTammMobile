using DBEnum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat.Processes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using WriteMeterRegistersService1_0;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat
{
    public static partial class EnelTwoBeatV1MappingHelper
    {
        public static List<InternalCommandV1> MapLoadProfileResponse(enterLpResponseList enterLpResponse)
        {
            if (enterLpResponse == null)
                return null;

            List<InternalCommandV1> items = new List<InternalCommandV1>();
            Guid tempHesTkt;

            Guid? responseTicket = null;
            if (Guid.TryParse(enterLpResponse.requestListIdentifier, out tempHesTkt))
                responseTicket = tempHesTkt;

            if (enterLpResponse.enterLpResponse == null || enterLpResponse.enterLpResponse.Length == 0)
            {
                InternalCommandV1 item = new InternalCommandV1()
                {
                    HesTicket = responseTicket,
                    Status = MapMdmCommandStatus(enterLpResponse.responseStatus),
                    ExecutionDate = DateTime.Now,
                    OutcomeDate = DateTime.Now,
                    OutcomeContent = new CommandOutcomeContentV1()
                    {
                        Source = MdmCommandOutcomeSource.EnelTwoBeatEnterLPResponse,
                        Raw = enterLpResponse.SerializeAsXml(Encoding.UTF8),
                    },
                };

                if (!enterLpResponse.informationAboutTheError.IsNullOrWhiteSpace())
                {
                    item.FailureInfo = new CommandFailureInfoV1()
                    {
                        Code = MdmCommandErrorCode.GenericError,
                        Message = enterLpResponse.informationAboutTheError
                    };
                }

                items.Add(item);
            }
            else
            {
                foreach (enterLpResponseListEnterLpResponse enterLpResponseItem in enterLpResponse.enterLpResponse)
                {
                    Guid? responseTicketForItem = Guid.TryParse(enterLpResponseItem.replyId, out tempHesTkt) ? Guid.Parse(enterLpResponseItem.replyId) : responseTicket;

                    InternalCommandV1 item = new InternalCommandV1()
                    {
                        HesTicket = responseTicketForItem,
                        ExecutionDate = DateTime.Now,
                        OutcomeDate = DateTime.Now,
                        OutcomeContent = new CommandOutcomeContentV1()
                        {
                            Source = MdmCommandOutcomeSource.EnelTwoBeatEnterLPResponse,
                            Raw = enterLpResponse.SerializeAsXml(Encoding.UTF8),
                        },
                        Status = MapMdmCommandStatus(enterLpResponseItem.result)
                    };

                    if (!enterLpResponseItem.errorCode.IsNullOrWhiteSpace() || !enterLpResponseItem.errorReason.IsNullOrWhiteSpace())
                    {
                        item.FailureInfo = new CommandFailureInfoV1()
                        {
                            Code = MdmCommandErrorCode.GenericError,
                            Message = new string[] { enterLpResponseItem.errorCode, enterLpResponseItem.errorReason }.SafeJoin(TrnSeparators.ValuesSeparator)
                        };
                    }

                    items.Add(item);
                }
            }

            return items;
        }

        private static MdmCommandStatus MapMdmCommandStatus(enterLpResponseListResponseStatus status)
        {
            switch (status)
            {
                case enterLpResponseListResponseStatus.OK:
                    return MdmCommandStatus.Completed;
                case enterLpResponseListResponseStatus.ERROR:
                case enterLpResponseListResponseStatus.FAILED:
                    return MdmCommandStatus.Failed;
                default:
                    throw new TrnNotSupportedException($"enterLpResponseListResponseStatus \"{status}\" not supported");
            }
        }

        private static MdmCommandStatus MapMdmCommandStatus(enterLpResponseListEnterLpResponseResult status)
        {
            switch (status)
            {
                case enterLpResponseListEnterLpResponseResult.OK:
                    return MdmCommandStatus.Completed;
                case enterLpResponseListEnterLpResponseResult.FAILED:
                    return MdmCommandStatus.Failed;
                default:
                    throw new TrnNotSupportedException($"enterLpResponseListEnterLpResponseResult \"{status}\" not supported");
            }
        }

        public static List<InternalCommandV1> MapEnterMeterResponse(enterMeterResponse enterMeterResponse, string rawEnterMeterResponse)
        {
            if (enterMeterResponse == null)
                return null;

            List<InternalCommandV1> items = new List<InternalCommandV1>();
            Guid tempHesTkt;

            Guid? responseTicket = null;
            if (Guid.TryParse(enterMeterResponse.replyId, out tempHesTkt))
                responseTicket = tempHesTkt;

            InternalCommandV1 item = new InternalCommandV1()
            {
                HesTicket = responseTicket,
                ExecutionDate = DateTime.Now,
                OutcomeDate = DateTime.Now,
                OutcomeContent = new CommandOutcomeContentV1()
                {
                    Source = MdmCommandOutcomeSource.EnelTwoBeatEnterMeterResponse,
                    Raw = rawEnterMeterResponse,
                },

                Status = MapMdmCommandStatus(enterMeterResponse.result)
            };

            if (!enterMeterResponse.errorCode.IsNullOrWhiteSpace() || !enterMeterResponse.errorReason.IsNullOrWhiteSpace())
            {
                item.FailureInfo = new CommandFailureInfoV1()
                {
                    Code = MdmCommandErrorCode.GenericError,
                    Message = new string[] { enterMeterResponse.errorCode, enterMeterResponse.errorReason }.SafeJoin(TrnSeparators.ValuesSeparator)
                };
            }

            items.Add(item);

            return items;
        }

        public static List<InternalCommandV1> MapEnterCmoResponse_2G(WorkOrderActivityExecutionRequestReply1 workOrderActivityRequestReply)
        {
            if (workOrderActivityRequestReply == null)
                return null;

            List<InternalCommandV1> items = new List<InternalCommandV1>();
            Guid tempHesTkt;

            Guid? responseTicket = null;
            if (Guid.TryParse(workOrderActivityRequestReply.Header.CorrelationID, out tempHesTkt))
                responseTicket = tempHesTkt;

            if (workOrderActivityRequestReply.Payload == null || workOrderActivityRequestReply.Payload.Length == 0)
            {
                InternalCommandV1 item = new InternalCommandV1()
                {
                    HesTicket = responseTicket,
                    Status = MapReplyResult(workOrderActivityRequestReply.Reply.Result),
                    RequestAnswerDate = workOrderActivityRequestReply.Header.Timestamp,
                    RequestAnswerContent = new CommandAnswerContentV1()
                    {
                        Source = MdmCommandAnswerSource.EnelTwoBeatEnterCMOResponse,
                        Raw = workOrderActivityRequestReply.SerializeAsXml(Encoding.UTF8),
                    }
                };

                if (!workOrderActivityRequestReply.Reply.ErrorDescription.IsNullOrWhiteSpace())
                {
                    item.FailureInfo = new CommandFailureInfoV1()
                    {
                        Code = MdmCommandErrorCode.GenericError,
                        Message = workOrderActivityRequestReply.Reply.ErrorDescription
                    };
                }

                items.Add(item);
            }
            else
            {
                foreach (WorkOrderActivityExecutionRequestReply workOrderActivityExecutionRequestReply in workOrderActivityRequestReply.Payload)
                {
                    Guid? responseTicketForItem = Guid.TryParse(workOrderActivityExecutionRequestReply.RequestId, out tempHesTkt) ? Guid.Parse(workOrderActivityExecutionRequestReply.RequestId) : responseTicket;

                    InternalCommandV1 item = new InternalCommandV1()
                    {
                        HesTicket = responseTicketForItem,
                        RequestAnswerDate = DateTime.Now,
                        RequestAnswerContent = new CommandAnswerContentV1()
                        {
                            Source = MdmCommandAnswerSource.EnelTwoBeatEnterCMOResponse,
                            Raw = workOrderActivityExecutionRequestReply.SerializeAsXml(Encoding.UTF8),
                        },
                        Status = MapResultCode(workOrderActivityExecutionRequestReply.WorkOrder.ResultCode)
                    };

                    if (workOrderActivityExecutionRequestReply.Error != null && (!workOrderActivityExecutionRequestReply.Error.ErrorCode.IsNullOrWhiteSpace() || !workOrderActivityExecutionRequestReply.Error.ErrorDescription.IsNullOrWhiteSpace()))
                    {
                        item.FailureInfo = new CommandFailureInfoV1()
                        {
                            Code = MdmCommandErrorCode.GenericError,
                            Message = new string[] { workOrderActivityExecutionRequestReply.Error.ErrorCode, workOrderActivityExecutionRequestReply.Error.ErrorDescription }.SafeJoin(TrnSeparators.ValuesSeparator)
                        };
                    }

                    items.Add(item);
                }
            }

            return items;
        }

        public static List<InternalCommandV1> MapCmoCancellationResponse(WorkOrderActivityCancellationRequestReply1 workOrderCancellationRequestReply)
        {
            if (workOrderCancellationRequestReply == null || workOrderCancellationRequestReply.Header == null || workOrderCancellationRequestReply.Reply == null)
                return null;

            List<InternalCommandV1> items = new List<InternalCommandV1>();
            Guid tempHesTkt;

            Guid? responseTicket = null;
            if (Guid.TryParse(workOrderCancellationRequestReply.Header.CorrelationID, out tempHesTkt))
                responseTicket = tempHesTkt;

            InternalCommandV1 item = new InternalCommandV1()
            {
                IsCancellationCommandByHesResponse = true,
                HesTicket = responseTicket,
                Status = MapCancellationReplyResult(workOrderCancellationRequestReply.Reply.Result),
                ExecutionDate = workOrderCancellationRequestReply.Header.Timestamp,
                OutcomeDate = DateTime.Now,
                OutcomeContent = new CommandOutcomeContentV1()
                {
                    Source = MdmCommandOutcomeSource.EnelTwoBeatEnterCMOResponse,
                    Raw = workOrderCancellationRequestReply.SerializeAsXml(Encoding.UTF8),
                }
            };

            if (workOrderCancellationRequestReply.Payload?.WorkOrderActivityCancellationRequestReply?.Error != null && ((!workOrderCancellationRequestReply.Payload?.WorkOrderActivityCancellationRequestReply?.Error?.ErrorCode?.IsNullOrWhiteSpace() ?? false) || (!workOrderCancellationRequestReply.Payload?.WorkOrderActivityCancellationRequestReply?.Error?.ErrorDescription?.IsNullOrWhiteSpace() ?? false)))
            {
                item.FailureInfo = new CommandFailureInfoV1()
                {
                    Code = MdmCommandErrorCode.GenericError,
                    Message = new string[] { workOrderCancellationRequestReply.Payload?.WorkOrderActivityCancellationRequestReply?.Error?.ErrorCode, workOrderCancellationRequestReply.Payload?.WorkOrderActivityCancellationRequestReply?.Error?.ErrorDescription }.SafeJoin(TrnSeparators.ValuesSeparator)
                };
            }

            items.Add(item);

            return items;
        }

        private static MdmCommandStatus MapReplyResult(ReplyResult replyResult)
        {
            switch (replyResult)
            {
                case ReplyResult.OK:
                    return MdmCommandStatus.Completed;
                case ReplyResult.KO:
                    return MdmCommandStatus.Failed;
                default:
                    throw new NotSupportedException($"ReplyResult {replyResult} not mapped yet!");
            }
        }

        private static MdmCommandStatus MapCancellationReplyResult(ReplyResult cancellationReplyResult)
        {
            switch (cancellationReplyResult)
            {
                case ReplyResult.OK:
                    return MdmCommandStatus.Completed;
                case ReplyResult.KO:
                    return MdmCommandStatus.Failed;
                default:
                    throw new NotSupportedException($"ReplyResult {cancellationReplyResult} not mapped yet!");
            }
        }

        private static MdmCommandStatus MapResultCode(string resultCode)
        {
            switch (resultCode)
            {
                case "OK":
                    return MdmCommandStatus.Completed;
                case "KO":
                    return MdmCommandStatus.Failed;
                default:
                    throw new NotSupportedException($"ResultCode {resultCode} not mapped yet!");
            }
        }

        /// <remarks>For Enter Meter, we don't have Outcome: PublishCommissioning may never be sent. Set Command status directly to Completed when Response is OK</remarks>
        private static MdmCommandStatus MapMdmCommandStatus(enterMeterResponseResult status)
        {
            switch (status)
            {
                case enterMeterResponseResult.OK:
                    return MdmCommandStatus.Completed;
                case enterMeterResponseResult.ERROR:
                case enterMeterResponseResult.FAILED:
                    return MdmCommandStatus.Failed;
                default:
                    throw new TrnNotSupportedException($"enterMeterResponseResult \"{status}\" not supported");
            }
        }

        public static List<InternalCommandV1> MapEnterCmoResponse(enterCmoResponseList enterCmoResponse)
        {
            if (enterCmoResponse == null)
                return null;

            List<InternalCommandV1> items = new List<InternalCommandV1>();
            Guid tempHesTkt;

            Guid? responseTicket = null;
            if (Guid.TryParse(enterCmoResponse.requestListIdentifier, out tempHesTkt))
                responseTicket = tempHesTkt;

            if (enterCmoResponse.enterCmoResponse == null || enterCmoResponse.enterCmoResponse.Length == 0)
            {
                InternalCommandV1 item = new InternalCommandV1()
                {
                    HesTicket = responseTicket,
                    Status = MapMdmCommandStatus(enterCmoResponse.responseStatus),
                    RequestAnswerDate = DateTime.Now,
                    RequestAnswerContent = new CommandAnswerContentV1()
                    {
                        Source = MdmCommandAnswerSource.EnelTwoBeatEnterCMOResponse,
                        Raw = enterCmoResponse.SerializeAsXml(Encoding.UTF8),
                    }
                };

                if (!enterCmoResponse.informationAboutTheError.IsNullOrWhiteSpace())
                {
                    item.FailureInfo = new CommandFailureInfoV1()
                    {
                        Code = MdmCommandErrorCode.GenericError,
                        Message = enterCmoResponse.informationAboutTheError
                    };
                }

                items.Add(item);
            }
            else
            {
                foreach (enterCmoResponseListEnterCmoResponse enterCmoResponseItem in enterCmoResponse.enterCmoResponse)
                {
                    Guid? responseTicketForItem = Guid.TryParse(enterCmoResponseItem.replyId, out tempHesTkt) ? Guid.Parse(enterCmoResponseItem.replyId) : responseTicket;

                    InternalCommandV1 item = new InternalCommandV1()
                    {
                        HesTicket = responseTicketForItem,
                        RequestAnswerDate = DateTime.Now,
                        RequestAnswerContent = new CommandAnswerContentV1()
                        {
                            Source = MdmCommandAnswerSource.EnelTwoBeatEnterCMOResponse,
                            Raw = enterCmoResponseItem.SerializeAsXml(Encoding.UTF8),
                        },
                        Status = MapMdmCommandStatus(enterCmoResponseItem.result)
                    };

                    if (!enterCmoResponseItem.errorCode.IsNullOrWhiteSpace() || !enterCmoResponseItem.errorReason.IsNullOrWhiteSpace())
                    {
                        item.FailureInfo = new CommandFailureInfoV1()
                        {
                            Code = MdmCommandErrorCode.GenericError,
                            Message = new string[] { enterCmoResponseItem.errorCode, enterCmoResponseItem.errorReason }.SafeJoin(TrnSeparators.ValuesSeparator)
                        };
                    }

                    items.Add(item);
                }
            }

            return items;
        }

        private static MdmCommandStatus MapMdmCommandStatus(enterCmoResponseListResponseStatus status)
        {
            switch (status)
            {
                case enterCmoResponseListResponseStatus.OK:
                    return MdmCommandStatus.Pending;
                case enterCmoResponseListResponseStatus.ERROR:
                case enterCmoResponseListResponseStatus.FAILED:
                    return MdmCommandStatus.Failed;
                default:
                    throw new TrnNotSupportedException($"enterCmoResponseListResponseStatus \"{status}\" not supported");
            }
        }

        private static MdmCommandStatus MapMdmCommandStatus(enterCmoResponseListEnterCmoResponseResult status)
        {
            switch (status)
            {
                case enterCmoResponseListEnterCmoResponseResult.OK:
                    return MdmCommandStatus.Pending;
                case enterCmoResponseListEnterCmoResponseResult.FAILED:
                    return MdmCommandStatus.Failed;
                default:
                    throw new TrnNotSupportedException($"enterCmoResponseListEnterCmoResponseResult \"{status}\" not supported");
            }
        }

        public static List<InternalCommandV1> MapEnterRroResponse(enterRroResponseList enterRroResponse)
        {
            if (enterRroResponse == null)
                return null;

            List<InternalCommandV1> items = new List<InternalCommandV1>();
            Guid tempHesTkt;

            Guid? responseTicket = null;
            if (Guid.TryParse(enterRroResponse.requestListIdentifier, out tempHesTkt))
                responseTicket = tempHesTkt;

            if (enterRroResponse.enterRroResponse == null || enterRroResponse.enterRroResponse.Length == 0)
            {
                InternalCommandV1 item = new InternalCommandV1()
                {
                    HesTicket = responseTicket,
                    RequestAnswerDate = DateTime.Now,
                    RequestAnswerContent = new CommandAnswerContentV1()
                    {
                        Source = MdmCommandAnswerSource.EnelTwoBeatEnterRROResponse,
                        Raw = enterRroResponse.SerializeAsXml(Encoding.UTF8),
                    },
                    Status = MapMdmCommandStatus(enterRroResponse.responseStatus)
                };

                if (!enterRroResponse.informationAboutTheError.IsNullOrWhiteSpace())
                {
                    item.FailureInfo = new CommandFailureInfoV1()
                    {
                        Code = MdmCommandErrorCode.GenericError,
                        Message = enterRroResponse.informationAboutTheError
                    };
                }

                items.Add(item);
            }
            else
            {
                foreach (enterRroResponseListEnterRroResponse enterRroResponseItem in enterRroResponse.enterRroResponse)
                {
                    Guid? responseTicketForItem = Guid.TryParse(enterRroResponseItem.replyId, out tempHesTkt) ? Guid.Parse(enterRroResponseItem.replyId) : responseTicket;

                    InternalCommandV1 item = new InternalCommandV1()
                    {
                        HesTicket = responseTicketForItem,
                        RequestAnswerDate = DateTime.Now,
                        RequestAnswerContent = new CommandAnswerContentV1()
                        {
                            Source = MdmCommandAnswerSource.EnelTwoBeatEnterRROResponse,
                            Raw = enterRroResponseItem.SerializeAsXml(Encoding.UTF8),
                        },
                        Status = MapMdmCommandStatus(enterRroResponseItem.result)
                    };

                    if (!enterRroResponseItem.errorCode.IsNullOrWhiteSpace() || !enterRroResponseItem.errorReason.IsNullOrWhiteSpace())
                    {
                        item.FailureInfo = new CommandFailureInfoV1()
                        {
                            Code = MdmCommandErrorCode.GenericError,
                            Message = new string[] { enterRroResponseItem.errorCode, enterRroResponseItem.errorReason }.SafeJoin(TrnSeparators.ValuesSeparator)
                        };
                    }

                    items.Add(item);
                }
            }

            return items;
        }

        private static MdmCommandStatus MapMdmCommandStatus(enterRroResponseListResponseStatus status)
        {
            switch (status)
            {
                case enterRroResponseListResponseStatus.OK:
                    return MdmCommandStatus.Pending;
                case enterRroResponseListResponseStatus.ERROR:
                case enterRroResponseListResponseStatus.FAILED:
                    return MdmCommandStatus.Failed;
                default:
                    throw new TrnNotSupportedException($"enterRroResponseListResponseStatus \"{status}\" not supported");
            }
        }

        private static MdmCommandStatus MapMdmCommandStatus(enterRroResponseListEnterRroResponseResult status)
        {
            switch (status)
            {
                case enterRroResponseListEnterRroResponseResult.OK:
                    return MdmCommandStatus.Pending;
                case enterRroResponseListEnterRroResponseResult.FAILED:
                    return MdmCommandStatus.Failed;
                default:
                    throw new TrnNotSupportedException($"enterRroResponseListEnterRroResponseResult \"{status}\" not supported");
            }
        }

        public static List<InternalCommandV1> MapEnterLvnResponse(enterLvnResponseList enterLvnResponse)
        {
            if (enterLvnResponse == null)
                return null;

            List<InternalCommandV1> items = new List<InternalCommandV1>();
            Guid tempHesTkt;

            Guid? responseTicket = null;
            if (Guid.TryParse(enterLvnResponse.requestListIdentifier, out tempHesTkt))
                responseTicket = tempHesTkt;

            if (enterLvnResponse.enterLvnResponse == null || enterLvnResponse.enterLvnResponse.Length == 0)
            {
                InternalCommandV1 item = new InternalCommandV1()
                {
                    HesTicket = responseTicket,
                    Status = MapMdmCommandStatus(enterLvnResponse.responseStatus),
                    ExecutionDate = DateTime.Now,
                    OutcomeDate = DateTime.Now,
                    OutcomeContent = new CommandOutcomeContentV1()
                    {
                        Source = MdmCommandOutcomeSource.EnelTwoBeatEnterLVNResponse,
                        Raw = enterLvnResponse.SerializeAsXml(Encoding.UTF8),
                    },
                };

                if (!enterLvnResponse.informationAboutTheError.IsNullOrWhiteSpace())
                {
                    item.FailureInfo = new CommandFailureInfoV1()
                    {
                        Code = MdmCommandErrorCode.GenericError,
                        Message = enterLvnResponse.informationAboutTheError
                    };
                }

                items.Add(item);
            }
            else
            {
                foreach (enterLvnResponseListEnterLvnResponse enterLvnResponseItem in enterLvnResponse.enterLvnResponse)
                {
                    Guid? responseTicketForItem = Guid.TryParse(enterLvnResponseItem.replyId, out tempHesTkt) ? Guid.Parse(enterLvnResponseItem.replyId) : responseTicket;

                    InternalCommandV1 item = new InternalCommandV1()
                    {
                        HesTicket = responseTicketForItem,
                        ExecutionDate = DateTime.Now,
                        OutcomeDate = DateTime.Now,
                        OutcomeContent = new CommandOutcomeContentV1()
                        {
                            Source = MdmCommandOutcomeSource.EnelTwoBeatEnterLVNResponse,
                            Raw = enterLvnResponse.SerializeAsXml(Encoding.UTF8),
                        },
                        Status = MapMdmCommandStatus(enterLvnResponseItem.result)
                    };

                    if (!enterLvnResponseItem.errorCode.IsNullOrWhiteSpace() || !enterLvnResponseItem.errorReason.IsNullOrWhiteSpace())
                    {
                        item.FailureInfo = new CommandFailureInfoV1()
                        {
                            Code = MdmCommandErrorCode.GenericError,
                            Message = new string[] { enterLvnResponseItem.errorCode, enterLvnResponseItem.errorReason }.SafeJoin(TrnSeparators.ValuesSeparator)
                        };
                    }

                    items.Add(item);
                }
            }

            return items;
        }

        private static MdmCommandStatus MapMdmCommandStatus(enterLvnResponseListResponseStatus status)
        {

            switch (status)
            {
                case enterLvnResponseListResponseStatus.OK:
                    return MdmCommandStatus.Completed;
                case enterLvnResponseListResponseStatus.ERROR:
                case enterLvnResponseListResponseStatus.FAILED:
                    return MdmCommandStatus.Failed;
                default:
                    throw new NotSupportedException($"MapMdmCommandStatus for EnterLvnResponse with status {status} not mapped yet!");
            }
        }

        private static MdmCommandStatus MapMdmCommandStatus(enterLvnResponseListEnterLvnResponseResult result)
        {

            switch (result)
            {
                case enterLvnResponseListEnterLvnResponseResult.OK:
                    return MdmCommandStatus.Completed;
                case enterLvnResponseListEnterLvnResponseResult.FAILED:
                    return MdmCommandStatus.Failed;
                default:
                    throw new NotSupportedException($"MapMdmCommandStatus for EnterLvnResponse with result {result} not mapped yet!");
            }
        }

        public static List<InternalCommandV1> MapEnterViroResponse(enterViroResponseList enterViroResponse)
        {
            if (enterViroResponse == null)
                return null;

            List<InternalCommandV1> items = new List<InternalCommandV1>();
            Guid tempHesTkt;

            Guid? responseTicket = null;
            if (Guid.TryParse(enterViroResponse.requestListIdentifier, out tempHesTkt))
                responseTicket = tempHesTkt;

            if (enterViroResponse.enterViroResponse == null || enterViroResponse.enterViroResponse.Length == 0)
            {
                InternalCommandV1 item = new InternalCommandV1()
                {
                    HesTicket = responseTicket,
                    RequestAnswerDate = DateTime.Now,
                    RequestAnswerContent = new CommandAnswerContentV1()
                    {
                        Source = MdmCommandAnswerSource.EnelTwoBeatEnterViroResponse,
                        Raw = enterViroResponse.SerializeAsXml(Encoding.UTF8),
                    },
                    Status = MapMdmCommandStatus(enterViroResponse.responseStatus)
                };

                if (!enterViroResponse.informationAboutTheError.IsNullOrWhiteSpace())
                {
                    item.FailureInfo = new CommandFailureInfoV1()
                    {
                        Code = MdmCommandErrorCode.GenericError,
                        Message = enterViroResponse.informationAboutTheError
                    };
                }

                items.Add(item);
            }
            else
            {
                foreach (enterViroResponseListEnterViroResponse enterViroResponseItem in enterViroResponse.enterViroResponse)
                {
                    Guid? responseTicketForItem = Guid.TryParse(enterViroResponseItem.replyId, out tempHesTkt) ? Guid.Parse(enterViroResponseItem.replyId) : responseTicket;

                    InternalCommandV1 item = new InternalCommandV1()
                    {
                        HesTicket = responseTicketForItem,
                        RequestAnswerDate = DateTime.Now,
                        RequestAnswerContent = new CommandAnswerContentV1()
                        {
                            Source = MdmCommandAnswerSource.EnelTwoBeatEnterViroResponse,
                            Raw = enterViroResponseItem.SerializeAsXml(Encoding.UTF8),
                        },
                        Status = MapMdmCommandStatus(enterViroResponseItem.result)
                    };

                    if (!enterViroResponseItem.errorCode.IsNullOrWhiteSpace() || !enterViroResponseItem.errorReason.IsNullOrWhiteSpace())
                    {
                        item.FailureInfo = new CommandFailureInfoV1()
                        {
                            Code = MdmCommandErrorCode.GenericError,
                            Message = new string[] { enterViroResponseItem.errorCode, enterViroResponseItem.errorReason }.SafeJoin(TrnSeparators.ValuesSeparator)
                        };
                    }

                    items.Add(item);
                }
            }

            return items;
        }

        private static MdmCommandStatus MapMdmCommandStatus(enterViroResponseListResponseStatus status)
        {
            switch (status)
            {
                case enterViroResponseListResponseStatus.OK:
                    return MdmCommandStatus.Completed;
                case enterViroResponseListResponseStatus.ERROR:
                case enterViroResponseListResponseStatus.FAILED:
                    return MdmCommandStatus.Failed;
                default:
                    throw new TrnNotSupportedException($"enterViroResponseListResponseStatus \"{status}\" not supported");
            }
        }

        private static MdmCommandStatus MapMdmCommandStatus(enterViroResponseListEnterViroResponseResult result)
        {
            switch (result)
            {
                case enterViroResponseListEnterViroResponseResult.OK:
                    return MdmCommandStatus.Completed;
                case enterViroResponseListEnterViroResponseResult.FAILED:
                    return MdmCommandStatus.Failed;
                default:
                    throw new TrnNotSupportedException($"enterViroResponseListEnterViroResponseResult \"{result}\" not supported");
            }
        }

        public static List<InternalCommandV1> MapEnterVvroResponse(enterVvroResponseList enterVvroResponse)
        {
            if (enterVvroResponse == null)
                return null;

            List<InternalCommandV1> items = new List<InternalCommandV1>();
            Guid tempHesTkt;

            Guid? responseTicket = null;
            if (Guid.TryParse(enterVvroResponse.requestListIdentifier, out tempHesTkt))
                responseTicket = tempHesTkt;

            if (enterVvroResponse.enterVvroResponse == null || enterVvroResponse.enterVvroResponse.Length == 0)
            {
                InternalCommandV1 item = new InternalCommandV1()
                {
                    HesTicket = responseTicket,
                    RequestAnswerDate = DateTime.Now,
                    RequestAnswerContent = new CommandAnswerContentV1()
                    {
                        Source = MdmCommandAnswerSource.EnelTwoBeatEnterVvroResponse,
                        Raw = enterVvroResponse.SerializeAsXml(Encoding.UTF8),
                    },
                    Status = MapMdmCommandStatus(enterVvroResponse.responseStatus)
                };

                if (!enterVvroResponse.informationAboutTheError.IsNullOrWhiteSpace())
                {
                    item.FailureInfo = new CommandFailureInfoV1()
                    {
                        Code = MdmCommandErrorCode.GenericError,
                        Message = enterVvroResponse.informationAboutTheError
                    };
                }

                items.Add(item);
            }
            else
            {
                foreach (enterVvroResponseListEnterVvroResponse enterVvroResponseItem in enterVvroResponse.enterVvroResponse)
                {
                    Guid? responseTicketForItem = Guid.TryParse(enterVvroResponseItem.replyId, out tempHesTkt) ? Guid.Parse(enterVvroResponseItem.replyId) : responseTicket;

                    InternalCommandV1 item = new InternalCommandV1()
                    {
                        HesTicket = responseTicketForItem,
                        RequestAnswerDate = DateTime.Now,
                        RequestAnswerContent = new CommandAnswerContentV1()
                        {
                            Source = MdmCommandAnswerSource.EnelTwoBeatEnterVvroResponse,
                            Raw = enterVvroResponseItem.SerializeAsXml(Encoding.UTF8),
                        },
                        Status = MapMdmCommandStatus(enterVvroResponseItem.result)
                    };

                    if (!enterVvroResponseItem.errorCode.IsNullOrWhiteSpace() || !enterVvroResponseItem.errorReason.IsNullOrWhiteSpace())
                    {
                        item.FailureInfo = new CommandFailureInfoV1()
                        {
                            Code = MdmCommandErrorCode.GenericError,
                            Message = new string[] { enterVvroResponseItem.errorCode, enterVvroResponseItem.errorReason }.SafeJoin(TrnSeparators.ValuesSeparator)
                        };
                    }

                    items.Add(item);
                }
            }

            return items;
        }

        public static List<InternalCommandV1> MapEnterVvroResponse1_1(enterVvroResponseList1_1 enterVvroResponse)
        {
            if (enterVvroResponse == null)
                return null;

            List<InternalCommandV1> items = new List<InternalCommandV1>();
            Guid tempHesTkt;

            Guid? responseTicket = null;
            if (Guid.TryParse(enterVvroResponse.requestListIdentifier, out tempHesTkt))
                responseTicket = tempHesTkt;

            if (enterVvroResponse.enterVvroResponse == null || enterVvroResponse.enterVvroResponse.Length == 0)
            {
                InternalCommandV1 item = new InternalCommandV1()
                {
                    HesTicket = responseTicket,
                    RequestAnswerDate = DateTime.Now,
                    RequestAnswerContent = new CommandAnswerContentV1()
                    {
                        Source = MdmCommandAnswerSource.EnelTwoBeatEnterVvroResponse,
                        Raw = enterVvroResponse.SerializeAsXml(Encoding.UTF8),
                    },
                    Status = MapMdmCommandStatus(enterVvroResponse.responseStatus)
                };

                if (!enterVvroResponse.informationAboutTheError.IsNullOrWhiteSpace())
                {
                    item.FailureInfo = new CommandFailureInfoV1()
                    {
                        Code = MdmCommandErrorCode.GenericError,
                        Message = enterVvroResponse.informationAboutTheError
                    };
                }

                items.Add(item);
            }
            else
            {
                foreach (enterVvroResponseListEnterVvroResponse1_1 enterVvroResponseItem in enterVvroResponse.enterVvroResponse)
                {
                    Guid? responseTicketForItem = Guid.TryParse(enterVvroResponseItem.replyId, out tempHesTkt) ? Guid.Parse(enterVvroResponseItem.replyId) : responseTicket;

                    InternalCommandV1 item = new InternalCommandV1()
                    {
                        HesTicket = responseTicketForItem,
                        RequestAnswerDate = DateTime.Now,
                        RequestAnswerContent = new CommandAnswerContentV1()
                        {
                            Source = MdmCommandAnswerSource.EnelTwoBeatEnterVvroResponse,
                            Raw = enterVvroResponseItem.SerializeAsXml(Encoding.UTF8),
                        },
                        Status = MapMdmCommandStatus(enterVvroResponseItem.result)
                    };

                    if (!enterVvroResponseItem.errorCode.IsNullOrWhiteSpace() || !enterVvroResponseItem.errorReason.IsNullOrWhiteSpace())
                    {
                        item.FailureInfo = new CommandFailureInfoV1()
                        {
                            Code = MdmCommandErrorCode.GenericError,
                            Message = new string[] { enterVvroResponseItem.errorCode, enterVvroResponseItem.errorReason }.SafeJoin(TrnSeparators.ValuesSeparator)
                        };
                    }

                    items.Add(item);
                }
            }

            return items;
        }

        public static List<InternalCommandV1> MapEnterVvroResponse1_2(enterVvroResponseList1_2 enterVvroResponse)
        {
            if (enterVvroResponse == null)
                return null;

            List<InternalCommandV1> items = new List<InternalCommandV1>();
            Guid tempHesTkt;

            Guid? responseTicket = null;
            if (Guid.TryParse(enterVvroResponse.requestListIdentifier, out tempHesTkt))
                responseTicket = tempHesTkt;

            if (enterVvroResponse.enterVvroResponse == null || enterVvroResponse.enterVvroResponse.Length == 0)
            {
                InternalCommandV1 item = new InternalCommandV1()
                {
                    HesTicket = responseTicket,
                    RequestAnswerDate = DateTime.Now,
                    RequestAnswerContent = new CommandAnswerContentV1()
                    {
                        Source = MdmCommandAnswerSource.EnelTwoBeatEnterVvroResponse,
                        Raw = enterVvroResponse.SerializeAsXml(Encoding.UTF8),
                    },
                    Status = MapMdmCommandStatus(enterVvroResponse.responseStatus)
                };

                if (!enterVvroResponse.informationAboutTheError.IsNullOrWhiteSpace())
                {
                    item.FailureInfo = new CommandFailureInfoV1()
                    {
                        Code = MdmCommandErrorCode.GenericError,
                        Message = enterVvroResponse.informationAboutTheError
                    };
                }

                items.Add(item);
            }
            else
            {
                foreach (enterVvroResponseListEnterVvroResponse1_2 enterVvroResponseItem in enterVvroResponse.enterVvroResponse)
                {
                    Guid? responseTicketForItem = Guid.TryParse(enterVvroResponseItem.replyId, out tempHesTkt) ? Guid.Parse(enterVvroResponseItem.replyId) : responseTicket;

                    InternalCommandV1 item = new InternalCommandV1()
                    {
                        HesTicket = responseTicketForItem,
                        RequestAnswerDate = DateTime.Now,
                        RequestAnswerContent = new CommandAnswerContentV1()
                        {
                            Source = MdmCommandAnswerSource.EnelTwoBeatEnterVvroResponse,
                            Raw = enterVvroResponseItem.SerializeAsXml(Encoding.UTF8),
                        },
                        Status = MapMdmCommandStatus(enterVvroResponseItem.result)
                    };

                    if (!enterVvroResponseItem.errorCode.IsNullOrWhiteSpace() || !enterVvroResponseItem.errorReason.IsNullOrWhiteSpace())
                    {
                        item.FailureInfo = new CommandFailureInfoV1()
                        {
                            Code = MdmCommandErrorCode.GenericError,
                            Message = new string[] { enterVvroResponseItem.errorCode, enterVvroResponseItem.errorReason }.SafeJoin(TrnSeparators.ValuesSeparator)
                        };
                    }

                    items.Add(item);
                }
            }

            return items;
        }

        private static MdmCommandStatus MapMdmCommandStatus(enterVvroResponseListEnterVvroResponseResult result)
        {
            switch (result)
            {
                case enterVvroResponseListEnterVvroResponseResult.OK:
                    return MdmCommandStatus.Completed;
                case enterVvroResponseListEnterVvroResponseResult.ERROR:
                case enterVvroResponseListEnterVvroResponseResult.FAILED:
                    return MdmCommandStatus.Failed;
                default:
                    throw new TrnNotSupportedException($"enterVvroResponseListEnterVvroResponseResult \"{result}\" not supported");
            }
        }

        private static MdmCommandStatus MapMdmCommandStatus(enterVvroResponseListEnterVvroResponseResult1_1 result)
        {
            switch (result)
            {
                case enterVvroResponseListEnterVvroResponseResult1_1.OK:
                    return MdmCommandStatus.Completed;
                case enterVvroResponseListEnterVvroResponseResult1_1.ERROR:
                case enterVvroResponseListEnterVvroResponseResult1_1.FAILED:
                    return MdmCommandStatus.Failed;
                default:
                    throw new TrnNotSupportedException($"enterVvroResponseListEnterVvroResponseResult1_1 \"{result}\" not supported");
            }
        }

        private static MdmCommandStatus MapMdmCommandStatus(enterVvroResponseListEnterVvroResponseResult1_2 result)
        {
            switch (result)
            {
                case enterVvroResponseListEnterVvroResponseResult1_2.OK:
                    return MdmCommandStatus.Completed;
                case enterVvroResponseListEnterVvroResponseResult1_2.ERROR:
                case enterVvroResponseListEnterVvroResponseResult1_2.FAILED:
                    return MdmCommandStatus.Failed;
                default:
                    throw new TrnNotSupportedException($"enterVvroResponseListEnterVvroResponseResult1_2 \"{result}\" not supported");
            }
        }

        private static MdmCommandStatus MapMdmCommandStatus(enterVvroResponseListResponseStatus status)
        {
            switch (status)
            {
                case enterVvroResponseListResponseStatus.OK:
                    return MdmCommandStatus.Completed;
                case enterVvroResponseListResponseStatus.ERROR:
                case enterVvroResponseListResponseStatus.FAILED:
                    return MdmCommandStatus.Failed;
                default:
                    throw new TrnNotSupportedException($"enterVvroResponseListResponseStatus \"{status}\" not supported");
            }
        }

        private static MdmCommandStatus MapMdmCommandStatus(enterVvroResponseListResponseStatus1_1 status)
        {
            switch (status)
            {
                case enterVvroResponseListResponseStatus1_1.OK:
                    return MdmCommandStatus.Completed;
                case enterVvroResponseListResponseStatus1_1.ERROR:
                case enterVvroResponseListResponseStatus1_1.FAILED:
                    return MdmCommandStatus.Failed;
                default:
                    throw new TrnNotSupportedException($"enterVvroResponseListResponseStatus1_1 \"{status}\" not supported");
            }
        }

        private static MdmCommandStatus MapMdmCommandStatus(enterVvroResponseListResponseStatus1_2 status)
        {
            switch (status)
            {
                case enterVvroResponseListResponseStatus1_2.OK:
                    return MdmCommandStatus.Completed;
                case enterVvroResponseListResponseStatus1_2.ERROR:
                case enterVvroResponseListResponseStatus1_2.FAILED:
                    return MdmCommandStatus.Failed;
                default:
                    throw new TrnNotSupportedException($"enterVvroResponseListResponseStatus1_2 \"{status}\" not supported");
            }
        }

        public static string MapJmsRequestQueueName(string commandCode, MdmInternalWorkOrderCode workOrderCode)
        {
            if (workOrderCode == MdmInternalWorkOrderCode.DeviceDataReading &&
                (commandCode == MdmCommandCode.DataReadingTotalizers || commandCode == MdmCommandCode.TotalizersReading))
                return JMSEnelTwoBeatContants.EnterCmoRequestQueueName;

            switch (commandCode)
            {
                case MdmCommandCode.DeviceReprogramming:
                case MdmCommandCode.AccountTransfer:
                case MdmCommandCode.ContractDataVariations:
                case MdmCommandCode.SupplyActivation:
                case MdmCommandCode.SupplyActivationPostArrearage:
                case MdmCommandCode.SupplyDisconnection:
                case MdmCommandCode.SupplyDisconnectionForArrearage:
                case MdmCommandCode.SupplyReductionForArrearage:
                case MdmCommandCode.DeviceDisplayLanguageReprogramming:
                case MdmCommandCode.DeviceDisplayReprogramming:
                case MdmCommandCode.TariffReprogramming:
                case MdmCommandCode.Cancellation:
                    return JMSEnelTwoBeatContants.EnterCmoRequestQueueName;

                case MdmCommandCode.AddDeviceToHes:
                case MdmCommandCode.AddDeviceinHes:
                case MdmCommandCode.UpdateDeviceToHes:
                case MdmCommandCode.UpdateDeviceinHes:
                case MdmCommandCode.RemoveDeviceFromHes:
                    return JMSEnelTwoBeatContants.EnterMeterRequestQueueName;

                case MdmCommandCode.DataReadingTotalizers:
                case MdmCommandCode.TotalizersReading:
                    return JMSEnelTwoBeatContants.EnterRegisterReadingOrderRequestQueueName;

                case MdmCommandCode.LoadProfileReprogramming:
                case MdmCommandCode.MeasurementReprogramming:
                    return JMSEnelTwoBeatContants.EnterLpRequestQueueName;

                case MdmCommandCode.AddSubstationToHes:
                case MdmCommandCode.UpdateSubstationToHes:
                case MdmCommandCode.RemoveSubstationFromHes:
                case MdmCommandCode.AddTransformerToHes:
                case MdmCommandCode.RemoveTransformerFromHes:
                case MdmCommandCode.AddSupplyPointToTransformerLinkToHes:
                case MdmCommandCode.RemoveSupplyPointToTransformerLinkFromHes:
                    return JMSEnelTwoBeatContants.EnterLvnRequestQueueName;

                case MdmCommandCode.InterruptionsReading:
                    return JMSEnelTwoBeatContants.EnterViroRequestQueueName;

                case MdmCommandCode.VoltageVariationsReading:
                    return JMSEnelTwoBeatContants.EnterVvroRequestQueueName;

                case MdmCommandCode.EndDeviceConfiguration:
                    return JMSEnelTwoBeatContants.EndDeviceConfigurationWSQueueName;

                default:
                    throw new TrnNotSupportedException($"EnelTwoBeatV1MappingHelper::{nameof(MapJmsRequestQueueName)}: MdmCommandCode {commandCode} not mapped to a JMS queue/WS yet!");
            }
        }

        public static EnelTwoBeatQueueKind GetXmlMessageVersionForCompanyOrDefault(string queueName, string serverFeaturesRaw)
        {
            var queueInfo = JMSEnelTwoBeatContants.QueueInfos.Where(x => x.QueueName.ToLower().Contains(queueName.ToLower())).FirstOrDefault();
            var messageVersion = queueInfo.DefaultMessageVersion;

            if (serverFeaturesRaw.IsNullOrWhiteSpace())
                return messageVersion;

            var queueSettingsForCompany = serverFeaturesRaw.Split(new string[] { TrnSeparators.ValuesSeparator }, StringSplitOptions.None);

            foreach (var queueSetting in queueSettingsForCompany)
            {
                var queueSettingNameAndVersion = queueSetting.Split(new string[] { TrnSeparators.PropertiesSeparator }, StringSplitOptions.None);
                if (queueSettingNameAndVersion == null || queueSettingNameAndVersion.Length != 2)
                    continue;

                var queueSettingName = queueSettingNameAndVersion[0];
                var queueSettingVersion = queueSettingNameAndVersion[1];

                if (!queueSettingName.IsNullOrWhiteSpace() && !queueSettingVersion.IsNullOrWhiteSpace()
                    && queueInfo.QueueName.ToLower().Contains(queueSettingName.ToLower()) &&
                    DBEnum<EnelTwoBeatQueueKind>.TryParseDBValue(queueSettingVersion, out messageVersion))
                {
                    return messageVersion;
                }
            }

            return messageVersion;
        }

        public static MdmCommandRequestTarget MapCommandRequestTarget(string queueName)
        {
            switch (queueName)
            {
                case JMSEnelTwoBeatContants.EnterMeterRequestQueueName:
                    return MdmCommandRequestTarget.EnelTwoBeatEnterMeterRequest;
                case JMSEnelTwoBeatContants.EnterLpRequestQueueName:
                    return MdmCommandRequestTarget.EnelTwoBeatEnterLPRequest;
                case JMSEnelTwoBeatContants.EnterRegisterReadingOrderRequestQueueName:
                    return MdmCommandRequestTarget.EnelTwoBeatEnterRRORequest;
                case JMSEnelTwoBeatContants.EnterCmoRequestQueueName:
                    return MdmCommandRequestTarget.EnelTwoBeatEnterCMORequest;
                case JMSEnelTwoBeatContants.EnterLvnRequestQueueName:
                    return MdmCommandRequestTarget.EnelTwoBeatEnterLVNRequest;
                case JMSEnelTwoBeatContants.EnterViroRequestQueueName:
                    return MdmCommandRequestTarget.EnelTwoBeatEnterViroRequest;
                case JMSEnelTwoBeatContants.EnterVvroRequestQueueName:
                    return MdmCommandRequestTarget.EnelTwoBeatEnterVvroRequest;
                case JMSEnelTwoBeatContants.EndDeviceConfigurationWSQueueName:
                    return MdmCommandRequestTarget.EnelTwoBeatWriteMeterRegistersRequest;
                default:
                    return MdmCommandRequestTarget.Unknown;
            }
        }

        public static List<InternalCommandV1> MapWriteMeterRegistersResponse(WriteMeterRegistersResponseData writeMeterRegistersResponseData, string rawWriteMeterRegistersResponse)
        {
            if (writeMeterRegistersResponseData == null)
                return null;

            List<InternalCommandV1> items = new List<InternalCommandV1>();
            Guid tempHesTkt;

            Guid? responseTicket = null;
            if (Guid.TryParse(writeMeterRegistersResponseData?.Header?.CorrelationID, out tempHesTkt))
                responseTicket = tempHesTkt;

            InternalCommandV1 item = new InternalCommandV1()
            {
                HesTicket = responseTicket,
                ExecutionDate = DateTime.Now,
                OutcomeDate = DateTime.Now,
                OutcomeContent = new CommandOutcomeContentV1()
                {
                    Source = MdmCommandOutcomeSource.EnelTwoBeatWriteMeterRegistersResponse,
                    Raw = rawWriteMeterRegistersResponse,
                },

                Status = MapMdmCommandStatus(writeMeterRegistersResponseData?.Reply?.Result)
            };

            var errorCode = writeMeterRegistersResponseData?.Reply?.Error?.code;
            var errorReason = writeMeterRegistersResponseData?.Reply?.Error?.reason;
            if (!errorCode.IsNullOrWhiteSpace() || !errorReason.IsNullOrWhiteSpace())
            {
                item.FailureInfo = new CommandFailureInfoV1()
                {
                    Code = MdmCommandErrorCode.GenericError,
                    Message = new string[] { errorCode, errorReason }.SafeJoin(TrnSeparators.ValuesSeparator)
                };
            }

            items.Add(item);

            return items;
        }

        private static MdmCommandStatus MapMdmCommandStatus(ReplyTypeResult? status)
        {
            if (status == null)
                return MdmCommandStatus.Failed;

            switch (status)
            {
                case ReplyTypeResult.OK:
                    return MdmCommandStatus.Completed;
                case ReplyTypeResult.FAILED:
                    return MdmCommandStatus.Failed;
                default:
                    throw new NotSupportedException($"MapMdmCommandStatus for WriteMeterRegistersResponse with status {status} not mapped yet!");
            }
        }
    }
}

