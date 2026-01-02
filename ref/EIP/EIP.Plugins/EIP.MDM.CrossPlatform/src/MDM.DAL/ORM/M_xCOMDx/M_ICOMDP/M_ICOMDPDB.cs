using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx
{
    public static class M_ICOMDPDB
    {
        public static M_ICOMDP Load(M_ICOMDPKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_ICOMDP>();
                qb.AddFilterClause(key);

                M_ICOMDP item = qb.Load<M_ICOMDP>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static int MarkItemsForStatistics(long marker, int maxItems, uint backwardDays, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try {
                string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);
                qb = uow.CreateQueryBuilder();

                var limitDay = DateTime.Now.AddDays(-backwardDays);

                qb.Append($@" update {queryMaxItems} M_ICOMDP set PTAG = {marker} where FST=@FSTA and PTAG is null and DC <= @limitDay ");
                qb.AddParam("FSTA", MdmDeviceCommunicationStatus.ProcessedAlarms.GetDbValue());
                qb.AddParam("limitDay", limitDay.ToString("yyyyMMdd"));

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ICOMDP>(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static int MarkItemsForProcessing(long marker, int maxItems, MdmDeviceCommunicationStatus status, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try {
                string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);
                qb = uow.CreateQueryBuilder();

                qb.Append($@" update {queryMaxItems} M_ICOMDP set PTAG = {marker} where FST=@FST and PTAG is null ");
                qb.AddParam("FST", status.GetDbValue());

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ICOMDP>(ex, TrnDataOperation.Update, qb);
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
                    subFilter = " and M_ICOMDP.ID = @ID ";

                qb = uow.CreateQueryBuilder(uow.SlowQueryTimeout);

                // NOTE: when records are inserted in M_ICOMDP from M_ECOMD, all those related to the
                // same source/communication date are taken
                //
                // 1. check which are records to be imported or to be set in final state
                //    based on history (already imported), duplicated (get max ID) and failed communication attempts
                // 2. import into M_ICOMD selected data with Import status
                // 3. insert in the rejected table selected data with Final status
                // 4. log the status transition in the M_ICOMDPH
                // 5. remove processed records in Final status from M_ICOMDP
                // 6. Clear the PTAG and update the status in M_ICOMDP
                qb.Append($@"
                    select distinct M_ICOMDP.ID, 
                            case when 
                                  M_ICOMDPH.IDN is null 
                                  and M_ICOMDP_dupl.ID is not null
                                  and M_ICOMDP.FSTC <> 'K'
                            then @FSTIMP
                            else @FSTFIN
                            end as FSTN,
                        @FSTNEW as FSTO,
                        M_ICOMDP.DC, M_ICOMDP.TC, M_ICOMDP.SRC, M_ICOMDP.IDN, M_ICOMDP.KSE, M_ICOMDP.DTE, M_ICOMDP.FSTC, M_ICOMDP.GRA, M_ICOMDP.MOD, M_ICOMDP.PRX, M_ICOMDP.PTX, M_ICOMDP.BRX, M_ICOMDP.BTX, M_ICOMDP.DUR, M_ICOMDP.BMK, M_ICOMDP.HESTKT
                    into #T
                    from M_ICOMDP
                    left join (
                        select max(ID) ID 
                        from M_ICOMDP 
                        where PTAG = @PTAG 
                        group by IDN, KSE, DC, TC, SRC
                    ) M_ICOMDP_dupl ON M_ICOMDP.ID = M_ICOMDP_dupl.ID
                    left join M_ICOMDPH on M_ICOMDP.DC = M_ICOMDPH.DC and M_ICOMDP.TC = M_ICOMDPH.TC and M_ICOMDP.SRC = M_ICOMDPH.SRC and M_ICOMDPH.FSTN = @FSTIMP
                    where M_ICOMDP.PTAG = @PTAG {subFilter} and M_ICOMDP.FST= @FSTNEW;

                    BEGIN TRY
                        insert into M_ICOMD (DTC, SRC, IDN, KSE, DTE, FST, GRA, MOD, PRX, PTX, BRX, BTX, DUR, BMK, HESTKT, DTIM)
                        select DC + TC, SRC, IDN, KSE, DTE, FSTC, GRA, MOD, PRX, PTX, BRX, BTX, DUR, BMK, HESTKT, @DTNOW
                        from #T as T
                        where T.FSTN = @FSTIMP;

                        insert into M_ICOMDR (DTC, SRC, IDN, KSE, DTE, FST, GRA, MOD, PRX, PTX, BRX, BTX, DUR, BMK, HESTKT, DTIM)
                        select DC + TC, SRC, IDN, KSE, DTE, FSTC, GRA, MOD, PRX, PTX, BRX, BTX, DUR, BMK, HESTKT, @DTNOW
                        from #T as T
                        where T.FSTN = @FSTFIN;

                        insert into M_ICOMDPH (ID, DTP, FSTO, FSTN, DC, TC, SRC, IDN, KSE, DTE, FSTC)
                        select ID, @DTNOW, @FSTNEW as FSTO, T.FSTN as FSTN, DC, TC, SRC, IDN, KSE, DTE, FSTC
                        from #T as T;

                        delete M_ICOMDP from M_ICOMDP
                        inner join #T as T on M_ICOMDP.ID = T.ID
                        where T.FSTN = @FSTFIN;

                        update M_ICOMDP set PTAG = NULL, M_ICOMDP.FST = T.FSTN
                        from M_ICOMDP
                        inner join #T as T on M_ICOMDP.ID = T.ID;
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
                qb.AddParam("FSTNEW", MdmDeviceCommunicationStatus.New.GetDbValue());
                qb.AddParam("FSTIMP", MdmDeviceCommunicationStatus.Imported.GetDbValue());
                qb.AddParam("FSTFIN", MdmDeviceCommunicationStatus.Final.GetDbValue());

                var insertedRowsCount = qb.Execute();
                return insertedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ICOMDP>(ex, TrnDataOperation.Undefined, qb);

                if (uow.Context.Data.IsUniqueConstraintViolatedException(ex))
                {
                    if (id.HasValue)
                    {
                        // extreme case: duplicated row in M_ICOMD but not in M_ICOMDPH
                        _ = MoveToRejectedAndLog(id.Value, marker, MdmDeviceCommunicationStatus.New, MdmDeviceCommunicationStatus.Final, uow);
                        return 1;
                    }
                    else
                    {
                        var affectedRowsCount = 0;
                        qb = uow.CreateQueryBuilder();
                        qb.Append(" select * from M_ICOMDP where PTAG = @PTAG ");
                        qb.AddParam("PTAG", marker);
                        var items = qb.Search<M_ICOMDP>();
                        foreach (var item in items)
                            affectedRowsCount += InsertIntoReportingTable(marker, item.ID, uow);

                        return affectedRowsCount;
                    }
                }
                else
                    throw;
            }
        }

        public static int InsertIntoProcessingAlarmTable(long marker, Dictionary<string, List<MdmServiceKind>> enabledServicesByIdn, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (enabledServicesByIdn.IsNullOrEmpty())
                    return 0;

                var serviceFilter = BuildServiceIdnFilter(enabledServicesByIdn);

                qb = uow.CreateQueryBuilder(uow.SlowQueryTimeout);

                qb.Append($@"
                    insert into M_ICOMDA (DTS, DC, TC, SRC, IDN, KSE, DTE, FSTC, GRA, MOD, PRX, PTX, BRX, BTX, DUR, BMK, HESTKT, UCD)
                    select @DTNOW, M_ICOMDP.DC, M_ICOMDP.TC, M_ICOMDP.SRC, M_ICOMDP.IDN, M_ICOMDP.KSE, M_ICOMDP.DTE, M_ICOMDP.FSTC, M_ICOMDP.GRA, M_ICOMDP.MOD, M_ICOMDP.PRX, M_ICOMDP.PTX, M_ICOMDP.BRX, M_ICOMDP.BTX, M_ICOMDP.DUR, M_ICOMDP.BMK, M_ICOMDP.HESTKT, @DTNOW
                    from M_ICOMDP
                    inner join MSE on MSE.IDN = M_ICOMDP.IDN and MSE.KSE = M_ICOMDP.KSE
                    where M_ICOMDP.PTAG = @PTAG {serviceFilter}
                ");
                qb.AddParam("DTNOW", DateTime.Now, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam("PTAG", marker);

                var insertedRowsCount = qb.Execute();
                return insertedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ICOMDA>(ex, TrnDataOperation.Insert, qb);
                throw;
            }
        }

        public static string BuildServiceIdnFilter(Dictionary<string, List<MdmServiceKind>> enabledServicesByIdn)
        {
            if (enabledServicesByIdn.IsNullOrEmpty())
                return string.Empty;

            string result = string.Empty;

            int nCondition = 0;
            foreach (var idn in enabledServicesByIdn.Keys)
            {
                if (!enabledServicesByIdn[idn].IsNullOrEmpty())
                {
                    var services = enabledServicesByIdn[idn].Select(item => item.GetDbValue());

                    if (nCondition > 0)
                    {
                        result += " or ";
                    }

                    result += $"(MSE.IDN = '{idn}' and MSE.KS in ('{services.SafeJoin("','")}'))";

                    nCondition++;
                }
            }

            if (!result.IsNullOrEmpty())
            {
                result = $" and ({result})";
            }

            return result;
        }

        private static int MoveToRejectedAndLog(long id, long marker, MdmDeviceCommunicationStatus currentStatus, MdmDeviceCommunicationStatus newStatus, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@" 
                    insert into M_ICOMDR (DTC, SRC, IDN, KSE, DTE, FST, GRA, MOD, PRX, PTX, BRX, BTX, DUR, BMK, HESTKT, DTIM)
                    select DC + TC, SRC, IDN, KSE, DTE, FSTC, GRA, MOD, PRX, PTX, BRX, BTX, DUR, BMK, HESTKT, @DTNOW
                    from M_ICOMDP
                    where M_ICOMDP.ID = @ID and PTAG = @PTAG;

                    delete M_ICOMDP 
                    output deleted.ID, @DTNOW as DTP, @FSTCUR as FSTO, @FSTNEW as FSTN, deleted.DC, deleted.TC, deleted.SRC, deleted.IDN, deleted.KSE, deleted.DTE, deleted.FSTC 
                    into M_ICOMDPH (ID, DTP, FSTO, FSTN, DC, TC, SRC, IDN, KSE, DTE, FSTC)
                    where ID = @ID and PTAG = @PTAG and FST = @FSTCUR
                ");
                qb.AddParam("ID", id);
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

        public static int ChangeStatusAndLog(long marker, MdmDeviceCommunicationStatus currentStatus, MdmDeviceCommunicationStatus newStatus, ITrnUnitOfWork uow, bool onlyUnrecognizedDevices = false, bool clearPtag = true)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                var subFilter = string.Empty;
                if (onlyUnrecognizedDevices)
                {
                    subFilter = $" and IDN = '{ORMConstants.IDNForUnmappedItems}' and KSE = '{ORMConstants.Key6DigitsForUnmappedItems}'";
                }

                var setPTagNull = string.Empty;
                if (clearPtag)
                {
                    setPTagNull = $" PTAG = NULL,";
                }

                qb.Append($@" 
                    update M_ICOMDP set {setPTagNull} FST = @FSTNEW 
                    output inserted.ID, @DTNOW as DTP, @FSTCUR as FSTO, @FSTNEW as FSTN, inserted.DC, inserted.TC, inserted.SRC, inserted.IDN, inserted.KSE, inserted.DTE, inserted.FSTC 
                    into M_ICOMDPH (ID, DTP, FSTO, FSTN, DC, TC, SRC, IDN, KSE, DTE, FSTC)
                    where PTAG = @PTAG and FST = @FSTCUR {subFilter}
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

        public static int Unmark(long marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();
                int affectedRowsCount = 0;

                qb.Append($" update M_ICOMDP set PTAG = NULL where PTAG = @PTAG ");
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

        public static int ImportHistoricalCommunicationItems(long marker, MdmDeviceCommunicationStatus newStatus, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                var now = DateTime.Now;
                qb = uow.CreateQueryBuilder(uow.SlowQueryTimeout);
                qb.Append($@"
                    insert into M_ICOMDPH (ID, DTP, FSTO, FSTN, DC, TC, SRC, IDN, KSE, DTE, FSTC)
                    select M_ICOMDP.ID, @DTNOW, M_ICOMDP.FST, @FSTN, M_ICOMDP.DC, M_ICOMDP.TC, M_ICOMDP.SRC, M_ICOMDP.IDN, M_ICOMDP.KSE, M_ICOMDP.DTE, M_ICOMDP.FSTC
                    from M_ICOMDP 
                    where M_ICOMDP.PTAG = @PTAG
                ");

                qb.AddParam("PTAG", marker);
                qb.AddParam("DTNOW", now.ToString("yyyyMMddHHmmss"));
                qb.AddParam("FSTN", newStatus.GetDbValue());

                int insertedRowsCount = qb.Execute();
                return insertedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ICOMDP>(ex, TrnDataOperation.Insert, qb);
                throw;
            }
        }

        public static int ImportItems(long marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                int affectedRowsCount = 0;

                qb = uow.CreateQueryBuilder();
                qb.Append($@"
                    update M_LYCOMDSTAT set NFSTO = M_LYCOMDSTAT.NFSTO + G_ICOMDP.FSTO, NFSTK = M_LYCOMDSTAT.NFSTK + G_ICOMDP.FSTK, UPD = @UPD 
                    from M_LYCOMDSTAT
                    inner join (
                        select mp.KSE, mp.IDN, mp.DC as DTLY, SUM(case when mp.FSTC = 'O' then 1 else 0 end) FSTO, SUM(case when mp.FSTC = 'N' then 1 else 0 end) FSTK 
                        from M_ICOMDP mp with(nolock)
                        where mp.FST = @FSTA
                          and mp.PTAG = @PTAG
                          and mp.IDN <> '{ORMConstants.IDNForUnmappedItems}'
                          and mp.KSE <> '{ORMConstants.Key6DigitsForUnmappedItems}'
                        group by mp.IDN, mp.KSE, mp.DC 
                    ) G_ICOMDP on G_ICOMDP.IDN = M_LYCOMDSTAT.IDN and G_ICOMDP.KSE = M_LYCOMDSTAT.KSE and G_ICOMDP.DTLY = M_LYCOMDSTAT.DTLY
                ");

                qb.AddParam("PTAG", marker);
                qb.AddParam("UPD", long.Parse(DateTime.Now.GetDbValue(StringDateMode.yyyyMMddHHmmss)));
                qb.AddParam("FSTA", MdmDeviceCommunicationStatus.ProcessedAlarms.GetDbValue());
                affectedRowsCount += qb.Execute();

                qb = uow.CreateQueryBuilder();
                qb.Append($@"
                    insert into M_LYCOMDSTAT (DTLY, IDN, KSE, NFSTO, NFSTK, UPD)
                    select mp.DC as DTLY, mp.IDN, mp.KSE, SUM(case when FSTC = 'O' then 1 else 0 end) NFSTO, SUM(case when FSTC = 'N' then 1 else 0 end) NFSTK, @UPD UPD 
                    from M_ICOMDP mp
                    left join M_LYCOMDSTAT on mp.IDN = M_LYCOMDSTAT.IDN and mp.KSE = M_LYCOMDSTAT.KSE and mp.DC = M_LYCOMDSTAT.DTLY
                    where M_LYCOMDSTAT.IDN is null 
                        and mp.PTAG = @PTAG
                        and mp.IDN <> '{ORMConstants.IDNForUnmappedItems}'
                        and mp.KSE <> '{ORMConstants.Key6DigitsForUnmappedItems}'
                        and mp.FST = @FSTA
                    group by mp.DC, mp.IDN, mp.KSE
                ");

                qb.AddParam("PTAG", marker);
                qb.AddParam("UPD", long.Parse(DateTime.Now.GetDbValue(StringDateMode.yyyyMMddHHmmss)));
                qb.AddParam("FSTA", MdmDeviceCommunicationStatus.ProcessedAlarms.GetDbValue());
                affectedRowsCount += qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ICOMDP>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int DeleteItems(long marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"delete from M_ICOMDP where PTAG = @PTAG ");
                qb.AddParam("PTAG", marker);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ICOMDP>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }
        
        public static int DeleteItems(long marker, MdmDeviceCommunicationStatus status, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@$"delete from M_ICOMDP 
                             where PTAG = @PTAG 
                               and FST = @FST");
                qb.AddParam("PTAG", marker);
                qb.AddParam("FST", status.GetDbValue());

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ICOMDP>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int UnmarkForCleanup(long cleanupMarker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($" update M_ICOMDP set PTAG = null where PTAG <= @PTAG ");
                qb.AddParam("PTAG", cleanupMarker);

                var affectedRows = qb.Execute();
                return affectedRows;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }
    }
}