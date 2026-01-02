using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Security;
using Terranova.EIP.Model.Unit;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.Massive;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_CAM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders.Massive
{
    public static class MassiveWorkOrderV1MappingHelper
    {
        public static M_CAM MapInternalMassiveWorkOrderV1(InternalMassiveWorkOrderV1 dto, ITrnContext context)
        {
            M_CAM mcam = new M_CAM();

            FillFromInternalMassiveWorkOrderV1(mcam, dto, context);

            return mcam;
        }

        private static void FillFromInternalMassiveWorkOrderV1(M_CAM mcam, InternalMassiveWorkOrderV1 dto, ITrnContext context)
        {
            if (mcam == null)
                mcam = new M_CAM();

            M_CAMKEY key = TrnModelKey.FromId<M_CAMKEY>(dto.Id, context.Encryptor);

            SINFOKEY keySinfo = TrnModelKey.FromId<SINFOKEY>(dto.Company.Id, context.Encryptor);

            mcam.IDN = keySinfo.IDN;
            mcam.KCAM = key.KCAM;
            mcam.CAMID = dto.ExternalId;
            mcam.CAMIDL = dto.LinkedId;
            mcam.EXMD = dto.ExecutionMode;
            mcam.SRC = dto.ErpCode;
            mcam.ACTC = dto.Code.ParseAsEnum<MdmInternalWorkOrderCode>(true);
            mcam.KS = dto.Service;
            mcam.DTS = dto.StartDate;
            mcam.DTE = dto.DueDate.Value;
            mcam.DTF = dto.EndDate;
            mcam.FST = dto.Status;
            mcam.DAT = dto.ExternalContent.TrySerializeAsJson(context);
            mcam.UCS = dto.CreationOperatorDescription;
            mcam.UCD = dto.CreationDate ?? DateTime.Now;
            mcam.UPS = dto.LastEditingOperator;
            mcam.UPD = dto.LastEditingDate ?? DateTime.Now;
            mcam.NFSTA = dto.CanceledWorkOrdersCounter;
            mcam.NFSTK = dto.FailedWorkOrdersCounter;
            mcam.NFSTO = dto.CompletedWorkOrdersCounter;
            mcam.NFSTP1K = dto.FailedWorkOrdersInRequestMacroPhaseCounter;
            mcam.NFSTP1O = dto.CompletedWorkOrdersInRequestMacroPhaseCounter;
            mcam.NFSTP2K = dto.FailedWorkOrdersInExecutionMacroPhaseCounter;
            mcam.NFSTP2O = dto.CompletedWorkOrdersInExecutionMacroPhaseCounter;
            mcam.NFSTP2P = dto.InProgressWorkOrdersInExecutionMacroPhaseCounter;
            mcam.NFSTP3K = dto.FailedWorkOrdersInCommunicationMacroPhaseCounter;
            mcam.NFSTP3O = dto.CompletedWorkOrdersInCommunicationMacroPhaseCounter;
            mcam.NPDM = dto.SupplyPointsInvolvedCounter;
            mcam.FAU = dto.IsCreatedByAutomaticProcedure;
            mcam.CCFG = dto.ConfigurationAutomaticMassiveWorkOrder.TrySerializeAsJson(context);
        }

        private static void FillFromM_CAM(InternalMassiveWorkOrderV1 dto, M_CAM mcam, ITrnContext context)
        {
            if (mcam.IsValid())
            {
                if (dto == null)
                    dto = new InternalMassiveWorkOrderV1();

                SINFOKEY sinfoKey = new SINFO { IDN = mcam.IDN };

                dto.Id = mcam.GetId(context.Encryptor);
                dto.CleanId = mcam.GetId(TrnUnsecureClearTextEncryptor.Instance);

                dto.Code = mcam.ACTC.ToString();
                dto.Company = new CompanyMainInfoV1() { Id = sinfoKey.GetId(context.Encryptor) };
                dto.CreationDate = mcam.UCD;
                dto.CreationOperatorDescription = mcam.UCS;
                dto.DueDate = mcam.DTE;
                dto.EndDate = mcam.DTF;
                dto.ErpCode = mcam.SRC;
                dto.ExecutionMode = mcam.EXMD.Wrap(context).Value.Value;
                dto.ExternalContent = mcam.DAT.TryDeserializeJson<MassiveWorkOrderExternalContentV1>(context);
                dto.LastEditingDate = mcam.UPD;
                dto.LastEditingOperator = mcam.UPS;
                dto.ExternalId = mcam.CAMID;
                dto.LinkedId = mcam.CAMIDL;
                dto.Service = mcam.KS;
                dto.StartDate = mcam.DTS;
                dto.Status = mcam.FST;
                dto.CompletedWorkOrdersInCommunicationMacroPhaseCounter = mcam.NFSTP3O;
                dto.FailedWorkOrdersInCommunicationMacroPhaseCounter = mcam.NFSTP3K;
                dto.InProgressWorkOrdersInExecutionMacroPhaseCounter = mcam.NFSTP2P;
                dto.CompletedWorkOrdersInExecutionMacroPhaseCounter = mcam.NFSTP2O;
                dto.FailedWorkOrdersInExecutionMacroPhaseCounter = mcam.NFSTP2K;
                dto.CompletedWorkOrdersInRequestMacroPhaseCounter = mcam.NFSTP1O;
                dto.FailedWorkOrdersInRequestMacroPhaseCounter = mcam.NFSTP1K;
                dto.CompletedWorkOrdersCounter = mcam.NFSTO;
                dto.FailedWorkOrdersCounter = mcam.NFSTK;
                dto.CanceledWorkOrdersCounter = mcam.NFSTA;
                dto.SupplyPointsInvolvedCounter = mcam.NPDM;
            }
        }

        public static InternalMassiveWorkOrderV1 MapInternalMassiveWorkOrderV1(M_CAM mcam, ITrnContext context)
        {
            InternalMassiveWorkOrderV1 dto = new InternalMassiveWorkOrderV1();

            FillFromM_CAM(dto, mcam, context);

            return dto;
        }

        public static InternalMassiveWorkOrderExtendedV1 MapInternalMassiveWorkOrderV1(M_CAMEx mcamEx, ITrnContext context)
        {
            InternalMassiveWorkOrderExtendedV1 dto = new InternalMassiveWorkOrderExtendedV1();

            FillFromM_CAM(dto, mcamEx, context);

            if (dto.Company != null)
                dto.Company.Description = mcamEx.SINFO_DNE1;

            dto.CompletedWorkOrdersInCommunicationMacroPhasePercentage = mcamEx.PCTFSTP3O;
            dto.FailedWorkOrdersInCommunicationMacroPhasePercentage = mcamEx.PCTFSTP3K;
            dto.InProgressWorkOrdersInExecutionMacroPhasePercentage = mcamEx.PCTFSTP2P;
            dto.CompletedWorkOrdersInExecutionMacroPhasePercentage = mcamEx.PCTFSTP2O;
            dto.FailedWorkOrdersInExecutionMacroPhasePercentage = mcamEx.PCTFSTP2K;
            dto.CompletedWorkOrdersInRequestMacroPhasePercentage = mcamEx.PCTFSTP1O;
            dto.FailedWorkOrdersInRequestMacroPhasePercentage = mcamEx.PCTFSTP1K;
            dto.CompletedWorkOrdersPercentage = mcamEx.PCTFSTO;
            dto.FailedWorkOrdersPercentage = mcamEx.PCTFSTK;
            dto.CanceledWorkOrdersPercentage = mcamEx.PCTFSTA;
            dto.EndedWorkOrdersPercentage = mcamEx.PCTENDED;
            dto.ExternalCompanyCode = mcamEx.SINFO_IDNEX;
            dto.EndedWorkOrdersCounter = mcamEx.NENDED;

            return dto;
        }

        public static InternalStatisticsMassiveWorkOrderV1 MapInternalStatisticsMassiveWorkOrderV1(M_CAM_GraphStatistic item, ITrnContext context)
        {
            return new InternalStatisticsMassiveWorkOrderV1
            {
                OperationSign = item.OperationSign.Wrap(context),
                Campaigns = item.Campaigns,
                Processes = item.Processes,
                Failed = item.Failed,
                Completed = item.Completed,
                Working = item.Working
            };
        }
    }
}