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

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.UTC
{
    public static class UTCDB
    {
        public static UTCEx Load(MdmServiceKind service, UTCKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append(QueryLoadSearch());

                qb.AddFilterEqualClause(service, "UTE.KS");
                qb.AddFilterClause(key, "UTC");

                UTCEx item = qb.Load<UTCEx>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<UTCEx> Search(MdmServiceKind service, TrnModelKeyArrayFilter<UTCKEY> keyUTC, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter companyDescription, TrnEnumArrayFilter<MdmSupplyContractStatusKind> status, TrnDateTimeFilter existenceDate, TrnModelKeyArrayFilter<UTEKEY> keyUte, TrnStringFilter supplyPointCode, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                bool useSubquery = status.IsApplicable();

                if (useSubquery)
                {
                    qb.Append("select * from ( ");
                }

                qb.Append(QueryLoadSearch());

                qb.AddFilterEqualClause(service, "UTE.KS");
                qb.AddFilterClause(keyUTC, "UTC");
                qb.AddFilterClause(keySinfo, "SINFO");
                qb.AddFilterClause(companyDescription, "SINFO.DNE1", DbType.String);

                if (existenceDate.IsApplicable())
                {
                    if (existenceDate.Mode == TrnFilterMode.GreaterOrEqual)
                    {
                        qb.AddLine("and UTC.DCOF >= @EXISTDATE8 and UTC.DCON <= @EXISTDATE8");
                        qb.AddParam("EXISTDATE8", existenceDate.Value.Value, StringDateMode.yyyyMMdd);
                    }
                    else if (existenceDate.Mode == TrnFilterMode.LesserOrEqual)
                    {
                        qb.AddLine("and UTC.DCON <= @EXISTDATE8");
                        qb.AddParam("EXISTDATE8", existenceDate.Value.Value, StringDateMode.yyyyMMdd);
                    }
                    else if (existenceDate.Mode == TrnFilterMode.Between)
                    {
                        qb.AddLine("and UTC.DCOF >= @EXISTFROMDATE8 and UTC.DCON <= @EXISTTODATE8");
                        qb.AddParam("EXISTFROMDATE8", existenceDate.FromValue.Value, StringDateMode.yyyyMMdd);
                        qb.AddParam("EXISTTODATE8", existenceDate.ToValue.Value, StringDateMode.yyyyMMdd);
                    }
                }

                qb.AddFilterClause(supplyPointCode, "UTE.CODUTE");
                qb.AddFilterClause(keyUte, "UTE");

                if (useSubquery)
                {
                    qb.Append(") UTCEX where 1=1");

                    qb.AddFilterClause(status, "UTCEX.CONTRACT_STATUS");
                }

                qb.ApplyTopClause(maxItems);

                List<UTCEx> items = qb.Search<UTCEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<UTCEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        private static string QueryLoadSearch()
        {
            return $@"select UTC.IDN, UTC.KUC, UTC.KUT, UTC.FSV, UTC.DCON, UTC.DCOF, coalesce(UTC.FSV, '{MdmSupplyContractStatusKind.Active.GetDbValue()}') as CONTRACT_STATUS
		            , UTE.CODUTE, UTE.KS, coalesce(UTE_MASTER.CODUTE, UTE.CODUTE) as MASTERCODE
		            from UTC
		            inner join SINFO on SINFO.IDN = UTC.IDN
		            inner join UTE on UTE.IDN = UTC.IDN and UTE.KUT = UTC.KUT
		            left join UTE UTE_MASTER on UTE_MASTER.IDN = UTE.IDN and UTE_MASTER.KUT = UTE.KUTP
		            where 1=1";
        }

        public static UTC Create(UTC item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                item.KUC = qb.NewId(x => x.Idn(item.IDN).Sequence("UTC").Size(6));

                qb.Append(
                    @"insert into UTC (IDN, KUC, KUT, KCLIE, FSV, AMIN, AMEN, DCON, DCOF, CIN, UPC, DTC)
                    values (@IDN, @KUC, @KUT, @KCLIE, @FSV, @AMIN, @AMEN, @DCON, @DCOF, @CIN, @UPC, @DTC)");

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

        public static UTC Update(UTC item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"update UTC set FSV = @FSV, AMIN = @AMIN, AMEN = @AMEN, DCON = @DCON, DCOF = @DCOF, UPC = @UPC, DTC = @DTC where IDN = @IDN and KUC = @KUC");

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

        public static int Delete(UTCKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append("delete from UTC where 1=1").AddFilterClause(key);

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