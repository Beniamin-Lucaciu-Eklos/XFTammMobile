using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders
{
    [ExcludeFromCodeCoverage]
    public class WfmMassiveWorkForceDataReadingOrderV1 : MassiveWorkForceDataReadingOrderMainInfoV1
    {
        [TrnMap(MdmProperty.Service)]
        public MdmServiceKind Service { get; set; }

        [TrnMap(MdmProperty.WorkForceOperator)]
        public OperatorMainInfoV1 WorkForceOperator { get; set; }

        [TrnMap(MdmProperty.Company)]
        public CompanyMainInfoV1 Company { get; set; }

        [TrnMap(MdmProperty.DueDate)]
        public DateTime? DueDate { get; set; }

        [TrnMap(MdmProperty.RequestOperatorNote)]
        public string RequestOperatorNote { get; set; }

        [TrnMap(MdmProperty.ExecutionMode)]
        public MdmMassiveWorkForceDataReadingOrderExecutionMode ExecutionMode { get; set; }

        [TrnMap(MdmProperty.MeasurementPointsInvolvedCount)]
        public uint MeasurementPointsInvolvedCount { get; set; }

        [TrnMap(MdmProperty.PercentageCompletionThreshold)]
        public float PercentageCompletionThreshold { get; set; }

        [TrnMap(MdmProperty.Status)]
        public TrnEnum<MdmMassiveWorkForceDataReadingOrderStatus>  Status { get; set; }
    }
}