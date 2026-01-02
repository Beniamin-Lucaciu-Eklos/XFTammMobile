using Microsoft.AspNet.SignalR.Messaging;
using Microsoft.Owin.Security;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    [ExcludeFromCodeCoverage]
    public class InternalCommandV1 : ITrnInternalDto, IEquatable<InternalCommandV1>
    {
        public MdmCommandSource Source { get; set; }

        public string SourceId { get; set; }

        public WorkOrderMainInfoV1 WorkOrder { get; set; }

        public bool IsMassiveWorkOrder { get; set; }

        public string CompanyId { get; set; }

        public string Id { get; set; }

        public string CleanId { get; set; }

        public string Code { get; set; }

        public string Description { get; set; }

        public string SupplyPointCode { get; set; }

        [Obsolete("Use TargetId property")]
        public string DeviceId { get; set; }

        [Obsolete("Use TargetExternalId property")]
        public string DeviceSerialNumber { get; set; }

        public string TargetId { get; set; }

        public string TargetExternalId { get; set; }

        public MdmCommandTargetKind TargetKind => CommandExtensions.GetCommandCodeSettings(Code)?.TargetKind ?? MdmCommandTargetKind.Meter;

        public MdmCommandStatus Status { get; set; }

        public CommandFailureInfoV1 FailureInfo { get; set; }

        public DateTime? RequestSentDate { get; set; }

        public CommandRequestContentV1 RequestContent { get; set; }

        public DateTime? RequestAnswerDate { get; set; }

        public CommandAnswerContentV1 RequestAnswerContent { get; set; }

        public Guid? HesTicket { get; set; }

        public Guid? HesTicketForGroup { get; set; }

        public CommandOutcomeContentV1 OutcomeContent { get; set; }

        public DateTime? OutcomeDate { get; set; }

        public DateTime? ExecutionDate { get; set; }

        public string ProcessingMarker { get; set; }

        public DateTime? CreationDate { get; set; }

        public string Content { get; set; }

        public bool IsPrimary { get; set; }

        public bool IsRemote { get; set; }

        public MdmWorkOrderFlow? WorkOrderFlow { get; set; }

        public string AdditionalDeviceSerialNumber { get; set; }

        public string AdditionalDeviceId { get; set; }    
        
        public bool IsCancellationCommandByHesResponse { private get; set; }

        public bool IsCancellationCommand => IsCancellationCommandByHesResponse || Code == MdmCommandCode.Cancellation;

        public string LinkedCommandId { get; set; }

        public string LinkedCommandCode { get; set; }

        public static InternalCommandV1 Create(string workOrderId, string code, bool isRemote, string content, string deviceId, bool isPrimary = true, bool isMassiveWorkOrder = false)
        {
            var command = new InternalCommandV1()
            {
                Source = MdmCommandSource.WorkOrder,
                Status = MdmCommandStatus.New,
                HesTicket = Guid.NewGuid(),
                Code = code,
                DeviceId = deviceId,
                WorkOrder = new WorkOrderMainInfoV1()
                {
                    Id = workOrderId
                },
                Content = content,
                CreationDate = DateTime.Now,
                IsPrimary = isPrimary,
                TargetId = deviceId,
                IsMassiveWorkOrder= isMassiveWorkOrder,
                IsRemote = isRemote,
            };

            return command;
        }

        public static InternalCommandV1 Create(MdmCommandSource source, string sourceId, string code, string content, string targetId, bool isPrimary = true, bool isRemote = true)
        {
            WorkOrderMainInfoV1 wo = null;

            if (source == MdmCommandSource.WorkOrder || source == MdmCommandSource.WorkForceOrder)
            {
                wo = new WorkOrderMainInfoV1()
                {
                    Id = sourceId
                };
            }

            var command = new InternalCommandV1()
            {
                Source = source,
                SourceId = sourceId,
                Status = MdmCommandStatus.New,
                HesTicket = Guid.NewGuid(),
                Code = code,
                Content = content,
                CreationDate = DateTime.Now,
                IsPrimary = isPrimary,
                TargetId = targetId,
                WorkOrder = wo,
                IsRemote = isRemote,
            };

            return command;
        }

        public bool Equals(InternalCommandV1 other)
        {
            return Code == other?.Code;
        }

        public override bool Equals(object other)
        {
            if (other == null)
                return false;

            InternalCommandV1 stronglyTyped = other as InternalCommandV1;
            if (stronglyTyped == null)
                return false;
            else
                return Equals(stronglyTyped);
        }

        public override int GetHashCode()
        {
            return Code?.GetHashCode() ?? 0;
        }

        public static bool operator ==(InternalCommandV1 left, InternalCommandV1 right)
        {
            return EqualityComparer<InternalCommandV1>.Default.Equals(left, right);
        }

        public static bool operator !=(InternalCommandV1 left, InternalCommandV1 right)
        {
            return !(left == right);
        }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(CleanId), CleanId).Add(nameof(Code), Code);
        }
    }

    [ExcludeFromCodeCoverage]
    public static class InternalCommandExtensions
    {
        public static CommandInfoV1 ToCommandInfoV1(this InternalCommandV1 icmd, InternalCommandExtraInfoV1 extraInfo, bool commandContentAllowed, ITrnContext context)
        {
            var cmdInfo = new CommandInfoV1();

            FillCommandBaseInfo(cmdInfo, icmd, extraInfo, commandContentAllowed, context);

            cmdInfo.Id = icmd.Id;
            cmdInfo.Code = icmd.Code;
            cmdInfo.Description = icmd.Description;
            cmdInfo.SupplyPointCode = icmd.SupplyPointCode;
            cmdInfo.DeviceSerialNumber = icmd.DeviceSerialNumber;
            cmdInfo.Target = new CommandTargetV1
            {
                ExternalId = icmd.TargetExternalId,
                Id = icmd.Id,
                Kind = icmd.TargetKind.Wrap(context),
            };
            cmdInfo.AdditionalDeviceSerialNumber = icmd.AdditionalDeviceSerialNumber;
            cmdInfo.AdditionalDeviceId = icmd.AdditionalDeviceId;

            return cmdInfo;
        }

        public static CommandBaseInfoV1 ToCommandBaseInfoV1(this InternalCommandV1 internalCommand, InternalCommandExtraInfoV1 extraInfo, bool commandContentAllowed, ITrnContext context)
        {
            var bcmdInfo = new CommandBaseInfoV1();

            FillCommandBaseInfo(bcmdInfo, internalCommand, extraInfo, commandContentAllowed, context);

            return bcmdInfo;
        }

        private static void FillCommandBaseInfo(CommandBaseInfoV1 cmdInfo, InternalCommandV1 internalCommand, InternalCommandExtraInfoV1 extraInfo, bool commandContentAllowed, ITrnContext context)
        {
            cmdInfo.Status = internalCommand.Status.Wrap(context);
            cmdInfo.FailureInfo = internalCommand.Status == MdmCommandStatus.Failed ? internalCommand.FailureInfo : null;
            cmdInfo.RequestDate = extraInfo?.RequestDate ?? internalCommand.RequestSentDate ?? internalCommand.RequestAnswerDate;
            cmdInfo.ExecutionDate = extraInfo?.ExecutionDate ?? internalCommand.ExecutionDate;
            cmdInfo.CreationDate = internalCommand.CreationDate;
            cmdInfo.OutcomeDate = internalCommand.OutcomeDate;

            if (commandContentAllowed)
            {
                cmdInfo.RequestRawContent = (extraInfo?.RequestRawContent).IfNullOrWhiteSpace(() => internalCommand.RequestContent?.Raw);
                cmdInfo.ResponseRawContent = internalCommand.RequestAnswerContent?.Raw;
                cmdInfo.OutcomeRawContent = (extraInfo?.OutcomeRawContent).IfNullOrWhiteSpace(() => internalCommand.OutcomeContent?.Raw);
            }
        }
    }
}