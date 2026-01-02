using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx
{
    public static class M_EREARDB
    {
        public static int UnmarkForCleanup(long cleanupTag, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();
                int affectedRowsCount;

                qb.Append($"update M_EREAR set PTAG = NULL where PTAG <= @PTAG ");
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

                qb.Append($"update {queryMaxItems} M_EREAR set PTAG = @PTAG where DTV is NULL and PTAG is NULL and RSRC = @RSRC ");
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

        public static List<M_EREARaw> GetRecognizedItemsForProcessing(long marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder(uow.SlowQueryTimeout);

                qb.Append(@$"
                select distinct
                       CODMSE, IDTLT
                into #TDIST
                from M_EREAR
                where M_EREAR.PTAG = @PTAG;

                select TDIST.CODMSE, TDIST.IDTLT, MSE.KSE, MSE.IDN
                into #TMSEKEYS
                from #TDIST TDIST
                inner join MSE on (MSE.CODMSE like '%' + TDIST.CODMSE + '%') or (TDIST.CODMSE like '%' + MSE.CODMSE + '%') 
                                  or ((MSE.IDTLT is not null) and ((MSE.IDTLT like '%' + TDIST.IDTLT + '%') 
                                                                   or (TDIST.IDTLT like '%' + MSE.IDTLT + '%')));
                
                select M_EREAR.ID, M_EREAR.CODMSE, M_EREAR.IDTLT, M_EREAR.DTCL, M_EREAR.DTE, M_EREAR.FVAL, M_EREAR.RSRC, M_EREAR.TLE, M_EREAR.TYPL, M_EREAR.FVALD, M_EREAR.VTOT, M_EREAR.VR1, M_EREAR.VR2, M_EREAR.VR3, M_EREAR.VR4, M_EREAR.VR5, M_EREAR.VR6, M_EREAR.TSRC, M_EREAR.REQID, M_EREAR.ORDC, TMSEKEYS.KSE KSE, TMSEKEYS.IDN IDN
                from M_EREAR 
                inner join #TMSEKEYS TMSEKEYS on TMSEKEYS.CODMSE = M_EREAR.CODMSE and TMSEKEYS.IDTLT = M_EREAR.IDTLT
                where M_EREAR.PTAG = @PTAG;
                ");

                qb.AddParam("PTAG", marker);

                return qb.Search<M_EREARaw>();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_EREARaw>(ex, TrnDataOperation.Select, qb);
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

                qb.Append($"delete M_EREAR where ID in ('{itemIds.SafeJoin("','")}') and PTAG = @PTAG ");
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

                qb.Append($"update M_EREAR set DTV = @DTV, PTAG = NULL where PTAG = @PTAG ");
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
