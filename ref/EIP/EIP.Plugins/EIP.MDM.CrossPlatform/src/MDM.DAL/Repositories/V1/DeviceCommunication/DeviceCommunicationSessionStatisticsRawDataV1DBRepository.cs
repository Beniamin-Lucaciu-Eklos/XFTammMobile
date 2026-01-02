using System;
using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceCommunication
{
    public partial class DeviceCommunicationSessionStatisticsRawDataV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IDeviceCommunicationSessionStatisticsRawDataV1Repository
    {
        public InternalDeviceCommunicationSessionStatisticsRawDataV1 Create(InternalDeviceCommunicationSessionStatisticsRawDataV1 dto)
        {
            try
            {
                M_ECOMD mded = DeviceCommunicationSessionStatisticsRawDataV1MappingHelper.MapDeviceCommunicationSessionStatisticsRawDataV1(dto, UnitOfWork.Context);

                mded = M_ECOMDDB.Create(mded, UnitOfWork);

                return dto;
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
                return M_ECOMDDB.MarkNewItems(marker, maxItems, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ImportItemsForProcessing(long marker)
        {
            try
            {
                M_ECOMDDB.ImportNewDeviceCommunicationProcessingItems(marker, UnitOfWork);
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
                M_ECOMDDB.DeleteItems(marker, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void UnmarkItems(List<long> markers)
        {
            try
            {
                M_ECOMDDB.UnmarkItems(markers, UnitOfWork);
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
                M_ECOMDDB.UnmarkForCleanup(marker, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}