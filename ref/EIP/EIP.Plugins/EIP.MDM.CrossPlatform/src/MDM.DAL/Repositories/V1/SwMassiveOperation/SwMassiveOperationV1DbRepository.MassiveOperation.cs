using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGMOH;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGMOHP;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwMassiveOperation
{
    public partial class SwMassiveOperationV1DbRepository
    {
        public List<InternalSwMassiveOperationInfoV1> SearchImportKindItems(TrnOperationStatus status, int maxItems)
        {
            try
            {
                List<InternalSwMassiveOperationInfoV1> items = new List<InternalSwMassiveOperationInfoV1>();

                List<LGMOH> lgmohs = LGMOHDB.SearchImportKindItems(status, maxItems, UnitOfWork);
                foreach (LGMOH lgmoh in lgmohs)
                    items.Add(SwMassiveOperationV1MappingHelper.MapInternalSwMassiveOperationV1(lgmoh, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalSwMassiveOperationInfoV1 GetFirstWithProcessingItemsInProgress()
        {
            try
            {

                LGMOH lgmoh = LGMOHDB.SearchImportKindWithProcessingItemsInProgress(1, UnitOfWork).FirstOrDefault();

                InternalSwMassiveOperationInfoV1 item = lgmoh != null && lgmoh.IsValid() ? new InternalSwMassiveOperationInfoV1() : null;

                if (lgmoh != null)
                {
                    item = SwMassiveOperationV1MappingHelper.MapInternalSwMassiveOperationV1(lgmoh, UnitOfWork.Context);
                }

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalSwMassiveOperationInfoImportItemV1 CreateProcessingItem(string swMassiveOperationId, int indexRow, InternalSwMassiveOperationInfoImportItemV1 item)
        {
            try
            {
                LGMOHKEY keyOpe = TrnModelKey.FromId<LGMOHKEY>(swMassiveOperationId, UnitOfWork.Context.Encryptor);

                LGMOHPKEY keyLgmoh = new LGMOHPKEY()
                {
                    IDH = keyOpe.IDH,
                    KLGN = keyOpe.KLGN,
                    DTC = keyOpe.DTC,
                    IDR = indexRow
                };

                item.Id = keyLgmoh.GetId(UnitOfWork.Context.Encryptor);

                LGMOHP lgmohp = SwMassiveOperationV1MappingHelper.MapInternalSwMassiveOperationInfoImportItemV1(item, UnitOfWork.Context);

                lgmohp = LGMOHPDB.Create(lgmohp, UnitOfWork);

                var createdItem = SwMassiveOperationV1MappingHelper.MapInternalSwMassiveOperationInfoImportItemV1(lgmohp, UnitOfWork.Context);
                return createdItem;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalSwMassiveOperationInfoImportItemV1> SearchProcessingItems(string massiveOperationId)
        {
            LGMOHKEY key = TrnModelKey.FromId<LGMOHKEY>(massiveOperationId, UnitOfWork.Context.Encryptor);
            List<LGMOHP> result = LGMOHPDB.SearchByMassiveOperation(key, UnitOfWork);

            List<InternalSwMassiveOperationInfoImportItemV1> outcome = result.Select(ele => SwMassiveOperationV1MappingHelper.MapInternalSwMassiveOperationInfoImportItemV1(ele, UnitOfWork.Context)).ToList();
            return outcome;
        }

        public List<InternalSwMassiveOperationInfoImportItemV1> MarkProcessingItems(long marker, InternalSwMassiveOperationInfoV1 dto, MdmMassiveOperationImportDataFileStatusKind status, int maxItems)
        {
            try
            {
                LGMOH lgmoh = SwMassiveOperationV1MappingHelper.MapInternalSwMassiveOperationV1(dto, UnitOfWork.Context);

                var lgmohp = LGMOHPDB.Mark(lgmoh, MdmMassiveOperationImportDataFileStatusKind.Waiting, marker, maxItems, UnitOfWork);

                if (lgmohp == null)
                    return null;

                List<InternalSwMassiveOperationInfoImportItemV1> result = new List<InternalSwMassiveOperationInfoImportItemV1>();

                foreach (var item in lgmohp)
                {
                    result.Add(SwMassiveOperationV1MappingHelper.MapInternalSwMassiveOperationInfoImportItemV1(item, UnitOfWork.Context));
                }

                return result;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int ChangeStatus(string id, TrnOperationStatus currentStatus, TrnOperationStatus newStatus, string message)
        {
            try
            {
                LGMOH key = TrnModelKey.FromId<LGMOH>(id, UnitOfWork.Context.Encryptor);

                return LGMOHDB.ChangeStatus(key, currentStatus, newStatus, message, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int ChangeProcessingItemsStatusByMarker(long marker, MdmMassiveOperationImportDataFileStatusKind oldStatus, MdmMassiveOperationImportDataFileStatusKind newStatus)
        {
            try
            {
                return LGMOHPDB.ChangeStatusByMarker(marker, oldStatus, newStatus, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int ChangeStatusInfo(string id, MdmMassiveOperationImportDataFileStatusKind newStatus, string message)
        {
            try
            {
                LGMOHP key = TrnModelKey.FromId<LGMOHP>(id, UnitOfWork.Context.Encryptor);

                return LGMOHPDB.ChangeStatusInfo(key, newStatus, message, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int CalculateProcessingInfo(string id)
        {
            try
            {
                LGMOH key = TrnModelKey.FromId<LGMOH>(id, UnitOfWork.Context.Encryptor);

                return LGMOHDB.CalculateProcessingInfo(key, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int DeleteProcessingItems(string swMassiveOperationId)
        {
            try
            {
                LGMOHKEY key = TrnModelKey.FromId<LGMOHKEY>(swMassiveOperationId, UnitOfWork.Context.Encryptor);

                int affectedRows = LGMOHPDB.Delete(key, UnitOfWork);
                return affectedRows;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public string GetId(string userId, DateTime dt, ITrnContext context)
        {
            return SwMassiveOperationV1MappingHelper.GetId(userId, dt, context);
        }

        public bool CleanupMassiveOperations(long cleanupTag)
        {
            LGMOHPDB.UnmarkForCleanup(cleanupTag, UnitOfWork);
            return true;
        }
    }
}