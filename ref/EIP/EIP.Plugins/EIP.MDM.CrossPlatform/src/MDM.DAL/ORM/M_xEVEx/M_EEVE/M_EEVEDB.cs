using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx
{
    public static class M_EEVEDB
    {
        public static M_EEVE Load(M_EEVEKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_EEVE>();
                qb.AddFilterClause(key);

                M_EEVE item = qb.Load<M_EEVE>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static M_EEVE Insert(M_EEVE item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"insert into M_EEVE (CODMSE, IDTLT, EGID, DTE, MCODE, MDES, TMG, EQUE, DTR, RSRC, DTC, FINFO, PROG) 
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

        public static void BulkInsert(List<M_EEVE> items, ITrnUnitOfWork uow)
        {
            try
            {
                ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                qb.BulkInsert(items, b => b.TargetTable("M_EEVE"));
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, null);
                throw;
            }
        }


        public static int MarkItems(long marker, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();
                string queryMaxItems = maxItems > 0 ? $"top ({maxItems})" : string.Empty;

                qb.Append($@"update {queryMaxItems} M_EEVE set PTAG = @PTAG where PTAG is null ");
                qb.AddParam("PTAG", marker);

                return qb.Execute();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_EEVE>(ex, TrnDataOperation.Undefined, qb);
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
                    select coalesce(MSE_IDTLT.kse, MSE_CODMSE.kse, @NOKEY) as KSE, coalesce(MSE_IDTLT.idn, MSE_CODMSE.idn, @NOIDN) as IDN, M_EEVE.CODMSE, M_EEVE.IDTLT, M_EEVE.EGID, M_EEVE.DTE, M_EEVE.MCODE, M_EEVE.MDES, M_EEVE.TMG, M_EEVE.EQUE, M_EEVE.DTR, M_EEVE.RSRC, M_EEVE.DTC, M_EEVE.FINFO, M_EEVE.PROG, @NOKEY as KUT
                    into #T
                    from M_EEVE 
                    left join MSE MSE_CODMSE on MSE_CODMSE.CODMSE = M_EEVE.CODMSE 
                    left join MSE MSE_IDTLT on MSE_IDTLT.IDTLT = M_EEVE.IDTLT
                    where M_EEVE.PTAG = @PTAG;

                    update A set A.KUT = MMU.KUT
                    from #T as A
                    left join MMU on MMU.IDN = A.IDN and MMU.KSE = A.KSE and substring(A.DTE, 1, 8) between MMU.DMON and MMU.DMOF;

                    insert into M_EEVER (CODMSE, IDTLT, EGID, DTE, MCODE, MDES, TMG, EQUE, DTR, RSRC, DTC, FINFO, PROG, UCD)
                    select CODMSE, IDTLT, EGID, DTE, MCODE, MDES, TMG, EQUE, DTR, RSRC, DTC, FINFO, PROG, @UCD
                    from #T 
                    where IDN = @NOIDN;

                    insert into M_IEVEP (FST, IDN, KSE, EGID, DTE, MCODE, MDES, TMG, EQUE, KUT, DTR, RSRC, DTC, FINFO, PROG, UCD)
                    select @FSTN, IDN, KSE, EGID, DTE, MCODE, MDES, TMG, EQUE, KUT, DTR, RSRC, DTC, FINFO, PROG, @UCD
                    from #T
                    where IDN <> @NOIDN;
                ");
                qb.AddParam("PTAG", marker);
                qb.AddParam("NOIDN", ORMConstants.IDNForUnmappedItems);
                qb.AddParam("NOKEY", ORMConstants.Key6DigitsForUnmappedItems);
                qb.AddParam("FSTN", MdmDeviceEventProcessingStatus.New.GetDbValue());
                qb.AddParam("UCD", DateTime.Now, StringDateMode.yyyyMMddHHmmss);

                affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_EEVE>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int DeleteItems(long marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"delete from M_EEVE where PTAG = @PTAG ");
                qb.AddParam("PTAG", marker);

                int affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_EEVE>(ex, TrnDataOperation.Undefined, qb);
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

                qb.Append($"update M_EEVE set PTAG = NULL where PTAG <= @PTAG ");
                qb.AddParam("PTAG", cleanupTag);

                affectedRowsCount += qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static List<M_EEVE> Search(ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();
                qb.Append(@"SELECT * FROM M_EEVE");

                List<M_EEVE> items = qb.Search<M_EEVE>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_EEVE>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }
    }
}
