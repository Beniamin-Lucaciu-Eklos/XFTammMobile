using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx
{
    public static class M_IEVEPDB
    {
        public static M_IEVEP Load(M_IEVEPKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_IEVEP>();
                qb.AddFilterClause(key);

                M_IEVEP item = qb.Load<M_IEVEP>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static M_IEVEP Insert(M_IEVEP item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"
                    insert into M_IEVEP (FST, IDN, KSE, EGID, DTE, MCODE, MDES, TMG, EQUE, DTR, RSRC, DTC, FINFO, PROG, UCD)
                    values (@FST, @IDN, @KSE, @EGID, @DTE, @MCODE, @MDES, @TMG, @EQUE, @DTR, @RSRC, @DTC, @FINFO, @PROG, @UCD)
                ");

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

        public static void BulkInsert(List<M_IEVEP> items, ITrnUnitOfWork uow)
        {
            try
            {
                ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                qb.BulkInsert(items, b => b.TargetTable("M_IEVEP"));
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, null);
                throw;
            }
        }

        public static int MarkItems(long marker, int maxItems, MdmDeviceEventProcessingStatus status, ITrnUnitOfWork uow)
        {
            string queryMaxItems = maxItems > 0 ? $"top ({maxItems})" : string.Empty;

            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@" update {queryMaxItems} M_IEVEP set PTAG = @PTAG where PTAG is null and FST = @FST ");
                qb.AddParam("PTAG", marker);
                qb.AddParam("FST", status);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static List<M_IEVEP_ALM> GetMarkedItemsForAlarmProcessing(long marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@$"
                    select M_IEVEP.ID, M_IEVEP.IDN, M_IEVEP.KSE, M_IEVEP.EGID, MSE.KS
                    from M_IEVEP
                    inner join MSE on M_IEVEP.IDN = MSE.IDN and M_IEVEP.KSE = MSE.KSE
                    where M_IEVEP.PTAG = @PTAG ");
                qb.AddParam("PTAG", marker);

                var items = qb.Search<M_IEVEP_ALM>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_IEVEP_ALM>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static int ChangeStatus(long marker, MdmDeviceEventProcessingStatus currentStatus, MdmDeviceEventProcessingStatus newStatus, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@" update M_IEVEP set PTAG = NULL, FST = @FSTNEW where PTAG = @PTAG and FST = @FSTCUR ");
                qb.AddParam("PTAG", marker);
                qb.AddParam("FSTCUR", currentStatus.GetDbValue());
                qb.AddParam("FSTNEW", newStatus.GetDbValue());

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static int DeleteByIdAndLog(long id, MdmDeviceEventProcessingStatus currentStatus, MdmDeviceEventProcessingStatus newStatus, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@" 
                    delete M_IEVEP
                    output deleted.ID, @DTNOW as DTP, @FSTCUR as FSTO, @FSTNEW as FSTN, deleted.IDN, deleted.KSE, deleted.EGID, deleted.DTE, deleted.MCODE, deleted.EQUE into M_IEVEPH (ID, DTP, FSTO, FSTN, IDN, KSE, EGID, DTE, MCODE, EQUE)
                    where ID = @ID and FST = @FSTCUR
                ");
                qb.AddParam("ID", id);
                qb.AddParam("DTNOW", DateTime.Now, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam("FSTCUR", currentStatus.GetDbValue());
                qb.AddParam("FSTNEW", newStatus.GetDbValue());

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static int DeleteAndLog(long marker, MdmDeviceEventProcessingStatus currentStatus, MdmDeviceEventProcessingStatus newStatus, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@" 
                    delete M_IEVEP
                    output deleted.ID, @DTNOW as DTP, @FSTCUR as FSTO, @FSTNEW as FSTN, deleted.IDN, deleted.KSE, deleted.EGID, deleted.DTE, deleted.MCODE, deleted.EQUE into M_IEVEPH (ID, DTP, FSTO, FSTN, IDN, KSE, EGID, DTE, MCODE, EQUE)
                    where PTAG = @PTAG and FST = @FSTCUR
                ");
                qb.AddParam("PTAG", marker);
                qb.AddParam("DTNOW", DateTime.Now, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam("FSTCUR", currentStatus.GetDbValue());
                qb.AddParam("FSTNEW", newStatus.GetDbValue());

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static int InsertIntoReportingTable(long marker, long? id, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                var subFilter = string.Empty;

                if (id.HasValue)
                    subFilter = " and M_IEVEP.ID = @ID ";

                qb = uow.CreateQueryBuilder(uow.SlowQueryTimeout);

                qb.Append($@"
                    select distinct M_IEVEP.ID, 
                            case when 
                                  M_IEVEPH.IDN is null 
                                  and M_IEVEP_dupl.ID is not null
                            then @FSTIMP
                            else @FSTFIN
                            end as FSTN,
                        @FSTNEW as FSTO,
                        @DTNOW as DTIM, M_IEVEP.IDN, M_IEVEP.KSE, M_IEVEP.EGID, M_IEVEP.DTE, M_IEVEP.MCODE, M_IEVEP.MDES, M_IEVEP.TMG, M_IEVEP.EQUE, M_IEVEP.KUT, M_IEVEP.DTR, M_IEVEP.RSRC, M_IEVEP.DTC, M_IEVEP.FINFO, M_IEVEP.PROG
                    into #T
                    from M_IEVEP
                    left join (
                        select max(ID) ID 
                        from M_IEVEP 
                        where PTAG = @PTAG 
                        group by IDN, KSE, DTE, EGID, MCODE, EQUE
                    ) M_IEVEP_dupl ON M_IEVEP.ID = M_IEVEP_dupl.ID
                    inner join MSE on MSE.IDN = M_IEVEP.IDN and MSE.KSE = M_IEVEP.KSE
                    left join M_IEVEPH on M_IEVEP.IDN = M_IEVEPH.IDN and M_IEVEP.KSE = M_IEVEPH.KSE and M_IEVEP.DTE = M_IEVEPH.DTE and M_IEVEP.EGID = M_IEVEPH.EGID and M_IEVEP.MCODE = M_IEVEPH.MCODE and M_IEVEP.EQUE = M_IEVEPH.EQUE and M_IEVEPH.FSTN = @FSTIMP
                    where M_IEVEP.PTAG = @PTAG {subFilter} and M_IEVEP.FST= @FSTNEW;
                    
                    BEGIN TRY
                        insert into M_IEVE (IDN, KSE, EGID, DTE, MCODE, MDES, TMG, EQUE, KUT, DTR, RSRC, DTC, FINFO, PROG, DTIM)
                        select IDN, KSE, EGID, DTE, MCODE, MDES, TMG, EQUE, KUT, DTR, RSRC, DTC, FINFO, PROG, DTIM
                        from #T as T
                        where T.FSTN = @FSTIMP;

                        insert into M_IEVER (IDN, KSE, EGID, DTE, MCODE, MDES, TMG, EQUE, KUT, DTR, RSRC, DTC, FINFO, PROG, DTIM)
                        select IDN, KSE, EGID, DTE, MCODE, MDES, TMG, EQUE, KUT, DTR, RSRC, DTC, FINFO, PROG, DTIM
                        from #T as T
                        where T.FSTN = @FSTFIN;

                        insert into M_IEVEPH (ID, DTP, FSTO, FSTN, IDN, KSE, EGID, DTE, MCODE, EQUE)
                        select ID, DTIM, @FSTNEW as FSTO, T.FSTN as FSTN, IDN, KSE, EGID, DTE, MCODE, EQUE
                        from #T as T;

                        delete M_IEVEP
                        from M_IEVEP
                        inner join #T as T on M_IEVEP.ID = T.ID
                        where T.FSTN = @FSTFIN;

                        update M_IEVEP set PTAG = NULL, M_IEVEP.FST = T.FSTN
                        from M_IEVEP
                        inner join #T as T on M_IEVEP.ID = T.ID;
                    END TRY
                    BEGIN CATCH
                        THROW;
                    END CATCH;
                ");

                qb.AddParam("PTAG", marker);
                if (id.HasValue)
                {
                    qb.AddParam("ID", id.Value);
                }
                qb.AddParam("DTNOW", DateTime.Now, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam("FSTNEW", MdmDeviceEventProcessingStatus.New.GetDbValue());
                qb.AddParam("FSTIMP", MdmDeviceEventProcessingStatus.Imported.GetDbValue());
                qb.AddParam("FSTFIN", MdmDeviceEventProcessingStatus.Final.GetDbValue());

                var insertedRowsCount = qb.Execute();
                return insertedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_IEVEP>(ex, TrnDataOperation.Undefined, qb);

                if (uow.Context.Data.IsUniqueConstraintViolatedException(ex))
                {
                    if (id.HasValue)
                    {
                        // extreme case: duplicated row in M_IEVE but not in M_IEVEPH
                        DeleteByIdAndLog(id.Value, MdmDeviceEventProcessingStatus.New, MdmDeviceEventProcessingStatus.Final, uow);
                        return 1;
                    }
                    else
                    {
                        var affectedRowsCount = 0;
                        qb = uow.CreateQueryBuilder();
                        qb.Append(" select * from M_IEVEP where PTAG = @PTAG ");
                        qb.AddParam("PTAG", marker);
                        var items = qb.Search<M_IEVEP>();
                        foreach (var item in items)
                            affectedRowsCount += InsertIntoReportingTable(marker, item.ID, uow);

                        return affectedRowsCount;
                    }
                }
                else
                    throw;
            }
        }

        // Gabriele/Luigi: THIS query will work fine for M_ILPQ processing in which need to insert line ONLY if it's newer, i.e. has the highest ID in Processing table (M_ILPQP)

        //public static int InsertIntoReportingTable(long marker, ITrnUnitOfWork uow)
        //{
        //    ITrnQueryBuilder qb = null;

        //    try
        //    {
        //        qb = uow.CreateQueryBuilder(uow.SlowQueryTimeout);

        //        qb.Append($@"
        //                select M_IEVEP.ID, M_IEVEP.IDN, M_IEVEP.KSE, M_IEVEP.EGID, M_IEVEP.DTE, M_IEVEP.MCODE, M_IEVEP.MDES, M_IEVEP.TMG, M_IEVEP.EQUE, M_IEVEP.KUT, M_IEVEP.DTR, M_IEVEP.RSRC, M_IEVEP.DTC, M_IEVEP.FINFO, M_IEVEP.PROG, @DTP as DTIM, case when exists (select I.IDN from M_IEVEP I where M_IEVEP.DTE = I.DTE and M_IEVEP.IDN = I.IDN and M_IEVEP.KSE = I.KSE and M_IEVEP.EGID = I.EGID and M_IEVEP.MCODE = I.MCODE and M_IEVEP.EQUE = I.EQUE and I.ID > M_IEVEP.ID) then @FSTPROC else @FSTIMP end as NEXTFST
        //                into #T
        //                from M_IEVEP
        //                left join M_IEVEPH on M_IEVEP.DTE = M_IEVEPH.DTE and M_IEVEP.IDN = M_IEVEPH.IDN and M_IEVEP.KSE = M_IEVEPH.KSE and M_IEVEP.EGID = M_IEVEPH.EGID and M_IEVEP.MCODE = M_IEVEPH.MCODE and M_IEVEP.EQUE = M_IEVEPH.EQUE
        //                where M_IEVEP.PTAG = @PTAG and M_IEVEPH.IDN is null;

        //                insert into M_IEVEPH (ID, DTP, FSTO, FSTN, IDN, KSE, EGID, DTE, MCODE, EQUE)
        //                select ID, DTIM, @FSTNEW as FSTO, T.NEXTFST as FSTN, IDN, KSE, EGID, DTE, MCODE, EQUE
        //                from #T as T;

        //                BEGIN TRY
        //                    insert into M_IEVE (IDN, KSE, EGID, DTE, MCODE, MDES, TMG, EQUE, KUT, DTR, RSRC, DTC, FINFO, PROG, DTIM)
        //                    select IDN, KSE, EGID, DTE, MCODE, MDES, TMG, EQUE, KUT, DTR, RSRC, DTC, FINFO, PROG, DTIM
        //                    from #T T
        //                    where T.NEXTFST = @FSTIMP;

        //                    update M_IEVEP set M_IEVEP.FST = T.NEXTFST
        //                    from M_IEVEP
        //                    inner join #T as T on M_IEVEP.ID = T.ID;
        //                END TRY
        //                BEGIN CATCH
        //                    delete A 
        //                    from M_IEVEPH A 
        //                    inner join #T as T on A.ID = T.ID and A.FSTN = T.NEXTFST;
        //                    THROW;
        //                END CATCH
        //            ");
        //        qb.AddParam("PTAG", marker);
        //        qb.AddParam("DTP", DateTime.Now, StringDateMode.yyyyMMddHHmmss);
        //        qb.AddParam("FSTNEW", MdmDeviceEventProcessingStatus.New.GetDbValue());
        //        qb.AddParam("FSTIMP", MdmDeviceEventProcessingStatus.Imported.GetDbValue());
        //        qb.AddParam("FSTPROC", MdmDeviceEventProcessingStatus.ProcessedForAlarmsGeneration.GetDbValue());

        //        var insertedRowsCount = qb.Execute();
        //        return insertedRowsCount;
        //    }
        //    catch (Exception ex)
        //    {
        //        if (uow.Context.Data.IsUniqueConstraintViolatedException(ex))
        //        {
        //            return InsertIntoReportingTableSingleItems(marker, uow);
        //        }
        //        else
        //        {
        //            throw;
        //        }
        //    }
        //}

        public static int UnmarkForCleanup(long cleanupTag, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();
                int affectedRowsCount = 0;

                qb.Append($" update M_IEVEP set PTAG = NULL where PTAG <= @PTAG ");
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

        public static int Unmark(long marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();
                int affectedRowsCount = 0;

                qb.Append($" update M_IEVEP set PTAG = NULL where PTAG = @PTAG ");
                qb.AddParam("PTAG", marker);

                affectedRowsCount += qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static int InsertIntoProcessingAlarmTable(long marker, long? id, IEnumerable<string> eventIds, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                var singleIdFilter = string.Empty;

                if (id.HasValue)
                {
                    singleIdFilter = " and M_IEVEP.ID = @ID ";
                }
                else
                {
                    if (eventIds.IsNullOrEmpty())
                        return 0;
                }

                qb = uow.CreateQueryBuilder(uow.SlowQueryTimeout);

                qb.Append($@"
                    insert into M_IEVEA (DTS, DTE, IDN, KSE, EGID, MCODE, EQUE, MDES, TMG, PROG, KUT, DTR, RSRC, DTC, FINFO, UCD)
                    select @DTNOW, M_IEVEP.DTE, M_IEVEP.IDN, M_IEVEP.KSE, M_IEVEP.EGID, M_IEVEP.MCODE, M_IEVEP.EQUE, M_IEVEP.MDES, M_IEVEP.TMG, M_IEVEP.PROG, M_IEVEP.KUT, M_IEVEP.DTR, M_IEVEP.RSRC, M_IEVEP.DTC, M_IEVEP.FINFO, @DTNOW
                    from M_IEVEP
                    where M_IEVEP.PTAG = @PTAG {singleIdFilter} 
                ");
                qb.AddParam("DTNOW", DateTime.Now, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam("PTAG", marker);
                if (id.HasValue)
                {
                    qb.AddParam("ID", id.Value);
                }
                else
                {
                    var keyFilter = GetKeyArrayFilter(eventIds, uow.Encryptor);
                    qb.AddFilterClause(keyFilter, "M_IEVEP");
                }

                var insertedRowsCount = qb.Execute();
                return insertedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_IEVEP>(ex, TrnDataOperation.Insert, qb);

                if (uow.Context.Data.IsUniqueConstraintViolatedException(ex))
                {
                    if (id.HasValue)
                    {
                        // extreme case: duplicated row in M_IEVEA
                        DeleteByIdAndLog(id.Value, MdmDeviceEventProcessingStatus.New, MdmDeviceEventProcessingStatus.Final, uow);
                        return 1;
                    }
                    else
                    {
                        var affectedRowsCount = 0;
                        qb = uow.CreateQueryBuilder();
                        qb.Append(" select * from M_IEVEP where PTAG = @PTAG ");
                        qb.AddParam("PTAG", marker);
                        var keyFilter = GetKeyArrayFilter(eventIds, uow.Encryptor);
                        qb.AddFilterClause(keyFilter, "M_IEVEP.ID");

                        var items = qb.Search<M_IEVEP>();
                        foreach (var item in items)
                            affectedRowsCount += InsertIntoProcessingAlarmTable(marker, item.ID, null, uow);

                        return affectedRowsCount;
                    }
                }
                else
                    throw;
            }
        }

        private static TrnModelKeyArrayFilter<M_IEVEPKEY> GetKeyArrayFilter(IEnumerable<string> eventIds, ITrnTextEncryptor encryptor)
        {
            var keyList = new List<M_IEVEPKEY>();
            if (eventIds.IsNullOrEmpty())
                return new TrnModelKeyArrayFilter<M_IEVEPKEY>(keyList, encryptor);

            foreach (var eventId in eventIds)
            {
                var key = M_IEVEPKEY.FromId<M_IEVEPKEY>(eventId, encryptor);
                keyList.Add(key);
            }

            var keyFilter = new TrnModelKeyArrayFilter<M_IEVEPKEY>(keyList, encryptor);

            return keyFilter;
        }
    }
}
