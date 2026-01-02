using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx
{
    public static class M_IREATDB
    {
        public static int MarkItems(long marker, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                string queryMaxItems = maxItems > 0 ? $"top ({maxItems})" : string.Empty;
                qb = uow.CreateQueryBuilder();

                qb.Append($@" 
                    update {queryMaxItems} M_IREAT set PTAG = {marker} 
                    from M_IREAT
                    where PTAG is null and DTS <= @DTNOW 
                ");
                qb.AddParam("PTAG", marker);
                qb.AddParam("DTNOW", DateTime.Now, StringDateMode.yyyyMMddHHmmss);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_IREA>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int ExportToM_IREE(long marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {

                qb = uow.CreateQueryBuilder(uow.SlowQueryTimeout);
                qb.Append($@"
                        DECLARE @ProcessedReadings int;

                        select distinct M_IREAT.ID, M_IREAT.IDN, M_IREAT.KSE, M_IREAT.DTCL, substring(M_IREAT.DTCL, 1, 8) as DTL, substring(M_IREAT.DTCL, 9, 4) as HML, M_IREAT.TLE,
                        case when M_IREAT.TYPL in ('AST', 'APT','IPT','IST','CPT','CST','PPA','PPQ') then MAX(MMU.FXC) else null end FXC,
                        case when MAX(MMU.FXC) = 'X' THEN  
                            case M_IREAT.TYPL
                            when 'AST' then 'APT'
                            when 'APT' then 'AST'
                            when 'IPT' then 'IST'
                            when 'IST' then 'IPT'
                            when 'CPT' then 'CST'
                            when 'CST' then 'CPT'
                            when 'PPA' then 'PPQ'
                            when 'PPQ' then 'PPA'
                            else
                               M_IREAT.TYPL
                            end
                        else
                            M_IREAT.TYPL
                        end 
                        as TYPL
                    
                        into #T
                        from M_IREAT 
                        left join MMU on MMU.IDN = M_IREAT.IDN and M_IREAT.KSE = MMU.KSE and LEFT(M_IREAT.DTCL,8) between MMU.DMON and MMU.DMOF
                        where M_IREAT.PTAG = @PTAG
                        group by M_IREAT.ID, M_IREAT.IDN, M_IREAT.KSE, M_IREAT.DTCL, M_IREAT.TLE,  M_IREAT.TYPL;

                        BEGIN TRY
                            insert into M_IREE (IDN, KSE, DTL, HML, TYPL, TLE, DTE, FVAL, FVALD, RSRC, TSRC, VTOT, VR1, VR2, VR3, VR4, VR5, VR6, FXC, UCD, UPD)
                            select M_IREAT.IDN, M_IREAT.KSE, c.DTL, c.HML, c.TYPL, M_IREAT.TLE, M_IREAT.DTE, M_IREAT.FVAL, M_IREAT.FVALD, M_IREAT.RSRC, M_IREAT.TSRC, M_IREAT.VTOT / 1000., M_IREAT.VR1 / 1000., M_IREAT.VR2 / 1000., M_IREAT.VR3 / 1000., M_IREAT.VR4 / 1000., M_IREAT.VR5 / 1000., M_IREAT.VR6 / 1000.,
                              c.FXC, @DTNOW as UCD, @DTNOW as UPD
                            from M_IREAT
                            inner join #T c ON M_IREAT.ID = c.ID;

                            select @ProcessedReadings = @@ROWCOUNT;

                            insert into M_IREATH (DTP, TDEST, DTS, IDN, KSE, DTCL, TYPL, TLE, TSRC, DTE, FVAL, FVALD, RSRC, VTOT, VR1, VR2, VR3, VR4, VR5, VR6, FSTPV, DTPV)
                            select @DTNOW as DTP, TDEST, DTS, M_IREAT.IDN, M_IREAT.KSE, M_IREAT.DTCL, M_IREAT.TYPL, M_IREAT.TLE, TSRC, DTE, FVAL,FVALD, RSRC, VTOT, VR1, VR2, VR3, VR4, VR5, VR6, FSTPV, DTPV
                            from #T as T
                            inner join M_IREAT on T.ID = M_IREAT.ID;
                            
                            delete from M_IREAT where PTAG = @PTAG;

                            select @ProcessedReadings;
                        END TRY
                        BEGIN CATCH
                            THROW;
                        END CATCH;
                ");
                qb.AddParam("PTAG", marker);
                qb.AddParam("DTNOW", DateTime.Now, StringDateMode.yyyyMMddHHmmss);

                int exportedRowsCount = qb.ExecuteScalar<int>();
                return exportedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_IREAT>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int UnmarkForCleanup(long cleanupTag, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();
                
                qb.Append($"update M_IREAT set PTAG = NULL where  PTAG <= @PTAG ");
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
    }
}