using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Data;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xDEDx
{
    public class M_IDEDTDB
    {
        public static List<M_IDEDT_Ext> MarkForExport(long marker, int maxItems, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                List<M_IDEDT_Ext> items = new List<M_IDEDT_Ext>();

                string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);

                qb = uow.CreateQueryBuilder(uow.SlowQueryTimeout);
                qb.Append($@"update {queryMaxItems} M_IDEDT set PTAG = {marker} output inserted.*, MMU.CODMSE, UTE.CODUTE
                   from M_IDEDT
                   inner join MMU on MMU.IDN = M_IDEDT.IDN and MMU.KSE = M_IDEDT.KSE and KMU =
                   (
                   select top 1 KMU from MMU
                   where MMU.IDN = M_IDEDT.IDN and MMU.KSE = M_IDEDT.KSE
                   and substring(M_IDEDT.DTA,1,8) >= MMU.DMON and substring(M_IDEDT.DTA,1,8) <= MMU.DMOF
                   order by KMU desc
                   ) 
                   inner join UTE on UTE.IDN = MMU.IDN and UTE.KUT = MMU.KUT
                   where M_IDEDT.PTAG is null and M_IDEDT.DTS <= @DTNOW
                ");
                qb.AddParam("DTNOW", DateTime.Now, StringDateMode.yyyyMMddHHmmss);

                items = qb.ExecuteWithOutput<M_IDEDT_Ext>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static int Unmark(List<string> markers, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                // NOTE: M_IDEDT.PTAG is an integer
                qb.Append($"update M_IDEDT set PTAG = NULL where M_IDEDT.PTAG in ({string.Join(",", markers)}) ");

                int affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static int UnmarkForCleanup(string cleanupTag, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"update M_IDEDT set PTAG = NULL where M_IDEDT.PTAG <= '{cleanupTag}' ");

                int affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static int Delete(IEnumerable<long> midedtIds, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (midedtIds.IsNullOrEmpty())
                {
                    return 0;
                }

                qb = uow.CreateQueryBuilder();

                var idList = midedtIds.ToList();
                qb.Append($"delete M_IDEDT where M_IDEDT.ID in ({idList.SafeJoin(",")}) ");

                int affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Delete, qb);
                throw;
            }
        }

        public static int InsertItemsToExport(long marker, IEnumerable<string> internalEnabledCompanyIds, List<string> dataCodesToExport, MdmDeviceDataDestinationType destination, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (internalEnabledCompanyIds.IsNullOrEmpty() || dataCodesToExport.IsNullOrEmpty())
                {
                    return 0;
                }

                qb = uow.CreateQueryBuilder();

                var idnList = internalEnabledCompanyIds.Select(idn => $"'{idn}'").ToList();
                var codesList = dataCodesToExport.Select(code => $"'{code}'").ToList();

                qb.Append($@"insert into M_IDEDT (TDEST, DTS, IDN, KSE, CODE, DTA, DTE, DTC, RSRC, TSRC, CAT, VAL, UOM, UCD)
                             select @DEST, @DTNOW, M_IDEDP.IDN, M_IDEDP.KSE, M_IDEDP.CODE, M_IDEDP.DTA, M_IDEDP.DTE, M_IDEDP.DTC,
                             M_IDEDP.RSRC, M_IDEDP.TSRC, M_IDEDP.CAT, M_IDEDP.VAL, M_IDEDP.UOM, @DTNOW
                             from M_IDEDP
                             where PTAG = @PTAG
                               and IDN in ({idnList.SafeJoin(",")})
                               and CODE in ({codesList.SafeJoin(",")}) ");
                qb.AddParam("DTNOW", DateTime.Now, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam("DEST", destination.GetDbValue());
                qb.AddParam("PTAG", marker);

                int affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb);
                throw;
            }
        }
    }
}
