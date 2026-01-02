using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.Tamm.Abstractions.Devices;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xDEDx
{
    public static class M_IDEDPDB
    {
        // Temporary table containing records being processed and with the new status already computed
        private static readonly string ReportingTmpTable = "#TMP_IDED_REPORTING";
        // Subset of ReportingTmpTable containing only the record with last DTA for each group of IDN, KSE, CODE
        private static readonly string LastDataTmpTable = "#T_LAST_DATA";

        public static List<M_IDEDP> Search(string idn, string kse, string code, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_IDEDP>();
                qb.AddFilterClause(new TrnStringFilter(idn), "M_IDEDP.IDN");
                qb.AddFilterClause(new TrnStringFilter(kse), "M_IDEDP.KSE");
                qb.AddFilterClause(new TrnStringFilter(code), "M_IDEDP.CODE");

                List<M_IDEDP> items = qb.Search<M_IDEDP>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static void BulkInsert(List<M_IDEDP> items, ITrnUnitOfWork uow)
        {
            try
            {
                ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                qb.BulkInsert(items, b => b.TargetTable("M_IDEDP"));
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

                qb.Append($"update M_IDEDP set PTAG = NULL where  PTAG <= @PTAG ");
                qb.AddParam("PTAG", cleanupTag);

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int MarkItems(MdmInternalDeviceDataStatus status, long marker, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);
                qb = uow.CreateQueryBuilder();

                qb.Append($@" 
                    update {queryMaxItems} M_IDEDP set PTAG = @PTAG
                    from M_IDEDP
                    where PTAG is null and FST= @FST
                ");
                qb.AddParam("PTAG", marker);
                qb.AddParam("FST", status.GetDbValue());

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_IDEDP>(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static int ChangeStatusAndLog(long marker, MdmInternalDeviceDataStatus currentStatus, MdmInternalDeviceDataStatus newStatus, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@" 
                    update M_IDEDP set FST = @FSTNEW, PTAG = NULL
                    output inserted.ID, @DTNOW as DTP, @FSTCUR as FSTO, @FSTNEW as FSTN, inserted.IDN, inserted.KSE, inserted.CODE, inserted.DTA, inserted.DTE, inserted.TSTORE, inserted.DTC, inserted.RSRC, inserted.TSRC, inserted.CAT, inserted.VAL, inserted.UOM 
                    into M_IDEDPH (ID, DTP, FSTO, FSTN, IDN, KSE, CODE, DTA, DTE, TSTORE, DTC, RSRC, TSRC, CAT, VAL, UOM)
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

        public static int InsertIntoReportingTable(long marker, long? id, MdmDeviceDataStorageKind storageKind, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                switch (storageKind)
                {
                    case MdmDeviceDataStorageKind.History:
                        qb = GetHistoryReportingQueryBuilder(marker, id, uow);
                        break;
                    case MdmDeviceDataStorageKind.Changes:
                        qb = GetChangesReportingQueryBuilder(marker, id, uow);
                        break;
                    default:
                        throw new TrnWrongParameterException(uow.Resources, MdmProperty.StorageKind.ToKvp(storageKind));
                }

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_IDED>(ex, TrnDataOperation.Insert, qb);

                if (uow.Context.Data.IsUniqueConstraintViolatedException(ex))
                {
                    if (id.HasValue)
                    {
                        // extreme case: duplicated row in M_IDED but not in M_IDEDPH
                        _ = MoveToRejectedAndLog(id.Value, marker, MdmInternalDeviceDataStatus.New, MdmInternalDeviceDataStatus.FinalStatus, uow);

                        return 1;
                    }
                    else
                    {
                        var affectedRowsCount = 0;
                        qb = uow.CreateQueryBuilder();
                        qb.Append(" select * from M_IDEDP where PTAG = @PTAG ");
                        qb.AddParam("PTAG", marker);
                        var items = qb.Search<M_IDEDP>();
                        foreach (var item in items)
                            affectedRowsCount += InsertIntoReportingTable(marker, item.ID, storageKind, uow);

                        return affectedRowsCount;
                    }
                }
                else
                    throw;
            }
        }

        private static ITrnQueryBuilder GetHistoryReportingQueryBuilder(long marker, long? id, ITrnUnitOfWork uow)
        {
            var subFilter = string.Empty;

            if (id.HasValue)
            {
                subFilter = " and M_IDEDP.ID = @ID ";
            }

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            qb.Append($@"
                    select distinct M_IDEDP.ID, 
                            case when 
                                  M_IDEDPH.IDN is null 
                                  and M_IDEDP_dupl.ID is not null
                            then @FSTIMP
                            else @FSTFIN
                            end as FSTN,
                        @FSTNEW as FSTO,
                        @DTNOW as DTP, M_IDEDP.IDN, M_IDEDP.KSE, M_IDEDP.CODE, M_IDEDP.DTA, M_IDEDP.DTE, M_IDEDP.TSTORE, M_IDEDP.DTC, M_IDEDP.RSRC, M_IDEDP.TSRC, M_IDEDP.CAT, M_IDEDP.VAL, M_IDEDP.UOM
                    into {ReportingTmpTable}
                    from M_IDEDP
                    left join (
                        select max(ID) ID 
                        from M_IDEDP 
                        where PTAG = @PTAG 
                          and M_IDEDP.TSTORE = 'H'
                        group by IDN, KSE, CODE, DTA
                    ) M_IDEDP_dupl on M_IDEDP.ID = M_IDEDP_dupl.ID
                    left join M_IDEDPH on M_IDEDP.IDN = M_IDEDPH.IDN 
                                      and M_IDEDP.KSE = M_IDEDPH.KSE 
                                      and M_IDEDP.CODE = M_IDEDPH.CODE 
                                      and M_IDEDP.DTA = M_IDEDPH.DTA 
                                      and M_IDEDPH.FSTN = @FSTIMP
                    where M_IDEDP.PTAG = @PTAG {subFilter} 
                      and M_IDEDP.FST= @FSTNEW
                      and M_IDEDP.TSTORE='H';
                ");

            AppendLastDataQueryBlock(qb, id);

            AppendReportingInsertUpdateHistoryQueryBlock(qb, id);

            qb.AddParam("PTAG", marker);
            if (id.HasValue)
            {
                qb.AddParam("ID", id.Value);
            }
            qb.AddParam("DTNOW", DateTime.Now, StringDateMode.yyyyMMddHHmmss);
            qb.AddParam("FSTNEW", MdmInternalDeviceDataStatus.New.GetDbValue());
            qb.AddParam("FSTIMP", MdmInternalDeviceDataStatus.Imported.GetDbValue());
            qb.AddParam("FSTFIN", MdmInternalDeviceDataStatus.FinalStatus.GetDbValue());

            return qb;
        }

        private static ITrnQueryBuilder GetChangesReportingQueryBuilder(long marker, long? id, ITrnUnitOfWork uow)
        {
            var subFilter = string.Empty;
            if (id.HasValue)
            {
                subFilter = " and M_IDEDP.ID = @ID ";
            }

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            // NOTE: when records are inserted in M_IDEDP from M_EDED, all those related to same device are taken and
            //       they are ORDERED by DTA, so the last ID correspond to the last DTA
            qb.Append($@"
                    select distinct M_IDEDP.ID,
                            case when M_IDEDP_dupl.ID is not null
                                  and (M_IDEDPH_dupl.DTA is null or M_IDEDP.DTA > M_IDEDPH_dupl.DTA)
                            then @FSTIMP
                            else @FSTFIN
                            end as FSTN,
                        @FSTNEW as FSTO,
                        @DTNOW as DTP, M_IDEDP.IDN, M_IDEDP.KSE, M_IDEDP.CODE, M_IDEDP.DTA, M_IDEDP.DTE, M_IDEDP.TSTORE, M_IDEDP.DTC, M_IDEDP.RSRC, M_IDEDP.TSRC, M_IDEDP.CAT, M_IDEDP.VAL, M_IDEDP.UOM
                    into {ReportingTmpTable}
                    from M_IDEDP
                    left join (
                        select max(ID) ID 
                        from M_IDEDP 
                        where PTAG = @PTAG 
                          and M_IDEDP.TSTORE = 'C'
                        group by IDN, KSE, CODE
                    ) M_IDEDP_dupl on M_IDEDP.ID = M_IDEDP_dupl.ID
                    left join (
                        select IDN, KSE, CODE, max(DTA) DTA
                        from M_IDEDPH
                        where M_IDEDPH.FSTN = @FSTIMP
                        group by IDN, KSE, CODE
                    ) M_IDEDPH_dupl on M_IDEDP.IDN = M_IDEDPH_dupl.IDN
                                   and M_IDEDP.KSE = M_IDEDPH_dupl.KSE
                                   and M_IDEDP.CODE = M_IDEDPH_dupl.CODE
                    where M_IDEDP.PTAG = @PTAG {subFilter}
                        and M_IDEDP.FST = @FSTNEW
                        and M_IDEDP.TSTORE = 'C';");

            AppendLastDataQueryBlock(qb, id);

            AppendReportingInsertUpdateChangesQueryBlock(qb, id);

            qb.AddParam("PTAG", marker);
            if (id.HasValue)
            {
                qb.AddParam("ID", id.Value);
            }
            qb.AddParam("DTNOW", DateTime.Now, StringDateMode.yyyyMMddHHmmss);
            qb.AddParam("FSTNEW", MdmInternalDeviceDataStatus.New.GetDbValue());
            qb.AddParam("FSTIMP", MdmInternalDeviceDataStatus.Imported.GetDbValue());
            qb.AddParam("FSTFIN", MdmInternalDeviceDataStatus.FinalStatus.GetDbValue());

            return qb;
        }

        private static void AppendLastDataQueryBlock(ITrnQueryBuilder qb, long? id)
        {
            var subFilterTemporary = string.Empty;
            if (id.HasValue)
            {
                subFilterTemporary = " and T3.ID = @ID ";
            }

            // Group the data to be imported by IDN, KSE, CODE and get the record with max DTA
            qb.Append($@"
                    select T.IDN, T.KSE, T.CODE, T.DTA, T.DTE, T.DTC, T.RSRC, T.TSRC, T.CAT, T.VAL, T.UOM
                    into {LastDataTmpTable}
                    from {ReportingTmpTable} as T
                    inner join (select T3.IDN, T3.KSE, T3.CODE, max(T3.DTA) DTA 
                                from {ReportingTmpTable} as T3
                                where T3.FSTN = @FSTIMP {subFilterTemporary}
                                group by T3.IDN, T3.KSE, T3.CODE) as T2 
                    on T.IDN = T2.IDN and T.KSE = T2.KSE and T.CODE = T2.CODE and T.DTA = T2.DTA and T.FSTN = @FSTIMP;");
        }

        private static void AppendReportingInsertUpdateHistoryQueryBlock(ITrnQueryBuilder qb, long? id)
        {
            qb.Append($@"
                    BEGIN TRY
                        {GetInsertHistoryM_IDEDQueryBlock()}

                        {GetInsertM_IDEDRQueryBlock()}

                        {GetInsertUpdateM_IDEDCQueryBlock()}

                        {GetInsertM_IDEDPHQueryBlock()}

                        {GetDeleteUpdateM_IDEDPQueryBlock()}
                    END TRY
                    BEGIN CATCH
                        THROW
                    END CATCH;
            ");
        }

        private static void AppendReportingInsertUpdateChangesQueryBlock(ITrnQueryBuilder qb, long? id)
        {
            qb.Append($@"
                    BEGIN TRY
                        {GetInsertUpdateChangesM_IDEDQueryBlock()}

                        {GetInsertM_IDEDRQueryBlock()}

                        {GetInsertUpdateM_IDEDCQueryBlock()}

                        {GetInsertM_IDEDPHQueryBlock()}

                        {GetDeleteUpdateM_IDEDPQueryBlock()}
                    END TRY
                    BEGIN CATCH
                        THROW
                    END CATCH;
            ");
        }

        private static string GetInsertUpdateM_IDEDCQueryBlock()
        {
            // 1. Keep only the data with max DTA and LEFT join it with M_IDEDC
            // 2. IDN, KSE, CODE without a value in M_IDEDC are inserted
            // 3. The others are updated, double checking that the new DTA is still the last
            return $@"

                        select T.IDN, T.KSE, T.CODE, T.DTA, T.DTE, T.DTC, T.RSRC, T.TSRC, T.CAT, T.VAL, T.UOM, T3.IDN LAST_IDN
                        into #T_JOINED_DATA
                        from {LastDataTmpTable} as T
                        left join M_IDEDC as T3 
	                    on T.IDN = T3.IDN and T.KSE = T3.KSE and T.CODE = T3.CODE;

                        insert into M_IDEDC (IDN, KSE, CODE, DTA, DTE, DTC, RSRC, TSRC, CAT, VAL, UOM, UPD)
                        select IDN, KSE, CODE, DTA, DTE, DTC, RSRC, TSRC, CAT, VAL, UOM, @DTNOW
                        from #T_JOINED_DATA as T
                        where T.LAST_IDN is null;

                        with T_EXIST
                        as (select T.IDN, T.KSE, T.CODE, T.DTA, T.DTE, T.DTC, T.RSRC, T.TSRC, T.CAT, T.VAL, T.UOM
                            from #T_JOINED_DATA as T where T.LAST_IDN is not null)
                        update M_IDEDC 
                        set IDN = T.IDN, KSE = T.KSE, CODE = T.CODE, DTA = T.DTA, DTE = T.DTE, DTC = T.DTC, RSRC = T.RSRC, TSRC = T.TSRC, CAT = T.CAT, VAL = T.VAL, UOM = T.UOM, UPD = @DTNOW
                        from T_EXIST as T 
                        inner join M_IDEDC on M_IDEDC.IDN = T.IDN and M_IDEDC.KSE = T.KSE and M_IDEDC.CODE = T.CODE
                        where M_IDEDC.DTA < T.DTA;
            ";
        }

        private static string GetInsertHistoryM_IDEDQueryBlock()
        {
            return $@"
                        insert into M_IDED (IDN, KSE, CODE, DTA, DTU, DTE, DTC, RSRC, TSRC, CAT, VAL, UOM, UPD)
                        select IDN, KSE, CODE, DTA, DTA, DTE, DTC, RSRC, TSRC, CAT, VAL, UOM, @DTNOW UPD 
                        from {ReportingTmpTable} as T 
                        where T.FSTN = @FSTIMP;
            ";
        }

        private static string GetInsertUpdateChangesM_IDEDQueryBlock()
        {
            // 1. For each data to import, LEFT join with M_IDED and get the max DTA from it, if it exists
            // 2. insert data for not existing triples (IDN, KSE, CODE) and for existing ones having the last value (based on DTA) different 
            // 3. update the existing data having last DTA
            return $@"
                        select T1.IDN, T1.KSE, T1.CODE, max(T2.DTA) DTA
                        into #T_LAST_IDED_DATA
                        from {LastDataTmpTable} as T1 
                        left join M_IDED as T2
                        on T1.IDN = T2.IDN and T1.KSE = T2.KSE and T1.CODE = T2.CODE
                        group by T1.IDN, T1.KSE, T1.CODE;

                        insert into M_IDED (IDN, KSE, CODE, DTA, DTU, DTE, DTC, RSRC, TSRC, CAT, VAL, UOM, UPD)
                        select T1.IDN, T1.KSE, T1.CODE, T1.DTA, T1.DTA, T1.DTE, T1.DTC, T1.RSRC, T1.TSRC, T1.CAT, T1.VAL, T1.UOM, @DTNOW UPD 
                        from {LastDataTmpTable} as T1 
                        inner join #T_LAST_IDED_DATA as T2 on T1.IDN = T2.IDN and T1.KSE = T2.KSE and T1.CODE = T2.CODE
                        left join M_IDED as T3 on T2.IDN = T3.IDN and T2.KSE = T3.KSE and T2.CODE = T3.CODE and T3.DTA = T2.DTA and T3.VAL <> T1.VAL 
                        where T2.DTA is null or T3.IDN is not null;

                        update M_IDED
                        set DTU = T1.DTA, DTE = T1.DTE, DTC = T1.DTC, RSRC = T1.RSRC, TSRC = T1.TSRC, CAT = T1.CAT, UOM = T1.UOM, UPD = @DTNOW
                        from {LastDataTmpTable} as T1
                        inner join #T_LAST_IDED_DATA as T2 on T1.IDN = T2.IDN and T1.KSE = T2.KSE and T1.CODE = T2.CODE
                        inner join M_IDED as T3 on T3.IDN = T2.IDN and T3.KSE = T2.KSE and T3.CODE = T2.CODE and T3.DTA = T2.DTA
                        where T3.VAL = T1.VAL;
            ";
        }

        private static string GetInsertM_IDEDRQueryBlock()
        {
            return $@"
                        insert into M_IDEDR (IDN, KSE, CODE, DTA, DTE, DTC, RSRC, TSRC, CAT, VAL, UOM, DTIM)
                        select IDN, KSE, CODE, DTA, DTE, DTC, RSRC, TSRC, CAT, VAL, UOM, @DTNOW DTIM 
                        from {ReportingTmpTable} as T 
                        where T.FSTN = @FSTFIN;
            ";
        }

        private static string GetInsertM_IDEDPHQueryBlock()
        {
            return $@"
                        insert into M_IDEDPH (ID, DTP, FSTO, FSTN, IDN, KSE, CODE, DTA, DTE, TSTORE, DTC, RSRC, TSRC, CAT, VAL, UOM) 
                        select ID, DTP, FSTO, FSTN, IDN, KSE, CODE, DTA, DTE, TSTORE, DTC, RSRC, TSRC, CAT, VAL, UOM
                        from {ReportingTmpTable};
            ";
        }

        private static string GetDeleteUpdateM_IDEDPQueryBlock()
        {
            return $@"
                        delete M_IDEDP 
                        from M_IDEDP inner join {ReportingTmpTable} as T on M_IDEDP.ID = T.ID
                        where T.FSTN = @FSTFIN;

                        update M_IDEDP set PTAG = NULL, FST = T.FSTN
                        from M_IDEDP
                        inner join {ReportingTmpTable} as T on M_IDEDP.ID = T.ID;
            ";
        }

        private static int MoveToRejectedAndLog(long id, long marker, MdmInternalDeviceDataStatus currentStatus, MdmInternalDeviceDataStatus newStatus, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@"
                    insert into M_IDEDR (IDN, KSE, CODE, DTA, DTE, DTC, RSRC, TSRC, CAT, VAL, UOM, DTIM)
                    select IDN, KSE, CODE, DTA, DTE, DTC, RSRC, TSRC, CAT, VAL, UOM, @DTNOW DTIM
                    from M_IDEDP where ID = @ID and PTAG = @PTAG;

                    delete M_IDEDP 
                    output deleted.ID, @DTNOW as DTP, @FSTCUR as FSTO, @FSTNEW as FSTN, deleted.IDN, deleted.KSE, deleted.CODE, deleted.DTA, deleted.DTE, deleted.TSTORE, deleted.DTC, deleted.RSRC, deleted.TSRC, deleted.CAT, deleted.VAL, deleted.UOM into M_IDEDPH (ID, DTP, FSTO, FSTN, IDN, KSE, CODE, DTA, DTE, TSTORE, DTC, RSRC, TSRC, CAT, VAL, UOM)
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
                uow.Logger.WriteDbError(ex, TrnDataOperation.Delete, qb);
                throw;
            }
        }

        public static int DeleteAndLog(long marker, MdmInternalDeviceDataStatus currentStatus, MdmInternalDeviceDataStatus newStatus, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@" 
                    delete M_IDEDP 
                    output deleted.ID, @DTNOW as DTP, @FSTCUR as FSTO, @FSTNEW as FSTN, deleted.IDN, deleted.KSE, deleted.CODE, deleted.DTA, deleted.DTE, deleted.TSTORE, deleted.DTC, deleted.RSRC, deleted.TSRC, deleted.CAT, deleted.VAL, deleted.UOM into M_IDEDPH (ID, DTP, FSTO, FSTN, IDN, KSE, CODE, DTA, DTE, TSTORE, DTC, RSRC, TSRC, CAT, VAL, UOM)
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

        public static int DeleteAndLog(long marker, MdmInternalDeviceDataStatus currentStatus, MdmInternalDeviceDataStatus newStatus, Dictionary<string, List<MdmServiceKind>> servicesByIdn, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (servicesByIdn.IsNullOrEmpty())
                    return 0;

                qb = uow.CreateQueryBuilder();

                var serviceFilter = BuildServiceIdnFilter(servicesByIdn);

                qb.Append($@" 
                    delete PROCTBL
                    output deleted.ID, @DTNOW as DTP, @FSTCUR as FSTO, @FSTNEW as FSTN, deleted.IDN, deleted.KSE, deleted.CODE, deleted.DTA, deleted.DTE, deleted.TSTORE, deleted.DTC, deleted.RSRC, deleted.TSRC, deleted.CAT, deleted.VAL, deleted.UOM 
                      into M_IDEDPH (ID, DTP, FSTO, FSTN, IDN, KSE, CODE, DTA, DTE, TSTORE, DTC, RSRC, TSRC, CAT, VAL, UOM)
                    from M_IDEDP PROCTBL
                    inner join MSE on MSE.IDN = PROCTBL.IDN and MSE.KSE = PROCTBL.KSE
                    where PROCTBL.PTAG = @PTAG and PROCTBL.FST = @FSTCUR 
                          {serviceFilter}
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

        public static int InsertIntoProcessingAlarmTable(long marker, Dictionary<string, List<MdmServiceKind>> enabledServicesByIdn, List<string> allConfiguredDataCodes, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (enabledServicesByIdn.IsNullOrEmpty())
                    return 0;

                if (allConfiguredDataCodes.IsNullOrEmpty())
                    return 0;

                var serviceFilter = BuildServiceIdnFilter(enabledServicesByIdn);

                var codesList = allConfiguredDataCodes.Select(code => $"'{code}'").ToList();

                qb = uow.CreateQueryBuilder();

                qb.Append($@"
                    insert into M_IDEDA (DTS, IDN, KSE, CODE, DTA, DTE, TSTORE, DTC, RSRC, TSRC, CAT, VAL, UOM, UCD)
                    select @DTNOW, M_IDEDP.IDN, M_IDEDP.KSE, M_IDEDP.CODE, M_IDEDP.DTA, M_IDEDP.DTE, M_IDEDP.TSTORE, M_IDEDP.DTC, M_IDEDP.RSRC, M_IDEDP.TSRC, M_IDEDP.CAT, M_IDEDP.VAL, M_IDEDP.UOM, @DTNOW
                    from M_IDEDP
                    inner join MSE on MSE.IDN = M_IDEDP.IDN and MSE.KSE = M_IDEDP.KSE
                    where M_IDEDP.PTAG = @PTAG {serviceFilter} and M_IDEDP.CODE in ({codesList.SafeJoin(",")})
                ");
                qb.AddParam("DTNOW", DateTime.Now, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam("PTAG", marker);

                var insertedRowsCount = qb.Execute();
                return insertedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_IDEDA>(ex, TrnDataOperation.Insert, qb);
                throw;
            }
        }

        public static string BuildServiceIdnFilter(Dictionary<string, List<MdmServiceKind>> servicesByIdn)
        {
            if (servicesByIdn.IsNullOrEmpty())
                return string.Empty;

            string result = string.Empty;

            int nCondition = 0;
            foreach (var idn in servicesByIdn.Keys)
            {
                if (!servicesByIdn[idn].IsNullOrEmpty())
                {
                    var services = servicesByIdn[idn].Select(item => item.GetDbValue());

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
    }
}
