using System;
using System.Collections.Generic;
using System.Data;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.UTPAR
{
    public static class UTPARDB
    {
        public static UTPAR Load(UTPARKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<UTPAR>();
                qb.AddFilterClause(key);

                UTPAR item = qb.Load<UTPAR>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static UTEUTPAR Load(MdmServiceKind service, UTPARKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append(QueryLoadSearch());

                qb.AddFilterEqualClause(service, "UTE.KS");
                qb.AddFilterClause(key, "UTPAR");

                UTEUTPAR item = qb.Load<UTEUTPAR>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static UTPARPrepaidSupplyPoint LoadPrepaidSupplyPoint(UTPARKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"select UTPAR.*, UTE.KS, UTE.CODUTE, MSE.KSE, MSE.CODMSE, 'R' Reachability
                    from UTPAR 
                    inner join UTE on UTE.IDN = UTPAR.IDN AND UTE.KUT = UTPAR.KUT     
                    inner join MMU on MMU.IDN = UTPAR.IDN AND MMU.KUT = UTPAR.KUT AND MMU.DMOF >= @DTNOW
                    inner join MSE ON MSE.IDN = MMU.IDN AND MSE.KSE = MMU.KSE
                    Where 1=1");

                qb.AddFilterClause(key, "UTPAR");
                qb.AddParam("DTNOW", DateTime.Now, StringDateMode.yyyyMMdd);

                UTPARPrepaidSupplyPoint item = qb.Load<UTPARPrepaidSupplyPoint>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<UTPAR> Search(TrnStringArrayFilter idn, TrnModelKeyArrayFilter<UTEKEY> keyUte, TrnStringArrayFilter supplyPointCode, string par, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"select UTPAR.*
                    from UTPAR
                    inner join UTE on UTE.IDN = UTPAR.IDN AND UTE.KUT = UTPAR.KUT                    
                    Where 1=1");

                qb.AddFilterClause(idn, "UTPAR.IDN");
                qb.AddFilterEqualClause(par, "UTPAR.PAR");
                qb.AddFilterClause(keyUte, "UTE");
                qb.AddFilterClause(supplyPointCode, "UTE.CODUTE");

                qb.ApplyTopClause(maxItems);

                List<UTPAR> items = qb.Search<UTPAR>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<UTPAR>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<UTEUTPAR> Search(MdmServiceKind service, TrnModelKeyArrayFilter<UTEKEY> keyUte, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter companyDescription, TrnModelKeyArrayFilter<UTPARKEY> keyUtpar, TrnStringArrayFilter param, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(QueryLoadSearch());

                qb.AddFilterEqualClause(service, "UTE.KS");
                qb.AddFilterClause(keyUte, "UTE");
                qb.AddFilterClause(keySinfo, "SINFO");
                qb.AddFilterClause(companyDescription, "SINFO.DNE1", DbType.String);
                qb.AddFilterClause(keyUtpar, "UTPAR");
                qb.AddFilterClause(param, "UTPAR.PAR");

                qb.ApplyTopClause(maxItems);

                List<UTEUTPAR> items = qb.Search<UTEUTPAR>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<UTEUTPAR>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<UTPARPrepaidSupplyPoint> SearchPrepaidSupplyPoint(TrnStringArrayFilter idn, TrnStringFilter idnEx, TrnStringArrayFilter supplyPointCode, TrnStringArrayFilter serialNumber, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                     @"select UTE.IDN, UTE.KUT, UTE.CODUTE, 'PPMD' PAR, UTPAR.VAS, UTPAR.DTIN, UTPAR.DTEN, UTE.KS, MSE.KSE, MSE.CODMSE, 'R' Reachability
                    from UTE             
                    inner join SINFO on SINFO.IDN = UTE.IDN        
                    inner join MMU on MMU.IDN = UTE.IDN AND MMU.KUT = UTE.KUT AND @DTNOW BETWEEN MMU.DMON AND MMU.DMOF
                    inner join MSE ON MSE.IDN = UTE.IDN AND MSE.KSE = MMU.KSE                    
                    left join UTPAR on UTPAR.IDN = UTE.IDN and UTPAR.KUT = UTE.KUT and UTPAR.PAR = @PAR and UTPAR.DTIN = @DTIN
                    Where 1=1");

                qb.AddFilterClause(idn, "UTPAR.IDN");
                qb.AddFilterClause(supplyPointCode, "UTE.CODUTE");
                qb.AddFilterClause(serialNumber, "MSE.CODMSE");
                qb.AddFilterClause(idnEx, "SINFO.IDNEX");
                qb.AddParam("PAR", UTPARConstants.PrepaymentMode);
                qb.AddParam("DTIN", DateTime.MinValue, StringDateMode.yyyyMMdd);
                qb.AddParam("DTNOW", DateTime.Now, StringDateMode.yyyyMMdd);

                qb.ApplyTopClause(maxItems);

                List<UTPARPrepaidSupplyPoint> items = qb.Search<UTPARPrepaidSupplyPoint>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<UTPAR>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        private static string QueryLoadSearch()
        {
            return $@"select UTE.IDN, UTE.KUT, UTE.CODUTE, UTE.KS, UTE.DTON, UTE.DTOF
                    , coalesce(UTE_MASTER.CODUTE, UTE.CODUTE) as MASTERCODE
                    , UTPAR.PAR, UTPAR.DTIN, UTPAR.DTEN, UTPAR.VAS
                    from UTE
                    inner join SINFO on SINFO.IDN = UTE.IDN
                    left join UTE UTE_MASTER on UTE_MASTER.IDN = UTE.IDN and UTE_MASTER.KUT = UTE.KUTP
                    left join UTPAR ON UTE.IDN = UTE.IDN and UTPAR.KUT = UTE.KUT
	                where 1=1";
        }

        public static UTPAR Create(UTPAR item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append("insert into UTPAR (IDN, KUT, PAR, DTIN, DTEN, VAS, VAN, UPS, UPD) values (@IDN, @KUT, @PAR, @DTIN, @DTEN, @VAS, @VAN, @UPS, @UPD)");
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

        public static UTPAR Update(UTPAR item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append("update UTPAR set VAS = @VAS, VAN = @VAN, UPS = @UPS, UPD = @UPD, DTEN = @DTEN where IDN = @IDN and KUT = @KUT and PAR = @PAR and DTIN = @DTIN ");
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

        public static int Delete(UTPARKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append("delete from UTPAR where 1=1").AddFilterClause(key);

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