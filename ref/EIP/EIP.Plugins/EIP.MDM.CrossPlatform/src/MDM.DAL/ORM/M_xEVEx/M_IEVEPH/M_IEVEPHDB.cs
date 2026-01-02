using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx
{
    public static class M_IEVEPHDB
    {
        public static M_IEVEPH Load(M_IEVEPHKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_IEVEPH>();
                qb.AddFilterClause(key);

                M_IEVEPH item = qb.Load<M_IEVEPH>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static void BulkInsert(List<M_IEVEPH> items, ITrnUnitOfWork uow)
        {
            try
            {
                ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                qb.BulkInsert(items, b => b.TargetTable("M_IEVEPH"));
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, null);
                throw;
            }
        }

        public static int Insert(long marker, MdmDeviceEventProcessingStatus currentStatus, MdmDeviceEventProcessingStatus newStatus, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder(uow.SlowQueryTimeout);

                qb.Append($@"
                    insert into M_IEVEPH (ID, DTP, FSTO, FSTN, IDN, KSE, EGID, DTE, MCODE, EQUE)
                    select M_IEVEP.ID, @DTNOW, @FSTCUR, @FSTNEW, M_IEVEP.IDN, M_IEVEP.KSE, M_IEVEP.EGID, M_IEVEP.DTE, M_IEVEP.MCODE, M_IEVEP.EQUE
                    from M_IEVEP
                    where M_IEVEP.PTAG = @PTAG and M_IEVEP.FST = @FSTCUR 
                ");
                qb.AddParam("PTAG", marker);
                qb.AddParam("FSTCUR", currentStatus.GetDbValue());
                qb.AddParam("FSTNEW", newStatus.GetDbValue());
                qb.AddParam("DTNOW", DateTime.Now, StringDateMode.yyyyMMddHHmmss);

                int insertedRowsCount = qb.Execute();
                return insertedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_IEVEPH>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int Insert(M_IEVEP item, MdmDeviceEventProcessingStatus currentStatus, MdmDeviceEventProcessingStatus newStatus, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder(uow.SlowQueryTimeout);

                qb.Append($@"
                    insert into M_IEVEPH (ID, DTP, FSTO, FSTN, IDN, KSE, EGID, DTE, MCODE, EQUE) 
                    values (@ID, @DTP, @FSTO, @FSTN, @IDN, @KSE, @EGID, @DTE, @MCODE, @EQUE)
                ");
                qb.AddParam("ID", item.ID);
                qb.AddParam("DTP", item.UCD, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam("FSTO", currentStatus.GetDbValue());
                qb.AddParam("FSTN", newStatus.GetDbValue());
                qb.AddParam("IDN", item.IDN);
                qb.AddParam("KSE", item.KSE);
                qb.AddParam("EGID", item.EGID);
                qb.AddParam("DTE", item.DTE, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam("MCODE", item.MCODE);
                qb.AddParam("EQUE", item.EQUE);

                int insertedRowsCount = qb.Execute();
                return insertedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_IEVEPH>(ex, TrnDataOperation.Insert, qb);
                throw;
            }
        }

        public static int Cleanup(uint thresholdDays, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);
                qb = uow.CreateQueryBuilder();

                qb.Append($@"
                    delete {queryMaxItems} M_IEVEPH
                    from M_IEVEPH
                    where DTE < @DELETE_BEFORE
                ");
                qb.AddParam("DELETE_BEFORE", DateTime.Now.AddDays(-thresholdDays), StringDateMode.yyyyMMdd);

                var affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_IEVEPH>(ex, TrnDataOperation.Delete, qb);
                throw;
            }
        }
    }
}
