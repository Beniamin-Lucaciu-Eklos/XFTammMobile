using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.Massive
{
    [ExcludeFromCodeCoverage]
    public class InternalMassiveWorkOrderExtendedV1 : InternalMassiveWorkOrderV1
    {
        public string ExternalCompanyCode { get; set; }

        public string ProcessingMarker { get; set; }

        public int? EndedWorkOrdersCounter { get; set; }

        public double? CompletedWorkOrdersPercentage { get; set; }

        public double? FailedWorkOrdersPercentage { get; set; }

        public double? CanceledWorkOrdersPercentage { get; set; }

        public double? EndedWorkOrdersPercentage { get; set; }

        public double? CompletedWorkOrdersInRequestMacroPhasePercentage { get; set; }

        public double? FailedWorkOrdersInRequestMacroPhasePercentage { get; set; }

        public double? InProgressWorkOrdersInExecutionMacroPhasePercentage { get; set; }

        public double? CompletedWorkOrdersInExecutionMacroPhasePercentage { get; set; }

        public double? FailedWorkOrdersInExecutionMacroPhasePercentage { get; set; }

        public double? CompletedWorkOrdersInCommunicationMacroPhasePercentage { get; set; }

        public double? FailedWorkOrdersInCommunicationMacroPhasePercentage { get; set; }

    }

    public static class InternalMassiveWorkOrderExtensions
    {
        public static IEnumerable<MassiveWorkOrderV1> ToMassiveWorkOderV1(this IEnumerable<InternalMassiveWorkOrderExtendedV1> iwo, ITrnContext context)
        {
            List<MassiveWorkOrderV1> items = new List<MassiveWorkOrderV1>();

            if (iwo != null)
                iwo.Each(x =>
                {
                    items.Add(x.ToMassiveWorkOderV1(context));
                });

            return items;
        }

        public static WorkOrderContentV1 GetNormalizedWorkOrderContentV1(this InternalMassiveWorkOrderExtendedV1 imwo)
        {
            var content = imwo.ExternalContent?.RequestBaseInfo?.Content;
            var normalizedContent = content.Normalize();

            return normalizedContent;
        }

        public static MassiveWorkOrderV1 ToMassiveWorkOderV1(this InternalMassiveWorkOrderExtendedV1 imwo, ITrnContext context)
        {
            var content = imwo.GetNormalizedWorkOrderContentV1();

            var wo = new MassiveWorkOrderV1()
            {
                Id = imwo.Id,
                Code = imwo.Code,
                Company = imwo.Company,
                Content = content,
                CreationDate = imwo.CreationDate,
                Description = imwo.Code?.ParseCode(context)?.Description,
                DueDate = imwo.DueDate,
                ExecutionMode = imwo.ExecutionMode.Wrap(context),
                ExternalId = imwo.ExternalId,
                LinkedId = imwo.LinkedId,
                MacroPhases = imwo.MapMassiveMacroPhases(context),
                OperatorDescription = imwo.CreationOperatorDescription,
                Service = imwo.Service,
                StartDate = imwo.StartDate,
                SupplyPointsInvolvedCounter = imwo.SupplyPointsInvolvedCounter,
                UpdateDate = imwo.LastEditingDate,
                ErpCode = imwo.ErpCode,
                ErpDescription = imwo.ErpCode?.ToErpDescription(context),
                ExternalCompanyCode = imwo.ExternalCompanyCode,
                RequestedStartDate = imwo.StartDate,
                CompletedWorkOrdersCounter = imwo.CompletedWorkOrdersCounter,
                CompletedWorkOrdersPercentage = imwo.CompletedWorkOrdersPercentage,
                EndedWorkOrdersCounter = imwo.EndedWorkOrdersCounter,
                EndedWorkOrdersPercentage = imwo.EndedWorkOrdersPercentage,
                FailedWorkOrdersCounter = imwo.FailedWorkOrdersCounter,
                FailedWorkOrdersPercentage = imwo.FailedWorkOrdersPercentage,
                Status = imwo.Status.Wrap(context),
            };

            return wo;
        }

        private static List<MassiveWorkOrderMacroPhaseV1> MapMassiveMacroPhases(this InternalMassiveWorkOrderExtendedV1 imwo, ITrnContext context)
        {
            var requestMacroPhase = new List<MassiveDetailWorkOrderMacroPhaseV1>();
            requestMacroPhase.Add(BuildMassiveDatailWorkOrderMacroPhaseV1(MdmWorkOrderMacroPhaseStatus.Completed, imwo.CompletedWorkOrdersInRequestMacroPhaseCounter, imwo.CompletedWorkOrdersInRequestMacroPhasePercentage, context));
            requestMacroPhase.Add(BuildMassiveDatailWorkOrderMacroPhaseV1(MdmWorkOrderMacroPhaseStatus.Failed, imwo.FailedWorkOrdersInRequestMacroPhaseCounter, imwo.FailedWorkOrdersInRequestMacroPhasePercentage, context));

            var executionMacroPhase = new List<MassiveDetailWorkOrderMacroPhaseV1>();
            executionMacroPhase.Add(BuildMassiveDatailWorkOrderMacroPhaseV1(MdmWorkOrderMacroPhaseStatus.InProgress, imwo.InProgressWorkOrdersInExecutionMacroPhaseCounter, imwo.InProgressWorkOrdersInExecutionMacroPhasePercentage, context));
            executionMacroPhase.Add(BuildMassiveDatailWorkOrderMacroPhaseV1(MdmWorkOrderMacroPhaseStatus.Completed, imwo.CompletedWorkOrdersInExecutionMacroPhaseCounter, imwo.CompletedWorkOrdersInExecutionMacroPhasePercentage, context));
            executionMacroPhase.Add(BuildMassiveDatailWorkOrderMacroPhaseV1(MdmWorkOrderMacroPhaseStatus.Failed, imwo.FailedWorkOrdersInExecutionMacroPhaseCounter, imwo.FailedWorkOrdersInExecutionMacroPhasePercentage, context));

            var communicationMacroPhase = new List<MassiveDetailWorkOrderMacroPhaseV1>();
            communicationMacroPhase.Add(BuildMassiveDatailWorkOrderMacroPhaseV1(MdmWorkOrderMacroPhaseStatus.Completed, imwo.CompletedWorkOrdersInCommunicationMacroPhaseCounter, imwo.CompletedWorkOrdersInCommunicationMacroPhasePercentage, context));
            communicationMacroPhase.Add(BuildMassiveDatailWorkOrderMacroPhaseV1(MdmWorkOrderMacroPhaseStatus.Failed, imwo.FailedWorkOrdersInCommunicationMacroPhaseCounter, imwo.FailedWorkOrdersInCommunicationMacroPhasePercentage, context));


            var macroPhases = new List<MassiveWorkOrderMacroPhaseV1>()
                {
                    new MassiveWorkOrderMacroPhaseV1()
                    {
                        Kind = MdmWorkOrderMacroPhaseKind.Request.Wrap(context),
                        StatusList = requestMacroPhase
                    },
                    new MassiveWorkOrderMacroPhaseV1()
                    {
                        Kind = MdmWorkOrderMacroPhaseKind.Execution.Wrap(context),
                        StatusList = executionMacroPhase
                    },
                    new MassiveWorkOrderMacroPhaseV1()
                    {
                        Kind = MdmWorkOrderMacroPhaseKind.Communications.Wrap(context),
                        StatusList = communicationMacroPhase
                    }
                };

            return macroPhases;
        }

        private static MassiveDetailWorkOrderMacroPhaseV1 BuildMassiveDatailWorkOrderMacroPhaseV1(MdmWorkOrderMacroPhaseStatus status, int? counter, double? percentage, ITrnContext context)
        {
            var detail = new MassiveDetailWorkOrderMacroPhaseV1() { Status = status.Wrap(context), SupplyPointsInvolvedCounter = counter, SupplyPointsInvolvedPercentage = percentage };
            return detail;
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
    }
}
