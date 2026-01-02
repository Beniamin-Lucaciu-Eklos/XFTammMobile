using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx.M_UREAT;
using Terranova.EIP.Plugin.MDMM.Domain.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Readings
{
    public partial class ReadingRawDataV1DBRepository : MdmV1DbRepository<IMdmUnitOfWork>, IReadingRawDataV1Repository
    {
        public InternalReadingRawDataV1 Create(InternalReadingRawDataV1 dto)
        {
            try
            {
                M_EREA merea = ReadingRawDataV1MappingHelper.MapInternalReadingRawDataV1(dto, UnitOfWork.Context);

                merea = M_EREADB.Create(merea, UnitOfWork);

                var dtoCreated = ReadingRawDataV1MappingHelper.MapInternalReadingRawDataV1(merea, UnitOfWork.Context);
                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalTammMobileReadingRawDataV1 CreateTammMobile(InternalTammMobileReadingRawDataV1 dto)
        {
            try
            {
                M_UREAT mureat = TammMobileReadingRawDataV1MappingHelper.MapInternalTammMobileReadingRawDataV1(dto, UnitOfWork);
                M_UREATDB.Create(mureat, UnitOfWork);

                return dto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalReadingRawDataV1> CreateForDataSet(List<InternalReadingRawDataV1> items)
        {
            List<InternalReadingRawDataV1> outcome = null;
            if (items == null || items.Count == 0)
            {
                return items;
            }

            try
            {
                List<M_EREA> eveItems = new List<M_EREA>();
                items.ForEach(ele =>
                {
                    var merea = ReadingRawDataV1MappingHelper.MapInternalReadingRawDataV1(ele, UnitOfWork.Context);
                    eveItems.Add(merea);
                });
                M_EREADB.BulkInsert(eveItems, UnitOfWork);
                outcome = items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }

            return outcome;
        }

        public List<InternalTammMobileReadingRawDataV1> CreateForTammMobileDataSet(List<InternalTammMobileReadingRawDataV1> items)
        {
            if (items == null || items.Count == 0)
            {
                return items;
            }

            try
            {
                List<M_UREAT> reaItems = new();
                items.ForEach(ele =>
                {
                    var mureat = TammMobileReadingRawDataV1MappingHelper.MapInternalTammMobileReadingRawDataV1(ele, UnitOfWork);
                    reaItems.Add(mureat);
                });
                M_UREATDB.BulkInsert(reaItems, UnitOfWork);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int MarkNewItems(long marker, int maxItems)
        {
            try
            {
                return M_EREADB.MarkNewItems(marker, maxItems, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ProcessItems(long marker)
        {
            try
            {
                M_EREADB.ProcessItems(marker, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void DeleteProcessedItems(long marker)
        {
            try
            {
                M_EREADB.DeleteItems(marker, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void UnmarkForCleanup(long marker)
        {
            try
            {
                M_EREADB.UnmarkForCleanup(marker, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalReadingRawDataV1> MapInternalReadingRawDataV1(WorkOrderReadingElectricContentV1 woContent, ITrnContext context)
        {
            return ReadingRawDataV1MappingHelper.MapInternalReadingRawDataV1(woContent, context);
        }

        public List<ReadingData> BuildReadingData(List<InternalReadingRawDataV1> readings, string supplyPointCode, ITrnContext context, string deviceSerialNumber = null)
        {
            return ReadingRawDataV1MappingHelper.BuildReadingData(readings, supplyPointCode, context, deviceSerialNumber);
        }

        public int UnmarkRejectedForCleanup(long cleanupMarker)
        {
            try
            {
                int affectedItems = M_EREARDB.UnmarkForCleanup(cleanupMarker, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int MarkForImportMobileRejectedData(long marker, int maxItems)
        {
            try
            {
                int affectedItems = M_EREARDB.MarkMobileItemsToVerify(marker, maxItems, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int TryImportMobileRejectedData(long marker, int maxItems)
        {
            try
            {
                List<M_EREARaw> items = M_EREARDB.GetRecognizedItemsForProcessing(marker, UnitOfWork);
                var procItems = new List<M_IREAP_INSERT>();

                if (!items.IsNullOrEmpty())
                {
                    foreach (var item in items)
                    {
                        procItems.Add(ReadingV1MappingHelper.MapInternalDeviceReadingForProcessingV1(item, UnitOfWork.Context));
                    }

                    M_IREAPDB.BulkCreate(procItems, UnitOfWork);

                    M_EREARDB.DeleteVerifiedImported(items.Select(rejItem => rejItem.ID), marker, UnitOfWork);
                }

                return procItems.Count;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UpdateVerificationDateAndUnmark(long marker)
        {
            try
            {
                int affectedItems = M_EREARDB.UpdateVerificationDateAndUnmark(marker, UnitOfWork);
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
