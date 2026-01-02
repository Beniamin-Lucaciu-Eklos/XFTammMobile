using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_MDMCOMTRACE
{
    public static partial class M_MDMCOMTRACEDB
    {
        private static int BulkCreateForOracle(List<M_MDMCOMTRACE> items, ITrnQueryBuilder qb)
        {
            qb.Append("insert all ");
            for (int i = 0; i < items.Count(); i++)
            {
                var item = items.ElementAt(i);

                string queryValue = $"into M_MDMCOMTRACE values (@IDN{i}, @CID{i}, @CIDL{i}, @DTC{i}, @EXTS{i}, @TECH{i}, @CVAL{i}, @DIR{i}, @FST{i}, @FSTD{i}, @CTYP{i}, @QTYP{i}, @URL{i}, @ADDR{i}, @DAT{i}, @UCD{i})";

                qb.Append(queryValue);
                qb.AddParam($"IDN{i}", item.IDN);
                qb.AddParam($"DTC{i}", item.DTC, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam($"EXTS{i}", item.EXTS.GetDbValue());
                qb.AddParam($"TECH{i}", item.TECH.GetDbValue());
                qb.AddParam($"CVAL{i}", item.CVAL);
                qb.AddParam($"DIR{i}", item.DIR.GetDbValue());
                qb.AddParam($"FST{i}", item.FST.GetDbValue());
                qb.AddParam($"FSTD{i}", item.FSTD);
                qb.AddParam($"CTYP{i}", item.CTYP.GetDbValue());
                qb.AddParam($"QTYP{i}", item.QTYP.GetDbValue());
                qb.AddParam($"URL{i}", item.URL);
                qb.AddParam($"ADDR{i}", item.ADDR);
                qb.AddParam($"DAT{i}", item.DAT);
                qb.AddParam($"UCD{i}", item.UCD, StringDateMode.yyyyMMddHHmmss);

                if (i < items.Count() - 1)
                    qb.Append(Environment.NewLine);
            }
            qb.Append("select 1 from dual");

            var affectedItems = qb.Execute();
            return affectedItems;
        }
    }
}