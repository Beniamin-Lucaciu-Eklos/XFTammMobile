using System;
using System.Collections.Generic;
using System.Data;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.UTV
{
    public static class UTVDB
    {
        public static UTV Load(UTVKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<UTV>();
                qb.AddFilterClause(key);

                UTV item = qb.Load<UTV>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static UTVEx Load(MdmServiceKind service, UTVKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append(QueryLoadSearch());

                qb.AddFilterEqualClause(service, "UTE.KS");
                qb.AddFilterClause(key, "UTV");

                UTVEx item = qb.Load<UTVEx>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<UTV> Search(TrnModelKeyArrayFilter<UTCKEY> keyUtc, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append("select * from UTV where 1=1");
                qb.AddFilterClause(keyUtc, "UTV");

                List<UTV> items = qb.Search<UTV>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<UTVEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<UTVEx> Search(MdmServiceKind service, TrnModelKeyArrayFilter<UTVKEY> keyUtv, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter companyDescription, TrnEnumArrayFilter<MdmPhysicalQuantityRangeKind> physicalQuantityRange, TrnDateTimeFilter existenceDate, TrnModelKeyArrayFilter<UTEKEY> keyUte, TrnStringFilter supplyPointCode, TrnModelKeyArrayFilter<UTCKEY> keyUtc, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                if (physicalQuantityRange.IsApplicable())
                {
                    qb.Append("select * from ( ");
                }

                qb.Append(QueryLoadSearch());

                qb.AddFilterEqualClause(service, "UTE.KS");
                qb.AddFilterClause(keyUtv, "UTV");
                qb.AddFilterClause(keySinfo, "SINFO");
                qb.AddFilterClause(companyDescription, "SINFO.DNE1", DbType.String);

                if (existenceDate.IsApplicable())
                {
                    if (existenceDate.Mode == TrnFilterMode.GreaterOrEqual)
                    {
                        qb.AddLine("and UTV.DVOF >= @EXISTDATE8 and UTV.DVON <= @EXISTDATE8");
                        qb.AddParam("EXISTDATE8", existenceDate.Value.Value, StringDateMode.yyyyMMdd);
                    }
                    else if (existenceDate.Mode == TrnFilterMode.LesserOrEqual)
                    {
                        qb.AddLine("and UTV.DVON <= @EXISTDATE8");
                        qb.AddParam("EXISTDATE8", existenceDate.Value.Value, StringDateMode.yyyyMMdd);
                    }
                    else if (existenceDate.Mode == TrnFilterMode.Between)
                    {
                        qb.AddLine("and UTV.DVOF >= @EXISTFROMDATE8 and UTV.DVON <= @EXISTTODATE8");
                        qb.AddParam("EXISTFROMDATE8", existenceDate.FromValue.Value, StringDateMode.yyyyMMdd);
                        qb.AddParam("EXISTTODATE8", existenceDate.ToValue.Value, StringDateMode.yyyyMMdd);
                    }
                }

                qb.AddFilterClause(supplyPointCode, "UTE.CODUTE");
                qb.AddFilterClause(keyUte, "UTE");
                qb.AddFilterClause(keyUtc, "UTC");

                if (physicalQuantityRange.IsApplicable())
                {
                    qb.Append(") UTVEX where 1=1");

                    qb.AddFilterClause(physicalQuantityRange, "UTVEX.TENS_PRES");
                }

                qb.ApplyTopClause(maxItems);

                List<UTVEx> items = qb.Search<UTVEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<UTVEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        private static string QueryLoadSearch()
        {
            return $@"select UTV.IDN, UTV.KUV, UTV.KUC, UTV.KUT, UTV.AMIN, UTV.AMEN, UTV.DVON, UTV.DVOF, UTV.TTE
                    , (case when UTE.KS = 'E' then UTV.TTE else (case when UTE.XMB = 'X' then 'M' else 'B' end) end) as TENS_PRES 
		            , UTE.CODUTE, UTE.KS, coalesce(UTE_MASTER.CODUTE, UTE.CODUTE) as MASTERCODE
		            from UTV
		            inner join SINFO on SINFO.IDN = UTV.IDN
		            inner join UTE on UTE.IDN = UTV.IDN and UTE.KUT = UTV.KUT
		            left join UTE UTE_MASTER on UTE_MASTER.IDN = UTE.IDN and UTE_MASTER.KUT = UTE.KUTP
                    inner join UTC on UTC.IDN = UTV.IDN and UTC.KUC = UTV.KUC
		            where 1=1";
        }

        public static UTV Create(UTV item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                item.KUV = qb.NewId(x => x.Idn(item.IDN).Sequence("UTV").Size(6));

                qb.Append(
                    @"insert into UTV (IDN, KUV, KUT, KUC, AMIN, AMEN, DVON, DVOF, TTE, UPV, DTV)
                    values (@IDN, @KUV, @KUT, @KUC, @AMIN, @AMEN, @DVON, @DVOF, @TTE, @UPV, @DTV)");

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

        public static UTV Update(UTV item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"update UTV set KUT = @KUT, KUC = @KUC, AMIN = @AMIN, AMEN = @AMEN, DVON = @DVON, DVOF = @DVOF, TTE = @TTE, UPV = @UPV, DTV = @DTV where IDN = @IDN and KUV = @KUV ");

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

        public static int Delete(UTVKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append("delete from UTV where 1=1").AddFilterClause(key);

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