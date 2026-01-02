using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http.Filters;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Security;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_CAM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_CMD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROCD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROCDADD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_SCMD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands
{
    public class CommandV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, ICommandV1Repository
    {
        public InternalCommandV1 Load(string id)
        {
            try
            {
                InternalCommandV1 item = null;

                string keyCode = TrnModelKey.ExtractCode(id, UnitOfWork.Encryptor);

                switch (keyCode)
                {
                    case M_PROCDKEY.Code:
                        item = LoadWorkOrderCommand(id);
                        break;

                    case M_CMDKEY.Code:
                        {
                            var keySCmd = TrnModelKey.FromId<M_SCMDKEY>(id, UnitOfWork.Encryptor);
                            string scmdId = keySCmd.GetId(UnitOfWork.Encryptor);
                            var iscmd = LoadStandAloneCommand(scmdId);

                            item = iscmd?.HesCommand;
                        }
                        break;
                }

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalCommandV1 LoadWorkOrderCommand(string id, bool recoverySerialNumberIfNeeded = false, bool recoveryDeviceIdIfNeeded = false)
        {
            try
            {
                InternalCommandV1 item = null;

                M_PROCDKEY keyM_Procd = TrnModelKey.FromId<M_PROCDKEY>(id, UnitOfWork.Encryptor);
                M_PROCKEY keyM_Proc = new M_PROCKEY() { IDN = keyM_Procd.IDN, KPROC = keyM_Procd.KPROC };

                M_PROCDEx m_procdEx = M_PROCDDB.LoadForInternalCommand(keyM_Proc, keyM_Procd, UnitOfWork);

                if (m_procdEx != null)
                    item = CommandV1MappingHelper.MapInternalCommandV1(m_procdEx, UnitOfWork.Context, recoverySerialNumberIfNeeded, recoveryDeviceIdIfNeeded);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalCommandHesV1 LoadForInternalCommandHes(string id, bool recoverySerialNumberIfNeeded = false, bool recoveryDeviceIdIfNeeded = false)
        {
            try
            {
                InternalCommandHesV1 item = null;

                M_PROCDKEY keyM_Procd = TrnModelKey.FromId<M_PROCDKEY>(id, UnitOfWork.Encryptor);
                M_PROCKEY keyM_Proc = new M_PROCKEY() { IDN = keyM_Procd.IDN, KPROC = keyM_Procd.KPROC };

                M_PROCDEx m_procdEx = M_PROCDDB.LoadForInternalCommand(keyM_Proc, keyM_Procd, UnitOfWork);

                if (m_procdEx != null)
                    item = CommandV1MappingHelper.MapInternalCommandHesV1(m_procdEx, UnitOfWork.Context, recoverySerialNumberIfNeeded, recoveryDeviceIdIfNeeded);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalCommandV1> SearchForWorkOrder(string workOrderId, TrnSearchSettingsV1 settings, bool recoverySerialNumberIfNeeded = false, bool recoveryDeviceIdIfNeeded = false)
        {
            try
            {
                List<InternalCommandV1> items = new List<InternalCommandV1>();

                M_PROCKEY keyProc = TrnModelKey.FromId<M_PROCKEY>(workOrderId, UnitOfWork.Encryptor);

                List<M_PROCDEx> m_procdExList = M_PROCDDB.SearchForWorkOrder(keyProc, settings.MaxItems, UnitOfWork);

                foreach (M_PROCDEx m_procdEx in m_procdExList)
                    items.Add(CommandV1MappingHelper.MapInternalCommandV1(m_procdEx, UnitOfWork.Context, recoverySerialNumberIfNeeded, recoveryDeviceIdIfNeeded));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalCommandV1> Search(InternalCommandV1Filters filters, TrnSearchSettingsV1 settings, bool recoverySerialNumberIfNeeded = false, bool recoveryDeviceIdIfNeeded = false)
        {
            try
            {
                List<InternalCommandV1> items = new List<InternalCommandV1>();

                TrnModelKeyArrayFilter<M_PROCDKEY> keyProcd = null;
                TrnModelKeyArrayFilter<M_PROCKEY> keyProc = null;
                TrnStringArrayFilter dkey = null;

                if (filters != null)
                {
                    if (filters.Id.IsApplicable())
                        keyProcd = new TrnModelKeyArrayFilter<M_PROCDKEY>(filters.Id, UnitOfWork.Encryptor);

                    if (filters.WorkOrderId.IsApplicable())
                        keyProc = new TrnModelKeyArrayFilter<M_PROCKEY>(filters.WorkOrderId, UnitOfWork.Encryptor);

                    if (filters.Code.IsApplicable())
                    {
                        List<string> internalCodes = new List<string>();
                        foreach (string code in filters.Code.Value)
                            internalCodes.Add(CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(code));

                        dkey = new TrnStringArrayFilter(internalCodes.ToArray()) { Mode = filters.Code.Mode };
                    }
                }

                List<M_PROCDEx> m_procdExList = M_PROCDDB.Search(keyProcd, keyProc, dkey, filters?.Status, filters?.RequestDate, filters?.AnswerDate, filters?.ExecutionDate, filters?.SupplyPointCode, filters?.DeviceSerialNumber, filters?.Service, filters?.HesTicket, filters?.WorkOrderRequestId, null, null, settings.MaxItems, UnitOfWork);

                foreach (M_PROCDEx m_procdEx in m_procdExList)
                    items.Add(CommandV1MappingHelper.MapInternalCommandV1(m_procdEx, UnitOfWork.Context, recoverySerialNumberIfNeeded, recoveryDeviceIdIfNeeded));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalCommandV1> SearchForCommandInfo(CommandV1Constraints constraints, CommandV1Filters filters, TrnSearchSettingsV1 settings, bool recoverySerialNumberIfNeeded = false, bool recoveryDeviceIdIfNeeded = false, bool orderByCreationDate = false)
        {
            try
            {
                List<InternalCommandV1> items = new List<InternalCommandV1>();

                TrnModelKeyArrayFilter<M_PROCKEY> keyM_Proc = null;
                TrnStringFilter requestId = null;
                TrnStringArrayFilter filterCode = null;
                TrnStringArrayFilter filterHesTicket = null;

                if (constraints != null)
                {
                    if (!constraints.WorkOrderId.IsNullOrWhiteSpace())
                        keyM_Proc = new TrnModelKeyArrayFilter<M_PROCKEY>(constraints.WorkOrderId, UnitOfWork.Encryptor);

                    if (!constraints.WorkOrderRequestId.IsNullOrWhiteSpace())
                        requestId = new TrnStringFilter(constraints.WorkOrderRequestId);
                }

                if (filters != null)
                {
                    if (filters.Code.IsApplicable())
                    {
                        string dkey = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(filters.Code.Value);

                        filterCode = new TrnStringArrayFilter(dkey);
                        filterCode.Mode = filters.Code.Mode;
                    }

                    if (filters.HesTicket.IsApplicable())
                    {
                        filterHesTicket = new TrnStringArrayFilter(filters.HesTicket.Value);
                        filterHesTicket.Mode = filters.HesTicket.Mode;
                    }
                }

                List<M_PROCDEx> m_procdExList = M_PROCDDB.Search(null, keyM_Proc, filterCode, filters?.Status, null, null, null, null, null, null, filterHesTicket, requestId, filters?.ProcessingTag, filters?.MarkedForProcessing, settings.MaxItems, UnitOfWork, orderByCreationDate);

                foreach (M_PROCDEx m_procdEx in m_procdExList)
                    items.Add(CommandV1MappingHelper.MapInternalCommandV1(m_procdEx, UnitOfWork.Context, recoverySerialNumberIfNeeded, recoveryDeviceIdIfNeeded));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalCommandHesV1> Search(TrnEnumFilter<MdmWorkOrderExecutionMode> workOrderExecutionMode, TrnEnumArrayFilter<MdmWorkOrderStatus> workOrderStatus, TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus> workOrderExecutionStatus, TrnEnumArrayFilter<MdmCommandStatus> commandStatus, TrnBooleanFilter commandToSent, TrnStringArrayFilter commandCode, TrnSearchSettingsV1 settings, bool recoverySerialNumberIfNeeded = false, bool recoveryDeviceIdIfNeeded = false)
        {
            try
            {
                List<InternalCommandHesV1> items = new List<InternalCommandHesV1>();

                NormalizeCommandCodeFilter(commandCode);

                List<M_PROCDEx> m_procdExList = M_PROCDDB.SearchForInternalCommandHes(null, workOrderExecutionMode, workOrderStatus, workOrderExecutionStatus, commandStatus, commandToSent, commandCode, settings.MaxItems, UnitOfWork);

                foreach (M_PROCDEx m_procdEx in m_procdExList)
                    items.Add(CommandV1MappingHelper.MapInternalCommandHesV1(m_procdEx, UnitOfWork.Context, recoverySerialNumberIfNeeded, recoveryDeviceIdIfNeeded));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalCommandHesV1> MarkWorkOrderCommandsToSend(string marker, MdmHesPluginKind pluginKind, TrnStringArrayFilter commandCode, TrnStringArrayFilter workOrderCode, TrnStringFilter massiveWorkOrderId, TrnBooleanFilter isMassiveWorkOrder, bool loadExtendedWorkOrderdata, int maxItems, string companyInternalId = null)
        {
            try
            {
                if (marker.IsNullOrEmpty())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Marker);

                var items = new List<InternalCommandHesV1>();

                NormalizeCommandCodeFilter(commandCode);

                var camkey = new TrnModelKeyArrayFilter<M_CAMKEY>(massiveWorkOrderId, UnitOfWork.Encryptor);

                TrnEnumArrayFilter<MdmInternalWorkOrderCode> iwoCode = workOrderCode.ConvertToInternalWorkOrderCode();

                var m_procdExList = M_PROCDDB.MarkToSend(marker, pluginKind, commandCode, iwoCode, camkey, isMassiveWorkOrder, loadExtendedWorkOrderdata, maxItems, UnitOfWork, companyInternalId);

                foreach (M_PROCDEx m_procdEx in m_procdExList)
                {
                    items.Add(CommandV1MappingHelper.MapInternalCommandHesV1(m_procdEx, UnitOfWork.Context));
                }
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalCommandV1 Update(InternalCommandV1 dto)
        {
            try
            {
                M_PROCD mprocd = CommandV1MappingHelper.MapInternalCommandV1(dto, UnitOfWork.Context);

                if (mprocd.IsValid())
                    mprocd = M_PROCDDB.Update(mprocd, UnitOfWork);
                else
                    mprocd = null;

                if (mprocd == null)
                {
                    // Task#31356: if M_PROCD Update returns a different number of rows from expected, try update on M_CMD table 
                    M_CMD mcmd = CommandV1MappingHelper.MapGenericInternalCommandV1(dto, UnitOfWork.Context);

                    mcmd = M_CMDDB.Update(mcmd, UnitOfWork);

                    if (mcmd == null)
                        return null;
                }

                return dto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalCommandV1 Create(InternalCommandV1 dto)
        {
            try
            {
                M_PROCD mprocd = CommandV1MappingHelper.MapInternalCommandV1(dto, UnitOfWork.Context);

                mprocd = M_PROCDDB.Create(mprocd, UnitOfWork);

                var dtoCreated = dto;
                dtoCreated.Id = mprocd.GetId(UnitOfWork.Encryptor);
                dtoCreated.CleanId = mprocd.GetId(TrnUnsecureClearTextEncryptor.Instance);

                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalCommandV1 Create(InternalCommandV1 dto, MdmCommandSource source)
        {
            if (source == MdmCommandSource.WorkOrder)
                return Create(dto);

            try
            {
                M_CMD mcmd = CommandV1MappingHelper.MapGenericInternalCommandV1(dto, UnitOfWork.Context);

                mcmd = M_CMDDB.Create(mcmd, UnitOfWork);

                var dtoCreated = dto;
                dtoCreated.Id = mcmd.GetId(UnitOfWork.Encryptor);
                dtoCreated.CleanId = mcmd.GetId(TrnUnsecureClearTextEncryptor.Instance);

                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int BulkCreate(List<InternalCommandV1> commands)
        {
            try
            {
                List<M_PROCD> items = new List<M_PROCD>();

                foreach (var command in commands)
                {
                    M_PROCD mprocd = CommandV1MappingHelper.MapInternalCommandV1(command, UnitOfWork.Context);
                    items.Add(mprocd);
                }

                var affectedItems = M_PROCDDB.BulkCreate(items, UnitOfWork);

                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UpdateCommandsForExpiredWorkOrder(string workOrderId, CommandFailureInfoV1 failureInfo)
        {
            try
            {
                M_PROCKEY keyMProc = TrnModelKey.FromId<M_PROCKEY>(workOrderId, UnitOfWork.Encryptor);
                string fstd = CommandV1MappingHelper.SafeMapFailureInfo(failureInfo, UnitOfWork.Context);

                int affectedRows = M_PROCDDB.UpdateStatusToFailedIfAllowed(keyMProc, fstd, UnitOfWork);
                return affectedRows;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalCommandV1> Mark(string marker, TrnStringArrayFilter workOrderCode, TrnEnumArrayFilter<MdmWorkOrderStatus> workOrderStatus, MdmCommandStatus commandStatus, TrnStringArrayFilter commandCode, TrnStringArrayFilter erpCode, TrnEnumFilter<MdmWorkOrderExecutionMode> executionMode, TrnSearchSettingsV1 settings, bool recoverySerialNumberIfNeeded = false, bool recoveryDeviceIdIfNeeded = false)
        {
            try
            {
                NormalizeCommandCodeFilter(commandCode);

                List<InternalCommandV1> items = new List<InternalCommandV1>();

                TrnEnumArrayFilter<MdmInternalWorkOrderCode> filterWorkOrderCode = workOrderCode.ConvertToInternalWorkOrderCode();

                List<M_PROCDEx> procdExItems = M_PROCDDB.Mark(marker, filterWorkOrderCode, workOrderStatus, commandStatus, commandCode, erpCode, executionMode, settings.MaxItems, UnitOfWork);

                foreach (M_PROCDEx procdEx in procdExItems)
                    items.Add(CommandV1MappingHelper.MapInternalCommandV1(procdEx, UnitOfWork.Context, recoverySerialNumberIfNeeded, recoveryDeviceIdIfNeeded));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        /// <summary>
        /// Remove processing mark. Do not calling Update and do not re-load item from DataBase to be as fast as possible
        /// </summary>
        /// <returns>Number of affected items</returns>
        public int UnmarkWorkOrderCommands(List<string> markers)
        {
            try
            {
                int affectedItems = UnmarkItems(markers, M_PROCDDB.Unmark);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int Unmark(MdmCommandSource commandSource, List<string> markers)
        {
            switch (commandSource)
            {
                case MdmCommandSource.WorkOrder:
                    return UnmarkWorkOrderCommands(markers);

                default:
                    return UnmarkGenericCommands(markers);
            }
        }


        public int UnmarkWorkOrderCommandsForCleanup(string cleanupMarker)
        {
            try
            {
                int affectedItems = M_PROCDDB.UnmarkForCleanup(cleanupMarker, UnitOfWork);

                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UnmarkWorkOrderAdditionalCommandsForCleanup(string cleanupMarker)
        {
            try
            {
                int affectedItems = M_PROCDADDDB.UnmarkForCleanup(cleanupMarker, UnitOfWork);

                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UpdateAnswerReceivedInfoFromHes(string ticket, bool isAccepted, DateTime? answerReceivedDate, string answerRawContent, DateTime? sentRequestDate, string sentRawContent, CommandFailureInfoV1 failureInfo)
        {
            try
            {
                var commandStatus = isAccepted ? MdmCommandStatus.Pending : MdmCommandStatus.Failed;
                var stringCommandFailure = CommandV1MappingHelper.SafeMapFailureInfo(failureInfo, UnitOfWork.Context);
                var affectedItems = M_PROCDDB.UpdateAnswerReceivedByTicket(ticket, commandStatus, answerReceivedDate, answerRawContent, sentRequestDate, sentRawContent, stringCommandFailure, UnitOfWork);

                if (affectedItems <= 0)
                {
                    affectedItems = M_CMDDB.UpdateAnswerReceivedByTicket(ticket, commandStatus, answerReceivedDate, answerRawContent, sentRequestDate, sentRawContent, stringCommandFailure, UnitOfWork);
                }

                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UpdateAnswerSentInfoToHes(string commandId, DateTime? answerSentDate, string answerRawContent)
        {
            try
            {
                M_PROCDKEY key = TrnModelKey.FromId<M_PROCDKEY>(commandId, UnitOfWork.Encryptor);

                var affectedItems = M_PROCDDB.UpdateAnswerSentInfoToHes(key, answerSentDate, answerRawContent, UnitOfWork);

                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UpdateOutcomeReceivedInfoFromHes(string ticket, DateTime outcomeDate, CommandOutcomeContentV1 outcomeContent)
        {
            try
            {
                var stringOutcome = CommandV1MappingHelper.MapCommandOutcomeContentV1(outcomeContent, UnitOfWork.Context);

                var affectedItems = M_PROCDDB.UpdateOutcomeReceivedByTicket(ticket, outcomeDate, stringOutcome, UnitOfWork);

                // Task#31356: if M_PROCD Update returns a different number of rows from expected, try update on M_CMD table 
                if (affectedItems <= 0)
                {
                    affectedItems = M_CMDDB.UpdateOutcomeReceivedByTicket(ticket, outcomeDate, stringOutcome, UnitOfWork);
                }

                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UpdateGenericCommandOutcomeReceivedInfoFromHes(string ticket, TrnStringArrayFilter allowedCommandCodes, DateTime outcomeDate, CommandOutcomeContentV1 outcomeContent)
        {
            try
            {
                NormalizeCommandCodeFilter(allowedCommandCodes);

                var stringOutcome = CommandV1MappingHelper.MapCommandOutcomeContentV1(outcomeContent, UnitOfWork.Context);

                var affectedItems = M_CMDDB.UpdateOutcomeReceivedByTicket(ticket, outcomeDate, stringOutcome, UnitOfWork, allowedCommandCodes);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UpdateOutcomeReceivedInfoIfAllowed(string id, DateTime outcomeDate, CommandOutcomeContentV1 outcomeContent)
        {
            try
            {
                M_PROCDKEY key = TrnModelKey.FromId<M_PROCDKEY>(id, UnitOfWork.Encryptor);

                var stringOutcome = CommandV1MappingHelper.MapCommandOutcomeContentV1(outcomeContent, UnitOfWork.Context);

                var affectedItems = M_PROCDDB.UpdateOutcomeReceivedIfAllowed(key, outcomeDate, stringOutcome, UnitOfWork);

                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int BulkUpdateForProcessedCommandsIfAllowed(List<InternalProcessedCommandInfoV1> processedCommandsInfo)
        {
            try
            {
                int affectedItems = 0;

                if (!processedCommandsInfo.IsNullOrEmpty())
                {
                    var items = CommandV1MappingHelper.MapInternalProcessedCommandInfoV1(processedCommandsInfo, UnitOfWork.Context);

                    affectedItems = M_PROCDDB.BulkUpdateForProcessedItemsIfAllowed(items, UnitOfWork);
                }

                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UpdateForProcessedCommandIfAllowed(InternalProcessedCommandInfoV1 processedCommandInfo)
        {
            try
            {
                int affectedItems;

                string keyCode = TrnModelKey.ExtractCode(processedCommandInfo.Id, UnitOfWork.Encryptor);

                if (keyCode == M_CMDKEY.Code)
                {
                    var item = CommandV1MappingHelper.MapInternalProcessedWorkForceOrderCommandInfoV1(processedCommandInfo, UnitOfWork.Context);

                    var items = new List<M_CMD_PROCESSED_INFO>();
                    items.Add(item);

                    affectedItems = M_CMDDB.BulkUpdateForProcessedItemsIfAllowed(items, UnitOfWork);
                }
                else
                {
                    var item = CommandV1MappingHelper.MapInternalProcessedCommandInfoV1(processedCommandInfo, UnitOfWork.Context);

                    var items = new List<M_PROCD_PROCESSED_INFO>();
                    items.Add(item);

                    affectedItems = M_PROCDDB.BulkUpdateForProcessedItemsIfAllowed(items, UnitOfWork);
                }

                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UpdateForProcessedAdditionalCommandIfAllowed(InternalProcessedCommandInfoV1 processedCommandInfo)
        {
            try
            {
                int affectedItems;

                var item = CommandV1MappingHelper.MapInternalProcessedAdditionalCommandInfoV1(processedCommandInfo, UnitOfWork.Context);

                var items = new List<M_PROCDADD_PROCESSED_INFO>
                {
                    item
                };

                affectedItems = M_PROCDADDDB.BulkUpdateForProcessedItemsIfAllowed(items, UnitOfWork);


                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int BulkUpdateForSentCommandsIfAllowed(List<InternalSentWithoutResponseCommandInfoV1> sentCommandsInfo, bool cleanMarker = true)
        {
            try
            {
                int affectedItems = 0;

                if (!sentCommandsInfo.IsNullOrEmpty())
                {
                    var procdInfo = new List<InternalSentWithoutResponseCommandInfoV1>();
                    var cmdInfo = new List<InternalSentWithoutResponseCommandInfoV1>();
                    var procdaddInfo = new List<InternalSentWithoutResponseCommandInfoV1>();

                    foreach (var sentInfo in sentCommandsInfo)
                    {
                        var keyCode = TrnModelKey.ExtractCode(sentInfo.Id, UnitOfWork.Encryptor);

                        switch (keyCode)
                        {
                            case M_PROCDKEY.Code:
                                procdInfo.Add(sentInfo);
                                break;

                            case M_CMDKEY.Code:
                                cmdInfo.Add(sentInfo);
                                break;

                            case M_PROCDADDKEY.Code:
                                procdaddInfo.Add(sentInfo);
                                break;

                            default:
                                continue;
                        }

                    }

                    if (!procdInfo.IsNullOrEmpty())
                    {
                        var procdItems = CommandV1MappingHelper.MapSentCommandInfoV1(procdInfo, UnitOfWork.Context);

                        affectedItems += M_PROCDDB.BulkUpdateForSentItemsIfAllowed(procdItems, cleanMarker, UnitOfWork);
                    }

                    if (!cmdInfo.IsNullOrEmpty())
                    {
                        var cmdItems = CommandV1MappingHelper.MapSentGenericCommandInfoV1(cmdInfo, UnitOfWork.Context);

                        affectedItems += M_CMDDB.BulkUpdateForSentItemsIfAllowed(cmdItems, cleanMarker, UnitOfWork);
                    }

                    if (!procdaddInfo.IsNullOrEmpty())
                    {
                        var procdaddItems = CommandV1MappingHelper.MapSentAdditionalCommandInfoV1(procdaddInfo, UnitOfWork.Context);

                        affectedItems += M_PROCDADDDB.BulkUpdateForSentItemsIfAllowed(procdaddItems, cleanMarker, UnitOfWork);
                    }
                }

                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int BulkUpdateForRejectedCommandsIfAllowed(List<InternalRejectedCommandInfoV1> rejectedCommandsInfo, bool cleanMarker = false)
        {
            try
            {
                int affectedItems = 0;

                if (!rejectedCommandsInfo.IsNullOrEmpty())
                {
                    affectedItems = BulkUpdateForRejectedWorkOrderCommandsIfAllowed(rejectedCommandsInfo, cleanMarker);

                    if (affectedItems != rejectedCommandsInfo.Count)
                    {
                        affectedItems += BulkUpdateForRejectedGenericCommandsIfAllowed(rejectedCommandsInfo, cleanMarker);
                    }
                }

                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }

        }

        private int BulkUpdateForRejectedWorkOrderCommandsIfAllowed(List<InternalRejectedCommandInfoV1> commandsInfo, bool cleanMarker = false)
        {
            try
            {
                int totalAffectedItems = 0;

                if (!commandsInfo.IsNullOrEmpty())
                {
                    var partitions = commandsInfo.Partition(M_PROCDDB.BulkUpdateForRejectedCommandMaxItems);
                    foreach (var partition in partitions)
                    {
                        var partitionList = partition.ToList();

                        var items = CommandV1MappingHelper.MapRejectedCommandInfoV1(partitionList, UnitOfWork.Context);

                        totalAffectedItems += M_PROCDDB.BulkUpdateForRejectedItemsIfAllowed(items, cleanMarker, UnitOfWork);
                    }
                }

                return totalAffectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private int BulkUpdateForRejectedGenericCommandsIfAllowed(List<InternalRejectedCommandInfoV1> commandsInfo, bool cleanMarker = false)
        {
            try
            {
                int totalAffectedItems = 0;

                if (!commandsInfo.IsNullOrEmpty())
                {
                    var partitions = commandsInfo.Partition(M_CMDDB.BulkUpdateForRejectedCommandMaxItems);
                    foreach (var partition in partitions)
                    {
                        var partitionList = partition.ToList();

                        var items = CommandV1MappingHelper.MapRejectedWorkForceOrderCommandInfoV1(partitionList, UnitOfWork.Context);

                        totalAffectedItems += M_CMDDB.BulkUpdateForRejectedItemsIfAllowed(items, cleanMarker, UnitOfWork);
                    }
                }

                return totalAffectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }


        public int BulkUpdateForAcceptedCommandsIfAllowed(List<InternalAcceptedCommandInfoV1> acceptedCommandsInfo)
        {
            try
            {
                int affectedItems = 0;

                if (!acceptedCommandsInfo.IsNullOrEmpty())
                {
                    var items = CommandV1MappingHelper.MapAcceptedCommandInfoV1(acceptedCommandsInfo, UnitOfWork.Context);

                    affectedItems = M_PROCDDB.BulkUpdateForAcceptedItemsIfAllowed(items, UnitOfWork);
                }

                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UpdateForRejectedCommandsIfAllowed(string hestkt, string hestktgrp, CommandFailureInfoV1 failureInfo, DateTime? dtar, string datar)
        {
            try
            {
                var fstd = CommandV1MappingHelper.SafeMapFailureInfo(failureInfo, UnitOfWork.Context);

                var affectedItems = M_PROCDDB.UpdateForNotAcceptedItemsIfAllowed(hestkt, hestktgrp, fstd, dtar, datar, UnitOfWork);

                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UpdateDeviceInfo(string id, string deviceId)
        {
            try
            {
                M_PROCDKEY key = TrnModelKey.FromId<M_PROCDKEY>(id, UnitOfWork.Encryptor);

                MSEKEY keyMse = TrnModelKey.FromId<MSEKEY>(deviceId, UnitOfWork.Encryptor);

                var affectedItems = M_PROCDDB.UpdateDeviceInfo(key, keyMse?.KSE, UnitOfWork);

                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UpdateAdditionalDeviceInfo(string id, string additionalDeviceId)
        {
            try
            {
                M_PROCDKEY key = TrnModelKey.FromId<M_PROCDKEY>(id, UnitOfWork.Encryptor);

                MSEKEY keyMse = TrnModelKey.FromId<MSEKEY>(additionalDeviceId, UnitOfWork.Encryptor);

                var affectedItems = M_PROCDDB.UpdateAdditionalDeviceInfo(key, keyMse?.KSE, UnitOfWork);

                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int ForceUpdateOutcomeReceivedInfo(string id, DateTime outcomeDate, CommandOutcomeContentV1 outcomeContent)
        {
            try
            {
                M_PROCDKEY key = TrnModelKey.FromId<M_PROCDKEY>(id, UnitOfWork.Encryptor);

                var stringOutcome = CommandV1MappingHelper.MapCommandOutcomeContentV1(outcomeContent, UnitOfWork.Context);

                var affectedItems = M_PROCDDB.ForceUpdateOutcomeReceived(key, outcomeDate, stringOutcome, UnitOfWork);

                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalCommandV1> SearchForWorkForceOrder(string workForceOrderId, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<InternalCommandV1> items = new List<InternalCommandV1>();

                var cmdKey = CommandV1MappingHelper.MapWorkForceOrderId(workForceOrderId, null, UnitOfWork.Context);

                List<M_CMDEx> m_cmdExList = M_CMDDB.SearchForWorkOrder(cmdKey.IDN, cmdKey.KCMD, cmdKey.TSRC, settings.MaxItems, UnitOfWork);

                foreach (M_CMDEx m_cmdEx in m_cmdExList)
                    items.Add(CommandV1MappingHelper.MapInternalCommandHesV1(m_cmdEx, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalCommandHesV1> SearchForWorkForceOrder(TrnEnumArrayFilter<MdmWorkForceOrderStatus> workForceOrderStatus, TrnEnumArrayFilter<MdmCommandStatus> commandStatus, TrnBooleanFilter commandToSent, TrnStringArrayFilter commandCode, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<InternalCommandHesV1> items = new List<InternalCommandHesV1>();

                NormalizeCommandCodeFilter(commandCode);

                List<M_CMDEx> m_cmdExList = M_CMDDB.SearchForInternalCommandHesFromWorkForce(null, workForceOrderStatus, commandStatus, commandToSent, commandCode, settings.MaxItems, UnitOfWork);

                foreach (M_CMDEx m_cmdEx in m_cmdExList)
                    items.Add(CommandV1MappingHelper.MapInternalCommandHesV1(m_cmdEx, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
        public List<InternalCommandHesV1> MarkWorkForceOrderCommandsToSend(string marker, int maxItems)
        {
            try
            {
                if (marker.IsNullOrEmpty())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Marker);

                List<InternalCommandHesV1> items = new List<InternalCommandHesV1>();

                List<M_CMDEx> m_cmdExList = M_CMDDB.MarkWorkForceOrderCommandToSend(marker, maxItems, UnitOfWork);

                foreach (M_CMDEx m_cmdEx in m_cmdExList)
                    items.Add(CommandV1MappingHelper.MapInternalCommandHesV1(m_cmdEx, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }


        private void NormalizeCommandCodeFilter(TrnStringArrayFilter commandCode)
        {
            if (commandCode.IsApplicable())
            {
                List<string> values = commandCode.Value;
                commandCode.Value = new List<string>();
                foreach (string value in values)
                {
                    commandCode.Value.Add(CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(value));
                }
            }
        }

        public int UnmarkGenericCommands(List<string> markers)
        {
            try
            {
                int affectedItems = UnmarkItems(markers, M_CMDDB.Unmark);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UnmarkGenericCommandsForCleanup(string cleanupMarker)
        {
            try
            {
                int affectedItems = M_CMDDB.UnmarkForCleanup(cleanupMarker, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private TrnStringArrayFilter BuildCommandCodeFilter(TrnStringArrayFilter externalCommandCodeFilter)
        {
            if (externalCommandCodeFilter.IsApplicable())
            {
                var mode = externalCommandCodeFilter.Mode;
                var internalCommandCodes = new List<string>();
                externalCommandCodeFilter.Value.ForEach(x =>
                {
                    internalCommandCodes.Add(CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(x));
                });

                externalCommandCodeFilter = new TrnStringArrayFilter(internalCommandCodes.ToArray()) { Mode = mode };
            }

            return externalCommandCodeFilter;
        }

        public int MarkStandAloneCommands(string marker, MarkStandAloneCommandV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                if (marker.IsNullOrEmpty())
                    throw new TrnWrongParameterException();

                filters = filters ?? new MarkStandAloneCommandV1Filters();
                settings = settings ?? new TrnSearchSettingsV1();

                var commandCodeFilters = BuildCommandCodeFilter(filters.Code);

                int affectedItems = M_SCMDDB.Mark(marker, filters.Status, commandCodeFilters, null, null, settings.MaxItems, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalStandAloneCommandV1 LoadStandAloneCommand(string id)
        {
            try
            {
                M_SCMDKEY keyScmd = TrnModelKey.FromId<M_SCMDKEY>(id, UnitOfWork.Encryptor);

                var item = LoadStandAloneCommand(keyScmd);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private InternalStandAloneCommandV1 LoadStandAloneCommand(M_SCMDKEY key)
        {
            InternalStandAloneCommandV1 item = null;

            var m_scmd = M_SCMDDB.LoadForExtended(key, UnitOfWork);

            if (m_scmd != null)
                item = CommandV1MappingHelper.MapInternalStandAloneCommandV1(m_scmd, UnitOfWork.Context);

            return item;
        }

        public InternalStandAloneCommandV1 LoadStandAloneCommandByHesCommandId(string hesCommandId)
        {
            try
            {
                var keyCmd = TrnModelKey.FromId<M_CMDKEY>(hesCommandId, UnitOfWork.Encryptor);
                var keyScmd = new M_SCMDKEY { IDN = keyCmd.IDN, KSCMD = keyCmd.KCMD };

                var iscmd = LoadStandAloneCommand(keyScmd);

                return iscmd;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalStandAloneCommandV1> SearchStandAloneCommands(InternalStandAloneCommandV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                filters = filters ?? new InternalStandAloneCommandV1Filters();

                var items = new List<InternalStandAloneCommandV1>();

                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);
                var codeFilter = BuildCommandCodeFilter(filters.Code);

                var scmdExItems = M_SCMDDB.SearchForExtended(false, null, keySinfo, filters.Status, codeFilter, filters.RequestId, filters.ExternalId, filters.Service, filters.TargetExternalId, filters.SupplyPointCode, filters.StartDate, filters.ErpCode, filters.ProcessingMarker, settings.MaxItems, UnitOfWork);

                foreach (M_SCMDEx scmdEx in scmdExItems)
                {
                    items.Add(CommandV1MappingHelper.MapInternalStandAloneCommandV1(scmdEx, UnitOfWork.Context));
                }

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalStandAloneCommandV1 Create(InternalStandAloneCommandV1 dto)
        {
            try
            {
                M_SCMD mscmd = CommandV1MappingHelper.MapInternalStandAloneCommandV1(dto, UnitOfWork.Context);

                mscmd = M_SCMDDB.Create(mscmd, UnitOfWork);

                var dtoCreated = LoadStandAloneCommand(mscmd.GetId(UnitOfWork.Encryptor));

                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalStandAloneCommandV1> SearchForWebStandAloneCommands(StandAloneCommandV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                filters = filters ?? new StandAloneCommandV1Filters();

                var items = new List<InternalStandAloneCommandV1>();

                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);
                var codeFilter = BuildCommandCodeFilter(filters.Code);

                var scmdExItems = M_SCMDDB.SearchForExtended(true, null, keySinfo, filters.Status, codeFilter, filters.RequestId, filters.ExternalId, filters.Service, filters.TargetExternalId, filters.SupplyPointCode, filters.StartDate, filters.ErpCode, null, settings.MaxItems, UnitOfWork);

                foreach (M_SCMDEx scmdEx in scmdExItems)
                {
                    items.Add(CommandV1MappingHelper.MapInternalStandAloneCommandV1(scmdEx, UnitOfWork.Context));
                }

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UnmarkStandAloneCommandsForCleanup(string cleanupMarker)
        {
            try
            {
                int affectedItems = M_SCMDDB.UnmarkForCleanup(cleanupMarker, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalStandAloneCommandV1> MarkStandAloneCommandsForProcessing(string marker, MarkForProcessingStandAloneCommandV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                filters = filters ?? new MarkForProcessingStandAloneCommandV1Filters();

                var codeFilter = BuildCommandCodeFilter(filters.Code);

                var items = new List<InternalStandAloneCommandV1>();

                if (!filters.LoadHesCommandInfo)
                {
                    var scmdItems = M_SCMDDB.MarkForProcessing(marker, filters.Status, codeFilter, filters.ErpCode, filters.ErpCommunicationStatus, settings.MaxItems, UnitOfWork);
                    foreach (var scmd in scmdItems)
                        items.Add(CommandV1MappingHelper.MapInternalStandAloneCommandV1(scmd, UnitOfWork.Context));
                }
                else
                {
                    int affectedItems = M_SCMDDB.Mark(marker, filters.Status, codeFilter, filters.ErpCode, filters.ErpCommunicationStatus, settings.MaxItems, UnitOfWork);
                    if (affectedItems > 0)
                    {
                        var scmdExItems = M_SCMDDB.SearchForExtended(false, null, null, null, null, null, null, null, null, null, null, null, new TrnStringFilter(marker), settings.MaxItems, UnitOfWork);
                        foreach (var scmdEx in scmdExItems)
                            items.Add(CommandV1MappingHelper.MapInternalStandAloneCommandV1(scmdEx, UnitOfWork.Context));
                    }
                }

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UnmarkStandAloneCommands(List<string> markers)
        {
            try
            {
                int affectedItems = UnmarkItems(markers, M_SCMDDB.Unmark);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UpdateStandAloneCommandStatusInfo(string id, MdmStandAloneCommandStatus status, FailureInfoV1 failureInfo, string operatorDescription)
        {
            try
            {
                var key = TrnModelKey.FromId<M_SCMDKEY>(id, UnitOfWork.Encryptor);

                string fstd = CommandV1MappingHelper.SafeMapFailureInfo(new CommandFailureInfoV1(failureInfo), UnitOfWork.Context);

                var affectedItems = M_SCMDDB.UpdateStatusInfo(key, status, fstd, operatorDescription, DateTime.Now, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalCommandHesV1> SearchForStandAloneCommands(TrnEnumArrayFilter<MdmStandAloneCommandStatus> standAloneCommandStatus, TrnEnumArrayFilter<MdmCommandStatus> commandStatus, TrnBooleanFilter commandToSent, TrnStringArrayFilter commandCode, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<InternalCommandHesV1> items = new List<InternalCommandHesV1>();

                NormalizeCommandCodeFilter(commandCode);

                List<M_CMDEx> m_cmdExList = M_CMDDB.SearchForInternalCommandHesFromStandAlone(standAloneCommandStatus, commandStatus, commandToSent, commandCode, settings.MaxItems, UnitOfWork);

                foreach (M_CMDEx m_cmdEx in m_cmdExList)
                    items.Add(CommandV1MappingHelper.MapInternalCommandHesV1(m_cmdEx, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalCommandHesV1> MarkStandAloneCommandsToSend(string marker, MdmHesPluginKind pluginKind, TrnStringArrayFilter commandCode, int maxItems, string companyInternalId = null)
        {
            try
            {
                if (marker.IsNullOrEmpty())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Marker);

                var items = new List<InternalCommandHesV1>();

                NormalizeCommandCodeFilter(commandCode);

                var m_cmdExList = M_CMDDB.MarkToSend(marker, pluginKind, commandCode, maxItems, UnitOfWork, companyInternalId);

                foreach (M_CMDEx m_cmdEx in m_cmdExList)
                    items.Add(CommandV1MappingHelper.MapInternalCommandHesV1(m_cmdEx, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalCommandV1> MarkGenericCommandsForProcessing(string marker, MarkForProcessingCommandV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                filters = filters ?? new MarkForProcessingCommandV1Filters();

                var codeFilter = BuildCommandCodeFilter(filters.Code);

                var items = new List<InternalCommandV1>();

                var cmdItems = M_CMDDB.MarkForProcessing(marker, filters.Status, filters.Source, codeFilter, settings.MaxItems, UnitOfWork);

                foreach (var cmd in cmdItems)
                    items.Add(CommandV1MappingHelper.MapGenericInternalCommandV1(cmd, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int MassiveUpdateForPendingStandAloneCommands(int maxItems)
        {
            try
            {
                int affectedItems = M_SCMDDB.MassiveUpdateForPendingItems(maxItems, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int MassiveUpdateForEndedStandAloneCommands(int maxItems)
        {
            try
            {
                int affectedItems = M_SCMDDB.MassiveUpdateForEndedItems(maxItems, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int MassiveUpdateForExpiredStandAloneCommands(int maxItems)
        {
            try
            {
                int affectedItems = M_SCMDDB.MassiveUpdateForExpiredItems(maxItems, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int MassiveDeviceIdValidationForStandAloneCommands(string marker, MdmStandAloneCommandStatus expectedNextStatus, TrnStringArrayFilter commandCode)
        {
            try
            {
                if (marker.IsNullOrWhiteSpace())
                    throw new TrnDataInvalidKeyException(UnitOfWork.Resources, MdmProperty.Marker);

                var dkeyFilter = BuildCommandCodeFilter(commandCode);

                int affectedItems = 0;

                if (dkeyFilter.IsApplicable())
                    affectedItems = M_SCMDDB.MassiveValidationForNewItems(marker, expectedNextStatus, true, true, false, false, dkeyFilter, UnitOfWork);

                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int MassiveSupplyPointIdValidationForStandAloneCommands(string marker, MdmStandAloneCommandStatus expectedNextStatus, TrnStringArrayFilter commandCode)
        {
            try
            {
                if (marker.IsNullOrWhiteSpace())
                    throw new TrnDataInvalidKeyException(UnitOfWork.Resources, MdmProperty.Marker);

                var dkeyFilter = BuildCommandCodeFilter(commandCode);

                int affectedItems = 0;

                if (dkeyFilter.IsApplicable())
                    affectedItems = M_SCMDDB.MassiveValidationForNewItems(marker, expectedNextStatus, false, false, true, true, dkeyFilter, UnitOfWork);

                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int MassiveTargetIdSupplyPointIdValidationForStandAloneCommands(string marker, MdmStandAloneCommandStatus expectedNextStatus, TrnStringArrayFilter commandCode)
        {
            try
            {
                if (marker.IsNullOrWhiteSpace())
                    throw new TrnDataInvalidKeyException(UnitOfWork.Resources, MdmProperty.Marker);

                var dkeyFilter = BuildCommandCodeFilter(commandCode);

                int affectedItems = 0;

                if (dkeyFilter.IsApplicable())
                    affectedItems = M_SCMDDB.MassiveValidationForNewItems(marker, expectedNextStatus, true, true, true, true, dkeyFilter, UnitOfWork);

                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UpdateStandAloneCommandErpCommunicationStatusInfo(string id, InternalErpRequestNotificationOutcomeV1 outcome)
        {
            try
            {
                var item = CommandV1MappingHelper.MapInternalErpRequestNotificationOutcomeV1(id, outcome, UnitOfWork.Context);

                var affectedItems = M_SCMDDB.UpdateErpCommunicationInfo(item, UnitOfWork);

                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalCommandV1 UpdateGenericCommand(InternalCommandV1 dto)
        {
            try
            {
                M_CMD mcmd = CommandV1MappingHelper.MapGenericInternalCommandV1(dto, UnitOfWork.Context);
                mcmd = M_CMDDB.Update(mcmd, UnitOfWork);

                return mcmd != null ? dto : null;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int MassiveSecondLevelValidationForClockSynchronizationStandAloneCommand(string marker, MdmStandAloneCommandStatus expectedNextStatus)
        {
            try
            {
                if (marker.IsNullOrWhiteSpace())
                    throw new TrnDataInvalidKeyException(UnitOfWork.Resources, MdmProperty.Marker);

                int affectedItems = M_SCMDDB.MassiveSecondLevelValidationForClockSynchronizationCommand(marker, expectedNextStatus, UnitOfWork);

                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }


        private int BulkUpdateForSentWorkOrderCommandsIfAllowed(List<InternalSentCommandInfoV1> commandsInfo, bool cleanMarker = true)
        {
            try
            {
                int totalAffectedItems = 0;

                if (!commandsInfo.IsNullOrEmpty())
                {
                    var partitions = commandsInfo.Partition(M_PROCDDB.BulkUpdateForSentCommandMaxItems);
                    foreach (var partition in partitions)
                    {
                        var partitionList = partition.ToList();

                        var mprocdItems = CommandV1MappingHelper.MapSentWorkOrderCommandInfoV1(partitionList, UnitOfWork.Context);

                        totalAffectedItems += M_PROCDDB.BulkUpdateForSentItemsIfAllowed(mprocdItems, cleanMarker, UnitOfWork);
                    }
                }

                return totalAffectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private int BulkUpdateForSentGenericCommandsIfAllowed(List<InternalSentCommandInfoV1> commandsInfo, bool cleanMarker = true)
        {
            try
            {
                int totalAffectedItems = 0;

                if (!commandsInfo.IsNullOrEmpty())
                {
                    var partitions = commandsInfo.Partition(M_CMDDB.BulkUpdateForSentCommandMaxItems);
                    foreach (var partition in partitions)
                    {
                        var partitionList = partition.ToList();

                        var mcmdItems = CommandV1MappingHelper.MapSentGenericCommandInfoV1(partitionList, UnitOfWork.Context);

                        totalAffectedItems += M_CMDDB.BulkUpdateForSentItemsIfAllowed(mcmdItems, cleanMarker, UnitOfWork);
                    }
                }

                return totalAffectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private int BulkUpdateForUndeliveredWorkOrderCommandsIfAllowed(List<InternalUndeliveredCommandInfoV1> commandsInfo, bool cleanMarker = true)
        {
            try
            {
                int totalAffectedItems = 0;

                if (!commandsInfo.IsNullOrEmpty())
                {
                    var partitions = commandsInfo.Partition(M_PROCDDB.BulkUpdateForUndeliveredCommandMaxItems);
                    foreach (var partition in partitions)
                    {
                        var partitionList = partition.ToList();

                        var mprocdItems = CommandV1MappingHelper.MapUndeliveredWorkOrderCommandInfoV1(partitionList, UnitOfWork.Context);

                        totalAffectedItems += M_PROCDDB.BulkUpdateForUndeliveredItemsIfAllowed(mprocdItems, cleanMarker, UnitOfWork);
                    }
                }

                return totalAffectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private int BulkUpdateForUndeliveredGenericCommandsIfAllowed(List<InternalUndeliveredCommandInfoV1> commandsInfo, bool cleanMarker = true)
        {
            try
            {
                int totalAffectedItems = 0;

                if (!commandsInfo.IsNullOrEmpty())
                {
                    var partitions = commandsInfo.Partition(M_CMDDB.BulkUpdateForUndeliveredCommandMaxItems);
                    foreach (var partition in partitions)
                    {
                        var partitionList = partition.ToList();

                        var mcmdItems = CommandV1MappingHelper.MapUndeliveredGenericCommandInfoV1(partitionList, UnitOfWork.Context);

                        totalAffectedItems += M_CMDDB.BulkUpdateForUndeliveredItemsIfAllowed(mcmdItems, cleanMarker, UnitOfWork);
                    }
                }

                return totalAffectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int BulkUpdateForSentCommandsIfAllowed(MdmCommandSource commandSource, List<InternalSentCommandInfoV1> commandsInfo, bool cleanMarker = true)
        {
            switch (commandSource)
            {
                case MdmCommandSource.WorkOrder:
                    return BulkUpdateForSentWorkOrderCommandsIfAllowed(commandsInfo, cleanMarker);

                default:
                    return BulkUpdateForSentGenericCommandsIfAllowed(commandsInfo, cleanMarker);
            }
        }

        public int BulkUpdateForUndeliveredCommandsIfAllowed(MdmCommandSource commandSource, List<InternalUndeliveredCommandInfoV1> commandInfo, bool cleanMarker = true)
        {
            switch (commandSource)
            {
                case MdmCommandSource.WorkOrder:
                    return BulkUpdateForUndeliveredWorkOrderCommandsIfAllowed(commandInfo, cleanMarker);

                default:
                    return BulkUpdateForUndeliveredGenericCommandsIfAllowed(commandInfo, cleanMarker);
            }
        }

        public int BulkUpdateForUndeliverableCommandsIfAllowed(List<InternalUndeliverableCommandInfoV1> commandsInfo, bool cleanMarker = true)
        {
            int totalAffectedItems = 0;

            if (!commandsInfo.IsNullOrEmpty())
            {
                var procdCommandsInfo = new List<InternalUndeliverableCommandInfoV1>();
                var cmdCommandsInfo = new List<InternalUndeliverableCommandInfoV1>();
                var procdAddCommandsInfo = new List<InternalUndeliverableCommandInfoV1>();

                foreach (var cmdInfo in commandsInfo)
                {
                    var keyCode = TrnModelKey.ExtractCode(cmdInfo.Id, UnitOfWork.Encryptor);

                    switch (keyCode)
                    {
                        case M_PROCDKEY.Code:
                            procdCommandsInfo.Add(cmdInfo);
                            break;

                        case M_CMDKEY.Code:
                            cmdCommandsInfo.Add(cmdInfo);
                            break;

                        case M_PROCDADDKEY.Code:
                            procdAddCommandsInfo.Add(cmdInfo);
                            break;

                        default:
                            continue;
                    }

                }

                if (!procdCommandsInfo.IsNullOrEmpty())
                {
                    totalAffectedItems += BulkUpdateForUndeliverableWorkOrderCommandsIfAllowed(procdCommandsInfo, cleanMarker);
                }

                if (!cmdCommandsInfo.IsNullOrEmpty())
                {
                    totalAffectedItems += BulkUpdateForUndeliverableGenericCommandsIfAllowed(cmdCommandsInfo, cleanMarker);
                }

                if (!procdAddCommandsInfo.IsNullOrEmpty())
                {
                    totalAffectedItems += BulkUpdateForUndeliverableWorkOrderAdditionalCommandsIfAllowed(procdAddCommandsInfo, cleanMarker);
                }
            }            

            return totalAffectedItems;
        }

        public int BulkUpdateForUndeliverableCommandsIfAllowed(MdmCommandSource commandSource, List<InternalUndeliverableCommandInfoV1> commandInfo, bool cleanMarker = true)
        {
            switch (commandSource)
            {
                case MdmCommandSource.WorkOrder:
                    return BulkUpdateForUndeliverableWorkOrderCommandsIfAllowed(commandInfo, cleanMarker);

                default:
                    return BulkUpdateForUndeliverableGenericCommandsIfAllowed(commandInfo, cleanMarker);
            }
        }

        private int BulkUpdateForUndeliverableWorkOrderCommandsIfAllowed(List<InternalUndeliverableCommandInfoV1> commandsInfo, bool cleanMarker = true)
        {
            try
            {
                int totalAffectedItems = 0;

                if (!commandsInfo.IsNullOrEmpty())
                {
                    var partitions = commandsInfo.Partition(M_PROCDDB.BulkUpdateForUndeliverableCommandMaxItems);
                    foreach (var partition in partitions)
                    {
                        var partitionList = partition.ToList();

                        var mprocdItems = CommandV1MappingHelper.MapUndeliverableWorkOrderCommandInfoV1(partitionList, UnitOfWork.Context);

                        totalAffectedItems += M_PROCDDB.BulkUpdateForUndeliverableItemsIfAllowed(mprocdItems, cleanMarker, UnitOfWork);
                    }
                }

                return totalAffectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private int BulkUpdateForUndeliverableGenericCommandsIfAllowed(List<InternalUndeliverableCommandInfoV1> commandsInfo, bool cleanMarker = true)
        {
            try
            {
                int totalAffectedItems = 0;

                if (!commandsInfo.IsNullOrEmpty())
                {
                    var partitions = commandsInfo.Partition(M_CMDDB.BulkUpdateForUndeliverableCommandMaxItems);
                    foreach (var partition in partitions)
                    {
                        var partitionList = partition.ToList();

                        var mcmdItems = CommandV1MappingHelper.MapUndeliverableGenericCommandInfoV1(partitionList, UnitOfWork.Context);

                        totalAffectedItems += M_CMDDB.BulkUpdateForUndeliverableItemsIfAllowed(mcmdItems, cleanMarker, UnitOfWork);
                    }
                }

                return totalAffectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int CancelAllWorkOrderCommandsNotInFinalStatus(string workOrderId, CommandFailureInfoV1 failureInfo)
        {
            try
            {
                var procKey = TrnModelKey.FromId<M_PROCKEY>(workOrderId, UnitOfWork.Encryptor);
                var fstd = CommandV1MappingHelper.SafeMapFailureInfo(failureInfo, UnitOfWork.Context);

                int affectedItems = M_PROCDDB.CancelAllWorkOrderCommandsNotInFinalStatus(procKey, fstd, UnitOfWork);

                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int CancelWorkOrderCommandNotInFinalStatus(string commandId, CommandFailureInfoV1 failureInfo)
        {
            try
            {
                var procdKey = TrnModelKey.FromId<M_PROCDKEY>(commandId, UnitOfWork.Encryptor);
                var fstd = CommandV1MappingHelper.SafeMapFailureInfo(failureInfo, UnitOfWork.Context);

                int affectedItems = M_PROCDDB.CancelIfNotInFinalStatus(procdKey, fstd, UnitOfWork);

                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int CancelWorkOrderCommandIfNotSended(string commandId, CommandFailureInfoV1 failureInfo)
        {
            try
            {
                var procdKey = TrnModelKey.FromId<M_PROCDKEY>(commandId, UnitOfWork.Encryptor);
                var fstd = CommandV1MappingHelper.SafeMapFailureInfo(failureInfo, UnitOfWork.Context);

                int affectedItems = M_PROCDDB.CancelIfNotSended(procdKey, fstd, UnitOfWork);

                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalCommandV1 CreateAdditionalCommand(InternalCommandV1 dto)
        {
            try
            {
                var mprocdadd = CommandV1MappingHelper.MapInternalCommandV1ToAdditionalCommand(dto, UnitOfWork.Context);

                mprocdadd = M_PROCDADDDB.Create(mprocdadd, UnitOfWork);

                var dtoCreated = dto;
                dtoCreated.Id = mprocdadd.GetId(UnitOfWork.Encryptor);
                dtoCreated.CleanId = mprocdadd.GetId(TrnUnsecureClearTextEncryptor.Instance);

                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalCommandHesV1> MarkWorkOrderAdditionalCommandsToSend(string marker, MdmHesPluginKind pluginKind, TrnStringArrayFilter commandCode, TrnEnumArrayFilter<MdmCommandStatus> linkedWorkOrderCommandStatus, bool loadOnlyNotNullLinkedCommand, TrnStringFilter massiveWorkOrderId, TrnBooleanFilter isMassiveWorkOrder, bool loadExtendedWorkOrderdata, int maxItems, string companyInternalId = null)
        {
            try
            {
                if (marker.IsNullOrEmpty())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Marker);

                var items = new List<InternalCommandHesV1>();

                NormalizeCommandCodeFilter(commandCode);

                var camkey = new TrnModelKeyArrayFilter<M_CAMKEY>(massiveWorkOrderId, UnitOfWork.Encryptor);

                var m_procdAddExList = M_PROCDADDDB.MarkToSend(marker, pluginKind, commandCode, linkedWorkOrderCommandStatus, loadOnlyNotNullLinkedCommand, camkey, isMassiveWorkOrder, loadExtendedWorkOrderdata, maxItems, UnitOfWork, companyInternalId);

                foreach (var m_procdAddEx in m_procdAddExList)
                {
                    items.Add(CommandV1MappingHelper.MapInternalCommandHesV1(m_procdAddEx, UnitOfWork.Context));
                }
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalCommandV1> MarkWorkOrderAdditionalCommands(string marker, TrnEnumArrayFilter<MdmWorkOrderStatus> workOrderStatus, MdmCommandStatus commandStatus, TrnStringArrayFilter commandCode, TrnEnumFilter<MdmWorkOrderExecutionMode> executionMode, TrnSearchSettingsV1 settings)
        {
            try
            {
                NormalizeCommandCodeFilter(commandCode);

                List<InternalCommandV1> items = new List<InternalCommandV1>();

                List<M_PROCDADDEx> procdAddExItems = M_PROCDADDDB.Mark(marker, workOrderStatus, commandStatus, commandCode, executionMode, settings.MaxItems, UnitOfWork);

                foreach (var procdAddEx in procdAddExItems)
                    items.Add(CommandV1MappingHelper.MapInternalCommandV1(procdAddEx, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UnmarkWorkOrderAdditionalCommands(List<string> markers)
        {
            try
            {
                int affectedItems = UnmarkItems(markers, M_PROCDADDDB.Unmark);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalCommandV1> SearchForAdditionalCommandInfo(CommandV1Constraints constraints, CommandV1Filters filters, TrnSearchSettingsV1 settings, bool orderByCreationDate = false)
        {
            try
            {
                List<InternalCommandV1> items = new List<InternalCommandV1>();

                TrnModelKeyArrayFilter<M_PROCKEY> keyM_Proc = null;
                TrnStringFilter requestId = null;
                TrnStringArrayFilter filterCode = null;
                TrnStringArrayFilter filterHesTicket = null;

                if (constraints != null)
                {
                    if (!constraints.WorkOrderId.IsNullOrWhiteSpace())
                        keyM_Proc = new TrnModelKeyArrayFilter<M_PROCKEY>(constraints.WorkOrderId, UnitOfWork.Encryptor);

                    if (!constraints.WorkOrderRequestId.IsNullOrWhiteSpace())
                        requestId = new TrnStringFilter(constraints.WorkOrderRequestId);
                }

                if (filters != null)
                {
                    if (filters.Code.IsApplicable())
                    {
                        string dkey = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(filters.Code.Value);

                        filterCode = new TrnStringArrayFilter(dkey);
                        filterCode.Mode = filters.Code.Mode;
                    }

                    if (filters.HesTicket.IsApplicable())
                    {
                        filterHesTicket = new TrnStringArrayFilter(filters.HesTicket.Value);
                        filterHesTicket.Mode = filters.HesTicket.Mode;
                    }
                }

                List<M_PROCDADDEx> m_procdAddExList = M_PROCDADDDB.Search(null, keyM_Proc, filterCode, filters?.Status, null, null, null, null, null, null, filterHesTicket, requestId, filters?.ProcessingTag, filters?.MarkedForProcessing, settings.MaxItems, UnitOfWork, orderByCreationDate);

                foreach (var m_procdAddEx in m_procdAddExList)
                    items.Add(CommandV1MappingHelper.MapInternalCommandV1(m_procdAddEx, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UpdateAdditionalCommandStatusInfo(string id, MdmCommandStatus status, CommandFailureInfoV1 failureInfo)
        {
            try
            {
                var key = TrnModelKey.FromId<M_PROCDADDKEY>(id, UnitOfWork.Encryptor);

                string fstd = CommandV1MappingHelper.SafeMapFailureInfo(failureInfo, UnitOfWork.Context);

                var affectedItems = M_PROCDADDDB.UpdateStatusInfo(key, status, fstd, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UpdateAdditionalCommandsForExpiredWorkOrder(string workOrderId, CommandFailureInfoV1 failureInfo)
        {
            try
            {
                M_PROCKEY keyMProc = TrnModelKey.FromId<M_PROCKEY>(workOrderId, UnitOfWork.Encryptor);
                string fstd = CommandV1MappingHelper.SafeMapFailureInfo(failureInfo, UnitOfWork.Context);

                int affectedRows = M_PROCDADDDB.UpdateStatusToFailedIfAllowed(keyMProc, fstd, UnitOfWork);
                return affectedRows;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UpdateOutcomeReceivedInfoFromHesForAdditionalCommand(string ticket, DateTime outcomeDate, CommandOutcomeContentV1 outcomeContent)
        {
            try
            {
                var stringOutcome = CommandV1MappingHelper.MapCommandOutcomeContentV1(outcomeContent, UnitOfWork.Context);

                var affectedItems = M_PROCDADDDB.UpdateOutcomeReceivedByTicket(ticket, outcomeDate, stringOutcome, UnitOfWork);

                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int BulkUpdateForUndeliverableWorkOrderAdditionalCommandsIfAllowed(List<InternalUndeliverableCommandInfoV1> commandsInfo, bool cleanMarker = true)
        {
            try
            {
                int totalAffectedItems = 0;

                if (!commandsInfo.IsNullOrEmpty())
                {
                    var partitions = commandsInfo.Partition(M_PROCDADDDB.BulkUpdateForUndeliverableCommandMaxItems);
                    foreach (var partition in partitions)
                    {
                        var partitionList = partition.ToList();

                        var mprocdAddItems = CommandV1MappingHelper.MapUndeliverableWorkOrderAdditionalCommandInfoV1(partitionList, UnitOfWork.Context);

                        totalAffectedItems += M_PROCDADDDB.BulkUpdateForUndeliverableItemsIfAllowed(mprocdAddItems, cleanMarker, UnitOfWork);
                    }
                }

                return totalAffectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UpdateFailedStatusForRetry(InternalCommandV1 command)
        {
            try
            {
                M_PROCDKEY key = TrnModelKey.FromId<M_PROCDKEY>(command.Id, UnitOfWork.Encryptor);

                var affectedItems = M_PROCDDB.UpdateFailedStatusToNew(key, UnitOfWork);

                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}