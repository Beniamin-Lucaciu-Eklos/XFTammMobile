using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPQx;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPQx
{
    public static partial class M_ELPQRDB
    {

        public static void BulkInsert(List<M_ELPQRBase> items, ITrnUnitOfWork uow)
        {
            try
            {
                ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                qb.BulkInsert(items, b => b.TargetTable("M_ELPQR"));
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

                qb.Append($"update M_ELPQR set PTAG = NULL where PTAG <= @PTAG ");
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

                qb.Append($"update {queryMaxItems} M_ELPQR set PTAG = @PTAG where DTV is NULL and PTAG is NULL and RSRC = @RSRC ");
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

        public static List<M_ELPQRaw> GetRecognizedItemsForProcessing(long marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder(uow.SlowQueryTimeout);

                qb.Append(@$"
                select distinct
	                    CODMSE, IDTLT
                into #TDIST
                from M_ELPQR
                where M_ELPQR.PTAG = @PTAG;

                select TDIST.CODMSE, TDIST.IDTLT, MSE.KSE, MSE.IDN
                into #TMSEKEYS
                from #TDIST TDIST
                inner join MSE on (MSE.CODMSE like '%' + TDIST.CODMSE + '%') or (TDIST.CODMSE like '%' + MSE.CODMSE + '%') 
                                 or ((MSE.IDTLT is not null) and ((MSE.IDTLT like '%' + TDIST.IDTLT + '%') 
                                                                  or (TDIST.IDTLT like '%' + MSE.IDTLT + '%')));

                select M_ELPQR.ID, M_ELPQR.CODMSE, M_ELPQR.IDTLT, M_ELPQR.DTQ, M_ELPQR.TYPQ, M_ELPQR.DTE, M_ELPQR.RSRC, M_ELPQR.TMZ,
                       TMSEKEYS.KSE KSE, TMSEKEYS.IDN IDN,
                       {string.Join(",", M_ILPQHelper.loadProfileValues.Select(tt => "M_ELPQR." + tt))} 
                from M_ELPQR 
                inner join #TMSEKEYS TMSEKEYS on TMSEKEYS.CODMSE = M_ELPQR.CODMSE and TMSEKEYS.IDTLT = M_ELPQR.IDTLT
                where M_ELPQR.PTAG = @PTAG
                ");

                qb.AddParam("PTAG", marker);

                return qb.Search<M_ELPQRaw>();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ELPQRaw>(ex, TrnDataOperation.Select, qb);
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

                qb.Append($"delete M_ELPQR where ID in ('{itemIds.SafeJoin("','")}') and PTAG = @PTAG ");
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

                qb.Append($"update M_ELPQR set DTV = @DTV, PTAG = NULL where PTAG = @PTAG ");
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
