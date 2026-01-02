using System;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_EPROCD;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands
{
    public class CommandRawDataV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, ICommandRawDataV1Repository
    {
        public InternalCommandRawDataV1 Create(InternalCommandRawDataV1 dto)
        {
            try
            {
                M_EPROCD mprocd = CommandRawDataV1MappingHelper.MapInternalCommandRawDataV1(dto, UnitOfWork.Context);

                mprocd = M_EPROCDDB.Create(mprocd, UnitOfWork);

                var dtoCreated = dto;
                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int Mark(long marker, int maxItems)
        {
            try
            {
                int affectedItems = M_EPROCDDB.Mark(marker, maxItems, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int Import(long marker)
        {
            try
            {
                int affectedItems = M_EPROCDDB.Import(marker, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UnmarkForCleanup(long marker)
        {
            try
            {
                int affectedItems = M_EPROCDDB.UnmarkForCleanup(marker, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int Delete(long marker)
        {
            try
            {
                int affectedItems = M_EPROCDDB.Delete(marker, UnitOfWork);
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