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

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.UTSTA
{
    public static class UTSTADB
    {
        public static UTSTA Load(UTSTAKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append("select * from UTSTA where 1=1");

                qb.AddFilterClause(key, "UTSTA");

                UTSTA item = qb.Load<UTSTA>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static UTSTAEx Load(MdmServiceKind service, UTSTAKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(QueryLoadSearch());

                qb.AddFilterEqualClause(service, "UTE.KS");
                qb.AddFilterClause(key, "UTSTA");

                UTSTAEx item = qb.Load<UTSTAEx>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<UTSTAEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<UTSTAEx> Search(MdmServiceKind service, TrnModelKeyArrayFilter<UTSTAKEY> keyUtsta, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter companyDescription, TrnDateTimeFilter existenceDate, TrnEnumArrayFilter<MdmSupplyPointStatusKind> status, TrnStringFilter note, TrnModelKeyArrayFilter<UTEKEY> keyUte, TrnStringFilter supplyPointCode, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(QueryLoadSearch());

                qb.AddFilterEqualClause(service, "UTE.KS");
                qb.AddFilterClause(keyUtsta, "UTSTA");
                qb.AddFilterClause(keySinfo, "SINFO");
                qb.AddFilterClause(companyDescription, "SINFO.DNE1", DbType.String);
                qb.AddFilterClause(status, "UTSTA.FSO");

                if (existenceDate.IsApplicable())
                {
                    if (existenceDate.Mode == TrnFilterMode.GreaterOrEqual)
                    {
                        qb.AddLine("and UTSTA.DTEN >= @EXISTDATE8 and UTSTA.DTIN <= @EXISTDATE8");
                        qb.AddParam("EXISTDATE8", existenceDate.Value.Value, StringDateMode.yyyyMMdd);
                    }
                    else if (existenceDate.Mode == TrnFilterMode.LesserOrEqual)
                    {
                        qb.AddLine("and UTSTA.DTIN <= @EXISTDATE8");
                        qb.AddParam("EXISTDATE8", existenceDate.Value.Value, StringDateMode.yyyyMMdd);
                    }
                    else if (existenceDate.Mode == TrnFilterMode.Between)
                    {
                        qb.AddLine("and UTSTA.DTEN >= @EXISTFROMDATE8 and UTSTA.DTIN <= @EXISTTODATE8");
                        qb.AddParam("EXISTFROMDATE8", existenceDate.FromValue.Value, StringDateMode.yyyyMMdd);
                        qb.AddParam("EXISTTODATE8", existenceDate.ToValue.Value, StringDateMode.yyyyMMdd);
                    }
                }

                qb.AddFilterClause(note, "UTSTA.NTE");
                qb.AddFilterClause(keyUte, "UTE");
                qb.AddFilterClause(supplyPointCode, "UTE.CODUTE");

                qb.ApplyTopClause(maxItems);

                List<UTSTAEx> items = qb.Search<UTSTAEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<UTSTAEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        private static string QueryLoadSearch()
        {
            return $@"select UTSTA.IDN, UTSTA.KUT, UTSTA.FSO, UTSTA.DTIN, UTSTA.DTEN, UTSTA.NTE
                    , UTE.CODUTE, UTE.KS, coalesce(UTE_MASTER.CODUTE, UTE.CODUTE) as MASTERCODE
                    from UTSTA
                    inner join SINFO on SINFO.IDN = UTSTA.IDN
                    inner join UTE on UTE.IDN = UTSTA.IDN and UTE.KUT = UTSTA.KUT
	                left join UTE UTE_MASTER on UTE_MASTER.IDN = UTE.IDN and UTE_MASTER.KUT = UTE.KUTP
	                where 1=1";
        }

        public static UTSTA Create(UTSTA item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"insert into UTSTA (IDN, KUT, FSO, DTIN, DTEN, TYP, NTE, UPS, UPD)
                    values (@IDN, @KUT, @FSO, @DTIN, @DTEN, @TYP, @NTE, @UPS, @UPD)");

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

        public static UTSTA Update(UTSTA item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"update UTSTA set TYP = @TYP, NTE = @NTE, UPS = @UPS, UPD = @UPD where IDN = @IDN and KUT = @KUT and FSO = @FSO and DTIN = @DTIN");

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

        public static int Delete(UTSTAKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append("delete from UTSTA where 1=1").AddFilterClause(key);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Delete, qb, key);
                throw;
            }
        }

        #region (Giacomo) do not delete !!! 
        /* public static List<UTEUTSTA> Search(MdmServiceKind service, UTEKEY keyUte, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter companyDescription, TrnStringFilter note, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"select UTE.IDN, UTE.KUT, UTE.CODUTE, UTE.KS, UTSTA.DTIN, UTSTA.DTEN
                    , coalesce(UTE_MASTER.CODUTE, UTE.CODUTE) as MASTERCODE
                    , UTSTA.FSO, UTSTA.DTIN, UTSTA.DTEN, UTSTA.NTE as UTSTA_NTE
                    from UTE
                    inner join SINFO on SINFO.IDN = UTE.IDN
                    left join UTE UTE_MASTER on UTE_MASTER.IDN = UTE.IDN and UTE_MASTER.KUT = UTE.KUTP
                    left join UTSTA on UTSTA.IDN = UTE.IDN and UTSTA.KUT = UTE.KUT
                    where 1=1");

                qb.AddFilterEqualClause(service, "UTE.KS");
                qb.AddFilterClause(keyUte, "UTE");
                qb.AddFilterClause(keySinfo, "SINFO");
                qb.AddFilterClause(companyDescription, "SINFO.DNE1", DbType.String);
                qb.AddFilterClause(note, "UTSTA.NTE");

                qb.ApplyTopClause(maxItems);

                List<UTEUTSTA> items = qb.Search<UTEUTSTA>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<UTSTA>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        } */
        #endregion
    }
}
