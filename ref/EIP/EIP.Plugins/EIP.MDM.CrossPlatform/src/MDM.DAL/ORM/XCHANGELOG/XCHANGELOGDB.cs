using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.XCHANGELOG
{
    public static class XCHANGELOGDB
    {
        public static List<XCHANGELOG> Search(TrnEnumArrayFilter<TrnApplicationKind> application, TrnDateTimeFilter date, TrnDateTimeFilter installationDate, TrnEnumArrayFilter<TrnLanguage> language, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<XCHANGELOG>();
                qb.AddFilterClause(application, "APPN");
                qb.AddFilterClause(date, StringDateMode.yyyyMMddHHmmss, "DTA");
                qb.AddFilterClause(installationDate, StringDateMode.yyyyMMddHHmmss, "DTR");
                qb.AddFilterClause(language, "LNG");

                qb.ApplyTopClause(maxItems);

                List<XCHANGELOG> items = qb.Search<XCHANGELOG>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<XCHANGELOG>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }
    }
}