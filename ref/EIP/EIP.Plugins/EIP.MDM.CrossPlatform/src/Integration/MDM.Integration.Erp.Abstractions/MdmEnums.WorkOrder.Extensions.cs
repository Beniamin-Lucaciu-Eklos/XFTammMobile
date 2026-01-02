using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    public static class MdmEnumWorkOrderExtensions
    {
        /// <summary>
        /// Work Orders: maps macro-phaes with micro-phases
        /// </summary>
        /// <param name="macroPhase"></param>
        /// <returns></returns>
        public static List<MdmWorkOrderPhaseKind> GetMicroPhases(this MdmWorkOrderMacroPhaseKind macroPhase)
        {
            List<MdmWorkOrderPhaseKind> microPhases = new List<MdmWorkOrderPhaseKind>();

            switch (macroPhase)
            {
                case MdmWorkOrderMacroPhaseKind.Request:
                    microPhases.AddRange(new MdmWorkOrderPhaseKind[] {
                        MdmWorkOrderPhaseKind.RequestReceived,
                        MdmWorkOrderPhaseKind.RequestValidated,
                    });
                    break;
                case MdmWorkOrderMacroPhaseKind.Execution:
                    microPhases.AddRange(new MdmWorkOrderPhaseKind[] {
                        MdmWorkOrderPhaseKind.RequestSent,
                        MdmWorkOrderPhaseKind.AnswerReceived,
                    });
                    break;
                case MdmWorkOrderMacroPhaseKind.Communications:
                    microPhases.AddRange(new MdmWorkOrderPhaseKind[] {
                        MdmWorkOrderPhaseKind.OutcomeReceived,
                        MdmWorkOrderPhaseKind.OutcomeSent,
                    });
                    break;
                default:
                    throw new TrnNotSupportedException($"MacroPhase {macroPhase} not mapped to a MdmProcessMicroPhaseKind yet!");
            }

            return microPhases;
        }

        /// <summary>
        /// Work Orders: maps macro-phase from micro-phase
        /// </summary>
        /// <param name="microPhase"></param>
        /// <param name="defaultMacroPhase"></param>
        /// <returns></returns>
        public static MdmWorkOrderMacroPhaseKind GetMacroPhaseOrDefault(this MdmWorkOrderPhaseKind microPhase, MdmWorkOrderMacroPhaseKind defaultMacroPhase)
        {
            switch (microPhase)
            {
                case MdmWorkOrderPhaseKind.RequestReceived:
                case MdmWorkOrderPhaseKind.RequestValidated:
                case MdmWorkOrderPhaseKind.SecurityKeysGeneration:
                    return MdmWorkOrderMacroPhaseKind.Request;

                case MdmWorkOrderPhaseKind.RequestSent:
                case MdmWorkOrderPhaseKind.AnswerReceived:
                case MdmWorkOrderPhaseKind.OutcomeReceived:
                case MdmWorkOrderPhaseKind.WorkOrderDueDateUpdate:
                case MdmWorkOrderPhaseKind.WorkOrderOutcomeComputed:
                    return MdmWorkOrderMacroPhaseKind.Execution;

                case MdmWorkOrderPhaseKind.OutcomeSent:
                case MdmWorkOrderPhaseKind.CommissioningInfoReceived:
                    return MdmWorkOrderMacroPhaseKind.Communications;

                default:
                    return defaultMacroPhase;
            }
        }

        public static MdmExternalDataSource GetExternalDataSource(this MdmWorkOrderExecutionMode executionMode, MdmWorkOrderFlow flow)
        {
            var dataSource =  executionMode == MdmWorkOrderExecutionMode.Remote || flow == MdmWorkOrderFlow.ExternalHes ? MdmExternalDataSource.Hes : MdmExternalDataSource.Mobile;
            return dataSource;
        }
    }
}