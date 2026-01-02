using System;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Readings
{
    public class ReadingExportV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IReadingExportV1Repository
    {
        public int MarkForSendToValidationAndReconstructionModule(long marker, int maxItems)
        {
            try
            {
                return M_IREATDB.MarkItems(marker, maxItems, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int SendToValidationAndReconstructionModule(long marker)
        {
            try
            {
                var exportedItemsCount = M_IREATDB.ExportToM_IREE(marker, UnitOfWork);

                return exportedItemsCount;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UnmarkForCleanup(long cleanupMarker)
        {
            int affectedItems = M_IREATDB.UnmarkForCleanup(cleanupMarker, UnitOfWork);
            return affectedItems;
        }
    }
}