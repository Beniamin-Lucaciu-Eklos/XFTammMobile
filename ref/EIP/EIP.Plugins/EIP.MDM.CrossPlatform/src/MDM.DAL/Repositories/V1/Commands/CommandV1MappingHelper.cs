using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Security;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.FailureInfo;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_CMD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROCD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROCDADD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_SCMD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_WFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands
{
    public static class CommandV1MappingHelper
    {
        private static readonly Dictionary<string, string> CommandCodeMap = new Dictionary<string, string>()
        {
            { MdmCommandCode.SupplyManagement, "SUPMNGMT" },
            { MdmCommandCode.DeviceReprogramming, "DEVREPRO" },
            { MdmCommandCode.LoadProfileReprogramming, "LPREPRO" },
            { MdmCommandCode.PrimaryHesReference, "PRIHES" },
            { MdmCommandCode.SecondaryHesReference, "SECHES" },
            { MdmCommandCode.AutoConnect, "AUTOCON" },
            { MdmCommandCode.SupplyActivation, "SUPACT" },
            { MdmCommandCode.SupplyDisconnection, "SUPDIS" },
            { MdmCommandCode.ContractDataVariations, "CODAVAR" },
            { MdmCommandCode.AccountTransfer, "ACCTRNSF" },
            { MdmCommandCode.SupplyReductionForArrearage, "SUPREDARR" },
            { MdmCommandCode.SupplyDisconnectionForArrearage, "SUPDISARR" },
            { MdmCommandCode.SupplyActivationPostArrearage, "SUPACTARR" },
            { MdmCommandCode.Installation, "INSTALL" },
            { MdmCommandCode.Removal, "REMOVAL" },
            { MdmCommandCode.LoadProfilesReading, "REALP" },
            { MdmCommandCode.TotalizersReading, "REATOT" },
            { MdmCommandCode.AddDeviceToHes, "ADDDEVHES" },
            { MdmCommandCode.RemoveDeviceFromHes, "REMDEVHES" },
            { MdmCommandCode.UpdateDeviceToHes, "UPDDEVHES" },
            { MdmCommandCode.DiagnosticsReset, "DIAGRESET" },
            { MdmCommandCode.FirmwareUpdate, "FWUPDATE" },
            { MdmCommandCode.MeasurementReprogramming, "MEASREPRO" },
            { MdmCommandCode.DeviceDisplayLanguageReprogramming, "LNGREPRO" },
            { MdmCommandCode.DeviceDisplayReprogramming, "DSPREPRO" },
            { MdmCommandCode.TariffReprogramming, "TARIFREPRO" },
            { MdmCommandCode.AddSubstationToHes, "ADDSUBHES" },
            { MdmCommandCode.UpdateSubstationToHes, "UPDSUBHES" },
            { MdmCommandCode.RemoveSubstationFromHes, "REMSUBHES" },
            { MdmCommandCode.AddTransformerToHes, "ADDTRAHES" },
            { MdmCommandCode.RemoveTransformerFromHes, "REMTRAHES" },
            { MdmCommandCode.AddSupplyPointToTransformerLinkToHes, "ADDSUPTRAHES" },
            { MdmCommandCode.RemoveSupplyPointToTransformerLinkFromHes, "REMSUPTRAHES" },
            { MdmCommandCode.VoltageVariationsReading, "REAVOLVAR" },
            { MdmCommandCode.InterruptionsReading, "REAINTER" },
            { MdmCommandCode.OutboundCallingSlotsConfiguration, "OUTCALLCONF" },
            { MdmCommandCode.ClockSynchronization, "CLOCKSYNCH" },
            { MdmCommandCode.OutboundCall, "OUTCALL" },
            { MdmCommandCode.PartialLoadProfileRecovery, "PARLPREC" },
            { MdmCommandCode.AddLineToTransformerLinkToHes, "ADDLINTRAHES" },
            { MdmCommandCode.RemoveLineToTransformerLinkFromHes, "REMLINTRAHES" },
            { MdmCommandCode.AddOperationalUnitToHes, "ADDOPUNITHES" },
            { MdmCommandCode.RemoveOperationalUnitFromHes, "REMOPUNITHES" },
            { MdmCommandCode.UpdateOperationalUnitToHes, "UPDOPUNITHES" },
            { MdmCommandCode.AddWorkForceOperatorToHes, "ADDWFOPEHES" },
            { MdmCommandCode.RemoveWorkForceOperatorFromHes, "REMWFOPEHES" },
            { MdmCommandCode.UpdateWorkForceOperatorToHes, "UPDWFOPEHES" },
            { MdmCommandCode.AddDeviceToSupplyPointLinkToHes, "ADDDEVSUPHES" },
            { MdmCommandCode.RemoveDeviceToSupplyPointLinkFromHes, "REMDEVSUPHES" },
            { MdmCommandCode.UpdateDeviceToSupplyPointLinkToHes, "UPDDEVSUPHES" },
            { MdmCommandCode.AddSupplyPointToHes, "ADDSUPHES" },
            { MdmCommandCode.RemoveSupplyPointFromHes, "REMSUPHES" },
            { MdmCommandCode.UpdateSupplyPointToHes, "UPDSUPHES" },
            { MdmCommandCode.CompleteMeasuresReading, "REACOMPMEAS" },
            { MdmCommandCode.Shifting, "SHIFT" },
            { MdmCommandCode.Substitution, "SUBST" },
            { MdmCommandCode.EmergencySubstitution, "EMESUBST" },
            { MdmCommandCode.UnplannedSubstitution, "UNPLSUBST" },
            { MdmCommandCode.EmergencyInstallation, "EMEINSTALL" },
            { MdmCommandCode.SubstitutionWithoutReprogramming, "SUBSTNOREPRO" },
            { MdmCommandCode.EndDeviceConfiguration, "ENDDEVCONF" },

            { MdmCommandCode.Cancellation, "CANCEL" },

            { MdmCommandResponseCode.UnplannedOrder, "HESUNPRES" },
        };

        private static readonly Dictionary<string, string> ObsoleteCommandCodeMap = new Dictionary<string, string>()
        {
            { MdmCommandCode.DataReadingLoadCurves, "REALP" },
            { MdmCommandCode.DataReadingTotalizers, "REATOT" },
            { MdmCommandCode.AddDeviceinHes, "ADDDEVHES" },
            { MdmCommandCode.UpdateDeviceinHes, "UPDDEVHES" },
        };

        public static string MapInternalCodeToMdmCommandCode(string internalCode)
        {
            if (internalCode.IsNullOrEmpty())
                return string.Empty;

            var kvpMdmCommandCode = CommandCodeMap.Where(x => x.Value == internalCode).FirstOrDefault();
            return kvpMdmCommandCode.Key ?? internalCode;
        }

        public static string MapMdmCommandCodeToInternalCode(string mdmCommandCode)
        {
            if (mdmCommandCode.IsNullOrEmpty())
                return string.Empty;

            var internalCode = CommandCodeMap.ContainsKey(mdmCommandCode) ? CommandCodeMap[mdmCommandCode] : MapObsoleteMdmCommandCodeToInternalCode(mdmCommandCode);
            return internalCode;
        }

        public static string MapObsoleteMdmCommandCodeToInternalCode(string mdmCommandCode)
        {
            if (mdmCommandCode.IsNullOrEmpty())
                return string.Empty;

            var internalCode = ObsoleteCommandCodeMap.ContainsKey(mdmCommandCode) ? ObsoleteCommandCodeMap[mdmCommandCode] : mdmCommandCode;
            return internalCode;
        }

        private static readonly Dictionary<string, string> CommandErrorCodeMap = new Dictionary<string, string>()
        {
            { MdmCommandErrorCode.GenericError, "G" },
            { MdmCommandErrorCode.Expired, "E" },
            { MdmCommandErrorCode.WrongFormat, "F" },
            { MdmCommandErrorCode.Canceled, "C" },
            { MdmCommandErrorCode.InvalidTicket, "T" },
            { MdmCommandErrorCode.MissingData, "D" },
            { MdmCommandErrorCode.MissingWorkForceData, "W" },
            { MdmCommandErrorCode.CommunicationError, "M" },
            { MdmCommandErrorCode.TemporaryHesFailure, "R" },
            { MdmCommandErrorCode.CommandAlreadyExistOnHes, "L" },
            { MdmCommandErrorCode.InvalidParameter, "P" },
            { MdmCommandErrorCode.SecurityViolation, "S" },
            { MdmCommandErrorCode.InvalidCommand, "N" },
            { MdmCommandErrorCode.UnknownDevice, "U" },
        };

        private static readonly Dictionary<string, string> StandAloneCommandErrorCodeMap = new Dictionary<string, string>()
        {
            { MdmStandAloneCommandErrorCode.GenericError, "G" },
            { MdmStandAloneCommandErrorCode.Expired, "E" },
            { MdmStandAloneCommandErrorCode.Canceled, "C" },
            { MdmStandAloneCommandErrorCode.NotificationFailed, "N" },
            { MdmStandAloneCommandErrorCode.ValidationFailed, "V" },
            { MdmStandAloneCommandErrorCode.CommandCreationFailed, "R" },
        };

        private static readonly Dictionary<string, string> ErpCommunicationErrorCodeMap = new Dictionary<string, string>()
        {
            { MdmErpCommunicationErrorCode.GenericError, "G" },
            { MdmErpCommunicationErrorCode.CommunicationError, "M" },
            { MdmErpCommunicationErrorCode.WrongFormat, "F" },
        };

        public static string MapInternalErrorCodeToMdmStandAloneCommandErrorCode(string internalErrorCode)
        {
            if (internalErrorCode.IsNullOrEmpty())
                return string.Empty;

            var kvpMdmCommandErrorCode = StandAloneCommandErrorCodeMap.Where(x => x.Value == internalErrorCode).FirstOrDefault();
            return kvpMdmCommandErrorCode.Key ?? internalErrorCode;
        }

        public static string MapInternalErrorCodeToMdmCommandErrorCode(string internalErrorCode)
        {
            if (internalErrorCode.IsNullOrEmpty())
                return string.Empty;

            var kvpMdmCommandErrorCode = CommandErrorCodeMap.Where(x => x.Value == internalErrorCode).FirstOrDefault();
            return kvpMdmCommandErrorCode.Key ?? internalErrorCode;
        }

        public static string MapInternalErpCommunicationErrorCodeToErpCommunicationErrorCode(string internalErrorCode)
        {
            if (internalErrorCode.IsNullOrEmpty())
                return string.Empty;

            var kvpMdmCommandErrorCode = ErpCommunicationErrorCodeMap.Where(x => x.Value == internalErrorCode).FirstOrDefault();
            return kvpMdmCommandErrorCode.Key ?? internalErrorCode;
        }

        public static string MapErpCommunicationErrorCodeToInternalErpCommunicationErrorCode(string errorCode)
        {
            if (errorCode.IsNullOrEmpty())
                return string.Empty;

            var internalErrorCode = ErpCommunicationErrorCodeMap.ContainsKey(errorCode) ? ErpCommunicationErrorCodeMap[errorCode] : errorCode;
            return internalErrorCode;
        }

        public static string MapMdmCommandErrorCodeToInternalErrorCode(string mdmCommandErrorCode)
        {
            if (mdmCommandErrorCode.IsNullOrEmpty())
                return string.Empty;

            var internalErrorCode = CommandErrorCodeMap.ContainsKey(mdmCommandErrorCode) ? CommandErrorCodeMap[mdmCommandErrorCode] : mdmCommandErrorCode;
            return internalErrorCode;
        }

        public static string MapMdmStandAloneCommandErrorCodeToInternalErrorCode(string mdmCommandErrorCode)
        {
            if (mdmCommandErrorCode.IsNullOrEmpty())
                return string.Empty;

            var internalErrorCode = StandAloneCommandErrorCodeMap.ContainsKey(mdmCommandErrorCode) ? StandAloneCommandErrorCodeMap[mdmCommandErrorCode] : mdmCommandErrorCode;
            return internalErrorCode;
        }

        public static CommandOutcomeContentV1 MapCommandOutcomeContentV1(string dator, ITrnContext context)
        {
            return dator?.TryDeserializeJson<CommandOutcomeContentV1>(context);
        }

        public static string MapCommandOutcomeContentV1(CommandOutcomeContentV1 outcomeContent, ITrnContext context)
        {
            return outcomeContent?.TrySerializeAsJson(context);
        }

        public static CommandAnswerContentV1 MapCommandAnswerContentV1(string datar, ITrnContext context)
        {
            return datar?.TryDeserializeJson<CommandAnswerContentV1>(context);
        }

        public static string MapCommandAnswerContentV1(CommandAnswerContentV1 answerContent, ITrnContext context)
        {
            return answerContent?.TrySerializeAsJson(context);
        }

        public static CommandRequestContentV1 MapCommandRequestContentV1(string datrs, ITrnContext context)
        {
            return datrs?.TryDeserializeJson<CommandRequestContentV1>(context);
        }

        public static string MapCommandRequestContentV1(CommandRequestContentV1 requestContent, ITrnContext context)
        {
            return requestContent?.TrySerializeAsJson(context);
        }

        private static void TryRecoverySerialNumberIfNeeded(InternalCommandV1 dto, M_PROCDEx m_procdEx, ITrnContext context)
        {
            try
            {
                if (dto.DeviceSerialNumber.IsNullOrWhiteSpace())
                {
                    switch (dto.Code)
                    {
                        case MdmCommandCode.Installation:
                            {
                                if (m_procdEx.ACTC == MdmInternalWorkOrderCode.Installation || m_procdEx.ACTC == MdmInternalWorkOrderCode.EmergencyInstallation)
                                {
                                    dto.DeviceSerialNumber = m_procdEx.M_PROC_CODMSE;

                                    if (dto.DeviceSerialNumber.IsNullOrWhiteSpace() && dto.OutcomeContent != null)
                                    {
                                        var outcome = dto.OutcomeContent.Raw.TryDeserializeJson<WorkForceCommandOutcomeContentV1>(context);
                                        dto.DeviceSerialNumber = outcome?.SerialNumber;
                                    }
                                }
                                else
                                {
                                    if (dto.OutcomeContent != null)
                                    {
                                        var outcome = dto.OutcomeContent.Raw.TryDeserializeJson<WorkForceCommandOutcomeContentV1>(context);
                                        dto.DeviceSerialNumber = outcome?.SerialNumber;
                                    }
                                }
                            }
                            break;
                        case MdmCommandCode.AddDeviceinHes:
                        case MdmCommandCode.AddDeviceToHes:
                        case MdmCommandCode.MeasurementReprogramming:
                        case MdmCommandCode.LoadProfileReprogramming:
                            {
                                if (m_procdEx.ACTC == MdmInternalWorkOrderCode.Installation || m_procdEx.ACTC == MdmInternalWorkOrderCode.EmergencyInstallation)
                                {
                                    dto.DeviceSerialNumber = m_procdEx.M_PROC_CODMSE;
                                }
                            }
                            break;
                        default:
                            dto.DeviceSerialNumber = m_procdEx.M_PROC_CODMSE;
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                context.Logger.WriteError(ex, $"An error occured while try to recovery serial number for command {dto?.CleanId}");
            }
        }

        private static void TryRecoveryDeviceIdIfNeeded(InternalCommandV1 dto, M_PROCDEx m_procdEx, ITrnContext context)
        {
            try
            {
                if (dto.DeviceId.IsNullOrWhiteSpace())
                {
                    switch (dto.Code)
                    {
                        case MdmCommandCode.Installation:
                        case MdmCommandCode.AddDeviceinHes:
                        case MdmCommandCode.AddDeviceToHes:
                        case MdmCommandCode.MeasurementReprogramming:
                        case MdmCommandCode.LoadProfileReprogramming:
                            {
                                if ((m_procdEx.ACTC == MdmInternalWorkOrderCode.Installation || m_procdEx.ACTC == MdmInternalWorkOrderCode.EmergencyInstallation) && !m_procdEx.M_PROC_KSE.IsNullOrWhiteSpace())
                                {
                                    MSEKEY keyMSE = new MSEKEY()
                                    {
                                        IDN = m_procdEx.IDN,
                                        KSE = m_procdEx.M_PROC_KSE
                                    };

                                    dto.DeviceId = keyMSE.GetId(context.Encryptor);
                                }
                            }
                            break;
                        default:
                            {
                                if (!m_procdEx.M_PROC_KSE.IsNullOrWhiteSpace())
                                {
                                    MSEKEY keyMSE = new MSEKEY()
                                    {
                                        IDN = m_procdEx.IDN,
                                        KSE = m_procdEx.M_PROC_KSE
                                    };

                                    dto.DeviceId = keyMSE.GetId(context.Encryptor);
                                }
                            }
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                context.Logger.WriteError(ex, $"An error occured while try to recovery serial number for command {dto?.CleanId}");
            }
        }

        public static void TryRecoveryContentIfNeeded(InternalCommandV1 dto, ITrnContext context)
        {
            try
            {
                if (dto.Content.IsNullOrWhiteSpace() && dto.Status == MdmCommandStatus.New)
                {
                    dto.Content = dto.RequestContent?.Raw; //Old field used for managed command content
                }
            }
            catch (Exception ex)
            {
                context.Logger.WriteError(ex, $"An error occured while try to recovery content for command {dto?.CleanId}");
            }
        }

        public static InternalCommandV1 MapInternalCommandV1(M_PROCDEx m_procdEx, ITrnContext context, bool recoverySerialNumberIfNeeded = false, bool recoveryDeviceIdIfNeeded = false)
        {
            var dto = new InternalCommandV1();

            if (!m_procdEx.IsValid())
                return dto;

            FillInternalCommandV1(dto, m_procdEx, context);

            TryRecoveryContentIfNeeded(dto, context);

            if (recoverySerialNumberIfNeeded)
                TryRecoverySerialNumberIfNeeded(dto, m_procdEx, context);

            if (recoveryDeviceIdIfNeeded)
                TryRecoveryDeviceIdIfNeeded(dto, m_procdEx, context);

            return dto;
        }

        public static void FillWithAdditionalDeviceInfo(InternalCommandV1 dto, M_PROCDEx m_procdEx, ITrnContext context)
        {
            if (!m_procdEx.ADDKSE.IsNullOrEmpty())
            {
                var keyADDMSE = new MSEKEY()
                {
                    IDN = m_procdEx.IDN,
                    KSE = m_procdEx.ADDKSE
                };

                if (keyADDMSE.IsValid())
                {
                    dto.AdditionalDeviceId = keyADDMSE.GetId(context.Encryptor);
                    dto.AdditionalDeviceSerialNumber = m_procdEx.MSE_ADDCODMSE;
                }
            }
        }

        private static void FillInternalCommandV1(InternalCommandV1 dto, M_PROCDEx m_procdEx, ITrnContext context)
        {
            M_PROCKEY keyM_PROC = new M_PROCKEY()
            {
                IDN = m_procdEx.IDN,
                KPROC = m_procdEx.KPROC,
            };

            SINFOKEY keySINFO = new SINFOKEY()
            {
                IDN = m_procdEx.IDN
            };

            MSEKEY keyMSE = new MSEKEY()
            {
                IDN = m_procdEx.IDN,
                KSE = m_procdEx.KSE
            };

            dto.Id = m_procdEx.GetId(context.Encryptor);
            dto.CleanId = m_procdEx.GetId(TrnUnsecureClearTextEncryptor.Instance);
            dto.CompanyId = keySINFO.GetId(context.Encryptor);
            dto.WorkOrder = new WorkOrderMainInfoV1()
            {
                Id = keyM_PROC.GetId(context.Encryptor),
                RequestId = m_procdEx.REQID,
                ExternalId = m_procdEx.M_PROC_EXTREF
            };

            var code = MapInternalCodeToMdmCommandCode(m_procdEx.DKEY);
            dto.Code = code;
            dto.Description = MapMdmCommandCodeDescription(code, context);
            dto.SupplyPointCode = m_procdEx.CODUTE;
            dto.DeviceId = dto.TargetId = keyMSE.IsValid() ? keyMSE.GetId(context.Encryptor) : null;
            dto.DeviceSerialNumber = dto.TargetExternalId = m_procdEx.CODMSE.IfNullOrWhiteSpace(() => m_procdEx.M_PROC_CODMSE);

            FillCmdInfo(dto, m_procdEx, context);

            dto.CreationDate = m_procdEx.DTR;
            dto.IsPrimary = m_procdEx.FPY;
            dto.WorkOrderFlow = WorkOrderV1MappingHelper.ToMdmWorkOrderFlow(m_procdEx.CFLOW);
            dto.IsMassiveWorkOrder = !m_procdEx.M_PROC_KCAM.IsNullOrEmpty();
            dto.IsRemote = m_procdEx.FRMT;

            FillWithAdditionalDeviceInfo(dto, m_procdEx, context);
        }

        public static InternalCommandV1 MapInternalCommandV1(M_PROCDADDEx m_procdAddEx, ITrnContext context)
        {
            var dto = new InternalCommandV1();

            if (!m_procdAddEx.IsValid())
                return dto;

            FillInternalCommandV1(dto, m_procdAddEx, context);

            return dto;
        }

        private static void FillInternalCommandV1(InternalCommandV1 dto, M_PROCDADDEx m_procdAddEx, ITrnContext context)
        {
            M_PROCKEY keyM_PROC = new M_PROCKEY()
            {
                IDN = m_procdAddEx.IDN,
                KPROC = m_procdAddEx.KPROC,
            };

            SINFOKEY keySINFO = new SINFOKEY()
            {
                IDN = m_procdAddEx.IDN
            };

            MSEKEY keyMSE = new MSEKEY()
            {
                IDN = m_procdAddEx.IDN,
                KSE = m_procdAddEx.KSE
            };

            dto.Id = m_procdAddEx.GetId(context.Encryptor);
            dto.CleanId = m_procdAddEx.GetId(TrnUnsecureClearTextEncryptor.Instance);
            dto.CompanyId = keySINFO.GetId(context.Encryptor);
            dto.WorkOrder = new WorkOrderMainInfoV1()
            {
                Id = keyM_PROC.GetId(context.Encryptor),
                RequestId = m_procdAddEx.REQID
            };

            var code = MapInternalCodeToMdmCommandCode(m_procdAddEx.DKEY);
            dto.Code = code;
            dto.Description = MapMdmCommandCodeDescription(code, context);
            dto.SupplyPointCode = m_procdAddEx.CODUTE;
            dto.DeviceId = dto.TargetId = keyMSE.IsValid() ? keyMSE.GetId(context.Encryptor) : null;
            dto.DeviceSerialNumber = dto.TargetExternalId = m_procdAddEx.CODMSE.IfNullOrWhiteSpace(() => m_procdAddEx.M_PROC_CODMSE);

            FillCmdInfo(dto, m_procdAddEx, context);

            dto.CreationDate = m_procdAddEx.DTR;
            dto.WorkOrderFlow = WorkOrderV1MappingHelper.ToMdmWorkOrderFlow(m_procdAddEx.CFLOW);
            dto.IsMassiveWorkOrder = !m_procdAddEx.M_PROC_KCAM.IsNullOrEmpty();
        }

        private static void FillCmdInfo(InternalCommandV1 dto, IProcCmdInfo m_procdEx, ITrnContext context)
        {
            dto.Status = m_procdEx.FST;
            dto.FailureInfo = MapFailureInfo(m_procdEx.FSTD, context);
            dto.RequestContent = MapCommandRequestContentV1(m_procdEx.DATRS, context);
            dto.RequestSentDate = m_procdEx.DTRS;
            dto.RequestAnswerContent = MapCommandAnswerContentV1(m_procdEx.DATAR, context);
            dto.RequestAnswerDate = m_procdEx.DTAR;
            dto.HesTicket = m_procdEx.HESTKT;
            dto.HesTicketForGroup = m_procdEx.HESTKTGRP;
            dto.OutcomeContent = MapCommandOutcomeContentV1(m_procdEx.DATOR, context);
            dto.OutcomeDate = m_procdEx.DTOR;
            dto.ExecutionDate = m_procdEx.DTEX;
            dto.ProcessingMarker = m_procdEx.PTAG;
            dto.Content = m_procdEx.DAT;
        }

        public static InternalCommandHesV1 MapInternalCommandHesV1(M_PROCDEx m_procdEx, ITrnContext context, bool recoverySerialNumberIfNeeded = false, bool recoveryDeviceIdIfNeeded = false)
        {
            var dto = new InternalCommandHesV1();

            if (!m_procdEx.IsValid())
                return dto;

            FillInternalCommandV1(dto, m_procdEx, context);

            dto.WorkOrderExecutionMode = m_procdEx.M_PROC_EXMD;
            dto.Service = m_procdEx.KS;
            dto.WorkOrderCode = m_procdEx.ACTC;
            dto.StartDate = m_procdEx.DTS;
            dto.DueDate = m_procdEx.DTE.Value;
            dto.RemoteReadingId = m_procdEx.IDTLT;
            dto.HesProtocolCode = m_procdEx.PROTOCOL;
            dto.Service = m_procdEx.KS;

            if (!m_procdEx.KPL.IsNullOrWhiteSpace())
            {
                M_PLGKEY keyM_PLG = new M_PLGKEY()
                {
                    IDN = m_procdEx.IDN,
                    KPL = m_procdEx.KPL
                };

                dto.HesPluginId = keyM_PLG.GetId(context.Encryptor);
            }

            if (!m_procdEx.M_PROC_DAT.IsNullOrEmpty())
            {
                var woContent = WorkOrderV1MappingHelper.MapWorkOrderExternalContentV1(m_procdEx.M_PROC_DAT, context);
                if (woContent != null && woContent.Request != null)
                {
                    dto.WorkOrderExecutionModeStrategy = woContent.Request.ExecutionModeStrategy;
                    dto.SupplyPointGroup = woContent.Request.SupplyPointGroup;
                    dto.WorkForceInfo = woContent.Request.WorkForceInfo;
                }
            }

            TryRecoveryContentIfNeeded(dto, context);

            if (recoverySerialNumberIfNeeded)
                TryRecoverySerialNumberIfNeeded(dto, m_procdEx, context);

            if (recoveryDeviceIdIfNeeded)
                TryRecoveryDeviceIdIfNeeded(dto, m_procdEx, context);

            return dto;
        }

        public static InternalCommandHesV1 MapInternalCommandHesV1(M_PROCDADDEx m_procdAddEx, ITrnContext context)
        {
            var dto = new InternalCommandHesV1();

            if (!m_procdAddEx.IsValid())
                return dto;

            FillInternalCommandV1(dto, m_procdAddEx, context);

            dto.WorkOrderExecutionMode = m_procdAddEx.M_PROC_EXMD;
            dto.Service = m_procdAddEx.KS;
            dto.WorkOrderCode = m_procdAddEx.ACTC;
            dto.StartDate = m_procdAddEx.DTS;
            dto.DueDate = m_procdAddEx.DTE.Value;
            dto.RemoteReadingId = m_procdAddEx.IDTLT;
            dto.HesProtocolCode = m_procdAddEx.PROTOCOL;
            dto.Service = m_procdAddEx.KS;

            if (!m_procdAddEx.KPL.IsNullOrWhiteSpace())
            {
                M_PLGKEY keyM_PLG = new M_PLGKEY()
                {
                    IDN = m_procdAddEx.IDN,
                    KPL = m_procdAddEx.KPL
                };

                dto.HesPluginId = keyM_PLG.GetId(context.Encryptor);
            }

            if (!m_procdAddEx.M_PROC_DAT.IsNullOrEmpty())
            {
                var woContent = WorkOrderV1MappingHelper.MapWorkOrderExternalContentV1(m_procdAddEx.M_PROC_DAT, context);
                if (woContent != null && woContent.Request != null)
                {
                    dto.WorkOrderExecutionModeStrategy = woContent.Request.ExecutionModeStrategy;
                    dto.SupplyPointGroup = woContent.Request.SupplyPointGroup;
                    dto.WorkForceInfo = woContent.Request.WorkForceInfo;
                }
            }

            if (!m_procdAddEx.DKEYL.IsNullOrEmpty())
            {
                var linkedCommandCode = MapInternalCodeToMdmCommandCode(m_procdAddEx.DKEYL);
                dto.LinkedCommandCode = linkedCommandCode;

                var mprocdKey = new M_PROCDKEY()
                {
                    IDN = m_procdAddEx.IDN,
                    KPROC = m_procdAddEx.KPROC,
                    DKEY = m_procdAddEx.DKEYL,
                };

                dto.LinkedCommandId = mprocdKey.GetId(context.Encryptor);
            }


            return dto;
        }

        public static InternalCommandHesV1 MapInternalCommandHesV1(M_CMDEx m_cmdEx, ITrnContext context)
        {
            InternalCommandHesV1 dto = new InternalCommandHesV1();

            FillInternalCommandV1(dto, m_cmdEx, context);

            dto.WorkOrderCode = m_cmdEx.ACTC ?? MdmInternalWorkOrderCode.Undefined;
            dto.StartDate = m_cmdEx.DTS;
            dto.DueDate = m_cmdEx.DTE.HasValue ? m_cmdEx.DTE.Value : DateTime.MaxValue;
            dto.RemoteReadingId = m_cmdEx.IDTLT;
            dto.HesProtocolCode = m_cmdEx.PROTOCOL;
            dto.Service = m_cmdEx.KS;

            if (!m_cmdEx.KPL.IsNullOrWhiteSpace())
            {
                M_PLGKEY keyM_PLG = new M_PLGKEY()
                {
                    IDN = m_cmdEx.IDN,
                    KPL = m_cmdEx.KPL
                };

                dto.HesPluginId = keyM_PLG.GetId(context.Encryptor);
            }

            TryRecoveryContentIfNeeded(dto, context);

            return dto;
        }

        private static void FillInternalCommandV1(InternalCommandV1 dto, M_CMDEx m_cmdEx, ITrnContext context)
        {
            FillInternalCommandV1(dto, (M_CMD)m_cmdEx, context);

            if (m_cmdEx.TSRC == MdmCommandSource.WorkOrder)
            {
                dto.WorkOrder.RequestId = m_cmdEx.REQID;
                dto.WorkOrder.ExternalId = m_cmdEx.EXTID;
            }
            dto.SupplyPointCode = m_cmdEx.CODUTE;
            dto.DeviceSerialNumber = m_cmdEx.CODMSE.IfNullOrWhiteSpace(() => m_cmdEx.TID);
            dto.TargetExternalId = m_cmdEx.TID;
        }

        private static void FillInternalCommandV1(InternalCommandV1 dto, M_CMD m_cmd, ITrnContext context)
        {
            SINFOKEY keySINFO = new SINFOKEY()
            {
                IDN = m_cmd.IDN
            };

            MSEKEY keyMSE = new MSEKEY()
            {
                IDN = m_cmd.IDN,
                KSE = m_cmd.KSE
            };

            dto.Id = m_cmd.GetId(context.Encryptor);
            dto.CleanId = m_cmd.GetId(TrnUnsecureClearTextEncryptor.Instance);
            dto.CompanyId = keySINFO.GetId(context.Encryptor);
            dto.WorkOrder = new WorkOrderMainInfoV1();
            switch (m_cmd.TSRC)
            {
                case MdmCommandSource.WorkForceOrder:
                    {
                        var keyM_WFO = new M_WFOKEY()
                        {
                            IDN = m_cmd.IDN,
                            KWFO = m_cmd.KCMD,
                        };
                        dto.SourceId = keyM_WFO.GetId(context.Encryptor);
                    }
                    break;
                case MdmCommandSource.WorkOrder:
                    {
                        var keyM_PROC = new M_PROCKEY()
                        {
                            IDN = m_cmd.IDN,
                            KPROC = m_cmd.KCMD,
                        };
                        dto.SourceId = dto.WorkOrder.Id = keyM_PROC.GetId(context.Encryptor);
                    }
                    break;
                case MdmCommandSource.Standalone:
                    {
                        var keyM_SCMD = new M_SCMDKEY()
                        {
                            IDN = m_cmd.IDN,
                            KSCMD = m_cmd.KCMD,
                        };
                        dto.SourceId = keyM_SCMD.GetId(context.Encryptor);
                    }
                    break;
            }
            dto.Source = m_cmd.TSRC;

            var code = MapInternalCodeToMdmCommandCode(m_cmd.DKEY);
            dto.Code = code;
            dto.Description = MapMdmCommandCodeDescription(code, context);
            dto.DeviceId = keyMSE.IsValid() ? keyMSE.GetId(context.Encryptor) : null;
            dto.Status = m_cmd.FST;
            dto.FailureInfo = MapFailureInfo(m_cmd.FSTD, context);
            dto.RequestContent = MapCommandRequestContentV1(m_cmd.DATRS, context);
            dto.RequestSentDate = m_cmd.DTRS;
            dto.RequestAnswerContent = MapCommandAnswerContentV1(m_cmd.DATAR, context);
            dto.RequestAnswerDate = m_cmd.DTAR;
            dto.OutcomeContent = MapCommandOutcomeContentV1(m_cmd.DATOR, context);
            dto.OutcomeDate = m_cmd.DTOR;
            dto.ExecutionDate = m_cmd.DTEX;
            dto.CreationDate = m_cmd.DTR;
            dto.Content = m_cmd.DAT;
            dto.IsPrimary = m_cmd.FPY;
            dto.HesTicket = m_cmd.HESTKT;
            dto.HesTicketForGroup = m_cmd.HESTKTGRP;
            dto.IsRemote = true;
        }

        public static M_PROCD MapInternalCommandV1(InternalCommandV1 dto, ITrnContext context)
        {
            M_PROCDKEY keyM_PROCD = M_PROCDKEY.FromId<M_PROCDKEY>(dto.Id, context.Encryptor);

            M_PROCD m_procd = new M_PROCD();

            if (keyM_PROCD.IsValid())
            {
                m_procd.IDN = keyM_PROCD.IDN;
                m_procd.KPROC = keyM_PROCD.KPROC;
                m_procd.DKEY = keyM_PROCD.DKEY;
            }
            else
            {
                M_PROCKEY keyM_PROC = M_PROCKEY.FromId<M_PROCKEY>(dto.WorkOrder.Id, context.Encryptor);
                m_procd.IDN = keyM_PROC.IDN;
                m_procd.KPROC = keyM_PROC.KPROC;
                m_procd.DKEY = MapMdmCommandCodeToInternalCode(dto.Code);
            }

            FillCmdInfo(m_procd, dto, context);

            m_procd.DTR = dto.CreationDate;
            m_procd.FPY = dto.IsPrimary;
            m_procd.FRMT = dto.IsRemote;

            MSEKEY keyAdditionalMse = MSEKEY.FromId<MSEKEY>(dto.AdditionalDeviceId, context.Encryptor);

            if (keyAdditionalMse.IsValid())
            {
                m_procd.ADDKSE = keyAdditionalMse.KSE;
            }

            return m_procd;
        }

        public static void FillCmdInfo(IProcCmdInfo procCmdInfo, InternalCommandV1 dto, ITrnContext context)
        {
            MSEKEY keyMse = MSEKEY.FromId<MSEKEY>(dto.DeviceId, context.Encryptor);

            if (keyMse.IsValid())
            {
                procCmdInfo.KSE = keyMse.KSE;
            }

            procCmdInfo.FST = dto.Status;
            procCmdInfo.FSTD = MapFailureInfo(dto.FailureInfo);
            procCmdInfo.HESTKT = dto.HesTicket;
            procCmdInfo.HESTKTGRP = dto.HesTicketForGroup;
            procCmdInfo.DTRS = dto.RequestSentDate;
            procCmdInfo.DATRS = MapCommandRequestContentV1(dto.RequestContent, context);
            procCmdInfo.DTAR = dto.RequestAnswerDate;
            procCmdInfo.DATAR = MapCommandAnswerContentV1(dto.RequestAnswerContent, context);
            procCmdInfo.DTOR = dto.OutcomeDate;
            procCmdInfo.DATOR = MapCommandOutcomeContentV1(dto.OutcomeContent, context);
            procCmdInfo.DTEX = dto.ExecutionDate;
            procCmdInfo.DAT = dto.Content;
        }

        public static M_PROCDADD MapInternalCommandV1ToAdditionalCommand(InternalCommandV1 dto, ITrnContext context)
        {
            var keyM_PROCDADD = TrnModelKey.FromId<M_PROCDADDKEY>(dto.Id, context.Encryptor);

            var m_procdadd = new M_PROCDADD();

            if (keyM_PROCDADD.IsValid())
            {
                m_procdadd.IDN = keyM_PROCDADD.IDN;
                m_procdadd.KPROC = keyM_PROCDADD.KPROC;
                m_procdadd.DKEY = keyM_PROCDADD.DKEY;
                m_procdadd.DTR = keyM_PROCDADD.DTR;
            }
            else
            {
                var keyM_PROC = TrnModelKey.FromId<M_PROCKEY>(dto.WorkOrder?.Id, context.Encryptor);
                if (keyM_PROC.IsValid())
                {
                    m_procdadd.IDN = keyM_PROC.IDN;
                    m_procdadd.KPROC = keyM_PROC.KPROC;
                }
                else
                {
                    var keyM_PROCD = TrnModelKey.FromId<M_PROCDKEY>(dto.LinkedCommandId, context.Encryptor);
                    if (keyM_PROCD.IsValid())
                    {
                        m_procdadd.IDN = keyM_PROCD.IDN;
                        m_procdadd.KPROC = keyM_PROCD.KPROC;
                    }
                }

                m_procdadd.DKEY = MapMdmCommandCodeToInternalCode(dto.Code);
                m_procdadd.DTR = dto.CreationDate ?? DateTime.Now;
            }

            if (!dto.LinkedCommandCode.IsNullOrEmpty())
                m_procdadd.DKEYL = MapMdmCommandCodeToInternalCode(dto.LinkedCommandCode);

            FillCmdInfo(m_procdadd, dto, context);

            return m_procdadd;
        }

        public static M_CMD MapGenericInternalCommandV1(InternalCommandV1 dto, ITrnContext context)
        {
            M_CMDKEY keyM_CMD = M_CMDKEY.FromId<M_CMDKEY>(dto.Id, context.Encryptor);

            M_CMD m_cmd = new M_CMD();

            if (keyM_CMD.IsValid())
            {
                m_cmd.IDN = keyM_CMD.IDN;
                m_cmd.KCMD = keyM_CMD.KCMD;
                m_cmd.DKEY = keyM_CMD.DKEY;
                m_cmd.TSRC = keyM_CMD.TSRC;
            }
            else
            {
                string sourceId = dto.SourceId.IfNullOrWhiteSpace(() => dto.WorkOrder?.Id);
                M_CMDKEY key = null;

                string code = TrnModelKey.ExtractCode(sourceId, context.Encryptor);
                switch (code)
                {
                    case M_PROCKEY.Code:
                        key = MapWorkOrderId(sourceId, dto.Code, context);
                        break;

                    case M_WFOKEY.Code:
                        key = MapWorkForceOrderId(sourceId, dto.Code, context);
                        break;

                    case M_SCMDKEY.Code:
                        key = MapStandAloneCommandId(sourceId, dto.Code, context);
                        break;

                    default:
                        throw new TrnNotSupportedException($"Unsupported Command Code: {code}");
                }

                m_cmd.IDN = key.IDN;
                m_cmd.KCMD = key.KCMD;
                m_cmd.DKEY = key.DKEY;
                m_cmd.TSRC = key.TSRC;
            }

            MSEKEY keyMse = MSEKEY.FromId<MSEKEY>(dto.DeviceId, context.Encryptor);

            if (keyMse.IsValid())
            {
                m_cmd.KSE = keyMse.KSE;
            }
            else
            {
                string targetIdCode = TrnModelKey.ExtractCode(dto.TargetId, context.Encryptor);
                if (targetIdCode == MSEKEY.Code)
                {
                    keyMse = MSEKEY.FromId<MSEKEY>(dto.TargetId, context.Encryptor);
                    m_cmd.KSE = keyMse.KSE;
                }
            }

            m_cmd.FST = dto.Status;
            m_cmd.FSTD = MapFailureInfo(dto.FailureInfo);
            m_cmd.HESTKT = dto.HesTicket;
            m_cmd.HESTKTGRP = dto.HesTicketForGroup;
            m_cmd.DTRS = dto.RequestSentDate;
            m_cmd.DATRS = MapCommandRequestContentV1(dto.RequestContent, context);
            m_cmd.DTAR = dto.RequestAnswerDate;
            m_cmd.DATAR = MapCommandAnswerContentV1(dto.RequestAnswerContent, context);
            m_cmd.DTOR = dto.OutcomeDate;
            m_cmd.DATOR = MapCommandOutcomeContentV1(dto.OutcomeContent, context);
            m_cmd.DTEX = dto.ExecutionDate;
            m_cmd.DTR = dto.CreationDate;
            m_cmd.DAT = dto.Content;
            m_cmd.FPY = dto.IsPrimary;

            return m_cmd;
        }

        public static InternalCommandV1 MapGenericInternalCommandV1(M_CMD m_cmd, ITrnContext context)
        {
            var dto = new InternalCommandV1();

            FillInternalCommandV1(dto, m_cmd, context);

            return dto;
        }

        public static List<M_PROCD_PROCESSED_INFO> MapInternalProcessedCommandInfoV1(IEnumerable<InternalProcessedCommandInfoV1> dto, ITrnContext context)
        {
            var items = dto.Select(x => MapInternalProcessedCommandInfoV1(x, context)).Where(x => x != null && x.Key != null && x.Key.IsValid()).ToList();
            return items;
        }

        public static M_PROCD_PROCESSED_INFO MapInternalProcessedCommandInfoV1(InternalProcessedCommandInfoV1 dto, ITrnContext context)
        {
            if (TrnModelKey.ExtractCode(dto.Id, context.Encryptor) != M_PROCDKEY.Code)
                return new M_PROCD_PROCESSED_INFO();

            var m_procd_processed_info = new M_PROCD_PROCESSED_INFO()
            {
                Key = M_PROCDKEY.FromId<M_PROCDKEY>(dto.Id, context.Encryptor),
                Fst = dto.Status,
                Dtex = dto.ExecutionDate,
                Fstd = MapFailureInfo(dto.FailureInfo),
            };

            m_procd_processed_info.Fstd = NormalizeFSTDValue(m_procd_processed_info.Fstd);

            return m_procd_processed_info;
        }

        private static string NormalizeFSTDValue(string fstd)
        {
            return ORMHelper.NormalizeValue(fstd, 255);
        }

        public static List<M_PROCD_SENT_INFO_WITHOUT_RESPONSE> MapSentCommandInfoV1(IEnumerable<InternalSentWithoutResponseCommandInfoV1> dto, ITrnContext context)
        {
            var sentInfoItems = dto.Select(x => MapSentCommandInfoV1(x, context)).Where(x => x != null && x.Key != null && x.Key.IsValid()).ToList();
            return sentInfoItems;
        }

        public static M_PROCD_SENT_INFO_WITHOUT_RESPONSE MapSentCommandInfoV1(InternalSentWithoutResponseCommandInfoV1 dto, ITrnContext context)
        {
            if (TrnModelKey.ExtractCode(dto.Id, context.Encryptor) != M_PROCDKEY.Code)
                return new M_PROCD_SENT_INFO_WITHOUT_RESPONSE();

            M_PROCD_SENT_INFO_WITHOUT_RESPONSE item = new M_PROCD_SENT_INFO_WITHOUT_RESPONSE()
            {
                Key = M_PROCDKEY.FromId<M_PROCDKEY>(dto.Id, context.Encryptor),
                Dtrs = dto.Date,
                Datrs = dto.RawContent,
                Hestkt = dto.Ticket,
                Hestktgrp = dto.TicketGroup
            };

            return item;
        }

        public static List<M_PROCD_REJECTED_INFO> MapRejectedCommandInfoV1(IEnumerable<InternalRejectedCommandInfoV1> dto, ITrnContext context)
        {
            var rejectedInfoItems = dto.Select(x => MapRejectedCommandInfoV1(x, context)).ToList();
            return rejectedInfoItems;
        }

        public static M_PROCD_REJECTED_INFO MapRejectedCommandInfoV1(InternalRejectedCommandInfoV1 dto, ITrnContext context)
        {
            M_PROCD_REJECTED_INFO m_procd_rejected_info = new M_PROCD_REJECTED_INFO()
            {
                Hestkt = dto.Hestkt,
                Fstd = SafeMapFailureInfo(dto.FailureInfo, context),
                Dtar = dto.Date ?? DateTime.Now,
                Datar = dto.ResponseRawContent,
            };

            return m_procd_rejected_info;
        }

        public static List<M_CMD_REJECTED_INFO> MapRejectedWorkForceOrderCommandInfoV1(IEnumerable<InternalRejectedCommandInfoV1> dto, ITrnContext context)
        {
            var rejectedInfoItems = dto.Select(x => MapRejectedWorkForceOrderCommandInfoV1(x, context)).ToList();
            return rejectedInfoItems;
        }

        public static M_CMD_REJECTED_INFO MapRejectedWorkForceOrderCommandInfoV1(InternalRejectedCommandInfoV1 dto, ITrnContext context)
        {
            M_CMD_REJECTED_INFO m_cmd_rejected_info = new M_CMD_REJECTED_INFO()
            {
                Hestkt = dto.Hestkt,
                Fstd = SafeMapFailureInfo(dto.FailureInfo, context),
                Dtar = dto.Date ?? DateTime.Now,
                Datar = dto.ResponseRawContent,
            };

            return m_cmd_rejected_info;
        }

        public static List<M_PROCD_ACCEPTED_INFO> MapAcceptedCommandInfoV1(IEnumerable<InternalAcceptedCommandInfoV1> dto, ITrnContext context)
        {
            var rejectedInfoItems = dto.Select(x => MapAcceptedCommandInfoV1(x, context)).ToList();
            return rejectedInfoItems;
        }

        public static M_PROCD_ACCEPTED_INFO MapAcceptedCommandInfoV1(InternalAcceptedCommandInfoV1 dto, ITrnContext context)
        {
            var acceptedInfo = new M_PROCD_ACCEPTED_INFO()
            {
                Hestkt = dto.Hestkt,
                Dtar = dto.Date,
                Datar = dto.ResponseRawContent,
            };

            return acceptedInfo;
        }

        public static string MapMdmCommandCodeDescription(string mdmCommandCode, ITrnContext context)
        {
            if (mdmCommandCode.IsNullOrWhiteSpace())
                return string.Empty;

            string resource = mdmCommandCode.GetCommandCodeResource(context.Resources, context.User.GetCultureInfo());

            if (!resource.IsNullOrEmpty())
                return resource;

            return mdmCommandCode;
        }

        public static string MapFailureInfo(CommandFailureInfoV1 failureInfo)
        {
            if (failureInfo == null)
                return null;

            List<string> items = new List<string>();
            items.Add(MapMdmCommandErrorCodeToInternalErrorCode(failureInfo.Code) ?? string.Empty);
            items.Add(failureInfo.Message ?? string.Empty);

            if (items.All(i => i.IsNullOrWhiteSpace()))
                return null;

            return items.SafeJoin(TrnSeparators.ValuesSeparator);
        }

        public static string SafeMapFailureInfo(CommandFailureInfoV1 failureInfo, ITrnContext context)
        {
            try
            {
                return MapFailureInfo(failureInfo);
            }
            catch (Exception ex)
            {
                context.Logger.WriteError(ex);
                return null;
            }
        }

        public static string SafeMapStandAloneCommandFailureInfo(FailureInfoV1 failureInfo, ITrnContext context)
        {
            try
            {
                return MapStandAloneCommandFailureInfo(failureInfo);
            }
            catch (Exception ex)
            {
                context.Logger.WriteError(ex);
                return null;
            }
        }

        public static string MapStandAloneCommandFailureInfo(FailureInfoV1 failureInfo)
        {
            if (failureInfo == null)
                return null;

            List<string> items = new List<string>();
            items.Add(MapMdmStandAloneCommandErrorCodeToInternalErrorCode(failureInfo.Code) ?? string.Empty);
            items.Add(failureInfo.Message ?? string.Empty);

            if (items.All(i => i.IsNullOrWhiteSpace()))
                return null;

            return items.SafeJoin(TrnSeparators.ValuesSeparator);
        }

        public static CommandFailureInfoV1 MapFailureInfo(string fstd, ITrnContext context)
        {
            CommandFailureInfoV1 info = null;

            if (!fstd.IsNullOrWhiteSpace())
            {
                info = new CommandFailureInfoV1();

                try
                {
                    string[] values = fstd.SafeSplit(TrnSeparators.ValuesSeparator);

                    if (values != null)
                    {
                        if (values.Count() > 1)
                        {
                            info.Code = MapInternalErrorCodeToMdmCommandErrorCode(values[0]);

                            int separatorIndex = fstd.IndexOf(TrnSeparators.ValuesSeparator);
                            string message = separatorIndex + 1 < fstd.Length ? fstd.Substring(separatorIndex + 1) : null;

                            if (message.IsNullOrEmpty())
                            {
                                info.Message = MdmCommandErrorCodeExtensions.GetCommandErrorCodeResource(info.Code, context.Resources, context.User.GetCultureInfo());
                            }
                            else
                            {
                                info.Message = BuildFailureInfoMessage(message, context);
                            }
                        }
                        else
                        {
                            string resource = MdmCommandErrorCodeExtensions.GetCommandErrorCodeResource(values[0], context.Resources, context.User.GetCultureInfo());
                            if (!resource.IsNullOrEmpty())
                            {
                                info.Code = MapInternalErrorCodeToMdmCommandErrorCode(fstd);
                                info.Message = resource;
                            }
                            else
                            {
                                info.Code = null;
                                info.Message = BuildFailureInfoMessage(fstd, context);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    context.Logger.WriteError(ex);

                    info.Code = null;
                    info.Message = BuildFailureInfoMessage(fstd, context);
                }
            }

            return info;
        }

        public static M_CMDKEY MapWorkForceOrderId(string workForceOrderId, string mdmCommandCode, ITrnContext context)
        {
            M_WFOKEY keyMWfo = TrnModelKey.FromId<M_WFOKEY>(workForceOrderId, context.Encryptor);

            string internalCommandCode = MapMdmCommandCodeToInternalCode(mdmCommandCode);

            return new M_CMDKEY
            {
                IDN = keyMWfo.IDN,
                KCMD = keyMWfo.KWFO,
                TSRC = MdmCommandSource.WorkForceOrder,
                DKEY = internalCommandCode,
            };
        }

        public static List<M_CMD_SENT_INFO_WITHOUT_RESPONSE> MapSentGenericCommandInfoV1(IEnumerable<InternalSentWithoutResponseCommandInfoV1> dto, ITrnContext context)
        {
            var sentInfoItems = dto.Select(x => MapSentGenericCommandInfoV1(x, context)).Where(x => x != null && x.Key != null && x.Key.IsValid()).ToList();
            return sentInfoItems;
        }

        public static M_CMD_SENT_INFO_WITHOUT_RESPONSE MapSentGenericCommandInfoV1(InternalSentWithoutResponseCommandInfoV1 dto, ITrnContext context)
        {
            if (TrnModelKey.ExtractCode(dto.Id, context.Encryptor) != M_CMDKEY.Code)
                return new M_CMD_SENT_INFO_WITHOUT_RESPONSE();

            M_CMD_SENT_INFO_WITHOUT_RESPONSE m_cmd_sent_info = new M_CMD_SENT_INFO_WITHOUT_RESPONSE()
            {
                Key = TrnModelKey.FromId<M_CMDKEY>(dto.Id, context.Encryptor),
                Dtrs = dto.Date,
                Datrs = dto.RawContent,
                Hestkt = dto.Ticket,
                Hestktgrp = dto.TicketGroup
            };

            return m_cmd_sent_info;
        }

        public static M_CMD_PROCESSED_INFO MapInternalProcessedWorkForceOrderCommandInfoV1(InternalProcessedCommandInfoV1 dto, ITrnContext context)
        {
            if (TrnModelKey.ExtractCode(dto.Id, context.Encryptor) != M_CMDKEY.Code)
                return new M_CMD_PROCESSED_INFO();

            var m_cmd_processed_info = new M_CMD_PROCESSED_INFO()
            {
                Key = TrnModelKey.FromId<M_CMDKEY>(dto.Id, context.Encryptor),
                Fst = dto.Status,
                Dtex = dto.ExecutionDate,
                Fstd = MapFailureInfo(dto.FailureInfo),
            };

            return m_cmd_processed_info;
        }

        public static M_CMDKEY MapStandAloneCommandId(string standAloneCommandId, string mdmCommandCode, ITrnContext context)
        {
            var keyMSCmd = TrnModelKey.FromId<M_SCMDKEY>(standAloneCommandId, context.Encryptor);

            string internalCommandCode = MapMdmCommandCodeToInternalCode(mdmCommandCode);

            return new M_CMDKEY
            {
                IDN = keyMSCmd.IDN,
                KCMD = keyMSCmd.KSCMD,
                TSRC = MdmCommandSource.Standalone,
                DKEY = internalCommandCode,
            };
        }

        public static M_CMDKEY MapWorkOrderId(string workOrderId, string mdmCommandCode, ITrnContext context)
        {
            var keyMProc = TrnModelKey.FromId<M_PROCKEY>(workOrderId, context.Encryptor);

            string internalCommandCode = MapMdmCommandCodeToInternalCode(mdmCommandCode);

            return new M_CMDKEY
            {
                IDN = keyMProc.IDN,
                KCMD = keyMProc.KPROC,
                TSRC = MdmCommandSource.WorkOrder,
                DKEY = internalCommandCode,
            };
        }

        public static M_SCMD MapInternalStandAloneCommandV1(InternalStandAloneCommandV1 dto, ITrnContext context)
        {
            var key = TrnModelKey.FromId<M_SCMDKEY>(dto.Id, context.Encryptor);
            var keySinfo = TrnModelKey.FromId<SINFOKEY>(dto.Company?.Id, context.Encryptor);
            var keyUte = TrnModelKey.FromId<UTEKEY>(dto.SupplyPointId, context.Encryptor); ;
            var keyPreparatoryM_SCMD = TrnModelKey.FromId<M_SCMDKEY>(dto.PreparatoryId, context.Encryptor);

            string targetKeyCode = TrnModelKey.ExtractCode(dto.TargetId, context.Encryptor);
            string tkey = null;

            if (!targetKeyCode.IsNullOrWhiteSpace())
            {
                switch (targetKeyCode)
                {
                    case MSEKEY.Code:
                        tkey = TrnModelKey.FromId<MSEKEY>(dto.TargetId, context.Encryptor)?.KSE;
                        break;

                    default:
                        tkey = null;
                        break;
                }
            }

            return new M_SCMD
            {
                CODUTE = dto.SupplyPointCode,
                DAT = MapStandAloneCommandRequestV1(dto.Request, context),
                DKEY = MapMdmCommandCodeToInternalCode(dto.Code),
                DTCS = dto.ErpCommunicationDate,
                DTE = dto.DueDate,
                DTF = dto.EndDate,
                DTS = dto.StartDate,
                EXTREF = dto.ExternalId,
                FST = dto.Status,
                FSTC = dto.ErpCommunicationStatus,
                FSTCD = SafeMapErpCommunicationFailureInfo(dto.ErpCommunicationFailureInfo, context),
                FSTD = SafeMapStandAloneCommandFailureInfo(dto.FailureInfo, context),
                IDN = keySinfo?.IDN.IfNullOrWhiteSpace(() => key?.IDN),
                KS = dto.Service,
                KSCMD = key?.KSCMD,
                KUT = keyUte?.KUT,
                REQID = dto.RequestId,
                SRC = dto.ErpCode,
                TID = dto.TargetExternalId,
                TKEY = tkey,
                TTYP = dto.TargetKind,
                UCD = dto.CreationDate,
                UCS = dto.CreationOperatorDescription,
                UPD = dto.LastEditingDate,
                UPS = dto.LastEditingOperatorDescription,
                DATCOR = dto.ErpCommunicationReceivedRawContent,
                DATCS = dto.ErpCommunicationSentRawContent,
                PTAG = dto.ProcessingMarker,
                KPREP = keyPreparatoryM_SCMD.IsValid() ? keyPreparatoryM_SCMD.KSCMD : null,
            };
        }

        public static InternalStandAloneCommandV1 MapInternalStandAloneCommandV1(M_SCMDEx m_scmdEx, ITrnContext context)
        {
            var iscmd = new InternalStandAloneCommandV1();

            if (!m_scmdEx.IsValid())
                return iscmd;

            FillInternalStandAloneCommandV1(iscmd, m_scmdEx, context);

            iscmd.Company.Description = m_scmdEx.SINFO_DNE1;
            iscmd.ExternalCompanyCode = m_scmdEx.SINFO_IDNEX;

            MSEKEY keyMSE = BuildMseKey(m_scmdEx);

            if (m_scmdEx.M_CMD_FST.HasValue || m_scmdEx.M_CMD_DTEX.HasValue)
            {
                var cmdKey = MapStandAloneCommandId(iscmd.Id, iscmd.Code, context);

                if (cmdKey.IsValid())
                {
                    var code = MapInternalCodeToMdmCommandCode(m_scmdEx.DKEY);

                    iscmd.HesCommand = new InternalCommandV1
                    {
                        Id = cmdKey.GetId(context.Encryptor),
                        CleanId = cmdKey.GetId(TrnUnsecureClearTextEncryptor.Instance),
                        ExecutionDate = m_scmdEx.M_CMD_DTEX,
                        SupplyPointCode = iscmd.SupplyPointCode,
                        TargetExternalId = iscmd.TargetExternalId,
                        TargetId = iscmd.TargetId,
                        Source = MdmCommandSource.Standalone,
                        SourceId = iscmd.Id,
                        Code = code,
                        CompanyId = iscmd.Company?.Id,
                        Description = iscmd.Description,
                        IsRemote = true,
                    };

                    if (m_scmdEx.M_CMD_FST.HasValue)
                    {
                        iscmd.HesCommand.RequestContent = MapCommandRequestContentV1(m_scmdEx.M_CMD_DATRS, context);
                        iscmd.HesCommand.RequestSentDate = m_scmdEx.M_CMD_DTRS;
                        iscmd.HesCommand.RequestAnswerContent = MapCommandAnswerContentV1(m_scmdEx.M_CMD_DATAR, context);
                        iscmd.HesCommand.RequestAnswerDate = m_scmdEx.M_CMD_DTAR;
                        iscmd.HesCommand.HesTicket = m_scmdEx.M_CMD_HESTKT;
                        iscmd.HesCommand.HesTicketForGroup = m_scmdEx.M_CMD_HESTKTGRP;
                        iscmd.HesCommand.OutcomeContent = MapCommandOutcomeContentV1(m_scmdEx.M_CMD_DATOR, context);
                        iscmd.HesCommand.OutcomeDate = m_scmdEx.M_CMD_DTOR;
                        iscmd.HesCommand.CreationDate = m_scmdEx.M_CMD_DTR;
                        iscmd.HesCommand.Content = m_scmdEx.M_CMD_DAT;
                        iscmd.HesCommand.IsPrimary = m_scmdEx.M_CMD_FPY;
                        iscmd.HesCommand.DeviceId = keyMSE.IsValid() ? keyMSE.GetId(context.Encryptor) : null;
                        iscmd.HesCommand.DeviceSerialNumber = keyMSE.IsValid() ? m_scmdEx.TID : null;
                        iscmd.HesCommand.FailureInfo = MapFailureInfo(m_scmdEx.M_CMD_FSTD, context);
                        iscmd.HesCommand.Status = m_scmdEx.M_CMD_FST.Value;
                    }
                }
            }

            return iscmd;
        }

        private static MSEKEY BuildMseKey(M_SCMD m_scmd)
        {
            MSEKEY keyMSE = new MSEKEY();

            if (m_scmd.TTYP == MdmCommandTargetKind.Meter)
            {
                keyMSE.IDN = m_scmd.IDN;
                keyMSE.KSE = m_scmd.TKEY;
            }

            return keyMSE;
        }

        private static void FillInternalStandAloneCommandV1(InternalStandAloneCommandV1 iscmd, M_SCMD m_scmd, ITrnContext context)
        {
            var keySINFO = new SINFOKEY()
            {
                IDN = m_scmd.IDN
            };

            var keyUTE = new UTEKEY()
            {
                IDN = m_scmd.IDN,
                KUT = m_scmd.KUT
            };

            MSEKEY keyMSE = BuildMseKey(m_scmd);

            iscmd.Id = m_scmd.GetId(context.Encryptor);
            iscmd.CleanId = m_scmd.GetId(TrnUnsecureClearTextEncryptor.Instance);
            iscmd.Company = new CompanyMainInfoV1
            {
                Id = keySINFO.GetId(context.Encryptor),
            };
            var code = MapInternalCodeToMdmCommandCode(m_scmd.DKEY);
            iscmd.Code = code;
            iscmd.Description = MapMdmCommandCodeDescription(code, context);
            iscmd.RequestId = m_scmd.REQID;
            iscmd.CreationDate = m_scmd.UCD;
            iscmd.EndDate = m_scmd.DTF;
            iscmd.Status = m_scmd.FST;
            iscmd.FailureInfo = MapStandAloneCommandFailureInfo(m_scmd.FSTD, context);
            iscmd.ExternalId = m_scmd.EXTREF;
            iscmd.SupplyPointCode = m_scmd.CODUTE;
            iscmd.SupplyPointId = keyUTE.IsValid() ? keyUTE.GetId(context.Encryptor) : null;
            iscmd.TargetExternalId = m_scmd.TID;
            iscmd.TargetId = keyMSE.IsValid() ? keyMSE.GetId(context.Encryptor) : null;
            iscmd.TargetKind = m_scmd.TTYP;
            iscmd.ErpCode = m_scmd.SRC;
            iscmd.Service = m_scmd.KS;
            iscmd.StartDate = m_scmd.DTS;
            iscmd.DueDate = m_scmd.DTE;
            iscmd.LastEditingOperatorDescription = m_scmd.UPS;
            iscmd.CreationOperatorDescription = m_scmd.UCS;
            iscmd.LastEditingDate = m_scmd.UPD;
            iscmd.Request = MapStandAloneCommandRequestV1(m_scmd.DAT, context);
            iscmd.ErpCommunicationStatus = m_scmd.FSTC;
            iscmd.ErpCommunicationFailureInfo = MapErpCommunicationFailureInfo(m_scmd.FSTCD, context);
            iscmd.ErpCommunicationDate = m_scmd.DTCS;
            iscmd.ErpCommunicationSentRawContent = m_scmd.DATCS;
            iscmd.ErpCommunicationReceivedRawContent = m_scmd.DATCOR;
            iscmd.ProcessingMarker = m_scmd.PTAG;

            if (!m_scmd.KPREP.IsNullOrEmpty())
            {
                var key = new M_SCMDKEY() { IDN = m_scmd.IDN, KSCMD = m_scmd.KPREP };
                iscmd.PreparatoryId = key.GetId(context.Encryptor);
            }
        }

        public static InternalStandAloneCommandV1 MapInternalStandAloneCommandV1(M_SCMD m_scmd, ITrnContext context)
        {
            var iscmd = new InternalStandAloneCommandV1();

            if (!m_scmd.IsValid())
                return iscmd;

            FillInternalStandAloneCommandV1(iscmd, m_scmd, context);

            return iscmd;
        }

        public static StandAloneCommandRequestV1 MapStandAloneCommandRequestV1(string dat, ITrnContext context)
        {
            return dat?.TryDeserializeJson<StandAloneCommandRequestV1>(context);
        }

        public static string MapStandAloneCommandRequestV1(StandAloneCommandRequestV1 request, ITrnContext context)
        {
            return request?.TrySerializeAsJson(context);
        }

        public static FailureInfoV1 MapErpCommunicationFailureInfo(string fstd, ITrnContext context)
        {
            FailureInfoV1 info = null;

            if (!fstd.IsNullOrWhiteSpace())
            {
                info = new FailureInfoV1();

                try
                {
                    string[] values = fstd.SafeSplit(TrnSeparators.ValuesSeparator);

                    if (values != null)
                    {
                        if (values.Count() > 1)
                        {
                            info.Code = MapInternalErpCommunicationErrorCodeToErpCommunicationErrorCode(values[0]);

                            int separatorIndex = fstd.IndexOf(TrnSeparators.ValuesSeparator);
                            string message = separatorIndex + 1 < fstd.Length ? fstd.Substring(separatorIndex + 1) : null;
                            info.Message = message.IsNullOrEmpty() ? MdmErpCommunicationErrorCodeExtensions.GetErpCommunicationErrorCodeResource(info.Code, context.Resources, context.User.GetCultureInfo()) : message;
                        }
                        else
                        {
                            string resource = MdmErpCommunicationErrorCodeExtensions.GetErpCommunicationErrorCodeResource(values[0], context.Resources, context.User.GetCultureInfo());
                            if (!resource.IsNullOrEmpty())
                            {
                                info.Code = MapInternalErpCommunicationErrorCodeToErpCommunicationErrorCode(fstd);
                                info.Message = resource;
                            }
                            else
                            {
                                info.Code = null;
                                info.Message = fstd;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    context.Logger.WriteError(ex);

                    info.Code = null;
                    info.Message = fstd;
                }
            }

            return info;
        }

        public static string MapErpCommunicationFailureInfo(FailureInfoV1 failureInfo)
        {
            if (failureInfo == null)
                return null;

            List<string> items = new List<string>();
            items.Add(MapErpCommunicationErrorCodeToInternalErpCommunicationErrorCode(failureInfo.Code) ?? string.Empty);
            items.Add(failureInfo.Message ?? string.Empty);

            if (items.All(i => i.IsNullOrWhiteSpace()))
                return null;

            return items.SafeJoin(TrnSeparators.ValuesSeparator);
        }

        public static string SafeMapErpCommunicationFailureInfo(FailureInfoV1 failureInfo, ITrnContext context)
        {
            try
            {
                return MapErpCommunicationFailureInfo(failureInfo);
            }
            catch (Exception ex)
            {
                context.Logger.WriteError(ex);
                return null;
            }
        }

        private static string BuildFailureInfoMessage(string fstdMessage, ITrnContext context)
        {
            try
            {
                string message = fstdMessage;

                if (!fstdMessage.IsNullOrEmpty() && fstdMessage.StartsWith("{") && fstdMessage.EndsWith("}"))
                {
                    if (fstdMessage.Contains($"\"{MdmCommandFailureInfoKey.DeviceCommunicationSessionStatistics}\""))
                    {
                        var hesInfo = fstdMessage.TryDeserializeJson<CommandDeviceCommunicationSessionStatisticsHesFailureInfoV1>(context);

                        if (hesInfo != null && !hesInfo.Result.IsNullOrEmpty() && hesInfo.Result != MdmDeviceCommunicationResult.Success.GetDbValue())
                        {
                            if (hesInfo.Result == MdmDeviceCommunicationResult.Failed.GetDbValue())
                            {
                                if (!hesInfo.FailReason.IsNullOrEmpty())
                                {
                                    var failReason = hesInfo.FailReason.TryParseDbValue<MdmDeviceCommunicationFailReason>(context);
                                    message = failReason?.Description ?? failReason?.Value?.ToString() ?? hesInfo.FailReason;
                                }
                            }
                            else if (hesInfo.Result == MdmDeviceCommunicationResult.PartialSuccess.GetDbValue())
                            {
                                string stepsSuccessfullyExecuted = null;
                                string failedStep = null;

                                if (!hesInfo.CompletedSteps.IsNullOrWhiteSpace())
                                {
                                    stepsSuccessfullyExecuted = context.Resources.GetResource("StepsSuccessfullyExecutedMask", context?.User?.GetCultureInfo());
                                    var steps = new List<string>();
                                    var dbSteps = hesInfo.CompletedSteps.SafeSplit(TrnSeparators.ValuesSeparator);
                                    if (!dbSteps.IsNullOrEmpty())
                                        dbSteps.Each(x =>
                                        {
                                            var step = x.TryParseDbValue<HesStrategyStepKind>(context);
                                            steps.Add(step?.Description ?? step?.Value?.ToString() ?? x);
                                        });
                                    stepsSuccessfullyExecuted += steps.SafeJoinNoNulls(",");
                                }

                                if (!hesInfo.LastStep.IsNullOrWhiteSpace())
                                {
                                    failedStep = context.Resources.GetResource("FailedStepMask", context?.User?.GetCultureInfo());
                                    var lastStep = hesInfo.LastStep.TryParseDbValue<HesStrategyStepKind>(context);
                                    failedStep += lastStep?.Description ?? lastStep?.Value?.ToString() ?? hesInfo.LastStep;
                                }

                                message = new string[] { stepsSuccessfullyExecuted, failedStep }.SafeJoinNoNulls($" {TrnSeparators.MessageValuesSeparator} ");
                            }

                        }
                    }
                }

                return message.IfNullOrWhiteSpace(() => fstdMessage);
            }
            catch (Exception ex)
            {
                context.Logger.WriteError(ex);

                return fstdMessage;
            }
        }

        public static FailureInfoV1 MapStandAloneCommandFailureInfo(string fstd, ITrnContext context)
        {
            FailureInfoV1 info = null;

            if (!fstd.IsNullOrWhiteSpace())
            {
                info = new FailureInfoV1();

                try
                {
                    string[] values = fstd.SafeSplit(TrnSeparators.ValuesSeparator);

                    if (values != null)
                    {
                        if (values.Count() > 1)
                        {
                            info.Code = MapInternalErrorCodeToMdmStandAloneCommandErrorCode(values[0]);

                            int separatorIndex = fstd.IndexOf(TrnSeparators.ValuesSeparator);
                            string message = separatorIndex + 1 < fstd.Length ? fstd.Substring(separatorIndex + 1) : null;

                            if (message.IsNullOrEmpty())
                            {
                                info.Message = MdmStandAloneCommandErrorCodeExtensions.GetStandAloneCommandErrorCodeResource(info.Code, context.Resources, context.User.GetCultureInfo());
                            }
                            else
                            {
                                info.Message = BuildFailureInfoMessage(message, context);
                            }
                        }
                        else
                        {
                            string resource = MdmStandAloneCommandErrorCodeExtensions.GetStandAloneCommandErrorCodeResource(values[0], context.Resources, context.User.GetCultureInfo());
                            if (!resource.IsNullOrEmpty())
                            {
                                info.Code = MapInternalErrorCodeToMdmStandAloneCommandErrorCode(fstd);
                                info.Message = resource;
                            }
                            else
                            {
                                info.Code = null;
                                info.Message = BuildFailureInfoMessage(fstd, context);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    context.Logger.WriteError(ex);

                    info.Code = null;
                    info.Message = BuildFailureInfoMessage(fstd, context);
                }
            }

            return info;
        }

        public static M_SCMD_SENT_NOTIFICATION_OUTCOME MapInternalErpRequestNotificationOutcomeV1(string id, InternalErpRequestNotificationOutcomeV1 item, ITrnContext context)
        {
            var key = TrnModelKey.FromId<M_SCMDKEY>(id, context.Encryptor);

            return new M_SCMD_SENT_NOTIFICATION_OUTCOME
            {
                DATCOR = item.ReceivedRawContent,
                DATCS = item.SentRawContent,
                DTCS = item.SentDate,
                FSTC = MapMdmErpRequestNotificationResultToCommandErpCommunicationStatus(item.Result),
                FSTCD = SafeMapErpCommunicationFailureInfo(item.FailureInfo, context),
                Key = key,
            };
        }

        private static MdmCommandErpCommunicationStatus MapMdmErpRequestNotificationResultToCommandErpCommunicationStatus(MdmErpRequestNotificationResult status)
        {
            switch (status)
            {
                case MdmErpRequestNotificationResult.Success:
                    return MdmCommandErpCommunicationStatus.Completed;

                case MdmErpRequestNotificationResult.Failed:
                    return MdmCommandErpCommunicationStatus.Failed;

                default:
                case MdmErpRequestNotificationResult.AttemptFailed:
                case MdmErpRequestNotificationResult.UnableToExecute:
                    return MdmCommandErpCommunicationStatus.InProgress;
            }
        }

        public static List<M_PROCD_SENT_INFO> MapSentWorkOrderCommandInfoV1(IEnumerable<InternalSentCommandInfoV1> dto, ITrnContext context)
        {
            var sentInfoItems = dto.Select(x => MapSentWorkOrderCommandInfoV1(x, context)).Where(x => x != null && x.Key != null && x.Key.IsValid()).ToList();
            return sentInfoItems;
        }

        public static M_PROCD_SENT_INFO MapSentWorkOrderCommandInfoV1(InternalSentCommandInfoV1 dto, ITrnContext context)
        {
            if (TrnModelKey.ExtractCode(dto.Id, context.Encryptor) != M_PROCDKEY.Code)
                return new M_PROCD_SENT_INFO();

            M_PROCD_SENT_INFO item = new M_PROCD_SENT_INFO()
            {
                Key = TrnModelKey.FromId<M_PROCDKEY>(dto.Id, context.Encryptor),
                Fst = dto.Status,
                Hestkt = dto.Ticket,
                Hestktgrp = dto.TicketGroup,
                Fstd = SafeMapFailureInfo(dto.FailureInfo, context),
                Dtrs = dto.RequestDate,
                Datrs = dto.RequestContent.TrySerializeAsJson(context),
                Dtar = dto.ResponseDate,
                Datar = dto.ResponseContent.TrySerializeAsJson(context),
                Dtor = dto.OutcomeDate,
                Dator = dto.OutcomeContent.TrySerializeAsJson(context),
            };

            return item;
        }

        public static List<M_CMD_SENT_INFO> MapSentGenericCommandInfoV1(IEnumerable<InternalSentCommandInfoV1> dto, ITrnContext context)
        {
            var sentInfoItems = dto.Select(x => MapSentGenericCommandInfoV1(x, context)).Where(x => x != null && x.Key != null && x.Key.IsValid()).ToList();
            return sentInfoItems;
        }

        public static M_CMD_SENT_INFO MapSentGenericCommandInfoV1(InternalSentCommandInfoV1 dto, ITrnContext context)
        {
            if (TrnModelKey.ExtractCode(dto.Id, context.Encryptor) != M_CMDKEY.Code)
                return new M_CMD_SENT_INFO();

            M_CMD_SENT_INFO item = new M_CMD_SENT_INFO()
            {
                Key = TrnModelKey.FromId<M_CMDKEY>(dto.Id, context.Encryptor),
                Fst = dto.Status,
                Hestkt = dto.Ticket,
                Hestktgrp = dto.TicketGroup,
                Fstd = SafeMapFailureInfo(dto.FailureInfo, context),
                Dtrs = dto.RequestDate,
                Datrs = dto.RequestContent.TrySerializeAsJson(context),
                Dtar = dto.ResponseDate,
                Datar = dto.ResponseContent.TrySerializeAsJson(context),
                Dtor = dto.OutcomeDate,
                Dator = dto.OutcomeContent.TrySerializeAsJson(context),
            };

            return item;
        }

        public static List<M_PROCD_UNDELIVERED_INFO> MapUndeliveredWorkOrderCommandInfoV1(IEnumerable<InternalUndeliveredCommandInfoV1> dto, ITrnContext context)
        {
            var undeliveredInfoItems = dto.Select(x => MapUndeliveredWorkOrderCommandInfoV1(x, context)).Where(x => x != null && x.Key != null && x.Key.IsValid()).ToList();
            return undeliveredInfoItems;
        }

        public static M_PROCD_UNDELIVERED_INFO MapUndeliveredWorkOrderCommandInfoV1(InternalUndeliveredCommandInfoV1 dto, ITrnContext context)
        {
            if (TrnModelKey.ExtractCode(dto.Id, context.Encryptor) != M_PROCDKEY.Code)
                return new M_PROCD_UNDELIVERED_INFO();

            M_PROCD_UNDELIVERED_INFO item = new M_PROCD_UNDELIVERED_INFO()
            {
                Key = TrnModelKey.FromId<M_PROCDKEY>(dto.Id, context.Encryptor),
                Fstd = SafeMapFailureInfo(dto.FailureInfo, context),
                Dtrs = dto.RequestDate,
                Datrs = dto.RequestContent.TrySerializeAsJson(context),
                Dtar = dto.ResponseDate,
                Datar = dto.ResponseContent.TrySerializeAsJson(context),
            };

            return item;
        }

        public static List<M_CMD_UNDELIVERED_INFO> MapUndeliveredGenericCommandInfoV1(IEnumerable<InternalUndeliveredCommandInfoV1> dto, ITrnContext context)
        {
            var undeliveredInfoItems = dto.Select(x => MapUndeliveredGenericCommandInfoV1(x, context)).Where(x => x != null && x.Key != null && x.Key.IsValid()).ToList();
            return undeliveredInfoItems;
        }

        public static M_CMD_UNDELIVERED_INFO MapUndeliveredGenericCommandInfoV1(InternalUndeliveredCommandInfoV1 dto, ITrnContext context)
        {
            if (TrnModelKey.ExtractCode(dto.Id, context.Encryptor) != M_CMDKEY.Code)
                return new M_CMD_UNDELIVERED_INFO();

            M_CMD_UNDELIVERED_INFO item = new M_CMD_UNDELIVERED_INFO()
            {
                Key = TrnModelKey.FromId<M_CMDKEY>(dto.Id, context.Encryptor),
                Fstd = SafeMapFailureInfo(dto.FailureInfo, context),
                Dtrs = dto.RequestDate,
                Datrs = dto.RequestContent.TrySerializeAsJson(context),
                Dtar = dto.ResponseDate,
                Datar = dto.ResponseContent.TrySerializeAsJson(context),
            };

            return item;
        }

        public static List<M_PROCD_UNDELIVERABLE_INFO> MapUndeliverableWorkOrderCommandInfoV1(IEnumerable<InternalUndeliverableCommandInfoV1> dto, ITrnContext context)
        {
            var undeliveredInfoItems = dto.Select(x => MapUndeliverableWorkOrderCommandInfoV1(x, context)).Where(x => x != null && x.Key != null && x.Key.IsValid()).ToList();
            return undeliveredInfoItems;
        }

        public static M_PROCD_UNDELIVERABLE_INFO MapUndeliverableWorkOrderCommandInfoV1(InternalUndeliverableCommandInfoV1 dto, ITrnContext context)
        {
            if (TrnModelKey.ExtractCode(dto.Id, context.Encryptor) != M_PROCDKEY.Code)
                return new M_PROCD_UNDELIVERABLE_INFO();

            M_PROCD_UNDELIVERABLE_INFO item = new M_PROCD_UNDELIVERABLE_INFO()
            {
                Key = TrnModelKey.FromId<M_PROCDKEY>(dto.Id, context.Encryptor),
                Fstd = SafeMapFailureInfo(dto.FailureInfo, context),
                Dtrs = dto.RequestDate,
                Datrs = dto.RequestContent.TrySerializeAsJson(context),
            };

            return item;
        }

        public static List<M_CMD_UNDELIVERABLE_INFO> MapUndeliverableGenericCommandInfoV1(IEnumerable<InternalUndeliverableCommandInfoV1> dto, ITrnContext context)
        {
            var undeliveredInfoItems = dto.Select(x => MapUndeliverableGenericCommandInfoV1(x, context)).Where(x => x != null && x.Key != null && x.Key.IsValid()).ToList();
            return undeliveredInfoItems;
        }

        public static M_CMD_UNDELIVERABLE_INFO MapUndeliverableGenericCommandInfoV1(InternalUndeliverableCommandInfoV1 dto, ITrnContext context)
        {
            if (TrnModelKey.ExtractCode(dto.Id, context.Encryptor) != M_CMDKEY.Code)
                return new M_CMD_UNDELIVERABLE_INFO();

            M_CMD_UNDELIVERABLE_INFO item = new M_CMD_UNDELIVERABLE_INFO()
            {
                Key = TrnModelKey.FromId<M_CMDKEY>(dto.Id, context.Encryptor),
                Fstd = SafeMapFailureInfo(dto.FailureInfo, context),
                Dtrs = dto.RequestDate,
                Datrs = dto.RequestContent.TrySerializeAsJson(context),
            };

            return item;
        }

        public static M_PROCDADD_PROCESSED_INFO MapInternalProcessedAdditionalCommandInfoV1(InternalProcessedCommandInfoV1 dto, ITrnContext context)
        {
            if (TrnModelKey.ExtractCode(dto.Id, context.Encryptor) != M_PROCDADDKEY.Code)
                return new M_PROCDADD_PROCESSED_INFO();

            var m_procdadd_processed_info = new M_PROCDADD_PROCESSED_INFO()
            {
                Key = TrnModelKey.FromId<M_PROCDADDKEY>(dto.Id, context.Encryptor),
                Fst = dto.Status,
                Dtex = dto.ExecutionDate,
                Fstd = MapFailureInfo(dto.FailureInfo),
            };

            return m_procdadd_processed_info;
        }

        public static List<M_PROCDADD_UNDELIVERABLE_INFO> MapUndeliverableWorkOrderAdditionalCommandInfoV1(IEnumerable<InternalUndeliverableCommandInfoV1> dto, ITrnContext context)
        {
            var undeliveredInfoItems = dto.Select(x => MapUndeliverableWorkOrderAdditionalCommandInfoV1(x, context)).Where(x => x != null && x.Key != null && x.Key.IsValid()).ToList();
            return undeliveredInfoItems;
        }

        public static M_PROCDADD_UNDELIVERABLE_INFO MapUndeliverableWorkOrderAdditionalCommandInfoV1(InternalUndeliverableCommandInfoV1 dto, ITrnContext context)
        {
            if (TrnModelKey.ExtractCode(dto.Id, context.Encryptor) != M_PROCDADDKEY.Code)
                return new M_PROCDADD_UNDELIVERABLE_INFO();

            var item = new M_PROCDADD_UNDELIVERABLE_INFO()
            {
                Key = TrnModelKey.FromId<M_PROCDADDKEY>(dto.Id, context.Encryptor),
                Fstd = SafeMapFailureInfo(dto.FailureInfo, context),
                Dtrs = dto.RequestDate,
                Datrs = dto.RequestContent.TrySerializeAsJson(context),
            };

            return item;
        }

        public static List<M_PROCDADD_SENT_INFO_WITHOUT_RESPONSE> MapSentAdditionalCommandInfoV1(IEnumerable<InternalSentWithoutResponseCommandInfoV1> dto, ITrnContext context)
        {
            var sentInfoItems = dto.Select(x => MapSentAdditionalCommandInfoV1(x, context)).Where(x => x != null && x.Key != null && x.Key.IsValid()).ToList();
            return sentInfoItems;
        }

        public static M_PROCDADD_SENT_INFO_WITHOUT_RESPONSE MapSentAdditionalCommandInfoV1(InternalSentWithoutResponseCommandInfoV1 dto, ITrnContext context)
        {
            if (TrnModelKey.ExtractCode(dto.Id, context.Encryptor) != M_PROCDADDKEY.Code)
                return new M_PROCDADD_SENT_INFO_WITHOUT_RESPONSE();

            var item = new M_PROCDADD_SENT_INFO_WITHOUT_RESPONSE()
            {
                Key = M_PROCDADDKEY.FromId<M_PROCDADDKEY>(dto.Id, context.Encryptor),
                Dtrs = dto.Date,
                Datrs = dto.RawContent,
                Hestkt = dto.Ticket,
                Hestktgrp = dto.TicketGroup
            };

            return item;
        }
    }
}