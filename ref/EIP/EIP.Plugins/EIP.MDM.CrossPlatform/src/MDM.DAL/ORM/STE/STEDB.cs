using System;
using System.Collections.Generic;
using System.Data;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.DAL.ORM.CSE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.STE
{
    public static class STEDB
    {
        public static STE Load(STEKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<STE>();
                qb.AddFilterClause(key);

                STE item = qb.Load<STE>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static STEEx Load(STEKEY keySte, SINFOKEY keySinfo, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!keySte.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, keySte);

                qb = uow.CreateQueryBuilder();

                qb.Append("select STE.*, SINFO.DNE1 from STE inner join SINFO on SINFO.IDN = STE.IDN where 1=1");

                qb.AddFilterClause(keySte, "STE");
                qb.AddFilterClause(keySinfo, "SINFO");

                STEEx item = qb.Load<STEEx>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, keySte);
                throw;
            }
        }

        public static List<STE> Search(TrnModelKeyArrayFilter<STEKEY> keySte, TrnStringArrayFilter idnItems, TrnStringArrayFilter streetDescription, TrnStringArrayFilter cityDescription, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"select STE.* from STE ");

                if (cityDescription.IsApplicable())
                {
                    qb.Append(@"
                        inner join CSE on CSE.IDN = STE.IDN AND CSE.KCOM = STE.KCOM");
                }

                qb.Append(@"
                        where 1=1");

                qb.AddFilterClause(keySte, "STE");
                qb.AddFilterClause(idnItems, "STE.IDN");
                qb.AddFilterClause(streetDescription, "STE.DST", DbType.String);
                qb.AddFilterClause(cityDescription, "CSE.DCOM", DbType.String);

                qb.ApplyTopClause(maxItems);

                List<STE> items = qb.Search<STE>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<STE>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<STEEx> Search(TrnModelKeyArrayFilter<STEKEY> keySte, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringArrayFilter street, TrnStringArrayFilter block, TrnModelKeyArrayFilter<CSEKEY> keyCse, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"select STE.*, SINFO.DNE1 
                            from STE inner join SINFO on SINFO.IDN = STE.IDN 
                            inner join CSE on CSE.IDN = STE.IDN and CSE.KCOM = STE.KCOM
                            where 1=1");

                qb.AddFilterClause(keySte, "STE");
                qb.AddFilterClause(keySinfo, "SINFO");
                qb.AddFilterClause(street, "STE.DST", DbType.String);
                qb.AddFilterClause(block, "STE.LOC", DbType.String);
                qb.AddFilterClause(keyCse, "CSE");

                qb.ApplyTopClause(maxItems);

                List<STEEx> items = qb.Search<STEEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<STEEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<STE> DistinctBlock(TrnStringArrayFilter idnItems, TrnStringArrayFilter cityDescription, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"select STE.LOC from STE");

                if (cityDescription.IsApplicable())
                {
                    qb.Append(@"
                        inner join CSE on STE.IDN = CSE.IDN AND STE.KCOM = CSE.KCOM");
                }

                qb.Append(@"
                        where STE.LOC is not null");

                qb.AddFilterClause(idnItems, "STE.IDN");
                qb.AddFilterClause(cityDescription, "CSE.DCOM", DbType.String);

                qb.Append(@"group by STE.LOC order by STE.LOC");

                List<STE> items = qb.Search<STE>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<STE>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }
    }
}