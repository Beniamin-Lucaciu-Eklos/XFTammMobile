using DBEnum;
using DiskQueue.Implementation;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPQx
{
    public static partial class M_ILPQPDB
    {
        public static void BulkInsert(List<M_ILPQP> items, ITrnUnitOfWork uow)
        {
            try
            {
                ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                qb.BulkInsert(items, b => b.TargetTable("M_ILPQP"));
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, null);
                throw;
            }
        }

        public static int MarkItems(MdmLoadProfileStatus status, long marker, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();
                string queryMaxItems = maxItems > 0 ? $"top ({maxItems})" : string.Empty;

                qb.Append($@"update {queryMaxItems} M_ILPQP set PTAG = @PTAG where PTAG IS NULL and FST= @FST ");

                qb.AddParam("PTAG", marker);
                qb.AddParam("FST", status.GetDbValue());

                return qb.Execute();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ILPQP>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        /// <summary>
        /// Current Prevalidation alghorithm:
        /// * NCO + NCG = 0 and NCK > 0 => FSTPV='K'
        /// * NCO + NCG > 0 and NCK = 0 => FSTPV='O'
        /// * NCO + NCG > 0 and NCK > 0 => FSTPV='P'
        public static int PerformPreValidationBase(long marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@"
                    select ID, @FSTVAL FSTO, @FSTNEW FSTN,
                        (case when NCO + NCG = 0 and NCK > 0 then @FPREVALFAIL else (case when NCO + NCG > 0 and NCK = 0 then @FPREVALOK else @FPREVALPARTIAL end) end) as FSTPV,  
                        @DTNOW as DTPV, @DTNOW as DTP, IDN, KSE, DTQ, TYPQ
                        into #T 
                    from M_ILPQP
                    where M_ILPQP.PTAG = @PTAG and FST= @FSTVAL

                    insert into M_ILPQPH (ID, DTP, FSTO, FSTN, IDN, KSE, DTQ, TYPQ) 
                    select ID, DTP, FSTO, FSTN, IDN, KSE, DTQ, TYPQ from #T;
                   
                    update M_ILPQP set PTAG = NULL, DTPV = T.DTPV, FSTPV = T.FSTPV, FST = T.FSTN
                    from M_ILPQP
                    inner join #T as T on M_ILPQP.ID = T.ID;
                ");
                qb.AddParam("PTAG", marker);
                qb.AddParam("DTNOW", DateTime.Now, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam("FSTVAL", MdmLoadProfileStatus.New.GetDbValue());
                qb.AddParam("FSTNEW", MdmLoadProfileStatus.Validated.GetDbValue());
                qb.AddParam("FVALOK", MdmLoadProfilePrevalidationResult.Ok.GetDBValue());
                qb.AddParam("FPREVALOK", MdmLoadProfilePrevalidationResult.Ok.GetDBValue());
                qb.AddParam("FPREVALFAIL", MdmLoadProfilePrevalidationResult.Ko.GetDBValue());
                qb.AddParam("FPREVALPARTIAL", MdmLoadProfilePrevalidationResult.Partial.GetDBValue());

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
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
                    subFilter = " and M_ILPQP.ID = @ID ";

                qb = uow.CreateQueryBuilder();

                qb.Append($@"
                    select distinct M_ILPQP.ID, 
                            case when 
                                  M_ILPQP_dupl.ID is not null AND (
                                        M_ILPQ.IDN IS NULL OR M_ILPQP.RSRC <> '{MdmExternalDataSource.Mobile.GetDbValue()}')
                            then @FSTIMP
                            else @FSTFIN
                            end as FSTN,
                        @FSTVAL as FSTO,
                        @DTNOW as DTP, M_ILPQP.IDN, M_ILPQP.KSE, M_ILPQP.DTQ, M_ILPQP.TYPQ, M_ILPQP.DTE,
                        M_ILPQP.NCO, M_ILPQP.NCK, M_ILPQP.NCE, M_ILPQP.NCG, M_ILPQP.AVOL, M_ILPQP.RSRC,   
                        M_ILPQP.FSTPV, M_ILPQP.DTPV,
                        {string.Join(",", M_ILPQHelper.loadProfileValues.Select(tt => "M_ILPQP." + tt))} 

                    into #T
                    from M_ILPQP
                    left join (
                        select max(ID) ID 
                        from M_ILPQP 
                        where PTAG = @PTAG 
                        group by IDN, KSE, DTQ, TYPQ
                    ) M_ILPQP_dupl ON M_ILPQP.ID = M_ILPQP_dupl.ID
                    inner join MSE on MSE.IDN = M_ILPQP.IDN and MSE.KSE = M_ILPQP.KSE
                    left join M_ILPQ on M_ILPQ.IDN = M_ILPQP.IDN and M_ILPQ.KSE = M_ILPQP.KSE and M_ILPQ.DTQ = M_ILPQP.DTQ and M_ILPQ.TYPQ = M_ILPQP.TYPQ
                    --left join M_ILPQPH on M_ILPQPH.IDN = M_ILPQP.IDN and M_ILPQPH.KSE = M_ILPQP.KSE and M_ILPQPH.DTQ = M_ILPQP.DTQ and M_ILPQPH.TYPQ = M_ILPQP.TYPQ and M_ILPQPH.FSTN = @FSTIMP

                    
                    where M_ILPQP.PTAG = @PTAG {subFilter} and M_ILPQP.FST= @FSTVAL;
                    
                    BEGIN TRY
                        insert into M_ILPQPH (ID, DTP, FSTO, FSTN, IDN, KSE, DTQ, TYPQ) 
                        select ID, DTP, FSTO, FSTN, IDN, KSE, DTQ, TYPQ from #T;     

                        delete M_ILPQ from M_ILPQ
                        inner join #T as T on M_ILPQ.IDN = T.IDN and M_ILPQ.KSE = T.KSE and M_ILPQ.DTQ = T.DTQ and M_ILPQ.TYPQ = T.TYPQ
                        --left join ( SELECT MAX(ID) ID from M_ILPQPH on M_ILPQP.IDN = M_ILPQPH.IDN and M_ILPQP.KSE = M_ILPQPH.KSE and M_ILPQP.DTQ = M_ILPQPH.DTQ and M_ILPQP.TYPL = M_ILPQPH.TYPL and M_ILPQP.TLE = M_ILPQPH.TLE and M_ILPQPH.FSTN = @FSTIMP
                        where T.FSTN = @FSTIMP;
            
                        insert into M_ILPQ (IDN, KSE, DTQ, TYPQ, DTE, DTIM, RSRC, NCO, NCK, NCE, NCG, AVOL, FSTPV, DTPV, {string.Join(",", M_ILPQHelper.loadProfileValues)} )
                        select T.IDN, T.KSE, T.DTQ, T.TYPQ, DTE, @DTNOW as DTIM, RSRC, NCO, NCK, NCE, NCG, AVOL, FSTPV, DTPV,  {string.Join(",", M_ILPQHelper.loadProfileValues.Select(tt => "T." + tt))} 
                        from #T as T                        
                        where T.FSTN = @FSTIMP;
                    
                        insert into M_ILPQR (IDN, KSE, DTQ, TYPQ, DTE, DTIM, RSRC, NCO, NCK, NCE, NCG, AVOL, FSTPV, DTPV, {string.Join(",", M_ILPQHelper.loadProfileValues)} )
                        select T.IDN, T.KSE, T.DTQ, T.TYPQ, DTE, @DTNOW as DTIM, RSRC, NCO, NCK, NCE, NCG, AVOL, FSTPV, DTPV,  {string.Join(",", M_ILPQHelper.loadProfileValues.Select(tt => "T." + tt))} 
                        from #T as T                        
                        where T.FSTN = @FSTFIN;

                        update M_ILPQP set PTAG = NULL, FST = T.FSTN, DTIM = @DTNOW
                        from M_ILPQP
                        inner join #T as T on M_ILPQP.ID = T.ID;
                    END TRY
                    BEGIN CATCH
                        THROW
                    END CATCH;");

                qb.AddParam("PTAG", marker);
              
                if (id.HasValue)
                {
                    qb.AddParam("ID", id.Value);
                }
                qb.AddParam("DTNOW", DateTime.Now, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam("FSTVAL", MdmLoadProfileStatus.Validated.GetDbValue());
                qb.AddParam("FSTNEW", MdmLoadProfileStatus.New.GetDbValue());
                qb.AddParam("FSTREJ", "Rejected");
                qb.AddParam("FSTIMP", MdmLoadProfileStatus.ImportedIntoReportingTable.GetDbValue());
                qb.AddParam("FSTFIN", MdmLoadProfileStatus.FinalStatus.GetDbValue());

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ILPQP>(ex, TrnDataOperation.Undefined, qb);

                if (uow.Context.Data.IsUniqueConstraintViolatedException(ex))
                {
                    if (id.HasValue)
                    {
                        // extreme case: duplicated row in M_IREA but not in M_ILPQPH
                        ChangeStatusByIdAndLog(id.Value, MdmLoadProfileStatus.Validated, MdmLoadProfileStatus.FinalStatus, true, uow);
                        return 1;
                    }
                    else
                    {
                        var affectedRowsCount = 0;
                        qb = uow.CreateQueryBuilder();
                        qb.Append(" select * from M_ILPQP where PTAG = @PTAG ");
                        qb.AddParam("PTAG", marker);
                        var items = qb.Search<M_ILPQP>();
                        foreach (var item in items)
                            affectedRowsCount += InsertIntoReportingTable(marker, item.ID, uow);

                        return affectedRowsCount;
                    }
                }
                else
                    throw;
            }
        }

        public static int InsertIntoExportTableMcdm(long marker, MdmLoadProfileStatus currentStatus, MdmLoadProfileStatus newStatus, int cutOffMinutesThresholdForExport, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();
                 
                qb.Append($@"


                    select ex.ID, ex.IDN, ex.KSE, MMU.KMU, ex.DTQ DTQ, ex.TYPQ,
                           case when MSE.KS = @KS and ex.TYPQ in ('APQ', 'ASQ', 'IPQ', 'ISQ', 'CPQ', 'CSQ') and
                            ISNULL(M_SCFG.VALPARAM, @FCHECKED) = @FCHECKED and
                            RIGHT(ex.DTQ,4) = @ZEROHHMM and
                            (MTM.TTM='C' or KMTE.KTE is not null) and
                            M_ILPQP_dupl.ID is not null
                           then
                               @FSTNEW 
                            else 
                               @FSTFIN 
                           end as FSTN,
                           @FSTVAL as FSTO,
                           case when NCE = 0 or (NCE<> 0 and ex.DTQ <= @DATECUTOFF) then
                                @DTNOW
                            else
                                dbo.PackDateTime(DATEADD(mi, @CUTOFF, dbo.UnpackDateTime(ex.DTQ)), 14)
                            end as DTS
                    into #T
                    from M_ILPQP ex
                    left join (
                        select max(ID) ID 
                        from M_ILPQP 
                        where PTAG = @PTAG and FST = @FSTVAL 
                        group by IDN, KSE, DTQ, TYPQ
                    ) M_ILPQP_dupl ON ex.ID = M_ILPQP_dupl.ID
                    inner join MMU on MMU.IDN = ex.IDN and ex.KSE = MMU.KSE and LEFT(ex.DTQ,8) between MMU.DMON and MMU.DMOF
                    inner join MSE on MMU.IDN = MSE.IDN and MSE.KSE = MMU.KSE
                    inner join MTM ON MTM.IDN = MMU.IDN AND MTM.KTM = MMU.KTM
                    left join KMTE on KMTE.KTE=MTM.KTE
                    left join M_SCFG on M_SCFG.IDN = ex.IDN and PARAM = @PARCDM
                    where ex.PTAG = @PTAG and ex.FST = @FSTVAL;
                    
                    BEGIN TRY
                        delete M_ILPQT from M_ILPQT
                        inner join #T as T on M_ILPQT.IDN = T.IDN and M_ILPQT.KSE = T.KSE and M_ILPQT.DTQ = T.DTQ and M_ILPQT.TYPQ = T.TYPQ
                        where T.FSTN = @FSTNEW AND M_ILPQT.TDEST = @TDEST;

                        insert into M_ILPQT (TDEST, DTS, IDN, KSE, DTQ, TYPQ, DTE, DTIM, RSRC, NCO, NCK, NCE, NCG, AVOL, FSTPV, DTPV, {string.Join(",", M_ILPQHelper.loadProfileValues)}, UCD  )
                        select distinct @TDEST TDEST, T.DTS, M_ILPQP.IDN, M_ILPQP.KSE, M_ILPQP.DTQ, M_ILPQP.TYPQ, M_ILPQP.DTE, DTIM, RSRC, NCO, NCK, NCE, NCG, AVOL, FSTPV, DTPV, {string.Join(",", M_ILPQHelper.loadProfileValues)}, @DTNOW as UCD
                        from #T as T inner join M_ILPQP on T.ID = M_ILPQP.ID
                        where T.FSTN = @FSTNEW;
                      
                    END TRY
                    BEGIN CATCH
                        THROW
                    END CATCH;
                ");
                qb.AddParam("ZEROHHMM", "0000");
                qb.AddParam("PTAG", marker);
                qb.AddParam("KS", MdmServiceKind.Electric.GetDbValue());
                qb.AddParam("DTNOW", DateTime.Now, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam("FSTVAL", currentStatus.GetDbValue());
                qb.AddParam("FSTNEW", newStatus.GetDbValue());
                qb.AddParam("FSTFIN", MdmLoadProfileStatus.FinalStatus.GetDbValue());               
                qb.AddParam("DATECUTOFF", DateTime.Now.Date.AddMinutes(cutOffMinutesThresholdForExport * -1).ToString("yyyyMMddHHmm"));
                qb.AddParam("CUTOFF", cutOffMinutesThresholdForExport);
                qb.AddParam("FCHECKED", "X");
                qb.AddParam("TDEST", MdmReadingDestinationType.MCDM.GetDbValue());
                qb.AddParam("PARCDM", MdmSwSettingConstants.ParamCodeForMCDM);

                string para = string.Join("", qb.Parameters.Select(tt => @$"DECLARE @{tt.Name} varchar(50) = '{tt.Value}';
                "));
                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ILPQP>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int InsertIntoExportTableMdmm(long marker, MdmLoadProfileStatus currentStatus, uint monthsBackward, ITrnUnitOfWork uow)
        {

            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();
 
                qb.Append($@"

                    select distinct M_ILPQInt.IDN, M_ILPQInt.KSE, M_ILPQInt.DTQ, M_ILPQInt.TYPQ,
                            CASE WHEN M_ILPQP.DTQ >= @DTMIN THEN 'O' ELSE 'K' END VALID,
                           M_ILPQInt.DTE, M_ILPQInt.RSRC, M_ILPQInt.NCO, M_ILPQInt.NCK, M_ILPQInt.NCE, M_ILPQInt.NCG, M_ILPQInt.AVOL, M_ILPQInt.FSTPV, M_ILPQInt.DTPV, MMU.KMU,
                           {string.Join(",", M_ILPQHelper.loadProfileValues.Select(t => "M_ILPQInt." + t))}
                    INTO #T
                    from M_ILPQ M_ILPQInt
                    inner join CFGNEG on CFGNEG.IDN = M_ILPQInt.IDN and CFGNEG.PARAM = @PARMDMM
                    inner join M_ILPQP on M_ILPQInt.IDN = M_ILPQP.IDN and M_ILPQInt.KSE = M_ILPQP.KSE and M_ILPQInt.DTQ = M_ILPQP.DTQ 
                    inner join MMU on MMU.IDN = M_ILPQInt.IDN and MMU.KSE = M_ILPQInt.KSE and substring(M_ILPQInt.DTQ,1,8) between MMU.DMON and MMU.DMOF                    
                    inner join UTE on UTE.IDN = M_ILPQInt.IDN and UTE.KUT = MMU.KUT
                    inner join MTM on MTM.IDN = UTE.IDN and MTM.KTM = MMU.KTM and MTM.TTM <> 'C' --escludo i GME
                    inner join PPR on UTE.IDN = PPR.IDN and UTE.KPP = PPR.KPP
                    --individuano cabina del pod
                  
                     LEFT JOIN UTPAR2G U2G ON U2G.IDN = UTE.IDN AND U2G.KUT = UTE.KUT AND substring(M_ILPQInt.DTQ,1,8) BETWEEN U2G.DTIN AND U2G.DTEN

                    --parametro globale usato per le cabine dove on è definita una data di passaggio
                    LEFT JOIN CFGNEG C ON C.IDN = UTE.IDN AND C.PARAM = 'DECO'
                    --per tutte le utenze di ruolo prelievo la data della curva deve essere minore stretto alla data di fine trattamento della curva 1G

                    where M_ILPQP.PTAG = @PTAG and M_ILPQP.FST = @FSTVAL
                        and M_ILPQInt.TYPQ in('{string.Join("','", M_ILPQHelper.MeasureTypesForMdmm.Select(tt => tt.GetDbValue()))}') 
                        and exists (select * from UTPAR where UTPAR.IDN = M_ILPQInt.IDN and UTPAR.PAR = 'TRT' and UTPAR.KUT = MMU.KUT and substring(M_ILPQInt.DTQ,1,8) between UTPAR.DTIN and UTPAR.DTEN and UTPAR.VAS = 'Orario')

                        -- SE è true la condizione non mando la curva perchè il POD è prelievo 2G con inizio gestione MCDM superata
                        AND CASE WHEN PPR.FCAT in ('E') AND substring(M_ILPQInt.DTQ,1,8) >= COALESCE(U2G.DECO, C.VALPARAM, '00000000')
                        AND 
                        EXISTS (
						    SELECT U.IDN
						    FROM UTE U
						    INNER JOIN MMU ON MMU.IDN = UTE.IDN AND MMU.KUT = U.KUT AND substring(M_ILPQInt.DTQ,1,8) BETWEEN MMU.DMON AND MMU.DMOF
						    INNER JOIN MTM ON MTM.IDN = UTE.IDN AND MTM.KTM = MMU.KTM AND MTM.TTM = 'E'
						    INNER JOIN KMTE ON KMTE.KTE = MTM.KTE AND KMTE.X2G = 'X'
						    LEFT JOIN UTPAR ON UTPAR.IDN = UTE.IDN AND UTPAR.KUT = U.KUT AND UTPAR.PAR = 'TRT' AND substring(M_ILPQInt.DTQ,1,8) BETWEEN UTPAR.DTIN AND UTPAR.DTEN
						  
						    LEFT JOIN UTPAR2G U2G ON U2G.IDN = UTE.IDN AND U2G.KUT = UTE.KUT AND substring(M_ILPQInt.DTQ,1,8) BETWEEN U2G.DTIN AND U2G.DTEN
						    LEFT JOIN CFGNEG CMT3P ON CMT3P.IDN = UTE.IDN AND CMT3P.PARAM = 'MT3P' AND CMT3P.VALPARAM = 'X'


						    WHERE U.IDN = UTE.IDN AND U.KUT = UTE.KUT
						    AND U.DTPMS <= substring(M_ILPQInt.DTQ,1,8)
						   AND CASE WHEN CMT3P.IDN IS NULL THEN '00000000' WHEN UTPAR.VAS = 'Orario' THEN ISNULL(U2G.DDOFO,99999999) ELSE ISNULL(U2G.DDOF,99999999) END
                            <= substring(M_ILPQInt.DTQ,1,8)
                        )
                        THEN NULL ELSE 'X' END = 'X'

                    BEGIN TRY
                        delete M_ILPQT from M_ILPQT
                        inner join #T as T on M_ILPQT.IDN = T.IDN and M_ILPQT.KSE = T.KSE and M_ILPQT.DTQ = T.DTQ and M_ILPQT.TYPQ = T.TYPQ
                        where M_ILPQT.TDEST = @TDEST and T.VALID = 'O'

                        insert into M_ILPQT (TDEST, DTS, IDN, KSE, DTQ, TYPQ, DTE, DTIM, RSRC, NCO, NCK, NCE, NCG, AVOL, FSTPV, DTPV, {string.Join(",", M_ILPQHelper.loadProfileValues)}, UCD, KMU)
                        select distinct @TDEST TDEST,  dbo.PackDateTime(DATEADD(d, 1, dbo.UnpackDateTime(DTQ)), 14) DTS, IDN, KSE, DTQ, TYPQ, DTE, @DTNOW DTIM, RSRC, NCO, NCK, NCE, NCG, AVOL, FSTPV, DTPV, {string.Join(",", M_ILPQHelper.loadProfileValues)}, @DTNOW as UCD, KMU
                        from #T T
                        where T.VALID = 'O'
                
                    END TRY
                    BEGIN CATCH
                        THROW
                    END CATCH;
                ");

                qb.AddParam("PTAG", marker);
                qb.AddParam("DTNOW", DateTime.Now, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam("FSTVAL", currentStatus.GetDbValue());
                qb.AddParam("TDEST", MdmReadingDestinationType.MDMM.GetDbValue());
                qb.AddParam("DTMIN", CalculateFirstOfMonth(monthsBackward), StringDateMode.yyyyMMddHHmm);
                
                qb.AddParam("PARMDMM", "CON1");
                
                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ILPQP>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }
        private static DateTime CalculateFirstOfMonth(uint months)
        {
            int monthsToSubtract = (int)months * -1;

            var calculatedFrom = DateTime.Now.AddMonths(monthsToSubtract);

            var item = new DateTime(calculatedFrom.Year, calculatedFrom.Month, 1);

            return item;
        }


        public static int ChangeStatusByIdAndLog(long id, MdmLoadProfileStatus currentStatus, MdmLoadProfileStatus newStatus, bool resetPtag, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@" 
                    update M_ILPQP set { (resetPtag ? "PTAG = NULL," : "") } FST = @FSTNEW 
                    output inserted.ID, @DTP as DTP, @FSTCUR as FSTO, @FSTNEW as FSTN, inserted.IDN, inserted.KSE, inserted.DTQ, inserted.TYPQ into M_ILPQPH (ID, DTP, FSTO, FSTN, IDN, KSE, DTQ, TYPQ)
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

        public static int ChangeStatusAndLog(long marker, MdmLoadProfileStatus currentStatus, MdmLoadProfileStatus newStatus, bool resetPtag, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@" 
                    update M_ILPQP set { (resetPtag ? "PTAG = NULL," : "") } FST = @FSTNEW 
                    output inserted.ID, @DTP as DTP, @FSTCUR as FSTO, @FSTNEW as FSTN, inserted.IDN, inserted.KSE, inserted.DTQ, inserted.TYPQ into M_ILPQPH (ID, DTP, FSTO, FSTN, IDN, KSE, DTQ, TYPQ)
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

        public static int DeleteAndLog(long marker, MdmLoadProfileStatus currentStatus, MdmLoadProfileStatus newStatus, ITrnUnitOfWork uow, Dictionary<string, List<MdmServiceKind>> servicesByIdn = null)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                var serviceFilter = BuildServiceIdnFilter(servicesByIdn);

                var joinSubquery = string.Empty;
                if (!servicesByIdn.IsNullOrEmpty())
                {
                    joinSubquery = "inner join MSE on MSE.IDN = PROCLP.IDN and MSE.KSE = PROCLP.KSE";
                }

                qb = uow.CreateQueryBuilder();

                qb.Append($@" 
                    delete PROCLP 
                    output deleted.ID, @DTP as DTP, @FSTCUR as FSTO, @FSTNEW as FSTN, deleted.IDN, deleted.KSE, deleted.DTQ, deleted.TYPQ into M_ILPQPH (ID, DTP, FSTO, FSTN, IDN, KSE, DTQ, TYPQ)
                    from M_ILPQP PROCLP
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
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb);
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
			        insert into M_ILPQA (DTS, IDN, KSE, DTQ, TYPQ, DTE, RSRC, DTIM, NCO, NCK, NCE, NCG, UCD)
			        select @DTNOW, M_ILPQP.IDN, M_ILPQP.KSE, M_ILPQP.DTQ, M_ILPQP.TYPQ, M_ILPQP.DTE, M_ILPQP.RSRC, M_ILPQP.DTIM, M_ILPQP.NCO, M_ILPQP.NCK, M_ILPQP.NCE, M_ILPQP.NCG, @DTNOW
			        from M_ILPQP
			        inner join MSE on MSE.IDN = M_ILPQP.IDN and MSE.KSE = M_ILPQP.KSE
			        where M_ILPQP.PTAG = @PTAG {serviceFilter}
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

        public static int ChangeStatus(long marker, MdmLoadProfileStatus currentStatus, MdmLoadProfileStatus newStatus, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@" 
                    update M_ILPQP set PTAG = NULL, FST = @FSTNEW 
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

        public static int UnmarkForCleanup(long cleanupTag, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();
                int affectedRowsCount = 0;

                qb.Append($"update M_ILPQP set PTAG = NULL where PTAG <= @PTAG ");
                qb.AddParam("PTAG", cleanupTag);

                affectedRowsCount += qb.Execute();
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

                qb.Append($" delete from M_ILPQP where PTAG = @PTAG ");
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

        public static void Create(M_ILPQP item, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@$"insert into M_ILPQP (FST, IDN, KSE, DTQ, TYPQ, NCO, NCK, NCE, NCG, AVOL, DTE, DTIM, RSRC, FSTPV, DTPV, H0015, H0030, H0045, H0100, H0115, H0130, H0145, H0200, H0215, H0230, H0245, H0300, H0315, H0330, H0345, H0400, H0415, H0430, H0445, H0500, H0515, H0530, H0545,H0600, H0615, H0630, H0645, H0700, H0715, H0730, H0745, H0800, H0815, H0830, H0845, H0900, H0915, H0930, H0945, H1000, H1015, H1030, H1045, H1100, H1115, H1130, H1145, H1200, H1215, H1230, H1245, H1300, H1315, H1330, H1345, H1400, H1415, H1430, H1445, H1500, H1515, H1530, H1545, H1600, H1615, H1630, H1645, H1700, H1715,H1730, H1745, H1800, H1815, H1830, H1845, H1900, H1915, H1930, H1945, H2000, H2015, H2030, H2045, H2100, H2115, H2130, H2145, H2200, H2215, H2230, H2245, H2300, H2315, H2330, H2345, H2400, H2415, H2430, H2445, H2500, C0015, C0030, C0045, C0100, C0115, C0130, C0145, C0200, C0215, C0230, C0245, C0300, C0315, C0330, C0345,C0400, C0415, C0430, C0445, C0500, C0515, C0530, C0545, C0600, C0615, C0630, C0645, C0700, C0715, C0730, C0745, C0800, C0815, C0830, C0845, C0900, C0915, C0930, C0945, C1000, C1015, C1030, C1045, C1100, C1115, C1130, C1145, C1200, C1215, C1230, C1245, C1300, C1315, C1330, C1345, C1400, C1415, C1430, C1445, C1500, C1515,C1530, C1545, C1600, C1615, C1630, C1645, C1700, C1715, C1730, C1745, C1800, C1815, C1830, C1845, C1900, C1915, C1930, C1945, C2000, C2015, C2030, C2045, C2100, C2115, C2130, C2145, C2200, C2215, C2230, C2245, C2300, C2315, C2330, C2345, C2400, C2415, C2430, C2445, C2500,UCD) 
                values (@FST, @IDN, @KSE, @DTQ, @TYPQ, @NCO, @NCK, @NCE, @NCG, @AVOL, @DTE, @DTIM, @RSRC, @FSTPV, @DTPV, @H0015, @H0030, @H0045, @H0100, @H0115, @H0130, @H0145, @H0200, @H0215, @H0230, @H0245, @H0300, @H0315, @H0330, @H0345, @H0400, @H0415, @H0430, @H0445, @H0500,@H0515, @H0530, @H0545, @H0600, @H0615, @H0630, @H0645, @H0700, @H0715, @H0730, @H0745, @H0800, @H0815, @H0830, @H0845, @H0900, @H0915, @H0930, @H0945, @H1000, @H1015, @H1030, @H1045, @H1100, @H1115, @H1130, @H1145, @H1200, @H1215, @H1230, @H1245, @H1300, @H1315, @H1330, @H1345, @H1400, @H1415, @H1430, @H1445, @H1500,@H1515, @H1530, @H1545, @H1600, @H1615, @H1630, @H1645, @H1700, @H1715, @H1730, @H1745, @H1800, @H1815, @H1830, @H1845, @H1900, @H1915, @H1930, @H1945, @H2000, @H2015, @H2030, @H2045, @H2100, @H2115, @H2130, @H2145, @H2200, @H2215, @H2230, @H2245, @H2300, @H2315, @H2330, @H2345, @H2400, @H2415, @H2430, @H2445, @H2500,@C0015, @C0030, @C0045, @C0100, @C0115, @C0130, @C0145, @C0200, @C0215, @C0230, @C0245, @C0300, @C0315, @C0330, @C0345, @C0400, @C0415, @C0430, @C0445, @C0500, @C0515, @C0530, @C0545, @C0600, @C0615, @C0630, @C0645, @C0700, @C0715, @C0730, @C0745, @C0800, @C0815, @C0830, @C0845, @C0900, @C0915, @C0930, @C0945, @C1000,@C1015, @C1030, @C1045, @C1100, @C1115, @C1130, @C1145, @C1200, @C1215, @C1230, @C1245, @C1300, @C1315, @C1330, @C1345, @C1400, @C1415, @C1430, @C1445, @C1500, @C1515, @C1530, @C1545, @C1600, @C1615, @C1630, @C1645, @C1700, @C1715, @C1730, @C1745, @C1800, @C1815, @C1830, @C1845, @C1900, @C1915, @C1930, @C1945, @C2000,@C2015, @C2030, @C2045, @C2100, @C2115, @C2130, @C2145, @C2200, @C2215, @C2230, @C2245, @C2300, @C2315, @C2330, @C2345, @C2400, @C2415, @C2430, @C2445, @C2500, @UCD)");

                qb.AddParams(item);
                qb.Execute();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb);
                throw;
            }
        }
    }
}