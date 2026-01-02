using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.Massive
{
    [ExcludeFromCodeCoverage]
    public class InternalMassiveWorkOrderV1 : ITrnInternalDto
    {
        public string Id { get; set; }

        public CompanyMainInfoV1 Company { get; set; }

        public string CleanId { get; set; }

        public string ExternalId { get; set; }

        public string LinkedId { get; set; }

        public MdmMassiveWorkOrderStatus Status { get; set; }

        public MdmWorkOrderExecutionMode ExecutionMode { get; set; }

        public string ErpCode { get; set; }

        public string Code { get; set; }

        public MdmServiceKind Service { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public DateTime? DueDate { get; set; }

        public MassiveWorkOrderExternalContentV1 ExternalContent { get; set; }

        public string CreationOperatorDescription { get; set; }

        public DateTime? CreationDate { get; set; }

        public string LastEditingOperator { get; set; }

        public DateTime? LastEditingDate { get; set; }

        public int? SupplyPointsInvolvedCounter { get; set; }

        public int? CompletedWorkOrdersCounter { get; set; }

        public int? FailedWorkOrdersCounter { get; set; }

        public int? CanceledWorkOrdersCounter { get; set; }

        public int? CompletedWorkOrdersInRequestMacroPhaseCounter { get; set; }

        public int? FailedWorkOrdersInRequestMacroPhaseCounter { get; set; }

        public int? InProgressWorkOrdersInExecutionMacroPhaseCounter { get; set; }

        public int? CompletedWorkOrdersInExecutionMacroPhaseCounter { get; set; }

        public int? FailedWorkOrdersInExecutionMacroPhaseCounter { get; set; }

        public int? CompletedWorkOrdersInCommunicationMacroPhaseCounter { get; set; }

        public int? FailedWorkOrdersInCommunicationMacroPhaseCounter { get; set; }

        public bool IsCreatedByAutomaticProcedure { get; set; } = false;

        public AutomaticMassiveWorkOrderElectricSettingsV1Extended ConfigurationAutomaticMassiveWorkOrder { get; set; }
    }
}
