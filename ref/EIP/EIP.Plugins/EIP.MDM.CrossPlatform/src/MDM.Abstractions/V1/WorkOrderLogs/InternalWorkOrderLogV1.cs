using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrderLogs
{
    [ExcludeFromCodeCoverage]
    public class InternalWorkOrderLogV1 : WorkOrderLogV1
    {
        /// <summary>
        /// Micro-phase
        /// </summary>
        [TrnMap(MdmProperty.Phase)]
        public MdmWorkOrderPhaseKind Phase { get; set; }

        /// <summary>
        /// Activity key
        /// </summary>
        [TrnMap(MdmProperty.Code)]
        public string CommandCode { get; set; }


        /// <summary>
        /// Description of operator making the activity
        /// </summary>
        [TrnMap(MdmProperty.OperatorDescription)]
        public string OperatorDescription { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder()
                .Add(nameof(WorkOrderId), WorkOrderId)
                .Add(nameof(Phase), Phase)
                .AddIf(() => nameof(StartDate), StartDate)
                .Add(nameof(SourceCode), SourceCode)
                .Add(nameof(TargetCode), TargetCode)
                .Add(nameof(Outcome), Outcome);
        }

        public static InternalWorkOrderLogV1 Create(MdmWorkOrderPhaseKind phase, string workOrderId, DateTime timestamp, string sourceCode, string targetCode, bool outcome, WorkOrderFailureInfoV1 failureInfo, string operatorDescription)
        {
            return Create(phase, null, workOrderId, timestamp, null, sourceCode, targetCode, outcome, failureInfo, operatorDescription);
        }

        public static InternalWorkOrderLogV1 Create(MdmWorkOrderPhaseKind phase, string commandCode, string workOrderId, DateTime timestamp, string sourceCode, string targetCode, bool outcome, WorkOrderFailureInfoV1 failureInfo, string operatorDescription)
        {
            return Create(phase, commandCode, workOrderId, timestamp, null, sourceCode, targetCode, outcome, failureInfo, operatorDescription);
        }

        public static InternalWorkOrderLogV1 Create(MdmWorkOrderPhaseKind phase, string commandCode, string workOrderId, DateTime startDate, DateTime? endDate, string sourceCode, string targetCode, bool outcome, WorkOrderFailureInfoV1 failureInfo, string operatorDescription)
        {
            var log = new InternalWorkOrderLogV1()
            {
                Phase = phase,
                CommandCode = commandCode,
                WorkOrderId = workOrderId,
                StartDate = startDate,
                EndDate = endDate,
                SourceCode = sourceCode,
                TargetCode = targetCode,
                Outcome = outcome,
                OperatorDescription = operatorDescription,
                FailureInfo = failureInfo,
            };

            return log;
        }
    }
}
