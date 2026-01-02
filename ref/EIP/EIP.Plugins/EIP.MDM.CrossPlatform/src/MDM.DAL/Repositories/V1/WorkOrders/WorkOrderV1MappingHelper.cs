using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Security;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_CAM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROCD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_TRIG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders
{
    public static class WorkOrderV1MappingHelper
    {
        public static void FillWorkOrderV1(InternalWorkOrderV1 iwo, M_PROC proc, ITrnContext context)
        {
            SINFOKEY sinfoKey = new SINFOKEY() { IDN = proc.IDN };

            MSEKEY mseKey = new MSEKEY() { IDN = proc.IDN, KSE = proc.KSE };

            UTEKEY uteKey = new UTEKEY() { IDN = proc.IDN, KUT = proc.KUT };

            M_CAMKEY mcamKey = new M_CAMKEY() { IDN = proc.IDN, KCAM = proc.KCAM };

            iwo.Id = proc.GetId(context.Encryptor);
            iwo.CleanId = proc.GetId(TrnUnsecureClearTextEncryptor.Instance);

            iwo.RequestId = proc.REQID;
            iwo.LinkedId = proc.REQIDL;
            iwo.ExternalId = proc.EXTREF;
            iwo.ExternalActivityCode = proc.EXTCODE;
            iwo.ExecutionMode = proc.EXMD;
            iwo.Code = proc.ACTC.Wrap(context).Value.ToString();
            iwo.SupplyPointCode = proc.CODUTE;
            iwo.DeviceSerialNumber = proc.CODMSE;
            iwo.Service = proc.KS;
            iwo.CreationDate = proc.UCD;
            iwo.StartDate = proc.DTS;
            iwo.EndDate = proc.DTF;
            iwo.DueDate = proc.DTE;
            iwo.Status = proc.FST;
            iwo.OperatorDescription = proc.UPS;
            iwo.ErpCode = proc.SRC;
            iwo.RequestStatus = proc.FSTP1.HasValue ? proc.FSTP1.Value : MdmWorkOrderMacroPhaseStatus.Disabled;
            iwo.ExecutionStatus = proc.FSTP2.HasValue ? proc.FSTP2.Value : MdmWorkOrderMacroPhaseStatus.Disabled;
            iwo.CommunicationStatus = proc.FSTP3.HasValue ? proc.FSTP3.Value : MdmWorkOrderMacroPhaseStatus.Disabled;

            if (iwo.Company == null)
                iwo.Company = new CompanyMainInfoV1();

            iwo.Company.Id = sinfoKey.GetId(context.Encryptor);

            iwo.ExternalContent = MapWorkOrderExternalContentV1(proc.DAT, context);
            iwo.FailureInfo = MapFailureInfo(proc.FSTD, context);
            iwo.Difference = proc.ODDS;
            iwo.DeviceId = mseKey.IsValid() ? mseKey.GetId(context.Encryptor) : null;
            iwo.SupplyPointId = uteKey.IsValid() ? uteKey.GetId(context.Encryptor) : null;
            iwo.LastEditingDate = proc.UPD;
            iwo.PriorityLevel = proc.PRTY;
            iwo.ProcessingMarker = proc.PTAG;
            iwo.MassiveWorkOrderId = mcamKey.IsValid() ? mcamKey.GetId(context.Encryptor) : null;
            iwo.RequestedStartDate = iwo.ExternalContent?.Request?.StartDate;
            iwo.Flow = proc.CFLOW.ToMdmWorkOrderFlow();
        }

        public static InternalWorkOrderV1 MapWorkOrderV1(M_PROC proc, string dne1, string idnex, ITrnContext context)
        {
            var iwo = new InternalWorkOrderV1();

            FillWorkOrderV1(iwo, proc, context);

            iwo.ExternalCompanyCode = idnex;

            if (iwo.Company == null)
                iwo.Company = new CompanyMainInfoV1();

            iwo.Company.Description = dne1;

            return iwo;
        }

        public static InternalWorkOrderV1 MapWorkOrderV1(M_PROCEx procEx, ITrnContext context)
        {
            InternalWorkOrderV1 dto = MapWorkOrderV1(procEx, procEx.DNE1, procEx.IDNEX, context);

            if (dto.Id.IsNullOrWhiteSpace())
                return null;

            dto.LastLog = WorkOrderLogV1MappingHelper.MapInternalWorkOrderLog(procEx, context);

            dto.PrimaryCommandExecutionDate = procEx.M_PROCD_DTEX;

            return dto;
        }

        public static M_PROC MapWorkOrderV1(InternalWorkOrderV1 dto, ITrnContext context)
        {
            SINFOKEY keySinfo = TrnModelKey.FromId<SINFOKEY>(dto.Company?.Id, context.Encryptor);

            M_PROCKEY keyMProc = TrnModelKey.FromId<M_PROCKEY>(dto.Id, context.Encryptor);

            MSEKEY keyMse = TrnModelKey.FromId<MSEKEY>(dto.DeviceId, context.Encryptor);

            UTEKEY keyUte = TrnModelKey.FromId<UTEKEY>(dto.SupplyPointId, context.Encryptor);

            M_CAMKEY keyMCam = TrnModelKey.FromId<M_CAMKEY>(dto.MassiveWorkOrderId, context.Encryptor);

            return new M_PROC()
            {
                IDN = keySinfo.IDN,
                KPROC = keyMProc.KPROC,
                REQID = dto.RequestId,
                KCAM = keyMCam.KCAM,
                REQIDL = dto.LinkedId,
                EXTREF = dto.ExternalId,
                EXTCODE = dto.ExternalActivityCode,
                EXMD = dto.ExecutionMode,
                SRC = dto.ErpCode,
                ACTC = dto.Code.ParseAsEnum<MdmInternalWorkOrderCode>(true),
                CODUTE = dto.SupplyPointCode,
                CODMSE = dto.DeviceSerialNumber,
                KS = dto.Service,
                DTS = dto.StartDate,
                DTE = dto.DueDate.Value,
                PRTY = dto.PriorityLevel,
                FST = dto.Status,
                FSTP1 = dto.RequestStatus,
                FSTP2 = dto.ExecutionStatus,
                FSTP3 = dto.CommunicationStatus,
                DAT = MapWorkOrderExternalContentV1(dto.ExternalContent, context),
                UPS = dto.GetOperatorDescriptionOrDefault(),
                DTF = dto.EndDate,
                FSTD = MapFailureInfo(dto.FailureInfo),
                KSE = keyMse.KSE,
                KUT = keyUte.KUT,
                ODDS = dto.Difference,
                UCD = dto.CreationDate ?? DateTime.Now,
                UPD = dto.LastEditingDate,
                PTAG = dto.ProcessingMarker,
                CFLOW = dto.Flow.ToCFLOW(),
            };
        }

        public static string MapWorkOrderExternalContentV1(WorkOrderExternalContentV1 externalContent, ITrnContext context)
        {
            return externalContent.TrySerializeAsJson(context);
        }

        public static WorkOrderExternalContentV1 MapWorkOrderExternalContentV1(string dat, ITrnContext context)
        {
            return !dat.IsNullOrEmpty() ? dat.TryDeserializeJson<WorkOrderExternalContentV1>(context) : null;
        }

        private static bool IsMeterDisabled(MdmInternalWorkOrderCode actc)
        {
            switch (actc)
            {
                case MdmInternalWorkOrderCode.SupplyDisconnection:
                case MdmInternalWorkOrderCode.SupplyDisconnectionForArrearage:
                case MdmInternalWorkOrderCode.Removal:
                    return true;
                default:
                    return false;
            }
        }

        public static string MapFailureInfo(WorkOrderFailureInfoV1 failureInfo)
        {
            if (failureInfo == null || (failureInfo.Code.IsNullOrWhiteSpace() && failureInfo.Message.IsNullOrWhiteSpace()))
                return null;

            List<string> items = new List<string>();
            items.Add(MapMdmErrorCodeToInternalErrorCode(failureInfo.Code));
            items.Add(failureInfo.Message ?? string.Empty);

            return items.SafeJoin(TrnSeparators.ValuesSeparator);
        }

        public static WorkOrderFailureInfoV1 MapFailureInfo(string failureInfo, ITrnContext context)
        {
            WorkOrderFailureInfoV1 info = new WorkOrderFailureInfoV1();
            try
            {
                if (!failureInfo.IsNullOrEmpty())
                {
                    string[] failureInfoParts = failureInfo.SafeSplit(TrnSeparators.ValuesSeparator);

                    if (failureInfoParts != null)
                    {
                        info.Code = MapInternalErrorCodeToMdmErrorCode(failureInfoParts[0]);

                        var codeResource = MdmWorkOrderErrorCodeExtensions.GetWorkOrderErrorCodeResource(info.Code, context.Resources, context.User.GetCultureInfo());

                        if (codeResource.IsNullOrEmpty())
                        {
                            info.Code = null;
                            info.Message = failureInfo;
                        }
                        else if (failureInfoParts.Count() == 1)
                        {
                            info.Code = MapInternalErrorCodeToMdmErrorCode(failureInfo);
                            info.Message = codeResource;
                        }
                        else
                        {
                            info.Code = MapInternalErrorCodeToMdmErrorCode(failureInfoParts[0]);

                            var message = string.Join(TrnSeparators.ValuesSeparator, failureInfoParts, 1, failureInfoParts.Length - 1);

                            info.Message = message.IsNullOrEmpty() ? codeResource : message;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                context.Logger.WriteError(ex, $"Unable to map work order failure info {failureInfo}");
            }

            return info;
        }

        private static readonly Dictionary<string, string> WorkOrderErrorCodeMap = new Dictionary<string, string>()
        {
            { MdmWorkOrderErrorCode.Expired, "E" },
            { MdmWorkOrderErrorCode.Canceled, "C" },
            { MdmWorkOrderErrorCode.NoDataRetrieved, "D" },
            { MdmWorkOrderErrorCode.NotificationFailed, "N" },
            { MdmWorkOrderErrorCode.MasterfilesValidationFailed, "V" },
            { MdmWorkOrderErrorCode.CommandCreationFailed, "R" },
            { MdmWorkOrderErrorCode.ExecutionMacroPhaseFailed, "P" },
            { MdmWorkOrderErrorCode.DuplicateWorkOrder, "Q" },
            { MdmWorkOrderErrorCode.CancellationFailed, "L" },
        };

        public static string MapInternalErrorCodeToMdmErrorCode(string internalErrorCode)
        {
            if (internalErrorCode.IsNullOrEmpty())
                return string.Empty;

            var kvpMdmErrorCode = WorkOrderErrorCodeMap.Where(x => x.Value == internalErrorCode).FirstOrDefault();
            return kvpMdmErrorCode.Key ?? internalErrorCode;
        }

        public static string MapMdmErrorCodeToInternalErrorCode(string mdmErrorCode)
        {
            if (mdmErrorCode.IsNullOrEmpty())
                return string.Empty;

            var internalErrorCode = WorkOrderErrorCodeMap.ContainsKey(mdmErrorCode) ? WorkOrderErrorCodeMap[mdmErrorCode] : mdmErrorCode;
            return internalErrorCode;
        }

        public static List<M_PROC_SENT_NOTIFICATION_OUTCOME> MapSentNotificationOutcomeV1(IEnumerable<InternalSentWorkOrderNotificationOutcomeV1> dto, ITrnContext context)
        {
            var sentInfoItems = dto.Select(x => MapSentNotificationOutcomeV1(x, context)).ToList();
            return sentInfoItems;
        }

        public static M_PROC_STATUS_INFO MapWorkOrderStatusInfoV1(InternalWorkOrderStatusInfoV1 dto, ITrnContext context)
        {
            return new M_PROC_STATUS_INFO()
            {
                Key = M_PROCKEY.FromId<M_PROCKEY>(dto.Id, context.Encryptor),
                DTF = dto.EndDate,
                FST = dto.Status,
                FSTD = MapFailureInfo(dto.FailureInfo),
                FSTP1 = dto.RequestStatus,
                FSTP2 = dto.ExecutionStatus,
                FSTP3 = dto.CommunicationStatus,
                UPD = dto.LastEditingDate,
                UPS = dto.LastEditingOperator
            };
        }

        public static M_PROC_SENT_NOTIFICATION_OUTCOME MapSentNotificationOutcomeV1(InternalSentWorkOrderNotificationOutcomeV1 dto, ITrnContext context)
        {
            var m_procd_sent_notification_outcome = new M_PROC_SENT_NOTIFICATION_OUTCOME
            {
                Key = M_PROCKEY.FromId<M_PROCKEY>(dto.Id, context.Encryptor),
                Fst = dto.Status,
                Fstp3 = dto.CommunicationStatus,
                Upd = dto.LastEditingDate,
                Dtf = dto.EndDate,
                Datcrr = dto.OutcomeRawContent,
                Dtcrrr = dto.OutcomeDate,
                Datcrs = dto.SentRawContent,
                Dtcrs = dto.SentDate,
            };

            return m_procd_sent_notification_outcome;
        }

        public static TrnEnumArrayFilter<MdmInternalWorkOrderCode> ConvertToInternalWorkOrderCode(this TrnStringArrayFilter code)
        {
            TrnEnumArrayFilter<MdmInternalWorkOrderCode> filterCode = null;
            if (code.IsApplicable())
            {
                filterCode = new TrnEnumArrayFilter<MdmInternalWorkOrderCode>();
                filterCode.Mode = code.Mode;
                foreach (string value in code.Value)
                {
                    var convertedValue = value.TryParseAsEnum<MdmInternalWorkOrderCode>(true);
                    if (convertedValue != null)
                        filterCode.Value.Add(convertedValue.Value);
                }
            }

            return filterCode;
        }

        public static string ToCFLOW(this MdmWorkOrderFlow flow)
        {
            var cflow = WorkOrderFlowMap.ContainsKey(flow) ? WorkOrderFlowMap[flow] : M_PROCConstants.CFLOW_Standard;
            return cflow;
        }

        public static MdmWorkOrderFlow ToMdmWorkOrderFlow(this string cflow)
        {
            var kvpMdmWorkOrderFlow = WorkOrderFlowMap.Where(x => x.Value == cflow);
            return kvpMdmWorkOrderFlow.Count() > 0 ? kvpMdmWorkOrderFlow.First().Key : MdmWorkOrderFlow.Standard;
        }

        private static readonly Dictionary<MdmWorkOrderFlow, string> WorkOrderFlowMap = new Dictionary<MdmWorkOrderFlow, string>()
        {
            { MdmWorkOrderFlow.Reti, M_PROCConstants.CFLOW_Reti },
            { MdmWorkOrderFlow.ExternalHes, M_PROCConstants.CFLOW_ExternalHes },
            { MdmWorkOrderFlow.Standard, M_PROCConstants.CFLOW_Standard },
        };

        public static M_PROCACT MapUnplannedOrderResponseToAction(string companyId, MdmHesPluginKind? hesPlugin, WorkOrderResponseV1 response, ITrnContext context)
        {
            SINFOKEY sinfoKey = null;
            M_PROCKEY procKey = null;
            M_PROCDKEY procdKey = null;

            if (!companyId.IsNullOrEmpty())
            {
                sinfoKey = TrnModelKey.FromId<SINFOKEY>(companyId, context.Encryptor);
            }

            if (response?.WorkOrderId != null)
            {
                procKey = TrnModelKey.FromId<M_PROCKEY>(response.WorkOrderId, context.Encryptor);
            }

            if (response?.CommandId != null)
            {
                procdKey = TrnModelKey.FromId<M_PROCDKEY>(response.CommandId, context.Encryptor);
            }

            string idn = null;
            string kproc = null;
            string dkey = null;

            if (procdKey != null && procdKey.IsValid())
            {
                idn = procdKey.IDN;
                kproc = procdKey.KPROC;
                dkey = procdKey.DKEY;
            }
            else if (procKey != null && procKey.IsValid())
            {
                idn = procKey.IDN;
                kproc = procKey.KPROC;
            }
            else if (sinfoKey != null && sinfoKey.IsValid())
            {
                idn = sinfoKey.IDN;
            }

            var item = new M_PROCACT()
            {
                DAT = response.TrySerializeAsJson(context),
                IDN = idn,
                KPROC = kproc,
                DKEY = dkey,
                TYPA = MdmWorkOrderAction.HesUnplannedOrderResponse,
                TYPPLG = hesPlugin.HasDefinedValue() ? hesPlugin.GetDbValue() : null,
            };

            return item;
        }

        public static InternalCommandHesV1 MapWorkOrderActionToHesCommand(M_PROCACTEx procactEx, ITrnContext context)
        {
            var dto = MapWorkOrderActionToHesCommand((M_PROCACT)procactEx, context);
            if (procactEx?.M_PROC_KS != null)
                dto.Service = procactEx.M_PROC_KS.Value;

            return dto;
        }

        public static InternalCommandHesV1 MapWorkOrderActionToHesCommand(M_PROCACT procact, ITrnContext context)
        {
            var sinfoKey = new SINFOKEY() { IDN = procact.IDN };
            var procKey = new M_PROCKEY() { IDN = procact.IDN, KPROC = procact.KPROC };
            var procdKey = new M_PROCDKEY() { IDN = procact.IDN, KPROC = procact.KPROC, DKEY = procact.DKEY };

            string companyId = sinfoKey.IsValid() ? sinfoKey.GetId(context.Encryptor) : null;
            string commandId = procdKey.IsValid() ? procdKey.GetId(context.Encryptor) : null;
            string workOrderId = procKey.IsValid() ? procKey.GetId(context.Encryptor) : null;

            var icmd = new InternalCommandHesV1()
            {
                IsResponse = true,
                Id = procact.GetId(context.Encryptor),
                CleanId = procact.GetId(TrnUnsecureClearTextEncryptor.Instance),
                LinkedCommandId = commandId,
                Code = CommandV1MappingHelper.MapInternalCodeToMdmCommandCode(procact.TYPA.GetDbValue()),
                CompanyId = companyId,
                Content = procact.DAT,
                WorkOrder = new WorkOrderMainInfoV1() { Id = workOrderId },
                CreationDate = procact.UCD,
                AdditionalDeviceId = null,
                AdditionalDeviceSerialNumber = null,
                Description = null,
                DeviceId = null,
                DeviceSerialNumber = null,
                DueDate = DateTime.Today.AddDays(1),
                ExecutionDate = null,
                FailureInfo = null,
                HesPluginId = null,
                HesProtocolCode = null,
                HesTicket = null,
                HesTicketForGroup = null,
                IsMassiveWorkOrder = false,
                IsPrimary = false,
                OutcomeContent = null,
                OutcomeDate = null,
                ProcessingMarker = procact.PTAG?.ToString(),
                RemoteReadingId = null,
                RequestAnswerContent = null,
                RequestAnswerDate = null,
                RequestContent = null,
                RequestSentDate = null,
                Service = MdmServiceKind.Undefined,
                Source = MdmCommandSource.WorkOrder,
                SourceId = workOrderId,
                TargetExternalId = null,
                StartDate = null,
                Status = MdmCommandStatus.New,
                SupplyPointGroup = null,
                SupplyPointCode = null,
                TargetId = null,
                WorkForceInfo = null,
                WorkOrderCode = MdmInternalWorkOrderCode.Undefined,
                WorkOrderExecutionMode = null,
                WorkOrderExecutionModeStrategy = null,
                WorkOrderFlow = null,
            };

            return icmd;
        }
    }
}