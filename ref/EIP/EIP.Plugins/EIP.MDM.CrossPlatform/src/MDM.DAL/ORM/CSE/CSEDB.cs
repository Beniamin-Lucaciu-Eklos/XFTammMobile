using System;
using System.Collections.Generic;
using System.Data;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.CSE
{
    public static class CSEDB
    {
        public static CSE Load(CSEKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<CSE>();
                qb.AddFilterClause(key);

                CSE item = qb.Load<CSE>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static CSEEx Load(CSEKEY keyCse, SINFOKEY keySinfo, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!keyCse.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, keyCse);

                qb = uow.CreateQueryBuilder();

                qb.Append("select CSE.*, SINFO.DNE1 from CSE inner join SINFO on SINFO.IDN = CSE.IDN where 1=1");

                qb.AddFilterClause(keyCse, "CSE");
                qb.AddFilterClause(keySinfo, "SINFO");

                CSEEx item = qb.Load<CSEEx>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, keyCse);
                throw;
            }
        }

        public static List<CSE> Search(TrnModelKeyArrayFilter<CSEKEY> keyCse, TrnStringArrayFilter idnItems, TrnStringArrayFilter cityDescription, TrnStringArrayFilter proviceDescription, TrnStringArrayFilter regionDescription, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"select IDN,	KCOM, DCOM,	KPRO, DPRO,	SPRO, KREG,	DREG, ZIP from CSE where 1=1");

                qb.AddFilterClause(keyCse, "CSE");
                qb.AddFilterClause(idnItems, "CSE.IDN");
                qb.AddFilterClause(cityDescription, "CSE.DCOM", DbType.String);
                qb.AddFilterClause(proviceDescription, "CSE.DPRO", DbType.String);
                qb.AddFilterClause(regionDescription, "CSE.DREG", DbType.String);

                qb.ApplyTopClause(maxItems);

                List<CSE> items = qb.Search<CSE>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<CSE>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<CSEEx> Search(TrnModelKeyArrayFilter<CSEKEY> keyCse, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringArrayFilter cityDescription, TrnStringArrayFilter proviceDescription, TrnStringArrayFilter regionDescription, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append("select CSE.*, SINFO.DNE1 from CSE inner join SINFO on SINFO.IDN = CSE.IDN where 1=1");

                qb.AddFilterClause(keyCse, "CSE");
                qb.AddFilterClause(keySinfo, "SINFO");
                qb.AddFilterClause(cityDescription, "CSE.DCOM", DbType.String);
                qb.AddFilterClause(proviceDescription, "CSE.DPRO", DbType.String);
                qb.AddFilterClause(regionDescription, "CSE.DREG", DbType.String);

                qb.ApplyTopClause(maxItems);

                List<CSEEx> items = qb.Search<CSEEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<CSEEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<CSE> DistinctSearch(ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"select distinct DCOM from CSE where 1=1");

                List<CSE> items = qb.Search<CSE>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<CSE>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<CSE> DistinctStateRegion(TrnStringArrayFilter idnItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"select DREG from CSE where 1=1");

                qb.AddFilterClause(idnItems, "CSE.IDN");

                qb.Append(@"group by DREG order by DREG");

                List<CSE> items = qb.Search<CSE>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<CSE>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<CSE> DistinctProvince(TrnStringArrayFilter idnItems, TrnStringArrayFilter regionDescription, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"select DPRO from CSE where 1=1");

                qb.AddFilterClause(idnItems, "CSE.IDN");
                qb.AddFilterClause(regionDescription, "CSE.DREG", DbType.String);

                qb.Append(@"group by DPRO order by DPRO");

                List<CSE> items = qb.Search<CSE>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<CSE>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }
    }
}