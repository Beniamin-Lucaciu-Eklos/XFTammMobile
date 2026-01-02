using System;
using System.Collections.Generic;
using System.Data;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.IMP;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.PIM
{
    public static class PIMDB
    {
        public static PIMEx Load(MdmServiceKind service, PIMKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append(QueryLoadSearch());

                qb.AddFilterEqualClause(service, "UTE.KS");
                qb.AddFilterClause(key, "PIM");

                PIMEx item = qb.Load<PIMEx>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<PIM> Search(TrnModelKeyArrayFilter<PIMKEY> keyPim, TrnModelKeyArrayFilter<IMPKEY> keyImp, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnDateTimeFilter existenceDate, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append("select * from PIM where 1=1");

                qb.AddFilterClause(keyPim, "PIM");
                qb.AddFilterClause(keyImp, "PIM");
                qb.AddFilterClause(keySinfo, "PIM");

                if (existenceDate.IsApplicable())
                {
                    if (existenceDate.Mode == TrnFilterMode.GreaterOrEqual)
                    {
                        qb.AddLine("and PIM.AMEN >= @EXISTDATE8 and PIM.AMIN <= @EXISTDATE8");
                        qb.AddParam("EXISTDATE8", existenceDate.Value.Value, StringDateMode.yyyyMMdd);
                    }
                    else if (existenceDate.Mode == TrnFilterMode.LesserOrEqual)
                    {
                        qb.AddLine("and PIM.AMIN <= @EXISTDATE8");
                        qb.AddParam("EXISTDATE8", existenceDate.Value.Value, StringDateMode.yyyyMMdd);
                    }
                    else if (existenceDate.Mode == TrnFilterMode.Between)
                    {
                        qb.AddLine("and PIM.AMEN >= @EXISTFROMDATE8 and PIM.AMIN <= @EXISTTODATE8");
                        qb.AddParam("EXISTFROMDATE8", existenceDate.FromValue.Value, StringDateMode.yyyyMMdd);
                        qb.AddParam("EXISTTODATE8", existenceDate.ToValue.Value, StringDateMode.yyyyMMdd);
                    }
                }

                qb.ApplyTopClause(maxItems);

                List<PIM> items = qb.Search<PIM>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<PIM>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<PIMEx> Search(MdmServiceKind service, TrnModelKeyArrayFilter<PIMKEY> keyPim, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter companyDescription, TrnStringFilter description, TrnDateTimeFilter existenceDate, TrnModelKeyArrayFilter<IMPKEY> keyImp, TrnModelKeyArrayFilter<UTEKEY> keyUte, TrnStringFilter supplyPointCode, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(QueryLoadSearch());

                qb.AddFilterEqualClause(service, "UTE.KS");
                qb.AddFilterClause(keyPim, "PIM");
                qb.AddFilterClause(keySinfo, "SINFO");
                qb.AddFilterClause(companyDescription, "SINFO.DNE1", DbType.String);
                qb.AddFilterClause(description, "IMP.DIA", DbType.String);

                if (existenceDate.IsApplicable())
                {
                    if (existenceDate.Mode == TrnFilterMode.GreaterOrEqual)
                    {
                        qb.AddLine("and PIM.AMEN >= @EXISTDATE8 and PIM.AMIN <= @EXISTDATE8");
                        qb.AddParam("EXISTDATE8", existenceDate.Value.Value, StringDateMode.yyyyMMdd);
                    }
                    else if (existenceDate.Mode == TrnFilterMode.LesserOrEqual)
                    {
                        qb.AddLine("and PIM.AMIN <= @EXISTDATE8");
                        qb.AddParam("EXISTDATE8", existenceDate.Value.Value, StringDateMode.yyyyMMdd);
                    }
                    else if (existenceDate.Mode == TrnFilterMode.Between)
                    {
                        qb.AddLine("and PIM.AMEN >= @EXISTFROMDATE8 and PIM.AMIN <= @EXISTTODATE8");
                        qb.AddParam("EXISTFROMDATE8", existenceDate.FromValue.Value, StringDateMode.yyyyMMdd);
                        qb.AddParam("EXISTTODATE8", existenceDate.ToValue.Value, StringDateMode.yyyyMMdd);
                    }
                }

                qb.AddFilterClause(keyImp, "IMP");
                qb.AddFilterClause(keyUte, "UTE");
                qb.AddFilterClause(supplyPointCode, "UTE.CODUTE");

                qb.ApplyTopClause(maxItems);

                List<PIMEx> items = qb.Search<PIMEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<PIMEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        private static string QueryLoadSearch()
        {
            return $@"select PIM.IDN, PIM.KIA, PIM.KPP, PIM.AMIN, PIM.AMEN, IMP.DIA
	            , UTE.CODUTE, UTE.KS, coalesce(UTE_MASTER.CODUTE, UTE.CODUTE) as MASTERCODE
	            from PIM
	            inner join SINFO on SINFO.IDN = PIM.IDN
	            inner join UTE on UTE.IDN = PIM.IDN and UTE.KPP = PIM.KPP
	            left join UTE UTE_MASTER on UTE_MASTER.IDN = UTE.IDN and UTE_MASTER.KUT = UTE.KUTP
	            left join IMP on IMP.IDN = PIM.IDN and IMP.KIA = PIM.KIA
	            where 1=1";
        }
    }
}