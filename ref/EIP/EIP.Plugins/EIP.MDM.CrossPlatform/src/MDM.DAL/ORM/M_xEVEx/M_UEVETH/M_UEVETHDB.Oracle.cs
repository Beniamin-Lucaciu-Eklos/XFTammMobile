using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx.M_UEVETH
{
    public static partial class M_UEVETHDB
    {
        private static int BulkCreateForOracle(List<M_UEVETH> items, ITrnQueryBuilder qb)
        {
            qb.Append("insert all ");
            for (int i = 0; i < items.Count(); i++)
            {
                var item = items.ElementAt(i);

                string queryValue = $"into M_UEVETH values (@DTP{i}, @TDEST{i}, @DTS{i}, @KS{i}, @IDN{i}, @CODMSE{i}, @IDTLT{i}, @CODUTE{i}, @DTE{i}, @EGID{i}, @MCODE{i}, @EQUE{i}, @MDES{i}, @TMG{i}, @FINFO{i}, @PROG{i}, @DTR{i}, @RSRC{i})";

                qb.Append(queryValue);
                qb.AddParam($"DTP{i}", item.DTP, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam($"TDEST{i}", item.TDEST.GetDbValue());
                qb.AddParam($"DTS{i}", item.DTS, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam($"KS{i}", item.KS.GetDbValue());
                qb.AddParam($"IDN{i}", item.IDN);
                qb.AddParam($"CODMSE{i}", item.CODMSE);
                qb.AddParam($"IDTLT{i}", item.IDTLT);
                qb.AddParam($"CODUTE{i}", item.CODUTE);
                qb.AddParam($"DTE{i}", item.DTE, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam($"EGID{i}", item.EGID);
                qb.AddParam($"MCODE{i}", item.MCODE);
                qb.AddParam($"EQUE{i}", item.EQUE.GetDbValue());
                qb.AddParam($"MDES{i}", item.MDES);
                qb.AddParam($"TMG{i}", item.TMG.GetDbValue());
                qb.AddParam($"FINFO{i}", item.FINFO);
                qb.AddParam($"PROG{i}", item.PROG);
                qb.AddParam($"DTR{i}", item.DTR, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam($"RSRC{i}", item.RSRC.GetDbValue());

                if (i < items.Count() - 1)
                    qb.Append(Environment.NewLine);
            }
            qb.Append("select 1 from dual");

            var affectedItems = qb.Execute();
            return affectedItems;
        }
    }
}
