using System;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROCLOG;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders
{
    public static class WorkOrderLogV1MappingHelper
    {
        public static M_PROCLOG MapInternalWorkOrderLog(InternalWorkOrderLogV1 dto, ITrnContext context)
        {
            M_PROCKEY keyMProc = TrnModelKey.FromId<M_PROCKEY>(dto.WorkOrderId, context.Encryptor);

            return new M_PROCLOG()
            {
                IDN = keyMProc.IDN,
                KPROC = keyMProc.KPROC,
                PHS = dto.Phase,
                DKEY = dto.CommandCode.IsNullOrEmpty() ? WorkOrderLogV1MappingHelper.MapNotApplicableCommandCode() : WorkOrderLogV1MappingHelper.MapMdmCommandCodeToInternalCommandCode(dto.CommandCode),
                FST = dto.Outcome ? MdmWorkOrderActivityOutcome.Ok : MdmWorkOrderActivityOutcome.Failed,
                FSTD = MapFailureInfo(dto.FailureInfo, dto.CommandCode),
                SRC = dto.SourceCode,
                TRG = dto.TargetCode,
                DTS = dto.StartDate ?? DateTime.Now,
                DTR = dto.EndDate,
                UCS = dto.OperatorDescription,
            };
        }

        public static InternalWorkOrderLogV1 MapInternalWorkOrderLog(M_PROCLOG proclog, ITrnContext context)
        {
            M_PROCKEY keyMProc = new M_PROCKEY() { IDN = proclog.IDN, KPROC = proclog.KPROC };

            return new InternalWorkOrderLogV1()
            {
                Id = proclog.GetId(context.Encryptor),
                WorkOrderId = keyMProc.GetId(context.Encryptor),
                MacroPhase = proclog.PHS.GetMacroPhaseOrDefault(MdmWorkOrderMacroPhaseKind.Execution).Wrap(context),
                Phase = proclog.PHS,
                CommandCode = proclog.DKEY == MapNotApplicableCommandCode() ? null : WorkOrderLogV1MappingHelper.MapInternalCommandCodeToMdmCommandCode(proclog.DKEY),
                Description = MapLogDescrition(proclog, context),
                StartDate = proclog.DTS,
                EndDate = proclog.DTR,
                SourceDescription = MdmWorkOrderSoftwareCodeExtensions.GetWorkOrderSoftwareCodeResource(proclog.SRC, context.Resources, context.User.GetCultureInfo()),
                TargetDescription = MdmWorkOrderSoftwareCodeExtensions.GetWorkOrderSoftwareCodeResource(proclog.TRG, context.Resources, context.User.GetCultureInfo()),
                SourceCode = proclog.SRC,
                TargetCode = proclog.TRG,
                Outcome = proclog.FST == MdmWorkOrderActivityOutcome.Ok,
                FailureInfo = MapFailureInfo(proclog.FSTD, proclog.DKEY, context),
                OperatorDescription = proclog.UCS
            };
        }

        public static InternalWorkOrderLogV1 MapInternalWorkOrderLog(M_PROCEx m_procEx, ITrnContext context)
        {
            if (m_procEx.LOG_PHS.HasValue && m_procEx.LOG_DTS.HasValue && m_procEx.LOG_FST.HasValue)
            {
                M_PROCLOG dto = new M_PROCLOG()
                {
                    IDN = m_procEx.IDN,
                    KPROC = m_procEx.KPROC,
                    PHS = m_procEx.LOG_PHS.Value,
                    DKEY = m_procEx.LOG_DKEY,
                    DTS = m_procEx.LOG_DTS.Value,
                    DTR = m_procEx.LOG_DTR,
                    SRC = m_procEx.LOG_SRC,
                    TRG = m_procEx.LOG_TRG,
                    FST = m_procEx.LOG_FST.Value,
                    FSTD = m_procEx.LOG_FSTD,
                    UCS = m_procEx.LOG_UCS,
                };

                return MapInternalWorkOrderLog(dto, context);
            }

            return null;
        }

        private static string MapLogDescrition(M_PROCLOG dto, ITrnContext context)
        {
            StringBuilder outcome = new StringBuilder();
            outcome.Append(dto.PHS.Wrap(context).Description);

            string commandCode = string.Empty;

            try
            {
                if (!dto.DKEY.SafeEqualsIgnoreCase(WorkOrderLogV1MappingHelper.MapNotApplicableCommandCode()))
                {
                    commandCode = WorkOrderLogV1MappingHelper.MapInternalCommandCodeToMdmCommandCode(dto.DKEY);
                    var commandDescription = CommandV1MappingHelper.MapMdmCommandCodeDescription(commandCode, context);
                    outcome.Append($" {commandDescription}");
                }
            }
            catch
            {
                if (!commandCode.IsNullOrWhiteSpace())
                    outcome.Append($" {commandCode}");
                else
                    outcome.Append($" {dto.DKEY}");
            }

            return outcome.ToString();
        }

        public static string MapFailureInfo(FailureInfoV1 failureInfo, string commandCode)
        {
            if (failureInfo == null)
                return null;

            if (commandCode.IsNullOrEmpty())
            {
                var woFailureInfo = new WorkOrderFailureInfoV1()
                {
                    Code = failureInfo.Code,
                    Message = failureInfo.Message
                };

                return WorkOrderV1MappingHelper.MapFailureInfo(woFailureInfo);
            }
            else
            {
                var woFailureInfo = new CommandFailureInfoV1()
                {
                    Code = failureInfo.Code,
                    Message = failureInfo.Message
                };

                return CommandV1MappingHelper.MapFailureInfo(woFailureInfo);
            }
        }

        public static FailureInfoV1 MapFailureInfo(string fstd, string dkey, ITrnContext context)
        {
            if (fstd.IsNullOrWhiteSpace())
                return new WorkOrderFailureInfoV1();

            if (dkey.IsNullOrEmpty() || dkey == MapNotApplicableCommandCode())
            {
                var woFailureInfo = WorkOrderV1MappingHelper.MapFailureInfo(fstd, context);
                return woFailureInfo;
            }
            else
            {
                var cmdFailureInfo = CommandV1MappingHelper.MapFailureInfo(fstd, context);
                return cmdFailureInfo;
            }
        }

        public static string MapInternalCommandCodeToMdmCommandCode(string internalCommandCode)
        {
            return CommandV1MappingHelper.MapInternalCodeToMdmCommandCode(internalCommandCode);
        }

        public static string MapMdmCommandCodeToInternalCommandCode(string mdmCommandCode)
        {
            return CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(mdmCommandCode);
        }

        public static string MapNotApplicableCommandCode()
        {
            return "NA";
        }
    }
}