using NPOI.SS.Formula.Functions;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_SCFG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_WFDRCAM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_WFDRO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_WFDROP;
using Terranova.EIP.Plugin.MDM.DAL.ORM.OPE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkForceDataReadingOrders
{
    public class MassiveWorkForceDataReadingOrderV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IMassiveWorkForceDataReadingOrderV1DbRepository
    {
        public List<WebMassiveWorkForceDataReadingOrderV1> Search(MassiveWorkForceDataReadingOrderV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings ??= new TrnSearchSettingsV1() { MaxItems = 1000 };

                filters ??= new MassiveWorkForceDataReadingOrderV1Filters();

                var items = new List<WebMassiveWorkForceDataReadingOrderV1>();

                var keyWfdr = new TrnModelKeyArrayFilter<M_WFDRCAMKEY>(filters.Id, UnitOfWork.Encryptor);

                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);

                List<M_WFDRCAMEx> wfdrItems = M_WFDRCAMDB.Search(
                                                                keyWfdr,
                                                                keySinfo,
                                                                filters.Service,
                                                                filters.ExternalId,
                                                                filters.ExternalCode,
                                                                filters.CreationDate,
                                                                filters.DueDate,
                                                                filters.Status,
                                                                filters.WorkForceExecutionDate,
                                                                filters.WorkForceOperatorId,
                                                                filters.RequestOperatorNote,
                                                                filters.WorkForceOperatorNote,
                                                                settings.MaxItems, UnitOfWork);

                foreach (M_WFDRCAMEx wfdrItem in wfdrItems)
                {
                    items.Add(WorkForceDataReadingOrdersV1MappingHelper.MapMassiveWorkForceOrderV1(wfdrItem, UnitOfWork.Context));
                }

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public WebMassiveWorkForceDataReadingOrderRequestV1 Create(WebMassiveWorkForceDataReadingOrderRequestV1 dto)
        {
            try
            {
                var wfdr = WorkForceDataReadingOrdersV1MappingHelper.MapMassiveWorkForceOrderV1(dto, UnitOfWork.Context);

                wfdr.TSHD = ThresholdStatistic(wfdr.IDN);
                wfdr = M_WFDRCAMDB.Create(wfdr, UnitOfWork);

                WebMassiveWorkForceDataReadingOrderRequestV1 dtoCreated = WorkForceDataReadingOrdersV1MappingHelper.MapMassiveWorkForceOrderRequestV1(wfdr, UnitOfWork.Context);

                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public WebMassiveWorkForceDataReadingOrderRequestV1 Update(WebMassiveWorkForceDataReadingOrderRequestV1 dto)
        {
            try
            {
                var wfdr = WorkForceDataReadingOrdersV1MappingHelper.MapMassiveWorkForceOrderV1(dto, UnitOfWork.Context);

                M_WFDRCAMKEY keyWfdr = TrnModelKey.FromId<M_WFDRCAMKEY>(dto.Id, UnitOfWork.Context.Encryptor);

                M_WFDRCAMEx wfoExItem = M_WFDRCAMDB.Load(keyWfdr, UnitOfWork);

                var dataReadingOrderRequest = wfoExItem.DAT.DeserializeJson<WebMassiveWorkForceDataReadingOrderRequestV1>(UnitOfWork.Context);

                bool clearWfdro = dataReadingOrderRequest != null && dataReadingOrderRequest.FileId != dto.FileId;

                if (clearWfdro)
                {
                    int deleted = 0;

                    deleted = M_WFDRODB.Delete(keyWfdr, UnitOfWork);

                    deleted = M_WFDROPDB.Delete(keyWfdr, UnitOfWork);
                }

                if (wfoExItem.FST == MdmMassiveWorkForceDataReadingOrderStatus.Assigned)
                {
                    wfoExItem.FST = MdmMassiveWorkForceDataReadingOrderStatus.New;
                    wfoExItem.KOPR = wfdr.KOPR;
                    wfoExItem.KOPW = wfdr.KOPW;
                    wfoExItem.DAT = wfdr.DAT;
                    wfoExItem.DTE = wfdr.DTE;
                    wfoExItem.EXMD = wfdr.EXMD;
                    wfoExItem.SRC = wfdr.SRC;
                    wfoExItem.NTER = wfdr.NTER;
                    wfoExItem.EXTCODE = wfdr.EXTCODE;
                    wfoExItem.KS = wfdr.KS;
                    wfoExItem.NPI = 0;
                    wfoExItem.TSHD = ThresholdStatistic(wfdr.IDN);
                    wfdr = M_WFDRCAMDB.Update(wfoExItem, UnitOfWork);
                }

                WebMassiveWorkForceDataReadingOrderRequestV1 dtoCreated = WorkForceDataReadingOrdersV1MappingHelper.MapMassiveWorkForceOrderRequestV1(wfdr, UnitOfWork.Context);

                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public WebMassiveWorkForceDataReadingOrderExtendedV1 Load(string id)
        {
            try
            {
                WebMassiveWorkForceDataReadingOrderExtendedV1 dto = null;

                M_WFDRCAMKEY keyWfdr = TrnModelKey.FromId<M_WFDRCAMKEY>(id, UnitOfWork.Context.Encryptor);

                M_WFDRCAMEx wfoExItem = M_WFDRCAMDB.Load(keyWfdr, UnitOfWork);

                if (wfoExItem != null)
                {
                    dto = WorkForceDataReadingOrdersV1MappingHelper.MapMassiveWorkForceOrderV1(wfoExItem, UnitOfWork.Context);
                }

                return dto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
        public WebMassiveWorkForceDataReadingOrderExtendedV1 Load(InternalSwMassiveOperationInfoV1 massiveOperation)
        {
            try
            {
                WebMassiveWorkForceDataReadingOrderExtendedV1 dto = null;

                var entities = WorkForceDataReadingOrdersV1MappingHelper.RetrieveMassiveDataReadingOrderEntities(massiveOperation.Id, UnitOfWork);

                M_WFDRCAMKEY keyWfdr = TrnModelKey.FromId<M_WFDRCAMKEY>(entities.MassiveWorkForceDataReadingId, UnitOfWork.Context.Encryptor);


                M_WFDRCAMEx wfoExItem = M_WFDRCAMDB.Load(keyWfdr, UnitOfWork);

                if (wfoExItem != null)
                {
                    dto = WorkForceDataReadingOrdersV1MappingHelper.MapMassiveWorkForceOrderV1(wfoExItem, UnitOfWork.Context);
                }

                return dto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
        public List<WorkForceDataReadingOrderRequestV1> SearchRequests(string massiveId)
        {
            try
            {
                List<WorkForceDataReadingOrderRequestV1> dto = new();

                M_WFDRCAMKEY keyWfcam = TrnModelKey.FromId<M_WFDRCAMKEY>(massiveId, UnitOfWork.Context.Encryptor);

                List<M_WFDRO> wfdroItems = M_WFDRODB.Search(keyWfcam, UnitOfWork);

                foreach (var wfdro in wfdroItems)
                {
                    if (wfdro != null)
                    {
                        var mappedWfdro = WorkForceDataReadingOrdersV1MappingHelper.MapReadingOrderTableToRequest(wfdro, UnitOfWork.Context);
                        dto.Add(mappedWfdro);
                    }
                }

                return dto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<WorkForceDataReadingOrderOutcomeV1> SearchOutcomes(string massiveId)
        {
            try
            {
                List<WorkForceDataReadingOrderOutcomeV1> dto = new();

                M_WFDRCAMKEY keyWfcam = TrnModelKey.FromId<M_WFDRCAMKEY>(massiveId, UnitOfWork.Context.Encryptor);

                List<M_WFDRO> wfdroItems = M_WFDRODB.Search(keyWfcam, UnitOfWork);

                dto = WorkForceDataReadingOrdersV1MappingHelper.MapValidReadingOrderTableToOutcome(wfdroItems, UnitOfWork.Context);

                return dto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public WebMassiveWorkForceDataReadingOrderV1 Update(WebMassiveWorkForceDataReadingOrderActionRequestV1 dto)
        {
            try
            {
                M_WFDRCAMKEY keyWfdr = TrnModelKey.FromId<M_WFDRCAMKEY>(dto.Id, UnitOfWork.Context.Encryptor);

                M_WFDRCAMEx mwo = M_WFDRCAMDB.Load(keyWfdr, UnitOfWork);

                UpdateWorkForceDataReadingOrder_UpdateStatus(

                    new WfmMassiveWorkForceDataReadingOrderActionRequestV1
                    {
                        Id = dto.Id,
                        Action = dto.Action,
                        Status = dto.Status
                    }, dto.Id, mwo.FST);

                var dtoUpdated = WorkForceDataReadingOrdersV1MappingHelper.MapMassiveWorkForceOrderV1(mwo, UnitOfWork.Context);

                return dtoUpdated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public WebMassiveWorkForceDataReadingOrderExtendedV1 ChangeMassiveOperationState(WebMassiveWorkForceDataReadingOrderExtendedV1 massiveWorkForceDataReading, string operatorDescription = MdmConstants.MdmOperatorDescription)
        {
            if (massiveWorkForceDataReading == null || !massiveWorkForceDataReading.Status.Value.HasValue)
            {
                throw new TrnDataInvalidKeyException();
            }

            M_WFDRCAMKEY keyWfdr = TrnModelKey.FromId<M_WFDRCAMKEY>(massiveWorkForceDataReading.Id, UnitOfWork.Context.Encryptor);

            var statusChange = new M_WFDRCAM_StatusChange();

            var stat = M_WFDRODB.StatisticsByMassiveWorkForceDataReading(keyWfdr, UnitOfWork);


            statusChange.KWFDR = keyWfdr.KWFDR;
            statusChange.IDN = keyWfdr.IDN;
            statusChange.UPS = operatorDescription;
            statusChange.FST_Current = MdmMassiveWorkForceDataReadingOrderStatus.New;
            statusChange.FST_New = MdmMassiveWorkForceDataReadingOrderStatus.Assigned;
            statusChange.DTA = DateTime.Now;
            statusChange.NPI = stat.NPI;

            if (M_WFDRCAMDB.ChangeStatus(statusChange, UnitOfWork) == 1)
            {
                massiveWorkForceDataReading.Status = statusChange.FST_New.Wrap(UnitOfWork.Context);
            }

            return massiveWorkForceDataReading;
        }

        public WebMassiveWorkForceDataReadingOrderExtendedV1 ElaborateMassiveOperationItem(WebMassiveWorkForceDataReadingOrderExtendedV1 massiveWorkForceDataReading, string operatorDescription, InternalSwMassiveOperationInfoImportItemV1 massiveOperationItem)
        {
            try
            {
                if (massiveWorkForceDataReading == null)
                {
                    throw new TrnDataInvalidKeyException();
                }
                if (!massiveWorkForceDataReading.Status.Value.HasValue)
                {
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Status.ToKvp(massiveWorkForceDataReading.Status));
                }


                UnitOfWork.Transactional(inTransaction =>
                {
                    M_WFDRCAMKEY keyWfdr = TrnModelKey.FromId<M_WFDRCAMKEY>(massiveWorkForceDataReading.Id, UnitOfWork.Context.Encryptor);

                    var wfdro = WorkForceDataReadingOrdersV1MappingHelper.MapRowfileToDataReadingOrderTable(massiveOperationItem.File, keyWfdr, UnitOfWork);

                    wfdro = M_WFDRODB.Create(wfdro, UnitOfWork);

                    var wfdrop = WorkForceDataReadingOrdersV1MappingHelper.MapRowfileToDataReadingOrderProcessingTable(massiveOperationItem.File, keyWfdr, wfdro.KWFDRO, UnitOfWork);

                    M_WFDROPDB.Create(wfdrop, UnitOfWork);
                });

                return massiveWorkForceDataReading;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        #region Tamm Mobile

        public List<WfmWorkForceDataReadingOrderV1> SearchWorkForceDataReadingOrder(string massiveid)
        {
            M_WFDRCAMKEY camKey = TrnModelKey.FromId<M_WFDRCAMKEY>(massiveid, UnitOfWork.Context.Encryptor);

            return M_WFDRODB.Search(camKey, UnitOfWork).Select(t => WorkForceDataReadingOrdersV1MappingHelper.MapWfmWorkForceDataReadingOrderV1(t, UnitOfWork.Context)).ToList();
        }

        public List<WfmMassiveWorkForceDataReadingOrderV1> SearchMassiveWorkForceDataReadingOrderAssigned(string operatorId, TrnSearchSettingsV1 settings)
        {
            var opekey = TrnModelKey.FromId<OPEKEY>(operatorId, UnitOfWork.Encryptor);

            return M_WFDRCAMDB.MassiveWorkForceDataReadingOrderAssigned(opekey, UnitOfWork).Select(t =>
            WorkForceDataReadingOrdersV1MappingHelper.MapWfmMassiveWorkForceDataReadingOrderV1(t, UnitOfWork.Context)).ToList();
        }

        public List<WfmWorkForceDataReadingOrderV1> DownloadWorkForceDataReadingOrder(string operatorId, string id, TrnSearchSettingsV1 settings)
        {
            var opekey = TrnModelKey.FromId<OPEKEY>(operatorId, UnitOfWork.Encryptor);
            var campaignKey = TrnModelKey.FromId<M_WFDRCAMKEY>(id, UnitOfWork.Encryptor);

            return M_WFDROPDB.WorkForceDataReadingOrderReadyToDownload(campaignKey, opekey, settings.MaxItems, UnitOfWork).Select(t =>
             WorkForceDataReadingOrdersV1MappingHelper.MapWfmWorkForceDataReadingOrderV1(t, UnitOfWork.Context)).ToList();
        }

        public WfmMassiveWorkForceDataReadingOrderV1 LoadForceDataReadingOrder(WfmMassiveWorkForceDataReadingOrderActionRequestV1 request)
        {
            M_WFDRCAMKEY keyWfdr = TrnModelKey.FromId<M_WFDRCAMKEY>(request.Id, UnitOfWork.Encryptor);

            M_WFDRCAMEx mwo = M_WFDRCAMDB.Load(keyWfdr, UnitOfWork);

            var mappedMwo = WorkForceDataReadingOrdersV1MappingHelper.MapWfmMassiveWorkForceDataReadingOrderV1(mwo, UnitOfWork.Context);

            return mappedMwo;
        }

        public int ChangeStatusWorkForceDataReadingOrder_UpdateToDownloaded(WfmMassiveWorkForceDataReadingOrderActionRequestV1 request, WfmMassiveWorkForceDataReadingOrderV1 dto)
        {
            M_WFDRCAMKEY keyWfdr = TrnModelKey.FromId<M_WFDRCAMKEY>(dto.Id, UnitOfWork.Context.Encryptor);

            int totalAffectedItems = 0;

            var partitions = request.DownloadedOrders.Where(t => !string.IsNullOrEmpty(t)).Partition(M_WFDROPDB.BulkUpdateForDownloadMaxItems);

            foreach (var partition in partitions)
            {
                var partitionList = partition.Select(t => { return TrnModelKey.FromId<M_WFDROKEY>(t, UnitOfWork.Encryptor); }).ToList();

                totalAffectedItems += M_WFDROPDB.UpdateStatusWorkForceDataReadingOrderToDownloaded(partitionList, MdmConstants.MdmOperatorDescription, UnitOfWork);
            }

            return totalAffectedItems;
        }


        public void UpdateWorkForceDataReadingOrder_UpdateStatus(WfmMassiveWorkForceDataReadingOrderActionRequestV1 request, WfmMassiveWorkForceDataReadingOrderV1 dto)
        {
            UpdateWorkForceDataReadingOrder_UpdateStatus(request, dto.Id, dto.Status.Value.Value);
        }

        private void UpdateWorkForceDataReadingOrder_UpdateStatus(WfmMassiveWorkForceDataReadingOrderActionRequestV1 request,  string massiveId, MdmMassiveWorkForceDataReadingOrderStatus currentStatus)
        {
            M_WFDRCAMKEY keyWfdr = TrnModelKey.FromId<M_WFDRCAMKEY>(massiveId, UnitOfWork.Context.Encryptor);

            var statusChange = new M_WFDRCAM_StatusChange();

            statusChange.KWFDR = keyWfdr.KWFDR;
            statusChange.IDN = keyWfdr.IDN;
            statusChange.UPS = MdmConstants.MdmOperatorDescription;
            statusChange.FST_Current = currentStatus;
            statusChange.FST_New = MdmMassiveWorkForceDataReadingOrderStatus.DownloadedOnHandheld;
            statusChange.DTDE = DateTime.Now;
            statusChange.NTEW = request.Note;

            M_WFDRCAMDB.ChangeStatus(statusChange, UnitOfWork);
        }

        public void UpdateWorkForceDataReadingOrder_UpdateStatus_Cancel(WfmMassiveWorkForceDataReadingOrderActionRequestV1 request, WfmMassiveWorkForceDataReadingOrderV1 dto)
        {
            M_WFDRCAMKEY keyWfdr = TrnModelKey.FromId<M_WFDRCAMKEY>(dto.Id, UnitOfWork.Context.Encryptor);

            var statusChange = new M_WFDRCAM_StatusChange();

            statusChange.KWFDR = keyWfdr.KWFDR;
            statusChange.IDN = keyWfdr.IDN;
            statusChange.UPS = MdmConstants.MdmOperatorDescription;
            statusChange.FST_Current = dto.Status.Value.Value; ;
            statusChange.FST_New = MdmMassiveWorkForceDataReadingOrderStatus.CancelingRequested;
            statusChange.NTEW = request.Note;

            M_WFDRCAMDB.ChangeStatus(statusChange, UnitOfWork);
        }

        public int UpdateWorkForceDataReadingOrder_UpdateDownloadedOrders(WfmMassiveWorkForceDataReadingOrderActionRequestV1 request, WfmMassiveWorkForceDataReadingOrderV1 dto)
        {
            M_WFDRCAMKEY keyWfdr = TrnModelKey.FromId<M_WFDRCAMKEY>(dto.Id, UnitOfWork.Context.Encryptor);

            var statusChange = new M_WFDRCAM_StatusChange();

            statusChange.KWFDR = keyWfdr.KWFDR;
            statusChange.IDN = keyWfdr.IDN;
            statusChange.UPS = MdmConstants.MdmOperatorDescription;
            statusChange.FST_Current = MdmMassiveWorkForceDataReadingOrderStatus.Assigned;
            statusChange.FST_New = MdmMassiveWorkForceDataReadingOrderStatus.DownloadingOnHandheld;
            statusChange.DTDS = DateTime.Now;
            statusChange.NTEW = request.Note;

            var rows = M_WFDRCAMDB.ChangeStatus(statusChange, UnitOfWork);

            return rows;
        }

        public int UpdateWorkForceDataReadingOrder_DownloadedOnHandheld(WfmMassiveWorkForceDataReadingOrderActionRequestV1 request, WfmMassiveWorkForceDataReadingOrderV1 dto)
        {
            M_WFDRCAMKEY keyWfdr = TrnModelKey.FromId<M_WFDRCAMKEY>(dto.Id, UnitOfWork.Context.Encryptor);

            var statusChange = new M_WFDRCAM_StatusChange();

            statusChange.KWFDR = keyWfdr.KWFDR;
            statusChange.IDN = keyWfdr.IDN;
            statusChange.UPS = MdmConstants.MdmOperatorDescription;
            statusChange.FST_Current = MdmMassiveWorkForceDataReadingOrderStatus.DownloadedOnHandheld;
            statusChange.FST_New = MdmMassiveWorkForceDataReadingOrderStatus.ReceivingOutcome;
            statusChange.DTORS = DateTime.Now;
            statusChange.NTEW = request.Note;

            var rows = M_WFDRCAMDB.ChangeStatus(statusChange, UnitOfWork);

            return rows;
        }

        public int UpdateWorkForceDataReadingOrder_FinalizeLastDataBlock(WfmMassiveWorkForceDataReadingOrderActionRequestV1 request, WfmMassiveWorkForceDataReadingOrderV1 dto)
        {
            M_WFDRCAMKEY keyWfdr = TrnModelKey.FromId<M_WFDRCAMKEY>(dto.Id, UnitOfWork.Context.Encryptor);

            var statusChange = new M_WFDRCAM_StatusChange();

            statusChange.KWFDR = keyWfdr.KWFDR;
            statusChange.IDN = keyWfdr.IDN;
            statusChange.UPS = MdmConstants.MdmOperatorDescription;
            statusChange.FST_Current = dto.Status.Value.Value;
            statusChange.FST_New = MdmMassiveWorkForceDataReadingOrderStatus.OutcomeReceived;
            statusChange.DTORE = DateTime.Now;
            statusChange.NTEW = request.Note;

            var rows = M_WFDRCAMDB.ChangeStatus(statusChange, UnitOfWork);

            return rows;
        }

        public int ChangeStatusWorkForceDataReadingOrder_UpdateToOutcomeReceived(WfmMassiveWorkForceDataReadingOrderActionRequestV1 request, WfmMassiveWorkForceDataReadingOrderV1 dto)
        {
            M_WFDRCAMKEY keyWfdr = TrnModelKey.FromId<M_WFDRCAMKEY>(dto.Id, UnitOfWork.Context.Encryptor);

            int totalAffectedItems = 0;

            var partitions = request.Finalize.Outcomes.Partition(M_WFDROPDB.BulkUpdateForFinalizeMaxItems);

            foreach (var partition in partitions)
            {
                var partitionList = partition.Select(t => WorkForceDataReadingOrdersV1MappingHelper.MapmWorkForceDataReadingOrderForFinalize(t, UnitOfWork.Context)).ToList();
                totalAffectedItems += M_WFDROPDB.UpdateWorkForceDataReadingOrder_Finalize(partitionList, MdmConstants.MdmOperatorDescription, UnitOfWork);
            }

            return totalAffectedItems;
        }

        #endregion Tamm Mobile

        #region Virtual service

        public int MarkForElaborateOutcomeWorkForceDataReadingOrder(long marker, int maxItems)
        {
            try
            {
                return M_WFDROPDB.MarkOutcomeReceivedItems(marker, maxItems, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UnmarkForCleanup(long cleanupMarker)
        {
            int affectedItems = M_WFDROPDB.UnmarkForCleanup(cleanupMarker, UnitOfWork);
            return affectedItems;
        }

        public void ElaborateOutcomeWorkForceDataReadingOrder(long marker)
        {
            M_WFDROPDB.ProcessOutcomeReceivedItems(marker, UnitOfWork);
        }

        public void DeleteOutcomeWorkForceDataReadingOrder(long marker)
        {
            M_WFDROPDB.DeleteMarkedItems(marker, UnitOfWork);
        }

        public List<InternalTammMobileReadingRawDataV1> GetMarkedOutcomeWorkForceDataReadingOrder(long marker, string idn, MdmServiceKind serviceKind)
        {
            var result = M_WFDROPDB.GetMarkedOutcomeWorkForceDataReadingOrder(marker, idn, serviceKind, UnitOfWork);
            return WorkForceDataReadingOrdersV1MappingHelper.MapProcessingDataReading(result, serviceKind, UnitOfWork.Context);
        }

        public List<WebMassiveWorkForceDataReadingOrderExtendedV1> MassiveWorkForceDataReadingReadyToBeFinalize(int maxItems)
        {
            return M_WFDRCAMDB.MassiveWorkForceDataReadingReadyToBeFinalize(maxItems, UnitOfWork).Select(t =>
            WorkForceDataReadingOrdersV1MappingHelper.MapMassiveWorkForceOrderV1(t, UnitOfWork.Context)).ToList();
        }

        public void UpdateStatisticMassiveWorkForceDataReadingInProgress(int maxItems)
        {
            var mwf = M_WFDRCAMDB.MassiveWorkForceDataReadingInProgress(maxItems, UnitOfWork);

            foreach (var item in mwf)
            {
                UpdateStatistic(item);
            }
        }

        public void FinalizeMassiveWorkForceDataReading(WebMassiveWorkForceDataReadingOrderV1 item)
        {
            var mwfdrokey = TrnModelKey.FromId<M_WFDRCAMKEY>(item.Id, UnitOfWork.Encryptor);
            var statistic = UpdateStatistic(mwfdrokey);
            //check in exist row not elaborated
            if (statistic?.NFSTN == 0)
            {
                var cam = M_WFDRCAMDB.Load(mwfdrokey, UnitOfWork);
                var threshold = (double)cam.TSHD;

                if (cam.NFSTK == cam.NPI)
                {
                    cam.FST = MdmMassiveWorkForceDataReadingOrderStatus.Failed;
                }
                else if (Convert.ToDouble(cam.NFSTO) / Convert.ToDouble(cam.NPI) * 100 >= threshold)
                {
                    cam.FST = MdmMassiveWorkForceDataReadingOrderStatus.Completed;
                }
                else
                {
                    cam.FST = MdmMassiveWorkForceDataReadingOrderStatus.Partial;
                }

                cam.UPS = MdmConstants.MdmOperatorDescription;

                M_WFDRCAMDB.FinalizeMassiveWorkForceDataReading(cam, UnitOfWork);
            }
        }

        public void CancelMassiveWorkForceDataReading(WebMassiveWorkForceDataReadingOrderV1 item)
        {
            var mwfdrokey = TrnModelKey.FromId<M_WFDRCAMKEY>(item.Id, UnitOfWork.Encryptor);
            var statistic = UpdateStatistic(mwfdrokey);
            //check in exist row not elaborated
            if (statistic?.NFSTN == 0)
            {
                var cam = M_WFDRCAMDB.Load(mwfdrokey, UnitOfWork);
                cam.FST = MdmMassiveWorkForceDataReadingOrderStatus.Canceled;
                cam.UPS = MdmConstants.MdmOperatorDescription;
                M_WFDRCAMDB.FinalizeMassiveWorkForceDataReading(cam, UnitOfWork);
            }
        }

        public int MarkPointOfMeasurementeWithoutOutcomeOrToBeCancel(string id, long marker, int maxItems)
        {
            var mwfdrokey = TrnModelKey.FromId<M_WFDRCAMKEY>(id, UnitOfWork.Encryptor);
            int itemsCount = M_WFDROPDB.MarkForFailedItems(marker, mwfdrokey, maxItems, UnitOfWork);
            return itemsCount;
        }

        public void ElaborateForFailedWorkForceDataReadingOrder(long marker)
        {
            M_WFDROPDB.ProcessForFailedItems(marker, UnitOfWork);
            M_WFDROPDB.DeleteMarkedItems(marker, UnitOfWork);
        }

        private int ThresholdStatistic(string idn)
        {
            List<M_SCFG> cfgnegS = M_SCFGDB.Search(idn, new TrnStringArrayFilter(MdmSwSettingConstants.TammMobileParamCodeForThresholdMassiveWorkForceDataReading), 1, UnitOfWork);

            if (cfgnegS?.Count > 0)
            {
                return int.Parse(cfgnegS[0].VALPARAM);
            }
            return 0;
        }

        private M_WFDRO_Stat UpdateStatistic(M_WFDRCAMKEY massiveKey)
        {
            var statistic = M_WFDRODB.StatisticsByMassiveWorkForceDataReading(massiveKey, UnitOfWork);
            M_WFDRCAMDB.UpdateStatisticMassiveWorkForceDataReading(massiveKey, statistic.NFSTO, statistic.NFSTK + statistic.NFSTP, UnitOfWork);
            return statistic;
        }

        #endregion Virtual service
    }
}