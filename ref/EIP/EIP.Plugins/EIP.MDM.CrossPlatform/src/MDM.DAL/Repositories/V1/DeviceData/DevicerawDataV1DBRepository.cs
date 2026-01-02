using System;
using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xDEDx;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceData
{
    public class DeviceRawDataV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IDeviceRawDataV1Repository
    {
        public InternalDeviceRawDataV1 Create(InternalDeviceRawDataV1 dto)
        {
            try
            {
                M_EDED mded = DeviceRawDataV1MappingHelper.MapDeviceRawDataV1(dto, UnitOfWork.Context);

                mded = M_EDEDDB.Create(mded, UnitOfWork);

                return dto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int MarkNewItems(string marker, int maxItems)
        {
            try
            {
                return M_EDEDDB.MarkNewItems(marker, maxItems, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ImportRunningItems(string marker)
        {
            try
            {
                List<M_EDED_ImportProcessing> itemsToImport = M_EDEDDB.GetMarkedItems(marker, UnitOfWork);
                List<M_IDEDP> itemsToProcess = new();
                List<M_EDEDR> itemsToReject = new();

                foreach (M_EDED_ImportProcessing item in itemsToImport)
                {
                    if (item.IDN.Equals(ORMConstants.IDNForUnmappedItems))
                    {
                        // To be inserted into M_EDEDR
                        itemsToReject.Add(DeviceRawDataV1MappingHelper.MapInternalRejectedDeviceRawDataV1(item, UnitOfWork.Context));
                    }
                    else
                    {
                        // To be inserted into M_IDEDP
                        itemsToProcess.Add(DeviceRawDataV1MappingHelper.MapInternalQuarterDeviceRawDataV1(item, UnitOfWork.Context));
                    }
                }

                // Order by DTA so that the M_IDEDP ID (identity) is greater for the last acquired data (FOR THIS marker)
                // This is exploited in the next step of workflow to quickly select the item with max DTA among those 
                // referring to the same device.
                itemsToProcess.Sort(delegate (M_IDEDP item1, M_IDEDP item2)
                {
                    return item1.DTA.CompareTo(item2.DTA);
                });

                M_IDEDPDB.BulkInsert(itemsToProcess, UnitOfWork);
                M_EDEDRDB.BulkInsert(itemsToReject, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void DeleteProcessedItems(string marker)
        {
            try
            {
                M_EDEDDB.DeleteItems(marker, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void UnmarkForCleanup(string marker)
        {
            try
            {
                M_EDEDDB.UnmarkForCleanup(marker, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public string GetCustomCodePrefix()
        {
            return DeviceRawDataV1MappingHelper.CustomCodePrefix;
        }
    }
}