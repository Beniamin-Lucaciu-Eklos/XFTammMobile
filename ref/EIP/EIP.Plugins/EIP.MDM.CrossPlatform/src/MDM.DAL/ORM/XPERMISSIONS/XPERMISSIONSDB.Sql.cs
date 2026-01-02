using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using System.Linq;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.XPERMISSIONS
{
    public static partial class XPERMISSIONSDB
    {
        private static void BuildBulkCreateForSql(List<XPERMISSIONS> items, ITrnQueryBuilder qb)
        {
            qb.Append("insert into XPERMISSIONS (APPN, TYP,IDPER,DAC,DES,ORD) values ");
            for (int i = 0; i < items.Count(); i++)
            {
                var item = items.ElementAt(i);

                string queryValue = $"(@APPN{i}, @TYP{i}, @IDPER{i}, @DAC{i}, @DES{i}, @ORD{i})";

                qb.Append(queryValue);
                qb.AddParam($"APPN{i}", item.APPN);
                qb.AddParam($"TYP{i}", item.TYP);
                qb.AddParam($"IDPER{i}", item.IDPER);
                qb.AddParam($"DAC{i}", item.DAC);
                qb.AddParam($"DES{i}", item.DES);
                qb.AddParam($"ORD{i}", item.ORD);

                if (i < items.Count() - 1)
                    qb.Append(" , ");
            }
        }

        private static void BuildSearchQueryForSql(
            TrnEnumArrayFilter<TrnApplicationKind> appn, 
            TrnEnumArrayFilter<TrnSwFeatureKind> typ,
            TrnStringFilter des, ITrnQueryBuilder qb)
        {
            qb.Append($"select * from XPERMISSIONS where 1=1");
            qb.AddFilterClause(appn, "XPERMISSIONS.APPN");
            qb.AddFilterClause(typ, "XPERMISSIONS.TYP");
            qb.AddFilterClause(des, "XPERMISSIONS.DES");
        }
    }
}