using System;
using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPQx;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.QuarterHourLoadProfiles
{
    public partial class QuarterHourLoadProfileRawDataV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IQuarterHourLoadProfileRawDataV1Repository
    {
        public InternalQuarterHourLoadProfileRawDataV1 Create(InternalQuarterHourLoadProfileRawDataV1 dto)
        {
            try
            {
                M_ELPQ melpq = QuarterHourLoadProfileRawDataV1MappingHelper.MapInternalQuarterHourLoadProfileRawDataV1(dto, UnitOfWork.Context);

                melpq = M_ELPQDB.Create(melpq, UnitOfWork);

                var dtoCreated = QuarterHourLoadProfileRawDataV1MappingHelper.MapInternalQuarterHourLoadProfileRawDataV1(melpq, UnitOfWork.Context);
                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalQuarterHourLoadProfileRawDataV1> CreateForDataSet(List<InternalQuarterHourLoadProfileRawDataV1> items)
        {
            List<InternalQuarterHourLoadProfileRawDataV1> outcome = null;
            if (items == null || items.Count == 0)
            {
                return items;
            }

            try
            {
                List<M_ELPQ> elqpItems = new List<M_ELPQ>();
                items.ForEach(e =>
                {
                    var elpq = QuarterHourLoadProfileRawDataV1MappingHelper.MapInternalQuarterHourLoadProfileRawDataV1(e, UnitOfWork.Context);
                    elqpItems.Add(elpq);
                });
                M_ELPQDB.BulkInsert(elqpItems, UnitOfWork);
                outcome = items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }

            return outcome;
        }

        public int MarkNewItems(long marker, int maxItems)
        {
            try
            {
                int result = M_ELPQDB.MarkNewItems(marker, maxItems, UnitOfWork);
                return result;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
        public void InsertIntoProcessingTable(long marker)
        {
            try
            {
                List<M_ELPQRaw> rawLoadProfile = M_ELPQDB.GetMarkedItems(marker, UnitOfWork);
                List<M_ILPQP> lstM_ILPQP = new();
                List<M_ELPQRBase> lstM_ELPQRBase = new();

                foreach (M_ELPQRaw item in rawLoadProfile)
                {
                    if (item.IDN.Equals(ORMConstants.IDNForUnmappedItems))
                    {
                        //Insert into M_ELPQR
                        lstM_ELPQRBase.Add(QuarterHourLoadProfileRawDataV1MappingHelper.MapInternalRejectedQuarterHourLoadProfileRawDataV1(item, UnitOfWork.Context));
                    }
                    else
                    {
                        //Insert into M_ILPQP
                        lstM_ILPQP.Add(QuarterHourLoadProfileRawDataV1MappingHelper.MapInternalQuarterHourLoadProfileRawDataV1(item, UnitOfWork.Context));
                    }
                }
                M_ILPQPDB.BulkInsert(lstM_ILPQP, UnitOfWork);
                M_ELPQRDB.BulkInsert(lstM_ELPQRBase, UnitOfWork);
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
                M_ELPQDB.DeleteItems(marker, UnitOfWork);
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
                M_ELPQDB.UnmarkForCleanup(marker, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}