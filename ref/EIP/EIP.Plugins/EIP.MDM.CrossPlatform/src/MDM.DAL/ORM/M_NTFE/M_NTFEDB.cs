using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using TUFramework.TerranovaORM;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_NTFE
{
    public static class M_NTFEDB
    {
        public static M_NTFE Load(M_NTFEKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_NTFE>();
                qb.AddFilterClause(key);

                M_NTFE item = qb.Load<M_NTFE>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        private static void Normalize(M_NTFE item)
        {
            if (item.UCD == DateTime.MinValue || item.UCD == DateTime.MaxValue)
                item.UCD = DateTime.Now;
        }

        public static M_NTFE Create(M_NTFE item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                Normalize(item);

                qb = uow.CreateQueryBuilder();

                if (item.KNTFE.IsNullOrEmpty())
                    item.KNTFE = qb.NewId(x => x.Idn(item.IDN).Sequence("M_NTFE").Size(6));

                qb.Append(
                    @"insert into M_NTFE (IDN, TYPN, KNTFE, FST, KMU, KSE, DATS, DATR, DSENT, UCD)
                        values (@IDN, @TYPN, @KNTFE, @FST, @KMU, @KSE, @DATS, @DATR, @DSENT, @UCD)");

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

        public static int CreateMissingRowsForRetiEnergiaCommissioning(List<string> companyInternalIdItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@"
					BEGIN TRY
                        BEGIN TRANSACTION

                        update M_LOCK set MRK='{DateTime.Now.ToString("yyyyMMddHHmmssfff")}' WHERE CODE = '{M_LOCK.M_LOCKConstants.CommissioningMark}';

                        insert into M_NTFE (IDN, TYPN, KNTFE, FST, KMU, UCD)
                        select MMU.IDN, '{MdmErpNotificationCode.Commissioning}', MMU.KMU, '{MdmErpNotificationStatus.New.GetDbValue()}', MMU.KMU, '{DateTime.Now.GetDbValue(StringDateMode.yyyyMMddHHmmss)}'
                        from MMU
                        inner join UTE on UTE.IDN = MMU.IDN AND UTE.KUT = MMU.KUT AND UTE.KS = 'E'
                        inner join MSE on MSE.IDN = MMU.IDN and MSE.KSE = MMU.KSE
                        inner join XLUT on XLUT.KLU = MSE.PRT and XLUT.LKS = MSE.KS and XLUT.LUT = 'PRT' and SUBSTRING(XLUT.DL,1,7) in ('ENEL_1G', 'ENEL_2G')
                        left join M_NTFE on M_NTFE.IDN = MMU.IDN and M_NTFE.KNTFE = MMU.KMU and M_NTFE.TYPN = '{MdmErpNotificationCode.Commissioning}' 
                        where MMU.IDN in ('{string.Join("','", companyInternalIdItems)}') and MMU.DMOF > '9' and M_NTFE.IDN is null;

                        COMMIT TRANSACTION
                    END TRY
                    BEGIN CATCH
                        ROLLBACK;
	                    THROW;
                    END CATCH;
                ");

                int createdRows = qb.Execute();
                return createdRows - 1;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);

                if (uow.Context.Data.IsUniqueConstraintViolatedException(ex))
                    return 0;
                else
                    throw;
            }
        }

        public static int CreateMissingRowsForRetiEnergia2GEnabling(List<string> companyInternalIdItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@"
					BEGIN TRY
                        BEGIN TRANSACTION

                        update M_LOCK set MRK='{DateTime.Now.ToString("yyyyMMddHHmmssfff")}' WHERE CODE = '{M_LOCK.M_LOCKConstants._2GEnablingMark}';

                        insert into M_NTFE (IDN, TYPN, KNTFE, FST, KMU, UCD)
                        select MMU.IDN, '{MdmErpNotificationCode._2GEnabling}', MMU.KMU, '{MdmErpNotificationStatus.New.GetDbValue()}', MMU.KMU, '{DateTime.Now.GetDbValue(StringDateMode.yyyyMMddHHmmss)}'
                        from MMU
                        inner join UTE on UTE.IDN = MMU.IDN AND UTE.KUT = MMU.KUT AND UTE.KS = 'E'
                        inner join MSE on MSE.IDN = MMU.IDN and MSE.KSE = MMU.KSE
                        inner join XLUT on XLUT.KLU = MSE.PRT and XLUT.LKS = MSE.KS and XLUT.LUT = 'PRT' and XLUT.DL in ('ENEL_2G_GEMIS', 'ENEL_2G_GESIS', 'ENEL_2G_GETIS')
                        left join M_NTFE on M_NTFE.IDN = MMU.IDN and M_NTFE.KNTFE = MMU.KMU and M_NTFE.TYPN = '{MdmErpNotificationCode._2GEnabling}' 
                        where MMU.IDN in ('{string.Join("','", companyInternalIdItems)}') and MMU.DMOF > '9' and M_NTFE.IDN is null;

                        COMMIT TRANSACTION
                    END TRY
                    BEGIN CATCH
                        ROLLBACK;
	                    THROW;
                    END CATCH;
                ");

                int createdRows = qb.Execute();
                return createdRows - 1;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);

                if (uow.Context.Data.IsUniqueConstraintViolatedException(ex))
                    return 0;
                else
                    throw;
            }
        }

        public static int CreateMissingRowsForRetiEnergiaWorkOrdersPerformance(List<string> companyInternalIdItems, ITrnUnitOfWork uow)
        {
            string[] cmoList = new string[] {
                MdmInternalWorkOrderCode.AccountTransfer.GetDbValue(),
                MdmInternalWorkOrderCode.ContractDataVariations.GetDbValue(),
                MdmInternalWorkOrderCode.DeviceReprogramming.GetDbValue(),
                MdmInternalWorkOrderCode.HesUpdate.GetDbValue(),
                MdmInternalWorkOrderCode.SupplyActivation.GetDbValue(),
                MdmInternalWorkOrderCode.SupplyActivationPostArrearage.GetDbValue(),
                MdmInternalWorkOrderCode.SupplyDisconnection.GetDbValue(),
                MdmInternalWorkOrderCode.SupplyDisconnectionForArrearage.GetDbValue(),
                MdmInternalWorkOrderCode.SupplyReductionForArrearage.GetDbValue(),
                MdmInternalWorkOrderCode.EndDeviceConfiguration.GetDbValue(),
            };

            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@"
					BEGIN TRY
                        BEGIN TRANSACTION

                        select M_PROC.IDN, '{MdmErpNotificationCode.WorkOrdersPerformance}' TYPN, M_PROC.KPROC KNTFE, '{MdmErpNotificationStatus.New.GetDbValue()}' FST, '{DateTime.Now.GetDbValue(StringDateMode.yyyyMMddHHmmss)}' UCD
                        into #NTFE
                        from M_PROC
                        inner join MSE on M_PROC.IDN = MSE.IDN and M_PROC.KSE = MSE.KSE 
                        inner join XLUT on XLUT.KLU = MSE.PRT and XLUT.LKS = MSE.KS and XLUT.LUT = 'PRT' and SUBSTRING(XLUT.DL,1,7) in ('ENEL_1G', 'ENEL_2G')
                        left join M_NTFE on M_PROC.IDN = M_NTFE.IDN and M_PROC.KPROC = M_NTFE.KNTFE and M_NTFE.TYPN = '{MdmErpNotificationCode.WorkOrdersPerformance}'                    
                        where M_PROC.IDN in ('{string.Join("','", companyInternalIdItems)}') and M_PROC.EXMD = 'R' and M_PROC.ACTC in ('{string.Join("','", cmoList)}') and M_PROC.KS = 'E' and M_PROC.FST in ('O', 'K') and M_NTFE.IDN is null;

                        insert into M_NTFE (IDN, TYPN, KNTFE, FST, UCD) select IDN, TYPN, KNTFE, FST, UCD from #NTFE;

                        drop table #NTFE;

                        COMMIT TRANSACTION
                    END TRY
                    BEGIN CATCH
                        ROLLBACK;
	                    THROW;
                    END CATCH;
                ");

                int createdRows = qb.Execute();
                return createdRows - 1;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);

                if (uow.Context.Data.IsUniqueConstraintViolatedException(ex))
                    return 0;
                else
                    throw;
            }
        }

        public static List<M_NTFE_PROCESSED_INFO> ProcessRowsForRetiEnergiaCommissioningAlghorithm(string marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                // TODO(Gabriele): switch between services, currently M_IREA.TYPL in ('APT') straight on query

                qb.Append($@"
                    select M_IREA.* 
                    into #R
                    from M_NTFE
                    inner join MMU on MMU.IDN=M_NTFE.IDN and MMU.KMU=M_NTFE.KMU
                    inner join M_IREA on M_IREA.IDN=MMU.IDN and M_IREA.KSE=MMU.KSE and M_IREA.DTCL >= MMU.DMON
                    where M_NTFE.FST = @FSTN and M_NTFE.PTAG=@PTAG;

                    select M_NTFE.IDN, M_NTFE.TYPN, M_NTFE.KNTFE, MMU.CODMSE, UTE.CODUTE, MIN(COALESCE(SUBSTRING(R.DTCL,1,8),SUBSTRING(M_IDED.VAL,CHARINDEX('{TrnSeparators.PropertiesSeparator}',M_IDED.VAL,1)+1,8))) VAL
                    from M_NTFE
                    inner join MMU on MMU.IDN = M_NTFE.IDN and MMU.KMU = M_NTFE.KNTFE 
                    inner join UTE on UTE.IDN = MMU.IDN and UTE.KUT = MMU.KUT AND UTE.KS = 'E' 
                    inner join MSE on MSE.IDN = MMU.IDN and MSE.KSE = MMU.KSE
                    inner join XLUT on XLUT.KLU = MSE.PRT and XLUT.LKS = MSE.KS and XLUT.LUT = 'PRT' and SUBSTRING(XLUT.DL,1,7) in ('ENEL_1G', 'ENEL_2G')
                    left join #R as R on R.IDN = M_NTFE.IDN and R.KSE = MMU.KSE and R.RSRC in ('{MdmExternalDataSource.Hes.GetDbValue()}') and R.TYPL in ('{MdmReadingMeasureType.Tot_EnActive_Wit.GetDbValue()}') and R.FVAL not in ('{MdmReadingValidity.Null.GetDbValue()}') and R.DTCL >= MMU.DMON
                    left join M_IDED on M_IDED.IDN = M_NTFE.IDN and M_IDED.KSE = MMU.KSE and M_IDED.CODE = '{MdmDeviceDataCode.ReachabilityStatus}' and M_IDED.RSRC in ('{MdmExternalDataSource.Hes.GetDbValue()}') and M_IDED.DTU >= MMU.DMON and SUBSTRING(M_IDED.VAL,CHARINDEX(',',M_IDED.VAL,1)+1,8) <= @DTNOW
                    where M_NTFE.FST = @FSTN and M_NTFE.PTAG=@PTAG and (M_IDED.IDN is not null or R.IDN is not null) and M_NTFE.TYPN='{MdmErpNotificationCode.Commissioning}' 
                    group by M_NTFE.IDN, M_NTFE.TYPN, M_NTFE.KNTFE, M_NTFE.KMU, MMU.CODMSE, UTE.CODUTE
                ");

                qb.AddParam("PTAG", marker);
                qb.AddParam("FSTN", MdmErpNotificationStatus.New);
                qb.AddParam("DTNOW", DateTime.Now, StringDateMode.yyyyMMdd);

                List<M_NTFE_PROCESSED_INFO> items = qb.Search<M_NTFE_PROCESSED_INFO>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static List<M_NTFE_PROCESSED_INFO_ForRetiEnergia2GEnablingInfoAlghorithm> ProcessRowsForRetiEnergia2GEnablingInfoAlghorithm(string marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@"
                    select M_NTFE.IDN, M_NTFE.TYPN, M_NTFE.KNTFE, MMU.CODMSE, UTE.CODUTE
                    , case when APT.DTCL is not null or IPT.DTCL is not null or PPA.DTCL is not null or AST.DTCL is not null or IST.DTCL is not null or PPQ.DTCL is not null
                    then coalesce(APT.DTCL, IPT.DTCL, PPA.DTCL, AST.DTCL, IST.DTCL, PPQ.DTCL) else null end VAL
                    , APT.VR1 as APT_VR1, APT.VR2 as APT_VR2, APT.VR3 as APT_VR3, APT.VR4 as APT_VR4, APT.VR5 as APT_VR5, APT.VR6 as APT_VR6 
                    , AST.VR1 as AST_VR1, AST.VR2 as AST_VR2, AST.VR3 as AST_VR3, AST.VR4 as AST_VR4, AST.VR5 as AST_VR5, AST.VR6 as AST_VR6 
                    , IPT.VR1 as IPT_VR1, IPT.VR2 as IPT_VR2, IPT.VR3 as IPT_VR3, IPT.VR4 as IPT_VR4, IPT.VR5 as IPT_VR5, IPT.VR6 as IPT_VR6
                    , IST.VR1 as IST_VR1, IST.VR2 as IST_VR2, IST.VR3 as IST_VR3, IST.VR4 as IST_VR4, IST.VR5 as IST_VR5, IST.VR6 as IST_VR6 
                    , PPA.VR1 as PPA_VR1, PPA.VR2 as PPA_VR2, PPA.VR3 as PPA_VR3, PPA.VR4 as PPA_VR4, PPA.VR5 as PPA_VR5, PPA.VR6 as PPA_VR6 
                    , PPQ.VR1 as PPQ_VR1, PPQ.VR2 as PPQ_VR2, PPQ.VR3 as PPQ_VR3, PPQ.VR4 as PPQ_VR4, PPQ.VR5 as PPQ_VR5, PPQ.VR6 as PPQ_VR6
                    from M_NTFE
                    inner join MMU on MMU.IDN = M_NTFE.IDN and MMU.KMU = M_NTFE.KNTFE  
                    inner join UTE on UTE.IDN = MMU.IDN and UTE.KUT = MMU.KUT AND UTE.KS = 'E' 
                    inner join MSE on MSE.IDN = MMU.IDN and MSE.KSE = MMU.KSE
                    inner join XLUT on XLUT.KLU = MSE.PRT and XLUT.LKS = MSE.KS and XLUT.LUT = 'PRT' and XLUT.DL in ('ENEL_2G_GEMIS', 'ENEL_2G_GESIS', 'ENEL_2G_GETIS')
                    left join M_IREA APT on APT.IDN = M_NTFE.IDN and APT.KSE = MMU.KSE and APT.RSRC in ('{MdmExternalDataSource.Hes.GetDbValue()}') and APT.TYPL in ('{MdmReadingMeasureType.Tot_EnActive_Wit.GetDbValue()}') and APT.FVAL not in ('{MdmReadingValidity.Null.GetDbValue()}') and APT.TLE in ('{MdmReadingType.Daily.GetDbValue()}') and APT.DTCL = (select MIN(i.DTCL) from M_IREA i where i.IDN = APT.IDN and i.KSE = APT.KSE and i.TYPL = APT.TYPL and i.RSRC in ('{MdmExternalDataSource.Hes.GetDbValue()}') and i.FVAL not in ('{MdmReadingValidity.Null.GetDbValue()}') and i.TLE in ('{MdmReadingType.Daily.GetDbValue()}') and left(i.DTCL,8) >= MMU.DMON)
                    left join M_IREA AST on AST.IDN = M_NTFE.IDN and AST.KSE = MMU.KSE and AST.RSRC in ('{MdmExternalDataSource.Hes.GetDbValue()}') and AST.TYPL in ('{MdmReadingMeasureType.Tot_EnActive_Exc.GetDbValue()}') and AST.FVAL not in ('{MdmReadingValidity.Null.GetDbValue()}') and AST.TLE in ('{MdmReadingType.Daily.GetDbValue()}') and AST.DTCL = (select MIN(i.DTCL) from M_IREA i where i.IDN = AST.IDN and i.KSE = AST.KSE and i.TYPL = AST.TYPL and i.RSRC in ('{MdmExternalDataSource.Hes.GetDbValue()}') and i.FVAL not in ('{MdmReadingValidity.Null.GetDbValue()}') and i.TLE in ('{MdmReadingType.Daily.GetDbValue()}') and left(i.DTCL,8) >= MMU.DMON)
                    left join M_IREA IPT on IPT.IDN = M_NTFE.IDN and IPT.KSE = MMU.KSE and IPT.RSRC in ('{MdmExternalDataSource.Hes.GetDbValue()}') and IPT.TYPL in ('{MdmReadingMeasureType.Tot_IndReactiveEn_Wit.GetDbValue()}') and IPT.FVAL not in ('{MdmReadingValidity.Null.GetDbValue()}') and IPT.TLE in ('{MdmReadingType.Daily.GetDbValue()}') and IPT.DTCL = (select MIN(i.DTCL) from M_IREA i where i.IDN = IPT.IDN and i.KSE = IPT.KSE and i.TYPL = IPT.TYPL and i.RSRC in ('{MdmExternalDataSource.Hes.GetDbValue()}') and i.FVAL not in ('{MdmReadingValidity.Null.GetDbValue()}') and i.TLE in ('{MdmReadingType.Daily.GetDbValue()}') and left(i.DTCL,8) >= MMU.DMON)
                    left join M_IREA IST on IST.IDN = M_NTFE.IDN and IST.KSE = MMU.KSE and IST.RSRC in ('{MdmExternalDataSource.Hes.GetDbValue()}') and IST.TYPL in ('{MdmReadingMeasureType.Tot_IndReactiveEn_Exc.GetDbValue()}') and IST.FVAL not in ('{MdmReadingValidity.Null.GetDbValue()}') and IST.TLE in ('{MdmReadingType.Daily.GetDbValue()}') and IST.DTCL = (select MIN(i.DTCL) from M_IREA i where i.IDN = IST.IDN and i.KSE = IST.KSE and i.TYPL = IST.TYPL and i.RSRC in ('{MdmExternalDataSource.Hes.GetDbValue()}') and i.FVAL not in ('{MdmReadingValidity.Null.GetDbValue()}') and i.TLE in ('{MdmReadingType.Daily.GetDbValue()}') and left(i.DTCL,8) >= MMU.DMON)
                    left join M_IREA PPA on PPA.IDN = M_NTFE.IDN and PPA.KSE = MMU.KSE and PPA.RSRC in ('{MdmExternalDataSource.Hes.GetDbValue()}') and PPA.TYPL in ('{MdmReadingMeasureType.PeakPower_Active_Wit.GetDbValue()}') and PPA.FVAL not in ('{MdmReadingValidity.Null.GetDbValue()}') and PPA.TLE in ('{MdmReadingType.Daily.GetDbValue()}') and PPA.DTCL = (select MIN(i.DTCL) from M_IREA i where i.IDN = PPA.IDN and i.KSE = PPA.KSE and i.TYPL = PPA.TYPL and i.RSRC in ('{MdmExternalDataSource.Hes.GetDbValue()}') and i.FVAL not in ('{MdmReadingValidity.Null.GetDbValue()}') and i.TLE in ('{MdmReadingType.Daily.GetDbValue()}') and left(i.DTCL,8) >= MMU.DMON)
                    left join M_IREA PPQ on PPQ.IDN = M_NTFE.IDN and PPQ.KSE = MMU.KSE and PPQ.RSRC in ('{MdmExternalDataSource.Hes.GetDbValue()}') and PPQ.TYPL in ('{MdmReadingMeasureType.PeakPower_Active_Exc.GetDbValue()}') and PPQ.FVAL not in ('{MdmReadingValidity.Null.GetDbValue()}') and PPQ.TLE in ('{MdmReadingType.Daily.GetDbValue()}') and PPQ.DTCL = (select MIN(i.DTCL) from M_IREA i where i.IDN = PPQ.IDN and i.KSE = PPQ.KSE and i.TYPL = PPQ.TYPL and i.RSRC in ('{MdmExternalDataSource.Hes.GetDbValue()}') and i.FVAL not in ('{MdmReadingValidity.Null.GetDbValue()}') and i.TLE in ('{MdmReadingType.Daily.GetDbValue()}') and left(i.DTCL,8) >= MMU.DMON)					
                    where M_NTFE.FST = '{MdmErpNotificationStatus.New.GetDbValue()}' and M_NTFE.PTAG = '{marker}' and M_NTFE.TYPN = '{MdmErpNotificationCode._2GEnabling}' 
                ");

                List<M_NTFE_PROCESSED_INFO_ForRetiEnergia2GEnablingInfoAlghorithm> items = qb.Search<M_NTFE_PROCESSED_INFO_ForRetiEnergia2GEnablingInfoAlghorithm>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static List<M_NTFE_PROCESSED_INFO> ProcessRowsForRetiEnergiaWorkOrdersPerformance(string marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                // IDN;KPROC;ExternalActivityCode;Outcome;StartDate;ExecutionDate;
                qb.Append($@"
                    select M_NTFE.IDN, M_NTFE.TYPN, M_NTFE.KNTFE, P.CODMSE, P.CODUTE, 
                    (P.IDN + ';' + P.KPROC + ';' + COALESCE(P.EXTCODE,'-') + ';' + P.FST + ';' + P.DTS + ';' + COALESCE(D.DTEX,'') + ';') VAL
                    from M_NTFE
                    inner join M_PROC P on M_NTFE.IDN = P.IDN and M_NTFE.KNTFE = P.KPROC 
                    inner join M_PROCD D on D.IDN = P.IDN and D.KPROC = (select top 1 I.KPROC from M_PROCD I where I.IDN = P.IDN and I.KPROC = P.KPROC and I.FPY = 'X')  
                    where M_NTFE.FST = '{MdmErpNotificationStatus.New.GetDbValue()}' and M_NTFE.PTAG='{marker}' and M_NTFE.TYPN='{MdmErpNotificationCode.WorkOrdersPerformance}'
                ");

                List<M_NTFE_PROCESSED_INFO> items = qb.Search<M_NTFE_PROCESSED_INFO>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int BulkUpdateForProcessedItems(List<M_NTFE_PROCESSED_INFO> m_ntfe_processed_info, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                var validItems = m_ntfe_processed_info.Where(x => new M_NTFEKEY() { IDN = x.IDN, TYPN = x.TYPN, KNTFE = x.KNTFE }.IsValid());

                if (validItems.Count() == 0)
                    return 0;

                qb = uow.CreateQueryBuilder();

                Func<M_NTFE_PROCESSED_INFO, string> buildSelect = mntfe =>
                {
                    string querySelect = $"SELECT {mntfe.IDN.GetParamValue()} as IDN," +
                    $"{mntfe.TYPN.GetParamValue()} as TYPN, " +
                    $"{mntfe.KNTFE.GetParamValue()} as KNTFE, " +
                    $"{mntfe.DATS.GetParamValue()} as DATS"
                    ;
                    return querySelect;
                };

                var mntfeItems = validItems.Select(x => buildSelect(x));
                string itemsSelects = mntfeItems.SafeJoin(" union all ");

                qb.Append($@"update M_NTFE_TO_UPDATE set M_NTFE_TO_UPDATE.DATS = M_NTFE_ITEMS.DATS, M_NTFE_TO_UPDATE.FST='{MdmErpNotificationStatus.Processed.GetDbValue()}'
                    from M_NTFE as M_NTFE_TO_UPDATE");

                qb.Append($" inner join ({itemsSelects}) as M_NTFE_ITEMS");

                qb.Append(@" on M_NTFE_TO_UPDATE.IDN = M_NTFE_ITEMS.IDN
                    and M_NTFE_TO_UPDATE.TYPN = M_NTFE_ITEMS.TYPN
                    and M_NTFE_TO_UPDATE.KNTFE = M_NTFE_ITEMS.KNTFE
                    where 1=1");

                var affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int BulkUpdateForSentItems(List<M_NTFE_SENT_INFO> m_ntfe_sent_info, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                var validItems = m_ntfe_sent_info.Where(x => new M_NTFEKEY() { IDN = x.IDN, TYPN = x.TYPN, KNTFE = x.KNTFE }.IsValid());

                if (validItems.Count() == 0)
                    return 0;

                qb = uow.CreateQueryBuilder();

                Func<M_NTFE_SENT_INFO, string> buildSelect = mntfe =>
                {
                    string querySelect = $"SELECT {mntfe.IDN.GetParamValue()} as IDN," +
                    $"{mntfe.TYPN.GetParamValue()} as TYPN, " +
                    $"{mntfe.KNTFE.GetParamValue()} as KNTFE, " +
                    $"{mntfe.DSENT.GetParamValue(StringDateMode.yyyyMMddHHmmss)} as DSENT, " +
                    $"{mntfe.DATR.GetParamValue()} as DATR"
                    ;
                    return querySelect;
                };

                var mntfeItems = validItems.Select(x => buildSelect(x));
                string itemsSelects = mntfeItems.SafeJoin(" union all ");

                qb.Append($@"update M_NTFE_TO_UPDATE set M_NTFE_TO_UPDATE.PTAG=NULL, M_NTFE_TO_UPDATE.DSENT = M_NTFE_ITEMS.DSENT, M_NTFE_TO_UPDATE.FST = '{MdmErpNotificationStatus.Sent.GetDbValue()}', M_NTFE_TO_UPDATE.DATR = M_NTFE_ITEMS.DATR
                    from M_NTFE as M_NTFE_TO_UPDATE");

                qb.Append($" inner join ({itemsSelects}) as M_NTFE_ITEMS");

                qb.Append(@" on M_NTFE_TO_UPDATE.IDN = M_NTFE_ITEMS.IDN
                    and M_NTFE_TO_UPDATE.TYPN = M_NTFE_ITEMS.TYPN
                    and M_NTFE_TO_UPDATE.KNTFE = M_NTFE_ITEMS.KNTFE
                    where 1=1");

                var affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static List<M_NTFE> MarkForNotification(List<string> companyInternalIdItems, string marker, TrnStringArrayFilter notificationKind, int maxItems, ITrnUnitOfWork uow)
        {
            return Mark(companyInternalIdItems, MdmErpNotificationStatus.Processed, marker, notificationKind, maxItems, uow);
        }

        public static List<M_NTFE> MarkForProcessing(List<string> companyInternalIdItems, string marker, TrnStringArrayFilter notificationKind, int maxItems, ITrnUnitOfWork uow)
        {
            return Mark(companyInternalIdItems, MdmErpNotificationStatus.New, marker, notificationKind, maxItems, uow);
        }

        public static List<M_NTFE> Mark(List<string> companyInternalIdItems, MdmErpNotificationStatus status, string marker, TrnStringArrayFilter notificationKind, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                List<M_NTFE> items = new List<M_NTFE>();

                string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);

                qb = uow.CreateQueryBuilder(uow.SlowQueryTimeout);

                qb.Append($@" update {queryMaxItems} M_NTFE set PTAG = '{marker}' output inserted.*
            where M_NTFE.IDN in ('{string.Join("','", companyInternalIdItems)}') and M_NTFE.FST='{status.GetDbValue()}' and M_NTFE.PTAG is null ");

                qb.AddFilterClause(notificationKind, "M_NTFE.TYPN");

                items = qb.ExecuteWithOutput<M_NTFE>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static List<M_NTFE> Search(TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringArrayFilter kind, TrnEnumArrayFilter<MdmErpNotificationStatus> status, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"select * from M_NTFE where 1=1");

                qb.AddFilterClause(keySinfo, "IDN");
                qb.AddFilterClause(kind, "TYPN");
                qb.AddFilterClause(status, "FST");

                qb.ApplyTopClause(maxItems);

                var items = qb.Search<M_NTFE>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_NTFE>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static int Unmark(List<string> markers, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"update M_NTFE set PTAG = NULL where M_NTFE.PTAG in ('{string.Join("','", markers)}') ");

                int affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int UnmarkForCleanup(string cleanupTag, TrnStringArrayFilter notificationKind, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"update M_NTFE set PTAG = NULL where M_NTFE.PTAG <= '{cleanupTag}' ");

                qb.AddFilterClause(notificationKind, "TYPN");

                int affectedRowsCount = qb.Execute();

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
