using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xDEDx
{
    public static class M_EDEDDB
    {
        public static M_EDED Create(M_EDED item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();
                qb.Append(
                    @"insert into M_EDED (CODE, CODMSE, IDTLT, DTA, DTE,  TSTORE, DTC, RSRC, TSRC, CAT, VAL, UOM)
                        values (@CODE, @CODMSE, @IDTLT, @DTA, @DTE, @TSTORE, @DTC, @RSRC, @TSRC, @CAT, @VAL, @UOM)");

                qb.AddParams(item);
                qb.Execute();

                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb, item);

                if (uow.Context.Data.IsUniqueConstraintViolatedException(ex))
                    return item;
                else
                    throw;
            }
        }

        public static int MarkNewItems(string marker, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);
                qb = uow.CreateQueryBuilder();

                // Assign PTAG to each whole group of rows referring to the same device/code
                // To avoid deadlocks, select into temporary T and then check again that PTAG is null.
                // NOTE: the update is not limited to maxItems so that the whole groups are taken. Generally every group is made up of a single element so the total number of item should be not much greater than maxItem.
                qb.Append($@" 
                    select M_EDED.ID
                    into #T
                    from M_EDED 
                    inner join (select distinct {queryMaxItems} CODE, CODMSE, IDTLT 
                                from M_EDED 
                                where PTAG is null) mededGroup 
                    on M_EDED.CODMSE = mededGroup.CODMSE and M_EDED.IDTLT = mededGroup.IDTLT and M_EDED.CODE = mededGroup.CODE;

                    update M_EDED set PTAG = @PTAG 
                    from M_EDED 
                    inner join #T as T on M_EDED.ID = T.ID
                    where M_EDED.PTAG is null
                ");
                qb.AddParam("PTAG", marker);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_EDED>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static List<M_EDED_ImportProcessing> GetMarkedItems(string marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder(uow.SlowQueryTimeout);

                qb.Append(@$"
                    select distinct 
                        M_EDED.CODE, M_EDED.CODMSE, M_EDED.IDTLT, M_EDED.DTA, M_EDED.DTE, M_EDED.TSTORE, M_EDED.DTC, M_EDED.RSRC, M_EDED.TSRC, M_EDED.CAT, M_EDED.VAL, M_EDED.UOM, coalesce(MSE_IDTLT.KSE, MSE_CODMSE.KSE, @NOKEY) KSE, coalesce(MSE_IDTLT.IDN, MSE_CODMSE.IDN, @NOIDN) IDN
                    from M_EDED 
                    left join MSE MSE_CODMSE on MSE_CODMSE.CODMSE = M_EDED.CODMSE
                    left join MSE MSE_IDTLT on MSE_IDTLT.IDTLT = M_EDED.IDTLT
                    where PTAG = @PTAG ");

                qb.AddParam("PTAG", marker);
                qb.AddParam("NOIDN", ORMConstants.IDNForUnmappedItems);
                qb.AddParam("NOKEY", ORMConstants.Key6DigitsForUnmappedItems);

                return qb.Search<M_EDED_ImportProcessing>();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_EDED_ImportProcessing>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static int DeleteItems(string marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"delete from M_EDED where PTAG = '{marker}' ");
                int affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_EDED>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int UnmarkForCleanup(string cleanupMarker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"update M_EDED set PTAG = null where PTAG <= '{ cleanupMarker }' ");

                return qb.Execute(); ;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }
    }
}