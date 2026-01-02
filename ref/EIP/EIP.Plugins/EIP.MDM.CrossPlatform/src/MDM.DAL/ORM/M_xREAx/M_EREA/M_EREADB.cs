using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx
{
    public static partial class M_EREADB
    {
        public static M_EREA Create(M_EREA item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"insert into M_EREA (REQID, CODMSE, IDTLT, DTCL, TYPL, TLE, DTE, FVAL, FVALD, RSRC, VTOT, VR1, VR2, VR3, VR4, VR5, VR6, ORDC, TSRC) 
                    values (@REQID, @CODMSE, @IDTLT, @DTCL, @TYPL, @TLE, @DTE, @FVAL, @FVALD, @RSRC, @VTOT, @VR1, @VR2, @VR3, @VR4, @VR5, @VR6, @ORDC, @TSRC)");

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

        public static void BulkInsert(List<M_EREA> items, ITrnUnitOfWork uow)
        {
            try
            {
                ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                qb.BulkInsert(items, b => b.TargetTable("M_EREA"));
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, null);
                throw;
            }
        }

        public static int MarkNewItems(long marker, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();
                string queryMaxItems = maxItems > 0 ? $"top ({maxItems})" : string.Empty;

                qb.Append($@"update {queryMaxItems} M_EREA set PTAG = @PTAG where PTAG IS NULL");
                qb.AddParam("PTAG", marker);

                return qb.Execute();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_EREA>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int ProcessItems(long marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();
                int affectedRowsCount = 0;

                qb.Append($@"
                    select distinct M_EREA.CODMSE, M_EREA.IDTLT, M_EREA.DTCL, M_EREA.DTE, M_EREA.FVAL, M_EREA.RSRC, M_EREA.TLE, 
                        M_EREA.TYPL, M_EREA.FVALD, M_EREA.VTOT, M_EREA.VR1, M_EREA.VR2, M_EREA.VR3, M_EREA.VR4, M_EREA.VR5, M_EREA.VR6, M_EREA.TSRC, @FSTN FST, coalesce(MSE_IDTLT.KSE, MSE_CODMSE.KSE, @NOKEY) KSE, coalesce(MSE_IDTLT.IDN, MSE_CODMSE.IDN, @NOIDN) IDN, M_EREA.REQID, M_EREA.ORDC
                    into #T
                    from M_EREA 
                    left join MSE MSE_CODMSE on MSE_CODMSE.CODMSE = M_EREA.CODMSE 
                    left join MSE MSE_IDTLT on MSE_IDTLT.IDTLT = M_EREA.IDTLT
                    where M_EREA.PTAG = @PTAG;
                    BEGIN TRY
                        insert into M_IREAP (IDN, KSE, DTCL, DTE, FVAL, RSRC, TLE, TYPL, FVALD, VTOT, VR1, VR2, VR3, VR4,VR5,VR6, TSRC, FST, REQID, ORDC, UCD)
                        select distinct M_EREA.IDN, M_EREA.KSE, M_EREA.DTCL, M_EREA.DTE, M_EREA.FVAL, M_EREA.RSRC, M_EREA.TLE, M_EREA.TYPL, M_EREA.FVALD, M_EREA.VTOT, M_EREA.VR1, M_EREA.VR2, M_EREA.VR3, M_EREA.VR4, M_EREA.VR5, M_EREA.VR6, M_EREA.TSRC, M_EREA.FST, M_EREA.REQID, M_EREA.ORDC, @UCD UCD
                        from #T M_EREA inner join SINFO on M_EREA.IDN = SINFO.IDN
                        where M_EREA.IDN <> @NOIDN;

                        insert into M_EREAR (CODMSE, IDTLT, DTCL, TYPL, TLE, TSRC, DTE, FVAL, FVALD, RSRC, VTOT, VR1, VR2, VR3, VR4, VR5, VR6, UCD, REQID, ORDC)
                        select CODMSE, IDTLT, DTCL, TYPL, TLE, TSRC, DTE, FVAL, FVALD, RSRC, VTOT, VR1, VR2, VR3, VR4, VR5, VR6, @UCD UCD, REQID, ORDC
                        from #T T
                        where T.IDN = @NOIDN;
                    END TRY
                    BEGIN CATCH
                        THROW
                    END CATCH;
                ");

                qb.AddParam("PTAG", marker);
                qb.AddParam("NOIDN", ORMConstants.IDNForUnmappedItems);
                qb.AddParam("NOKEY", ORMConstants.Key6DigitsForUnmappedItems);
                qb.AddParam("FSTN", MdmReadingStatus.New.GetDbValue());
                qb.AddParam("UCD", DateTime.Now, StringDateMode.yyyyMMddHHmmss);
                affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_EREA>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int DeleteItems(long marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"delete from M_EREA where PTAG = @PTAG ");
                qb.AddParam("PTAG", marker);

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_EREA>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int DeleteItems(Guid reqID, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"delete from M_EREA where REQID = @REQID ");
                qb.AddParam("REQID", reqID);

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_EREA>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int UnmarkForCleanup(long cleanupTag, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();
                int affectedRowsCount = 0;

                qb.Append($"update M_EREA set PTAG = NULL where PTAG <= @PTAG ");
                qb.AddParam("PTAG", cleanupTag);

                affectedRowsCount += qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static List<M_EREA> Search(ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();
                qb.Append(@"SELECT * FROM M_EREA");

                List<M_EREA> items = qb.Search<M_EREA>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_EREA>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }
    }
}