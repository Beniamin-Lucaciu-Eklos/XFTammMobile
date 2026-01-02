using System;
using System.Collections.Generic;
using System.Data;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.XMDL
{
    public static class XMDLDB
    {
        public static XMDL Load(XMDLKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<XMDL>();
                qb.AddFilterClause(key);

                XMDL item = qb.Load<XMDL>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<XMDL> Search(TrnStringArrayFilter cmdl, TrnStringArrayFilter nmdl, TrnStringFilter dmdl,
                                        TrnEnumArrayFilter<TrnApplicationKind> appn,
                                        TrnEnumArrayFilter<TrnLanguage> lng,
                                        int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<XMDL>();
                qb.AddFilterClause(appn, "appn");
                qb.AddFilterClause(cmdl, "cmdl");
                qb.AddFilterClause(lng, "lng");
                qb.AddFilterClause(nmdl, "nmdl");
                qb.AddFilterClause(dmdl, "dmdl", DbType.String);

                qb.ApplyTopClause(maxItems);

                List<XMDL> items = qb.Search<XMDL>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<XMDL>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static XMDL Create(XMDL item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();
                qb.Append("insert into XMDL (APPN,CMDL,LNG,NMDL,DMDL) values (@APPN,@CMDL,@LNG,@NMDL,@DMDL)");
                qb.AddParams(item);
                qb.Execute();

                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<XMDL>(ex, TrnDataOperation.Insert, qb, item);
                throw;
            }
        }
    }
}