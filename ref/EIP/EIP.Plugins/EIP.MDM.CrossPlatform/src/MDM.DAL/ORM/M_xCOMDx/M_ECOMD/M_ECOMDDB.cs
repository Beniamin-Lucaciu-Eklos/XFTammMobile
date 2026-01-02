using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx
{
    public static class M_ECOMDDB
    {
        public static M_ECOMD Create(M_ECOMD item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();
                qb.Append(
                    @"insert into M_ECOMD (SRC, DTC, DTE, FST, GRA, MOD, PRX, PTX, BRX, BTX, DUR, BMK, HESTKT)
                        values (@SRC, @DTC, @DTE, @FST, @GRA, @MOD, @PRX, @PTX, @BRX, @BTX, @DUR, @BMK, @HESTKT)");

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

        public static int MarkNewItems(long marker, int maxItems, ITrnUnitOfWork uow)
        {
            string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                // Assign PTAG to each whole group of rows referring to the same source/communication date
                // To avoid deadlocks, select into temporary T and then check again that PTAG is null.
                // NOTE: the update is not limited to maxItems so that the whole groups are taken. Generally every group is made up of a single element so the total number of items should be not much greater than maxItems.
                qb.Append($@" 
                    select M_ECOMD.ID
                    into #T
                    from M_ECOMD 
                    inner join (select distinct {queryMaxItems} DTC, SRC 
                                from M_ECOMD 
                                where PTAG is null) mecomdGroup 
                    on M_ECOMD.DTC = mecomdGroup.DTC and M_ECOMD.SRC = mecomdGroup.SRC;

                    update M_ECOMD set PTAG = @PTAG 
                    from M_ECOMD 
                    inner join #T as T on M_ECOMD.ID = T.ID
                    where M_ECOMD.PTAG is null
                ");
                qb.AddParam("PTAG", marker);

                int affectedRowsCount = (int)Math.Ceiling(qb.Execute() / 2.0f);
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ECOMD>(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static int ImportNewDeviceCommunicationProcessingItems(long marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder(uow.SlowQueryTimeout);

                qb.Append($@"
                    select M_ECOMD.ID, coalesce(MSE_IDTLT.kse, MSE_CODMSE.kse, '{ORMConstants.Key6DigitsForUnmappedItems}') KSE, coalesce(MSE_IDTLT.idn, MSE_CODMSE.idn, '{ORMConstants.IDNForUnmappedItems}') IDN
                    into #T
                    from M_ECOMD 
                    left join MSE MSE_CODMSE on MSE_CODMSE.CODMSE = M_ECOMD.SRC 
                    left join MSE MSE_IDTLT on MSE_IDTLT.IDTLT = M_ECOMD.SRC
                    where PTAG = @PTAG;

                    insert into M_ICOMDP (FST, DC, TC, SRC, IDN, KSE, DTE, FSTC, GRA, MOD, PRX, PTX, BRX, BTX, DUR, BMK, HESTKT, UCD)
                    select @FSTN, substring(M_ECOMD.DTC, 1,8) DC, substring(M_ECOMD.DTC, 9, 6) TC, M_ECOMD.SRC, T.IDN, T.KSE, M_ECOMD.DTE, M_ECOMD.FST, M_ECOMD.GRA, M_ECOMD.MOD, M_ECOMD.PRX, M_ECOMD.PTX, M_ECOMD.BRX, M_ECOMD.BTX, M_ECOMD.DUR, M_ECOMD.BMK, M_ECOMD.HESTKT, @UCD
                    from #T as T
                    inner join M_ECOMD on T.ID = M_ECOMD.ID;
                ");

                qb.AddParam("PTAG", marker);
                qb.AddParam("FSTN", MdmDeviceCommunicationStatus.New.GetDbValue());
                qb.AddParam("UCD", DateTime.Now, StringDateMode.yyyyMMddHHmmss);

                int insertedRowsCount = (int)Math.Ceiling(qb.Execute() / 2.0f);
                return insertedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ECOMD>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int DeleteItems(long marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                //We delete also duplicated items (not imported)
                qb.Append($"delete from M_ECOMD where PTAG = @PTAG ");
                qb.AddParam("PTAG", marker);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ECOMD>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }
        public static int UnmarkForCleanup(long cleanupMarker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"update M_ECOMD set PTAG = null where PTAG <= @PTAG ");
                qb.AddParam("PTAG", cleanupMarker);

                return qb.Execute(); ;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static int UnmarkItems(List<long> markers, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();
                qb.Append($"update M_ECOMD set PTAG = null where PTAG in ('{string.Join("','", markers)}') ");
                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ECOMD>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }
    }
}