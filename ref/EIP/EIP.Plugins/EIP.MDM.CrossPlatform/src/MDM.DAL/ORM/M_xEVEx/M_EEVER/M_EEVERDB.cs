using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx
{
    public static class M_EEVERDB
    {
        public static M_EEVER Load(M_EEVERKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_EEVER>();
                qb.AddFilterClause(key);

                M_EEVER item = qb.Load<M_EEVER>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static M_EEVER Insert(M_EEVER item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"insert into M_EEVER (CODMSE, IDTLT, EGID, DTE, MCODE, MDES, TMG, EQUE, DTR, RSRC, DTC, FINFO, PROG) 
                    values (@CODMSE, @IDTLT, @EGID, @DTE, @MCODE, @MDES, @TMG, @EQUE, @DTR, @RSRC, @DTC, @FINFO, @PROG)");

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
                {
                    throw;
                }
            }
        }

        public static void BulkInsert(List<M_EEVER> items, ITrnUnitOfWork uow)
        {
            try
            {
                ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                qb.BulkInsert(items, b => b.TargetTable("M_EEVER"));
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, null);
                throw;
            }
        }

        public static int UnmarkForCleanup(long cleanupTag, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();
                int affectedRowsCount;

                qb.Append($"update M_EEVER set PTAG = NULL where PTAG <= @PTAG ");
                qb.AddParam("PTAG", cleanupTag);

                affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static int MarkMobileItemsToVerify(long marker, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                int affectedRowsCount;
                qb = uow.CreateQueryBuilder();
                string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);

                qb.Append($"update {queryMaxItems} M_EEVER set PTAG = @PTAG where DTV is NULL and PTAG is NULL and RSRC = @RSRC ");
                qb.AddParam("PTAG", marker);
                qb.AddParam("RSRC", MdmExternalDataSource.Mobile);

                affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static List<M_EEVE_IMPORT_REJECTED> GetRecognizedItemsForProcessing(long marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder(uow.SlowQueryTimeout);

                qb.Append(@$"
                select distinct
                       CODMSE, IDTLT
                into #TDIST
                from M_EEVER
                where M_EEVER.PTAG = @PTAG;

                select TDIST.CODMSE, TDIST.IDTLT, MSE.KSE, MSE.IDN
                into #TMSEKEYS
                from #TDIST TDIST
                inner join MSE on (MSE.CODMSE like '%' + TDIST.CODMSE + '%') or (TDIST.CODMSE like '%' + MSE.CODMSE + '%') 
                                  or ((MSE.IDTLT is not null) and ((MSE.IDTLT like '%' + TDIST.IDTLT + '%') 
                                                                   or (TDIST.IDTLT like '%' + MSE.IDTLT + '%')));
                
                select M_EEVER.ID, M_EEVER.DTE, M_EEVER.CODMSE, M_EEVER.IDTLT, M_EEVER.EGID, M_EEVER.MCODE, M_EEVER.EQUE, M_EEVER.MDES, M_EEVER.TMG, M_EEVER.PROG, M_EEVER.DTR, M_EEVER.RSRC, M_EEVER.DTC, M_EEVER.FINFO, M_EEVER.UCD, TMSEKEYS.KSE KSE, TMSEKEYS.IDN IDN, coalesce(MMU.KUT, @NOKEY) as KUT
                from M_EEVER 
                inner join #TMSEKEYS TMSEKEYS on TMSEKEYS.CODMSE = M_EEVER.CODMSE and TMSEKEYS.IDTLT = M_EEVER.IDTLT
                left join MMU on MMU.IDN = TMSEKEYS.IDN and MMU.KSE = TMSEKEYS.KSE and substring(M_EEVER.DTE, 1, 8) between MMU.DMON and MMU.DMOF
                where M_EEVER.PTAG = @PTAG;
                ");

                qb.AddParam("PTAG", marker);
                qb.AddParam("NOKEY", ORMConstants.Key6DigitsForUnmappedItems);

                return qb.Search<M_EEVE_IMPORT_REJECTED>();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_EEVE_IMPORT_REJECTED>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static int DeleteVerifiedImported(IEnumerable<long> itemIds, long marker, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();
                int affectedRowsCount;

                qb.Append($"delete M_EEVER where ID in ('{itemIds.SafeJoin("','")}') and PTAG = @PTAG ");
                qb.AddParam("PTAG", marker);

                affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Delete, qb);
                throw;
            }
        }

        public static int UpdateVerificationDateAndUnmark(long marker, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();
                int affectedRowsCount;

                qb.Append($"update M_EEVER set DTV = @DTV, PTAG = NULL where PTAG = @PTAG ");
                qb.AddParam("DTV", DateTime.Now, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam("PTAG", marker);

                affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }
    }
}
