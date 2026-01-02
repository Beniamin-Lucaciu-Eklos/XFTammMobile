using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Security;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_CMD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_WFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.OPE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkForceOrders
{
    public static class WorkForceOrdersV1MappingHelper
    {
        public static void FillWorkForceOrderV1(InternalWorkForceOrderV1 iwfo, M_WFO wfo, ITrnContext context)
        {
            SINFOKEY sinfoKey = new SINFOKEY() { IDN = wfo.IDN };

            OPEKEY opeKeyForKOPR = new OPEKEY() { IDN = wfo.IDN, KOP = wfo.KOPR };

            OPEKEY opeKeyForKOPW = new OPEKEY() { IDN = wfo.IDN, KOP = wfo.KOPW };

            iwfo.Id = wfo.GetId(context.Encryptor);
            iwfo.CleanId = wfo.GetId(TrnUnsecureClearTextEncryptor.Instance);

            if (iwfo.Company == null)
                iwfo.Company = new CompanyMainInfoV1();

            iwfo.Company.Id = sinfoKey.GetId(context.Encryptor);

            iwfo.ExternalId = wfo.EXTID;
            iwfo.LinkedExternalId = wfo.EXTIDL;
            iwfo.Code = wfo.ACTC.Wrap(context).Value.ToString();
            iwfo.SupplyPointCode = wfo.CODUTE;
            iwfo.DeviceSerialNumber = wfo.CODMSE;
            iwfo.Service = wfo.KS;

            if (iwfo.RequestOperator == null)
                iwfo.RequestOperator = new OperatorMainInfoV1();

            iwfo.RequestOperator.Id = opeKeyForKOPR.IsValid() ? opeKeyForKOPR.GetId(context.Encryptor) : null;

            if (iwfo.WorkForceOperator == null)
                iwfo.WorkForceOperator = new OperatorMainInfoV1();

            iwfo.WorkForceOperator.Id = opeKeyForKOPW.IsValid() ? opeKeyForKOPW.GetId(context.Encryptor) : null;

            iwfo.ExternalContent = wfo.DAT.TryDeserializeJson<WorkForceOrderExternalContentV1>(context);

            iwfo.Status = wfo.FST;
            iwfo.FailureInfo = WorkOrderV1MappingHelper.MapFailureInfo(wfo.FSTD, context);
            iwfo.WorkForceResult = wfo.FSTW;
            iwfo.WorkForceFailureInfo = WorkOrderV1MappingHelper.MapFailureInfo(wfo.FSTWD, context);
            iwfo.HesCommunicationResult = wfo.FSTH;
            iwfo.CreationDate = wfo.DTC;
            iwfo.DueDate = wfo.DTE;
            iwfo.OperatorAssignmentDate = wfo.DTA;
            iwfo.HandheldDownloadDate = wfo.DTD;
            iwfo.WorkForceExecutionDate = wfo.DTEXW;
            iwfo.WorkForceOutcomeDate = wfo.DTORW;
            iwfo.HesCommunicationRequestDate = wfo.DTRSH;
            iwfo.HesCommunicationOutcomeDate = wfo.DTORH;
            iwfo.EndDate = wfo.DTF;
            iwfo.ProcessingMarker = wfo.PTAG;
            iwfo.LastEditingOperatorDescription = wfo.UPS;
            iwfo.LastEditingDate = wfo.UPD;
            iwfo.RequestOperatorNote = wfo.NTER;
            iwfo.WorkForceOperatorNote = wfo.NTEW;
            iwfo.IsWorkForceRequest = wfo.FWOC;
        }

        public static void FillWorkForceOrderV1(InternalWorkForceOrderV1 iwfo, M_WFOEx wfo, ITrnContext context)
        {
            FillWorkForceOrderV1(iwfo, (M_WFO)wfo, context);

            iwfo.RequestOperator.UserName = wfo.R_OPE_USN;
            iwfo.RequestOperator.Description = wfo.R_OPE_DOP;

            iwfo.WorkForceOperator.UserName = wfo.W_OPE_USN;
            iwfo.WorkForceOperator.Description = wfo.W_OPE_DOP;
        }

        public static InternalWorkForceOrderV1 MapWorkForceOrderV1(M_WFOEx wfo, ITrnContext context)
        {
            var iwfo = new InternalWorkForceOrderV1();

            FillWorkForceOrderV1(iwfo, wfo, context);

            return iwfo;
        }

        public static InternalWorkForceOrderV1 MapWorkForceOrderV1(M_WFO wfo, ITrnContext context)
        {
            var iwfo = new InternalWorkForceOrderV1();

            FillWorkForceOrderV1(iwfo, wfo, context);

            return iwfo;
        }

        public static InternalWorkForceOrderExtendedV1 MapWorkForceOrderExtendedV1(M_WFO_M_CMD_Ex wfoCmdEx, ITrnContext context)
        {
            var iwfoEx = new InternalWorkForceOrderExtendedV1();

            FillWorkForceOrderV1(iwfoEx, wfoCmdEx, context);

            iwfoEx.HesCommand = MapInternalCommandV1(wfoCmdEx, context);

            return iwfoEx;
        }

        public static M_WFO MapWorkForceOrderV1(InternalWorkForceOrderV1 dto, ITrnContext context)
        {
            M_WFOKEY keyMWfo = TrnModelKey.FromId<M_WFOKEY>(dto.Id, context.Encryptor);

            OPEKEY opeKeyForKOPR = TrnModelKey.FromId<OPEKEY>(dto.RequestOperator?.Id, context.Encryptor);

            OPEKEY opeKeyForKOPW = TrnModelKey.FromId<OPEKEY>(dto.WorkForceOperator?.Id, context.Encryptor);

            return new M_WFO()
            {
                IDN = keyMWfo.IDN,
                KWFO = keyMWfo.KWFO,
                EXTID = dto.ExternalId,
                EXTIDL = dto.LinkedExternalId,
                ACTC = dto.Code.ParseAsEnum<MdmInternalWorkOrderCode>(true),
                CODUTE = dto.SupplyPointCode,
                CODMSE = dto.DeviceSerialNumber,
                KS = dto.Service,
                KOPR = opeKeyForKOPR.KOP,
                KOPW = opeKeyForKOPW.KOP,
                FST = dto.Status,
                FSTD = WorkOrderV1MappingHelper.MapFailureInfo(dto.FailureInfo),
                FSTW = dto.WorkForceResult,
                FSTWD = WorkOrderV1MappingHelper.MapFailureInfo(dto.WorkForceFailureInfo),
                FSTH = dto.HesCommunicationResult,
                DTC = dto.CreationDate,
                DTE = dto.DueDate,
                DTA = dto.OperatorAssignmentDate,
                DTD = dto.HandheldDownloadDate,
                DTORW = dto.WorkForceOutcomeDate,
                DTEXW = dto.WorkForceExecutionDate,
                DTRSH = dto.HesCommunicationRequestDate,
                DTORH = dto.HesCommunicationOutcomeDate,
                DTF = dto.EndDate,
                DAT = MapWorkForceOrderExternalContentV1(dto.ExternalContent, context),
                PTAG = dto.ProcessingMarker,
                UPD = dto.LastEditingDate,
                UPS = dto.LastEditingOperatorDescription,
                NTER = dto.RequestOperatorNote,
                NTEW = dto.WorkForceOperatorNote,
                FWOC = dto.IsWorkForceRequest,
            };
        }

        public static string MapWorkForceOrderExternalContentV1(WorkForceOrderExternalContentV1 externalContent, ITrnContext context)
        {
            return externalContent.TrySerializeAsJson(context);
        }

        public static InternalCommandV1 MapInternalCommandV1(M_WFO_M_CMD_Ex wfoCmdEx, ITrnContext context)
        {
            M_CMDKEY keyM_CMD = new M_CMDKEY()
            {
                IDN = wfoCmdEx.IDN,
                KCMD = wfoCmdEx.H_CMD_KCMD,
                DKEY = wfoCmdEx.H_CMD_DKEY,
                TSRC = MdmCommandSource.WorkForceOrder
            };

            if (!keyM_CMD.IsValid())
                return null;

            InternalCommandV1 dto = new InternalCommandV1();

            if (!wfoCmdEx.IsValid())
                return dto;

            M_WFOKEY keyM_WFO = new M_WFOKEY()
            {
                IDN = wfoCmdEx.IDN,
                KWFO = wfoCmdEx.KWFO,
            };

            SINFOKEY keySINFO = new SINFOKEY()
            {
                IDN = wfoCmdEx.IDN
            };

            dto.Id = keyM_CMD.GetId(context.Encryptor);
            dto.CleanId = keyM_CMD.GetId(TrnUnsecureClearTextEncryptor.Instance);
            dto.CompanyId = keySINFO.GetId(context.Encryptor);
            dto.WorkOrder = new WorkOrderMainInfoV1()
            {
                Id = keyM_WFO.GetId(context.Encryptor),
                ExternalId = wfoCmdEx.EXTID
            };
            var code = CommandV1MappingHelper.MapInternalCodeToMdmCommandCode(wfoCmdEx.H_CMD_DKEY);
            dto.Code = code;
            dto.Description = CommandV1MappingHelper.MapMdmCommandCodeDescription(code, context);
            dto.SupplyPointCode = wfoCmdEx.CODUTE;
            dto.DeviceSerialNumber = wfoCmdEx.CODMSE;
            dto.Status = wfoCmdEx.H_CMD_FST.Value;
            dto.FailureInfo = CommandV1MappingHelper.MapFailureInfo(wfoCmdEx.H_CMD_FSTD, context);
            dto.RequestContent = CommandV1MappingHelper.MapCommandRequestContentV1(wfoCmdEx.H_CMD_DATRS, context);
            dto.RequestSentDate = wfoCmdEx.H_CMD_DTRS;
            dto.RequestAnswerContent = CommandV1MappingHelper.MapCommandAnswerContentV1(wfoCmdEx.H_CMD_DATAR, context);
            dto.RequestAnswerDate = wfoCmdEx.H_CMD_DTAR;
            dto.HesTicket = wfoCmdEx.H_CMD_HESTKT;
            dto.HesTicketForGroup = wfoCmdEx.H_CMD_HESTKTGRP;
            dto.OutcomeContent = CommandV1MappingHelper.MapCommandOutcomeContentV1(wfoCmdEx.H_CMD_DATOR, context);
            dto.OutcomeDate = wfoCmdEx.H_CMD_DTOR;
            dto.ExecutionDate = wfoCmdEx.H_CMD_DTEX;
            dto.CreationDate = wfoCmdEx.H_CMD_DTR;
            dto.Content = wfoCmdEx.DAT;

            return dto;
        }
    }
}