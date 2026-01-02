using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrderLogs;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public class InternalWorkOrderV1 : ITrnInternalDto
    {
        public InternalWorkOrderV1()
        {
            PriorityLevel = MdmWorkOrderPriorityLevel.Highest;
        }

        public string Id { get; set; }

        public string CleanId { get; set; }

        public string RequestId { get; set; }

        public DateTime? CreationDate { get; set; }

        public DateTime? RequestedStartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public MdmWorkOrderStatus Status { get; set; }

        public WorkOrderFailureInfoV1 FailureInfo { get; set; }

        public string MassiveWorkOrderId { get; set; }

        public string LinkedId { get; set; }

        public string ExternalId { get; set; }

        public string ExternalActivityCode { get; set; }

        public MdmWorkOrderExecutionMode ExecutionMode { get; set; }

        public string Code { get; set; }

        public string SupplyPointCode { get; set; }

        public string SupplyPointId { get; set; }

        public string DeviceSerialNumber { get; set; }

        public string DeviceId { get; set; }

        public MdmServiceKind Service { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? DueDate { get; set; }

        public string OperatorDescription { get; set; }

        public string ExternalCompanyCode { get; set; }

        public string ErpCode { get; set; }

        public CompanyMainInfoV1 Company { get; set; }

        public MdmWorkOrderMacroPhaseStatus RequestStatus { get; set; }

        public MdmWorkOrderMacroPhaseStatus ExecutionStatus { get; set; }

        public MdmWorkOrderMacroPhaseStatus CommunicationStatus { get; set; }

        public WorkOrderExternalContentV1 ExternalContent { get; set; }

        public string Difference { get; set; }

        public int PriorityLevel { get; set; }

        public DateTime? LastEditingDate { get; set; }

        public InternalWorkOrderLogV1 LastLog { get; set; }

        public string ProcessingMarker { get; set; }

        public DateTime? PrimaryCommandExecutionDate { get; set; }

        public MdmWorkOrderFlow Flow { get; set; }

        public string TemporaryMasterfilesIdValidationErrorCode { get; set; }

        public static implicit operator InternalWorkOrderBaseInfoV1(InternalWorkOrderV1 iwo)
        {
            if (iwo == null)
                return null;

            return new InternalWorkOrderBaseInfoV1
            {
                CleanId = iwo.CleanId,
                Code = iwo.Code,
                Company = iwo.Company,
                DeviceSerialNumber = iwo.DeviceSerialNumber,
                ExecutionMode = iwo.ExecutionMode,
                Id = iwo.Id,
                RequestContent = iwo.ExternalContent?.Request?.Content,
                Service = iwo.Service,
                SupplyPointCode = iwo.SupplyPointCode,
                Flow = iwo.Flow,
            };
        }

        public string GetOperatorDescriptionOrDefault()
        {
            return !OperatorDescription.IsNullOrWhiteSpace() ? OperatorDescription : (!ErpCode.IsNullOrWhiteSpace() ? ErpCode : "ND");
        }

        public bool IsRemoteDataReading
        {
            get
            {
                return Code == MdmWorkOrderCode.DataReading && ExecutionMode == MdmWorkOrderExecutionMode.Remote;
            }
        }

        public bool IsTammDataReadingWorkOrderWithRetiFlow
        {
            get
            {
                return Code == MdmWorkOrderCode.DataReading && Flow == MdmWorkOrderFlow.Reti && ErpCode == MdmErpCode.Tamm;
            }
        }

        public bool IsWorkForceDataReadingWithExternalHesFlow
        {
            get
            {
                return Code == MdmWorkOrderCode.DataReading && ExecutionMode == MdmWorkOrderExecutionMode.WorkForce && Flow == MdmWorkOrderFlow.ExternalHes;
            }
        }

        public bool IsMassiveWorkOrder
        {
            get
            {
                return !MassiveWorkOrderId.IsNullOrEmpty();
            }
        }

        public bool IsFinalStatus
        {
            get
            {
                return Status == MdmWorkOrderStatus.Completed || Status == MdmWorkOrderStatus.Failed || Status == MdmWorkOrderStatus.Canceled;
            }
        }

        public override string ToString()
        {
            return new TrnStringBuilder()
                .Add(nameof(Id), Id)
                .Add(nameof(RequestId), RequestId)
                .Add(nameof(ExternalId), ExternalId)
                .Add(nameof(Code), Code)
                .Add(nameof(ExternalActivityCode), ExternalActivityCode)
                .AddIf(() => nameof(StartDate), StartDate)
                .AddIf(() => nameof(DueDate), DueDate)
                .Add(nameof(SupplyPointCode), SupplyPointCode)
                .Add(nameof(DeviceSerialNumber), DeviceSerialNumber)
                .Add(nameof(ErpCode), ErpCode)
                .Add(nameof(OperatorDescription), OperatorDescription)
                .Add(nameof(MassiveWorkOrderId), MassiveWorkOrderId);
            ;
        }
    }

    public static class InternalWorkOrderExtensions
    {
        public static InternalWorkOrderStatusInfoV1 ToInternalWorkOrderStatusInfoV1(this InternalWorkOrderV1 iwo, string operatorDescription)
        {
            return new InternalWorkOrderStatusInfoV1()
            {
                Id = iwo.Id,
                CommunicationStatus = iwo.CommunicationStatus,
                EndDate = iwo.EndDate,
                ExecutionStatus = iwo.ExecutionStatus,
                FailureInfo = iwo.FailureInfo,
                LastEditingDate = iwo.LastEditingDate,
                LastEditingOperator = operatorDescription ?? iwo.OperatorDescription,
                RequestStatus = iwo.RequestStatus,
                Status = iwo.Status,
            };
        }

        public static IEnumerable<WorkOrderV1> ToWorkOderV1(this IEnumerable<InternalWorkOrderV1> iwo, ITrnContext context)
        {
            List<WorkOrderV1> items = new List<WorkOrderV1>();

            if (iwo != null)
                iwo.Each(x =>
                {
                    items.Add(x.ToWorkOrderV1(context));
                });

            return items;
        }

        public static WorkOrderMainInfoV1 ToWorkOrderMainInfoV1(this InternalWorkOrderV1 iwo)
        {
            var wo = new WorkOrderMainInfoV1();

            FillWorkOrderMainInfoV1(wo, iwo);

            return wo;
        }

        public static WorkOrderReducedV1 ToWorkOrderReducedV1(this InternalWorkOrderV1 iwo, ITrnContext context)
        {
            var woMainInfo = iwo.ToWorkOrderMainInfoV1();

            var wo = new WorkOrderReducedV1()
            {
                Id = woMainInfo.Id,
                RequestId = woMainInfo.RequestId,
                ExternalId = woMainInfo.ExternalId,
                WorkForceData = iwo.GetNormalizedWorkForceData(context),
                WorkForceDataHasKeys = iwo.GetNormalizedWorkForceDataHasKeys(),
            };
            return wo;
        }

        public static WorkOrderContentV1 GetNormalizedWorkOrderContentV1(this InternalWorkOrderV1 iwo)
        {
            var content = iwo.ExternalContent?.Request?.Content;
            var normalizedContent = content.Normalize();

            return normalizedContent;
        }

        public static WorkOrderContentV1 GetNormalizedWorkForceOrderContentV1(this InternalWorkOrderV1 iwo, bool workForceOrderContentAllowed, ITrnContext context)
        {
            var workForceOrderContent = new WorkOrderContentV1()
            {
                Raw = workForceOrderContentAllowed && iwo.ExecutionMode == MdmWorkOrderExecutionMode.WorkForce ? iwo.ExternalContent?.WorkForceOrder?.TrySerializeAsJson(context) : null,
                Format = TrnStringRawContentFormat.Json,
            };

            return workForceOrderContent;
        }

        public static WorkOrderV1 ToWorkOrderV1(this InternalWorkOrderV1 iwo, ITrnContext context)
        {
            var woMainInfo = iwo.ToWorkOrderMainInfoV1();

            var content = iwo.GetNormalizedWorkOrderContentV1();

            var wo = new WorkOrderV1()
            {
                Code = iwo.Code,
                Company = iwo.Company,
                Content = content,
                CreationDate = iwo.CreationDate,
                Description = MdmWorkOrderCodeExtensions.GetWorkOrderCodeResource(iwo.Code, context.Resources, context.User.GetCultureInfo()),
                DeviceSerialNumber = iwo.DeviceSerialNumber,
                DeviceId = iwo.DeviceId,
                Difference = iwo.Difference,
                DueDate = iwo.DueDate,
                EndDate = iwo.EndDate,
                ErpCode = iwo.ErpCode,
                ErpDescription = iwo.ErpCode?.ToErpDescription(context),
                ExecutionMode = iwo.ExecutionMode.Wrap(context),
                ExternalActivityCode = iwo.ExternalActivityCode,
                ExternalCompanyCode = iwo.ExternalCompanyCode,
                ExternalId = woMainInfo.ExternalId,
                FailureInfo = iwo.FailureInfo,
                Id = woMainInfo.Id,
                LinkedId = iwo.LinkedId,
                MacroPhases = iwo.GetMacroPhases(context),
                MassiveWorkOrderId = iwo.MassiveWorkOrderId,
                OperatorDescription = iwo.OperatorDescription,
                RequestedStartDate = iwo.StartDate,
                RequestId = woMainInfo.RequestId,
                Service = iwo.Service.Wrap(context),
                StartDate = iwo.StartDate,
                Status = iwo.Status.Wrap(context),
                SupplyPointCode = iwo.SupplyPointCode,
                SupplyPointId = iwo.SupplyPointId,
                WorkForceData = iwo.GetNormalizedWorkForceData(context),
                WorkForceDataHasKeys = iwo.GetNormalizedWorkForceDataHasKeys(),
            };
            return wo;
        }

        public static byte[] GetNormalizedWorkForceData(this InternalWorkOrderV1 iwo, ITrnContext context)
        {
            return iwo.ExecutionMode == MdmWorkOrderExecutionMode.WorkForce ? iwo.ExternalContent?.WorkForceOrder.SafeEncode(context.Data.Settings.Dto) : null;
        }

        public static bool? GetNormalizedWorkForceDataHasKeys(this InternalWorkOrderV1 iwo)
        {
            return iwo.ExecutionMode == MdmWorkOrderExecutionMode.WorkForce ? iwo.ExternalContent?.WorkForceDataHasKeys : null;
        }

        public static IEnumerable<WebWorkOrderV1> ToWebWorkOderV1(this IEnumerable<InternalWorkOrderV1> iwo, ITrnContext context)
        {
            List<WebWorkOrderV1> items = new List<WebWorkOrderV1>();

            if (iwo != null)
                iwo.Each(x =>
            {
                items.Add(x.ToWebWorkOrderV1(context));
            });

            return items;
        }

        public static WebWorkOrderV1 ToWebWorkOrderV1(this InternalWorkOrderV1 iwo, ITrnContext context)
        {
            var wo = new WebWorkOrderV1();

            FillWebWorkOrderV1(wo, iwo, context);

            return wo;
        }

        public static IEnumerable<WebWorkOrderReportV1> ToWebWorkOrderReportV1(this IEnumerable<InternalWorkOrderV1> iwo, ITrnContext context)
        {
            List<WebWorkOrderReportV1> items = new List<WebWorkOrderReportV1>();

            if (iwo != null)
                iwo.Each(x =>
                {
                    items.Add(x.ToWebWorkOrderReportV1(context));
                });

            return items;
        }

        public static WebWorkOrderReportV1 ToWebWorkOrderReportV1(this InternalWorkOrderV1 iwo, ITrnContext context)
        {
            var wo = new WebWorkOrderReportV1();

            FillWebWorkOrderInfoV1(wo, iwo, context);

            wo.MacroPhasesDescription = iwo.GetMacroPhasesDescription(context);

            return wo;
        }

        public static WebWorkOrderExtendedV1 ToWebWorkOrderExtendedV1(this InternalWorkOrderV1 iwo, bool workForceOrderContentAllowed, ITrnContext context)
        {
            var woEx = new WebWorkOrderExtendedV1();

            FillWebWorkOrderV1(woEx, iwo, context);

            var content = iwo.GetNormalizedWorkOrderContentV1();
            woEx.Content = content;

            var workForceOrderContent = iwo.GetNormalizedWorkForceOrderContentV1(workForceOrderContentAllowed, context);
            woEx.WorkForceOrderContent = workForceOrderContent;

            woEx.Difference = iwo.Difference;

            woEx.SupplyPointGroup = iwo.ExternalContent?.Request?.SupplyPointGroup;

            woEx.WorkForceInfo = iwo.ExternalContent?.Request?.WorkForceInfo;

            return woEx;
        }

        private static TimeSpan? ComputeWorkOrderDurationIfNeeded(MdmWorkOrderStatus workOrderStatus, DateTime? workOrderStartDate, DateTime? primaryCommandExecutionDate)
        {
            TimeSpan? duration = null;

            if (workOrderStatus == MdmWorkOrderStatus.Completed && primaryCommandExecutionDate.HasValue && workOrderStartDate.HasValue && workOrderStartDate.Value < primaryCommandExecutionDate.Value)
                duration = primaryCommandExecutionDate.Value.Subtract(workOrderStartDate.Value);

            return duration;
        }

        private static List<WorkOrderMacroPhaseV1> GetMacroPhases(this InternalWorkOrderV1 iwo, ITrnContext context)
        {
            var macroPhases = new List<WorkOrderMacroPhaseV1>()
                {
                    new WorkOrderMacroPhaseV1()
                    {
                        Kind = MdmWorkOrderMacroPhaseKind.Request.Wrap(context),
                        Status = iwo.RequestStatus.Wrap(context),
                    },
                    new WorkOrderMacroPhaseV1()
                    {
                        Kind = MdmWorkOrderMacroPhaseKind.Execution.Wrap(context),
                        Status = iwo.ExecutionStatus.Wrap(context),
                    },
                    new WorkOrderMacroPhaseV1()
                    {
                        Kind = MdmWorkOrderMacroPhaseKind.Communications.Wrap(context),
                        Status = iwo.CommunicationStatus.Wrap(context),
                    }
                };

            return macroPhases;
        }

        private static string GetMacroPhasesDescription(this InternalWorkOrderV1 iwo, ITrnContext context)
        {
            var macroPhases = iwo.GetMacroPhases(context);

            var macroPhasesDescription = string.Empty;

            if (!macroPhases.IsNullOrEmpty())
            {
                var macroPhasesDescriptionItems = new List<string>();

                foreach (var macroPhase in macroPhases)
                {
                    macroPhasesDescriptionItems.Add($"{macroPhase.Kind.Description}:{macroPhase.Status.Description}");
                }

                macroPhasesDescription = macroPhasesDescriptionItems.SafeJoin(TrnSeparators.ValuesSeparator);
            }

            return macroPhasesDescription;
        }

        private static void FillWorkOrderMainInfoV1(IWorkOrderMainInfoV1 wo, InternalWorkOrderV1 iwo)
        {
            wo.Id = iwo.Id;
            wo.RequestId = iwo.RequestId;
            wo.ExternalId = iwo.ExternalId;
        }

        private static void FillWebWorkOrderInfoV1(IWebWorkOrderInfoV1 wo, InternalWorkOrderV1 iwo, ITrnContext context)
        {
            FillWorkOrderMainInfoV1(wo, iwo);

            wo.Code = iwo.Code;
            wo.Company = iwo.Company;
            wo.CreationDate = iwo.CreationDate;
            wo.Description = MdmWorkOrderCodeExtensions.GetWorkOrderCodeResource(iwo.Code, context.Resources, context.User.GetCultureInfo());
            wo.DeviceSerialNumber = iwo.DeviceSerialNumber;
            wo.DeviceId = iwo.DeviceId;
            wo.DueDate = iwo.DueDate;
            wo.EndDate = iwo.EndDate;
            wo.ErpCode = iwo.ErpCode;
            wo.ErpDescription = iwo.ErpCode?.ToErpDescription(context);
            wo.ExecutionMode = iwo.ExecutionMode.Wrap(context);
            wo.ExternalActivityCode = iwo.ExternalActivityCode;
            wo.ExternalCompanyCode = iwo.ExternalCompanyCode;
            wo.FailureInfo = iwo.FailureInfo;
            wo.LinkedId = iwo.LinkedId;
            wo.MassiveWorkOrderId = iwo.MassiveWorkOrderId;
            wo.OperatorDescription = iwo.OperatorDescription;
            wo.RequestedStartDate = iwo.StartDate;
            wo.Service = iwo.Service.Wrap(context);
            wo.StartDate = iwo.StartDate;
            wo.Status = iwo.Status.Wrap(context);
            wo.SupplyPointCode = iwo.SupplyPointCode;
            wo.SupplyPointId = iwo.SupplyPointId;
            wo.LastWorkOrderLog = iwo.LastLog;
            wo.Duration = ComputeWorkOrderDurationIfNeeded(iwo.Status, iwo.StartDate, iwo.PrimaryCommandExecutionDate);
        }

        private static void FillWebWorkOrderV1(WebWorkOrderV1 wo, InternalWorkOrderV1 iwo, ITrnContext context)
        {
            FillWebWorkOrderInfoV1(wo, iwo, context);

            wo.MacroPhases = iwo.GetMacroPhases(context);
        }

        private static TrnEnum<MdmInternalWorkOrderCode> ParseCode(this string code, ITrnContext context)
        {
            var internalCode = code.ParseAsEnum<MdmInternalWorkOrderCode>(context, true);
            return internalCode;
        }

        private static string ToErpDescription(this string erpCode, ITrnContext context)
        {
            return MdmWorkOrderSoftwareCodeExtensions.GetWorkOrderSoftwareCodeResource(erpCode, context.Resources, context.User.GetCultureInfo());
        }

        public static void SetRequestStatus(this InternalWorkOrderV1 wo, MdmWorkOrderMacroPhaseStatus requestStatus)
        {
            wo.RequestStatus = requestStatus;
            wo.LastEditingDate = DateTime.Now;
        }

        public static void SetExecutionStatus(this InternalWorkOrderV1 wo, MdmWorkOrderMacroPhaseStatus executionStatus)
        {
            wo.ExecutionStatus = executionStatus;
            wo.LastEditingDate = DateTime.Now;
        }

        public static void SetCommunicationStatus(this InternalWorkOrderV1 wo, MdmWorkOrderMacroPhaseStatus communicationStatus)
        {
            wo.CommunicationStatus = communicationStatus;
            wo.LastEditingDate = DateTime.Now;
        }

        public static void SetMacroPhaseStatus(this InternalWorkOrderV1 wo, MdmWorkOrderMacroPhaseStatus requestStatus, MdmWorkOrderMacroPhaseStatus executionStatus, MdmWorkOrderMacroPhaseStatus communicationStatus)
        {
            wo.SetRequestStatus(requestStatus);
            wo.SetExecutionStatus(executionStatus);
            wo.SetCommunicationStatus(communicationStatus);
            wo.LastEditingDate = DateTime.Now;
        }

        public static void SetStatus(this InternalWorkOrderV1 wo, MdmWorkOrderStatus status)
        {
            wo.Status = status;
            wo.LastEditingDate = DateTime.Now;
        }

        public static void SetFinalStatus(this InternalWorkOrderV1 wo, MdmWorkOrderStatus status)
        {
            wo.SetStatus(status);
            wo.EndDate = DateTime.Now;
        }

        public static void SetExternalContent(this InternalWorkOrderV1 wo, WorkOrderFinalizeActionContentV1 finalize, DateTime? finalizeReceivedDate = null)
        {
            if (wo.ExternalContent == null)
                wo.ExternalContent = new WorkOrderExternalContentV1();

            wo.ExternalContent.Finalize = finalize;
            wo.ExternalContent.FinalizeReceivedDate = finalizeReceivedDate ?? DateTime.Now;
        }

        public static void SetExternalContent(this InternalWorkOrderV1 wo, TammMobileWorkOrderV1 workForceOrder, bool? workForceDataHasKeys)
        {
            if (wo.ExternalContent == null)
                wo.ExternalContent = new WorkOrderExternalContentV1();

            wo.ExternalContent.WorkForceOrder = workForceOrder;
            wo.ExternalContent.WorkForceDataHasKeys = workForceDataHasKeys;
        }

        public static void SetExternalContent(this InternalWorkOrderV1 wo, UnplannedWorkOrderRequestV1 unplannedRequestContent)
        {
            if (wo.ExternalContent == null)
                wo.ExternalContent = new WorkOrderExternalContentV1();

            wo.ExternalContent.UnplannedRequest = unplannedRequestContent;
        }

        public static bool IsDefaultCommandRemote(this InternalWorkOrderV1 wo)
        {
            return wo.ExecutionMode == MdmWorkOrderExecutionMode.Remote ||
                (wo.ExecutionMode == MdmWorkOrderExecutionMode.WorkForce && (wo.Flow == MdmWorkOrderFlow.ExternalHes || wo.ErpCode == MdmWorkOrderSoftwareCode.HesGeneric));
        }
    }
}
