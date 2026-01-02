using DBEnum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx
{
    public static partial class M_IREAPDB
    {
        public static int MarkItems(MdmReadingStatus status, long marker, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                string queryMaxItems = maxItems > 0 ? $"top ({maxItems})" : string.Empty;
                qb = uow.CreateQueryBuilder();

                qb.Append($@" 
                    update {queryMaxItems} M_IREAP set PTAG = @PTAG
                    from M_IREAP
                    where PTAG is null and FST= @FST
                ");
                qb.AddParam("PTAG", marker);
                qb.AddParam("FST", status.GetDbValue());

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_IREA>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int PerformPreValidationBase(long marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@"
                    select M_IREAP.ID, case when MSE.KS = @KSEE then @DTNOW else NULL end as DTPV,
                        case when MSE.KS = @KSEE then
                            case when FVAL = @FVALOK then @FPREVALOK else @FPREVALFAIL end 
                            else NULL end as FSTPV,
                        @FSTVAL as FSTN,
                        @FSTNEW as FSTO,
                        @DTNOW as DTP, M_IREAP.IDN, M_IREAP.KSE, M_IREAP.DTCL, M_IREAP.TYPL, M_IREAP.TLE, M_IREAP.FVAL, M_IREAP.VTOT, M_IREAP.REQID
                    into #T
                    from M_IREAP
                    inner join MSE on MSE.IDN = M_IREAP.IDN and MSE.KSE = M_IREAP.KSE
                    where M_IREAP.PTAG = @PTAG and M_IREAP.FST= @FSTNEW;
                    
                    insert into M_IREAPH (ID, DTP, FSTO, FSTN, IDN, KSE, DTCL, TYPL, TLE, FVAL, VTOT, REQID) 
                    select ID, DTP, FSTO, FSTN, IDN, KSE, DTCL, TYPL, TLE, FVAL, VTOT, REQID from #T;

                    update M_IREAP set PTAG = NULL, DTPV = T.DTPV, FSTPV = T.FSTPV, FST = T.FSTN
                    from M_IREAP
                    inner join #T as T on M_IREAP.ID = T.ID;
                ");
                qb.AddParam("PTAG", marker);
                qb.AddParam("DTNOW", DateTime.Now, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam("FSTNEW", MdmReadingStatus.New.GetDbValue());
                qb.AddParam("FSTVAL", MdmReadingStatus.Validated.GetDbValue());
                qb.AddParam("FVALOK", MdmReadingValidity.Ok.GetDBValue());
                qb.AddParam("FPREVALOK", MdmReadingPrevalidationResult.Ok.GetDBValue());
                qb.AddParam("FPREVALFAIL", MdmReadingPrevalidationResult.Ko.GetDBValue());
                qb.AddParam("KSEE", MdmServiceKind.Electric.GetDbValue());

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_IREA>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static M_IREAP_INSERT Create(M_IREAP_INSERT item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                    $@"insert into M_IREAP (IDN, KSE, DTCL, TYPL, TLE, DTE, FVAL, FVALD, RSRC, VTOT, VR1, VR2, VR3, VR4, VR5, VR6, TSRC, FST, REQID, ORDC, UCD) 
                    values (@IDN, @KSE, @DTCL, @TYPL, @TLE, @DTE, @FVAL, @FVALD, @RSRC, @VTOT, @VR1, @VR2, @VR3, @VR4, @VR5, @VR6, @TSRC, @FST, @REQID, @ORDC, @DTNOW)");

                qb.AddParams(item);
                qb.AddParam("DTNOW", DateTime.Now, StringDateMode.yyyyMMddHHmmss);
                qb.Execute();

                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb, item);
                throw;
            }
        }

        public static void BulkCreate(List<M_IREAP_INSERT> mireaps, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (mireaps.IsNullOrEmpty())
                    return;

                qb = uow.CreateQueryBuilder();
                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            BulkCreateForSql(mireaps, qb);
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            BulkCreateForOracle(mireaps, qb);
                        }
                        break;
                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb);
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
                    subFilter = " and M_IREAP.ID = @ID ";

                qb = uow.CreateQueryBuilder();

                qb.Append($@"
                    select distinct M_IREAP.ID, 
                            case when 
                                  M_IREAPH.IDN is null 
                                  and M_IREAP_dupl.ID is not null
                                  and substring(M_IREAP.DTCL, 1, 4) <> '1970'
                            then @FSTIMP
                            else @FSTFIN
                            end as FSTN,
                        @FSTVAL as FSTO,
                        @DTNOW as DTP, M_IREAP.IDN, M_IREAP.KSE, M_IREAP.DTCL, M_IREAP.TYPL, M_IREAP.TLE, M_IREAP.FVAL, M_IREAP.VTOT, M_IREAP.REQID
                    into #T
                    from M_IREAP
                    left join (
                        select max(ID) ID 
                        from M_IREAP 
                        where PTAG = @PTAG 
                        group by IDN, KSE, DTCL, TYPL, TLE
                    ) M_IREAP_dupl ON M_IREAP.ID = M_IREAP_dupl.ID
                    inner join MSE on MSE.IDN = M_IREAP.IDN and MSE.KSE = M_IREAP.KSE
                    left join M_IREAPH on M_IREAP.IDN = M_IREAPH.IDN and M_IREAP.KSE = M_IREAPH.KSE and M_IREAP.DTCL = M_IREAPH.DTCL and M_IREAP.TYPL = M_IREAPH.TYPL and M_IREAP.TLE = M_IREAPH.TLE and M_IREAPH.FSTN = @FSTIMP
                    where M_IREAP.PTAG = @PTAG {subFilter} and M_IREAP.FST= @FSTVAL;
                    
                    BEGIN TRY
                        insert into M_IREA (IDN, KSE, DTCL, TYPL, TLE, TSRC, DTE, FVAL, FVALD, RSRC, VTOT, VR1, VR2, VR3, VR4, VR5, VR6, FSTPV, DTPV, DTIM, REQID)
                        select M_IREAP.IDN, M_IREAP.KSE, M_IREAP.DTCL, M_IREAP.TYPL, M_IREAP.TLE, TSRC, DTE, M_IREAP.FVAL, FVALD, RSRC, M_IREAP.VTOT, VR1, VR2, VR3, VR4, VR5, VR6, FSTPV, DTPV, @DTNOW as DTIM, T.REQID
                        from #T as T 
                        inner join M_IREAP on T.ID = M_IREAP.ID
                        where T.FSTN = @FSTIMP;
                    
                        insert into M_IREAR (IDN, KSE, DTCL, TYPL, TLE, TSRC, DTE, FVAL, FVALD, RSRC, VTOT, VR1, VR2, VR3, VR4, VR5, VR6, FSTPV, DTPV, DTIM, REQID)
                        select M_IREAP.IDN, M_IREAP.KSE, M_IREAP.DTCL, M_IREAP.TYPL, M_IREAP.TLE, TSRC, DTE, M_IREAP.FVAL, FVALD, RSRC, M_IREAP.VTOT, VR1, VR2, VR3, VR4, VR5, VR6, FSTPV, DTPV, @DTNOW as DTIM, T.REQID
                        from #T as T 
                        inner join M_IREAP on T.ID = M_IREAP.ID
                        where T.FSTN = @FSTFIN;

                        insert into M_IREAPH (ID, DTP, FSTO, FSTN, IDN, KSE, DTCL, TYPL, TLE, FVAL, VTOT, REQID) 
                        select ID, DTP, FSTO, FSTN, IDN, KSE, DTCL, TYPL, TLE, FVAL, VTOT, REQID from #T;
                    
                        update M_IREAP set PTAG = NULL, FST = T.FSTN
                        from M_IREAP
                        inner join #T as T on M_IREAP.ID = T.ID;
                    END TRY
                    BEGIN CATCH
                        THROW
                    END CATCH;
                ");
                qb.AddParam("PTAG", marker);
                if (id.HasValue)
                {
                    qb.AddParam("ID", id.Value);
                }
                qb.AddParam("DTNOW", DateTime.Now, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam("FSTVAL", MdmReadingStatus.Validated.GetDbValue());
                qb.AddParam("FSTNEW", MdmReadingStatus.New.GetDbValue());
                qb.AddParam("FSTIMP", MdmReadingStatus.Imported.GetDbValue());
                qb.AddParam("FSTFIN", MdmReadingStatus.FinalStatus.GetDbValue());

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_IREA>(ex, TrnDataOperation.Undefined, qb);

                if (uow.Context.Data.IsUniqueConstraintViolatedException(ex))
                {
                    if (id.HasValue)
                    {
                        // extreme case: duplicated row in M_IREA but not in M_IREAPH
                        ChangeStatusByIdAndLog(id.Value, MdmReadingStatus.Validated, MdmReadingStatus.FinalStatus, true, uow);
                        return 1;
                    }
                    else
                    {
                        var affectedRowsCount = 0;
                        qb = uow.CreateQueryBuilder();
                        qb.Append(" select * from M_IREAP where PTAG = @PTAG ");
                        qb.AddParam("PTAG", marker);
                        var items = qb.Search<M_IREAP>();
                        foreach (var item in items)
                            affectedRowsCount += InsertIntoReportingTable(marker, item.ID, uow);

                        return affectedRowsCount;
                    }
                }
                else
                    throw;
            }
        }

        private static string BuildCompanyValidityValues(List<KeyValuePair<string, MdmReadingValidity>> validityConfiguration)
        {
            if (validityConfiguration.IsNullOrEmpty())
                return "NULL-NULL;";

            var cfgList = new List<string>();
            foreach (var cfg in validityConfiguration)
            {
                cfgList.Add($"{cfg.Key}-{cfg.Value.GetDBValue()};");
            }
            var res = cfgList.SafeJoin();

            return res;
        }

        public static int InsertIntoExportTable(long marker, List<KeyValuePair<string, MdmReadingValidity>> idnValidityConfiguration, ITrnUnitOfWork uow)
        {
            string valuesToPassDefinition;
            string validityCondition;

            ITrnQueryBuilder qb = null;
            try
            {
                if (idnValidityConfiguration.IsNullOrEmpty())
                {
                    valuesToPassDefinition = string.Empty;
                    validityCondition = "M_IREAP.FVAL = @FVALOK";
                }
                else
                {
                    var companyValidityValues = BuildCompanyValidityValues(idnValidityConfiguration);
                    valuesToPassDefinition = $"DECLARE @VALUESTOPASS VARCHAR({companyValidityValues.Length}) = '{companyValidityValues}'";

                    validityCondition = $"CHARINDEX(CONCAT(M_IREAP.IDN, '-', M_IREAP.FVAL, ';'), @VALUESTOPASS) > 0";
                }

                qb = uow.CreateQueryBuilder();

                qb.Append($@"
                    {valuesToPassDefinition}

                    select distinct M_IREAP.ID, 
                            case when 
                                    {validityCondition} and 
                                    MSE.KS = 'E' and ISNULL(M_SCFG.VALPARAM, @FCHECKED) = @FCHECKED and
                                    M_IREAPH.IDN is null
                            then @FSTEXP 
                            else @FSTFIN
                            end as FSTN,
                        @FSTIMP as FSTO,
                        @DTNOW as DTP,  M_IREAP.IDN, M_IREAP.KSE, M_IREAP.DTCL, M_IREAP.TYPL, M_IREAP.TLE, M_IREAP.FVAL, M_IREAP.VTOT, M_IREAP.REQID
                    into #T
                    from M_IREAP   
                    left join M_IREAPH on M_IREAP.IDN = M_IREAPH.IDN and M_IREAP.KSE = M_IREAPH.KSE and M_IREAP.DTCL = M_IREAPH.DTCL and M_IREAP.TYPL = M_IREAPH.TYPL and M_IREAP.TLE = M_IREAPH.TLE and M_IREAPH.FSTN = @FSTEXP
                    inner join MSE on MSE.IDN = M_IREAP.IDN and MSE.KSE = M_IREAP.KSE
                    left join M_SCFG on M_SCFG.IDN = M_IREAP.IDN and PARAM = @PARCDM
                    where M_IREAP.PTAG = @PTAG and M_IREAP.FST= @FSTIMP;
                    
                    BEGIN TRY
                        insert into M_IREAT (TDEST, DTS, IDN, KSE, DTCL, TYPL, TLE, TSRC, DTE, FVAL, FVALD, RSRC, VTOT, VR1, VR2, VR3, VR4, VR5, VR6, FSTPV, DTPV, UCD )
                        select @TDEST TDEST, @DTNOW DTS, M_IREAP.IDN, M_IREAP.KSE, M_IREAP.DTCL, M_IREAP.TYPL, M_IREAP.TLE, TSRC, DTE, M_IREAP.FVAL, FVALD, RSRC, M_IREAP.VTOT, VR1, VR2, VR3, VR4, VR5, VR6, FSTPV, DTPV, @DTNOW as UCD
                        from #T tmp inner join M_IREAP on tmp.ID = M_IREAP.ID
                        where tmp.FSTN = @FSTEXP;

                        insert into M_IREAPH (ID, DTP, FSTO, FSTN, IDN, KSE, DTCL, TYPL, TLE, FVAL, VTOT, REQID) 
                        select ID, DTP, FSTO, @FSTEXP FSTN, IDN, KSE, DTCL, TYPL, TLE, FVAL, VTOT, REQID from #T;

                        update M_IREAP set PTAG = NULL, FST = @FSTEXP
                        from M_IREAP
                        inner join #T as T on M_IREAP.ID = T.ID;
                    END TRY
                    BEGIN CATCH
                        THROW
                    END CATCH;
                ");

                qb.AddParam("PTAG", marker);
                qb.AddParam("PARCDM", MdmSwSettingConstants.ParamCodeForMCDM);
                qb.AddParam("DTNOW", DateTime.Now, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam("FSTEXP", MdmReadingStatus.Exported.GetDbValue());
                qb.AddParam("FSTNEW", MdmReadingStatus.New.GetDbValue());
                qb.AddParam("FSTIMP", MdmReadingStatus.Imported.GetDbValue());
                qb.AddParam("FSTFIN", MdmReadingStatus.FinalStatus.GetDbValue());
                qb.AddParam("FVALOK", MdmReadingValidity.Ok.GetDbValue());
                qb.AddParam("FCHECKED", "X");
                qb.AddParam("TDEST", MdmReadingDestinationType.MCDM.GetDbValue());

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_IREA>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int ChangeStatusAndLog(long marker, MdmReadingStatus currentStatus, MdmReadingStatus newStatus, bool resetPtag, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@" 
                    update M_IREAP set {(resetPtag ? "PTAG = NULL," : "")} FST = @FSTNEW 
                    output inserted.ID, @DTP as DTP, @FSTCUR as FSTO, @FSTNEW as FSTN, inserted.IDN, inserted.KSE, inserted.DTCL, inserted.TYPL, inserted.TLE, inserted.FVAL, inserted.VTOT, inserted.REQID into M_IREAPH (ID, DTP, FSTO, FSTN, IDN, KSE, DTCL, TYPL, TLE, FVAL, VTOT, REQID)
                    where PTAG = @PTAG and FST = @FSTCUR
                ");

                qb.AddParam("PTAG", marker);
                qb.AddParam("FSTCUR", currentStatus.GetDbValue());
                qb.AddParam("FSTNEW", newStatus.GetDbValue());
                qb.AddParam("DTP", DateTime.Now, StringDateMode.yyyyMMddHHmmss);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static int DeleteAndLog(long marker, MdmReadingStatus currentStatus, MdmReadingStatus newStatus, ITrnUnitOfWork uow, Dictionary<string, List<MdmServiceKind>> servicesByIdn = null)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                var serviceFilter = BuildServiceIdnFilter(servicesByIdn);

                var joinSubquery = string.Empty;
                if (!servicesByIdn.IsNullOrEmpty())
                {
                    joinSubquery = "inner join MSE on MSE.IDN = PROCREAD.IDN and MSE.KSE = PROCREAD.KSE";
                }

                qb = uow.CreateQueryBuilder();

                qb.Append($@" 
                    delete PROCREAD 
                    output deleted.ID, @DTP as DTP, @FSTCUR as FSTO, @FSTNEW as FSTN, deleted.IDN, deleted.KSE, deleted.DTCL, deleted.TYPL, deleted.TLE, deleted.FVAL, deleted.VTOT, deleted.REQID into M_IREAPH (ID, DTP, FSTO, FSTN, IDN, KSE, DTCL, TYPL, TLE, FVAL, VTOT, REQID)
                    from M_IREAP PROCREAD 
                    {joinSubquery}
                    where PTAG = @PTAG and FST = @FSTCUR {serviceFilter}
                ");

                qb.AddParam("PTAG", marker);
                qb.AddParam("FSTCUR", currentStatus.GetDbValue());
                qb.AddParam("FSTNEW", newStatus.GetDbValue());
                qb.AddParam("DTP", DateTime.Now, StringDateMode.yyyyMMddHHmmss);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Delete, qb);
                throw;
            }
        }

        public static int InsertIntoProcessingForAlarms(long marker, Dictionary<string, List<MdmServiceKind>> servicesByIdn, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (servicesByIdn.IsNullOrEmpty())
                    return 0;

                var serviceFilter = BuildServiceIdnFilter(servicesByIdn);

                qb = uow.CreateQueryBuilder();

                qb.Append($@" 
                    insert into M_IREAA (DTS, IDN, KSE, DTCL, TYPL, TLE, TSRC, DTE, FVAL, FVALD, RSRC, VTOT, VR1, VR2, VR3, VR4, VR5, VR6, FSTPV, DTPV, REQID, ORDC, UCD)
                    select @DTNOW, M_IREAP.IDN, M_IREAP.KSE, M_IREAP.DTCL, M_IREAP.TYPL, M_IREAP.TLE, M_IREAP.TSRC, M_IREAP.DTE, M_IREAP.FVAL, M_IREAP.FVALD, M_IREAP.RSRC, M_IREAP.VTOT, M_IREAP.VR1, M_IREAP.VR2, M_IREAP.VR3, M_IREAP.VR4, M_IREAP.VR5, M_IREAP.VR6, M_IREAP.FSTPV, M_IREAP.DTPV, M_IREAP.REQID, M_IREAP.ORDC, @DTNOW
                    from M_IREAP
                    inner join MSE on MSE.IDN = M_IREAP.IDN and MSE.KSE = M_IREAP.KSE
                    where M_IREAP.PTAG = @PTAG {serviceFilter}
                ");
                qb.AddParam("DTNOW", DateTime.Now, StringDateMode.yyyyMMddHHmmss);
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

        public static int ChangeStatusByIdAndLog(long id, MdmReadingStatus currentStatus, MdmReadingStatus newStatus, bool resetPtag, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@" 
                    update M_IREAP set { (resetPtag ? "PTAG = NULL," : "") } FST = @FSTNEW 
                    output inserted.ID, @DTP as DTP, @FSTCUR as FSTO, @FSTNEW as FSTN, inserted.IDN, inserted.KSE, inserted.DTCL, inserted.TYPL, inserted.TLE, inserted.FVAL, inserted.VTOT, inserted.REQID into M_IREAPH (ID, DTP, FSTO, FSTN, IDN, KSE, DTCL, TYPL, TLE, FVAL, VTOT, REQID)
                    where ID = @ID and FST = @FSTCUR
                ");

                qb.AddParam("ID", id);
                qb.AddParam("FSTCUR", currentStatus.GetDbValue());
                qb.AddParam("FSTNEW", newStatus.GetDbValue());
                qb.AddParam("DTP", DateTime.Now, StringDateMode.yyyyMMddHHmmss);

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

                var mdmReadingStatusToUnmark = DBEnum<MdmReadingStatus>.GetDBValues()
                    .Where(x => x != MdmReadingStatus.FinalStatus.GetDBValue())
                    .ToList();

                var fstFilter = new StringBuilder();
                mdmReadingStatusToUnmark.ForEach(x => fstFilter.Append($"@FST{x},"));

                qb.Append($"update M_IREAP set PTAG = NULL where FST in ({fstFilter}) and PTAG = @PTAG ");
                qb.AddParam("PTAG", marker);
                mdmReadingStatusToUnmark.ForEach(x => qb.AddParam($"FST{x}", x));

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int UnmarkForCleanup(long cleanupTag, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"update M_IREAP set PTAG = NULL where  PTAG <= @PTAG ");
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

        public static int Delete(long marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($" delete from M_IREAP where PTAG = @PTAG ");
                qb.AddParam("PTAG", marker);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int SearchToImportInReportingTableRequestReadingsCount(string reqId, MSEKEY mseKey, ITrnUnitOfWork uow)
        {

            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"select count(*) from M_IREAP with (index(M_IREAP_KSE)) where REQID = @REQID and FST in ('N', 'V')");
                qb.AddParam("REQID", reqId);

                if (mseKey != null)
                {
                    var filter = new TrnModelKeyArrayFilter<MSEKEY>(mseKey, uow.Encryptor);
                    qb.AddFilterClause(filter, "M_IREAP");
                }

                int affectedRowsCount = qb.ExecuteScalar<int>();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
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