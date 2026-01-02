using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROC;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROCLOG
{
    public static class M_PROCLOGDB
    {
        public static M_PROCLOG Load(M_PROCLOGKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_PROCLOG>();
                qb.AddFilterClause(key);

                M_PROCLOG item = qb.Load<M_PROCLOG>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<M_PROCLOG> Search(M_PROCKEY keyMProc, TrnModelKeyArrayFilter<M_PROCLOGKEY> key, TrnStringArrayFilter phs, TrnStringArrayFilter dkey, TrnEnumFilter<MdmWorkOrderStatus> fst, TrnDateTimeFilter dts, TrnDateTimeFilter dtr, TrnStringFilter src, TrnStringFilter trg, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {

                if (!keyMProc.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, keyMProc);


                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"select L.*
                    from M_PROCLOG L
                    inner join M_PROC P on P.IDN = L.IDN and P.KPROC = L.KPROC
                    where 1=1");

                qb.AddFilterClause(key, "L");
                qb.AddFilterClause(keyMProc, "P");

                qb.AddFilterClause(phs, "L.PHS");
                qb.AddFilterClause(dkey, "L.DKEY");
                qb.AddFilterClause(fst, "L.FST");
                qb.AddFilterClause(dts, StringDateMode.yyyyMMddHHmmss, "L.DTS");
                qb.AddFilterClause(dtr, StringDateMode.yyyyMMddHHmmss, "L.DTR");
                qb.AddFilterClause(src, "L.SRC");
                qb.AddFilterClause(trg, "L.TRG");

                qb.ApplyTopClause(maxItems);

                List<M_PROCLOG> items = qb.Search<M_PROCLOG>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_PROCLOG>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        private static void Normalize(M_PROCLOG item)
        {
            if (!item.FSTD.IsNullOrWhiteSpace() && item.FSTD.Length > 255)
                item.FSTD = item.FSTD.Substring(0, 252) + "...";

            if (item.UCS.IsNullOrWhiteSpace())
                item.UCS = "ND";
        }

        public static M_PROCLOG Create(M_PROCLOG item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                Normalize(item);

                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"insert into M_PROCLOG (IDN, KPROC, PHS, DKEY, DTS, DTR, SRC, TRG, FST, FSTD, UCS) 
                    values (@IDN, @KPROC, @PHS, @DKEY, @DTS, @DTR, @SRC, @TRG, @FST, @FSTD, @UCS)");

                qb.AddParams(item);
                qb.Execute();

                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb, item);
                throw;
            }
        }

        public static M_PROCLOG Update(M_PROCLOG item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                Normalize(item);

                qb = uow.CreateQueryBuilder();

                qb.Append(@"update M_PROCLOG set FST = @FST, FSTD = @FSTD, DTR = @DTR, UCS = @UCS where IDN = @IDN and KPROC = @KPROC and PHS = @PHS and DKEY = @DKEY and DTS = @DTS");

                qb.AddParams(item);

                int affectedRowsCount = qb.Execute();
                if (affectedRowsCount != 1)
                    return null;

                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb, item);
                throw;
            }
        }

        public static int Delete(M_PROCLOGKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();
                qb.Append("delete from M_PROCLOG where where IDN = @IDN and KPROC = @KPROC and PHS = @PHS and DKEY = @DKEY and DTS = @DTS");
                qb.AddParams(key);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Delete, qb, key);
                throw;
            }
        }
    }
}